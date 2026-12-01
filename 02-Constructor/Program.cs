using _02_Constructor;

namespace Construct;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Constructor is a specialized method, that is called when object is created");
        Console.WriteLine("Class name and constructor name will be same");
        Console.WriteLine("It cannot have any return types.");

        Mathematics obj = new Mathematics(17,17);
        Console.WriteLine("Addition is : " + obj.Addition());
        Console.WriteLine("Subtraction is : " + obj.Subtraction());
        Console.WriteLine("Multiplication is : " + obj.Multiplication());
    }
}