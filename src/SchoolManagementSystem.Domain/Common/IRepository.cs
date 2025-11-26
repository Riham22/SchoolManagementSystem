using SchoolManagementSystem.Domain.Entities;
using SchoolManagementSystem.Domain.Enums;

namespace SchoolManagementSystem.Domain.Common;

public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(T entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(T entity, CancellationToken cancellationToken = default);
}

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<bool> IsEmailUniqueAsync(string email, CancellationToken cancellationToken = default);
    Task<IEnumerable<User>> GetUsersByRoleAsync(UserRole role, CancellationToken cancellationToken = default);
    Task<IEnumerable<User>> GetUsersWithDetailsAsync(CancellationToken cancellationToken = default);
}

public interface ITeacherRepository : IRepository<Teacher>
{
    Task<Teacher?> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default);
    Task<Teacher?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Teacher>> GetTeachersByDepartmentAsync(int departmentId, CancellationToken cancellationToken = default);
    Task<bool> IsEmployeeIdUniqueAsync(string employeeId, CancellationToken cancellationToken = default);
}

public interface IStudentRepository : IRepository<Student>
{
    Task<Student?> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default);
    Task<Student?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Student>> GetStudentsInClassAsync(int classId, CancellationToken cancellationToken = default);
    Task<bool> IsStudentIdUniqueAsync(string studentId, CancellationToken cancellationToken = default);
}

public interface IDepartmentRepository : IRepository<Department>
{
    Task<bool> IsDepartmentNameUniqueAsync(string name, CancellationToken cancellationToken = default);
    Task<Department?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Department>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default);
}

public interface ICourseRepository : IRepository<Course>
{
    Task<bool> IsCourseCodeUniqueAsync(string code, int? departmentId = null, CancellationToken cancellationToken = default);
    Task<IEnumerable<Course>> GetByDepartmentIdAsync(int departmentId, CancellationToken cancellationToken = default);
    Task<Course?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Course>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default);
}

public interface IClassRepository : IRepository<Class>
{
    Task<IEnumerable<Class>> GetByTeacherIdAsync(int teacherId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Class>> GetByStudentIdAsync(int studentId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Class>> GetActiveClassesAsync(CancellationToken cancellationToken = default);
    Task<bool> IsStudentEnrolledAsync(int studentId, int classId, CancellationToken cancellationToken = default);
    Task<Class?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Class>> GetByCourseIdAsync(int courseId, CancellationToken cancellationToken = default);
}

public interface IStudentClassRepository : IRepository<StudentClass>
{
    Task<StudentClass?> GetByStudentAndClassAsync(int studentId, int classId, CancellationToken cancellationToken = default);
    Task<IEnumerable<StudentClass>> GetByClassIdAsync(int classId, CancellationToken cancellationToken = default);
    Task<IEnumerable<StudentClass>> GetByStudentIdAsync(int studentId, CancellationToken cancellationToken = default);
    Task<int> GetStudentCountInClassAsync(int classId, CancellationToken cancellationToken = default);
}

public interface IAttendanceRepository : IRepository<Attendance>
{
    Task<Attendance?> GetByStudentAndDateAsync(int studentId, int classId, DateOnly date, CancellationToken cancellationToken = default);
    Task<IEnumerable<Attendance>> GetByClassAndDateAsync(int classId, DateOnly date, CancellationToken cancellationToken = default);
    Task<IEnumerable<Attendance>> GetStudentAttendanceAsync(int studentId, int classId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Attendance>> GetClassAttendanceAsync(int classId, DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default);
    Task<Dictionary<int, AttendanceSummary>> GetAttendanceSummaryAsync(int classId, DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default);
}

public interface IAssignmentRepository : IRepository<Assignment>
{
    Task<IEnumerable<Assignment>> GetByClassIdAsync(int classId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Assignment>> GetByTeacherIdAsync(int teacherId, CancellationToken cancellationToken = default);
    Task<Assignment?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Assignment>> GetAssignmentsDueSoonAsync(DateTime dueDate, CancellationToken cancellationToken = default);
}

public interface ISubmissionRepository : IRepository<Submission>
{
    Task<Submission?> GetByStudentAndAssignmentAsync(int studentId, int assignmentId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Submission>> GetByAssignmentIdAsync(int assignmentId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Submission>> GetByStudentIdAsync(int studentId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Submission>> GetGradedSubmissionsAsync(int assignmentId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Submission>> GetUngradedSubmissionsAsync(int assignmentId, CancellationToken cancellationToken = default);
    Task<Submission?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default);
}

public interface INotificationRepository : IRepository<Notification>
{
    Task<IEnumerable<Notification>> GetByRecipientIdAsync(int recipientId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Notification>> GetByRoleAsync(UserRole role, CancellationToken cancellationToken = default);
    Task<IEnumerable<Notification>> GetUnreadNotificationsAsync(int? recipientId, CancellationToken cancellationToken = default);
    Task MarkAsReadAsync(int notificationId, CancellationToken cancellationToken = default);
    Task MarkMultipleAsReadAsync(IEnumerable<int> notificationIds, CancellationToken cancellationToken = default);
}

public record AttendanceSummary(int Present, int Absent, int Late, decimal AttendancePercentage);