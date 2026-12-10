using Employee.WebApi.Models;
using Employee.WebApi.Endpoints;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
	throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

builder.Services.AddDbContext<EmployeeDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddCors(options => options.AddPolicy("AngularDevelopment", policy =>
{
	policy.WithOrigins("http://localhost:4200")
				.AllowAnyHeader()
				.AllowAnyMethod();
}));

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
	app.UseCors("AngularDevelopment");
}

app.UseHttpsRedirection();
app.MapDepartmentEndpoints();
app.MapDesignationEndpoints();
app.MapEmployeeEndpoints();

app.Run();
