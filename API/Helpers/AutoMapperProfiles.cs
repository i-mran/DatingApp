using API.DTOs;
using API.Entities;
using AutoMapper;
using Entities;
using Extensions;

namespace API.Helpers;

public class AutoMapperProfiles:Profile
{
    public AutoMapperProfiles()
    {
        CreateMap<AppUser,MemberDto>().ForMember(dest=>dest.PhotoUrl,
        opt=>opt.MapFrom(src=>src.Photos.FirstOrDefault(x=>x.IsMain).Url))
        .ForMember(dest=>dest.Age,opt=>opt.MapFrom(src=>src.DateOfBirth.CalculateAge()));
        CreateMap<Photos,PhotosDto>();
        CreateMap<MemberUpdateDto,AppUser>();
        CreateMap<RegisterDto,AppUser>();

    }
}
