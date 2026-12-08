using System.ComponentModel.DataAnnotations;

namespace Employee.WebApi.DTOs;

public class LoginDto
{
	[Required]
	[EmailAddress]
	public string? Email { get; set; }

	[Required]
	public string? ContactNumber { get; set; }
}
