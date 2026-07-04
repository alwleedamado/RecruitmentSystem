using FluentValidation;
using RecruitmentSystem.Domain.Enums;

namespace RecruitmentSystem.Application.Features.JobApplications;

public class UpdateJobApplicationStatusRequestValidator : AbstractValidator<UpdateJobApplicationStatusRequest>
{
    public UpdateJobApplicationStatusRequestValidator()
    {
        RuleFor(x => x.Status)
            .NotEmpty()
            .Must(status => Enum.TryParse<ApplicationStatus>(status, true, out _))
            .WithMessage("Status must be one of: Pending, UnderReview, Shortlisted, Rejected, Accepted.");
    }
}
