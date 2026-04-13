
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementAPI.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }= string.Empty;
        public Position Position { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Salary must be a positive number.")]
        public decimal Salary { get; set; }
        public DateTime  DateOfJoining { get; set; }
        public  DateTime? DateOfResignation { get; set; } 

        public Department Department { get; set; }   
        public EmploymentStatus EmploymentStatus { get; set; }

    }

    public enum Position
    {
        Manager,
        Developer,
        Designer,
        Tester,
        HR
    }

    public enum Department
    {
        IT,
        HR,
        Finance,
        Marketing,
        Sales
    }

    public enum EmploymentStatus
    {
        Active,
        Resigned,
        Terminated
    }
}
