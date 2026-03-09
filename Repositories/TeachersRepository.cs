using UniversityMenuApp.Models;

namespace UniversityMenuApp.Repositories;

public class TeachersRepository : ITeacherRepository
{
    private static readonly List<Teacher> teachers = new()
    {
        new Teacher { Id = 1, FullName = "Mario Perez", Email = "mario@gmail.com" },
        new Teacher { Id = 2, FullName = "Ana Lopez", Email = "ana@gmail.com" },
        new Teacher { Id = 3, FullName = "Luis Medina", Email = "luis@gmail.com" }
    };

    public List<Teacher> LoadTeachers()
    {
        return teachers;
    }
}