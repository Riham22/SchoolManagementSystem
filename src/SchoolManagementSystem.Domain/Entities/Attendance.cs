using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SchoolManagementSystem.Domain.Enums;

namespace SchoolManagementSystem.Domain.Entities;

public class Attendance : BaseEntity
{
    public int ClassId { get; set; }
    public int StudentId { get; set; }
    public DateOnly Date { get; set; }
    public AttendanceStatus Status { get; set; }
    public int MarkedByTeacherId { get; set; }


    public Class Class { get; set; } = null!;
    public Student Student { get; set; } = null!;
    public Teacher MarkedByTeacher { get; set; } = null!;
}
