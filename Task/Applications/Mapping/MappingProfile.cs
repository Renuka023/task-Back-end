using AutoMapper;
using Task.Applications.Dtos;
using Task.Domain.Entities;

namespace Task.Applications.Mapping
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<AssetData, AssetDataDto>().ReverseMap();
            CreateMap<Appointment, AppointmentDto>().ReverseMap();
        }
         
    }
}
