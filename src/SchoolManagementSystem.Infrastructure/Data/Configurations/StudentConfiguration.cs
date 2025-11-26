using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagementSystem.Domain.Entities;

namespace SchoolManagementSystem.Infrastructure.Data.Configurations;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("Students");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.StudentId)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(s => s.UserId)
            .IsRequired();

        builder.Property(s => s.EnrollmentDate)
            .IsRequired();

        builder.Property(s => s.CreatedDate)
            .IsRequired();

        builder.Property(s => s.UpdatedDate)
            .IsRequired();

        builder.Property(s => s.IsActive)
            .IsRequired()
            .HasDefaultValue(true);


        builder.HasIndex(s => s.StudentId)
            .IsUnique();

        builder.HasIndex(s => s.UserId)
            .IsUnique();

        builder.HasIndex(s => s.EnrollmentDate);

        builder.HasIndex(s => s.IsActive);


        builder.HasOne(s => s.User)
            .WithOne(u => u.StudentProfile)
            .HasForeignKey<Student>(s => s.UserId);

        builder.HasMany(s => s.StudentClasses)
            .WithOne(sc => sc.Student)
            .HasForeignKey(sc => sc.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(s => s.Attendances)
            .WithOne(a => a.Student)
            .HasForeignKey(a => a.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(s => s.Submissions)
            .WithOne(sub => sub.Student)
            .HasForeignKey(sub => sub.StudentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}