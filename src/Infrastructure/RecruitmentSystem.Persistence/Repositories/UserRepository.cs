using Microsoft.EntityFrameworkCore;
using RecruitmentSystem.Application.Common.Interfaces;
using RecruitmentSystem.Domain.Entities;

namespace RecruitmentSystem.Persistence.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        => await DbSet.SingleOrDefaultAsync(u => u.Email == email, cancellationToken);

    public async Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
        => await DbSet.AnyAsync(u => u.Email == email.Trim().ToLower(), cancellationToken);
}
