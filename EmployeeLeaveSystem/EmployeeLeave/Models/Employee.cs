using System;

namespace EmployeeLeave.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string EmployeeNumber { get; set; }
        public string EmployeeName { get; set; }
        public DateTime BirthDate { get; set; }
        public int QualificationId { get; set; }
        public string QualificationName { get; set; }
        public int TotalLeaveDays { get; set; }
    }
}
