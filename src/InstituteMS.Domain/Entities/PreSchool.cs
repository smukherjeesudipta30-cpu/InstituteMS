namespace InstituteMS.Domain.Entities;

/*
 * Avijan PreSchool, run in the same database as the Computer Centre but in
 * tables of its own (all named PreSchool*). Nothing here is read by a Computer
 * Centre screen, and no Computer Centre table is written to by a PreSchool one:
 * the two schools share the sign-in and nothing else of these masters.
 *
 * There is no session or academic year. A child joins a class on any day and
 * moves up when they complete it, so every date belongs to the child, never to
 * a calendar.
 */

/// <summary>Maps to <c>dbo.PreSchoolClass</c> — Pre-Nursery, Nursery, LKG, UKG.</summary>
public class PreSchoolClass
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    /// <summary>Order on every list and the order children move up in.</summary>
    public int SortOrder { get; set; }

    /// <summary>Charged once, when a child is admitted to this class.</summary>
    public decimal AdmissionFee { get; set; }

    /// <summary>Youngest and oldest age for the class in months, checked at admission. Null means no limit.</summary>
    public int? MinAgeMonths { get; set; }
    public int? MaxAgeMonths { get; set; }

    /// <summary>
    /// A class is retired rather than deleted: admissions, marks and receipts
    /// will point at it. A retired class is offered for nothing new.
    /// </summary>
    public bool IsActive { get; set; } = true;

    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }

    public ICollection<PreSchoolSubject> Subjects { get; set; } = [];
    public ICollection<PreSchoolFeeHead> FeeHeads { get; set; } = [];
}

/// <summary>Maps to <c>dbo.PreSchoolSubject</c> — what a class is examined in, with full marks.</summary>
public class PreSchoolSubject
{
    public int Id { get; set; }
    public int ClassId { get; set; }
    public string Name { get; set; } = string.Empty;

    /// <summary>The usual full marks; an exam can still set its own.</summary>
    public int MaxMarks { get; set; } = 100;

    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }

    public PreSchoolClass? Class { get; set; }
}

/// <summary>
/// Maps to <c>dbo.PreSchoolFeeHead</c> — one monthly charge for a class
/// (tuition, books, activity). Every PreSchool fee is monthly; a child's month
/// is the sum of their class's active heads.
/// </summary>
public class PreSchoolFeeHead
{
    public int Id { get; set; }
    public int ClassId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal MonthlyAmount { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }

    public PreSchoolClass? Class { get; set; }
}

/// <summary>
/// Maps to <c>dbo.PreSchoolGradeBand</c> — the grade for a percentage. A
/// percentage takes the band with the highest <see cref="MinPercent"/> it
/// reaches, so the lowest band should start at 0.
/// </summary>
public class PreSchoolGradeBand
{
    public int Id { get; set; }
    public decimal MinPercent { get; set; }
    public string Grade { get; set; } = string.Empty;

    /// <summary>Printed beside the grade on the report card, e.g. "Outstanding".</summary>
    public string? Remark { get; set; }

    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
}

/// <summary>
/// Maps to <c>dbo.PreSchoolSetting</c> — one row (Id 1): the school's own
/// contact details for its home page and receipts, and the shop parents are
/// sent to for uniforms (Avijan does not sell them).
/// </summary>
public class PreSchoolSetting
{
    public int Id { get; set; }
    public string SchoolName { get; set; } = string.Empty;
    public string? Address { get; set; }
    /// <summary>The PreSchool's own number.</summary>
    public string? Phone { get; set; }

    /// <summary>The Champahati office number, shared by the PreSchool and the Computer Centre branch there.</summary>
    public string? OfficePhone { get; set; }

    public string? Email { get; set; }
    public string? MapUrl { get; set; }

    public string? UniformShopName { get; set; }
    public string? UniformShopAddress { get; set; }
    public string? UniformShopPhone { get; set; }
    public string? UniformShopMapUrl { get; set; }

