using AutoMapper;
using WebApplication13.Database;
using WebApplication13.DTO;
using WebApplication13.Model;

namespace WebApplication13.Service
{
    public class TeacherService
    {
        private readonly IMapper _mapper;
        private readonly TeacherDbContext _DbContext;

        public TeacherService(IMapper mapper , TeacherDbContext DbContext)
        {
            _mapper = mapper;
            _DbContext = DbContext;
        }

        public TeacherResponseDTO CreateTeacher(TeacherRequestDTO responseDTO)
        {
            var teacher = _mapper.Map<Teacher>(responseDTO);
            _DbContext.teacher.Add(teacher);
            _DbContext.SaveChanges();
            return _mapper.Map<TeacherResponseDTO>(teacher);
        }

        public TeacherResponseDTO getbyId(int id)
        {
            var teacherID = _DbContext.teacher.Find(id);
            return _mapper.Map<TeacherResponseDTO>(teacherID);
        }

        public List<TeacherResponseDTO> getAll()
        {
            var teacherList = _DbContext.teacher.ToList();

            return _mapper.Map<List<TeacherResponseDTO>>(teacherList);
        }

        public TeacherResponseDTO Update(int id , TeacherRequestDTO responseDTO)
        {
            var oldTeacher = _DbContext.teacher.Find(id);
            _mapper.Map(responseDTO, oldTeacher);
            _DbContext.SaveChanges();

            return _mapper.Map<TeacherResponseDTO>(oldTeacher);
        }

        public void Delete(int id)
        {
            var TeacherDelete = _DbContext.teacher.Find(id);
            _DbContext.teacher.Remove(TeacherDelete);
            _DbContext.SaveChanges();
        }
    }
}
