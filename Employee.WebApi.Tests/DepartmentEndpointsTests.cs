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

public sealed class DepartmentEndpointsTests : IAsyncLifetime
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
		_app.MapDepartmentEndpoints();
		await _app.StartAsync();
		_client = _app.GetTestClient();
	}

	public async Task DisposeAsync()
	{
		_client.Dispose();
		await _app.DisposeAsync();
	}

	[Fact]
	public async Task GetAll_ReturnsOrderedPageAndMetadata()
	{
		await SeedAsync("First", true);
		await SeedAsync("Second", false);
		await SeedAsync("Third", true);
		var response = await _client.GetAsync("/api/Deparment?page=2&pageSize=2");
		var page = await response.Content.ReadFromJsonAsync<DepartmentPage>();
		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		Assert.NotNull(page);
		Assert.Equal(2, page.Page);
		Assert.Equal(2, page.PageSize);
		Assert.Equal(3, page.TotalCount);
		Assert.Equal(2, page.TotalPages);
		Assert.Single(page.Items);
		Assert.Equal("Third", page.Items[0].DepartName);
	}

	[Fact]
	public async Task GetAll_EmptyAndBeyondLastPageReturnEmptyItems()
	{
		var empty = (await (await _client.GetAsync("/api/Deparment?page=1&pageSize=10")).Content.ReadFromJsonAsync<DepartmentPage>())!;
		Assert.Equal(0, empty.TotalCount);
		Assert.Equal(0, empty.TotalPages);
		Assert.Empty(empty.Items);
		await SeedAsync("First", true);
		var beyond = (await (await _client.GetAsync("/api/Deparment?page=2&pageSize=10")).Content.ReadFromJsonAsync<DepartmentPage>())!;
		Assert.Equal(1, beyond.TotalCount);
		Assert.Equal(1, beyond.TotalPages);
		Assert.Empty(beyond.Items);
	}

	[Theory]
	[InlineData(0, 10)]
	[InlineData(1, 0)]
	[InlineData(1, 101)]
	public async Task GetAll_RejectsInvalidPagination(int page, int pageSize)
	{
		var response = await _client.GetAsync($"/api/Deparment?page={page}&pageSize={pageSize}");
		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
	}

	[Fact]
	public async Task GetById_ReturnsDepartmentOrNotFound()
	{
		var id = await SeedAsync("Engineering", false);
		var found = await _client.GetAsync($"/api/Deparment/{id}");
		Assert.Equal(HttpStatusCode.OK, found.StatusCode);
		var department = await found.Content.ReadFromJsonAsync<Department>();
		Assert.Equal("Engineering", department!.DepartName);
		Assert.False(department.IsActive);
		Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync("/api/Deparment/999")).StatusCode);
	}

	[Fact]
	public async Task Post_CreatesDepartment()
	{
		var response = await _client.PostAsJsonAsync("/api/Deparment/", new Department { DepartName = "Finance", IsActive = false });
		Assert.Equal(HttpStatusCode.Created, response.StatusCode);
		var created = await response.Content.ReadFromJsonAsync<Department>();
		Assert.True(created!.DepartmentId > 0);
		Assert.False(created.IsActive);
		Assert.Equal($"/api/Deparment/{created.DepartmentId}", response.Headers.Location?.ToString());
	}

	[Fact]
	public async Task Post_RejectsDuplicateNameIgnoringCaseAndSpaces()
	{
		await SeedAsync("Finance", true);
		var response = await _client.PostAsJsonAsync("/api/Deparment/", new Department { DepartName = " finance " });
		Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
		Assert.Contains("already exists", await response.Content.ReadAsStringAsync());
	}

	[Fact]
	public async Task Put_UpdatesFieldsAndChecksIdAndExistence()
	{
		var id = await SeedAsync("Finance", true);
		var updated = await _client.PutAsJsonAsync($"/api/Deparment/{id}", new Department { DepartmentId = id, DepartName = "Accounting", IsActive = false });
		Assert.Equal(HttpStatusCode.NoContent, updated.StatusCode);
		var found = await _client.GetAsync($"/api/Deparment/{id}");
		var result = await found.Content.ReadFromJsonAsync<Department>();
		Assert.Equal("Accounting", result!.DepartName);
		Assert.False(result.IsActive);
		Assert.Equal(HttpStatusCode.BadRequest, (await _client.PutAsJsonAsync($"/api/Deparment/{id}", new Department { DepartmentId = id + 1, DepartName = "Other" })).StatusCode);
		Assert.Equal(HttpStatusCode.NotFound, (await _client.PutAsJsonAsync("/api/Deparment/999", new Department { DepartmentId = 999, DepartName = "Other" })).StatusCode);
	}

	[Fact]
	public async Task Put_RejectsDuplicateNameButAllowsOwnName()
	{
		await SeedAsync("Finance", true);
		var id = await SeedAsync("Engineering", true);
		Assert.Equal(HttpStatusCode.Conflict, (await _client.PutAsJsonAsync($"/api/Deparment/{id}", new Department { DepartmentId = id, DepartName = " FINANCE " })).StatusCode);
		Assert.Equal(HttpStatusCode.NoContent, (await _client.PutAsJsonAsync($"/api/Deparment/{id}", new Department { DepartmentId = id, DepartName = "Engineering", IsActive = false })).StatusCode);
	}

	[Fact]
	public async Task Delete_RemovesDepartmentOrReturnsNotFound()
	{
		var id = await SeedAsync("Finance", true);
		Assert.Equal(HttpStatusCode.NoContent, (await _client.DeleteAsync($"/api/Deparment/{id}")).StatusCode);
		Assert.Equal(HttpStatusCode.NotFound, (await _client.DeleteAsync($"/api/Deparment/{id}")).StatusCode);
	}

	private async Task<int> SeedAsync(string name, bool active)
	{
		await using var scope = _app.Services.CreateAsyncScope();
		var context = scope.ServiceProvider.GetRequiredService<EmployeeDbContext>();
		var department = new Department { DepartName = name, IsActive = active };
		context.Departments.Add(department);
		await context.SaveChangesAsync();
		return department.DepartmentId;
	}

	private sealed record DepartmentPage(int Page, int PageSize, int TotalCount, int TotalPages, List<Department> Items);
}
