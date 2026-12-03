<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="PanelTeamAssignmentLetter.aspx.cs" Inherits="LIMS.PanelTeamAssignmentLetter" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="container-fluid">
        <div class="panel panel-primary">
            <div class="panel-heading">
                <h4>Panel Team Assignment Letter (TSQ-LSP-QAF-199)</h4>
            </div>
            <div class="panel-body">
                <asp:HiddenField ID="hfRequestID" runat="server" />

                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label>Letter No</label>
                        <asp:TextBox ID="txtLetterNo" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-6 mb-3">
                        <label>Attachment</label>
                        <asp:TextBox ID="txtAttachment" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-3 mb-3">
                        <label>Meeting Date</label>
                        <asp:TextBox ID="txtMeetingDate" runat="server" CssClass="form-control" TextMode="Date" />
                    </div>
                    <div class="col-md-3 mb-3">
                        <label>Time</label>
                        <asp:TextBox ID="txtMeetingTime" runat="server" CssClass="form-control" TextMode="Time" />
                    </div>
                    <div class="col-md-6 mb-3">
                        <label>Company Name</label>
                        <asp:TextBox ID="txtCompanyName" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label>Product Brand</label>
                        <asp:TextBox ID="txtBrand" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-6 mb-3">
                        <label>Company Address</label>
                        <asp:TextBox ID="txtCompanyAddress" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label>Certified Products</label>
                        <asp:TextBox ID="txtProducts" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-6 mb-3">
                        <label>Product Standards</label>
                        <asp:TextBox ID="txtStandards" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label>Panel Team Member 1</label>
                        <asp:TextBox ID="txtMember1" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-6 mb-3">
                        <label>Panel Team Member 2</label>
                        <asp:TextBox ID="txtMember2" runat="server" CssClass="form-control" />
                    </div>
                </div>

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