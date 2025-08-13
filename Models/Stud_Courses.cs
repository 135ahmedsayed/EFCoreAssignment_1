using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EFCoreAssignment_01.Models;
#region Data Anotation
[Table("Stud_Course")]
[PrimaryKey(nameof(Stud_Id) , nameof(Course_Id))]
internal class Stud_Courses
{
    // Constructor to Creation
    public Stud_Courses(double grade)
    {
        Grade = grade;
    }

    public int Stud_Id { get; set; }
    public int Course_Id { get; set; }
    public double Grade { get; set; }

    // overide to string to read
    public override string ToString()
    {
        return $"Student ID : {Stud_Id} , Course ID : {Course_Id} , Grade : {Grade}";
    }
}
#endregion
