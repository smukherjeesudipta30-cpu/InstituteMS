using FluentValidation;
using InstituteMS.Application.Common;
using InstituteMS.Domain.Entities;

namespace InstituteMS.Application.PreSchool;

public record PreSchoolStudentListItemDto(
    int Id,
    string AdmissionCode,
    string ChildName,
    int ClassId,
    string ClassName,
    string ParentName,
    string Phone,
    DateOnly JoinedOn,
    string Status,
    decimal MonthlyFee,
    int MonthsDue,
    // The admission fee when it has not been taken yet; zero once it has.
    decimal AdmissionDue,
    // Unpaid months, any admission fee still due and any instalment balance.
    decimal AmountDue,
    string? Section = null,
    // Still to come on receipts being paid in instalments.
    decimal InstalmentDue = 0);

/// <summary>One month of a child's fees: paid (with the receipt) or still due.</summary>
public record PreSchoolMonthDto(DateOnly Month, bool IsPaid, decimal Amount, string? ReceiptCode);

public record PreSchoolReceiptSummaryDto(int Id, string ReceiptCode, DateOnly ReceivedOn, decimal Total, string Mode, bool IsCancelled, string Summary,
    decimal Paid = 0, decimal Balance = 0, IReadOnlyList<PreSchoolPaymentDto>? Payments = null);

/// <summary>One subject's result in one exam, for the parent's page.</summary>
public record PreSchoolResultSubjectDto(string Subject, int MaxMarks, decimal? Marks, bool IsAbsent);

/// <summary>A child's result in one exam: the subjects marked so far, the total, percentage and grade.</summary>
public record PreSchoolResultDto(int ExamId, string ExamName, DateOnly? HeldOn, IReadOnlyList<PreSchoolResultSubjectDto> Subjects,
    decimal Total, decimal OutOf, decimal? Percent, string? Grade);

/// <summary>One child on the parent's page: everything the office sees about them, and their exam results.</summary>
public record PreSchoolParentChildDto(PreSchoolStudentDetailDto Child, IReadOnlyList<PreSchoolResultDto> Results,
    decimal AmountDue, decimal InstalmentDue);

/// <summary>Whether a receipt went to the guardian, and to which address (or why not).</summary>
public record PreSchoolReceiptMailResultDto(bool Sent, string Message, string? To = null);

/// <summary>The parent copy of a receipt as a PDF, made on the screen that printed it.</summary>
public record PreSchoolReceiptEmailRequest
{
    public string? PdfBase64 { get; init; }
}

/// <summary>One payment (instalment) against a receipt, with the login that collected it.</summary>
public record PreSchoolPaymentDto(int Id, int InstalmentNo, DateOnly PaidOn, decimal Amount, string Mode, string? Reference, string? Notes, string? CollectedBy);

/// <summary>A further instalment against a receipt being paid in parts.</summary>
public record PreSchoolPaymentRequest
{
    public decimal Amount { get; init; }
    /// <summary>When left out, today.</summary>
    public DateOnly? PaidOn { get; init; }
    public string Mode { get; init; } = "Cash";
    public string? Reference { get; init; }
    public string? Notes { get; init; }
}

public class PreSchoolPaymentRequestValidator : AbstractValidator<PreSchoolPaymentRequest>
{
    public PreSchoolPaymentRequestValidator()
    {
        RuleFor(x => x.Amount).GreaterThan(0).LessThan(1_000_000).WithMessage("Enter the amount received.");
        RuleFor(x => x.Mode).Must(m => m is "Cash" or "Bank" or "UPI" or "Paytm" or "Cheque" or "DD")
            .WithMessage("Payment mode is Cash, Bank, UPI, Paytm, Cheque or DD.");
        RuleFor(x => x.Reference).NotEmpty().When(x => x.Mode is not ("Cash" or "Bank"))
            .WithMessage("Enter the reference / cheque number.").MaximumLength(60);
        RuleFor(x => x.PaidOn).LessThanOrEqualTo(_ => DateOnly.FromDateTime(DateTime.Today))
            .When(x => x.PaidOn.HasValue).WithMessage("The payment date cannot be in the future.");
        RuleFor(x => x.Notes).MaximumLength(300);
    }
}

