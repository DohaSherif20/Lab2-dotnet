using Microsoft.AspNetCore.Mvc;
using Lab2Project.Models;
using System.Collections.Generic;

namespace Lab2Project.Controllers
{
    public class StudentController : Controller
    {
        static List<Student> students = new List<Student>();

        public IActionResult Index()
        {
            var students = new List<Student>
            {
                new Student { Id = 1, Name = "Ali", Age = 21 },
                new Student { Id = 2, Name = "Sara", Age = 22 },
                new Student { Id = 3, Name = "Doha", Age = 23 }
            };

            return View(students);
        }

        public IActionResult Details(int id)
        {
            var student = students.Find(s => s.Id == id);
            return View(student);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
            students.Add(student);
            return RedirectToAction("Index");
        }
    }
}