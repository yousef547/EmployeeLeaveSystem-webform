using EmployeeLeave.Helpers;
using EmployeeLeave.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace EmployeeLeave.DAL
{
    public class LeaveRepository
    {
        public List<EmployeeLeaves> GetLeavesByEmployee(int employeeId)
        {
            var list = new List<EmployeeLeaves>();
            var table = DbHelper.ExecuteDataTable("usp_GetLeavesByEmployee", CommandType.StoredProcedure,
                new SqlParameter("@EmployeeId", employeeId));

            foreach (DataRow row in table.Rows)
            {
                list.Add(new EmployeeLeaves
                {
                    LeaveId = Convert.ToInt32(row["LeaveId"]),
                    EmployeeId = Convert.ToInt32(row["EmployeeId"]),
                    LeaveTypeId = Convert.ToInt32(row["LeaveTypeId"]),
                    StartDate = Convert.ToDateTime(row["StartDate"]),
                    Duration = Convert.ToInt32(row["Duration"]),
                    LeaveTypeName = row["LeaveTypeName"].ToString()
                });
            }

            return list;
        }

        public int InsertLeave(EmployeeLeaves leave)
        {
            return DbHelper.ExecuteNonQuery("usp_InsertEmployeeLeave", CommandType.StoredProcedure,
                new SqlParameter("@EmployeeId", leave.EmployeeId),
                new SqlParameter("@LeaveTypeId", leave.LeaveTypeId),
                new SqlParameter("@StartDate", leave.StartDate),
                new SqlParameter("@Duration", leave.Duration));
        }

        public int DeleteLeave(int leaveId)
        {
            return DbHelper.ExecuteNonQuery("usp_DeleteEmployeeLeave", CommandType.StoredProcedure,
                new SqlParameter("@LeaveId", leaveId));
        }

        public int UpdateLeave(EmployeeLeaves leave)
        {
            return DbHelper.ExecuteNonQuery("usp_UpdateEmployeeLeave", CommandType.StoredProcedure,
                new SqlParameter("@LeaveId", leave.LeaveId),
                new SqlParameter("@LeaveTypeId", leave.LeaveTypeId),
                new SqlParameter("@StartDate", leave.StartDate),
                new SqlParameter("@Duration", leave.Duration));
        }

        public bool HasOverlappingLeave(EmployeeLeaves leave)
        {
            var result = DbHelper.ExecuteScalar("usp_CheckOverlappingLeave", CommandType.StoredProcedure,
                new SqlParameter("@EmployeeId", leave.EmployeeId),
                new SqlParameter("@LeaveId", leave.LeaveId == 0 ? (object)DBNull.Value : leave.LeaveId),
                new SqlParameter("@StartDate", leave.StartDate),
                new SqlParameter("@EndDate", leave.EndDate));

            return Convert.ToInt32(result) > 0;
        }

  

        public int GetTotalLeaveDaysByTypeAndYear(int employeeId, int leaveTypeId, int year, int? excludeLeaveId = null)
        {
            var result = DbHelper.ExecuteScalar("usp_GetTotalLeaveDaysByTypeAndYear", CommandType.StoredProcedure,
                new SqlParameter("@EmployeeId", employeeId),
                new SqlParameter("@Year", year),
                new SqlParameter("@ExcludeLeaveId", excludeLeaveId ?? (object)DBNull.Value));

            return Convert.ToInt32(result);
        }
    }
}
