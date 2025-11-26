// Name: Vincent Y. Gutierrez
// Date: 11/25/2025
// Purpose: Technician class derived from Employee. Represents IT
//          technicians with a specific specialty.

namespace EmployeeManagementWeek2
{
    internal class Technician : Employee
    {
        public string Specialty { get; set; }

        public Technician(int id, string name, decimal salary, Department department, string specialty)
            : base(id, name, salary, department)
        {
            Specialty = specialty;
        }

        public override string GetRoleDescription()
        {
            return $"IT Technician specializing in {Specialty}.";
        }
    }
}

