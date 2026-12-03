<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="PanelInvitation.aspx.cs" Inherits="LIMS.PanelInvitation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="container-fluid">
        <div class="panel panel-primary">
            <div class="panel-heading">
                <h4>Invitation to Panel Team Meeting</h4>
            </div>
            <div class="panel-body">
                <asp:HiddenField ID="hfRequestID" runat="server" />

                <!-- Letter Info -->
                <div class="row">
                    <div class="col-md-4 mb-3">
                        <label>Letter Number <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtLetterNo" runat="server" CssClass="form-control" placeholder="e.g. 014/LSPro-Qualis/XII/2026" />
                    </div>
                    <div class="col-md-4 mb-3">
                        <label>Letter Date <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtLetterDate" runat="server" CssClass="form-control" TextMode="Date" />
                    </div>
                    <div class="col-md-4 mb-3">
                        <label>Attachment</label>
                        <asp:TextBox ID="txtAttachment" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <!-- Panel Team -->
                <div class="row">
                    <div class="col-md-12 mb-3">
                        <label>Panel Team <span class="text-danger">*</span> (one name per line)</label>
                        <asp:TextBox ID="txtPanelTeam" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" placeholder="Enter each name on a new line" />
                    </div>
                </div>

                <hr />

                <!-- Meeting Details -->
                <h5 style="font-weight: 600; font-size: 16px;">Meeting Details</h5>
                <div class="row">
                    <div class="col-md-4 mb-3">
                        <label>Date <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtMeetingDate" runat="server" CssClass="form-control" TextMode="Date" />
                    </div>
                    <div class="col-md-4 mb-3">
                        <label>O'clock <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtMeetingTime" runat="server" CssClass="form-control" TextMode="Time" />
                    </div>
                    <div class="col-md-4 mb-3">
                        <label>Place <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtPlace" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label>Commodity <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtCommodity" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-6 mb-3">
                        <label>Applicant <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtApplicant" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <hr />

                <!-- Actions -->
                <div class="row">
                    <div class="col-md-12" style="margin-bottom: 15px;">
                        <asp:Button ID="btnDownloadWord" runat="server" Text="Download Word" CssClass="btn btn-warning" OnClick="btnDownloadWord_Click" />
                    </div>
                </div>

                <!-- Upload Section -->
                <div class="row">
                    <div class="col-md-12">
                        <label>Upload edited Word file (creates the PDF)</label>
                        <div class="input-group" style="display: flex; gap: 10px;">
                            <asp:FileUpload ID="fuUpload" runat="server" CssClass="form-control" accept=".docx" style="width: auto; flex-grow: 1;" />
                            <asp:Button ID="btnUpload" runat="server" Text="Upload &amp; Create PDF" CssClass="btn btn-danger" OnClick="btnUpload_Click" />
                            <asp:HyperLink ID="hlPdf" runat="server" Target="_blank" Visible="false" CssClass="btn btn-success" Text="Open PDF" />
                        </div>
                    </div>
                </div>

            </div>
        </div>
    </div>
</asp:Content>