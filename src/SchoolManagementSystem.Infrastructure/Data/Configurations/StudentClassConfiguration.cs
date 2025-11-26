using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagementSystem.Domain.Entities;

namespace SchoolManagementSystem.Infrastructure.Data.Configurations;

public class StudentClassConfiguration : IEntityTypeConfiguration<StudentClass>
{
    public void Configure(EntityTypeBuilder<StudentClass> builder)
    {
        builder.ToTable("StudentClasses");

        builder.HasKey(sc => sc.Id);

        builder.Property(sc => sc.StudentId)
            .IsRequired();

        builder.Property(sc => sc.ClassId)
            .IsRequired();

        builder.Property(sc => sc.EnrollmentDate)
            .IsRequired();

        builder.Property(sc => sc.CreatedDate)
            .IsRequired();

        builder.Property(sc => sc.UpdatedDate)
            .IsRequired();

        builder.Property(sc => sc.IsActive)
            .IsRequired()
            .HasDefaultValue(true);


        builder.HasIndex(sc => new { sc.StudentId, sc.ClassId })
            .IsUnique();

        builder.HasIndex(sc => sc.StudentId);

        builder.HasIndex(sc => sc.ClassId);

        builder.HasIndex(sc => sc.EnrollmentDate);

        builder.HasIndex(sc => sc.IsActive);


        builder.HasOne(sc => sc.Student)
            .WithMany(s => s.StudentClasses)
            .HasForeignKey(sc => sc.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(sc => sc.Class)
            .WithMany(c => c.StudentClasses)
            .HasForeignKey(sc => sc.ClassId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}