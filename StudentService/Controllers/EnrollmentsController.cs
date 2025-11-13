using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentService.Models;
using StudentService.Services;

namespace StudentService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentsController : ControllerBase
    {
        private readonly EnrollmentRepository _repo;
        private readonly IHttpClientFactory _httpFactory;

        public EnrollmentsController(EnrollmentRepository repo, IHttpClientFactory httpFactory)
        {
            _repo = repo;
            _httpFactory = httpFactory;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_repo.GetAll());

        [HttpPost]
        public async Task<IActionResult> Enroll(EnrollmentRequest request)
        {
            var client = _httpFactory.CreateClient("CourseService");
            var course = await client.GetFromJsonAsync<Course>($"api/courses/{request.CourseId}");

            if (course == null)
                return BadRequest("Invalid CourseId");

            var enrollment = new Enrollment
            {
                StudentId = request.StudentId,
                StudentName = request.StudentName,
                CourseId = request.CourseId,
                CourseTitle = course.Title
            };

            return Ok(_repo.Add(enrollment));
        }
    }
}
