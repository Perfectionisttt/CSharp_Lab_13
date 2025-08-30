using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace CSharp_Lab_13.Models
{
    public class CourseVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public CourseCategory Category { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Guid InstructorId { get; set; }

        // 👇 Add this property to fix the error
        public bool IsActive { get; set; }

        public List<SelectListItem> Instructors { get; set; }
        public List<SelectListItem> Categories { get; set; }

    }

}

//public int Id { get; set; }

//[Required]
//public string Name { get; set; }

//[MaxLength(1000)]
//public string Description { get; set; }

//[Required]
//public CourseCategory Category { get; set; }

//[Required]
//[DataType(DataType.Date)]
//public DateTime StartDate { get; set; }

//[Required]
//[DataType(DataType.Date)]
//public DateTime EndDate { get; set; }

//public bool IsActive { get; set; }

//// New properties for handling Instructor
//public Guid InstructorId { get; set; }  // Guid for Instructor ID
////public string InstructorName { get; set; }  // Full Name of the Instructor

//// SelectListItems for dropdowns
////public IEnumerable<SelectListItem> Categories { get; set; }
////public IEnumerable<SelectListItem> Instructors { get; set; }