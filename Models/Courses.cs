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

    // Constructor to Creation
    public Courses(int id ,int? duration, string name, string? description, int top_id)
    {
        Id = id;
        Duration = duration;
        Name = name;
        Description = description;
        Top_id = top_id;
    }
    // overide to string to read
    public override string ToString()
    {
        return $"ID : {Id} , Duration : {Duration} , Name : {Name} , Description : {Description} , Topic_ID : {Top_id} ";
    }

}
#endregion

