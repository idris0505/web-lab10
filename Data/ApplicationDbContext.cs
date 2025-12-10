using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UniversityPortal.Models;

namespace UniversityPortal.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<UniversityCampus> UniversityCampuses { get; set; }
        public DbSet<Student> Students { get; set; }

        
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);  

        
            builder.Entity<UniversityCampus>().HasData(
                new UniversityCampus { Id = 1, Name = "North Campus" },
                new UniversityCampus { Id = 2, Name = "South Campus" }
            );

          
            builder.Entity<Student>().HasData(
                new Student { Id = 1, Name = "Alice", Address = "101 Street", CampusId = 1 },
                new Student { Id = 2, Name = "Bob", Address = "102 Street", CampusId = 1 },
                new Student { Id = 3, Name = "Charlie", Address = "201 Street", CampusId = 2 }
            );
        }
    }
}