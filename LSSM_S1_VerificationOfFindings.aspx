<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSSM_S1_VerificationOfFindings.aspx.cs" Inherits="LIMS.LSSM_S1_VerificationOfFindings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="container-fluid">

        <div class="panel panel-primary">

            <div class="panel-heading">
                <h3 class="panel-title">
                    <i class="glyphicon glyphicon-ok-circle"></i>
                    Verification of Audit Stage 1
                </h3>
            </div>

            <div class="panel-body">

                <asp:HiddenField ID="hfPlanID" runat="server" />
                <asp:HiddenField ID="hfSaved" runat="server" />

                <%-- shown only when the page is opened without ?PlanID= --%>
                <asp:Panel ID="pnlPick" runat="server" Visible="false">
                    <div class="row">
                        <div class="col-md-6">
                            <label>Stage I Audit Plan</label>
                            <asp:DropDownList ID="ddlPlan" runat="server" CssClass="form-control"
                                AutoPostBack="true" OnSelectedIndexChanged="ddlPlan_SelectedIndexChanged" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="pnlMain" runat="server">

                    <h4 class="text-primary">Audit Information</h4>
                    <hr />

                    <div class="row">
                        <div class="col-md-3">
                            <label>Plan No</label>
                            <asp:TextBox ID="txtPlanNo" runat="server" CssClass="form-control" ReadOnly="true" />
                        </div>
                        <div class="col-md-5">
                            <label>Client</label>
                            <asp:TextBox ID="txtClient" runat="server" CssClass="form-control" ReadOnly="true" />
                        </div>
                        <div class="col-md-4">
                            <label>Audit Criteria</label>
                            <asp:TextBox ID="txtCriteria" runat="server" CssClass="form-control" ReadOnly="true" />
                        </div>
                    </div>

                    <br />

                    <div class="row">
                        <div class="col-md-3">
                            <label>Audit Type</label>
                            <asp:TextBox ID="txtAuditType" runat="server" CssClass="form-control" ReadOnly="true" />
                        </div>
                        <div class="col-md-3">
                            <label>Audit Date</label>
                            <asp:TextBox ID="txtAuditDate" runat="server" CssClass="form-control" ReadOnly="true" />
                        </div>
                        <div class="col-md-6">
                            <label>Audit Team</label>
                            <asp:TextBox ID="txtTeam" runat="server" CssClass="form-control" ReadOnly="true" />
                        </div>
                    </div>

                    <br />

                    <label>Scope</label>
                    <asp:TextBox ID="txtScope" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" ReadOnly="true" />

                    <br />

                    <div class="row">
                        <div class="col-md-4">
                            <label>Verification Date</label>
                            <asp:TextBox ID="txtVerificationDate" runat="server" TextMode="Date" CssClass="form-control" />
                        </div>
                        <div class="col-md-4">
                            <label>Lead Auditor</label>
                            <asp:DropDownList ID="ddlVerifier" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-4">
                            <label>Status</label>
                            <asp:TextBox ID="txtStatus" runat="server" CssClass="form-control" ReadOnly="true" Text="Draft" />
                        </div>
                    </div>

                    <br />

                    <h4 class="text-primary">Potential Non-conformities <small>(from the Stage I Summary Audit)</small></h4>
                    <hr />

                    <div class="table-responsive">
                        <%--<asp:GridView ID="gvVerification" runat="server" AutoGenerateColumns="False"
                            CssClass="table table-bordered table-hover"
                            OnRowDataBound="gvVerification_RowDataBound">
                            <Columns>

                                <asp:BoundField DataField="ItemNo" HeaderText="No" HeaderStyle-Width="45px" />

                                <asp:BoundField DataField="NCText" HeaderText="Potential Non-conformity" />

                                <asp:TemplateField HeaderText="Correction (Perbaikan)" HeaderStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtCorrective" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4"
                                            Text='<%# Eval("Corrective") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Attachment" HeaderStyle-Width="190px">
                                    <ItemTemplate>
                                        <asp:FileUpload ID="fuEvidence" runat="server" />
                                        <asp:HyperLink ID="lnkFile" runat="server" Target="_blank" Visible="false" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Result" HeaderStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:DropDownList ID="ddlVerification" runat="server" CssClass="form-control">
                                            <asp:ListItem Value="Accepted">Accepted (OK)</asp:ListItem>
                                            <asp:ListItem Value="Rejected">Rejected</asp:ListItem>
                                            <asp:ListItem Value="Need More Evidence">Need More Evidence</asp:ListItem>
                                        </asp:DropDownList>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Verification Date" HeaderStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtDate" runat="server" CssClass="form-control" TextMode="Date"
                                            Text='<%# Eval("Date") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Note" HeaderStyle-Width="220px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3"
                                            Text='<%# Eval("Remarks") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>--%>
                        <asp:GridView ID="gvVerification" runat="server" AutoGenerateColumns="False"
                            CssClass="table table-bordered table-striped"
                            EmptyDataText="No findings added. Click + Add Finding to add one."
                            OnRowDataBound="gvVerification_RowDataBound"
                            OnRowCommand="gvVerification_RowCommand">
                            <Columns>

                                <asp:TemplateField HeaderText="No" HeaderStyle-Width="45px">
                                    <ItemTemplate><%# Eval("ItemNo") %></ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Non-conformity">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNC" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3"
                                            Text='<%# Eval("NCText") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Corrective Action by Client">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtCorrective" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3"
                                            Text='<%# Eval("Corrective") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Verification" HeaderStyle-Width="140px">
                                    <ItemTemplate>
                                        <asp:DropDownList ID="ddlVerification" runat="server" CssClass="form-control">
                                            <asp:ListItem>Accepted</asp:ListItem>
                                            <asp:ListItem>Not Accepted</asp:ListItem>
                                        </asp:DropDownList>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Date" HeaderStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtDate" runat="server" CssClass="form-control" TextMode="Date"
                                            Text='<%# Eval("Date") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Remarks">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2"
                                            Text='<%# Eval("Remarks") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Evidence">
                                    <ItemTemplate>
                                        <asp:FileUpload ID="fuEvidence" runat="server" />
                                        <asp:HyperLink ID="lnkFile" runat="server" Visible="false" Target="_blank" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderStyle-Width="60px">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkDelete" runat="server" CssClass="btn btn-danger btn-sm"
                                            CommandName="DeleteRow" CommandArgument='<%# Container.DataItemIndex %>'
                                            OnClientClick="return confirm('Delete this finding?');">
                    <span class="glyphicon glyphicon-trash"></span>
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>

                        <div class="text-right">
                            <asp:Button ID="btnAddFinding" runat="server" Text="+ Add Finding" CssClass="btn btn-info"
                                CausesValidation="false" OnClick="btnAddFinding_Click" />
                        </div>
                    </div>

                    <hr />

                    <h4 class="text-primary">Overall Decision</h4>

                    <asp:RadioButtonList ID="rblDecision" runat="server">
                        <asp:ListItem Value="AllClosed">&nbsp;All Findings Closed – Proceed to Stage-II Audit</asp:ListItem>
                        <asp:ListItem Value="MinorPending">&nbsp;Proceed with Minor Pending Actions</asp:ListItem>
                        <asp:ListItem Value="NotApproved">&nbsp;Stage-II Audit Not Approved</asp:ListItem>
                    </asp:RadioButtonList>

                    <br />

                    <label>Overall Remarks</label>
                    <asp:TextBox ID="txtOverallRemarks" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" />

                    <br />

                    <div class="text-center">
                        <asp:Button ID="btnSave" runat="server" Text="Save Draft" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                        <%--                        <asp:Button ID="btnApprove" runat="server" Text="Approve Verification" CssClass="btn btn-primary" OnClick="btnApprove_Click" />--%>
                        <asp:Button ID="btnGenerate" runat="server" Text="Generate Verification Report" CssClass="btn btn-success" OnClick="btnGenerate_Click" />
                    </div>

                </asp:Panel>

            </div>
        </div>
    </div>
</asp:Content>
