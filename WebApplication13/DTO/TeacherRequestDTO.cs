using System.ComponentModel.DataAnnotations;

namespace WebApplication13.DTO
{
    public class TeacherRequestDTO
    {  
        public string name { get; set; }   
        public string Subject { get; set; }
        public int rating { get; set; }
    }
}
