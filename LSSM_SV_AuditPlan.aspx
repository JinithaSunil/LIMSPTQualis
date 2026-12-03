<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSSM_SV_AuditPlan.aspx.cs" Inherits="LIMS.LSSM_SV_AuditPlan" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="container-fluid">

        <div class="panel panel-primary">

            <div class="panel-heading">
                <h3 class="panel-title">
                    <i class="glyphicon glyphicon-list-alt"></i>
                    <asp:Label ID="lblTitle" runat="server" Text="Surveillance Audit Plan" />
                </h3>
            </div>

            <div class="panel-body">

                <asp:HiddenField ID="hfPlanID" runat="server" />
                <asp:HiddenField ID="hfAssignmentID" runat="server" />
                <asp:HiddenField ID="hfStage" runat="server" />

                <!-- ================= General Information ================= -->
                <h4 class="text-primary">General Information</h4>
                <hr />

                <div class="row">
                    <div class="col-md-6">
                        <label>Audit Assignment</label>
                        <asp:DropDownList ID="ddlAssignment" runat="server" CssClass="form-control"
                            AutoPostBack="true" OnSelectedIndexChanged="ddlAssignment_SelectedIndexChanged" />
                    </div>
                    <div class="col-md-3">
                        <label>Plan No</label>
                        <asp:TextBox ID="txtPlanNo" runat="server" CssClass="form-control" ReadOnly="true" />
                    </div>
                    <div class="col-md-3">
                        <label>Plan Date</label>
                        <asp:TextBox ID="txtPreparedDate" runat="server" TextMode="Date" CssClass="form-control" />
                    </div>
                </div>

                <br />

                <div class="row">
                    <div class="col-md-6">
                        <label>Client</label>
                        <asp:TextBox ID="txtClient" runat="server" CssClass="form-control" ReadOnly="true" />
                    </div>
                    <div class="col-md-6">
                        <label>Client Representative</label>
                        <asp:TextBox ID="txtRepresentative" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <br />

                <div class="row">
                    <div class="col-md-6">
                        <label>Client Address</label>
                        <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" ReadOnly="true" />
                    </div>
                    <div class="col-md-6">
                        <label>Audit Location</label>
                        <asp:TextBox ID="txtLocation" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" ReadOnly="true" />
                    </div>
                </div>

                <br />

                <div class="row">
                    <div class="col-md-4">
                        <label>Certified Scope (Ruang lingkup tersertifikasi)</label>
                        <asp:TextBox ID="txtScope" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
                    </div>
                    <div class="col-md-4">
                        <label>Scope Extension (Penambahan Ruang Lingkup) - optional</label>
                        <asp:TextBox ID="txtScopeExt" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
                    </div>
                    <div class="col-md-4">
                        <label>Audit Criteria</label>
                        <asp:TextBox ID="txtCriteria" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <br />

                <div class="row">
                    <div class="col-md-3">
                        <label>Audit Type</label>
                        <asp:TextBox ID="txtCertType" runat="server" CssClass="form-control" ReadOnly="true" />
                    </div>
                    <div class="col-md-3">
                        <label>Audit Period</label>
                        <asp:TextBox ID="txtAuditPeriod" runat="server" CssClass="form-control" ReadOnly="true" />
                    </div>
                    <div class="col-md-3">
                        <label>Language Used</label>
                        <asp:DropDownList ID="ddlLanguage" runat="server" CssClass="form-control">
                            <asp:ListItem>Bahasa Indonesia</asp:ListItem>
                            <asp:ListItem>English</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-3">
                        <label>Audit Duration (Mandays)</label>
                        <asp:TextBox ID="txtMandays" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <br />

                <!-- ================= Objectives ================= -->
                <h4 class="text-primary">Audit Objectives</h4>
                <hr />

                <asp:TextBox ID="txtAuditObjectives" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="5" />

                <br />

                <!-- ================= Team ================= -->
                <h4 class="text-primary">Audit Team <small>(from the assignment)</small></h4>
                <hr />

                <asp:GridView ID="gvTeam" runat="server" AutoGenerateColumns="False"
                    CssClass="table table-bordered table-striped" EmptyDataText="Select an assignment to load the team.">
                    <Columns>
                        <asp:BoundField DataField="TeamRole" HeaderText="Role" />
                        <asp:BoundField DataField="EmployeeName" HeaderText="Name" />
                    </Columns>
                </asp:GridView>

                <br />

                <!-- ================= Schedule ================= -->
                <h4 class="text-primary">Audit Schedule</h4>
                <hr />

                <div class="table-responsive">
                    <asp:GridView ID="gvSchedule" runat="server" AutoGenerateColumns="False"
                        CssClass="table table-bordered table-hover"
                        OnRowDataBound="gvSchedule_RowDataBound"
                        OnRowCommand="gvSchedule_RowCommand">
                        <Columns>

                            <asp:TemplateField HeaderText="Date" HeaderStyle-Width="150px">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtDate" runat="server" CssClass="form-control" TextMode="Date"
                                        Text='<%# Eval("AuditDate") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="From" HeaderStyle-Width="110px">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtFrom" runat="server" CssClass="form-control" TextMode="Time"
                                        Text='<%# Eval("FromTime") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="To" HeaderStyle-Width="110px">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtTo" runat="server" CssClass="form-control" TextMode="Time"
                                        Text='<%# Eval("ToTime") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Unit / Process (one line each, start sub-items with '-')">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtProcess" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="5"
                                        Text='<%# Eval("ProcessName") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Auditor" HeaderStyle-Width="150px">
                                <ItemTemplate>
                                    <asp:DropDownList ID="ddlAuditor" runat="server" CssClass="form-control" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Auditee" HeaderStyle-Width="150px">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtAuditee" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2"
                                        Text='<%# Eval("Auditee") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Clause Reference" HeaderStyle-Width="200px">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtClause" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2"
                                        Text='<%# Eval("ClauseReference") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderStyle-Width="60px">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkDelete" runat="server" CssClass="btn btn-danger btn-sm"
                                        CommandName="DeleteRow" CommandArgument='<%# Container.DataItemIndex %>'
                                        OnClientClick="return confirm('Delete this schedule row?');">
                                        <span class="glyphicon glyphicon-trash"></span>
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                    </asp:GridView>
                </div>

                <div class="text-right">
                    <asp:Button ID="btnAddRow" runat="server" Text="+ Add Row" CssClass="btn btn-info" OnClick="btnAddRow_Click" />
                </div>

                <hr />

                <!-- ================= Approval ================= -->
                <div class="row">
                    <div class="col-md-6">
                        <label>Prepared By (signs the plan)</label>
                        <asp:DropDownList ID="ddlPreparedBy" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-6">
                        <label>Remarks</label>
                        <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
                    </div>
                </div>

                <br />

                <div class="text-center">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
<%--                    <asp:Button ID="btnApprove" runat="server" Text="Approve Plan" CssClass="btn btn-primary" OnClick="btnApprove_Click" />--%>
                    <asp:Button ID="btnGenerate" runat="server" Text="Generate Audit Plan" CssClass="btn btn-success" OnClick="btnGenerate_Click" />
<%--                    <asp:Button ID="btnNext" runat="server" Text="Next >>" CssClass="btn btn-warning" OnClick="btnNext_Click" />--%>
                </div>

            </div>
        </div>
    </div>
</asp:Content>
