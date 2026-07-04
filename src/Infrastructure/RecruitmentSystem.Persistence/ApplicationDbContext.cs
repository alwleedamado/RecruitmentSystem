using System.Reflection;
using Microsoft.EntityFrameworkCore;
using RecruitmentSystem.Domain.Entities;

namespace RecruitmentSystem.Persistence;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>          
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
   // public DbSet<JobPosting> JobPostings => Set<JobPosting>();
   // public DbSet<JobApplication> JobApplications => Set<JobApplication>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Loads every IEntityTypeConfiguration<T> found in this assembly
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        base.OnModelCreating(modelBuilder);
    }
}
