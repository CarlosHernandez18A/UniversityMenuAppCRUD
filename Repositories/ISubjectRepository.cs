using UniversityMenuApp.Models;

namespace UniversityMenuApp.Repositories;

public interface ISubjectRepository
{
    List<Subject> LoadSubjects();
}