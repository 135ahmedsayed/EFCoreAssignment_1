using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreAssignment_01.Models;
#region Data Anotation []
[Table("Course")]
internal class Courses
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Id { get; set; }
    public int? Duration { get; set; }
    [MaxLength(15)]
    [Column(TypeName = "VarChar")]
    [Required]
    public string Name { get; set; }
    public string? Description { get; set; }
    public int Top_id { get; set; }


}
#endregion

