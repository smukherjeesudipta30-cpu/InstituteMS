using InstituteMS.Application.Common;

namespace InstituteMS.Application.Students;

/// <summary>
/// Whether a student's registration number can have its branch tag corrected —
/// <c>AVI/Raj/5035/26</c> becoming <c>AVI/Cha/5035/26</c> after a wrong branch was
/// picked at admission.
/// </summary>
/// <param name="CurrentId">The registration number as stored now.</param>
/// <param name="CorrectedId">
/// What it would become: the same serial and year, tagged with the student's own
/// branch. Null when there is nothing to correct or it cannot be worked out.
/// </param>
/// <param name="CanCorrect">True only when the correction is safe to make now.</param>
/// <param name="Reason">Why it cannot be corrected, in words for the office.</param>
/// <param name="Blockers">
/// The history that rules it out ("2 monthly fee payment(s)"). A student with any
/// is treated as a transfer, whose number must not change.
/// </param>
/// <param name="WillUpdate">The admission-time records renamed along with the student.</param>
public record RegistrationCorrectionDto(
    int StudentId,
    string? CurrentId,
    string? CorrectedId,
    string? Branch,
    bool CanCorrect,
    string? Reason,
    IReadOnlyList<string> Blockers,
    IReadOnlyList<string> WillUpdate);

/// <summary>
/// Applies the correction. <see cref="CurrentId"/> is the number the office saw
/// when it confirmed, so a correction confirmed on a stale screen is refused
/// rather than applied to a record that has since changed.
/// </summary>
public record RegistrationCorrectionRequest(string CurrentId);

public interface IRegistrationCorrectionService
{
    Task<Result<RegistrationCorrectionDto>> CheckAsync(int studentId, CancellationToken ct = default);

    Task<Result<RegistrationCorrectionDto>> CorrectAsync(
        int studentId, RegistrationCorrectionRequest request, string? actor, CancellationToken ct = default);
}
