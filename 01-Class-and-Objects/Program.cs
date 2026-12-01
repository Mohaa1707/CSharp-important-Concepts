using _01_Class_and_Objects;

namespace cl;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Class is a logical unit or blueprint, it has attributes, constructors and methods");
        Console.WriteLine("Object is an instance of the class and all members of the class can be accessed through objects");
        
        //Example:
        Mathematics obj = new Mathematics();
        int total = obj.Addition(4, 5);
        Console.WriteLine(total);
    }
}