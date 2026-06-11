using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DesignationsController : ControllerBase
{
    private readonly AppDbContext _context;

    public DesignationsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetDesignations()
    {
        var designations = await _context.Designations
            .Include(designation => designation.Department)
            .OrderBy(designation => designation.DesignationName)
            .Select(designation => new
            {
                designation.DesignationId,
                designation.DepartmentId,
                DepartmentName = designation.Department == null ? "" : designation.Department.DepartmentName,
                designation.DesignationName,
                designation.Description,
                designation.IsActive,
                designation.CreatedDate
            })
            .ToListAsync();

        return Ok(designations);
    }

    [HttpGet("by-department/{departmentId}")]
    public async Task<IActionResult> GetDesignationsByDepartment(int departmentId)
    {
        var designations = await _context.Designations
            .Where(designation => designation.DepartmentId == departmentId)
            .OrderBy(designation => designation.DesignationName)
            .Select(designation => new
            {
                designation.DesignationId,
                designation.DepartmentId,
                designation.DesignationName,
                designation.Description,
                designation.IsActive,
                designation.CreatedDate
            })
            .ToListAsync();

        return Ok(designations);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetDesignation(int id)
    {
        var designation = await _context.Designations
            .Include(item => item.Department)
            .Where(item => item.DesignationId == id)
            .Select(item => new
            {
                item.DesignationId,
                item.DepartmentId,
                DepartmentName = item.Department == null ? "" : item.Department.DepartmentName,
                item.DesignationName,
                item.Description,
                item.IsActive,
                item.CreatedDate
            })
            .FirstOrDefaultAsync();

        if (designation == null)
        {
            return NotFound();
        }

        return Ok(designation);
    }

    [HttpPost]
    public async Task<ActionResult<Designation>> CreateDesignation(Designation designation)
    {
        var departmentExists = await _context.Departments.AnyAsync(department => department.DepartmentId == designation.DepartmentId);

        if (!departmentExists)
        {
            return BadRequest("Department does not exist.");
        }

        _context.Designations.Add(designation);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetDesignation), new { id = designation.DesignationId }, new { designation.DesignationId });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateDesignation(int id, Designation designation)
    {
        if (id != designation.DesignationId)
        {
            return BadRequest("Designation id does not match.");
        }

        _context.Entry(designation).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDesignation(int id)
    {
        var designation = await _context.Designations.FindAsync(id);

        if (designation == null)
        {
            return NotFound();
        }

        _context.Designations.Remove(designation);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
