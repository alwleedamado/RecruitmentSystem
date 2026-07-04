using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecruitmentSystem.Application.Common.Extensions;
using RecruitmentSystem.Application.Common.Interfaces;
using RecruitmentSystem.Application.Features.JobPostings;

namespace RecruitmentSystem.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class JobPostingsController : ControllerBase
{
    private readonly IJobPostingService _jobPostingService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IValidator<CreateJobPostingRequest> _createValidator;
    private readonly IValidator<UpdateJobPostingRequest> _updateValidator;

    public JobPostingsController(
        IJobPostingService jobPostingService,
        ICurrentUserService currentUserService,
        IValidator<CreateJobPostingRequest> createValidator,
        IValidator<UpdateJobPostingRequest> updateValidator)
    {
        _jobPostingService = jobPostingService;
        _currentUserService = currentUserService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    /// <summary>Lists job postings. Any authenticated user can view; pass activeOnly=false to include closed postings.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<JobPostingDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<JobPostingDto>>> GetAll([FromQuery] bool activeOnly = true, CancellationToken cancellationToken = default)
    {
        var postings = await _jobPostingService.GetAllAsync(activeOnly, cancellationToken);
        return Ok(postings);
    }

    /// <summary>Gets a single job posting by id.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(JobPostingDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<JobPostingDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var posting = await _jobPostingService.GetByIdAsync(id, cancellationToken);
        return Ok(posting);
    }

    /// <summary>Creates a new job posting. HR or Admin only.</summary>
    [HttpPost]
    [Authorize(Policy = "AdminOrHR")]
    [ProducesResponseType(typeof(JobPostingDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<JobPostingDto>> Create(CreateJobPostingRequest request, CancellationToken cancellationToken)
    {
        await _createValidator.ValidateAndThrowDomainAsync(request, cancellationToken);

        var postedByUserId = _currentUserService.UserId!.Value;
        var posting = await _jobPostingService.CreateAsync(postedByUserId, request, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = posting.Id }, posting);
    }

    /// <summary>Updates an existing job posting. HR or Admin only.</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = "AdminOrHR")]
    [ProducesResponseType(typeof(JobPostingDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<JobPostingDto>> Update(Guid id, UpdateJobPostingRequest request, CancellationToken cancellationToken)
    {
        await _updateValidator.ValidateAndThrowDomainAsync(request, cancellationToken);
        var posting = await _jobPostingService.UpdateAsync(id, request, cancellationToken);
        return Ok(posting);
    }

    /// <summary>Deletes a job posting. HR or Admin only.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "AdminOrHR")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _jobPostingService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
