<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSSM_PanelAssignment.aspx.cs" Inherits="LIMS.LSSM_PanelAssignment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <asp:MultiView ID="mvWizard" runat="server">
        <asp:View ID="vwAuditReportStage1" runat="server">
            <div class="container-fluid">

                <div class="panel panel-primary" style="margin-top: 22px;">
                    <div class="panel-heading">
                        <h4 class="panel-title">Panel Team Assignment
                        </h4>
                    </div>
                    <div class="panel-body">
                        <asp:HiddenField ID="hfAssignmentID" runat="server" />
                        <asp:HiddenField ID="hfReportID" runat="server" />
                        <asp:Label runat="server" ID="lblMessage"></asp:Label>

                        <div class="row">
                            <div class="col-md-3">
                                <label>Assignment No</label>
                                <asp:DropDownList ID="ddlAssignmentNumber" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlAssignmentNumber_SelectedIndexChanged">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlAssignmentNumber" Display="Dynamic"
                                    ErrorMessage="Please select a Assignment Number" CssClass="error-message" />
                                <%--<asp:TextBox ID="txtAssignmentNo" runat="server" CssClass="form-control" ReadOnly="true" />--%>
                            </div>

                            <div class="col-md-3">
                                <label>Assignment Date</label>
                                <asp:TextBox ID="txtAssignmentDate" runat="server" CssClass="form-control" TextMode="Date" />
                            </div>

                            <div class="col-md-6">
                                <label>Subject</label>
                                <asp:TextBox ID="txtSubject" runat="server" CssClass="form-control" Text="PANEL TEAM ASSIGNMENT LETTER" />
                            </div>
                        </div>

                    </div>
                </div>

                <div class="panel panel-default">
                    <div class="panel-heading">
                        <h4 class="panel-title">Company Information</h4>
                    </div>

                    <div class="panel-body">
                        <div class="row">
                            <div class="col-md-6">
                                <label>Company Name</label>
                                <asp:TextBox ID="txtCompany" runat="server" CssClass="form-control" ReadOnly="true" />
                            </div>

                            <div class="col-md-6">
                                <label>Address</label>
                                <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" ReadOnly="true" Rows="2" TextMode="MultiLine" />
                            </div>
                        </div>
                        <br />

                        <div class="row">
                            <div class="col-md-4">
                                <label>Phone</label>
                                <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" ReadOnly="true" />
                            </div>

                            <div class="col-md-4">
                                <label>Standard</label>
                                <asp:TextBox ID="txtStandard" runat="server" CssClass="form-control" ReadOnly="true" />
                            </div>

                            <div class="col-md-4">
                                <label>Certification Type</label>
                                <asp:TextBox ID="txtCertificationType" runat="server" CssClass="form-control" ReadOnly="true" />
                            </div>
                        </div>

                        <br />
                        <div class="row">
                            <div class="col-md-12">
                                <label>Certification Scope</label>
                                <asp:TextBox ID="txtScope" runat="server" CssClass="form-control" ReadOnly="true" Rows="3" TextMode="MultiLine" />
                            </div>
                        </div>
                    </div>
                </div>

                <div class="panel panel-default">
                    <div class="panel-heading">
                        <h4 class="panel-title">Panel Members</h4>
                    </div>

                    <div class="panel-body">
                        <div class="row">
                            <div class="col-md-3">
                                <label>Role</label>
                                <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlRole_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>

                            <div class="col-md-3">
                                <label>Employee</label>
                                <asp:DropDownList ID="ddlEmployee" runat="server" CssClass="form-control">
                                </asp:DropDownList>
                            </div>

                            <div class="col-md-2">
                                <asp:Button ID="btnAddMember" runat="server" Text="Add Team Member" CssClass="btn btn-info" Style="margin-top: 27px;" OnClick="btnAddMember_Click" />
                            </div>

                        </div>
                    </div>

                    <div class="panel-body">

                        <%--<asp:GridView ID="gvPanelMembersList" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered"
                            DataKeyNames="PanelTeamAssignmentMemberID" 
                            OnRowCommand="gvPanelMembersList_RowCommand"
                            OnRowDeleting="gvPanelMembersList_RowDeleting" 
                            EmptyDataText="No panel members added yet.">--%>

                        <asp:GridView ID="gvPanelMembersList" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered"
                            DataKeyNames="PanelTeamAssignmentMemberID"
                            OnRowCommand="gvPanelMembersList_RowCommand"
                            OnRowDeleting="gvPanelMembersList_RowDeleting"
                            OnRowDataBound="gvPanelMembersList_RowDataBound"
                            EmptyDataText="No panel members added yet.">

                            <Columns>
                                <asp:TemplateField HeaderText="#" ItemStyle-Width="40px">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Panel Member Name">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEmployeeName" runat="server"
                                            Text='<%# Eval("EmployeeName") ?? Eval("EmployeeID") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Position">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRole" runat="server" Text='<%# Eval("TeamRole") ?? "-" %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Sequence No.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSequenceNo" runat="server" Text='<%# Eval("SequenceNo") ?? "-" %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Action" ItemStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-danger btn-sm"
                                            CommandName="DeleteMember" CommandArgument='<%# Eval("PanelTeamAssignmentMemberID") %>'
                                            OnClientClick="return confirm('Delete this member?');" Text="Delete" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>

                    </div>
                </div>

                <div class="panel panel-default">
                    <div class="panel-heading">
                        <h4 class="panel-title">Approval</h4>
                    </div>
                    <div class="panel-body">
                        <div class="row">
                            <div class="col-md-6">
                                <label>Prepared By</label>
                                <asp:TextBox ID="txtCreatedBy" runat="server" CssClass="form-control" ReadOnly />
                                <%--<asp:DropDownList ID="ddlPreparedBy" runat="server" CssClass="form-control" />--%>
                            </div>
                            <div class="col-md-6">
                                <%--<label>Approved By</label>
                                <asp:DropDownList ID="ddlApprovedBy" runat="server" CssClass="form-control" />--%>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="text-end mt-4">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                    <asp:Button ID="btnGenerate" runat="server" Text="Generate Letter" CssClass="btn btn-success" OnClick="btnGenerate_Click" />
                    <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="btn btn-secondary" OnClick="btnPrint_Click" />
                </div>

            </div>
        </asp:View>
    </asp:MultiView>
</asp:Content>
