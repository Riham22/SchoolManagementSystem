using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagementSystem.Domain.Entities;
using SchoolManagementSystem.Domain.Enums;

namespace SchoolManagementSystem.Infrastructure.Data.Configurations;

public class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
{
    public void Configure(EntityTypeBuilder<Attendance> builder)
    {
        builder.ToTable("Attendances");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.ClassId)
            .IsRequired();

        builder.Property(a => a.StudentId)
            .IsRequired();

        builder.Property(a => a.Date)
            .IsRequired();

        builder.Property(a => a.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(a => a.MarkedByTeacherId)
            .IsRequired();

        builder.Property(a => a.CreatedDate)
            .IsRequired();

        builder.Property(a => a.UpdatedDate)
            .IsRequired();

        builder.Property(a => a.IsActive)
            .IsRequired()
            .HasDefaultValue(true);


        builder.HasIndex(a => new { a.StudentId, a.ClassId, a.Date })
            .IsUnique();

        builder.HasIndex(a => a.ClassId);

        builder.HasIndex(a => a.StudentId);

        builder.HasIndex(a => a.Date);

        builder.HasIndex(a => a.Status);

        builder.HasIndex(a => a.MarkedByTeacherId);

        builder.HasIndex(a => a.IsActive);


        builder.HasOne(a => a.Class)
            .WithMany(c => c.Attendances)
            .HasForeignKey(a => a.ClassId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.Student)
            .WithMany(s => s.Attendances)
            .HasForeignKey(a => a.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.MarkedByTeacher)
            .WithMany(t => t.MarkedAttendances)
            .HasForeignKey(a => a.MarkedByTeacherId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}