namespace RecruitmentSystem.Application.Features.JobPostings;

public class JobPostingDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime? ClosingDateUtc { get; set; }
    public Guid PostedByUserId { get; set; }
    public string? PostedByName { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
