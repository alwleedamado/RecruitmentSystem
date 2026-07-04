using RecruitmentSystem.Domain.Common;

namespace RecruitmentSystem.Domain.Entities;

public class JobPosting : BaseAuditableEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime? ClosingDateUtc { get; set; }

    public Guid PostedByUserId { get; set; }
    public User? PostedByUser { get; set; }

    public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
}
