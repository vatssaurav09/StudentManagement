using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementApi.Data;
using StudentManagementApi.Models;

namespace StudentManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        // Create -->
        [HttpPost]
        public IActionResult CreateStudent(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
            return Ok(student);
        }

        // Get -->

        [HttpGet]
        public IActionResult GetStudent()
        {
            var students = _context.Students.Include(s => s.Enrollments).ToList();

            return Ok(students);
        }

        //  Now Update -->

        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, Student student)
        {
            var data = _context.Students.Find(id);

            if (data == null) return NotFound();

            data.FirstName = student.FirstName;
            data.LastName = student.LastName;
            data.Email = student.Email;
            data.Password = student.Password;
            data.Phone = student.Phone;
            data.Address = student.Address;
            data.DateOfBirth = student.DateOfBirth;

            _context.SaveChanges();
            return Ok(data);
        }

        // Delete ->

        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var data = _context.Students.Find(id);

            if (data == null) return NotFound();

            _context.Students.Remove(data);
            _context.SaveChanges();

            return Ok("Deleted");
        }
    }
}