using System.ComponentModel.DataAnnotations;
using Employee.WebApi.DTOs;
using Employee.WebApi.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using EmployeeModel = Employee.WebApi.Models.Employee;

namespace Employee.WebApi.Endpoints;

public static class EmployeeEndpoints
{
	public static RouteGroupBuilder MapEmployeeEndpoints(this IEndpointRouteBuilder routes)
	{
		var group = routes.MapGroup("/api/Employee").WithTags("Employee");

		group.MapPost("/login", async (LoginDto login, EmployeeDbContext context, CancellationToken cancellationToken) =>
		{
			try
			{
				var validationResults = new List<ValidationResult>();
				var validationContext = new ValidationContext(login);
				if (!Validator.TryValidateObject(login, validationContext, validationResults, validateAllProperties: true))
					return Results.ValidationProblem(validationResults
						.SelectMany(result => result.MemberNames.Select(member => (member, result.ErrorMessage ?? "The value is invalid.")))
						.GroupBy(item => item.member)
						.ToDictionary(items => items.Key, items => items.Select(item => item.Item2).ToArray()));

				var email = login.Email!.Trim().ToLower();
				var contactNumber = login.ContactNumber!.Trim();
				var employee = await context.Employees.AsNoTracking()
					.FirstOrDefaultAsync(item => item.Email.ToLower() == email && item.ContactNumber == contactNumber, cancellationToken);

				if (employee is null)
					return Results.Unauthorized();

				return Results.Ok(new
				{
					employee.EmployeeId,
					employee.EmployeeName,
					employee.Email,
					Message = "Employee authenticated successfully."
				});
			}
			catch (Exception)
			{
				return Results.Problem("An error occurred while authenticating the employee.");
			}
		});

		group.MapGet("/", async (int page, int pageSize, EmployeeDbContext context, CancellationToken cancellationToken) =>
		{
			try
			{
				if (page < 1 || pageSize < 1 || pageSize > 100)
					return Results.BadRequest("Page must be at least 1 and pageSize must be between 1 and 100.");

				var employees = context.Employees.AsNoTracking().OrderBy(employee => employee.EmployeeId);
				var totalCount = await employees.CountAsync(cancellationToken);
				var items = await employees.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);

				return Results.Ok(new
				{
					Page = page,
					PageSize = pageSize,
					TotalCount = totalCount,
					TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
					Items = items
				});
			}
			catch (Exception)
			{
				return Results.Problem("An error occurred while retrieving employees.");
			}
		});


		group.MapGet("/{id:int}", async (int id, EmployeeDbContext context, CancellationToken cancellationToken) =>
		{
			try
			{
				var employee = await context.Employees.AsNoTracking()
					                          .FirstOrDefaultAsync(item => item.EmployeeId == id, cancellationToken);
				return employee is null ? Results.NotFound($"Employee {id} was not found.") : Results.Ok(employee);
			}
			catch (Exception)
			{
				return Results.Problem("An error occurred while retrieving the employee.");
			}
		});

		group.MapPost("/", async (EmployeeModel employee, EmployeeDbContext context, CancellationToken cancellationToken) =>
		{
			try
			{
				var validationErrors = ValidateEmployee(employee);
				if (validationErrors.Count > 0)
					return Results.ValidationProblem(validationErrors);

				if (await context.Employees.AnyAsync(item => item.Email.ToLower() == employee.Email.Trim().ToLower(), cancellationToken))
					return Results.Conflict($"An employee with email '{employee.Email}' already exists.");

				if (!await context.Designations.AnyAsync(item => item.DesignationId == employee.DesignationId, cancellationToken))
					return Results.BadRequest($"Designation {employee.DesignationId} does not exist.");

				employee.Email = employee.Email.Trim();
				context.Employees.Add(employee);
				await context.SaveChangesAsync(cancellationToken);
				return Results.Created($"/api/Employee/{employee.EmployeeId}", employee);
			}
			catch (Exception)
			{
				return Results.Problem("An error occurred while creating the employee.");
			}
		});

		group.MapPut("/{id:int}", async (int id, EmployeeModel input, EmployeeDbContext context, CancellationToken cancellationToken) =>
		{
			try
			{
				if (id != input.EmployeeId)
					return Results.BadRequest("The route ID must match EmployeeId.");

				var validationErrors = ValidateEmployee(input);
				if (validationErrors.Count > 0)
					return Results.ValidationProblem(validationErrors);

				var employee = await context.Employees.FindAsync([id], cancellationToken);
				if (employee is null)
					return Results.NotFound($"Employee {id} was not found.");

				var normalizedEmail = input.Email.Trim().ToLower();
				if (await context.Employees.AnyAsync(item => item.EmployeeId != id && item.Email.ToLower() == normalizedEmail, cancellationToken))
					return Results.Conflict($"An employee with email '{input.Email}' already exists.");

				if (!await context.Designations.AnyAsync(item => item.DesignationId == input.DesignationId, cancellationToken))
					return Results.BadRequest($"Designation {input.DesignationId} does not exist.");

				employee.EmployeeName = input.EmployeeName;
				employee.ContactNumber = input.ContactNumber.Trim();
				employee.Email = input.Email.Trim();
				employee.City = input.City.Trim();
				employee.State = input.State.Trim();
				employee.ZipCode = input.ZipCode?.Trim();
				employee.AlterContactNumber = input.AlterContactNumber?.Trim();
				employee.Address = input.Address?.Trim();
				employee.DesignationId = input.DesignationId;
				employee.CreatedDate = input.CreatedDate;
				employee.ModifiedDate = input.ModifiedDate;
				await context.SaveChangesAsync(cancellationToken);
				return Results.NoContent();
			}
			catch (Exception)
			{
				return Results.Problem("An error occurred while updating the employee.");
			}
		});

		group.MapDelete("/{id:int}", async (int id, EmployeeDbContext context, CancellationToken cancellationToken) =>
		{
			try
			{
				var employee = await context.Employees.FindAsync([id], cancellationToken);
				if (employee is null)
					return Results.NotFound($"Employee {id} was not found.");

				context.Employees.Remove(employee);
				await context.SaveChangesAsync(cancellationToken);
				return Results.NoContent();
			}
			catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 547 })
			{
				return Results.Conflict("This employee cannot be deleted because another record references it.");
			}
			catch (Exception)
			{
				return Results.Problem("An error occurred while deleting the employee.");
			}
		});

		return group;
	}

	private static Dictionary<string, string[]> ValidateEmployee(EmployeeModel employee)
	{
		var results = new List<ValidationResult>();
		var context = new ValidationContext(employee);
		Validator.TryValidateObject(employee, context, results, validateAllProperties: true);
		return results
			.SelectMany(result => (result.MemberNames.Any() ? result.MemberNames : [string.Empty])
				.Select(member => (member, result.ErrorMessage ?? "The value is invalid.")))
			.GroupBy(item => item.member)
			.ToDictionary(group => group.Key, group => group.Select(item => item.Item2).ToArray());
	}
}
