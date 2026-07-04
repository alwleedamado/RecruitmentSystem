using RecruitmentSystem.Domain.Common;
using RecruitmentSystem.Domain.Enums;

namespace RecruitmentSystem.Domain.Entities;

public class User : BaseAuditableEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Applicant;
    public bool IsActive { get; set; } = true;

    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public ICollection<JobPosting> PostedJobs { get; set; } = new List<JobPosting>();
    public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();

    public string FullName => $"{FirstName} {LastName}".Trim();
}
