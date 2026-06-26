using System;

namespace EmployeeLeave.Models
{
    public class EmployeeLeaves
    {
        public int LeaveId { get; set; }
        public int EmployeeId { get; set; }
        public int LeaveTypeId { get; set; }
        public DateTime StartDate { get; set; }
        public int Duration { get; set; }
        public string LeaveTypeName { get; set; }
        public DateTime EndDate => StartDate.AddDays(Duration - 1);
    }
}
