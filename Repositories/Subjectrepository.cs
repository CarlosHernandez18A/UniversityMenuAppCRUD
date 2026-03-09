using UniversityMenuApp.Models;

namespace UniversityMenuApp.Repositories;

public class SubjectsRepository : ISubjectRepository
{
    private static readonly List<Subject> subjects = new()
    {
        new Subject { Id = 1, Name = "Programación I", TeacherName = "Mario Perez" },
        new Subject { Id = 2, Name = "Base de Datos", TeacherName = "Ana Lopez" },
        new Subject { Id = 3, Name = "Matemática", TeacherName = "Luis Medina" }
    };

    public List<Subject> LoadSubjects()
    {
        return subjects;
    }
}