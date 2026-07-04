using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecruitmentSystem.Domain.Entities;

namespace RecruitmentSystem.Persistence.Configurations;

public class JobApplicationConfiguration : IEntityTypeConfiguration<JobApplication>
{
    public void Configure(EntityTypeBuilder<JobApplication> builder)
    {
        builder.ToTable("JobApplications");

        builder.HasKey(ja => ja.Id);

        builder.Property(ja => ja.ResumeUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(ja => ja.CoverLetter)
            .HasMaxLength(4000);

        builder.Property(ja => ja.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        // A user may only apply once to a given job posting
        builder.HasIndex(ja => new { ja.JobPostingId, ja.ApplicantUserId })
            .IsUnique();
    }
}
