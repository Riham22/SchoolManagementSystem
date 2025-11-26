namespace SchoolManagementSystem.Application.Models;

public record DashboardStatisticsDto
{
    public int TotalStudents { get; set; }
    public int TotalTeachers { get; set; }
    public int TotalClasses { get; set; }
    public int TotalDepartments { get; set; }
    public int ActiveAssignments { get; set; }
    public int PendingSubmissions { get; set; }
    public decimal OverallAttendancePercentage { get; set; }
    public List<DepartmentStatsDto> DepartmentStats { get; set; } = new();
}

public record DepartmentStatsDto
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public int StudentCount { get; set; }
    public int TeacherCount { get; set; }
    public int CourseCount { get; set; }
    public decimal AverageAttendance { get; set; }
}

public record TeacherStatisticsDto
{
    public int TeacherId { get; set; }
    public string TeacherName { get; set; } = string.Empty;
    public int TotalClasses { get; set; }
    public int TotalStudents { get; set; }
    public int TotalAssignments { get; set; }
    public int GradedSubmissions { get; set; }
    public int PendingSubmissions { get; set; }
    public decimal AverageGrade { get; set; }
}

public record StudentStatisticsDto
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int TotalClasses { get; set; }
    public int TotalAssignments { get; set; }
    public int SubmittedAssignments { get; set; }
    public int GradedAssignments { get; set; }
    public decimal AverageGrade { get; set; }
    public decimal OverallAttendance { get; set; }
    public List<ClassPerformanceDto> ClassPerformance { get; set; } = new();
}

public record ClassPerformanceDto
{
    public int ClassId { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public decimal AttendancePercentage { get; set; }
    public decimal AverageGrade { get; set; }
    public int AssignmentsCompleted { get; set; }
    public int TotalAssignments { get; set; }
}

public record DepartmentStatisticsDto
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public int TotalStudents { get; set; }
    public int TotalTeachers { get; set; }
    public int TotalCourses { get; set; }
    public int TotalClasses { get; set; }
    public decimal AverageAttendance { get; set; }
    public decimal AverageGrade { get; set; }
    public List<CourseStatsDto> CourseStats { get; set; } = new();
}

public record CourseStatsDto
{
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public int StudentCount { get; set; }
    public int ClassCount { get; set; }
    public decimal AverageAttendance { get; set; }
    public decimal AverageGrade { get; set; }
}