    /// <summary>
    /// The day the Champahati centre opens. Until then (or while it is not set)
    /// both front pages say it is coming soon; from that day the tagline goes.
    /// </summary>
    public DateOnly? OpensOn { get; set; }

    /// <summary>
    /// The first month monthly fees are charged for (its first day): the start of the
    /// session. A child who joined before it is billed from this month, not from the
    /// joining month; one who joins later is billed from the month they join.
    /// </summary>
    public DateOnly? FeesStartMonth { get; set; }

    /// <summary>Starts every PreSchool receipt number, e.g. APS/0001 — one running series.</summary>
    public string ReceiptPrefix { get; set; } = "APS";

    /// <summary>
    /// The centre of the PreSchool's attendance fence. Until it is set, staff
    /// cannot mark attendance: the fence is what makes a mark mean "was here".
    /// </summary>
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }

    /// <summary>How far from that point, in metres, a mark is still accepted.</summary>
    public int GeofenceMetres { get; set; } = 100;

    /// <summary>The referring teacher's or receptionist's share of each admission payment, in percent.</summary>
    public decimal ReferralPercent { get; set; } = 5;

    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
}

/// <summary>
/// Maps to <c>dbo.PreSchoolEnquiry</c> — an admission enquiry sent from the
/// public PreSchool page. Kept apart from the Computer Centre's course
/// enquiries, so neither office sees the other's.
/// </summary>
public class PreSchoolEnquiry
{
    public int Id { get; set; }
    public string ChildName { get; set; } = string.Empty;
    public DateOnly? ChildDateOfBirth { get; set; }
    public string ParentName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }

    /// <summary>The class the parent asked about, as its name; null when they left it to the school.</summary>
    public string? ClassWanted { get; set; }

    public string? Message { get; set; }
    public string? ClientIp { get; set; }
    public DateTime CreatedOn { get; set; }

    /// <summary>Set when the office has called the parent back.</summary>
    public bool IsHandled { get; set; }
    public string? HandledBy { get; set; }
    public DateTime? HandledOn { get; set; }

    // The printed Enquiry Form. ParentName and Phone above are the person to call back.

    /// <summary>"2026-27".</summary>
    public string? Session { get; set; }
    public string? Gender { get; set; }

    public string? MotherName { get; set; }
    public string? MotherOccupation { get; set; }
    public string? MotherPhone { get; set; }
    public string? MotherEmail { get; set; }
    public string? MotherAddress { get; set; }

    public string? FatherName { get; set; }
    public string? FatherOccupation { get; set; }
    public string? FatherPhone { get; set; }
    public string? FatherEmail { get; set; }
    public string? FatherAddress { get; set; }

    public string? GuardianName { get; set; }
    public string? GuardianOccupation { get; set; }
    public string? GuardianPhone { get; set; }
    public string? GuardianAddress { get; set; }

    /// <summary>Comma-separated: Advertisement, Friends, Facebook, Leaflet, Hoardings, Others.</summary>
    public string? HeardFrom { get; set; }

    /// <summary>Website, App or Office (a walk-in typed in by the receptionist).</summary>
    public string? Source { get; set; }
    public string? CreatedBy { get; set; }

    public ICollection<PreSchoolEnquiryFeedback> Feedback { get; set; } = [];
}

/// <summary>
/// Maps to <c>dbo.PreSchoolEnquiryFeedback</c> — one dated note of a talk with
/// the family, printed on the Enquiry Form's "Enquiry Feedback" page.
/// </summary>
public class PreSchoolEnquiryFeedback
{
    public int Id { get; set; }
    public int EnquiryId { get; set; }
    public DateOnly FeedbackOn { get; set; }
    public string Note { get; set; } = string.Empty;
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
}

/// <summary>
/// Maps to <c>dbo.PreSchoolHoliday</c> — a day or run of days the PreSchool is
/// closed, with a notice for parents. The PreSchool's own list: the Computer
/// Centre's holiday list is not read for it, since the two schools close on
/// different days.
/// </summary>
public class PreSchoolHoliday
{
    public int Id { get; set; }
    public DateOnly FromDate { get; set; }

