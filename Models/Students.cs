namespace EFCoreAssignment_01.Models;
#region by Convention
internal class Students
{
    public int Id { get; set; }
    public string FName { get; set; }
    public string LName { get; set; }
    public string? Address { get; set; }
    public int? Age { get; set; }
    public int? Dep_id { get; set; }
}
#endregion