public record PreSchoolStudentDetailDto(
    int Id,
    string AdmissionCode,
    string ChildName,
    DateOnly DateOfBirth,
    string? Gender,
    string? BloodGroup,
    string? FatherName,
    string? MotherName,
    string ParentName,
    string Phone,
    string? EmergencyPhone,
    string? Email,
    string? Address,
    string? GuardianRelation,
    string? Guardian2Name,
    string? Guardian2Relation,
    string? Guardian2Phone,
    decimal? HeightCm,
    decimal? WeightKg,
    int ClassId,
    string ClassName,
    DateOnly JoinedOn,
    decimal MonthlyDiscount,
    string Status,
    DateOnly? EndedOn,
    string? Notes,
    // The class's monthly fee less the discount: what one month costs this child.
    decimal MonthlyFee,
    decimal AdmissionFee,
    bool AdmissionPaid,
    IReadOnlyList<PreSchoolMonthDto> Months,
    IReadOnlyList<PreSchoolReceiptSummaryDto> Receipts,
    string? Section = null,
    // Who referred the child: "Staff" with the teacher or receptionist, "None", or null (admitted before references).
    string? ReferenceType = null,
    int? ReferredByStaffId = null,
    string? ReferredByName = null,
    // The first month this child is charged for: the joining month, or the session start if later.
    DateOnly? FirstFeeMonth = null);

/// <summary>A PreSchool teacher or receptionist who can be named as a child's referrer.</summary>
public record PreSchoolReferrerDto(int Id, string Name, string Role);

public record PreSchoolStudentSaveRequest
{
    public string ChildName { get; init; } = string.Empty;
    public DateOnly DateOfBirth { get; init; }
    public string? Gender { get; init; }
    public string? BloodGroup { get; init; }
    public string? FatherName { get; init; }
    public string? MotherName { get; init; }
    public string ParentName { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public string? EmergencyPhone { get; init; }
    public string? Email { get; init; }
    public string? Address { get; init; }
    public string? GuardianRelation { get; init; }
    public string? Guardian2Name { get; init; }
    public string? Guardian2Relation { get; init; }
    public string? Guardian2Phone { get; init; }
    public decimal? HeightCm { get; init; }
    public decimal? WeightKg { get; init; }
    public int ClassId { get; init; }
    public DateOnly JoinedOn { get; init; }
    public decimal MonthlyDiscount { get; init; }
    public string Status { get; init; } = PreSchoolStudentStatus.Active;
    public DateOnly? EndedOn { get; init; }
    public string? Notes { get; init; }

    /// <summary>"A", "B" … printed on the fee receipt.</summary>
    public string? Section { get; init; }

    /// <summary>"Staff" (with <see cref="ReferredByStaffId"/>) or "None"; required for a new admission.</summary>
    public string? ReferenceType { get; init; }
    public int? ReferredByStaffId { get; init; }
}

public class PreSchoolStudentSaveRequestValidator : AbstractValidator<PreSchoolStudentSaveRequest>
{
    private const string PhonePattern = @"^\+?[0-9 \-]{10,15}$";