    /// <summary>The last closed day; the same as <see cref="FromDate"/> for a single day.</summary>
    public DateOnly ToDate { get; set; }

    public string Title { get; set; } = string.Empty;
    public string? Note { get; set; }

    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
}

/// <summary>
/// Maps to <c>dbo.PreSchoolPhoto</c> — one picture: a child's or a guardian's
/// (for the ID cards), or the landing page's classroom picture. Kept apart from
/// PreSchoolStudent so lists never load image bytes.
/// </summary>
public class PreSchoolPhoto
{
    public int Id { get; set; }

    /// <summary>Empty for a picture of the school itself (the SmartClass slot).</summary>
    public int? StudentId { get; set; }

    public string Slot { get; set; } = PreSchoolPhotoSlots.Child;
    public string ContentType { get; set; } = "image/jpeg";
    public byte[] Data { get; set; } = [];
    public string? UpdatedBy { get; set; }
    public DateTime UpdatedOn { get; set; }
}

public static class PreSchoolPhotoSlots
{
    public const string Child = "Child";
    public const string Guardian1 = "Guardian1";
    public const string Guardian2 = "Guardian2";
    public const string SmartClass = "SmartClass";

    public static readonly string[] ForStudent = [Child, Guardian1, Guardian2];
}

/// <summary>
/// Maps to <c>dbo.PreSchoolStudent</c> — one child admitted to the PreSchool.
/// Not a Computer Centre student: it never appears in dbo.Students, and the
/// child has no login of their own (the parent signs in instead).
/// </summary>
public class PreSchoolStudent
{
    public int Id { get; set; }

    /// <summary>One running number, shown as e.g. APS-0001.</summary>
    public int AdmissionNo { get; set; }

    public string ChildName { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? BloodGroup { get; set; }

    public string? FatherName { get; set; }
    public string? MotherName { get; set; }

    /// <summary>The parent the school deals with, and whose phone it calls.</summary>
    public string ParentName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? EmergencyPhone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }

    /// <summary>How the parent to contact is related: Father, Mother, Grandparent…</summary>
    public string? GuardianRelation { get; set; }

    /// <summary>The second guardian; with the first, the two who get a pick-up ID card.</summary>
    public string? Guardian2Name { get; set; }
    public string? Guardian2Relation { get; set; }
    public string? Guardian2Phone { get; set; }

    /// <summary>Measured on the day of registration.</summary>
    public decimal? HeightCm { get; set; }
    public decimal? WeightKg { get; set; }

    public int ClassId { get; set; }

    /// <summary>Any day of the year; fees are due from this month on.</summary>
    public DateOnly JoinedOn { get; set; }

    /// <summary>Taken off every month's fee, e.g. for a second child.</summary>
    public decimal MonthlyDiscount { get; set; }

    /// <summary>Active, Completed (finished the class) or Left.</summary>
    public string Status { get; set; } = PreSchoolStudentStatus.Active;

    /// <summary>When the child completed the class or left; fees stop after this month.</summary>
    public DateOnly? EndedOn { get; set; }

    /// <summary>"A", "B" … printed on the fee receipt; set by the office.</summary>
    public string? Section { get; set; }

    /// <summary>"Staff" (see <see cref="ReferredByStaffId"/>) or "None" (walk-in); null for children admitted before references.</summary>
    public string? ReferenceType { get; set; }

    /// <summary>The PreSchool teacher or receptionist who referred the child.</summary>
    public int? ReferredByStaffId { get; set; }

    public string? Notes { get; set; }

    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }

    public PreSchoolClass? Class { get; set; }
    public PreSchoolStaffMember? ReferredBy { get; set; }
    public ICollection<PreSchoolReceipt> Receipts { get; set; } = [];
}

