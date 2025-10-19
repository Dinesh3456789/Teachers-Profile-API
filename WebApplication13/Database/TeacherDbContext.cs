using Microsoft.EntityFrameworkCore;
using WebApplication13.Model;

namespace WebApplication13.Database
{
    public class TeacherDbContext :DbContext
    {
        public TeacherDbContext(DbContextOptions options):base(options)
        {
            
        }

        public DbSet<Teacher> teacher { get; set; }
    }
}