    public PreSchoolStudentSaveRequestValidator()
    {
        RuleFor(x => x.ChildName).NotEmpty().WithMessage("Enter the child's name.").MaximumLength(100);
        RuleFor(x => x.DateOfBirth)
            .Must(d => d != default && d <= DateOnly.FromDateTime(DateTime.Today) && d >= DateOnly.FromDateTime(DateTime.Today).AddYears(-10))
            .WithMessage("Check the child's date of birth.");
        RuleFor(x => x.Gender).Must(g => g is null or "" or "Boy" or "Girl").WithMessage("Gender is Boy or Girl.");
        RuleFor(x => x.BloodGroup).MaximumLength(5);
        RuleFor(x => x.FatherName).MaximumLength(100);
        RuleFor(x => x.MotherName).MaximumLength(100);
        RuleFor(x => x.ParentName).NotEmpty().WithMessage("Enter the parent's name.").MaximumLength(100);
        RuleFor(x => x.Phone).NotEmpty().WithMessage("Enter the parent's phone.")
            .Matches(PhonePattern).WithMessage("Enter a 10-digit phone number.");
        RuleFor(x => x.EmergencyPhone).Matches(PhonePattern).When(x => !string.IsNullOrWhiteSpace(x.EmergencyPhone))
            .WithMessage("Enter a 10-digit emergency phone, or leave it empty.");
        RuleFor(x => x.Email).MaximumLength(150).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email))
            .WithMessage("Enter a valid email address, or leave it empty.");
        RuleFor(x => x.Address).NotEmpty().WithMessage("Enter the home address.").MaximumLength(400);
        RuleFor(x => x.GuardianRelation).MaximumLength(30);
        RuleFor(x => x.Guardian2Name).MaximumLength(100);
        RuleFor(x => x.Guardian2Relation).MaximumLength(30);
        RuleFor(x => x.Guardian2Phone).Matches(PhonePattern).When(x => !string.IsNullOrWhiteSpace(x.Guardian2Phone))
            .WithMessage("Enter a 10-digit phone for the second guardian, or leave it empty.");
        RuleFor(x => x.Guardian2Name).NotEmpty().When(x => !string.IsNullOrWhiteSpace(x.Guardian2Phone))
            .WithMessage("Enter the second guardian's name with their phone.");
        // A pre-schooler is roughly 60–140 cm and 5–40 kg; the wider limits only catch typing slips.
        RuleFor(x => x.HeightCm).InclusiveBetween(40, 200).When(x => x.HeightCm.HasValue)
            .WithMessage("Check the height: it is in centimetres.");
        RuleFor(x => x.WeightKg).InclusiveBetween(2, 80).When(x => x.WeightKg.HasValue)
            .WithMessage("Check the weight: it is in kilograms.");
        RuleFor(x => x.ClassId).GreaterThan(0).WithMessage("Pick a class.");
        RuleFor(x => x.JoinedOn).NotEqual(default(DateOnly)).WithMessage("Pick the joining date.")
            .LessThanOrEqualTo(_ => DateOnly.FromDateTime(DateTime.Today).AddMonths(3))
            .WithMessage("The joining date cannot be more than 3 months ahead.");
        RuleFor(x => x.MonthlyDiscount).GreaterThanOrEqualTo(0).WithMessage("The discount cannot be negative.");
        RuleFor(x => x.Status).Must(s => PreSchoolStudentStatus.All.Contains(s))
            .WithMessage("Status is Active, Inactive, Completed or Left.");
        RuleFor(x => x.EndedOn).NotNull().When(x => x.Status != PreSchoolStudentStatus.Active)
            .WithMessage("Give the date the child completed the class or left.");
        RuleFor(x => x).Must(x => x.EndedOn is null || x.EndedOn >= x.JoinedOn)
            .WithMessage("The end date cannot be before the joining date.");
        RuleFor(x => x.Notes).MaximumLength(500);
        RuleFor(x => x.Section).MaximumLength(10);
        RuleFor(x => x.ReferenceType).Must(t => t is null or PreSchoolReferenceTypes.Staff or PreSchoolReferenceTypes.None)
            .WithMessage("Choose who referred the child, or No reference.");
        RuleFor(x => x.ReferredByStaffId).NotNull().GreaterThan(0).When(x => x.ReferenceType == PreSchoolReferenceTypes.Staff)
            .WithMessage("Choose the teacher or receptionist who referred the child.");
    }
}

/// <summary>Money received from a parent: the admission fee, months, or both.</summary>
public record PreSchoolCollectRequest
{
    public bool IncludeAdmission { get; init; }

    /// <summary>When left out, the class's admission fee.</summary>
    public decimal? AdmissionAmount { get; init; }

    /// <summary>The months paid for, as their first day.</summary>
    public IReadOnlyList<DateOnly> Months { get; init; } = [];

    /// <summary>
    /// What is taken for a month when it is less than the month's fee — a
    /// concession for this child. The month counts as paid; the difference is
    /// printed and reported as a concession. Months not listed are charged in full.
    /// </summary>
    public IReadOnlyList<PreSchoolMonthAmount> MonthAmounts { get; init; } = [];

    /// <summary>The receipt's other rows (registration, annual, kit, food…) with the amount taken for each.</summary>
    public IReadOnlyList<PreSchoolChargeRequest> Charges { get; init; } = [];

    public string Mode { get; init; } = "Cash";

    /// <summary>UPI / Paytm reference, or the cheque / DD number.</summary>
    public string? Reference { get; init; }

    /// <summary>Cheque or DD only: its date and the bank it is drawn on.</summary>
    public DateOnly? ChequeDate { get; init; }
    public string? DrawnOn { get; init; }

    /// <summary>A percentage off the receipt's total (e.g. 10 on admission).</summary>
    public decimal? DiscountPercent { get; init; }

    /// <summary>A special offer: a fixed amount off, after the percentage discount.</summary>
    public decimal? SpecialOffer { get; init; }

    /// <summary>What the special offer is, printed beside it ("Opening offer").</summary>
    public string? OfferNote { get; init; }