/// <summary>
/// The fee receipt's rows besides the admission fee and the monthly tuition, in
/// the printed order. Part I: Registration, Annual, Activities, LateFee.
/// Part II: Prospectus, AdmissionKit, Food, Transport, Others.
/// </summary>
/// <summary>
/// Maps to <c>dbo.PreSchoolChargeRate</c> — a class's usual amount for one of the
/// Fee Receipt's other rows; filled in when fees are collected, and changeable there.
/// </summary>
public class PreSchoolChargeRate
{
    public int ClassId { get; set; }
    public string Head { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime ModifiedOn { get; set; }
}

public static class PreSchoolChargeHeads
{
    public const string Registration = "Registration";
    public const string Annual = "Annual";
    public const string Activities = "Activities";
    public const string LateFee = "LateFee";
    public const string Prospectus = "Prospectus";
    public const string AdmissionKit = "AdmissionKit";
    public const string Food = "Food";
    public const string Transport = "Transport";
    public const string WinterGarments = "WinterGarments";
    // From the 2027–28 fee chart; printed in the receipt's "Others" row.
    public const string Development = "Development";
    public const string Session = "Session";
    public const string Materials = "Materials";
    public const string Others = "Others";

    /// <summary>Head → the words printed on the receipt.</summary>
    public static readonly IReadOnlyDictionary<string, string> Labels = new Dictionary<string, string>
    {
        [Registration] = "Registration Fee",
        [Annual] = "Annual Charges",
        [Activities] = "Activities Fee",
        [LateFee] = "Late Fee/ Others",
        [Prospectus] = "Prospectus",
        [AdmissionKit] = "Admission Kit",
        [Food] = "Food Charges",
        [Transport] = "Transport Charges",
        [WinterGarments] = "Winter Garments",
        [Development] = "Development Charges",
        [Session] = "Session Charges",
        [Materials] = "Additional Educational Materials",
        [Others] = "Others",
    };
}

public static class PreSchoolStudentStatus
{
    public const string Active = "Active";
    public const string Completed = "Completed";
    public const string Left = "Left";

    /// <summary>Not attending for now, set by the PreSchool admin or receptionist; can be made Active again.</summary>
    public const string Inactive = "Inactive";

    public static readonly string[] All = [Active, Completed, Left, Inactive];
}

/// <summary>
/// Maps to <c>dbo.PreSchoolReceipt</c> — money received from a parent, with its
/// own running receipt number (APS/0001). What it paid for is in its lines.
/// </summary>
public class PreSchoolReceipt
{
    public int Id { get; set; }
    public int ReceiptNo { get; set; }
    public int StudentId { get; set; }
    public DateOnly ReceivedOn { get; set; }

    /// <summary>Cash, UPI, Paytm, Cheque or DD.</summary>
    public string Mode { get; set; } = "Cash";

    /// <summary>The UPI or Paytm transaction reference, or the cheque / DD number.</summary>
    public string? Reference { get; set; }

    /// <summary>For a cheque or DD: its date and the bank it is drawn on.</summary>
    public DateOnly? ChequeDate { get; set; }
    public string? DrawnOn { get; set; }

    public decimal Total { get; set; }
    public string? Notes { get; set; }

    /// <summary>Set when a receipt made in error is cancelled; its months are due again.</summary>
    public bool IsCancelled { get; set; }
    public string? CancelledBy { get; set; }
    public DateTime? CancelledOn { get; set; }

    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }

    public PreSchoolStudent? Student { get; set; }
    public ICollection<PreSchoolReceiptLine> Lines { get; set; } = [];

    /// <summary>
    /// The money actually received against the receipt: one payment when paid
    /// in full, or up to four instalments. <see cref="Total"/> is the bill.
    /// </summary>
    public ICollection<PreSchoolReceiptPayment> Payments { get; set; } = [];
}

/// <summary>
/// Maps to <c>dbo.PreSchoolReceiptPayment</c> — one payment (instalment) against
/// a receipt, with who collected it. Fees count as income on the day paid.
/// </summary>
public class PreSchoolReceiptPayment
{
    /// <summary>An admission package may be paid in at most this many parts.</summary>
    public const int MaxInstalments = 4;

