using StudentService.Models;

namespace StudentService.Services;

public class EnrollmentRepository
{
    private readonly List<Enrollment> _enrollments = new();

    public IEnumerable<Enrollment> GetAll() => _enrollments;

    public Enrollment Add(Enrollment e)
    {
        e.Id = _enrollments.Count + 1;
        _enrollments.Add(e);
        return e;
    }
}
