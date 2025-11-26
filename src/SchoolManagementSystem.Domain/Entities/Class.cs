using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Domain.Entities;

public class Class : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public int CourseId { get; set; }
    public int TeacherId { get; set; }
    public string Semester { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public bool IsActive { get; set; } = true;


    public Course Course { get; set; } = null!;
    public Teacher Teacher { get; set; } = null!;
    public ICollection<StudentClass> StudentClasses { get; set; } = new List<StudentClass>();
    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
}