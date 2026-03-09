using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityMenuApp.Models;



namespace UniversityMenuApp.Repositories;

public class StudentsRepository : IStudentRepository
{
    private static readonly List<Student> students = new()
    {
        new Student(1, "Carlos Alberto Hernandez", "carlitosway123@gmail.com"),
        new Student(2, "Carlos Alberto Argueta", "carlitos123@gmail.com"),
        new Student(3, "Carlos Hernandez", "carlitosway@gmail.com")
    };

    public List<Student> LoadStudents()
    {
        return students;
    }
}