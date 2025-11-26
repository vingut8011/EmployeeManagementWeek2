// Name: Vincent Y. Gutierrez
// Date: 11/25/2025
// Purpose: Department class used to demonstrate composition.
//          An Employee "has a" Department. Department also
//          implements IDisplayable.

using System;

namespace EmployeeManagementWeek2
{
    internal class Department : IDisplayable
    {
        public string DepartmentName { get; set; }
        public string Location { get; set; }

        public Department(string departmentName, string location)
        {
            DepartmentName = departmentName;
            Location = location;
        }

        // Implementation of IDisplayable
        public void DisplayDetails()
        {
            Console.WriteLine($"Department: {DepartmentName} (Location: {Location})");
        }
    }
}

