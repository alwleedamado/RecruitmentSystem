namespace RecruitmentSystem.Application.Features.JobApplications;

public interface IJobApplicationService
{
    Task<IReadOnlyList<JobApplicationDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<JobApplicationDto>> GetByApplicantAsync(Guid applicantUserId, CancellationToken cancellationToken = default);
    Task<JobApplicationDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<JobApplicationDto> CreateAsync(Guid applicantUserId, CreateJobApplicationRequest request, CancellationToken cancellationToken = default);
    Task<JobApplicationDto> UpdateStatusAsync(Guid id, UpdateJobApplicationStatusRequest request, CancellationToken cancellationToken = default);
}
