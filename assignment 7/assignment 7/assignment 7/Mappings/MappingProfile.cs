using AutoMapper;
using assignment_7.DTOs;
using assignment_7.Models;

namespace assignment_7.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
          
            CreateMap<TaskItem, TaskItemDto>()
                .ForMember(dest => dest.OwnerName,
                           opt => opt.MapFrom(src => src.User != null ? src.User.Name : null));

    
            CreateMap<CreateTaskRequest, TaskItem>()
                .ForMember(dest => dest.CreatedAt,
                           opt => opt.MapFrom(_ => DateTime.UtcNow));

            
            CreateMap<UpdateTaskRequest, TaskItem>();

            
            CreateMap(typeof(PagedResult<>), typeof(PagedResult<>));
        }
    }
}