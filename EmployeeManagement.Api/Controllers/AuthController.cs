using EmployeeManagement.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;

    public AuthController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var employee = await _context.Employees
            .Include(item => item.Role)
            .FirstOrDefaultAsync(item =>
                item.Email == request.Email &&
                item.PasswordHash == request.Password &&
                item.IsActive &&
                !item.IsDeleted);

        if (employee == null)
        {
            return Unauthorized("Invalid email or password.");
        }

        return Ok(new
        {
            employee.EmployeeId,
            employee.FirstName,
            employee.LastName,
            employee.Email,
            Role = employee.Role == null ? "" : employee.Role.RoleName
        });
    }
}

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
