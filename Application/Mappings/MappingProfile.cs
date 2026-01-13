using AutoMapper;
using DsiTelefonRehberiDDD.Domain.Entities;
using DsiTelefonRehberiDDD.Dtos;

namespace DsiTelefonRehberiDDD.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Employee, EmployeeDto>().ReverseMap();
            CreateMap<Department, DepartmentDto>().ReverseMap();
            
        }
    }
}





// CreateMap<Employee , EmployeeDto()>
            // .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.Name))
            // .ForMember(dest => dest.DepartmentId, opt => opt.MapFrom(src => src.Department.Id));