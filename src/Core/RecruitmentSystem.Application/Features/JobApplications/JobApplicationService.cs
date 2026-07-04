using AutoMapper;
using RecruitmentSystem.Application.Common.Interfaces;
using RecruitmentSystem.Application.Common.Models;
using RecruitmentSystem.Domain.Entities;
using RecruitmentSystem.Domain.Enums;
using RecruitmentSystem.Domain.Exceptions;

namespace RecruitmentSystem.Application.Features.JobApplications;

public class JobApplicationService : IJobApplicationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IEmailSender _emailSender;

    public JobApplicationService(IUnitOfWork unitOfWork, IMapper mapper, IEmailSender emailSender)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _emailSender = emailSender;
    }

    public async Task<IReadOnlyList<JobApplicationDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var applications = await _unitOfWork.JobApplications.GetAllAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<JobApplicationDto>>(applications);
    }

    public async Task<IReadOnlyList<JobApplicationDto>> GetByApplicantAsync(Guid applicantUserId, CancellationToken cancellationToken = default)
    {
        var applications = await _unitOfWork.JobApplications
            .FindAsync(a => a.ApplicantUserId == applicantUserId, cancellationToken);

        return _mapper.Map<IReadOnlyList<JobApplicationDto>>(applications);
    }

    public async Task<JobApplicationDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var application = await _unitOfWork.JobApplications.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(JobApplication), id);

        return _mapper.Map<JobApplicationDto>(application);
    }

    public async Task<JobApplicationDto> CreateAsync(Guid applicantUserId, CreateJobApplicationRequest request, CancellationToken cancellationToken = default)
    {
        var jobPosting = await _unitOfWork.JobPostings.GetByIdAsync(request.JobPostingId, cancellationToken)
            ?? throw new NotFoundException(nameof(JobPosting), request.JobPostingId);

        if (!jobPosting.IsActive)
        {
            throw new BadRequestException("This job posting is no longer accepting applications.");
        }

        var alreadyApplied = await _unitOfWork.JobApplications.FindAsync(
            a => a.JobPostingId == request.JobPostingId && a.ApplicantUserId == applicantUserId,
            cancellationToken);

        if (alreadyApplied.Any())
        {
            throw new BadRequestException("You have already applied for this job posting.");
        }

        var application = new JobApplication
        {
            JobPostingId = request.JobPostingId,
            ApplicantUserId = applicantUserId,
            ResumeUrl = request.ResumeUrl,
            CoverLetter = request.CoverLetter,
            Status = ApplicationStatus.Pending
        };

        await _unitOfWork.JobApplications.AddAsync(application, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<JobApplicationDto>(application);
    }

    public async Task<JobApplicationDto> UpdateStatusAsync(Guid id, UpdateJobApplicationStatusRequest request, CancellationToken cancellationToken = default)
    {
        var application = await _unitOfWork.JobApplications.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(JobApplication), id);

        var applicant = await _unitOfWork.Users.GetByIdAsync(application.ApplicantUserId, cancellationToken);
        var jobPosting = await _unitOfWork.JobPostings.GetByIdAsync(application.JobPostingId, cancellationToken);

        application.Status = Enum.Parse<ApplicationStatus>(request.Status, true);
        application.UpdatedAtUtc = DateTime.UtcNow;

        _unitOfWork.JobApplications.Update(application);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (applicant is not null && jobPosting is not null)
        {
            var (subject, body) = EmailTemplates.ApplicationStatusChanged(
                applicant.FullName, jobPosting.Title, application.Status.ToString());

            await _emailSender.SendEmailAsync(applicant.Email, subject, body, cancellationToken);
        }

        return _mapper.Map<JobApplicationDto>(application);
    }
}