    /// <summary>When left out, today.</summary>
    public DateOnly? ReceivedOn { get; init; }

    public string? Notes { get; init; }

    /// <summary>
    /// Paying in instalments: what is paid now (the first instalment). Left out
    /// (or the whole total) when paid in full.
    /// </summary>
    public decimal? PaidNow { get; init; }
}

public class PreSchoolCollectRequestValidator : AbstractValidator<PreSchoolCollectRequest>
{
    public PreSchoolCollectRequestValidator()
    {
        RuleFor(x => x).Must(x => x.IncludeAdmission || x.Months.Count > 0 || x.Charges.Any(c => c.Amount > 0))
            .WithMessage("Tick the admission fee, a month, or enter another charge.");
        RuleForEach(x => x.Charges).ChildRules(c =>
        {
            c.RuleFor(x => x.Head).Must(h => PreSchoolChargeHeads.Labels.ContainsKey(h)).WithMessage("Unknown charge on the receipt.");
            c.RuleFor(x => x.Amount).GreaterThanOrEqualTo(0).LessThan(1_000_000).WithMessage("A charge cannot be negative.");
            c.RuleFor(x => x.Note).MaximumLength(60);
        });
        RuleFor(x => x.DiscountPercent).InclusiveBetween(0, 100).When(x => x.DiscountPercent.HasValue)
            .WithMessage("The discount is a percentage from 0 to 100.");
        RuleFor(x => x.SpecialOffer).GreaterThanOrEqualTo(0).When(x => x.SpecialOffer.HasValue)
            .WithMessage("The special offer cannot be negative.");
        RuleFor(x => x.OfferNote).MaximumLength(60);
        RuleFor(x => x.Charges).Must(c => c.Select(x => x.Head).Distinct().Count() == c.Count)
            .WithMessage("Each charge can appear once on a receipt.");
        RuleFor(x => x.Months.Count).LessThanOrEqualTo(24).WithMessage("At most 24 months on one receipt.");
        RuleForEach(x => x.MonthAmounts).ChildRules(m =>
            m.RuleFor(a => a.Amount).GreaterThanOrEqualTo(0).WithMessage("A month's amount cannot be negative."));
        RuleFor(x => x.AdmissionAmount).GreaterThan(0).When(x => x.AdmissionAmount.HasValue)
            .WithMessage("The admission amount must be above zero.");
        RuleFor(x => x.Mode).Must(m => m is "Cash" or "Bank" or "UPI" or "Paytm" or "Cheque" or "DD")
            .WithMessage("Payment mode is Cash, Bank, UPI, Paytm, Cheque or DD.");
        RuleFor(x => x.Reference).NotEmpty().When(x => x.Mode is "UPI" or "Paytm")
            .WithMessage("Enter the UPI or Paytm reference number.").MaximumLength(60);
        RuleFor(x => x.Reference).NotEmpty().When(x => x.Mode is "Cheque" or "DD")
            .WithMessage("Enter the cheque / DD number.");
        RuleFor(x => x.ChequeDate).NotNull().When(x => x.Mode is "Cheque" or "DD")
            .WithMessage("Enter the cheque / DD date.");
        RuleFor(x => x.DrawnOn).NotEmpty().When(x => x.Mode is "Cheque" or "DD")
            .WithMessage("Enter the bank the cheque / DD is drawn on.").MaximumLength(80);
        RuleFor(x => x.ReceivedOn).LessThanOrEqualTo(_ => DateOnly.FromDateTime(DateTime.Today))
            .When(x => x.ReceivedOn.HasValue).WithMessage("The payment date cannot be in the future.");
        RuleFor(x => x.Notes).MaximumLength(300);
        RuleFor(x => x.PaidNow).GreaterThan(0).When(x => x.PaidNow.HasValue)
            .WithMessage("Enter the first instalment received.");
    }
}

/// <summary>The amount taken for one month (its first day).</summary>
public record PreSchoolMonthAmount(DateOnly Month, decimal Amount);

/// <summary>One of the receipt's other rows and the amount taken. <see cref="Note"/> is printed beside "Others".</summary>
public record PreSchoolChargeRequest(string Head, decimal Amount, string? Note = null);

/// <summary>Active, or Inactive from a date (today when left out).</summary>
public record PreSchoolStudentStatusRequest(string Status, DateOnly? On = null);

