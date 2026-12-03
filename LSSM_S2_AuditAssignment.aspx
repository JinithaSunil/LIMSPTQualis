<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSSM_S2_AuditAssignment.aspx.cs" Inherits="LIMS.LSSM_S2_AuditAssignment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="container-fluid">

        <div class="panel panel-primary">

            <div class="panel-heading">
                <h3 class="panel-title">
                    <i class="glyphicon glyphicon-user"></i>
                    <asp:Label ID="lblTitle" runat="server" />
                </h3>
            </div>

            <div class="panel-body">

                <asp:HiddenField ID="hfAssignmentID" runat="server" />
                <asp:HiddenField ID="hfApplicationID" runat="server" />

                <!-- ================= Assignment Information ================= -->
                <h4 class="text-primary">Assignment Information</h4>
                <hr />

                <div class="row">

                    <div class="col-md-3">
                        <label>Assignment No</label>
                        <asp:TextBox ID="txtAssignmentNo" runat="server" CssClass="form-control" ReadOnly="true" />
                    </div>

                    <div class="col-md-3">
                        <label>Assignment Date</label>
                        <asp:TextBox ID="txtAssignmentDate" runat="server" TextMode="Date" CssClass="form-control" />
                    </div>

                    <div class="col-md-3">
                        <label>Status</label>
                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control" Enabled="false">
                            <asp:ListItem>Draft</asp:ListItem>
                            <asp:ListItem>Assigned</asp:ListItem>
                            <asp:ListItem>Approved</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <%-- Stage II only: source report --%>
                    <asp:Panel ID="pnlS2Source" runat="server" CssClass="col-md-3" Visible="false">
                        <label>Stage I Report</label>
                        <asp:DropDownList ID="ddlStage1Report" runat="server" CssClass="form-control"
                            AutoPostBack="true" OnSelectedIndexChanged="ddlStage1Report_SelectedIndexChanged" />
                    </asp:Panel>

                </div>

                <br />

                <!-- ================= Organization ================= -->
                <h4 class="text-primary">Organization Details</h4>
                <hr />

                <div class="row">
                    <div class="col-md-6">
                        <label>Company</label>
                        <asp:TextBox ID="txtCompany" runat="server" CssClass="form-control" ReadOnly="true" />
                    </div>
                    <div class="col-md-6">
                        <label>Contact Person</label>
                        <asp:TextBox ID="txtContactPerson" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <br />

                <div class="row">
                    <div class="col-md-8">
                        <label>Company Address</label>
                        <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" Rows="3" TextMode="MultiLine" />
                    </div>
                    <div class="col-md-4">
                        <label>Telephone</label>
                        <asp:TextBox ID="txtTelephone" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <br />

                <div class="row">
                    <div class="col-md-6">
                        <label>Certification Scope</label>
                        <asp:TextBox ID="txtScope" runat="server" Rows="4" TextMode="MultiLine" CssClass="form-control" />
                    </div>

                    <div class="col-md-3">
                        <label>Standard</label>
                        <asp:DropDownList ID="ddlStandard" runat="server" CssClass="form-control">
                            <asp:ListItem>ISO 9001:2015</asp:ListItem>
                            <asp:ListItem>ISO 14001:2015</asp:ListItem>
                            <asp:ListItem>ISO 45001:2018</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div class="col-md-3">
                        <label>Certification Type</label>
                        <asp:DropDownList ID="ddlCertificationType" runat="server" CssClass="form-control">
                            <asp:ListItem>Initial</asp:ListItem>
                            <asp:ListItem>Surveillance</asp:ListItem>
                            <asp:ListItem>Recertification</asp:ListItem>
                            <asp:ListItem>Transfer</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>

                <br />

                <!-- ================= Audit Schedule ================= -->
                <h4 class="text-primary">Audit Schedule</h4>
                <hr />

                <div class="row">
                    <div class="col-md-3">
                        <label>Audit Start</label>
                        <asp:TextBox ID="txtAuditStart" runat="server" TextMode="Date" CssClass="form-control" />
                    </div>
                    <div class="col-md-3">
                        <label>Audit End</label>
                        <asp:TextBox ID="txtAuditEnd" runat="server" TextMode="Date" CssClass="form-control" />
                    </div>
                    <div class="col-md-6">
                        <label>Audit Location</label>
                        <asp:TextBox ID="txtAuditLocation" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <br />

                <!-- ================= Audit Team ================= -->
                <h4 class="text-primary">Audit Team</h4>
                <hr />

                <asp:GridView ID="gvAuditTeam" runat="server" AutoGenerateColumns="False"
                    CssClass="table table-bordered table-striped"
                    OnRowDataBound="gvAuditTeam_RowDataBound">
                    <Columns>

                        <asp:TemplateField HeaderText="Role">
                            <ItemTemplate>
                                <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-control">
                                    <asp:ListItem>Lead Auditor</asp:ListItem>
                                    <asp:ListItem>Auditor</asp:ListItem>
                                    <asp:ListItem>Auditor in Trainee</asp:ListItem>
                                    <asp:ListItem>Technical Expert</asp:ListItem>
                                    <asp:ListItem>Observer</asp:ListItem>
                                    <asp:ListItem>Translator</asp:ListItem>
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Employee">
                            <ItemTemplate>
                                <asp:DropDownList ID="ddlEmployee" runat="server" CssClass="form-control" />
                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>
                </asp:GridView>

                <div class="text-right">
                    <asp:Button ID="btnAddMember" runat="server" Text="Add Team Member"
                        CssClass="btn btn-info" OnClick="btnAddMember_Click" />
                </div>

                <hr />

                <label>Assignment Instructions</label>
                <asp:TextBox ID="txtInstructions" runat="server" Rows="5" TextMode="MultiLine" CssClass="form-control" />

                <br />

                <%--  <div class="text-right">
                    <asp:Button ID="btnSave" runat="server" Text="Save Draft"
                        CssClass="btn btn-default" OnClick="btnSave_Click" />
                    <asp:Button ID="btnSubmit" runat="server" Text="Assign Team"
                        CssClass="btn btn-primary" OnClick="btnSubmit_Click" />
                    <asp:Button ID="btnGenerate" runat="server" Text="Generate Assignment Letter"
                        CssClass="btn btn-success" OnClick="btnGenerate_Click" />
                </div>--%>
                <div class="text-center">
                    <asp:Button ID="btnSave" runat="server" Text="Save"
                        CssClass="btn btn-primary" OnClick="btnSave_Click" />
                    <asp:Button ID="btnCancel" runat="server" Text="Cancel"
                        CssClass="btn btn-default" OnClick="btnCancel_Click" CausesValidation="false" />
                </div>

            </div>
        </div>
    </div>
</asp:Content>
