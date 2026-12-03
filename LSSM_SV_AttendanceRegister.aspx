<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSSM_SV_AttendanceRegister.aspx.cs" Inherits="LIMS.LSSM_SV_AttendanceRegister" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="container-fluid">

        <div class="panel panel-primary">

            <div class="panel-heading">
                <h3 class="panel-title">
                    <i class="glyphicon glyphicon-check"></i>
                    <asp:Label ID="lblTitle" runat="server" Text="Surveillance Audit Attendance Register" />
                </h3>
            </div>

            <div class="panel-body">

                <asp:HiddenField ID="hfPlanID" runat="server" />
                <asp:HiddenField ID="hfSaved" runat="server" />

                <%-- shown only when the page is opened without ?PlanID= --%>
                <asp:Panel ID="pnlPick" runat="server" Visible="false">
                    <div class="row">
                        <div class="col-md-6">
                            <label>Audit Plan</label>
                            <asp:DropDownList ID="ddlPlan" runat="server" CssClass="form-control"
                                AutoPostBack="true" OnSelectedIndexChanged="ddlPlan_SelectedIndexChanged" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="pnlMain" runat="server">

                    <h4 class="text-primary">Register Information</h4>
                    <hr />

                    <div class="row">
                        <div class="col-md-3">
                            <label>Plan No</label>
                            <asp:TextBox ID="txtPlanNo" runat="server" CssClass="form-control" ReadOnly="true" />
                        </div>
                        <div class="col-md-3">
                            <label>Assignment No</label>
                            <asp:TextBox ID="txtAssignmentNo" runat="server" CssClass="form-control" ReadOnly="true" />
                        </div>
                        <div class="col-md-6">
                            <label>Client</label>
                            <asp:TextBox ID="txtClient" runat="server" CssClass="form-control" ReadOnly="true" />
                        </div>
                    </div>

                    <br />

                    <div class="row">
                        <div class="col-md-3">
                            <label>Type of Audit</label>
                            <asp:TextBox ID="txtAuditType" runat="server" CssClass="form-control" ReadOnly="true" />
                        </div>
                        <div class="col-md-3">
                            <label>Reference Standard</label>
                            <asp:TextBox ID="txtStandard" runat="server" CssClass="form-control" ReadOnly="true" />
                        </div>
                        <div class="col-md-3">
                            <label>Audit Period</label>
                            <asp:TextBox ID="txtAuditPeriod" runat="server" CssClass="form-control" ReadOnly="true" />
                        </div>
                        <div class="col-md-3">
                            <label>Time</label>
                            <asp:TextBox ID="txtAuditTime" runat="server" CssClass="form-control" placeholder="09.00 - 18.00 WIB" />
                        </div>
                    </div>

                    <br />

                    <div class="row">
                        <div class="col-md-3">
                            <label>Attendance Date (first audit day)</label>
                            <asp:TextBox ID="txtAuditDate" runat="server" CssClass="form-control" TextMode="Date" />
                        </div>
                    </div>

                    <br />

                    <h4 class="text-primary">Attendees <small>(signatures are signed on the printed form)</small></h4>
                    <hr />

                    <asp:GridView ID="gvAttendance" runat="server" AutoGenerateColumns="False"
                        CssClass="table table-bordered table-striped"
                        OnRowCommand="gvAttendance_RowCommand">
                        <Columns>

                            <asp:TemplateField HeaderText="No" HeaderStyle-Width="50px">
                                <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Name">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtName" runat="server" CssClass="form-control" Text='<%# Eval("Name") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Department / Company">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtDepartment" runat="server" CssClass="form-control" Text='<%# Eval("Department") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderStyle-Width="60px">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkDelete" runat="server" CssClass="btn btn-danger btn-sm"
                                        CommandName="DeleteRow" CommandArgument='<%# Container.DataItemIndex %>'
                                        OnClientClick="return confirm('Delete this attendee?');">
                                        <span class="glyphicon glyphicon-trash"></span>
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                    </asp:GridView>

                    <div class="text-right">
                        <asp:Button ID="btnAddRow" runat="server" Text="+ Add Attendee" CssClass="btn btn-info" OnClick="btnAddRow_Click" />
                    </div>

                    <hr />

                    <div class="text-center">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                        <asp:Button ID="btnGenerate" runat="server" Text="Generate Attendance Register" CssClass="btn btn-success" OnClick="btnGenerate_Click" />
<%--                        <asp:Button ID="btnNext" runat="server" Text="Next >>" CssClass="btn btn-warning" OnClick="btnNext_Click" />--%>
                    </div>

                </asp:Panel>

            </div>
        </div>
    </div>
</asp:Content>
