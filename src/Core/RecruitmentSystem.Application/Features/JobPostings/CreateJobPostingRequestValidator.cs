using FluentValidation;

namespace RecruitmentSystem.Application.Features.JobPostings;

public class CreateJobPostingRequestValidator : AbstractValidator<CreateJobPostingRequest>
{
    public CreateJobPostingRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(4000);
        RuleFor(x => x.Department).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Location).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ClosingDateUtc)
            .GreaterThan(DateTime.UtcNow)
            .When(x => x.ClosingDateUtc.HasValue)
            .WithMessage("Closing date must be in the future.");
    }
}
