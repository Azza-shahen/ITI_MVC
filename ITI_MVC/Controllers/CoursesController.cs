using Microsoft.AspNetCore.Mvc;
using ITI_MVC.Models;
using ITI_MVC.ViewModels;


namespace ITI_MVC.Controllers
{

    public class CoursesController : Controller
    {

        private List<Course> courses = new List<Course>
    {
        new Course
        {
            Id = 1,
            Name = "Introduction to C# Programming",
            Description = "Learn the fundamentals of C# programming language and .NET framework.",
            Category = CourseCategory.Programming,
            StartDate = new DateTime(2024, 1, 15),
            EndDate = new DateTime(2024, 3, 15),
            IsActive = true
        },
        new Course
        {
            Id = 2,
            Name = "ASP.NET Core MVC Development",
            Description = "Build modern web applications using ASP.NET Core MVC framework.",
            Category = CourseCategory.WebDevelopment,
            StartDate = new DateTime(2024, 2, 1),
            EndDate = new DateTime(2024, 4, 30),
            IsActive = true
        },
        new Course
        {
            Id = 3,
            Name = "Data Science with Python",
            Description = "Explore data analysis, machine learning, and visualization using Python.",
            Category = CourseCategory.DataScience,
            StartDate = new DateTime(2024, 3, 1),
            EndDate = new DateTime(2024, 5, 31),
            IsActive = false
        },
        new Course
        {
            Id = 4,
            Name = "React Native Mobile Development",
            Description = "Create cross-platform mobile applications using React Native.",
            Category = CourseCategory.MobileApp,
            StartDate = new DateTime(2024, 4, 15),
            EndDate = new DateTime(2024, 6, 15),
            IsActive = true
        },
        new Course
        {
            Id = 5,
            Name = "Docker and Kubernetes Fundamentals",
            Description = "Learn containerization and orchestration with Docker and Kubernetes.",
            Category = CourseCategory.DevOps,
            StartDate = new DateTime(2024, 5, 1),
            EndDate = new DateTime(2024, 7, 1),
            IsActive = true
        },
        new Course
        {
            Id = 6,
            Name = "UI/UX Design Principles",
            Description = "Master the principles of user interface and user experience design.",
            Category = CourseCategory.Design,
            StartDate = new DateTime(2024, 1, 10),
            EndDate = new DateTime(2024, 2, 28),
            IsActive = false
        }
    };


        public IActionResult Index(string? category = null)
        {
            if (category != null)
            {
                courses = courses.Where(c => c.Category.ToString().Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            ViewBag.SelectedCategory = category;

            return View(courses);
        }
        public IActionResult GetById(int id)
        {
            var course = courses.FirstOrDefault(c => c.Id == id);
            if (course == null)
            {
                return NotFound();
            }

            var courseVM = new CourseVM
            {
                Name = course.Name,
                Description = course.Description,
                Category = course.Category,
                StartDate = course.StartDate,
                EndDate = course.EndDate
            };

            return View("Details", courseVM);
        }
    }
}

