using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace EFCoreAssignment_01.Models;
#region Data Anotation []
[Table("Instructor")]
internal class Instructors
{
    // Constructor to Creation
    public Instructors(string name, decimal? bouns, decimal salary, decimal? hourrate, int dep_id)
    {
        Name = name;
        Bouns = bouns;
        Salary = salary;
        this.hourrate = hourrate;
        Dep_id = dep_id;
    }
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

    // overide to string to read
    public override string ToString()
    {
        return $"ID : {Id} , Name : {Name} , Bouns : {Bouns} , Salary : {Salary} , Hour Rate : {hourrate} , Department_ID : {Dep_id}";
    }

}
#endregion
