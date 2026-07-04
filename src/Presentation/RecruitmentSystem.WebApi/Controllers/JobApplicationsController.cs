using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecruitmentSystem.Application.Common.Extensions;
using RecruitmentSystem.Application.Common.Interfaces;
using RecruitmentSystem.Application.Features.JobApplications;
using RecruitmentSystem.Domain.Exceptions;

namespace RecruitmentSystem.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class JobApplicationsController : ControllerBase
{
    private readonly IJobApplicationService _jobApplicationService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IValidator<CreateJobApplicationRequest> _createValidator;
    private readonly IValidator<UpdateJobApplicationStatusRequest> _updateStatusValidator;

    public JobApplicationsController(
        IJobApplicationService jobApplicationService,
        ICurrentUserService currentUserService,
        IValidator<CreateJobApplicationRequest> createValidator,
        IValidator<UpdateJobApplicationStatusRequest> updateStatusValidator)
    {
        _jobApplicationService = jobApplicationService;
        _currentUserService = currentUserService;
        _createValidator = createValidator;
        _updateStatusValidator = updateStatusValidator;
    }

    /// <summary>
    /// Lists job applications. Admin/HR see every application; an Applicant only sees their own.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<JobApplicationDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<JobApplicationDto>>> GetAll(CancellationToken cancellationToken)
    {
        var role = _currentUserService.Role;
        var userId = _currentUserService.UserId!.Value;

        var applications = role is "Admin" or "HR"
            ? await _jobApplicationService.GetAllAsync(cancellationToken)
            : await _jobApplicationService.GetByApplicantAsync(userId, cancellationToken);

        return Ok(applications);
    }

    /// <summary>Gets a single job application. Applicants may only view their own.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(JobApplicationDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<JobApplicationDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var application = await _jobApplicationService.GetByIdAsync(id, cancellationToken);

        var role = _currentUserService.Role;
        var userId = _currentUserService.UserId!.Value;

        if (role == "Applicant" && application.ApplicantUserId != userId)
        {
            throw new ForbiddenAccessException("You may only view your own applications.");
        }

        return Ok(application);
    }

    /// <summary>Submits a new job application. Applicant only.</summary>
    [HttpPost]
    [Authorize(Policy = "ApplicantOnly")]
    [ProducesResponseType(typeof(JobApplicationDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<JobApplicationDto>> Create(CreateJobApplicationRequest request, CancellationToken cancellationToken)
    {
        await _createValidator.ValidateAndThrowDomainAsync(request, cancellationToken);

        var applicantUserId = _currentUserService.UserId!.Value;
        var application = await _jobApplicationService.CreateAsync(applicantUserId, request, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = application.Id }, application);
    }

    /// <summary>Updates the status of a job application (e.g. Shortlisted, Rejected, Accepted). HR or Admin only.</summary>
    [HttpPatch("{id:guid}/status")]
    [Authorize(Policy = "AdminOrHR")]
    [ProducesResponseType(typeof(JobApplicationDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<JobApplicationDto>> UpdateStatus(Guid id, UpdateJobApplicationStatusRequest request, CancellationToken cancellationToken)
    {
        await _updateStatusValidator.ValidateAndThrowDomainAsync(request, cancellationToken);
        var application = await _jobApplicationService.UpdateStatusAsync(id, request, cancellationToken);
        return Ok(application);
    }
}