    public int Id { get; set; }
    public int ReceiptId { get; set; }

    /// <summary>1 for the payment made when the receipt was written, then 2, 3, 4.</summary>
    public int InstalmentNo { get; set; }
    public DateOnly PaidOn { get; set; }
    public decimal Amount { get; set; }

    /// <summary>Cash, UPI, Paytm, Cheque or DD.</summary>
    public string Mode { get; set; } = "Cash";
    public string? Reference { get; set; }
    public string? Notes { get; set; }

    /// <summary>The login that took the money.</summary>
    public string? CollectedBy { get; set; }
    public DateTime CreatedOn { get; set; }

    public PreSchoolReceipt? Receipt { get; set; }
}

/// <summary>
/// Maps to <c>dbo.PreSchoolReceiptLine</c> — one amount on a receipt: the
/// admission fee, or one fee head for one month. The amount is kept as charged,
/// so a later fee change never rewrites an old receipt.
/// </summary>
public class PreSchoolReceiptLine
{
    public int Id { get; set; }
    public int ReceiptId { get; set; }

    /// <summary>Admission, Monthly or Charge (one of the receipt's other rows).</summary>
    public string Kind { get; set; } = "Monthly";

    /// <summary>For a Charge: which row of the receipt, one of <see cref="PreSchoolChargeHeads"/>.</summary>
    public string? ChargeHead { get; set; }

    /// <summary>The first of the month paid for; null for the admission fee.</summary>
    public DateOnly? ForMonth { get; set; }

    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }

    public PreSchoolReceipt? Receipt { get; set; }
}

/// <summary>
/// Maps to <c>dbo.PreSchoolStaff</c> — a PreSchool receptionist, teacher or
/// housekeeper on a fixed monthly salary. No percentage, commission or bonus:
/// the Computer Centre's teacher and receptionist pay rules do not apply.
/// </summary>
public class PreSchoolStaffMember
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    /// <summary>Receptionist, Teacher or Housekeeper.</summary>
    public string Role { get; set; } = PreSchoolStaffRoles.Teacher;

    public string? Phone { get; set; }
    public string? Email { get; set; }
    public DateOnly JoinedOn { get; set; }

    /// <summary>The day they left; no salary is due after that month.</summary>
    public DateOnly? LeftOn { get; set; }

    public decimal MonthlySalary { get; set; }
    public string? Notes { get; set; }

    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
}

/// <summary>
/// Maps to <c>dbo.PreSchoolAttendance</c> — one confirmed attendance mark by the
/// PreSchool's receptionist or a teacher. Arrival and departure are two rows;
/// hours come from pairing them, as in the Computer Centre's StaffAttendance,
/// which this is kept apart from.
/// </summary>
public class PreSchoolAttendance
{
    public int Id { get; set; }
    public int StaffId { get; set; }
    public string? StaffName { get; set; }
    public string? StaffRole { get; set; }
    public string? LoginId { get; set; }
    public DateTime ScannedOn { get; set; }
    public DateOnly OnDate { get; set; }

    /// <summary><c>In</c> or <c>Out</c>, decided by the server.</summary>
    public string Direction { get; set; } = "In";

    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public decimal? AccuracyMetres { get; set; }
    public decimal? DistanceMetres { get; set; }
    public DateTime CreatedOn { get; set; }
}

