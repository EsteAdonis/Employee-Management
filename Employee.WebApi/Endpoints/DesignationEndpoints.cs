using Employee.WebApi.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Employee.WebApi.Endpoints;

public static class DesignationEndpoints
{
	public static RouteGroupBuilder MapDesignationEndpoints(this IEndpointRouteBuilder routes)
	{
		var group = routes.MapGroup("/api/Designation").WithTags("Designation");

		group.MapGet("/", async (EmployeeDbContext context, CancellationToken cancellationToken) =>
		{
			try
			{
				var designations = await context.Designations.AsNoTracking().ToListAsync(cancellationToken);
				return Results.Ok(designations);
			}
			catch (Exception)
			{
				return Results.Problem("An error occurred while retrieving designations.");
			}
		});

		group.MapGet("/{id:int}", async (int id, EmployeeDbContext context, CancellationToken cancellationToken) =>
		{
			try
			{
				var designation = await context.Designations.AsNoTracking()
					.FirstOrDefaultAsync(item => item.DesignationId == id, cancellationToken);
				return designation is null
					? Results.NotFound($"Designation {id} was not found.")
					: Results.Ok(designation);
			}
			catch (Exception)
			{
				return Results.Problem("An error occurred while retrieving the designation.");
			}
		});

		group.MapPost("/", async (Designation designation, EmployeeDbContext context, CancellationToken cancellationToken) =>
		{
			try
			{
				var name = designation.DesignationName?.Trim();
				if (!string.IsNullOrWhiteSpace(name) && await context.Designations.AnyAsync(item =>
					item.DesignationName != null && item.DesignationName.Trim().ToLower() == name.ToLower(), cancellationToken))
					return Results.Conflict($"A designation named '{name}' already exists.");

				if (designation.DepartmentId.HasValue && !await context.Departments.AnyAsync(
					item => item.DepartmentId == designation.DepartmentId.Value, cancellationToken))
					return Results.BadRequest($"Department {designation.DepartmentId.Value} does not exist.");

				context.Designations.Add(designation);
				await context.SaveChangesAsync(cancellationToken);
				return Results.Created($"/api/Designation/{designation.DesignationId}", designation);
			}
			catch (Exception)
			{
				return Results.Problem("An error occurred while creating the designation.");
			}
		});

		group.MapPut("/{id:int}", async (int id, Designation input, EmployeeDbContext context, CancellationToken cancellationToken) =>
		{
			try
			{
				if (id != input.DesignationId)
					return Results.BadRequest("The route ID must match DesignationId.");

				var designation = await context.Designations.FindAsync([id], cancellationToken);
				if (designation is null)
					return Results.NotFound($"Designation {id} was not found.");

				var name = input.DesignationName?.Trim();
				if (!string.IsNullOrWhiteSpace(name) && await context.Designations.AnyAsync(item =>
					item.DesignationId != id && item.DesignationName != null &&
					item.DesignationName.Trim().ToLower() == name.ToLower(), cancellationToken))
					return Results.Conflict($"A designation named '{name}' already exists.");

				if (input.DepartmentId.HasValue && !await context.Departments.AnyAsync(
					item => item.DepartmentId == input.DepartmentId.Value, cancellationToken))
					return Results.BadRequest($"Department {input.DepartmentId.Value} does not exist.");

				designation.DesignationName = input.DesignationName;
				designation.DepartmentId = input.DepartmentId;
				await context.SaveChangesAsync(cancellationToken);
				return Results.NoContent();
			}
			catch (Exception)
			{
				return Results.Problem("An error occurred while updating the designation.");
			}
		});

		group.MapDelete("/{id:int}", async (int id, EmployeeDbContext context, CancellationToken cancellationToken) =>
		{
			try
			{
				var designation = await context.Designations.FindAsync([id], cancellationToken);
				if (designation is null)
					return Results.NotFound($"Designation {id} was not found.");

				context.Designations.Remove(designation);
				await context.SaveChangesAsync(cancellationToken);
				return Results.NoContent();
			}
			catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 547 })
			{
				return Results.Conflict("This designation cannot be deleted because it is assigned to an employee.");
			}
			catch (Exception)
			{
				return Results.Problem("An error occurred while deleting the designation.");
			}
		});

		return group;
	}
}
