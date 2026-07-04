namespace RecruitmentSystem.Application.Features.JobApplications;

public class JobApplicationDto
{
    public Guid Id { get; set; }
    public Guid JobPostingId { get; set; }
    public string? JobPostingTitle { get; set; }
    public Guid ApplicantUserId { get; set; }
    public string? ApplicantName { get; set; }
    public string ResumeUrl { get; set; } = string.Empty;
    public string? CoverLetter { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}
