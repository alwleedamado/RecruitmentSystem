using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using RecruitmentSystem.Application.Features.Auth;
using RecruitmentSystem.Application.Features.JobApplications;
using RecruitmentSystem.Application.Features.JobPostings;
using RecruitmentSystem.Application.Features.Users;

namespace RecruitmentSystem.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddAutoMapper(assembly);
        services.AddValidatorsFromAssembly(assembly);

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IJobPostingService, JobPostingService>();
        services.AddScoped<IJobApplicationService, JobApplicationService>();

        return services;
    }
}
