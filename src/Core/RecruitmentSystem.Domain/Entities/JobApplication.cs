using RecruitmentSystem.Domain.Common;
using RecruitmentSystem.Domain.Enums;

namespace RecruitmentSystem.Domain.Entities;

public class JobApplication : BaseAuditableEntity
{
    public string ResumeUrl { get; set; } = string.Empty;
    public string? CoverLetter { get; set; }
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;

    public Guid JobPostingId { get; set; }
    public JobPosting? JobPosting { get; set; }

    public Guid ApplicantUserId { get; set; }
    public User? ApplicantUser { get; set; }
}
