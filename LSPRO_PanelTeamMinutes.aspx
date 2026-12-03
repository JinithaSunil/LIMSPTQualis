<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSPRO_PanelTeamMinutes.aspx.cs" Inherits="LIMS.LSPRO_PanelTeamMinutes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="container-fluid">
        <div class="panel panel-primary">
            <div class="panel-heading">
                <h4>Panel Team Minutes </h4>
            </div>
            <div class="panel-body">
                <asp:HiddenField ID="hfRequestID" runat="server" />

                <div class="row">
                    <div class="col-md-4 mb-3">
                        <label>Minutes No.</label>
                        <asp:TextBox ID="txtMinutesNo" runat="server" CssClass="form-control" placeholder="....../BATP/LSPro-Qualis/.../2016" />
                    </div>
                    <div class="col-md-2 mb-3">
                        <label>Day</label>
                        <asp:TextBox ID="txtDay" runat="server" CssClass="form-control" placeholder="e.g. Monday" />
                    </div>
                    <div class="col-md-2 mb-3">
                        <label>Date</label>
                        <asp:TextBox ID="txtDate" runat="server" CssClass="form-control" placeholder="e.g. 12th" />
                    </div>
                    <div class="col-md-2 mb-3">
                        <label>Month</label>
                        <asp:TextBox ID="txtMonth" runat="server" CssClass="form-control" placeholder="e.g. October" />
                    </div>
                    <div class="col-md-2 mb-3">
                        <label>Year</label>
                        <asp:TextBox ID="txtYear" runat="server" CssClass="form-control" placeholder="e.g. Two Thousand Twenty Three" />
                    </div>
                </div>

                <hr />

                <h5 style="font-weight:bold;">1. Product Data</h5>
                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label>Product name</label>
                        <asp:TextBox ID="txtProductName" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-6 mb-3">
                        <label>Types of products</label>
                        <asp:TextBox ID="txtProductTypes" runat="server" CssClass="form-control" />
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label>Certified Product Standards</label>
                        <asp:TextBox ID="txtCertStandards" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-6 mb-3">
                        <label>Sampling date</label>
                        <asp:TextBox ID="txtSamplingDate" runat="server" CssClass="form-control" TextMode="Date" />
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label>Sampling Officer (PPC)</label>
                        <asp:TextBox ID="txtSamplingOfficer" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-6 mb-3">
                        <label>Brand</label>
                        <asp:TextBox ID="txtBrand" runat="server" CssClass="form-control" />
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label>Testing Laboratory</label>
                        <asp:TextBox ID="txtLab" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-6 mb-3">
                        <label>Applicant's Name</label>
                        <asp:TextBox ID="txtApplicantName" runat="server" CssClass="form-control" />
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-12 mb-3">
                        <label>Applicant's Address</label>
                        <asp:TextBox ID="txtApplicantAddress" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <hr />

                <h5 style="font-weight:bold;">3. Meeting Decisions</h5>
                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label>The product has:</label>
                        <asp:RadioButtonList ID="rblStandardMet" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Text="Met" Value="met" Selected="True" />
                            <asp:ListItem Text="Not Met" Value="not met" />
                        </asp:RadioButtonList>
                    </div>
                    <div class="col-md-6 mb-3">
                        <label>...the requirements of the Luminaire Standard with SNI No.:</label>
                        <asp:TextBox ID="txtSNINo" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label>The application of PT ... is:</label>
                        <asp:RadioButtonList ID="rblGranted" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Text="Granted" Value="granted" Selected="True" />
                            <asp:ListItem Text="Not Granted" Value="not granted" />
                        </asp:RadioButtonList>
                    </div>
                    <div class="col-md-6 mb-3">
                        <label>Applicant Name (for Decision)</label>
                        <asp:TextBox ID="txtDecAppName" runat="server" CssClass="form-control" />
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label>Applicant Address (for Decision)</label>
                        <asp:TextBox ID="txtDecAddress" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-6 mb-3">
                        <label>Product Type (for Decision)</label>
                        <asp:TextBox ID="txtDecProdType" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <hr />

                <div class="row">
                    <div class="col-md-12" style="margin-bottom: 15px;">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-success" OnClick="btnSave_Click" />
                        <asp:Button ID="btnDownloadWord" runat="server" Text="Download Word" CssClass="btn btn-warning" OnClick="btnDownloadWord_Click" />
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-12">
                        <label>Upload edited Word file (creates the PDF)</label>
                        <div class="input-group" style="display: flex; gap: 10px;">
                            <asp:FileUpload ID="fuWord" runat="server" CssClass="form-control" style="width: auto; flex-grow: 1;" />
                            <asp:Button ID="btnUpload" runat="server" Text="Upload &amp; Create PDF" CssClass="btn btn-danger" OnClick="btnUpload_Click" />
                            <asp:HyperLink ID="hlPdf" runat="server" Target="_blank" Visible="false" CssClass="btn btn-success" Text="Open PDF" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>