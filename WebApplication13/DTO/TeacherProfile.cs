using AutoMapper;
using WebApplication13.Model;

namespace WebApplication13.DTO
{
    public class TeacherProfile :Profile
    {
        public TeacherProfile()
        {
            CreateMap<TeacherRequestDTO, Teacher>();
            CreateMap<Teacher, TeacherResponseDTO>();
        }
    }
}
