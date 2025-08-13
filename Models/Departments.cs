namespace EFCoreAssignment_01.Models;
#region Fluent API
internal class Departments
{
    public Departments(string name, int ins_Id)
    {
        Name = name;
        Ins_Id = ins_Id;
    }

    public int Id { get; set; }
    public string Name { get; set; }
    public int Ins_Id { get; set; }
    public DateTime HiringDate { get; set; }

    public override string ToString()
    {
        return $"ID : {Id} , Name : {Name} , Ins_ID : {Ins_Id} , HiringDate : {HiringDate}";
    }

}
#endregion
