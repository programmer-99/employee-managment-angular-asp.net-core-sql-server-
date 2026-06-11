using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly AppDbContext _context;

    public EmployeesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetEmployees()
    {
        var employees = await _context.Employees
            .Include(employee => employee.Role)
            .Include(employee => employee.Department)
            .Include(employee => employee.Designation)
            .Where(employee => !employee.IsDeleted)
            .OrderBy(employee => employee.FirstName)
            .Select(employee => new
            {
                employee.EmployeeId,
                employee.FirstName,
                employee.LastName,
                employee.Email,
                employee.PhoneNumber,
                employee.RoleId,
                RoleName = employee.Role == null ? "" : employee.Role.RoleName,
                employee.DepartmentId,
                DepartmentName = employee.Department == null ? "" : employee.Department.DepartmentName,
                employee.DesignationId,
                DesignationName = employee.Designation == null ? "" : employee.Designation.DesignationName,
                employee.DateOfBirth,
                employee.Gender,
                employee.Address,
                employee.JoiningDate,
                employee.Salary,
                employee.IsActive
            })
            .ToListAsync();

        return Ok(employees);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetEmployee(int id)
    {
        var employee = await _context.Employees
            .Include(item => item.Role)
            .Include(item => item.Department)
            .Include(item => item.Designation)
            .FirstOrDefaultAsync(item => item.EmployeeId == id && !item.IsDeleted);

        if (employee == null)
        {
            return NotFound();
        }

        return Ok(new
        {
            employee.EmployeeId,
            employee.FirstName,
            employee.LastName,
            employee.Email,
            employee.PhoneNumber,
            employee.RoleId,
            RoleName = employee.Role == null ? "" : employee.Role.RoleName,
            employee.DepartmentId,
            DepartmentName = employee.Department == null ? "" : employee.Department.DepartmentName,
            employee.DesignationId,
            DesignationName = employee.Designation == null ? "" : employee.Designation.DesignationName,
            employee.DateOfBirth,
            employee.Gender,
            employee.Address,
            employee.JoiningDate,
            employee.Salary,
            employee.IsActive
        });
    }

    [HttpPost]
    public async Task<ActionResult<Employee>> CreateEmployee(Employee employee)
    {
        var designationIsValid = await _context.Designations.AnyAsync(designation =>
            designation.DesignationId == employee.DesignationId &&
            designation.DepartmentId == employee.DepartmentId);

        if (!designationIsValid)
        {
            return BadRequest("Designation does not belong to selected department.");
        }

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetEmployee), new { id = employee.EmployeeId }, new { employee.EmployeeId });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEmployee(int id, Employee employee)
    {
        if (id != employee.EmployeeId)
        {
            return BadRequest("Employee id does not match.");
        }

        var existingEmployee = await _context.Employees.AsNoTracking()
            .FirstOrDefaultAsync(item => item.EmployeeId == id && !item.IsDeleted);

        if (existingEmployee == null)
        {
            return NotFound();
        }

        var designationIsValid = await _context.Designations.AnyAsync(designation =>
            designation.DesignationId == employee.DesignationId &&
            designation.DepartmentId == employee.DepartmentId);

        if (!designationIsValid)
        {
            return BadRequest("Designation does not belong to selected department.");
        }

        if (string.IsNullOrWhiteSpace(employee.PasswordHash))
        {
            employee.PasswordHash = existingEmployee.PasswordHash;
        }

        employee.CreatedDate = existingEmployee.CreatedDate;
        employee.IsDeleted = existingEmployee.IsDeleted;
        employee.UpdatedDate = DateTime.Now;
        _context.Entry(employee).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPatch("{id}/self")]
    public async Task<IActionResult> UpdateOwnProfile(int id, EmployeeSelfUpdateRequest request)
    {
        var employee = await _context.Employees.FindAsync(id);

        if (employee == null || employee.IsDeleted)
        {
            return NotFound();
        }

        employee.PhoneNumber = request.PhoneNumber;
        employee.Address = request.Address;
        employee.UpdatedDate = DateTime.Now;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEmployee(int id)
    {
        var employee = await _context.Employees.FindAsync(id);

        if (employee == null)
        {
            return NotFound();
        }

        employee.IsDeleted = true;
        employee.IsActive = false;
        employee.UpdatedDate = DateTime.Now;
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

public class EmployeeSelfUpdateRequest
{
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
}
