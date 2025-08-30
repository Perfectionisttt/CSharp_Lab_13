using System.ComponentModel.DataAnnotations;

namespace CSharp_Lab_13.Models
{
    public enum CourseCategory
    {
        Programming,
        Design,
        Marketing
    }

    public class Course
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Course name is required")]
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; }

        [MaxLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Category is required")]
        public CourseCategory Category { get; set; }

        [Required(ErrorMessage = "Start Date is required")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End Date is required")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; }

        // Foreign Key for Instructor
        public Guid InstructorId { get; set; }

        // Navigation property for Instructor
        public Instructor Instructor { get; set; } // This is the navigation property
    }

}
