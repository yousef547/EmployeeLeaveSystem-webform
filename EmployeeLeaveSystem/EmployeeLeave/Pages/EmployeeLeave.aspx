<%@ Page Title="Employee Leave System" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="EmployeeLeave.aspx.cs" Inherits="EmployeeLeaveSystem.EmployeeLeave.Pages.EmployeeLeave" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <link href="~/EmployeeLeave/Styles/employeeleave.css" rel="stylesheet" />

    <div class="employee-leave-page py-4">
        <div class="row mb-4">
            <div class="col-12">
                <div class="card shadow-sm">
                    <div class="card-body">
                        <div class="d-flex justify-content-between align-items-center mb-3">
                            <div>
                                <h2 class="card-title mb-0">Employee Leave Management</h2>
                                <p class="text-muted mb-0">Create, edit and view leave history in one responsive dashboard.</p>
                            </div>
                            <button type="button" class="btn btn-outline-secondary" onclick="window.location='/'">Back</button>
                        </div>

                        <asp:ValidationSummary ID="validationSummary" runat="server" CssClass="alert alert-danger" HeaderText="Please fix the following errors:" DisplayMode="BulletList" EnableClientScript="true" ValidationGroup="EmployeeForm" />
                        <asp:Literal ID="litMessage" runat="server" EnableViewState="false"></asp:Literal>

                        <div class="row g-3">
                            <div class="col-lg-4">
                                <div class="mb-3">
                                    <label for="txtEmployeeNumber" class="form-label">Employee Number</label>
                                    <asp:TextBox ID="txtEmployeeNumber" runat="server" CssClass="form-control" MaxLength="20"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvEmployeeNumber" runat="server" ControlToValidate="txtEmployeeNumber" ErrorMessage="Employee Number is required." CssClass="text-danger" Display="Dynamic" ValidationGroup="EmployeeForm" />
                                </div>
                            </div>
                            <div class="col-lg-4">
                                <div class="mb-3">
                                    <label for="txtEmployeeName" class="form-label">Employee Name</label>
                                    <asp:TextBox ID="txtEmployeeName" runat="server" CssClass="form-control" MaxLength="100"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvEmployeeName" runat="server" ControlToValidate="txtEmployeeName" ErrorMessage="Employee Name is required." CssClass="text-danger" Display="Dynamic" ValidationGroup="EmployeeForm" />
                                </div>
                            </div>
                            <div class="col-lg-4">
                                <div class="mb-3">
                                    <label for="txtBirthDate" class="form-label">Birth Date</label>
                                    <div class="input-group">
                                        <asp:TextBox ID="txtBirthDate" runat="server" CssClass="form-control" ReadOnly="true" Placeholder="Select birth date"></asp:TextBox>
                                        <button type="button" class="btn btn-outline-secondary" onclick="toggleCalendar('<%= calBirthDate.ClientID %>')" aria-label="Open calendar">Calendar</button>
                                    </div>
                                    <asp:RequiredFieldValidator ID="rfvBirthDate" runat="server" ControlToValidate="txtBirthDate" ErrorMessage="Birth Date is required." CssClass="text-danger" Display="Dynamic" ValidationGroup="EmployeeForm" />
                                </div>
                                <div class="calendar-container" id="birthDateCalendarWrapper">
                                    <asp:Calendar ID="calBirthDate" runat="server" OnSelectionChanged="calBirthDate_SelectionChanged" CssClass="calendar-control" Style="display:none;" />
                                </div>
                            </div>
                        </div>

                        <div class="row g-3 align-items-end">
                            <div class="col-lg-4">
                                <div class="mb-3">
                                    <label for="ddlQualification" class="form-label">Qualification</label>
                                    <asp:DropDownList ID="ddlQualification" runat="server" CssClass="form-select"></asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvQualification" runat="server" ControlToValidate="ddlQualification" InitialValue="0" ErrorMessage="Qualification is required." CssClass="text-danger" Display="Dynamic" ValidationGroup="EmployeeForm" />
                                </div>
                            </div>

                            <div class="col-lg-8 text-lg-end">
                                <asp:HiddenField ID="hfEmployeeId" runat="server" />
                                <asp:Button ID="btnNew" runat="server" Text="New" CssClass="btn btn-secondary me-2" OnClick="btnNew_Click" CausesValidation="false" />
                                <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-success me-2" OnClick="btnSave_Click" ValidationGroup="EmployeeForm" />
                                <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-primary me-2" OnClick="btnUpdate_Click" ValidationGroup="EmployeeForm" />
                                <%--<asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-danger me-2" OnClick="btnDelete_Click" OnClientClick="return confirm('Are you sure you want to delete this employee?');" CausesValidation="false" />--%>
                                <%--<asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="btn btn-outline-primary" OnClientClick="return printEmployee('<%= hfEmployeeId.ClientID %>','<%= txtEmployeeNumber.ClientID %>','<%= txtEmployeeName.ClientID %>','<%= txtBirthDate.ClientID %>','<%= ddlQualification.ClientID %>','<%= gvLeaves.ClientID %>');" CausesValidation="false" />--%>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div class="row">
            <div class="col-12">
                <div class="card shadow-sm">
                    <div class="card-body">
                        <h5 class="card-title">Employee List</h5>
                        <asp:GridView ID="gvEmployees" runat="server" CssClass="table table-striped table-hover"
                            AutoGenerateColumns="False" AllowPaging="True" AllowCustomPaging="True" PageSize="5" OnPageIndexChanging="gvEmployees_PageIndexChanging" OnRowCommand="gvEmployees_RowCommand"
                            DataKeyNames="EmployeeId">
                            <Columns>
                                <asp:BoundField DataField="EmployeeNumber" HeaderText="Employee Number" SortExpression="EmployeeNumber" />
                                <asp:BoundField DataField="EmployeeName" HeaderText="Employee Name" SortExpression="EmployeeName" />
                                <asp:BoundField DataField="BirthDate" HeaderText="Birth Date" DataFormatString="{0:yyyy-MM-dd}" />
                                <asp:BoundField DataField="QualificationName" HeaderText="Qualification" />
                                <asp:BoundField DataField="TotalLeaveDays" HeaderText="Total Leave Days" />
                                <asp:TemplateField HeaderText="Edit">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkSelect" runat="server" CommandName="SelectEmployee" CausesValidation="false"  CommandArgument='<%# Eval("EmployeeId") %>' CssClass="btn btn-sm btn-outline-primary">Edit</asp:LinkButton>

                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Delete">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteEmployee" CausesValidation="false" CommandArgument='<%# Eval("EmployeeId") %>' CssClass="btn btn-sm btn-outline-danger">Delete</asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Leaves">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkLeaves" runat="server" CommandName="ShowLeaves" CausesValidation="false"  CommandArgument='<%# Eval("EmployeeId") %>' CssClass="btn btn-sm btn-outline-success">Leaves</asp:LinkButton>

                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>

        <div class="modal fade" id="employeeLeavesModal" tabindex="-1" aria-labelledby="employeeLeavesModalLabel"  aria-hidden="true">
            <div class="modal-dialog modal-xl modal-dialog-scrollable">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title" id="employeeLeavesModalLabel">Employee Leaves - <asp:Label ID="lblModalEmployeeName" runat="server"></asp:Label></h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body">
                        <asp:HiddenField ID="hfModalEmployeeId" runat="server" />
                        <asp:HiddenField ID="hfSelectedLeaveId" runat="server" />
                        <asp:Literal ID="litLeaveMessage" runat="server" EnableViewState="false"></asp:Literal>
                        <asp:ValidationSummary ID="validationSummaryLeave" runat="server" CssClass="alert alert-danger" HeaderText="Please fix the following leave errors:" DisplayMode="BulletList" EnableClientScript="true" ValidationGroup="LeaveForm" />
                        <div class="row g-3 mb-3">
                            <div class="col-md-4">
                                <label class="form-label" for="ddlLeaveType">Leave Type</label>
                                <asp:DropDownList ID="ddlLeaveType" runat="server" CssClass="form-select"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvLeaveType" runat="server" ControlToValidate="ddlLeaveType" InitialValue="0" ErrorMessage="Leave Type is required." CssClass="text-danger" Display="Dynamic" />
                            </div>
                            <div class="col-md-4">
                                <label class="form-label" for="txtLeaveStartDate">Start Date</label>
                                <asp:TextBox ID="txtLeaveStartDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvLeaveStartDate" runat="server" ControlToValidate="txtLeaveStartDate" ErrorMessage="Start Date is required." CssClass="text-danger" Display="Dynamic" ValidationGroup="LeaveForm" />
                            </div>
                            <div class="col-md-4">
                                <label class="form-label" for="txtLeaveDuration">Duration (days)</label>
                                <asp:TextBox ID="txtLeaveDuration" runat="server" TextMode="Number" CssClass="form-control" Min="1" Max="30"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvLeaveDuration" runat="server" ControlToValidate="txtLeaveDuration" ErrorMessage="Duration is required." CssClass="text-danger" Display="Dynamic" ValidationGroup="LeaveForm" />
                                <asp:RangeValidator ID="rvLeaveDuration" runat="server" ControlToValidate="txtLeaveDuration" MinimumValue="1" MaximumValue="30" Type="Integer" ErrorMessage="Duration must be between 1 and 30 days." CssClass="text-danger" Display="Dynamic" ValidationGroup="LeaveForm" />
                            </div>
                        </div>
                        <div class="row mb-4">
                            <div class="col text-end">
                                <asp:Button ID="btnSaveLeave" runat="server" Text="Save" CssClass="btn btn-success me-2" OnClick="btnSaveLeave_Click" ValidationGroup="LeaveForm" />
                                <asp:Button ID="btnDeleteLeave" runat="server" CausesValidation="false" Text="Delete Leave" CssClass="btn btn-danger me-2" OnClick="btnDeleteLeave_Click" Enabled="false" OnClientClick="return confirm('Delete selected leave?');"  />
                                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                            </div>
                        </div>
                        <div class="table-responsive">
                            <asp:GridView ID="gvLeaves" runat="server" CssClass="table table-bordered table-hover"
                                AutoGenerateColumns="False" OnRowCommand="gvLeaves_RowCommand" DataKeyNames="LeaveId">
                                <Columns>
                                    <asp:BoundField DataField="LeaveTypeName" HeaderText="Leave Type" />
                                    <asp:BoundField DataField="StartDate" HeaderText="Start Date" DataFormatString="{0:yyyy-MM-dd}" />
                                    <asp:BoundField DataField="Duration" HeaderText="Duration" />
                                    <asp:BoundField DataField="EndDate" HeaderText="End Date" DataFormatString="{0:yyyy-MM-dd}" />
                                    <asp:TemplateField HeaderText="Select">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkSelectLeave" runat="server" CommandName="SelectLeave" CausesValidation="false" CommandArgument='<%# Eval("LeaveId") %>' CssClass="btn btn-sm btn-outline-primary">Select</asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Delete">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkDeleteLeave" runat="server" CommandName="DeleteLeave" CausesValidation="false" CommandArgument='<%# Eval("LeaveId") %>' CssClass="btn btn-sm btn-outline-danger" OnClientClick="return confirm('Delete this leave record?');">Delete</asp:LinkButton>-
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <script type="text/javascript" src="<%= ResolveUrl("~/EmployeeLeave/Scripts/employeeleave.js") %>"></script>
    </div>
</asp:Content>
