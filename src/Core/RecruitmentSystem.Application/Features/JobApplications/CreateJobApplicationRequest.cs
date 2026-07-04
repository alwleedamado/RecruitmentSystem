namespace RecruitmentSystem.Application.Features.JobApplications;

public class CreateJobApplicationRequest
{
    public Guid JobPostingId { get; set; }
    public string ResumeUrl { get; set; } = string.Empty;
    public string? CoverLetter { get; set; }
}
