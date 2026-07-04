using RecruitmentSystem.Domain.Entities;

namespace RecruitmentSystem.Application.Common.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IUserRepository Users { get; }
    IRepository<JobPosting> JobPostings { get; }
    IRepository<JobApplication> JobApplications { get; }
    IRepository<RefreshToken> RefreshTokens { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
