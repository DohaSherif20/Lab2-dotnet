using Microsoft.AspNetCore.Mvc;
using Lab2Project.Models;
using System.Collections.Generic;

namespace Lab2Project.Controllers
{
    public class CourseController : Controller
    {
        static List<Course> courses = new List<Course>();

        public IActionResult Index()
        {
            var courses = new List<Course>
            {
                new Course { Id = 1, Title = "Web Engineering", Hours = 3 },
                new Course { Id = 2, Title = "AI", Hours = 4 },
                new Course { Id = 3, Title = "Networking", Hours = 3 }
            };

            return View(courses);
        }
        public IActionResult Details(int id)
        {
            var course = courses.Find(c => c.Id == id);
            return View(course);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Course course)
        {
            courses.Add(course);
            return RedirectToAction("Index");
        }
    }
}