using System.Net;
using System.Net.Http.Json;
using Employee.WebApi.Endpoints;
using Employee.WebApi.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Employee.WebApi.Tests;

public sealed class DesignationEndpointsTests : IAsyncLifetime
{
	private readonly string _databaseName = Guid.NewGuid().ToString();
	private WebApplication _app = null!;
	private HttpClient _client = null!;

	public async Task InitializeAsync()
	{
		var builder = WebApplication.CreateBuilder();
		builder.WebHost.UseTestServer();
		builder.Services.AddDbContext<EmployeeDbContext>(options => options.UseInMemoryDatabase(_databaseName));

		_app = builder.Build();
		_app.MapDesignationEndpoints();
		await _app.StartAsync();
		_client = _app.GetTestClient();
	}

	public async Task DisposeAsync()
	{
		_client.Dispose();
		await _app.DisposeAsync();
	}

	[Fact]
	public async Task GetAll_ReturnsDesignations()
	{
		await SeedDesignationAsync("Manager");

		var response = await _client.GetAsync("/api/Designation/");

		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		var designations = await response.Content.ReadFromJsonAsync<List<Designation>>();
		Assert.Single(designations!);
		Assert.Equal("Manager", designations![0].DesignationName);
	}

	[Fact]
	public async Task GetById_ReturnsDesignationOrNotFound()
	{
		var id = await SeedDesignationAsync("Manager");

		var found = await _client.GetAsync($"/api/Designation/{id}");
		var missing = await _client.GetAsync("/api/Designation/999");

		Assert.Equal(HttpStatusCode.OK, found.StatusCode);
		Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
	}

	[Fact]
	public async Task Post_CreatesDesignation()
	{
		var response = await _client.PostAsJsonAsync("/api/Designation/", new Designation { DesignationName = "Manager" });

		Assert.Equal(HttpStatusCode.Created, response.StatusCode);
		Assert.NotNull(await response.Content.ReadFromJsonAsync<Designation>());
	}

	[Fact]
	public async Task Post_RejectsDuplicateNameCaseInsensitively()
	{
		await SeedDesignationAsync("Manager");

		var response = await _client.PostAsJsonAsync("/api/Designation/", new Designation { DesignationName = " manager " });

		Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
		Assert.Contains("already exists", await response.Content.ReadAsStringAsync());
	}

	[Fact]
	public async Task Post_RejectsUnknownDepartment()
	{
		var response = await _client.PostAsJsonAsync("/api/Designation/", new Designation { DesignationName = "Manager", DepartmentId = 404 });

		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
	}

	[Fact]
	public async Task Put_UpdatesDesignationAndValidatesInput()
	{
		var id = await SeedDesignationAsync("Manager");
		var updated = await _client.PutAsJsonAsync($"/api/Designation/{id}", new Designation { DesignationId = id, DesignationName = "Director" });
		var mismatched = await _client.PutAsJsonAsync($"/api/Designation/{id}", new Designation { DesignationId = id + 1, DesignationName = "Director" });
		var missing = await _client.PutAsJsonAsync("/api/Designation/999", new Designation { DesignationId = 999, DesignationName = "Director" });

		Assert.Equal(HttpStatusCode.NoContent, updated.StatusCode);
		Assert.Equal(HttpStatusCode.BadRequest, mismatched.StatusCode);
		Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
	}

	[Fact]
	public async Task Put_RejectsDuplicateName()
	{
		var firstId = await SeedDesignationAsync("Manager");
		var secondId = await SeedDesignationAsync("Director");

		var response = await _client.PutAsJsonAsync($"/api/Designation/{secondId}", new Designation { DesignationId = secondId, DesignationName = "manager" });

		Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
		Assert.NotEqual(firstId, secondId);
	}

	[Fact]
	public async Task Delete_RemovesDesignationOrReturnsNotFound()
	{
		var id = await SeedDesignationAsync("Manager");

		var deleted = await _client.DeleteAsync($"/api/Designation/{id}");
		var missing = await _client.DeleteAsync($"/api/Designation/{id}");

		Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
		Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
	}

	[Fact]
	public async Task Delete_RemovesDesignationEvenWhenInMemoryProviderDoesNotEnforceForeignKeys()
	{
		var designationId = await SeedDesignationAsync("Manager");
		await using (var scope = _app.Services.CreateAsyncScope())
		{
			var context = scope.ServiceProvider.GetRequiredService<EmployeeDbContext>();
			context.Employees.Add(new Employee.WebApi.Models.Employee
			{
				ContactNumber = "1234567890",
				Email = "employee@example.com",
				City = "City",
				State = "State",
				DesignationId = designationId
			});
			await context.SaveChangesAsync();
		}

		var response = await _client.DeleteAsync($"/api/Designation/{designationId}");

		Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
	}

	private async Task<int> SeedDesignationAsync(string name)
	{
		await using var scope = _app.Services.CreateAsyncScope();
		var context = scope.ServiceProvider.GetRequiredService<EmployeeDbContext>();
		var designation = new Designation { DesignationName = name };
		context.Designations.Add(designation);
		await context.SaveChangesAsync();
		return designation.DesignationId;
	}
}
