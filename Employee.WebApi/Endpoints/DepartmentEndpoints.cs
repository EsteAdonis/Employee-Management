using Employee.WebApi.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Employee.WebApi.Endpoints;

public static class DepartmentEndpoints
{
	public static RouteGroupBuilder MapDepartmentEndpoints(this IEndpointRouteBuilder routes)
	{
		var group = routes.MapGroup("/api/Deparment").WithTags("Deparment");

		group.MapGet("/", async (EmployeeDbContext context, CancellationToken cancellationToken) =>
		{
			try { return Results.Ok(await context.Departments.AsNoTracking().ToListAsync(cancellationToken)); }
			catch (Exception) { return Results.Problem("An error occurred while retrieving departments."); }
		});

		group.MapGet("/{id:int}", async (int id, EmployeeDbContext context, CancellationToken cancellationToken) =>
		{
			try
			{
				var department = await context.Departments.AsNoTracking().FirstOrDefaultAsync(item => item.DepartmentId == id, cancellationToken);
				return department is null ? Results.NotFound($"Department {id} was not found.") : Results.Ok(department);
			}
			catch (Exception) { return Results.Problem("An error occurred while retrieving the department."); }
		});

		group.MapPost("/", async (Department department, EmployeeDbContext context, CancellationToken cancellationToken) =>
		{
			try
			{
				var name = department.DepartName?.Trim();
				if (!string.IsNullOrWhiteSpace(name) && await context.Departments.AnyAsync(item => item.DepartName != null && item.DepartName.Trim().ToLower() == name.ToLower(), cancellationToken))
					return Results.Conflict($"A department named '{name}' already exists.");
				context.Departments.Add(department);
				await context.SaveChangesAsync(cancellationToken);
				return Results.Created($"/api/Deparment/{department.DepartmentId}", department);
			}
			catch (Exception) { return Results.Problem("An error occurred while creating the department."); }
		});

		group.MapPut("/{id:int}", async (int id, Department input, EmployeeDbContext context, CancellationToken cancellationToken) =>
		{
			try
			{
			if (id != input.DepartmentId)
				return Results.BadRequest("The route ID must match DepartmentId.");

			var department = await context.Departments.FindAsync([id], cancellationToken);
			if (department is null)
				return Results.NotFound();
			var name = input.DepartName?.Trim();
			if (!string.IsNullOrWhiteSpace(name) && await context.Departments.AnyAsync(item => item.DepartmentId != id && item.DepartName != null && item.DepartName.Trim().ToLower() == name.ToLower(), cancellationToken))
				return Results.Conflict($"A department named '{name}' already exists.");

			department.DepartName = input.DepartName;
			department.IsActive = input.IsActive;
			await context.SaveChangesAsync(cancellationToken);
			return Results.NoContent();
			}
			catch (Exception) { return Results.Problem("An error occurred while updating the department."); }
		});

		group.MapDelete("/{id:int}", async (int id, EmployeeDbContext context, CancellationToken cancellationToken) =>
		{
			try
			{
			var department = await context.Departments.FindAsync([id], cancellationToken);
			if (department is null)
				return Results.NotFound();

			context.Departments.Remove(department);
			await context.SaveChangesAsync(cancellationToken);
			return Results.NoContent();
			}
			catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 547 })
			{ return Results.Conflict("This department cannot be deleted because it is referenced by a designation."); }
			catch (Exception) { return Results.Problem("An error occurred while deleting the department."); }
		});

		return group;
	}
}
