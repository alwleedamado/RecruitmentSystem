namespace RecruitmentSystem.Application.Features.JobApplications;

public class UpdateJobApplicationStatusRequest
{
    // String so it can carry a friendly validation message; mapped to the enum in the service
    public string Status { get; set; } = string.Empty;
}
