using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Employee.WebApi.Models
{
	[Table("Designation", Schema = "dbo")]
	public class Designation
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int DesignationId { get; set; }

		public int? DepartmentId { get; set; }

		[StringLength(50)]
		[Column(TypeName = "varchar(50)")]
		public string? DesignationName { get; set; }

		public Department? Department { get; set; }
	}
}
