namespace EFCoreAssignment_01.Models;
#region Fluent API
internal class Topics
{
    public Topics(string name)
    {
        Name = name;
    }
    public int Id { get; set; }
    public string Name { get; set; }

    // overide to string to read
    public override string ToString()
    {
        return $"ID : {Id} , Name : {Name}";
    }
}
#endregion
