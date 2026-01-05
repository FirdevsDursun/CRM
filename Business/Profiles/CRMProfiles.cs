using AutoMapper;
using Core.Concretes.DTOs;
using Core.Concretes.Entities;
using Core.Concretes.Enums;

namespace Business.Profiles
{
    public class CRMProfiles: Profile
    {
        public CRMProfiles()
        {
            CreateMap<Customer, CustomerListItemDTO>()
                .ForMember(dest => dest.AssignedUserName, opt => opt.MapFrom(src => src.AssignedUser != null ? $"{src.AssignedUser.FirstName} {src.AssignedUser.LastName}" : null
                ))
                .ForMember(dest => dest.ActivitiesCount, opt => opt.MapFrom(src => src.Activities.Count))
                .ForMember(dest => dest.OpportunitiesCount, opt => opt.MapFrom(src => src.Opportunities.Count));

            CreateMap<Lead, LeadListItemDTO>().ForMember(dest => dest.AssignedUserName, opt => opt.MapFrom(src => src.AssignedUser != null ? $"{src.AssignedUser.FirstName} {src.AssignedUser.LastName}" : null
                ));
            CreateMap<LeadCreateDTO, Lead>();
            CreateMap<Lead, LeadDetailDTO>()
                .ForMember(dest => dest.AssignedUserName, opt => opt.MapFrom(src => src.AssignedUser != null ? $"{src.AssignedUser.FirstName} {src.AssignedUser.LastName}" : null
                ));

            CreateMap<CustomerCreateDTO, Customer>();
        }
    }
}
