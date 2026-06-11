namespace EmployeeManagement.Api.Models;

public class Designation
{
    public int DesignationId { get; set; }
    public int DepartmentId { get; set; }
    public string DesignationName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    public Department? Department { get; set; }
}
