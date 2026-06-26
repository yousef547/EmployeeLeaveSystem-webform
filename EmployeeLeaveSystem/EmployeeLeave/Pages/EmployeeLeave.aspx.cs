using EmployeeLeave.DAL;
using EmployeeLeave.Models;
using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmployeeLeaveSystem.EmployeeLeave.Pages
{
    public partial class EmployeeLeave : Page
    {
        private readonly EmployeeRepository _employeeRepository = new EmployeeRepository();
        private readonly LookupRepository _lookupRepository = new LookupRepository();
        private readonly LeaveRepository _leaveRepository = new LeaveRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadQualifications();
                LoadLeaveTypes();
                BindEmployees();
                ResetEmployeeForm();
                ResetLeaveForm();
            }
        }

        protected void gvEmployees_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvEmployees.PageIndex = e.NewPageIndex;
            BindEmployees();
        }

        protected void gvEmployees_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!int.TryParse(e.CommandArgument?.ToString(), out int employeeId))
            {
                return;
            }

            switch (e.CommandName)
            {
                case "SelectEmployee":
                    LoadEmployee(employeeId);
                    break;
                case "DeleteEmployee":
                    DeleteEmployee(employeeId);
                    break;
                case "ShowLeaves":
                    LoadEmployee(employeeId);
                    ShowLeaveModal(employeeId);
                    break;
            }
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            ResetEmployeeForm();
            ShowMessage("Ready to add a new employee.", "alert alert-info");
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            if (_employeeRepository.EmployeeNumberExists(txtEmployeeNumber.Text.Trim()))
            {
                ShowMessage("Employee Number already exists. Please choose a different number.", "alert alert-warning");
                return;
            }

            if (_employeeRepository.EmployeeNameExists(txtEmployeeName.Text.Trim()))
            {
                ShowMessage("Employee Name already exists. Please choose a different employee name.", "alert alert-warning");
                return;
            }

            if (!DateTime.TryParse(txtBirthDate.Text, out DateTime birthDate))
            {
                ShowMessage("Birth Date is not valid.", "alert alert-warning");
                return;
            }

            var employee = new Employee
            {
                EmployeeNumber = txtEmployeeNumber.Text.Trim(),
                EmployeeName = txtEmployeeName.Text.Trim(),
                BirthDate = birthDate,
                QualificationId = int.Parse(ddlQualification.SelectedValue)
            };

            _employeeRepository.InsertEmployee(employee);
            BindEmployees();
            ResetEmployeeForm();
            ShowMessage("Employee saved successfully.", "alert alert-success");
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            if (!int.TryParse(hfEmployeeId.Value, out int employeeId) || employeeId == 0)
            {
                ShowMessage("Please select an employee before updating.", "alert alert-warning");
                return;
            }

            if (_employeeRepository.EmployeeNameExists(txtEmployeeName.Text.Trim(), employeeId))
            {
                ShowMessage("Employee Name already exists. Please choose a different name.", "alert alert-warning");
                return;
            }

            if (!DateTime.TryParse(txtBirthDate.Text, out DateTime birthDate))
            {
                ShowMessage("Birth Date is not valid.", "alert alert-warning");
                return;
            }

            var employee = new Employee
            {
                EmployeeId = employeeId,
                EmployeeName = txtEmployeeName.Text.Trim(),
                BirthDate = birthDate,
                QualificationId = int.Parse(ddlQualification.SelectedValue)
            };

            _employeeRepository.UpdateEmployee(employee);
            BindEmployees();
            ShowMessage("Employee updated successfully.", "alert alert-success");
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(hfEmployeeId.Value, out int employeeId) || employeeId == 0)
            {
                ShowMessage("Please select an employee before deleting.", "alert alert-warning");
                return;
            }

            DeleteEmployee(employeeId);
        }

        protected void btnSaveLeave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                ShowLeaveMessage("Please correct the leave form fields.", "alert alert-danger");
                ShowModalScript();
                return;
            }

            if (!int.TryParse(hfModalEmployeeId.Value, out int employeeId) || employeeId == 0)
            {
                ShowLeaveMessage("No employee selected for leave operations.", "alert alert-warning");
                return;
            }

            if (!int.TryParse(ddlLeaveType.SelectedValue, out int leaveTypeId) || leaveTypeId == 0)
            {
                ShowLeaveMessage("Leave Type is required.", "alert alert-warning");
                ShowModalScript();
                return;
            }

            if (!DateTime.TryParse(txtLeaveStartDate.Text, out DateTime startDate))
            {
                ShowLeaveMessage("Start Date is not valid.", "alert alert-warning");
                ShowModalScript();
                return;
            }

            if (!int.TryParse(txtLeaveDuration.Text, out int duration))
            {
                ShowLeaveMessage("Duration is not valid.", "alert alert-warning");
                ShowModalScript();
                return;
            }

            int.TryParse(hfSelectedLeaveId.Value, out int selectedLeaveId);
            var leave = new EmployeeLeaves
            {
                LeaveId = selectedLeaveId,
                EmployeeId = employeeId,
                LeaveTypeId = leaveTypeId,
                StartDate = startDate,
                Duration = duration
            };

            if (_leaveRepository.HasOverlappingLeave(leave))
            {
                ShowLeaveMessage("The leave period overlaps with an existing leave for this employee.", "alert alert-danger");
                ShowModalScript();
                return;
            }

            var currentYear = startDate.Year;
            var existingTotal = _leaveRepository.GetTotalLeaveDaysByTypeAndYear(employeeId, leaveTypeId, currentYear, selectedLeaveId > 0 ? selectedLeaveId : (int?)null);
            if (existingTotal + duration > 30)
            {
                ShowLeaveMessage($"The selected leave type exceeds the 30-day limit for {currentYear}. Current total is {existingTotal} days.", "alert alert-danger");
                ShowModalScript();
                return;
            }

            if (selectedLeaveId > 0)
            {
                _leaveRepository.UpdateLeave(leave);
                ShowLeaveMessage("Leave updated successfully.", "alert alert-success");
            }
            else
            {
                _leaveRepository.InsertLeave(leave);
                ShowLeaveMessage("Leave saved successfully.", "alert alert-success");
            }

            BindLeaves(employeeId);
            BindEmployees();
            ResetLeaveForm();
            ShowModalScript();
        }

        protected void btnDeleteLeave_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(hfSelectedLeaveId.Value, out int leaveId) || leaveId == 0)
            {
                ShowLeaveMessage("Please select a leave record to delete.", "alert alert-warning");
                ShowModalScript();
                return;
            }

            _leaveRepository.DeleteLeave(leaveId);
            if (int.TryParse(hfModalEmployeeId.Value, out int employeeId) && employeeId > 0)
            {
                BindLeaves(employeeId);
            }
            BindEmployees();
            ShowLeaveMessage("Leave deleted successfully.", "alert alert-success");
            hfSelectedLeaveId.Value = string.Empty;
            btnDeleteLeave.Enabled = false;
            ShowModalScript();
        }

        protected void gvLeaves_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!int.TryParse(e.CommandArgument?.ToString(), out int leaveId))
            {
                return;
            }

            if (e.CommandName == "SelectLeave")
            {
                SelectLeave(leaveId);
            }
            else if (e.CommandName == "DeleteLeave")
            {
                _leaveRepository.DeleteLeave(leaveId);
                if (int.TryParse(hfModalEmployeeId.Value, out int employeeId) && employeeId > 0)
                {
                    BindLeaves(employeeId);
                }
                BindEmployees();
                ShowLeaveMessage("Leave deleted successfully.", "alert alert-success");
                hfSelectedLeaveId.Value = string.Empty;
                btnDeleteLeave.Enabled = false;
                ShowModalScript();
            }
        }

        protected void calBirthDate_SelectionChanged(object sender, EventArgs e)
        {
            txtBirthDate.Text = calBirthDate.SelectedDate.ToString("yyyy-MM-dd");
        }

        private void LoadQualifications()
        {
            ddlQualification.Items.Clear();
            ddlQualification.Items.Add(new ListItem("Select qualification", "0"));

            foreach (var qualification in _lookupRepository.GetQualifications())
            {
                ddlQualification.Items.Add(new ListItem(qualification.QualificationName, qualification.QualificationId.ToString()));
            }
        }

        private void LoadLeaveTypes()
        {
            ddlLeaveType.Items.Clear();
            ddlLeaveType.Items.Add(new ListItem("Select leave type", "0"));

            foreach (var leaveType in _lookupRepository.GetLeaveTypes())
            {
                ddlLeaveType.Items.Add(new ListItem(leaveType.LeaveTypeName, leaveType.LeaveTypeId.ToString()));
            }
        }

        private void BindEmployees()
        {
            int totalRecords;
            var employees = _employeeRepository.GetEmployees(gvEmployees.PageIndex + 1, gvEmployees.PageSize, out totalRecords);
            gvEmployees.DataSource = employees;
            gvEmployees.VirtualItemCount = totalRecords;
            gvEmployees.DataBind();
        }

        private void LoadEmployee(int employeeId)
        {
            var employee = _employeeRepository.GetEmployeeById(employeeId);
            if (employee == null)
            {
                ShowMessage("Employee not found.", "alert alert-danger");
                return;
            }

            hfEmployeeId.Value = employee.EmployeeId.ToString();
            txtEmployeeNumber.Text = employee.EmployeeNumber;
            txtEmployeeNumber.Enabled = false;
            txtEmployeeName.Text = employee.EmployeeName;
            txtBirthDate.Text = employee.BirthDate.ToString("yyyy-MM-dd");
            calBirthDate.SelectedDate = employee.BirthDate;
            calBirthDate.VisibleDate = employee.BirthDate;
            ddlQualification.SelectedValue = employee.QualificationId.ToString();
            ShowMessage("Employee loaded. You may update or manage leaves.", "alert alert-info");
        }

        private void DeleteEmployee(int employeeId)
        {
            _employeeRepository.DeleteEmployee(employeeId);
            BindEmployees();
            if (hfEmployeeId.Value == employeeId.ToString())
            {
                ResetEmployeeForm();
            }
            ShowMessage("Employee and associated leaves deleted successfully.", "alert alert-success");
        }

        private void ShowLeaveModal(int employeeId)
        {
            var employee = _employeeRepository.GetEmployeeById(employeeId);
            if (employee == null)
            {
                ShowMessage("Employee not found.", "alert alert-danger");
                return;
            }

            hfModalEmployeeId.Value = employee.EmployeeId.ToString();
            lblModalEmployeeName.Text = employee.EmployeeName;
            ResetLeaveForm();
            BindLeaves(employeeId);
            ShowModalScript();
        }

        private void BindLeaves(int employeeId)
        {
            gvLeaves.DataSource = _leaveRepository.GetLeavesByEmployee(employeeId);
            gvLeaves.DataBind();
        }

        private void ShowModalScript()
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "showLeaveModal", @"(function() {
                function showModal() {
                    var modalElement = document.getElementById('employeeLeavesModal');
                    if (!modalElement || typeof bootstrap === 'undefined') {
                        return;
                    }
                    var leaveModal = new bootstrap.Modal(modalElement);
                    leaveModal.show();
                }
                if (document.readyState === 'loading') {
                    document.addEventListener('DOMContentLoaded', showModal);
                } else {
                    setTimeout(showModal, 50);
                }
            })();",true);
        }

        private void SelectLeave(int leaveId)
        {
            var leaves = _leaveRepository.GetLeavesByEmployee(int.Parse(hfModalEmployeeId.Value));
            var selected = leaves.Find(l => l.LeaveId == leaveId);
            if (selected == null)
            {
                ShowLeaveMessage("Selected leave record not found.", "alert alert-danger");
                ShowModalScript();
                return;
            }

            hfSelectedLeaveId.Value = selected.LeaveId.ToString();
            ddlLeaveType.SelectedValue = selected.LeaveTypeId.ToString();
            txtLeaveStartDate.Text = selected.StartDate.ToString("yyyy-MM-dd");
            txtLeaveDuration.Text = selected.Duration.ToString();
            btnDeleteLeave.Enabled = true;
            ShowLeaveMessage("Leave record loaded for editing. Use Save to update or Delete Leave to remove.", "alert alert-info");
            ShowModalScript();
        }

        private void ResetEmployeeForm()
        {
            hfEmployeeId.Value = string.Empty;
            txtEmployeeNumber.Text = string.Empty;
            txtEmployeeNumber.Enabled = true;
            txtEmployeeName.Text = string.Empty;
            txtBirthDate.Text = string.Empty;
            ddlQualification.SelectedValue = "0";
            calBirthDate.SelectedDate = DateTime.MinValue;
            litMessage.Text = string.Empty;
        }

        private void ResetLeaveForm()
        {
            hfSelectedLeaveId.Value = string.Empty;
            txtLeaveStartDate.Text = string.Empty;
            txtLeaveDuration.Text = string.Empty;
            ddlLeaveType.SelectedValue = "0";
            btnDeleteLeave.Enabled = true;
            litLeaveMessage.Text = string.Empty;
        }

        private void ShowMessage(string text, string cssClass)
        {
            litMessage.Text = $"<div class='{cssClass}'>" + Server.HtmlEncode(text) + "</div>";
        }

        private void ShowLeaveMessage(string text, string cssClass)
        {
            litLeaveMessage.Text = $"<div class='{cssClass}'>" + Server.HtmlEncode(text) + "</div>";
        }
    }
}
