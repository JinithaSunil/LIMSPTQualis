<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSSM_SV_AuditReportTemplate.aspx.cs" Inherits="LIMS.LSSM_SV_AuditReportTemplate" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="container-fluid">
        <div class="panel panel-primary">

            <div class="panel-heading">
                <h3 class="panel-title">
                    <i class="glyphicon glyphicon-file"></i>
                    <asp:Label ID="lblTitle" runat="server" Text="Surveillance Final Audit Report" />
                </h3>
            </div>

            <div class="panel-body">

                <asp:HiddenField ID="hfApplicationID" runat="server" />

                <h4 class="text-primary">Step 1 : Download report</h4>
                <hr />
                <p>Download the Final Audit Report (TSQ-LSM-FM-01.13) with the organization, scope, auditor and audit details already filled in. Complete it and upload it below.</p>
                <asp:Button ID="btnDownload" runat="server" Text="Download Report"
                    CssClass="btn btn-primary" OnClick="btnDownload_Click" />

                <br />
                <br />

                <h4 class="text-primary">Step 2 : Upload completed report</h4>
                <hr />
                <div class="row">
                    <div class="col-md-6">
                        <asp:FileUpload ID="fuReport" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-3">
                        <asp:Button ID="btnUpload" runat="server" Text="Upload"
                            CssClass="btn btn-success" OnClick="btnUpload_Click" />
                        <asp:Button ID="btnPreview" runat="server" Text="Preview PDF" CssClass="btn btn-info"
                            Visible="false" CausesValidation="false" OnClick="btnPreview_Click"
                            OnClientClick="document.forms[0].target='_blank'; setTimeout(function(){ document.forms[0].target=''; }, 1000);" />
                    </div>
                </div>

                <br />
                <asp:Label ID="lblUploaded" runat="server" CssClass="text-success" />

            </div>
        </div>
    </div>
</asp:Content>
