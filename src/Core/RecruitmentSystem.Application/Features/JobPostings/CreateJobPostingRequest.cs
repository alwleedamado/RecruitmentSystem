namespace RecruitmentSystem.Application.Features.JobPostings;

public class CreateJobPostingRequest
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public DateTime? ClosingDateUtc { get; set; }
}
