using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication13.DTO;
using WebApplication13.Service;

namespace WebApplication13.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly TeacherService _service;
        public TeacherController(TeacherService service)
        {
            _service = service;
        }

        [HttpPost("Create")]
        public IActionResult TeacherCreate(TeacherRequestDTO dto)
        {
            var teacher = _service.CreateTeacher(dto);
            if(teacher !=null)
            {
                return Ok(teacher);
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpGet("All")]
        public IActionResult TeacherGetAll()
        {
            var teacher = _service.getAll();
            if(teacher != null)
            {
                return Ok(teacher);
            }
            else
            {
                return BadRequest();
            }
        }
        [HttpGet("$ID")]
        public IActionResult TeacherGetById(int id)
        {
            var teacherID = _service.getbyId(id);
            if(teacherID != null)
            {
                return Ok(teacherID);
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpDelete]
        public IActionResult TeacherDelete(int id)
        {
            _service.Delete(id);
            return NoContent();
        }

        [HttpPut("Update")]
        public IActionResult TeacherUpdate(int id, TeacherRequestDTO dto)
        {
            var teacher = _service.Update(id, dto);
           if(teacher != null)
            {
                return Ok(teacher);
            }
            else
            {
                return BadRequest();
            }
        }

    }
}
