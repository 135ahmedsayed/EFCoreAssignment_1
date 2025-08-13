namespace EFCoreAssignment_01.Models;
#region by Convention
internal class Students
{

    // Constructor to Creation
    public Students(string fName, string lName, string? address, int? age, int? dep_id)
    {
        FName = fName;
        LName = lName;
        Address = address;
        Age = age;
        Dep_id = dep_id;
    }
    public int Id { get; set; }
    public string FName { get; set; }
    public string LName { get; set; }
    public string? Address { get; set; }
    public int? Age { get; set; }
    public int? Dep_id { get; set; }
    // overide to string to read
    public override string ToString()
    {
        return $"ID : {Id} , First Name : {FName} , Last Name : {LName} , Address : {Address} , Age : {Age} , Department_ID : {Dep_id} ";
    }
}
#endregion