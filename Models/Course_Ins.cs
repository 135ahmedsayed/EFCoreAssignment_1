namespace EFCoreAssignment_01.Models;
#region Fluent API
internal class Course_Ins
{

    public int Inst_ID { get; set; }
    public int Course_ID { get; set; }
    public string Evaluate { get; set; }

    
    public Course_Ins(int inst_ID, int course_ID, string evaluate)
    {
        Inst_ID = inst_ID;
        Course_ID = course_ID;
        Evaluate = evaluate;
    }
    // overide to string to read
    public override string ToString()
    {
        return $"Instructor ID : {Inst_ID} , Course ID : {Course_ID} , Evaluate : {Evaluate}";
    }
}
#endregion