using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagementSystem.Domain.Entities;

namespace SchoolManagementSystem.Infrastructure.Data.Configurations;

public class SubmissionConfiguration : IEntityTypeConfiguration<Submission>
{
    public void Configure(EntityTypeBuilder<Submission> builder)
    {
        builder.ToTable("Submissions");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.AssignmentId)
            .IsRequired();

        builder.Property(s => s.StudentId)
            .IsRequired();

        builder.Property(s => s.SubmittedDate)
            .IsRequired();

        builder.Property(s => s.FileUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(s => s.Grade)
            .HasPrecision(5, 2);

        builder.Property(s => s.GradedByTeacherId)
            .IsRequired(false);

        builder.Property(s => s.Remarks)
            .HasMaxLength(500);

        builder.Property(s => s.CreatedDate)
            .IsRequired();

        builder.Property(s => s.UpdatedDate)
            .IsRequired();

        builder.Property(s => s.IsActive)
            .IsRequired()
            .HasDefaultValue(true);


        builder.HasIndex(s => new { s.StudentId, s.AssignmentId })
            .IsUnique();

        builder.HasIndex(s => s.AssignmentId);

        builder.HasIndex(s => s.StudentId);

        builder.HasIndex(s => s.SubmittedDate);

        builder.HasIndex(s => s.GradedByTeacherId);

        builder.HasIndex(s => s.IsActive);


        builder.HasOne(s => s.Assignment)
            .WithMany(a => a.Submissions)
            .HasForeignKey(s => s.AssignmentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(s => s.Student)
            .WithMany(st => st.Submissions)
            .HasForeignKey(s => s.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(s => s.GradedByTeacher)
            .WithMany()
            .HasForeignKey(s => s.GradedByTeacherId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}