/// <summary>
/// Corrects a saved receipt: its admission fee (left out to keep it, 0 to remove it)
/// and the full set of other rows it should carry. Payments are never changed.
/// </summary>
public record PreSchoolReceiptCorrectRequest
{
    public decimal? AdmissionAmount { get; init; }
    public IReadOnlyList<PreSchoolChargeRequest> Charges { get; init; } = [];
}

public record PreSchoolReceiptLineDto(string Kind, DateOnly? ForMonth, string Description, decimal Amount, string? ChargeHead = null);

/// <summary>A receipt with everything printed on it.</summary>
public record PreSchoolReceiptDto(
    int Id,
    string ReceiptCode,
    DateOnly ReceivedOn,
    string Mode,
    string? Reference,
    decimal Total,
    string TotalInWords,
    string? Notes,
    bool IsCancelled,
    string? ReceivedBy,
    int StudentId,
    string AdmissionCode,
    string ChildName,
    string ClassName,
    string ParentName,
    string Phone,
    string SchoolName,
    string? SchoolAddress,
    string? SchoolPhone,
    IReadOnlyList<PreSchoolReceiptLineDto> Lines,
    // From the registration, for the printed receipt.
    string? Section = null,
    string? FatherName = null,
    string? MotherName = null,
    string? Address = null,
    DateOnly? ChequeDate = null,
    string? DrawnOn = null,
    // Instalments: what has been received so far, what is left, and each payment.
    decimal Paid = 0,
    decimal Balance = 0,
    string? PaidInWords = null,
    IReadOnlyList<PreSchoolPaymentDto>? Payments = null);

public record PreSchoolPendingRowDto(
    int StudentId,
    string AdmissionCode,
    string ChildName,
    string ClassName,
    string ParentName,
    string Phone,
    IReadOnlyList<DateOnly> Months,
    decimal MonthlyFee,
    decimal AdmissionDue,
    decimal Amount,
    // Still to come on receipts being paid in instalments (included in Amount).
    decimal InstalmentDue = 0);

public record PreSchoolPendingReportDto(
    IReadOnlyList<PreSchoolPendingRowDto> Rows,
    int Children,
    int Months,
    decimal Total);

public record PreSchoolAdmissionRowDto(
    int StudentId,
    string AdmissionCode,
    string ChildName,
    string ClassName,
    string ParentName,
    string Phone,
    DateOnly JoinedOn,
    string Status,
    decimal AdmissionFeeReceived,
    string? Section = null,
    // The admission receipt(s): billed, received so far and still to come.
    decimal Billed = 0,
    decimal Paid = 0,
    decimal Balance = 0,
    DateOnly? DateOfBirth = null);

/// <summary>One month of the year: how many children joined, by class, with the admission fees taken.</summary>
public record PreSchoolAdmissionMonthDto(
    DateOnly Month,
    int Count,
    decimal AdmissionFees,
    IReadOnlyDictionary<string, int> ByClass,
    IReadOnlyList<PreSchoolAdmissionRowDto> Children);

public record PreSchoolAdmissionReportDto(int Year, int Total, decimal AdmissionFees, IReadOnlyList<PreSchoolAdmissionMonthDto> Months,
    DateOnly? From = null, DateOnly? To = null, decimal Billed = 0, decimal Paid = 0, decimal Balance = 0,
    IReadOnlyDictionary<string, int>? ByClass = null);

/// <summary>A child's three ID-card photos, as data URLs; null where none has been taken.</summary>
public record PreSchoolStudentPhotosDto(string? Child, string? Guardian1, string? Guardian2);

/// <summary>A photo as a data URL ("data:image/jpeg;base64,…"), or null to remove it.</summary>
public record PreSchoolPhotoSaveRequest
{
    public string? DataUrl { get; init; }
}

/// <summary>Photos for the ID cards and the landing page's classroom picture.</summary>
public interface IPreSchoolPhotoService
{
    Task<Result<PreSchoolStudentPhotosDto>> GetStudentPhotosAsync(int studentId, CancellationToken ct = default);
    Task<Result<PreSchoolStudentPhotosDto>> SaveStudentPhotoAsync(int studentId, string slot, PreSchoolPhotoSaveRequest request, string? actor, CancellationToken ct = default);

    /// <summary>The landing page's classroom picture, or null while the school has not put one up.</summary>
    Task<(byte[] Data, string ContentType, DateTime UpdatedOn)?> GetSitePhotoAsync(string slot, CancellationToken ct = default);
    Task<Result<DateTime?>> SaveSitePhotoAsync(string slot, PreSchoolPhotoSaveRequest request, string? actor, CancellationToken ct = default);
}

