using System; // Needed to use Console for printing output

// Employee class with Id, FirstName, and LastName properties
public class Employee
{
    public int Id { get; set; } // Unique identifier for the employee
    public string FirstName { get; set; } // Employee's first name
    public string LastName { get; set; } // Employee's last name

    // Overload the '==' operator to compare two Employee objects by Id
    public static bool operator ==(Employee e1, Employee e2)
    {
        // If both objects are null, they are equal
        if (ReferenceEquals(e1, null) && ReferenceEquals(e2, null))
            return true;
        
        // If only one object is null, they are not equal
        if (ReferenceEquals(e1, null) || ReferenceEquals(e2, null))
            return false;
        
        // Compare the Id properties
        return e1.Id == e2.Id;
    }

    // Overload the '!=' operator (must always pair with '==')
    public static bool operator !=(Employee e1, Employee e2)
    {
        return !(e1 == e2); // Simply the opposite of '=='
    }

    // Override Equals() method for good practice
    public override bool Equals(object obj)
    {
        return this == obj as Employee; // Uses our overloaded '==' operator
    }

    // Override GetHashCode() method for good practice
    public override int GetHashCode()
    {
        return Id.GetHashCode(); // Use Id as hash code
    }
}

// Main program class
public class Program
{
    public static void Main()
    {
        // Create first employee and assign properties
        Employee emp1 = new Employee();
        emp1.Id = 1;
        emp1.FirstName = "John";
        emp1.LastName = "Doe";

        // Create second employee and assign properties
        Employee emp2 = new Employee();
        emp2.Id = 2;
        emp2.FirstName = "Jane";
        emp2.LastName = "Smith";

        // Compare employees using overloaded '==' operator
        if (emp1 == emp2)
            Console.WriteLine("Employees are equal.");
        else
            Console.WriteLine("Employees are NOT equal.");

        // Compare employees using overloaded '!=' operator
        if (emp1 != emp2)
            Console.WriteLine("Employees are indeed different.");
    }
}
