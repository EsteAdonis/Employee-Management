using Microsoft.EntityFrameworkCore;

namespace Employee.WebApi.Models;

public class EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : DbContext(options)
{
	public DbSet<Employee> Employees {set; get;}
	public DbSet<Department> Departments { get; set; }
	public DbSet<Designation> Designations { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		modelBuilder.Entity<Designation>()
			.HasOne(designation => designation.Department)
			.WithMany()
			.HasForeignKey(designation => designation.DepartmentId)
			.OnDelete(DeleteBehavior.NoAction)
			.HasConstraintName("FK_1");

		modelBuilder.Entity<Employee>()
			.HasOne(employee => employee.Designation)
			.WithMany()
			.HasForeignKey(employee => employee.DesignationId)
			.OnDelete(DeleteBehavior.NoAction)
			.HasConstraintName("FK_2");
	}
}
