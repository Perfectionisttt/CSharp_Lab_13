using CSharp_Lab_13.Models;
using Microsoft.EntityFrameworkCore;

namespace CSharp_Lab_13.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Course> Courses { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Instructor>()
                .HasData(
                new Instructor
                {
                    Id = Guid.Parse("A1F5C8E4-9D6B-4F7A-B1C2-3D4E5F6789AB"),
                    FirstName = "Ahmed",
                    LastName = "Ali",
                    Email = "AhmedAli@gmail.com",
                    IsActive = true,
                    Specialization = Specializations.Development
                },
                 new Instructor
                 {
                     Id = Guid.Parse("7C2D91F3-45E7-41B8-8F2A-12BC34D56EF0"),
                     FirstName = "Sara",
                     LastName = "Khan",
                     Email = "SaraKhan@gmail.com",
                     IsActive = true,
                     Specialization = Specializations.Business
                 }
                );
        }
    }
}
