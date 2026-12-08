using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Employee.WebApi.Models
{
	[Table(" Employee", Schema = "dbo")]
	public class Employee
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int EmployeeId { get; set; }

		[StringLength(50)]
		[Column(TypeName = "varchar(50)")]
		public string? EmployeeName { get; set; }

		[Required]
		[StringLength(10)]
		[Column(TypeName = "varchar(10)")]
		public required string ContactNumber { get; set; }

		[Required]
		[StringLength(50)]
		[Column("email", TypeName = "varchar(50)")]
		public required string Email { get; set; }

		[Required]
		[StringLength(50)]
		[Column("city", TypeName = "nvarchar(50)")]
		public required string City { get; set; }

		[Required]
		[StringLength(50)]
		[Column("state", TypeName = "varchar(50)")]
		public required string State { get; set; }

		[StringLength(6)]
		[Column(TypeName = "varchar(6)")]
		public string? ZipCode { get; set; }

		[StringLength(50)]
		[Column(TypeName = "varchar(50)")]
		public string? AlterContactNumber { get; set; }

		[StringLength(2000)]
		[Column(TypeName = "varchar(2000)")]
		public string? Address { get; set; }

		public int DesignationId { get; set; }

		public Designation Designation { get; set; } = null!;

		[Column(TypeName = "datetime")]
		public DateTime? CreatedDate { get; set; }

		public int? ModifiedDate { get; set; }
	}
}
