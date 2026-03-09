namespace UniversityMenuApp.Models;

public class Student
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";

    public Student (int i,string f,string e)
    {
        Id = i;
        FullName = f;
        Email = e;
    }
}

