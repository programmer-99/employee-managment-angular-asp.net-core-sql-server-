using EmployeeManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Designation> Designations => Set<Designation>();
    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>()
            .HasIndex(role => role.RoleName)
            .IsUnique();

        modelBuilder.Entity<Department>()
            .HasIndex(department => department.DepartmentName)
            .IsUnique();

        modelBuilder.Entity<Designation>()
            .HasIndex(designation => new { designation.DepartmentId, designation.DesignationName })
            .IsUnique();

        modelBuilder.Entity<Employee>()
            .HasIndex(employee => employee.Email)
            .IsUnique();

        modelBuilder.Entity<Employee>()
            .Property(employee => employee.Salary)
            .HasPrecision(18, 2);
    }
}
