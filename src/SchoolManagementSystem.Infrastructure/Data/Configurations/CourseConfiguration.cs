using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagementSystem.Domain.Entities;

namespace SchoolManagementSystem.Infrastructure.Data.Configurations;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.ToTable("Courses");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.Code)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(c => c.Description)
            .HasMaxLength(1000);

        builder.Property(c => c.DepartmentId)
            .IsRequired();

        builder.Property(c => c.Credits)
            .IsRequired();

        builder.Property(c => c.CreatedDate)
            .IsRequired();

        builder.Property(c => c.UpdatedDate)
            .IsRequired();

        builder.Property(c => c.IsActive)
            .IsRequired()
            .HasDefaultValue(true);


        builder.HasIndex(c => c.Code)
            .IsUnique();

        builder.HasIndex(c => c.DepartmentId);

        builder.HasIndex(c => new { c.Code, c.DepartmentId })
            .IsUnique();

        builder.HasIndex(c => c.IsActive);


        builder.HasOne(c => c.Department)
            .WithMany(d => d.Courses)
            .HasForeignKey(c => c.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.Classes)
            .WithOne(cl => cl.Course)
            .HasForeignKey(cl => cl.CourseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}