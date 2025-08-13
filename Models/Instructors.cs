using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace EFCoreAssignment_01.Models;
#region Data Anotation []
[Table("Instructor")]
internal class Instructors
{
    [Key]
    public int Id { get; set; }
    [MaxLength(20)]
    [Required]
    [Column(TypeName = "VarChar")]
    public string Name { get; set; }
    [Column(TypeName ="Decimal(3,2)")]
    public decimal? Bouns { get; set; }
    [Column(TypeName = "Decimal(10,2)")]
    public decimal Salary { get; set; }
    [Column(TypeName = "Decimal(5,2)")]
    public decimal? hourrate  { get; set; }
    public int Dep_id { get; set; }

}
#endregion
