namespace _03_Inheritance;

public class College
{
    string CollegeName = "Jeppiaar SRR Engineering College";
    public string PrincipalName = "Meenakshi";

    public void CollegeMethod()
    {
        Console.WriteLine($"This method is called from CollegeMethod and CollegeName is: {CollegeName} ");
    }
}

public class Department : College
{
    string DepartmentName = "Information Technology";

    public void DepartmentMethod()
    {
        Console.WriteLine($"This method id called form DepartmentMethod and Department name is: {DepartmentName}");
        Console.WriteLine($"This method is called from CollegeMethod and College principal Name is: {PrincipalName}");
    }
}

public class Lab : Department
{
    //Hierarchial Inheritance
    string LabName = "IT Lab";

    public void LabMethod()
    {
        Console.WriteLine($"This method is called from LabMethod and LabName is: {LabName}");
    }
}

