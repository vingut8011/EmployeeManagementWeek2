// Name: Vincent Y. Gutierrez
// Date: 11/25/2025
// Purpose: HRSpecialist class derived from Employee. Represents HR
//          employees focused on a specific HR area.

namespace EmployeeManagementWeek2
{
    internal class HRSpecialist : Employee
    {
        public string FocusArea { get; set; }

        public HRSpecialist(int id, string name, decimal salary, Department department, string focusArea)
            : base(id, name, salary, department)
        {
            FocusArea = focusArea;
        }

        public override string GetRoleDescription()
        {
            return $"HR Specialist focusing on {FocusArea}.";
        }
    }
}

