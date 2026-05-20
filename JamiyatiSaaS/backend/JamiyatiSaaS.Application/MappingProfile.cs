using AutoMapper;
using JamiyatiSaaS.Application.DTOs;
using JamiyatiSaaS.Domain.Entities;

namespace JamiyatiSaaS.Application;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Donation, DonationDto>();
        CreateMap<DonationItem, DonationItemDto>();
        CreateMap<CreateDonationDto, Donation>();
        CreateMap<CreateDonationItemDto, DonationItem>();
        CreateMap<CreateDonorDto, Donor>();
        CreateMap<CreateAssociationDto, Association>();
        CreateMap<ApplicationUser, UserDto>();
    }
}
