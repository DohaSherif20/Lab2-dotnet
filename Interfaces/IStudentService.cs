using Lab2Project.Models;
using System.Collections.Generic;

namespace Lab2Project.Interfaces
{
    public interface IStudentService
    {
        List<Student> GetAll();
        Student GetById(int id);
        void Add(Student student);
    }
}