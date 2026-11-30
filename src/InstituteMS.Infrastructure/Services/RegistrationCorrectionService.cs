using System.Text.RegularExpressions;
using InstituteMS.Application.Common;
using InstituteMS.Application.Students;
using InstituteMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace InstituteMS.Infrastructure.Services;

/// <summary>
/// Corrects the branch tag inside a registration number when the wrong branch was
/// picked at admission — and refuses whenever the change would not be safe.
/// </summary>
/// <remarks>
/// <para>A branch change on an edit means one of two things the system cannot tell
/// apart: a slip at admission (the number should follow), or a real transfer (the
/// number must NOT change, because the student's marks, fees, exams and
/// certificates all carry it). So nothing happens automatically. This is a
/// deliberate action, offered only while the student has no history beyond the
/// admission itself — which is exactly the "caught it early" case. Once there is
/// any history, only the Branch field is corrected, as before.</para>
///
/// <para>Only the branch tag changes. The serial and the year stay, so no number
/// is skipped and nothing is renumbered. The registration number is stored as
/// loose text in many tables with no foreign key, so the admission-time rows that
/// carry it are renamed together in one transaction.</para>
///
/// <para>The tag is cosmetic for reporting: every branch-wise list and figure reads
/// the Branch column, not the text inside the number.</para>
/// </remarks>
public partial class RegistrationCorrectionService : IRegistrationCorrectionService
{
    /// <summary>
    /// Records written after admission. Any one of these means the student has a
    /// history under the current number, so it is never rewritten.
    /// </summary>
    private static readonly (string Table, string Column, string Label)[] History =
    [
        ("monthlyFees", "sturegid", "monthly fee payment(s)"),
        ("TecFees", "StuRegId", "teacher fee share(s)"),
        ("LateFees", "StuRegid", "late fee record(s)"),
        ("ExamFeePayment", "RegistrationId", "exam fee payment(s)"),
        ("ExamSchedule", "StuRegId", "exam schedule(s)"),
        ("ExamAttempt", "StuRegId", "exam attempt(s)"),
        ("ExamAnswerCopy", "StuRegId", "answer cop(ies)"),
        ("Marks", "Regid", "marks record(s)"),
        ("CertificateIssue", "StuRegId", "certificate(s) issued"),
        ("CertificateLegacyRule", "StuRegId", "certificate rule(s)")
    ];

    /// <summary>
    /// Records made at admission (or about it), renamed along with the student so
    /// none of them is left pointing at a number that no longer exists.
    /// </summary>
    private static readonly (string Table, string Column, string Label)[] Renamed =
    [
        ("AdmissionFeePayment", "RegistrationId", "admission payment(s)"),
        ("ReferralCredit", "RegistrationId", "referral credit(s)"),
        ("ImageUpload", "StuRegId", "photo"),
        ("Fees", "StuReg", "admission fee record(s)"),
        ("AdminNotification", "RegistrationId", "notification(s)"),
        ("CourseEnquiry", "ConvertedStudentRegistrationId", "enquiry link(s)"),
        ("MailLog_registration_time", "For_registraion_id", "mail log entr(ies)")
    ];

    [GeneratedRegex(@"^AVI/(?:(?<code>[^/]+)/)?(?<n>\d+)/(?<yy>\d{1,4})$", RegexOptions.IgnoreCase)]
    private static partial Regex RegistrationPattern();

    private readonly AppDbContext _db;
    private readonly ILogger<RegistrationCorrectionService> _logger;

