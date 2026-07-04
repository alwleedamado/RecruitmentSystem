namespace RecruitmentSystem.Application.Features.JobPostings;

public class UpdateJobPostingRequest
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime? ClosingDateUtc { get; set; }
}
