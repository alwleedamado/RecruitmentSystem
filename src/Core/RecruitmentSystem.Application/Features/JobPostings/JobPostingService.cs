using AutoMapper;
using RecruitmentSystem.Application.Common.Interfaces;
using RecruitmentSystem.Domain.Entities;
using RecruitmentSystem.Domain.Exceptions;

namespace RecruitmentSystem.Application.Features.JobPostings;

public class JobPostingService : IJobPostingService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public JobPostingService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<JobPostingDto>> GetAllAsync(bool activeOnly, CancellationToken cancellationToken = default)
    {
        var postings = activeOnly
            ? await _unitOfWork.JobPostings.FindAsync(p => p.IsActive, cancellationToken)
            : await _unitOfWork.JobPostings.GetAllAsync(cancellationToken);

        return _mapper.Map<IReadOnlyList<JobPostingDto>>(postings);
    }

    public async Task<JobPostingDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var posting = await _unitOfWork.JobPostings.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(JobPosting), id);

        return _mapper.Map<JobPostingDto>(posting);
    }

    public async Task<JobPostingDto> CreateAsync(Guid postedByUserId, CreateJobPostingRequest request, CancellationToken cancellationToken = default)
    {
        var posting = new JobPosting
        {
            Title = request.Title,
            Description = request.Description,
            Department = request.Department,
            Location = request.Location,
            ClosingDateUtc = request.ClosingDateUtc,
            PostedByUserId = postedByUserId,
            IsActive = true
        };

        await _unitOfWork.JobPostings.AddAsync(posting, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<JobPostingDto>(posting);
    }

    public async Task<JobPostingDto> UpdateAsync(Guid id, UpdateJobPostingRequest request, CancellationToken cancellationToken = default)
    {
        var posting = await _unitOfWork.JobPostings.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(JobPosting), id);

        posting.Title = request.Title;
        posting.Description = request.Description;
        posting.Department = request.Department;
        posting.Location = request.Location;
        posting.IsActive = request.IsActive;
        posting.ClosingDateUtc = request.ClosingDateUtc;
        posting.UpdatedAtUtc = DateTime.UtcNow;

        _unitOfWork.JobPostings.Update(posting);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<JobPostingDto>(posting);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var posting = await _unitOfWork.JobPostings.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(JobPosting), id);

        _unitOfWork.JobPostings.Remove(posting);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
