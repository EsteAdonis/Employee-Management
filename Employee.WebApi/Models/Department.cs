using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Employee.WebApi.Models
{
	[Table("Department", Schema = "dbo")]
	public class Department
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int DepartmentId { get; set; }

		[StringLength(50)]
		[Column(TypeName = "varchar(50)")]
		public string? DepartName { get; set; }

		public bool? IsActive { get; set; }
	}
}
