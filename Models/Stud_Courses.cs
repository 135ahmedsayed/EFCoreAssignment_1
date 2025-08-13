using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EFCoreAssignment_01.Models;
#region Data Anotation
[Table("Stud_Course")]
[PrimaryKey(nameof(Stud_Id) , nameof(Course_Id))]
internal class Stud_Courses
{
    public int Stud_Id { get; set; }
    public int Course_Id { get; set; }
    public double Grade { get; set; }
}
#endregion
