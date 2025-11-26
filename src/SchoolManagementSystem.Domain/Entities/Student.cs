using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace SchoolManagementSystem.Domain.Entities;

public class Student : BaseEntity
{
    public int UserId { get; set; }
    public string StudentId { get; set; } = string.Empty;
    public DateOnly EnrollmentDate { get; set; }


    public User User { get; set; } = null!;
    public ICollection<StudentClass> StudentClasses { get; set; } = new List<StudentClass>();
    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    public ICollection<Submission> Submissions { get; set; } = new List<Submission>();
}