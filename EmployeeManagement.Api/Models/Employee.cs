namespace EmployeeManagement.Api.Models;

public class Employee
{
    public int EmployeeId { get; set; }

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string PasswordHash { get; set; } = string.Empty;

    public int RoleId { get; set; }
    public int DepartmentId { get; set; }
    public int DesignationId { get; set; }

    public DateOnly? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? Address { get; set; }
    public DateOnly JoiningDate { get; set; }
    public decimal? Salary { get; set; }

    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime? UpdatedDate { get; set; }

    public Role? Role { get; set; }
    public Department? Department { get; set; }
    public Designation? Designation { get; set; }
}
