using _04_Encapsulation;

namespace Encapsulation;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Encapsulation: ");
        Console.WriteLine("It is defined as a wrapping up data and method into single unit");
        Console.WriteLine("Encapsulation helps to protect data by hiding it");
        Console.WriteLine("Variable is declared as private");
        Console.WriteLine("public getter and setter methods are defined");

        BankAccount obj = new BankAccount(10000);
        obj.Deposit = 10;
        Console.WriteLine($"The current balance is: {obj.Deposit}");

       
    }
}