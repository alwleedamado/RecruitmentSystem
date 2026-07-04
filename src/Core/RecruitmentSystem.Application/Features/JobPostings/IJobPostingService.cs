namespace RecruitmentSystem.Application.Features.JobPostings;

public interface IJobPostingService
{
    Task<IReadOnlyList<JobPostingDto>> GetAllAsync(bool activeOnly, CancellationToken cancellationToken = default);
    Task<JobPostingDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<JobPostingDto> CreateAsync(Guid postedByUserId, CreateJobPostingRequest request, CancellationToken cancellationToken = default);
    Task<JobPostingDto> UpdateAsync(Guid id, UpdateJobPostingRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
