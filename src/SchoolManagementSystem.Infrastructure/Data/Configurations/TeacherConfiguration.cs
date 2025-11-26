using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagementSystem.Domain.Entities;

namespace SchoolManagementSystem.Infrastructure.Data.Configurations;

public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
{
    public void Configure(EntityTypeBuilder<Teacher> builder)
    {
        builder.ToTable("Teachers");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.EmployeeId)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(t => t.UserId)
            .IsRequired();

        builder.Property(t => t.DepartmentId)
            .IsRequired(false);

        builder.Property(t => t.CreatedDate)
            .IsRequired();

        builder.Property(t => t.UpdatedDate)
            .IsRequired();

        builder.Property(t => t.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        // Indexes
        builder.HasIndex(t => t.EmployeeId)
            .IsUnique();

        builder.HasIndex(t => t.UserId)
            .IsUnique();

        builder.HasIndex(t => t.DepartmentId);

        builder.HasIndex(t => t.IsActive);


        builder.HasOne(t => t.User)
            .WithOne(u => u.TeacherProfile)
            .HasForeignKey<Teacher>(t => t.UserId);

        builder.HasOne(t => t.Department)
            .WithMany(d => d.Teachers)
            .HasForeignKey(t => t.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(t => t.Classes)
            .WithOne(c => c.Teacher)
            .HasForeignKey(c => c.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(t => t.HeadedDepartments)
            .WithOne(d => d.HeadOfDepartment)
            .HasForeignKey(d => d.HeadOfDepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(t => t.CreatedAssignments)
            .WithOne(a => a.CreatedByTeacher)
            .HasForeignKey(a => a.CreatedByTeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(t => t.MarkedAttendances)
            .WithOne(a => a.MarkedByTeacher)
            .HasForeignKey(a => a.MarkedByTeacherId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}