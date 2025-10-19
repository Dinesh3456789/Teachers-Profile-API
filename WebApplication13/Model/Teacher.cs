using System.ComponentModel.DataAnnotations;

namespace WebApplication13.Model
{
    public class Teacher
    {
        [Key]
        public int id { get; set; }
        [Required , MaxLength(20)]
        public string name { get; set; }
        [Required, MaxLength(20)]
        public string Subject { get; set; }
        [Required]
        public int rating { get; set; }
    }
}
