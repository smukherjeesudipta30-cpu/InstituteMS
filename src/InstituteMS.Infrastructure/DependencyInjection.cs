using InstituteMS.Application.About;
using InstituteMS.Application.Academics;
using InstituteMS.Application.Attendance;
using InstituteMS.Application.Auth;
using InstituteMS.Application.Chat;
using InstituteMS.Application.Common.Interfaces;
using InstituteMS.Application.Competitions;
using InstituteMS.Application.Dashboard;
using InstituteMS.Application.Documents;
using InstituteMS.Application.Fees;
using InstituteMS.Application.Income;
using InstituteMS.Application.Lookups;
using InstituteMS.Application.Masters;
using InstituteMS.Application.Notifications;
using InstituteMS.Application.Org;
using InstituteMS.Application.Enquiries;
using InstituteMS.Application.Expenses;
using InstituteMS.Application.ExamFees;
using InstituteMS.Application.Exams;
using InstituteMS.Application.Referrals;
using InstituteMS.Application.Reports;
using InstituteMS.Application.Students;
using InstituteMS.Application.TeacherExams;
using InstituteMS.Application.Users;
using InstituteMS.Infrastructure.Documents;
using InstituteMS.Infrastructure.Persistence;
using InstituteMS.Infrastructure.Security;
using InstituteMS.Infrastructure.Services;
using InstituteMS.Infrastructure.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace InstituteMS.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "ConnectionStrings:DefaultConnection is not configured.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
            {
                sql.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(5), errorNumbersToAdd: null);
                sql.CommandTimeout(60);
            }));

        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.Configure<InstituteProfileOptions>(configuration.GetSection(InstituteProfileOptions.SectionName));
        services.Configure<PaymentSettings>(configuration.GetSection(PaymentSettings.SectionName));
        services.Configure<MailOptions>(configuration.GetSection(MailOptions.SectionName));
        services.Configure<AttendanceOptions>(configuration.GetSection(AttendanceOptions.SectionName));
        services.Configure<OrgOptions>(configuration.GetSection(OrgOptions.SectionName));

        services.Configure<CompetitionOptions>(configuration.GetSection(CompetitionOptions.SectionName));

        // Before any context: the value converter on the student password reads it.
        StudentPasswordCipher.Configure(
            configuration[$"{StudentPasswordOptions.SectionName}:{nameof(StudentPasswordOptions.EncryptionKey)}"]);

        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IAboutService, AboutService>();
        services.AddScoped<IStudentService, StudentService>();
        services.AddScoped<IRegistrationCorrectionService, RegistrationCorrectionService>();
        services.AddScoped<IReferralService, ReferralService>();
        services.AddScoped<IExamFeeService, ExamFeeService>();
        services.AddScoped<IHonorariumService, HonorariumService>();
        services.AddScoped<InstituteMS.Application.Holidays.IHolidayService, HolidayService>();
        services.AddScoped<InstituteMS.Application.PreSchool.IPreSchoolMasterService, PreSchoolMasterService>();
        services.AddScoped<InstituteMS.Application.PreSchool.IPreSchoolPublicService, PreSchoolPublicService>();
        services.AddScoped<InstituteMS.Application.PreSchool.IPreSchoolHolidayService, PreSchoolHolidayService>();
        services.AddScoped<InstituteMS.Application.PreSchool.IPreSchoolStudentService, PreSchoolStudentService>();
        services.AddScoped<InstituteMS.Application.PreSchool.IPreSchoolPhotoService, PreSchoolPhotoService>();
        services.AddScoped<InstituteMS.Application.PreSchool.IPreSchoolAttendanceService, PreSchoolAttendanceService>();
        services.AddScoped<InstituteMS.Application.PreSchool.IPreSchoolStoreService, PreSchoolStoreService>();
        services.AddScoped<InstituteMS.Application.PreSchool.IPreSchoolMarkService, PreSchoolMarkService>();
        services.AddScoped<InstituteMS.Application.PreSchool.IPreSchoolFinanceService, PreSchoolFinanceService>();
        services.AddScoped<InstituteMS.Application.PreSchool.IPreSchoolAlertService, PreSchoolAlertService>();
        services.AddScoped<InstituteMS.Application.BankStatements.IBankStatementService, BankStatementService>();
        services.AddScoped<InstituteMS.Application.Careers.ICareerService, CareerService>();
        services.AddScoped<InstituteMS.Application.Analytics.ISiteVisitService, SiteVisitService>();
        services.AddScoped<InstituteMS.Application.Certificates.ICertificateService, CertificateService>();
        services.AddScoped<InstituteMS.Application.Offers.IOfferService, OfferService>();
        services.AddHttpClient<HolidayCalendarFeed>(c => c.Timeout = TimeSpan.FromSeconds(20));
        services.AddScoped<ILookupService, LookupService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<InstituteMS.Application.Birthdays.IBirthdayService, BirthdayService>();
        services.AddScoped<IFeeService, FeeService>();
        services.AddScoped<IIncomeService, IncomeService>();
        services.AddScoped<ITeacherService, TeacherService>();
        services.AddScoped<IReceptionistService, ReceptionistService>();
        services.AddScoped<IOtherIncomeService, OtherIncomeService>();
        services.AddScoped<IStudentMailer, SmtpStudentMailer>();
        services.AddScoped<IBranchService, BranchService>();
        services.AddScoped<ICourseService, CourseService>();
        services.AddScoped<IMarkService, MarkService>();
        services.AddScoped<INoticeService, NoticeService>();
        services.AddScoped<IEnquiryService, EnquiryService>();
        services.AddSingleton<IReceiptPdfGenerator, ReceiptPdfGenerator>();
        services.AddScoped<IReceiptLinkService, ReceiptLinkService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IExpenseService, ExpenseService>();
        services.AddScoped<IExamService, ExamService>();
        services.AddSingleton<AttendanceTokenService>();
        services.AddScoped<IAttendanceService, AttendanceService>();
        services.AddScoped<IOrgService, OrgService>();
        services.AddScoped<IChatService, ChatService>();

        services.AddScoped<ICompetitionService, CompetitionService>();
        services.AddSingleton<IChestCardPdfGenerator, ChestCardPdfGenerator>();
        services.AddScoped<RegistrationNumberService>();
        services.AddScoped<StudentLoginGenerator>();

        services.AddScoped<ITeacherExamService, TeacherExamService>();
        // The default 100s HttpClient timeout is too tight for a free-tier model
        // under load — generating a study guide plus a full question set can
        // genuinely take longer than that with no real problem occurring.
        services.AddHttpClient<IExamQuestionGenerator, AiExamQuestionGenerator>(
            c => c.Timeout = TimeSpan.FromSeconds(240));

        return services;
    }
}
