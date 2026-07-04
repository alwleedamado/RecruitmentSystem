using RecruitmentSystem.Application.Common.Interfaces;
using RecruitmentSystem.Domain.Entities;

namespace RecruitmentSystem.Persistence.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    private IUserRepository? _users;
    private IRepository<JobPosting>? _jobPostings;
    private IRepository<JobApplication>? _jobApplications;
    private IRepository<RefreshToken>? _refreshTokens;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public IUserRepository Users => _users ??= new UserRepository(_context);
    public IRepository<JobPosting> JobPostings => _jobPostings ??= new Repository<JobPosting>(_context);
    public IRepository<JobApplication> JobApplications => _jobApplications ??= new Repository<JobApplication>(_context);
    public IRepository<RefreshToken> RefreshTokens => _refreshTokens ??= new Repository<RefreshToken>(_context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => await _context.SaveChangesAsync(cancellationToken);

    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}
