using System.Net;
using System.Net.Http.Json;
using Employee.WebApi.Endpoints;
using Employee.WebApi.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using EmployeeModel = Employee.WebApi.Models.Employee;

namespace Employee.WebApi.Tests;

public sealed class EmployeeEndpointsTests : IAsyncLifetime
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
		_app.MapEmployeeEndpoints();
		await _app.StartAsync();
		_client = _app.GetTestClient();
	}

	public async Task DisposeAsync()
	{
		_client.Dispose();
		await _app.DisposeAsync();
	}

	[Fact]
	public async Task GetAll_ReturnsRequestedPageAndMetadata()
	{
		var designationId = await SeedDesignationAsync();
		await SeedEmployeeAsync(designationId, "one@example.com");
		await SeedEmployeeAsync(designationId, "two@example.com");
		await SeedEmployeeAsync(designationId, "three@example.com");

		var response = await _client.GetAsync("/api/Employee?page=2&pageSize=2");
		var result = await response.Content.ReadFromJsonAsync<EmployeePage>();

		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		Assert.NotNull(result);
		Assert.Equal(2, result.Page);
		Assert.Equal(2, result.PageSize);
		Assert.Equal(3, result.TotalCount);
		Assert.Equal(2, result.TotalPages);
		Assert.Single(result.Items);
		Assert.Equal("three@example.com", result.Items[0].Email);
	}

	[Theory]
	[InlineData(0, 10)]
	[InlineData(1, 0)]
	[InlineData(1, 101)]
	public async Task GetAll_RejectsInvalidPagination(int page, int pageSize)
	{
		var response = await _client.GetAsync($"/api/Employee?page={page}&pageSize={pageSize}");

		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
	}

	[Fact]
	public async Task GetById_ReturnsEmployeeOrNotFound()
	{
		var designationId = await SeedDesignationAsync();
		var id = await SeedEmployeeAsync(designationId, "employee@example.com");

		var found = await _client.GetAsync($"/api/Employee/{id}");
		var missing = await _client.GetAsync("/api/Employee/999");

		Assert.Equal(HttpStatusCode.OK, found.StatusCode);
		Assert.Equal("employee@example.com", (await found.Content.ReadFromJsonAsync<EmployeeModel>())!.Email);
		Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
	}

	[Fact]
	public async Task Post_CreatesEmployee()
	{
		var designationId = await SeedDesignationAsync();

		var response = await _client.PostAsJsonAsync("/api/Employee/", NewEmployee(designationId, "employee@example.com"));

		Assert.Equal(HttpStatusCode.Created, response.StatusCode);
		var created = await response.Content.ReadFromJsonAsync<EmployeeModel>();
		Assert.NotNull(created);
		Assert.True(created.EmployeeId > 0);
	}

	[Fact]
	public async Task Post_RejectsInvalidEmployeeAndUnknownDesignation()
	{
		var invalid = new EmployeeModel { ContactNumber = "", Email = "", City = "", State = "", DesignationId = 1 };
		var invalidResponse = await _client.PostAsJsonAsync("/api/Employee/", invalid);
		var unknownDesignation = await _client.PostAsJsonAsync("/api/Employee/", NewEmployee(404, "employee@example.com"));

		Assert.Equal(HttpStatusCode.BadRequest, invalidResponse.StatusCode);
		Assert.Equal(HttpStatusCode.BadRequest, unknownDesignation.StatusCode);
	}

	[Fact]
	public async Task Post_RejectsDuplicateEmailIgnoringCase()
	{
		var designationId = await SeedDesignationAsync();
		await SeedEmployeeAsync(designationId, "employee@example.com");

		var response = await _client.PostAsJsonAsync("/api/Employee/", NewEmployee(designationId, " EMPLOYEE@example.com "));

		Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
		Assert.Contains("already exists", await response.Content.ReadAsStringAsync());
	}

	[Fact]
	public async Task Put_UpdatesEmployeeAndValidatesIdAndExistence()
	{
		var designationId = await SeedDesignationAsync();
		var id = await SeedEmployeeAsync(designationId, "employee@example.com");
		var input = NewEmployee(designationId, "updated@example.com");
		input.EmployeeId = id;

		var updated = await _client.PutAsJsonAsync($"/api/Employee/{id}", input);
		var mismatchedInput = NewEmployee(designationId, "bad@example.com");
		mismatchedInput.EmployeeId = id + 1;
		var mismatched = await _client.PutAsJsonAsync($"/api/Employee/{id}", mismatchedInput);
		var missingInput = NewEmployee(designationId, "missing@example.com");
		missingInput.EmployeeId = 999;
		var missing = await _client.PutAsJsonAsync("/api/Employee/999", missingInput);

		Assert.Equal(HttpStatusCode.NoContent, updated.StatusCode);
		Assert.Equal(HttpStatusCode.BadRequest, mismatched.StatusCode);
		Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
		var getUpdated = await _client.GetAsync($"/api/Employee/{id}");
		Assert.Equal("updated@example.com", (await getUpdated.Content.ReadFromJsonAsync<EmployeeModel>())!.Email);
	}

	[Fact]
	public async Task Put_RejectsDuplicateEmailAndUnknownDesignation()
	{
		var designationId = await SeedDesignationAsync();
		await SeedDesignationAsync();
		var firstId = await SeedEmployeeAsync(designationId, "first@example.com");
		var secondId = await SeedEmployeeAsync(designationId, "second@example.com");

		var duplicate = NewEmployee(designationId, "first@example.com");
		duplicate.EmployeeId = secondId;
		var duplicateResponse = await _client.PutAsJsonAsync($"/api/Employee/{secondId}", duplicate);

		var invalidDesignation = NewEmployee(999, "unique@example.com");
		invalidDesignation.EmployeeId = firstId;
		var invalidDesignationResponse = await _client.PutAsJsonAsync($"/api/Employee/{firstId}", invalidDesignation);

		Assert.Equal(HttpStatusCode.Conflict, duplicateResponse.StatusCode);
		Assert.Equal(HttpStatusCode.BadRequest, invalidDesignationResponse.StatusCode);
	}

	[Fact]
	public async Task Delete_RemovesEmployeeOrReturnsNotFound()
	{
		var designationId = await SeedDesignationAsync();
		var id = await SeedEmployeeAsync(designationId, "employee@example.com");

		var deleted = await _client.DeleteAsync($"/api/Employee/{id}");
		var missing = await _client.DeleteAsync($"/api/Employee/{id}");

		Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
		Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
	}

	private async Task<int> SeedDesignationAsync()
	{
		await using var scope = _app.Services.CreateAsyncScope();
		var context = scope.ServiceProvider.GetRequiredService<EmployeeDbContext>();
		var designation = new Designation { DesignationName = $"Designation-{Guid.NewGuid():N}" };
		context.Designations.Add(designation);
		await context.SaveChangesAsync();
		return designation.DesignationId;
	}

	private async Task<int> SeedEmployeeAsync(int designationId, string email)
	{
		await using var scope = _app.Services.CreateAsyncScope();
		var context = scope.ServiceProvider.GetRequiredService<EmployeeDbContext>();
		var employee = NewEmployee(designationId, email);
		context.Employees.Add(employee);
		await context.SaveChangesAsync();
		return employee.EmployeeId;
	}

	private static EmployeeModel NewEmployee(int designationId, string email) => new()
	{
		EmployeeName = "Test Employee",
		ContactNumber = "1234567890",
		Email = email,
		City = "Test City",
		State = "Test State",
		DesignationId = designationId
	};

	private sealed record EmployeePage(int Page, int PageSize, int TotalCount, int TotalPages, List<EmployeeModel> Items);
}
