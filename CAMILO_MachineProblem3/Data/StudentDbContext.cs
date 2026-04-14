using CAMILO_MachineProblem3.Models;
using Microsoft.EntityFrameworkCore;

namespace CAMILO_MachineProblem2.Data
{
    public class StudentDbContext : DbContext
    {
        public StudentDbContext(DbContextOptions<StudentDbContext> options) : base(options)
        {
        }

        public DbSet<StudentProfile> StudentProfiles { get; set; }
    }
}
