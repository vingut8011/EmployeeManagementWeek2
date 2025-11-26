// Name: Vincent Y. Gutierrez
// Date: 11/25/2025
// Assignment: Week 2 Lab - Interfaces and Polymorphism
// Purpose: Main application class. Demonstrates a simple console
//          interface and prints information from classes that use
//          inheritance (Employee base class with derived classes),
//          composition (Employee has a Department), interfaces
//          (IDisplayable), and polymorphism.

using System;
using System.Collections.Generic;

namespace EmployeeManagementWeek2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Informative indicator for Week 2
            Console.WriteLine("=======================================================");
            Console.WriteLine(" Vincent Y. Gutierrez - Week 2 Interfaces & Polymorphism");
            Console.WriteLine(" Employee Management Application Demonstration");
            Console.WriteLine("=======================================================\n");

            // Welcome message with brief instructions
            Console.WriteLine("Welcome to the Week 2 demo of the Employee Management System.");
            Console.WriteLine("This version demonstrates:");
            Console.WriteLine(" - Interfaces (IDisplayable)");
            Console.WriteLine(" - Inheritance (Employee base class with derived classes)");
            Console.WriteLine(" - Composition (Employee has a Department)");
            Console.WriteLine(" - Polymorphism (different employee types sharing a base type)\n");

            Console.WriteLine("Press ENTER to see sample employees created from the classes...");
            Console.ReadLine();

            // Instantiate departments (composition)
            Department operations = new Department("Operations", "1st Floor");
            Department itServices = new Department("IT Services", "3rd Floor");
            Department humanResources = new Department("Human Resources", "2nd Floor");

            // Instantiate employees (inheritance + composition)
            Employee manager = new Manager(
                id: 101,
                name: "Vincent Gutierrez",
                salary: 62500.00m,
                department: operations,
                teamSize: 6);

            Employee technician = new Technician(
                id: 102,
                name: "Patricia Gutierrez",
                salary: 48900.00m,
                department: itServices,
                specialty: "Network Support");

            Employee hrSpecialist = new HRSpecialist(
                id: 103,
                name: "Xavier Gutierrez",
                salary: 51200.00m,
                department: humanResources,
                focusArea: "Recruiting and onboarding");

            // Store employees in a list to demonstrate polymorphism
            List<Employee> employees = new List<Employee>
            {
                manager,
                technician,
                hrSpecialist
            };

            // --- Interface demonstration (IDisplayable) ---
            Console.WriteLine("\n=== Interface Demonstration: IDisplayable ===\n");
            Console.WriteLine("Each object below is referenced through IDisplayable and");
            Console.WriteLine("uses its own DisplayDetails implementation.\n");

            List<IDisplayable> displayItems = new List<IDisplayable>
            {
                manager,
                technician,
                hrSpecialist,
                operations,
                itServices,
                humanResources
            };

            foreach (IDisplayable item in displayItems)
            {
                item.DisplayDetails();
                Console.WriteLine();
            }

            // --- Polymorphism demonstration using Employee base class ---
            Console.WriteLine("\n=== Polymorphism Demonstration: Employee List ===\n");
            Console.WriteLine("Calling GetRoleDescription() on each Employee in a List<Employee>.\n");

            foreach (Employee emp in employees)
            {
                Console.WriteLine($"ID: {emp.EmployeeID} - {emp.Name}");
                Console.WriteLine($"Role Description: {emp.GetRoleDescription()}");
                Console.WriteLine("----------------------------------------------");
            }

            Console.WriteLine("\nEnd of Week 2 demo. Press any key to close.");
            Console.ReadKey();
        }
    }
}
