using Lab2Project.Models;
using System.Collections.Generic;

namespace Lab2Project.Interfaces
{
    public interface ICourseService
    {
        List<Course> GetAll();
        Course GetById(int id);
        void Add(Course course);
    }
}