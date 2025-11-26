// Name: Vincent Y. Gutierrez
// Date: 11/25/2025
// Purpose: Manager class derived from Employee. Represents managers
//          who supervise a team. Demonstrates inheritance and
//          polymorphism by overriding GetRoleDescription().

namespace EmployeeManagementWeek2
{
    internal class Manager : Employee
    {
        public int TeamSize { get; set; }

        public Manager(int id, string name, decimal salary, Department department, int teamSize)
            : base(id, name, salary, department)
        {
            TeamSize = teamSize;
        }

        // Specific role description for Manager
        public override string GetRoleDescription()
        {
            return $"Manager of a team of {TeamSize} employees.";
        }
    }
}

