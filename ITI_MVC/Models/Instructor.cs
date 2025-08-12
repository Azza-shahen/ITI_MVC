namespace ITI_MVC.Models
{
    public class Instructor
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
        public Specialization Specialization { get; set; }
        public bool IsActive { get; set; }
        public List<Course> Courses { get; set; }=new List<Course>();
    }
}
