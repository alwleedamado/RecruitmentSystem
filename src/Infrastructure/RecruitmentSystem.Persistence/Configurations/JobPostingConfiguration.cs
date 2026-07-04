using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecruitmentSystem.Domain.Entities;

namespace RecruitmentSystem.Persistence.Configurations;

public class JobPostingConfiguration : IEntityTypeConfiguration<JobPosting>
{
    public void Configure(EntityTypeBuilder<JobPosting> builder)
    {
        builder.ToTable("JobPostings");

        builder.HasKey(jp => jp.Id);

        builder.Property(jp => jp.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(jp => jp.Description)
            .IsRequired()
            .HasMaxLength(4000);

        builder.Property(jp => jp.Department)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(jp => jp.Location)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasMany(jp => jp.Applications)
            .WithOne(ja => ja.JobPosting)
            .HasForeignKey(ja => ja.JobPostingId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
