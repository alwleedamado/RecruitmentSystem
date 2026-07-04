using FluentValidation;

namespace RecruitmentSystem.Application.Features.JobApplications;

public class CreateJobApplicationRequestValidator : AbstractValidator<CreateJobApplicationRequest>
{
    public CreateJobApplicationRequestValidator()
    {
        RuleFor(x => x.JobPostingId).NotEmpty();
        RuleFor(x => x.ResumeUrl)
            .NotEmpty().WithMessage("A resume URL is required.")
            .Must(url => Uri.TryCreate(url, UriKind.Absolute, out _))
            .WithMessage("Resume URL must be a valid absolute URL.");
        RuleFor(x => x.CoverLetter).MaximumLength(4000);
    }
}
