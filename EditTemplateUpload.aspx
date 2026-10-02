<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="EditTemplateUpload.aspx.cs" Inherits="LIMS.EditTemplateUpload" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .btn {
            padding: 10px 20px;
            margin: 5px;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            font-size: 14px;
        }

        .btn-upload {
            /*background-color: #4CAF50;*/
            background-color: #C4398B !important;
            color: white;
        }

        .btn-cancle {
            /*background-color: #4CAF50;*/
            background-color: #b34788 !important;
            color: white;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="page-wrapper">
        <div class="page-content">
            <!-- Menu Card -->
            <div class="card">
                <hr class="violet">
                <div class="header">
                    <h2>Record's Template Upload</h2>
                </div>

                <!-- Table -->
                <div class="card">
                    <div class="card-body">
                        <div class="container-fluid mt-4">

                            <asp:Label ID="lblReportId" runat="server"></asp:Label>
                            <asp:Label ID="lblDeparmentId" runat="server"></asp:Label>

                            <div class="row mt-4 mb-4" style="margin-top: 23px; margin-bottom: 5px;">
                                <div class="col-md-12">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <asp:TextBox ID="txtReportName" runat="server" CssClass="form-control" />
                                        </div>
                                    </div>
                                </div>

                                <div class="col-md-4">
                                    <asp:LinkButton ID="lnkTemplate" runat="server"
                                        OnClick="lnkTemplate_Click"
                                        CssClass="link-primary"
                                        ToolTip="Click to download template">
                                    </asp:LinkButton>
                                </div>

                                <div class="col-md-4">
                                    <asp:Label runat="server">Record File Select</asp:Label>
                                    <asp:FileUpload ID="FileUpload1" runat="server" />
                                </div>

                                <div class="col-md-2">
                                    <asp:Button ID="btnFileUpload" runat="server" Text="Upload" CssClass="btn btn-upload" OnClick="btnFileUpload_Click" />
                                </div>

                                <div class="col-md-2">
                                    <asp:Button ID="btnCancle" runat="server" Text="Cancle" CssClass="btn btn-cancle" OnClick="btnCancle_Click" />
                                </div>

                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
