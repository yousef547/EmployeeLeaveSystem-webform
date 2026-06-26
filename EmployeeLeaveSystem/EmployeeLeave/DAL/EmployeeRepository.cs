using EmployeeLeave.Helpers;
using EmployeeLeave.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace EmployeeLeave.DAL
{
    public class EmployeeRepository
    {
        public List<Employee> GetEmployees(int pageIndex, int pageSize, out int totalRecords)
        {
            var employees = new List<Employee>();
            var table = DbHelper.ExecuteDataTable("usp_GetEmployeesPaged", CommandType.StoredProcedure,
                new SqlParameter("@PageIndex", pageIndex),
                new SqlParameter("@PageSize", pageSize));

            totalRecords = 0;
            if (table.Rows.Count > 0 && table.Columns.Contains("TotalRecords"))
            {
                totalRecords = Convert.ToInt32(table.Rows[0]["TotalRecords"]);
            }

            foreach (DataRow row in table.Rows)
            {
                employees.Add(new Employee
                {
                    EmployeeId = Convert.ToInt32(row["EmployeeId"]),
                    EmployeeNumber = row["EmployeeNumber"].ToString(),
                    EmployeeName = row["EmployeeName"].ToString(),
                    BirthDate = Convert.ToDateTime(row["BirthDate"]),
                    QualificationId = Convert.ToInt32(row["QualificationId"]),
                    QualificationName = row["QualificationName"].ToString(),
                    TotalLeaveDays = Convert.ToInt32(row["TotalLeaveDays"])
                });
            }

            return employees;
        }

        public Employee GetEmployeeById(int employeeId)
        {
            var table = DbHelper.ExecuteDataTable("usp_GetEmployeeById", CommandType.StoredProcedure,
                new SqlParameter("@EmployeeId", employeeId));

            if (table.Rows.Count == 0)
            {
                return null;
            }

            var row = table.Rows[0];
            return new Employee
            {
                EmployeeId = Convert.ToInt32(row["EmployeeId"]),
                EmployeeNumber = row["EmployeeNumber"].ToString(),
                EmployeeName = row["EmployeeName"].ToString(),
                BirthDate = Convert.ToDateTime(row["BirthDate"]),
                QualificationId = Convert.ToInt32(row["QualificationId"]),
                QualificationName = row["QualificationName"].ToString(),
                TotalLeaveDays = Convert.ToInt32(row["TotalLeaveDays"])
            };
        }

        public bool EmployeeNumberExists(string employeeNumber)
        {
            var result = DbHelper.ExecuteScalar("usp_CheckEmployeeNumberExists", CommandType.StoredProcedure,
                new SqlParameter("@EmployeeNumber", employeeNumber));
            return Convert.ToInt32(result) > 0;
        }

        public bool EmployeeNameExists(string employeeName, int? excludeEmployeeId = null)
        {
            var result = DbHelper.ExecuteScalar("usp_CheckEmployeeNameExists", CommandType.StoredProcedure,
                new SqlParameter("@EmployeeName", employeeName),
                new SqlParameter("@ExcludeEmployeeId", excludeEmployeeId ?? (object)DBNull.Value));
            return Convert.ToInt32(result) > 0;
        }

        public int InsertEmployee(Employee employee)
        {
            return DbHelper.ExecuteNonQuery("usp_InsertEmployee", CommandType.StoredProcedure,
                new SqlParameter("@EmployeeNumber", employee.EmployeeNumber),
                new SqlParameter("@EmployeeName", employee.EmployeeName),
                new SqlParameter("@BirthDate", employee.BirthDate),
                new SqlParameter("@QualificationId", employee.QualificationId));
        }

        public int UpdateEmployee(Employee employee)
        {
            return DbHelper.ExecuteNonQuery("usp_UpdateEmployee", CommandType.StoredProcedure,
                new SqlParameter("@EmployeeId", employee.EmployeeId),
                new SqlParameter("@EmployeeName", employee.EmployeeName),
                new SqlParameter("@BirthDate", employee.BirthDate),
                new SqlParameter("@QualificationId", employee.QualificationId));
        }

        public int DeleteEmployee(int employeeId)
        {
            return DbHelper.ExecuteNonQuery("usp_DeleteEmployee", CommandType.StoredProcedure,
                new SqlParameter("@EmployeeId", employeeId));
        }
    }
}
