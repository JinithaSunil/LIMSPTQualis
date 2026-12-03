<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSSM_PanelMeeting.aspx.cs" Inherits="LIMS.LSSM_S2_PanelMeeting" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <asp:MultiView ID="mvWizard" runat="server">
        <asp:View ID="vwAuditReportStage1" runat="server">
            <div class="container-fluid">

                <div class="panel panel-primary" style="margin-top: 22px;">
                    <div class="panel-heading">
                        <h4 class="panel-title">Panel Meeting Minutes
                        </h4>
                    </div>
                    <div class="panel-body">
                        <asp:Label ID="lblPanelTeamApplicationID" runat="server" Visible="false"></asp:Label>
                        <asp:HiddenField ID="hfMeetingID" runat="server" />
                        <asp:HiddenField ID="hfReportID" runat="server" />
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
                                <label>Meeting No</label>
                                <asp:TextBox ID="txtMeetingNo" runat="server" CssClass="form-control" />
                            </div>

                            <div class="col-md-3">
                                <label>Meeting Date</label>
                                <asp:TextBox ID="txtMeetingDate" runat="server" CssClass="form-control" TextMode="Date" />
                            </div>

                            <div class="col-md-3">
                                <label>Agenda</label>
                                <asp:TextBox ID="txtAgenda" runat="server" CssClass="form-control" Text="Evaluation of Management System Audit Results" />
                            </div>
                        </div>
                    </div>
                </div>

                <div class="panel panel-default">
                    <div class="panel-heading">
                        <h4 class="panel-title">Client Information</h4>
                    </div>
                    <div class="panel-body">
                        <div class="row">
                            <div class="col-md-4">
                                <label>Company</label>
                                <asp:TextBox ID="txtCompany" runat="server" CssClass="form-control" ReadOnly="true" />
                            </div>

                            <div class="col-md-8">
                                <label>Address</label>
                                <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" Rows="2" ReadOnly="true" TextMode="MultiLine" />
                            </div>
                        </div>

                        <br />

                        <div class="row">
                            <div class="col-md-4">
                                <label>Audit Standard</label>
                                <asp:TextBox ID="txtStandard" runat="server" CssClass="form-control" ReadOnly="true" />
                            </div>

                            <div class="col-md-8">
                                <label>Certification Scope</label>
                                <asp:TextBox ID="txtScope" runat="server" CssClass="form-control" Rows="2" ReadOnly="true" TextMode="MultiLine" />
                            </div>
                        </div>
                    </div>
                </div>

                <div class="panel panel-default">
                    <div class="panel-heading">
                        <h4 class="panel-title">Audit Information</h4>
                    </div>
                    <div class="panel-body">
                        <div class="row">
                            <div class="col-md-2">
                                <label>Audit Start Date</label>
                                <asp:TextBox ID="txtAuditDate" runat="server" TextMode="Date" ReadOnly="true" CssClass="form-control" />
                            </div>

                            <div class="col-md-2">
                                <label>Audit End Date</label>
                                <asp:TextBox ID="txtAuditEndDate" runat="server" TextMode="Date" ReadOnly="true" CssClass="form-control" />
                            </div>


                            <div class="col-md-2">
                                <label>Lead Auditor</label>
                                <asp:TextBox ID="txtLeadAuditor" runat="server" ReadOnly="true" CssClass="form-control" />
                            </div>

                            <div class="col-md-3">
                                <label>Audit Team</label>
                                <asp:TextBox ID="txtAuditTeam" runat="server" Rows="2" CssClass="form-control" TextMode="MultiLine" />
                            </div>

                            <div class="col-md-3">
                                <label>Technical Experts</label>
                                <asp:TextBox ID="txtExperts" runat="server" Rows="2" CssClass="form-control" TextMode="MultiLine" />
                            </div>
                        </div>

                    </div>
                </div>

                <div class="panel panel-default">
                    <div class="panel-heading">
                        <h4 class="panel-title">Documents Reviewed</h4>
                    </div>

                    <div class="panel-body">
                        <asp:CheckBoxList ID="chkDocumentsReview" runat="server" RepeatColumns="2">
                            <asp:ListItem>Summary Audit Stage 1</asp:ListItem>
                            <asp:ListItem>Summary Audit Stage 2</asp:ListItem>
                            <asp:ListItem>Audit Report Stage 1</asp:ListItem>
                            <asp:ListItem>Verification Audit Stage 1</asp:ListItem>
                            <asp:ListItem>Audit Summary</asp:ListItem>
                            <asp:ListItem>Final Audit Report</asp:ListItem>
                            <asp:ListItem>Corrective Action Report</asp:ListItem>
                        </asp:CheckBoxList>
                    </div>
                </div>

                <div class="panel panel-default">
                    <div class="panel-heading">
                        <h4 class="panel-title">Panel Evaluation</h4>
                    </div>
                    <div class="panel-body">
                        <label>Management System Evaluation</label>
                        <asp:TextBox ID="txtSystemEvaluation" runat="server" Rows="5" CssClass="form-control" TextMode="MultiLine" />
                        <br />

                        <label>Audit Verification Evaluation</label>
                        <asp:TextBox ID="txtVerificationEvaluation" runat="server" Rows="5" CssClass="form-control" TextMode="MultiLine" />
                    </div>
                </div>

                <div class="panel panel-default">
                    <div class="panel-heading">
                        <h4 class="panel-title">Certification Decision</h4>
                    </div>
                    <div class="panel-body">

                        <asp:RadioButtonList ID="rblDecision" runat="server" RepeatColumns="2">
                            <asp:ListItem>Given</asp:ListItem>
                            <asp:ListItem>Not Given</asp:ListItem>
                            <asp:ListItem>To be continued</asp:ListItem>
                            <asp:ListItem>Suspended</asp:ListItem>
                            <%--<asp:ListItem>Postpone</asp:ListItem>
                            <asp:ListItem>Withdraw</asp:ListItem>--%>
                        </asp:RadioButtonList>

                        <br />

                        <label>Decision Remarks</label>
                        <asp:TextBox ID="txtDecisionRemarks" runat="server" Rows="5" CssClass="form-control" TextMode="MultiLine" />
                    </div>
                </div>

                <div class="panel panel-default">
                    <div class="panel-heading">
                        <h4 class="panel-title">Auditor Members</h4>
                    </div>
                    <div class="panel-body">
                        <asp:GridView ID="gvPanelMembersList" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered">
                            <Columns>
                                <asp:TemplateField HeaderText="#" ItemStyle-Width="40px">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Auditor Member Name">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEmployeeName" runat="server" Text='<%# Eval("EmployeeName") ?? Eval("EmployeeID") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Position">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRole" runat="server" Text='<%# Eval("TeamRole") ?? "-" %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>

                        <%--<asp:GridView ID="gvPanelMembers" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered">
                            <Columns>
                                <asp:BoundField DataField="EmployeeName" HeaderText="Panel Member" />
                                <asp:BoundField DataField="Role" HeaderText="Role" />
                                <asp:TemplateField HeaderText="Signature">
                                    <ItemTemplate>
                                        <asp:HyperLink ID="lnkSignature" runat="server" Text="View" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>--%>
                    </div>
                </div>

                <div class="text-end mt-4">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                    <asp:Button ID="btnGenerate" runat="server" Text="Generate Minutes" CssClass="btn btn-success" OnClick="btnGenerate_Click" />
                    <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="btn btn-info" OnClick="btnPrint_Click" />
                    <%--<asp:Button ID="btnNext" runat="server" Text="Next" CssClass="btn btn-warning"/>--%>
                </div>

            </div>
        </asp:View>
    </asp:MultiView>
</asp:Content>
