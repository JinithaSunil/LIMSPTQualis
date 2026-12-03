<%@ Page Title="LSPro Application Verification" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSPro_ApplicationVerification.aspx.cs" Inherits="LIMS.LSPro_ApplicationVerification" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="head" runat="server">
    <link href="<%= ResolveUrl("~/assets/css/LSPro_Styles.css") %>" rel="stylesheet" />
        <style>
    .shadow-sm {
        box-shadow: 0 2px 10px rgba(0, 0, 0, 0.2);
    }
</style>
</asp:Content>
<asp:Content ID="ContentBody" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="lspro-page">
        <div class="container-fluid">
            <div class="row">
                <div class="panel panel-primary">
                    <div class="panel-heading">
                        <h3 class="panel-title">Application Verification</h3>
                        <p>Review submitted documents and record verification outcomes.</p>
                    </div>
                   <div style="float:right"> <asp:HyperLink runat="server" NavigateUrl="LSPro_ApplicationList.aspx" CssClass="btn btn-default">Back to List</asp:HyperLink></div>

                    <asp:HiddenField ID="hfApplicationID" runat="server" />
                    <div class="lspro-card shadow-sm">
                        <h4>Application Information</h4>
                        <div class="row">
                            <div class="col-md-3">
                                <label>Application No.</label><asp:Label ID="lblApplicationNo" runat="server" CssClass="form-control lspro-readonly" /></div>
                                <asp:HiddenField ID="hfVerificationID" runat="server" />
                            <div class="col-md-5">
                                <label>Applicant / Company</label><asp:Label ID="lblCompany" runat="server" CssClass="form-control lspro-readonly" /></div>
                            <div class="col-md-2">
                                <label>Application Date</label><asp:Label ID="lblApplicationDate" runat="server" CssClass="form-control lspro-readonly" /></div>
                            <div class="col-md-2">
                                <label>Status</label><asp:Label ID="lblStatus" runat="server" CssClass="form-control lspro-readonly" /></div>
                        </div>
                    </div>
                    <div class="lspro-card shadow-sm">
                        <h4>Document Verification Checklist</h4>
                        <div class="table-responsive">
                            <asp:GridView ID="gvChecklist" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered" GridLines="None">
                                <Columns>
                                    <asp:BoundField DataField="DocumentName" HeaderText="Document / Verification Requirement" />
                                    <asp:BoundField DataField="FileName" HeaderText="Uploaded File" />
                                    <asp:TemplateField HeaderText="Result">
                                        <ItemTemplate>
                                            <asp:DropDownList ID="ddlResult" runat="server" CssClass="form-control" SelectedValue='<%# Eval("Result") %>'>
                                                <asp:ListItem Value="Pending">Pending</asp:ListItem>
                                                <asp:ListItem Value="OK">OK</asp:ListItem>
                                                <asp:ListItem Value="Not OK">Not OK</asp:ListItem>
                                                <asp:ListItem Value="N/A">N/A</asp:ListItem>
                                            </asp:DropDownList></ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Remarks">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" Text='<%# Eval("Remarks") %>' /></ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                        <asp:TextBox ID="txtMissingDocuments" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="lspro-card shadow-sm">
                        <h4>LSPro Scope and Competency Verification</h4>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="checkbox">
                                    <asp:CheckBox ID="chkScope" runat="server" Text="Requested product / SNI is within accredited LSPro scope" /></div>
                            </div>
                            <div class="col-md-6">
                                <div class="checkbox">
                                    <asp:CheckBox ID="chkCompetency" runat="server" Text="Required auditor / technical competency is available" /></div>
                            </div>
                            <div class="col-md-12">
                                <label>Overall Verification Remarks</label><asp:TextBox ID="txtOverallRemarks" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" /></div>
                        </div>
                    </div>
                    <div class="lspro-card shadow-sm">
                        <h4>Verification Decision</h4>
                        <asp:RadioButtonList ID="rblDecision" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Value="Accepted">Accepted</asp:ListItem>
                            <asp:ListItem Value="Return">Return to Applicant</asp:ListItem>
                            <asp:ListItem Value="Rejected">Rejected</asp:ListItem>
                        </asp:RadioButtonList>
                        <div class="lspro-actions">
                            <asp:Button ID="btnSaveVerification" runat="server" Text="Save Verification" CssClass="btn btn-default" OnClick="btnSaveVerification_Click" />
                            <asp:Button ID="btnComplete" runat="server" Text="Complete Verification" CssClass="btn btn-primary" OnClick="btnComplete_Click" OnClientClick="return LSProConfirm('Complete application verification?');" />
                        </div>
                        <asp:Label ID="lblMessage" runat="server" />
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script src="<%= ResolveUrl("~/assets/js/LSPro_Scripts.js") %>"></script>
</asp:Content>
