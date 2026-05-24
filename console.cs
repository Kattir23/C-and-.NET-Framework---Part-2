using System;

// Define an interface named IQuitable
// Any class that implements this interface
// must include a Quit() method
interface IQuitable
{
    // Method declaration
    void Quit();
}

// Employee class implements the IQuitable interface
class Employee : IQuitable
{
    // Property for employee first name
    public string FirstName { get; set; }

    // Property for employee last name
    public string LastName { get; set; }

    // Property for employee ID
    public int Id { get; set; }

    // Implement the Quit() method from the interface
    public void Quit()
    {
        Console.WriteLine(FirstName + " " + LastName + " has quit the company.");
    }
}

// Main program class
class Program
{
    // Entry point of the console application
    static void Main(string[] args)
    {
        // Create an Employee object
        Employee employee = new Employee();

        // Assign values to the employee object
        employee.FirstName = "Juan";
        employee.LastName = "Perez";
        employee.Id = 101;

        // Use polymorphism:
        // Create an object of type IQuitable
        // and assign it an Employee object
        IQuitable quittableEmployee = employee;

        // Call the Quit() method using the interface object
        quittableEmployee.Quit();

        // Keeps the console window open
        Console.ReadLine();
    }
}