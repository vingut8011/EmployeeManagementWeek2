// Name: Vincent Y. Gutierrez
// Date: 11/25/2025
// Purpose: Abstract Employee base class demonstrating inheritance.
//          Stores shared employee data and uses composition by
//          containing a Department object. Implements IDisplayable.

using System;

namespace EmployeeManagementWeek2
{
    internal abstract class Employee : IDisplayable
    {
        public int EmployeeID { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Salary { get; set; }
        public Department DepartmentInfo { get; set; }

        protected Employee(int id, string name, decimal salary, Department department)
        {
            EmployeeID = id;
            Name = name;
            Salary = salary;
            DepartmentInfo = department;
        }

        // Abstract method to be implemented by derived classes
        public abstract string GetRoleDescription();

        // Implementation of IDisplayable
        public virtual void DisplayDetails()
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"ID: {EmployeeID}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Salary: {Salary:C2}");
            Console.Write("Department: ");
            DepartmentInfo.DisplayDetails(); // composition in action
            Console.WriteLine($"Role: {GetRoleDescription()}");
            Console.WriteLine("--------------------------------");
        }
    }
}

