<%@ Page Title="LSPro Application Register" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSPro_ApplicationList.aspx.cs" Inherits="LIMS.LSPro_ApplicationList" %>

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
                        <h3 class="panel-title">LSpro Certification Applications</h3><p>Register and track LSPro certification applications.</p>
                    </div><br />
                    <div style="float:right"><asp:HyperLink ID="lnkNewApplication" runat="server" NavigateUrl="LSPro_ApplicationEntry.aspx" CssClass="btn btn-primary">+ New Application</asp:HyperLink></div>
               <br />
                <div class="lspro-card shadow-sm">
                    <h4>Search Applications</h4>
                    <div class="row">
                        <div class="col-md-3">
                            <label>Application No.</label><asp:TextBox ID="txtApplicationNo" runat="server" CssClass="form-control" /></div>
                        <div class="col-md-3">
                            <label>Company</label><asp:TextBox ID="txtCompany" runat="server" CssClass="form-control" /></div>
                        <div class="col-md-2">
                            <label>Status</label><asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control">
                                <asp:ListItem Value="">All statuses</asp:ListItem>
                                <asp:ListItem>Draft</asp:ListItem>
                                <asp:ListItem>Submitted</asp:ListItem>
                                <asp:ListItem>Under Verification</asp:ListItem>
                                <asp:ListItem>Returned to Applicant</asp:ListItem>
                                <asp:ListItem>Accepted</asp:ListItem>
                                <asp:ListItem>Rejected</asp:ListItem>
                            </asp:DropDownList></div>
                        <div class="col-md-2">
                            <label>From Date</label><asp:TextBox ID="txtFromDate" runat="server" TextMode="Date" CssClass="form-control" /></div>
                        <div class="col-md-2">
                            <label>To Date</label><asp:TextBox ID="txtToDate" runat="server" TextMode="Date" CssClass="form-control" /></div>
                    </div>
                    <div class="lspro-actions">
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-default" OnClick="btnClear_Click" />
                    </div>
                </div>
                <div class="lspro-card">
                    <div class="lspro-card-heading">
                        <h4>Application Register</h4>
                        <asp:Label ID="lblRecordCount" runat="server" CssClass="text-muted" /></div>
                    <div class="table-responsive">
                        <asp:GridView ID="gvApplications" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-hover" GridLines="None" EmptyDataText="No applications found." OnRowCommand="gvApplications_RowCommand">
                            <Columns>
                                <asp:BoundField DataField="ApplicationNo" HeaderText="Application No." />
                                <asp:BoundField DataField="ApplicationDate" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}" />
                                <asp:BoundField DataField="CompanyName" HeaderText="Applicant / Company" />
                                <asp:BoundField DataField="SchemeName" HeaderText="Scheme" />
                                <asp:BoundField DataField="ProductCount" HeaderText="Products" />
                                <asp:BoundField DataField="StatusName" HeaderText="Status" />
                                <asp:TemplateField HeaderText="Action">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkOpen" runat="server" CommandName="OpenApplication" CommandArgument='<%# Eval("ApplicationID") %>' CssClass="btn btn-xs btn-primary">Open</asp:LinkButton></ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                    <asp:Label ID="lblMessage" runat="server" />
                </div>
            </div>
            </div> </div>
        </div>   
</asp:Content>