/// <summary>
/// Maps to <c>dbo.PreSchoolAttendanceChallenge</c> — a PreSchool mark waiting for
/// the six-digit code emailed to the staff member. <see cref="MarkedOn"/> becomes
/// the attendance time, so a slow email costs nobody any minutes.
/// </summary>
public class PreSchoolAttendanceChallenge
{
    public int Id { get; set; }
    public int StaffId { get; set; }
    public string? StaffName { get; set; }
    public string? StaffRole { get; set; }
    public string? LoginId { get; set; }
    public DateTime MarkedOn { get; set; }
    public DateOnly OnDate { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public decimal? AccuracyMetres { get; set; }
    public decimal? DistanceMetres { get; set; }

    /// <summary>BCrypt of the six digits — never the digits themselves.</summary>
    public string CodeHash { get; set; } = string.Empty;

    public string? SentToEmail { get; set; }
    public DateTime ExpiresOn { get; set; }
    public int Attempts { get; set; }
    public DateTime? ConsumedOn { get; set; }
    public DateTime CreatedOn { get; set; }
}

/// <summary>
/// Maps to <c>dbo.PreSchoolStoreItem</c> — one thing the PreSchool keeps for a
/// class (tuition kit, school bag, winter garments, prospectus), or for every
/// class when ClassId is empty.
/// Stock is worked out from its movements, never stored.
/// </summary>
/// <summary>What every class keeps in the store, in order (migration 099; new classes get them too).</summary>
public static class PreSchoolStoreItemNames
{
    public static readonly string[] Standard = ["Tuition Kit", "School Bag", "Winter Garments", "Prospectus"];

    /// <summary>Who the kit, garments and prospectus are bought from — and owed to.</summary>
    public const string FranchiseSupplier = "My Chhota School";

    /// <summary>Stock the PreSchool prepares itself: its own cost, never owed to My Chhota School.</summary>
    public const string OwnSupplier = "Avijan PreSchool";

    /// <summary>School bags are prepared by Avijan itself, so their payment does not go to My Chhota School.</summary>
    public static bool MadeInHouse(string item) => string.Equals(item?.Trim(), "School Bag", StringComparison.OrdinalIgnoreCase);

    /// <summary>The Fee Receipt line parents pay a standard item on; the School Bag has none of its own.</summary>
    public static string? ChargeHeadFor(string item) => item switch
    {
        "Tuition Kit" => PreSchoolChargeHeads.AdmissionKit,
        "Winter Garments" => PreSchoolChargeHeads.WinterGarments,
        "Prospectus" => PreSchoolChargeHeads.Prospectus,
        _ => null
    };
}

public class PreSchoolStoreItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? ClassId { get; set; }

    /// <summary>The usual price paid per piece (to My Chhota School); fills in when stock comes in.</summary>
    public decimal? UnitCost { get; set; }

    /// <summary>The Fee Receipt line parents pay this item on, one of <see cref="PreSchoolChargeHeads"/>.</summary>
    public string? ChargeHead { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }

    public PreSchoolClass? Class { get; set; }
    public ICollection<PreSchoolStoreMovement> Movements { get; set; } = [];
}

/// <summary>
/// Maps to <c>dbo.PreSchoolStoreMovement</c> — stock received (<c>In</c>), or
/// one item given to one child (<c>Out</c>).
/// </summary>
/// <summary>
/// Maps to <c>dbo.PreSchoolSupplierPayment</c> — one payment to My Chhota School
/// for store stock, covering any number of deliveries. The income report counts
/// it on the day paid; deliveries less payments is what is still owed.
/// </summary>
public class PreSchoolSupplierPayment
{
    public int Id { get; set; }
    public string Supplier { get; set; } = "My Chhota School";
    public DateOnly PaidOn { get; set; }
    public decimal Amount { get; set; }

    /// <summary>Cash, Bank, UPI or Cheque.</summary>
    public string Mode { get; set; } = "Bank";
    public string? Reference { get; set; }
    public string? Note { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
}

public class PreSchoolStoreMovement
{
    public int Id { get; set; }
    public int ItemId { get; set; }
    public string Kind { get; set; } = "In";
    public int Quantity { get; set; }
    public int? StudentId { get; set; }
    public DateOnly OnDate { get; set; }
    public string? Note { get; set; }

    /// <summary>Stock in only: the price paid per piece. Quantity × UnitCost is a purchase on OnDate.</summary>
    public decimal? UnitCost { get; set; }
    public string? Supplier { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }

