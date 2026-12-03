<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSPro_AuditPlan.aspx.cs" Inherits="LIMS.LSPro_AuditPlan" EnableSessionState="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .form-row-gap { margin-bottom: 12px; }
        .field-label { font-weight: bold; padding-top: 7px; }
        .audit-grid { width: 100%; border-collapse: collapse; }
        .audit-grid th { background-color: #b8cce4; text-align: center; vertical-align: middle; font-size: 13px; border: 1px solid #000 !important; padding: 6px; }
        .audit-grid td { border: 1px solid #000 !important; vertical-align: top; font-size: 13px; padding: 6px; }
        .audit-grid td.day-cell { font-weight: bold; background-color: #eef3fa; white-space: nowrap; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="container-fluid">
        <!-- Hidden Fields -->
        <asp:HiddenField ID="hfRecordID" runat="server" />
        <asp:HiddenField ID="hfEditRowID" runat="server" Value="0" />
        <asp:HiddenField ID="hfAuditPlanMasterId" runat="server" Value="0" />

        <asp:Label runat="server" ID="lblMessage"></asp:Label>

        <!-- ================= AUDIT DETAILS ================= -->
        <div class="panel panel-primary" style="margin-top: 22px;">
            <div class="panel-heading">
                <h4 class="panel-title">Audit Plan</h4>
            </div>
            <div class="panel-body">

                <!-- Application Number -->
                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Application Number <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:DropDownList runat="server" ID="ddlApplicationNumber" CssClass="form-control"
                            AutoPostBack="true" OnSelectedIndexChanged="ddlApplicationNumber_SelectedIndexChanged">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvApplicationNumber" runat="server"
                            ControlToValidate="ddlApplicationNumber" ValidationGroup="vgMain"
                            InitialValue="" Display="Dynamic" CssClass="text-danger"
                            ErrorMessage="Application Number is required." />
                    </div>
                </div>

                <!-- Audit Type -->
                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Audit Type <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtAuditType" runat="server" CssClass="form-control" MaxLength="100" />
                        <asp:RequiredFieldValidator ID="rfvAuditType" runat="server"
                            ControlToValidate="txtAuditType" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger"
                            ErrorMessage="Audit Type is required." />
                    </div>
                </div>

                <!-- Company Name & Address -->
                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Company Name &amp; Address <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtCompanyNameAddress" runat="server" CssClass="form-control" Rows="2" TextMode="MultiLine" MaxLength="500" />
                        <asp:RequiredFieldValidator ID="rfvCompanyNameAddress" runat="server"
                            ControlToValidate="txtCompanyNameAddress" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger"
                            ErrorMessage="Company Name &amp; Address is required." />
                    </div>
                </div>

                <!-- Factory Name & Address -->
                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Factory Name &amp; Address <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtFactoryNameAddress" runat="server" CssClass="form-control" Rows="2" TextMode="MultiLine" MaxLength="500" />
                        <asp:RequiredFieldValidator ID="rfvFactoryNameAddress" runat="server"
                            ControlToValidate="txtFactoryNameAddress" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger"
                            ErrorMessage="Factory Name &amp; Address is required." />
                    </div>
                </div>

                <!-- Audit Date -->
                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Audit Date <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <div class="row">
                            <div class="col-md-4">
                                <asp:TextBox ID="txtAuditStartDate" runat="server" CssClass="form-control" TextMode="Date" />
                                <asp:RequiredFieldValidator ID="rfvAuditStartDate" runat="server"
                                    ControlToValidate="txtAuditStartDate" ValidationGroup="vgMain"
                                    Display="Dynamic" CssClass="text-danger"
                                    ErrorMessage="Start date is required." />
                            </div>
                            <div class="col-md-1 text-center field-label">to</div>
                            <div class="col-md-4">
                                <asp:TextBox ID="txtAuditEndDate" runat="server" CssClass="form-control" TextMode="Date" />
                                <asp:RequiredFieldValidator ID="rfvAuditEndDate" runat="server"
                                    ControlToValidate="txtAuditEndDate" ValidationGroup="vgMain"
                                    Display="Dynamic" CssClass="text-danger"
                                    ErrorMessage="End date is required." />
                                <asp:CompareValidator ID="cvAuditDateRange" runat="server"
                                    ControlToValidate="txtAuditEndDate" ControlToCompare="txtAuditStartDate"
                                    Operator="GreaterThanEqual" Type="Date" ValidationGroup="vgMain"
                                    Display="Dynamic" CssClass="text-danger"
                                    ErrorMessage="End date must be on/after start date." />
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Observer Regulator -->
                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Observer Regulator</div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtObserverRegulator" runat="server" CssClass="form-control" MaxLength="200" />
                        <asp:RegularExpressionValidator ID="revObserverRegulator" runat="server"
                            ControlToValidate="txtObserverRegulator" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger"
                            ValidationExpression="^[a-zA-Z0-9\s\.,\-/&amp;()#']*$"
                            ErrorMessage="Only letters, numbers and basic punctuation allowed." />
                    </div>
                </div>

                <!-- Reference Standard -->
                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Reference Standard <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtReferenceStandard" runat="server" CssClass="form-control" Text="" MaxLength="200" />
                        <asp:RequiredFieldValidator ID="rfvReferenceStandard" runat="server"
                            ControlToValidate="txtReferenceStandard" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger"
                            ErrorMessage="Reference Standard is required." />
                    </div>
                </div>

                <!-- Product Name -->
                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Product Name <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtProductName" runat="server" CssClass="form-control" MaxLength="200" />
                        <asp:RequiredFieldValidator ID="rfvProductName" runat="server"
                            ControlToValidate="txtProductName" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger"
                            ErrorMessage="Product Name is required." />
                    </div>
                </div>

                <!-- Brand Name -->
                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Brand Name <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtBrandName" runat="server" CssClass="form-control" MaxLength="200" />
                        <asp:RequiredFieldValidator ID="rfvBrandName" runat="server"
                            ControlToValidate="txtBrandName" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger"
                            ErrorMessage="Brand Name is required." />
                    </div>
                </div>

            </div>
        </div>

        <!-- ================= AUDITOR TEAM ================= -->
        <div class="panel panel-default">
            <div class="panel-heading">
                <h4 class="panel-title">AUDITOR TEAM</h4>
            </div>

            <div class="panel-body">
                <div class="row">
                    <div class="col-md-3">
                        <label>Role <span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-control"
                            AutoPostBack="true" OnSelectedIndexChanged="ddlRole_SelectedIndexChanged">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvRole" runat="server"
                            ControlToValidate="ddlRole" ValidationGroup="vgTeam"
                            InitialValue="" Display="Dynamic" CssClass="text-danger"
                            ErrorMessage="Role is required." />
                    </div>

                    <div class="col-md-3">
                        <label>Employee <span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddlEmployee" runat="server" CssClass="form-control"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvEmployee" runat="server"
                            ControlToValidate="ddlEmployee" ValidationGroup="vgTeam"
                            InitialValue="" Display="Dynamic" CssClass="text-danger"
                            ErrorMessage="Employee is required." />
                    </div>

                    <div class="col-md-3 lspro-field">
                        <label class="lspro-label">Team Lead</label>
                        <asp:DropDownList ID="ddlIsTeamLead" runat="server" CssClass="form-control">
                            <asp:ListItem Text="No" Value="false" />
                            <asp:ListItem Text="Yes" Value="true" />
                        </asp:DropDownList>
                    </div>

                    <div class="col-md-2">
                        <asp:Button ID="btnAddMember" runat="server" Text="Add Team Member"
                            CssClass="btn btn-info" Style="margin-top: 27px;"
                            OnClick="btnAddMember_Click" ValidationGroup="vgTeam" />
                    </div>
                </div>
            </div>

            <div class="panel-body">
                <asp:GridView ID="gvPanelMembersList" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered"
                    DataKeyNames="AuditorTeamMasterId"
                    OnRowCommand="gvPanelMembersList_RowCommand"
                    EmptyDataText="No team members added yet.">
                    <Columns>
                        <asp:TemplateField HeaderText="#">
                            <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="AuditorTeamEmaployeeName" HeaderText="Employee Name" />
                        <asp:BoundField DataField="RoleName" HeaderText="Role" />
                        <asp:TemplateField HeaderText="Team Lead">
                            <ItemTemplate><%# Convert.ToBoolean(Eval("IsLeadAuditor")) ? "Yes" : "No" %></ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-danger btn-sm"
                                    CommandName="DeleteMember"
                                    CommandArgument='<%# Eval("AuditorTeamMasterId") %>'
                                    OnClientClick="return confirm('Delete this member?');" Text="Delete" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>

        <!-- ================= AUDIT SCHEDULE ================= -->
        <div class="panel panel-default">
            <div class="panel-heading">
                <h4 class="panel-title">Audit Schedule</h4>
            </div>
            <div class="panel-body">

                <div class="row form-row-gap">
                    <div class="col-md-2">
                        <label>Day No <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtDayNo" runat="server" CssClass="form-control" TextMode="Number" min="1" placeholder="1" />
                        <asp:RequiredFieldValidator ID="rfvDayNo" runat="server"
                            ControlToValidate="txtDayNo" ValidationGroup="vgRow"
                            Display="Dynamic" CssClass="text-danger"
                            ErrorMessage="Day No is required." />
                        <asp:RangeValidator ID="rvDayNo" runat="server"
                            ControlToValidate="txtDayNo" ValidationGroup="vgRow"
                            Type="Integer" MinimumValue="1" MaximumValue="99"
                            Display="Dynamic" CssClass="text-danger"
                            ErrorMessage="Enter 1 - 99." />
                    </div>
                    <div class="col-md-2">
                        <label>Day Date <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtDayDate" runat="server" CssClass="form-control" TextMode="Date" />
                        <asp:RequiredFieldValidator ID="rfvDayDate" runat="server"
                            ControlToValidate="txtDayDate" ValidationGroup="vgRow"
                            Display="Dynamic" CssClass="text-danger"
                            ErrorMessage="Day Date is required." />
                    </div>
                    <div class="col-md-2">
                        <label>Date / Time <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtTimeSlot" runat="server" CssClass="form-control" placeholder="09.00 - 09.30" />
                        <asp:RequiredFieldValidator ID="rfvTimeSlot" runat="server"
                            ControlToValidate="txtTimeSlot" ValidationGroup="vgRow"
                            Display="Dynamic" CssClass="text-danger"
                            ErrorMessage="Time is required." />
                        <asp:RegularExpressionValidator ID="revTimeSlot" runat="server"
                            ControlToValidate="txtTimeSlot" ValidationGroup="vgRow"
                            Display="Dynamic" CssClass="text-danger"
                            ValidationExpression="^\d{1,2}[\.:]\d{2}\s*-\s*\d{1,2}[\.:]\d{2}$"
                            ErrorMessage="Format: HH.MM - HH.MM" />
                    </div>
                    <div class="col-md-3">
                        <label>Auditor <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtAuditor" runat="server" CssClass="form-control" placeholder="All Auditor / System Auditor / Technical Auditor" />
                        <asp:RequiredFieldValidator ID="rfvAuditor" runat="server"
                            ControlToValidate="txtAuditor" ValidationGroup="vgRow"
                            Display="Dynamic" CssClass="text-danger"
                            ErrorMessage="Auditor is required." />
                    </div>
                    <div class="col-md-3">
                        <label>Auditee / Department <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtAuditee" runat="server" CssClass="form-control" placeholder="All Department / Top Management" />
                        <asp:RequiredFieldValidator ID="rfvAuditee" runat="server"
                            ControlToValidate="txtAuditee" ValidationGroup="vgRow"
                            Display="Dynamic" CssClass="text-danger"
                            ErrorMessage="Auditee/Department is required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-12">
                        <label>Clausal standard <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtClause" runat="server" CssClass="form-control" Rows="2" TextMode="MultiLine"
                            placeholder="Opening Meeting / 4.4 Quality Management System ..." MaxLength="500" />
                        <asp:RequiredFieldValidator ID="rfvClause" runat="server"
                            ControlToValidate="txtClause" ValidationGroup="vgRow"
                            Display="Dynamic" CssClass="text-danger"
                            ErrorMessage="Clausal standard is required." />
                    </div>
                </div>

                <div style="margin-bottom: 15px;">
                    <asp:Button ID="btnAdd" runat="server" Text="Add to Schedule"
                        CssClass="btn btn-primary btn-sm" OnClick="btnAdd_Click" ValidationGroup="vgRow" />
                    <asp:Button ID="btnCancelEdit" runat="server" Text="Cancel Edit"
                        CssClass="btn btn-default btn-sm" OnClick="btnCancelEdit_Click"
                        CausesValidation="false" Visible="false" />
                </div>

                <div class="table-responsive">
                    <asp:GridView ID="gvAuditPlan" runat="server" AutoGenerateColumns="False"
                        CssClass="table audit-grid" GridLines="None" CellSpacing="0"
                        DataKeyNames="AuditScheduleMasterId"
                        EmptyDataText="No audit schedule rows added yet."
                        OnRowCommand="gvAuditPlan_RowCommand">
                        <Columns>
                            <asp:TemplateField HeaderText="Day" ItemStyle-CssClass="day-cell" ItemStyle-Width="16%">
                                <ItemTemplate>
                                    <%# "Day " + Eval("AuditScheduleDayNumber") + (Eval("AuditScheduleDate") == DBNull.Value ? "" : " / " + Convert.ToDateTime(Eval("AuditScheduleDate")).ToString("dd MMM, yyyy")) %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="AuditScheduleTime" HeaderText="Date / Time" ItemStyle-Width="12%" />
                            <asp:BoundField DataField="AuditScheduleAuditorName" HeaderText="Auditor" ItemStyle-Width="15%" />
                            <asp:BoundField DataField="AuditScheduleAuditorDepartment" HeaderText="Auditee / Department" ItemStyle-Width="19%" />
                            <asp:TemplateField HeaderText="Clausal standard" ItemStyle-Width="28%">
                                <ItemTemplate>
                                    <%# Server.HtmlEncode(Convert.ToString(Eval("AuditScheduleClausalstandard"))).Replace("\n", "<br />") %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRow" CommandArgument='<%# Eval("AuditScheduleMasterId") %>' CausesValidation="false">Edit</asp:LinkButton> |
                                    <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteRow" CommandArgument='<%# Eval("AuditScheduleMasterId") %>' CausesValidation="false" CssClass="text-danger" OnClientClick="return confirm('Delete this row?');">Delete</asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>

        <!-- ================= SIGN-OFF ================= -->
        <div class="panel panel-default">
            <div class="panel-heading">
                <h4 class="panel-title">Sign-off</h4>
            </div>
            <div class="panel-body">
                <div class="row">
                    <div class="col-md-6">
                        <label>Lead Auditor <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtLeadAuditor" runat="server" CssClass="form-control" MaxLength="200" />
                        <asp:RequiredFieldValidator ID="rfvLeadAuditor" runat="server"
                            ControlToValidate="txtLeadAuditor" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger"
                            ErrorMessage="Lead Auditor is required." />
                    </div>
                </div>
            </div>
        </div>

        <!-- ================= VALIDATION SUMMARY ================= -->
        <asp:ValidationSummary ID="vsMain" runat="server" ValidationGroup="vgMain"
            CssClass="alert alert-danger" HeaderText="Please correct the following:" DisplayMode="BulletList" />
        <asp:ValidationSummary ID="vsTeam" runat="server" ValidationGroup="vgTeam"
            CssClass="alert alert-danger" HeaderText="Auditor Team:" DisplayMode="BulletList" />
        <asp:ValidationSummary ID="vsRow" runat="server" ValidationGroup="vgRow"
            CssClass="alert alert-danger" HeaderText="Audit Schedule:" DisplayMode="BulletList" />

        <!-- ================= BUTTONS ================= -->
        <div class="text-end mt-4" style="margin-bottom: 30px;">
            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" ValidationGroup="vgMain" />
            <asp:Button ID="btnGenerate" runat="server" Text="Generate Audit Plan" CssClass="btn btn-success" OnClick="btnGenerate_Click" ValidationGroup="vgMain" />
            <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="btn btn-info" OnClick="btnPrint_Click" />

            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-default" OnClick="btnClear_Click" CausesValidation="false" />
        </div>
    </div>
</asp:Content>
