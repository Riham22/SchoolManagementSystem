namespace SchoolManagementSystem.Domain.Entities;

public class Teacher : BaseEntity
{
    public int UserId { get; set; }
    public string EmployeeId { get; set; } = string.Empty;
    public int? DepartmentId { get; set; }


    public User User { get; set; } = null!;
    public Department? Department { get; set; }
    public ICollection<Class> Classes { get; set; } = new List<Class>();
    public ICollection<Department> HeadedDepartments { get; set; } = new List<Department>();
    public ICollection<Assignment> CreatedAssignments { get; set; } = new List<Assignment>();
    public ICollection<Attendance> MarkedAttendances { get; set; } = new List<Attendance>();
}