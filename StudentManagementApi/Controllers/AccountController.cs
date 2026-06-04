using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using StudentManagementApi.Data;
using StudentManagementApi.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


[Route("api/[controller]")]
[ApiController]
public class AccountController : ControllerBase
{
    private string GenerateJwtToken(Student student)
    {
        var claims = new[]
        {
        new Claim(JwtRegisteredClaimNames.Sub, _configuration["Jwt:Subject"]),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        new Claim("Id", student.Id.ToString()),
        new Claim("Email", student.Email ?? string.Empty)
    };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"])
        );

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddHours(4),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;
    public AccountController(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    [HttpPost("register")]

    public IActionResult RegisterStudent(string email, string phone)
    {
        Student student = new Student
        {
            Email = email,
            Phone = phone
        };

        _context.Students.Add(student);
        _context.SaveChanges();

        return Ok("Registered");
    }


    [HttpPost("login")]
    public IActionResult LoginStudent(string email, string password)
    {
        var student = _context.Students.FirstOrDefault(s => s.Email == email && s.Password == password);
        if (student != null)
        {
            string tokenValue = GenerateJwtToken(student);

            return Ok(new { Token = tokenValue, message = "Login successful" });
        }

        return Unauthorized("The student isn't registered earlier!");
    }

    [Authorize]
    [HttpGet("profile")]
    public IActionResult GetProfile()
    {
        return Ok("You are authorized "); 
    }

}