/// <summary>PreSchool admissions, fees and receipts. Nothing here reads a Computer Centre table.</summary>
public interface IPreSchoolStudentService
{
    Task<IReadOnlyList<PreSchoolStudentListItemDto>> ListAsync(string? search, int? classId, string? status, CancellationToken ct = default);

    /// <summary>Marks a child Active or Inactive (PreSchool admin or receptionist). Nothing billed or paid changes.</summary>
    Task<Result<PreSchoolStudentDetailDto>> SetStatusAsync(int id, PreSchoolStudentStatusRequest request, string? actor, CancellationToken ct = default);
    Task<Result<PreSchoolStudentDetailDto>> GetAsync(int id, CancellationToken ct = default);
    Task<Result<PreSchoolStudentDetailDto>> AdmitAsync(PreSchoolStudentSaveRequest request, string? actor, CancellationToken ct = default);
    Task<Result<PreSchoolStudentDetailDto>> UpdateAsync(int id, PreSchoolStudentSaveRequest request, string? actor, CancellationToken ct = default);

    Task<Result<PreSchoolReceiptDto>> CollectAsync(int studentId, PreSchoolCollectRequest request, string? actor, CancellationToken ct = default);
    Task<Result<PreSchoolReceiptDto>> GetReceiptAsync(int receiptId, CancellationToken ct = default);
    Task<Result<PreSchoolReceiptDto>> CancelReceiptAsync(int receiptId, string? actor, CancellationToken ct = default);

    /// <summary>The PreSchool's teachers and receptionists still working: who can be named as a referrer.</summary>
    Task<IReadOnlyList<PreSchoolReferrerDto>> ReferrersAsync(CancellationToken ct = default);

    /// <summary>Emails the receipt (with the parent copy as a PDF, when given) to the guardian's email.</summary>
    Task<Result<PreSchoolReceiptMailResultDto>> EmailReceiptAsync(int receiptId, byte[]? pdf, string? actor, CancellationToken ct = default);

    /// <summary>
    /// The children whose guardian email or phone matches the signed-in parent's,
    /// with their admission details, months, receipts and exam results.
    /// </summary>
    Task<IReadOnlyList<PreSchoolParentChildDto>> ParentChildrenAsync(string? email, string? phone, CancellationToken ct = default);

    /// <summary>A receipt, only if it is for one of the signed-in parent's children.</summary>
    Task<Result<PreSchoolReceiptDto>> ParentReceiptAsync(int receiptId, string? email, string? phone, CancellationToken ct = default);

    /// <summary>
    /// Deletes a receipt entered by mistake, with its lines and payments; its
    /// months are due again. Refused once a reference fee from it has been paid
    /// with an honorarium. The PreSchool admin is alerted.
    /// </summary>
    Task<Result<bool>> DeleteReceiptAsync(int receiptId, string? actor, string? actorRole, CancellationToken ct = default);

    /// <summary>Deletes the latest instalment (2nd, 3rd or 4th) of a receipt, entered by mistake. The PreSchool admin is alerted.</summary>
    Task<Result<PreSchoolReceiptDto>> DeletePaymentAsync(int receiptId, int paymentId, string? actor, string? actorRole, CancellationToken ct = default);

    /// <summary>Corrects a saved receipt's admission fee and other charges; payments stay as recorded. The admin is alerted.</summary>
    Task<Result<PreSchoolReceiptDto>> CorrectReceiptAsync(int receiptId, PreSchoolReceiptCorrectRequest request, string? actor, string? actorRole, CancellationToken ct = default);

    /// <summary>A further instalment against a receipt being paid in parts.</summary>
    Task<Result<PreSchoolReceiptDto>> AddPaymentAsync(int receiptId, PreSchoolPaymentRequest request, string? actor, CancellationToken ct = default);

    /// <summary>Admissions between two dates (by joining date), month by month.</summary>
    Task<Result<PreSchoolAdmissionReportDto>> AdmissionsAsync(DateOnly from, DateOnly to, int? classId, CancellationToken ct = default);

    /// <summary>Children with unpaid months up to this month (and admission fees not taken).</summary>
    /// <param name="upTo">Count unpaid months up to this month (e.g. the month being collected, even if still ahead); left out, up to this month.</param>
    Task<PreSchoolPendingReportDto> PendingAsync(int? classId, int minMonths, DateOnly? upTo = null, CancellationToken ct = default);
}
