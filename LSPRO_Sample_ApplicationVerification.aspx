<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSPRO_Sample_ApplicationVerification.aspx.cs" Inherits="LIMS.LSPRO_Sample_ApplicationVerification" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="container-fluid">
        <div class="panel panel-primary">
            <div class="panel-heading">
                <h4>Application Verification </h4>
            </div>
            <div class="panel-body">
                <asp:HiddenField ID="hfVerificationID" runat="server" Value="0" />

                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label>Applicant's Name <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtApplicantName" runat="server" CssClass="form-control" MaxLength="300" />
                        <asp:RequiredFieldValidator ID="rfvApplicant" runat="server" ControlToValidate="txtApplicantName"
                            ErrorMessage="Applicant's name is required" CssClass="text-danger" Display="Dynamic" ValidationGroup="Verify" />
                    </div>
                    <div class="col-md-6 mb-3">
                        <label>Verified by</label>
                        <asp:TextBox ID="txtVerifiedBy" runat="server" CssClass="form-control" MaxLength="200" />
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-12" style="margin-bottom: 15px;">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary"
                            ValidationGroup="Verify" OnClick="btnSave_Click" />
                    </div>
                </div>

                <div class="panel panel-default">
                    <div class="panel-heading"><h4 class="panel-title">Verification Form (Word / PDF)</h4></div>
                    <div class="panel-body">
                        <div class="col-md-3">
                            <label>1. Download the filled form</label><br />
                            <asp:Button ID="btnDownloadWord" runat="server" Text="Download Word" CssClass="btn btn-warning"
                                ValidationGroup="Verify" OnClick="btnDownloadWord_Click" />
                        </div>
                        <div class="col-md-5">
                            <label>2. Upload the edited Word file</label><br />
                            <asp:FileUpload ID="fuWord" runat="server" accept=".docx" />
                        </div>
                        <div class="col-md-4">
                            <label>&nbsp;</label><br />
                            <asp:Button ID="btnUpload" runat="server" Text="Upload" CssClass="btn btn-primary"
                                CausesValidation="false" OnClick="btnUpload_Click" />
                            <asp:HyperLink ID="hlPdf" runat="server" Target="_blank" Visible="false"
                                Text="Open PDF" CssClass="btn btn-success" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
