using EmployeeLeave.Helpers;
using EmployeeLeave.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace EmployeeLeave.DAL
{
    public class LookupRepository
    {
        public List<Qualification> GetQualifications()
        {
            var list = new List<Qualification>();
            var table = DbHelper.ExecuteDataTable("usp_GetQualifications", CommandType.StoredProcedure);

            foreach (DataRow row in table.Rows)
            {
                list.Add(new Qualification
                {
                    QualificationId = Convert.ToInt32(row["QualificationId"]),
                    QualificationName = row["QualificationName"].ToString()
                });
            }

            return list;
        }

        public List<LeaveType> GetLeaveTypes()
        {
            var list = new List<LeaveType>();
            var table = DbHelper.ExecuteDataTable("usp_GetLeaveTypes", CommandType.StoredProcedure);

            foreach (DataRow row in table.Rows)
            {
                list.Add(new LeaveType
                {
                    LeaveTypeId = Convert.ToInt32(row["LeaveTypeId"]),
                    LeaveTypeName = row["LeaveTypeName"].ToString()
                });
            }

            return list;
        }
    }
}
