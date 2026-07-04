using AutoMapper;
using RecruitmentSystem.Application.Features.JobApplications;
using RecruitmentSystem.Application.Features.JobPostings;
using RecruitmentSystem.Application.Features.Users;
using RecruitmentSystem.Domain.Entities;

namespace RecruitmentSystem.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserDto>()
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.ToString()));

        CreateMap<JobPosting, JobPostingDto>()
            .ForMember(dest => dest.PostedByName, opt => opt.MapFrom(src => src.PostedByUser != null ? src.PostedByUser.FullName : null));

        CreateMap<JobApplication, JobApplicationDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.JobPostingTitle, opt => opt.MapFrom(src => src.JobPosting != null ? src.JobPosting.Title : null))
            .ForMember(dest => dest.ApplicantName, opt => opt.MapFrom(src => src.ApplicantUser != null ? src.ApplicantUser.FullName : null));
    }
}
