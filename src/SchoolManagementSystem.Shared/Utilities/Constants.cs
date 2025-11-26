namespace SchoolManagementSystem.Shared.Utilities;

public static class Constants
{
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Teacher = "Teacher";
        public const string Student = "Student";
    }

    public static class Policies
    {
        public const string RequireAdmin = "RequireAdmin";
        public const string RequireTeacher = "RequireTeacher";
        public const string RequireStudent = "RequireStudent";
        public const string RequireAdminOrTeacher = "RequireAdminOrTeacher";
        public const string RequireTeacherOrStudent = "RequireTeacherOrStudent";
    }

    public static class CacheKeys
    {
        public const string Departments = "departments";
        public const string Courses = "courses";
        public const string Users = "users";
        public const string Classes = "classes";
        public const string Teachers = "teachers";
        public const string Students = "students";
        public const string SystemSettings = "system_settings";

        public static string UserById(int userId) => $"user_{userId}";
        public static string DepartmentById(int departmentId) => $"department_{departmentId}";
        public static string CourseById(int courseId) => $"course_{courseId}";
        public static string ClassById(int classId) => $"class_{classId}";
    }

    public static class CacheDurations
    {
        public static readonly TimeSpan Short = TimeSpan.FromMinutes(5);
        public static readonly TimeSpan Medium = TimeSpan.FromMinutes(30);
        public static readonly TimeSpan Long = TimeSpan.FromHours(1);
        public static readonly TimeSpan VeryLong = TimeSpan.FromHours(24);
    }

    public static class Validation
    {
        public const int MaxNameLength = 100;
        public const int MaxEmailLength = 255;
        public const int MaxDescriptionLength = 1000;
        public const int MaxAddressLength = 500;
        public const int MinPasswordLength = 6;
        public const int MaxPasswordLength = 100;
        public const int MaxPhoneLength = 20;
        public const int MaxEmployeeIdLength = 50;
        public const int MaxStudentIdLength = 50;
        public const int MaxCourseCodeLength = 20;
        public const int MaxCourseNameLength = 200;
        public const int MaxDepartmentNameLength = 100;
        public const int MaxClassNameLength = 100;
        public const int MaxSemesterLength = 20;
        public const int MaxAssignmentTitleLength = 200;
        public const int MaxAssignmentDescriptionLength = 2000;
        public const int MaxRemarksLength = 500;
        public const int MaxNotificationTitleLength = 200;
        public const int MaxNotificationMessageLength = 1000;
        public const int MaxFileNameLength = 255;
        public const int MaxFileUrlLength = 500;
    }

    public static class FileUpload
    {
        public const long MaxFileSize = 10 * 1024 * 1024; // 10MB
        public const long MaxImageSize = 2 * 1024 * 1024; // 2MB
        public static readonly string[] AllowedDocumentExtensions = { ".pdf", ".doc", ".docx", ".txt", ".rtf" };
        public static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };
        public static readonly string[] AllowedAssignmentExtensions = { ".pdf", ".doc", ".docx", ".txt", ".zip", ".rar" };
        public static readonly string[] AllowedExtensions = AllowedDocumentExtensions.Concat(AllowedImageExtensions).Concat(AllowedAssignmentExtensions).Distinct().ToArray();

        public const string UploadPath = "Uploads";
        public const string AssignmentsFolder = "Assignments";
        public const string ProfilePicturesFolder = "ProfilePictures";
        public const string DocumentsFolder = "Documents";
        public const string TempFolder = "Temp";
    }

    public static class Academic
    {
        public static readonly string[] Semesters = { "Fall", "Spring", "Summer", "Winter" };
        public const int MaxCreditsPerCourse = 6;
        public const int MinCreditsPerCourse = 1;
        public const int MaxClassesPerTeacher = 10;
        public const int MaxStudentsPerClass = 50;
        public const int MinPassingGrade = 60;
        public const int MaxGrade = 100;
        public const int MinGrade = 0;

        public static DateOnly GetAcademicYearStart()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            return today.Month >= 8 ? new DateOnly(today.Year, 8, 1) : new DateOnly(today.Year - 1, 8, 1);
        }

        public static DateOnly GetAcademicYearEnd()
        {
            var start = GetAcademicYearStart();
            return start.AddYears(1).AddDays(-1);
        }

        public static string GetCurrentSemester()
        {
            var month = DateTime.Today.Month;
            return month switch
            {
                >= 1 and <= 5 => "Spring",
                >= 6 and <= 7 => "Summer",
                _ => "Fall"
            };
        }
    }

    public static class RegexPatterns
    {
        public const string Email = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        public const string Phone = @"^\+?[1-9]\d{1,14}$";
        public const string EmployeeId = @"^[A-Z]{2,3}\d{3,5}$";
        public const string StudentId = @"^STU\d{6}$";
        public const string CourseCode = @"^[A-Z]{3,4}\d{3}$";
        public const string Password = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{6,}$";
    }

    public static class ErrorCodes
    {
        public const string ValidationError = "VALIDATION_ERROR";
        public const string NotFound = "NOT_FOUND";
        public const string Unauthorized = "UNAUTHORIZED";
        public const string Forbidden = "FORBIDDEN";
        public const string Conflict = "CONFLICT";
        public const string InternalError = "INTERNAL_ERROR";
        public const string BadRequest = "BAD_REQUEST";
        public const string DuplicateEntry = "DUPLICATE_ENTRY";
        public const string InvalidOperation = "INVALID_OPERATION";
        public const string FileUploadError = "FILE_UPLOAD_ERROR";
        public const string DatabaseError = "DATABASE_ERROR";
        public const string NetworkError = "NETWORK_ERROR";
        public const string Timeout = "TIMEOUT";
    }

    public static class Configuration
    {
        public const string DatabaseConnection = "DefaultConnection";
        public const string JwtSettings = "Jwt";
        public const string EmailSettings = "EmailSettings";
        public const string CacheSettings = "Cache";
        public const string FileUploadSettings = "FileUpload";
        public const string CorsPolicy = "AllowSpecificOrigin";
    }

    public static class DefaultValues
    {
        public const int DefaultPageSize = 10;
        public const int MaxPageSize = 100;
        public const string DefaultTimeZone = "UTC";
        public const string DefaultCulture = "en-US";
        public const string DefaultDateFormat = "yyyy-MM-dd";
        public const string DefaultDateTimeFormat = "yyyy-MM-dd HH:mm:ss";
    }
}