    public RegistrationCorrectionService(AppDbContext db, ILogger<RegistrationCorrectionService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<Result<RegistrationCorrectionDto>> CheckAsync(int studentId, CancellationToken ct = default)
    {
        var plan = await PlanAsync(studentId, ct);
        return plan is null
            ? Result<RegistrationCorrectionDto>.Failure("That student no longer exists.", ResultStatus.NotFound)
            : Result<RegistrationCorrectionDto>.Success(plan.Dto);
    }

    public async Task<Result<RegistrationCorrectionDto>> CorrectAsync(
        int studentId, RegistrationCorrectionRequest request, string? actor, CancellationToken ct = default)
    {
        // Retry-on-failure is on for the context, so the transaction runs inside
        // the execution strategy, the same way an admission is saved.
        var strategy = _db.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(async () =>
        {
            _db.ChangeTracker.Clear();
            // Its own transaction, unless the caller already opened one.
            await using var tx = _db.Database.CurrentTransaction is null
                ? await _db.Database.BeginTransactionAsync(ct)
                : null;

            // Checked again inside the transaction: a monthly fee taken a moment ago
            // on another counter turns this into a transfer case and must stop it.
            var plan = await PlanAsync(studentId, ct);

            if (plan is null)
                return Result<RegistrationCorrectionDto>.Failure("That student no longer exists.", ResultStatus.NotFound);

            var dto = plan.Dto;

            if (!string.Equals(dto.CurrentId, request.CurrentId?.Trim(), StringComparison.Ordinal))
            {
                return Result<RegistrationCorrectionDto>.Failure(
                    $"The registration number is now {dto.CurrentId}, not {request.CurrentId}. Reopen the student and try again.",
                    ResultStatus.Conflict);
            }

            if (!dto.CanCorrect || dto.CorrectedId is null || dto.CurrentId is null)
                return Result<RegistrationCorrectionDto>.Failure(dto.Reason ?? "This registration number cannot be corrected.", ResultStatus.Conflict);

            var oldId = dto.CurrentId;
            var newId = dto.CorrectedId;

            foreach (var (table, column, _) in Renamed)
            {
                if (!plan.Columns.Contains((table.ToLowerInvariant(), column.ToLowerInvariant()))) continue;

                // Table and column names come from the fixed list above, never from
                // the request; the values are parameters.
                await _db.Database.ExecuteSqlRawAsync(
                    $"UPDATE dbo.[{table}] SET [{column}] = {{0}} WHERE [{column}] = {{1}}",
                    [newId, oldId], ct);
            }

            var student = await _db.Students.FirstAsync(s => s.Id == studentId, ct);
            student.RegistrationId = newId;
            student.ModifiedBy = actor;
            student.ModifiedOn = DateTime.Now;

            await _db.SaveChangesAsync(ct);
            if (tx is not null) await tx.CommitAsync(ct);

            _logger.LogInformation(
                "Registration number corrected from {OldId} to {NewId} for student {StudentId} by {Actor}",
                oldId, newId, studentId, actor);

            return Result<RegistrationCorrectionDto>.Success(dto with
            {
                CurrentId = newId,
                CorrectedId = null,
                CanCorrect = false,
                Reason = $"Corrected from {oldId}. Reprint the admission receipt — the printed copy still shows the old number."
            });
        });
    }

    private sealed record Plan(RegistrationCorrectionDto Dto, HashSet<(string, string)> Columns);

    private async Task<Plan?> PlanAsync(int studentId, CancellationToken ct)
    {
        var student = await _db.Students.AsNoTracking()
            .Where(s => s.Id == studentId)
            .Select(s => new { s.Id, s.RegistrationId, s.Branch })
            .FirstOrDefaultAsync(ct);

        if (student is null) return null;

        var current = student.RegistrationId?.Trim();
        var columns = await ExistingColumnsAsync(ct);

        RegistrationCorrectionDto Refuse(string reason, string? corrected = null,
            IReadOnlyList<string>? blockers = null, IReadOnlyList<string>? willUpdate = null) =>
            new(student.Id, current, corrected, student.Branch, false, reason, blockers ?? [], willUpdate ?? []);

        var match = current is null ? null : RegistrationPattern().Match(current);
        if (match is null || !match.Success)
            return new Plan(Refuse("This registration number is not in the usual AVI/…/number/year form, so it cannot be corrected here."), columns);

        if (string.IsNullOrWhiteSpace(student.Branch))
            return new Plan(Refuse("The student has no branch set. Choose the branch and save first."), columns);

        var branchName = student.Branch.Trim();
        var branches = await _db.Branches.AsNoTracking()
            .Select(b => new { b.Name, b.Code })
            .ToListAsync(ct);

        var code = branches
            .FirstOrDefault(b => string.Equals(b.Name?.Trim(), branchName, StringComparison.OrdinalIgnoreCase))
            ?.Code?.Trim();

        if (string.IsNullOrEmpty(code))
            return new Plan(Refuse($"The branch {branchName} has no code set in Branches, so the number cannot be tagged with it."), columns);

        var corrected = $"AVI/{code}/{match.Groups["n"].Value}/{match.Groups["yy"].Value}";

        if (string.Equals(corrected, current, StringComparison.OrdinalIgnoreCase))
            return new Plan(Refuse($"The registration number already matches the branch {branchName}."), columns);

        // History under the current number makes this a transfer: the number stays.
        var blockers = new List<string>();
        foreach (var (table, column, label) in History)
        {
            if (!columns.Contains((table.ToLowerInvariant(), column.ToLowerInvariant()))) continue;
            var count = await CountAsync(table, column, current!, ct);
            if (count > 0) blockers.Add($"{count} {label}");
        }

        var willUpdate = new List<string>();
        foreach (var (table, column, label) in Renamed)
        {
            if (!columns.Contains((table.ToLowerInvariant(), column.ToLowerInvariant()))) continue;
            var count = await CountAsync(table, column, current!, ct);
            if (count > 0) willUpdate.Add($"{count} {label}");
        }

        if (blockers.Count > 0)
        {
            return new Plan(Refuse(
                "The student already has records under this number, so it stays as it is " +
                "(a transfer keeps its number). Only the Branch field is corrected.",
                corrected, blockers, willUpdate), columns);
        }

        // The old data has a few registration numbers shared by two students;
        // renaming the loose-text rows would then move the other student's too.
        var shared = await _db.Students.AnyAsync(s => s.Id != student.Id && s.RegistrationId == current, ct);
        if (shared)
            return new Plan(Refuse($"Another student also has {current}, so it cannot be changed safely here.", corrected), columns);

        var taken = await _db.Students.AnyAsync(s => s.Id != student.Id && s.RegistrationId == corrected, ct);
        if (taken)
            return new Plan(Refuse($"{corrected} already belongs to another student.", corrected), columns);

        return new Plan(new RegistrationCorrectionDto(
            student.Id, current, corrected, branchName, true, null, [], willUpdate), columns);
    }

    /// <summary>
    /// Which of the listed tables and columns this database actually has — a table
    /// from the old system may be absent, and naming one that is not there would
    /// fail the whole statement.
    /// </summary>
    private async Task<HashSet<(string, string)>> ExistingColumnsAsync(CancellationToken ct)
    {
        var rows = await _db.Database
            .SqlQueryRaw<TableColumn>(
                "SELECT TABLE_NAME AS TableName, COLUMN_NAME AS ColumnName FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'dbo'")
            .ToListAsync(ct);

        return rows
            .Select(r => (r.TableName.ToLowerInvariant(), r.ColumnName.ToLowerInvariant()))
            .ToHashSet();
    }

    private Task<int> CountAsync(string table, string column, string value, CancellationToken ct) =>
        _db.Database
            .SqlQueryRaw<int>($"SELECT COUNT(*) AS Value FROM dbo.[{table}] WHERE [{column}] = {{0}}", value)
            .SingleAsync(ct);

    private sealed class TableColumn
    {
        public string TableName { get; set; } = "";
        public string ColumnName { get; set; } = "";
    }
}
