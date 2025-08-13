namespace EFCoreAssignment_01;
internal static class Helper
{
    public static void print<T>(this IEnumerable<T> list)
    {
        if (list == null || !list.Any())
        {
            Console.WriteLine("No records found.");
            return;
        }
        foreach (var item in list)
            Console.WriteLine(item.ToString());
        
    }
}


