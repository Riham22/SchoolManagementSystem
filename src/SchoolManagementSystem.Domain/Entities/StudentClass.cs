using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Domain.Entities;

public class StudentClass : BaseEntity
{
    public int StudentId { get; set; }
    public int ClassId { get; set; }
    public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;


    public Student Student { get; set; } = null!;
    public Class Class { get; set; } = null!;
}

