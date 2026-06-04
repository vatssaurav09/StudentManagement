using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentManagementApi.Data;
using StudentManagementApi.Models;

namespace StudentManagementApi.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    public class EnrollmentController : ControllerBase
    {
        private readonly AppDbContext _context;
        public EnrollmentController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult AddEnrollment(Enrollment enrollment)
        {
            enrollment.Student = null;

            _context.Enrollments.Add(enrollment);
            _context.SaveChanges();

            return Ok("done hai ji");
        }

        [HttpGet]
        public IActionResult GetEnrollment()
        {
            return Ok(_context.Enrollments.ToList());
        }
    }


}