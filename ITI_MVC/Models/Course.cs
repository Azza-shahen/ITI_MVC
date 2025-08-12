using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace ITI_MVC.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }=string.Empty;

        public string Description { get; set; } = string.Empty;


        public CourseCategory Category { get; set; }

        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }

        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; }
    }
    public enum CourseCategory
    {
        Programming,
        WebDevelopment,
        DataScience,
        MobileApp,
        DevOps,
        Design
    }

}
