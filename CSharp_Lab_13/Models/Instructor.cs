namespace CSharp_Lab_13.Models
{
    public enum Specializations
    {
        Development,
        Design,
        Business
    }

    public class Instructor
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public Specializations Specialization { get; set; }
        public bool IsActive { get; set; }
        public ICollection<Course> Courses { get; set; } = new HashSet<Course>();
    }
}
