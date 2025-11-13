using CourseService.Models;

namespace CourseService.Services;

public class CourseRepository
{
    private readonly List<Course> _courses = new()
    {
        new() { Id = 1, Title = ".Net", Instructor = "Prakash ", Credits = 4 },
        new() { Id = 2, Title = "Java", Instructor = "Suraj", Credits = 3 },
        new() { Id = 3, Title = "Data Structures", Instructor = "Samith", Credits = 4 }
    };

    public IEnumerable<Course> GetAll() => _courses;

    public Course? GetById(int id) => _courses.FirstOrDefault(c => c.Id == id);
}