    public PreSchoolStoreItem? Item { get; set; }
    public PreSchoolStudent? Student { get; set; }
}

/// <summary>Maps to <c>dbo.PreSchoolExam</c> — one offline exam, held for every class.</summary>
public class PreSchoolExam
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateOnly? HeldOn { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
}

/// <summary>Maps to <c>dbo.PreSchoolMark</c> — one child's mark in one subject of one exam.</summary>
public class PreSchoolMark
{
    public int Id { get; set; }
    public int ExamId { get; set; }
    public int StudentId { get; set; }
    public int SubjectId { get; set; }

    /// <summary>Null while not entered yet, or when absent.</summary>
    public decimal? Marks { get; set; }
    public bool IsAbsent { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime UpdatedOn { get; set; }
}

public static class PreSchoolReferenceTypes
{
    /// <summary>Referred by a PreSchool teacher or receptionist.</summary>
    public const string Staff = "Staff";

    /// <summary>No reference (walk-in): all of the fee stays PreSchool income.</summary>
    public const string None = "None";
}

/// <summary>
/// Maps to <c>dbo.PreSchoolReferralCredit</c> — the referrer's share of one
/// payment on a child's admission receipt. Paid out with the referrer's next
/// salary (<see cref="SalaryPaymentId"/>), as at the Computer Centre.
/// </summary>
public class PreSchoolReferralCredit
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int ReceiptPaymentId { get; set; }
    public int StaffId { get; set; }
    public decimal PaymentAmount { get; set; }
    public decimal Percent { get; set; }
    public decimal Amount { get; set; }
    public DateOnly CreditedOn { get; set; }
    public int? SalaryPaymentId { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }

    public PreSchoolStudent? Student { get; set; }
    public PreSchoolReceiptPayment? ReceiptPayment { get; set; }
    public PreSchoolStaffMember? Staff { get; set; }
    public PreSchoolSalaryPayment? SalaryPayment { get; set; }
}

public static class PreSchoolStaffRoles
{
    public const string Receptionist = "Receptionist";
    public const string Teacher = "Teacher";
    public const string Housekeeper = "Housekeeper";

    public static readonly string[] All = [Receptionist, Teacher, Housekeeper];
}

/// <summary>
/// Maps to <c>dbo.PreSchoolSalaryPayment</c> — one month's salary paid to one
/// staff member. Only one per person per month; the amount is kept as paid.
/// </summary>
public class PreSchoolSalaryPayment
{
    public int Id { get; set; }
    public int StaffId { get; set; }

    /// <summary>The first of the month the salary is for.</summary>
    public DateOnly ForMonth { get; set; }

    public DateOnly PaidOn { get; set; }

    /// <summary>The monthly salary at the time.</summary>
    public decimal Salary { get; set; }

    /// <summary>Days not worked, kept on paper for a housekeeper; entered by the admin.</summary>
    public decimal DaysAbsent { get; set; }

    /// <summary>Taken off for absence; the admin decides the amount.</summary>
    public decimal Deduction { get; set; }

    /// <summary>Salary less deduction, plus any reference fees: what was actually paid.</summary>
    public decimal NetPaid { get; set; }

    /// <summary>Reference fees paid out with this salary (included in <see cref="NetPaid"/>).</summary>
    public decimal ReferralBonus { get; set; }

    /// <summary>Cash, Bank or UPI.</summary>
    public string Mode { get; set; } = "Cash";
    public string? Reference { get; set; }
    public string? Notes { get; set; }

    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }

    public PreSchoolStaffMember? Staff { get; set; }
}

/// <summary>
/// Maps to <c>dbo.PreSchoolExpense</c> — money the PreSchool spent (rent,
/// electricity, materials). Kept apart from the Computer Centre's expenses.
/// Salaries are not entered here; they come from the salary payments.
/// </summary>
public class PreSchoolExpense
{
    public int Id { get; set; }
    public DateOnly SpentOn { get; set; }
    public string Head { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Amount { get; set; }
    public string Mode { get; set; } = "Cash";
    public string? Reference { get; set; }

    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
}
