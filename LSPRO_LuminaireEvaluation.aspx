<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSPRO_LuminaireEvaluation.aspx.cs" Inherits="LIMS.LSPRO_LuminaireEvaluation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="container-fluid">
        <div class="panel panel-primary">
            <div class="panel-heading">
                <h4>Evaluation of Luminaire Testing (TSQ-LSP-QAF-174)</h4>
            </div>
            <div class="panel-body">
                <asp:HiddenField ID="hfRequestID" runat="server" />

                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label>Applicant / Producer Name</label>
                        <asp:TextBox ID="txtApplicantName" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-6 mb-3">
                        <label>Type and Size</label>
                        <asp:TextBox ID="txtTypeSize" runat="server" CssClass="form-control" />
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label>Standard Reference</label>
                        <asp:TextBox ID="txtStandardRef" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-6 mb-3">
                        <label>Test No.</label>
                        <asp:TextBox ID="txtTestNo" runat="server" CssClass="form-control" />
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-12 mb-3">
                        <label>Applicant / Producer Address</label>
                        <asp:TextBox ID="txtApplicantAddress" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <hr />

                <!-- Activities -->
                <div class="row">
                    <div class="col-md-4">
                        <label>Activity Description</label>
                        <asp:TextBox ID="txtActivity" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-2">
                        <label>Result</label>
                        <asp:RadioButtonList ID="rblResult" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Text="OK" Value="OK" Selected="True" />
                            <asp:ListItem Text="NOT OK" Value="NOT OK" />
                        </asp:RadioButtonList>
                    </div>
                    <div class="col-md-4">
                        <label>Information</label>
                        <asp:TextBox ID="txtInfo" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-2">
                        <label>&nbsp;</label>
                        <asp:Button ID="btnAddActivity" runat="server" Text="+ Add" CssClass="btn btn-primary btn-block" OnClick="btnAddActivity_Click" />
                    </div>
                </div>

                <div class="row" style="margin-top: 15px;">
                    <div class="col-md-12">
                        <asp:GridView ID="gvActivities" runat="server" AutoGenerateColumns="false" OnRowDeleting="gvActivities_RowDeleting"
                            CssClass="table table-bordered table-striped" EmptyDataText="No activities added yet.">
                            <Columns>
                                <asp:TemplateField HeaderText="No.">
                                    <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="Activity" HeaderText="Activity Description" />
                                <asp:BoundField DataField="Result" HeaderText="Result" />
                                <asp:BoundField DataField="Info" HeaderText="Information" />
                                <asp:CommandField ShowDeleteButton="true" DeleteText="Remove" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>

                <hr />

                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label>Date (Tangerang)</label>
                        <asp:TextBox ID="txtSignDate" runat="server" CssClass="form-control" TextMode="Date" />
                    </div>
                    <div class="col-md-6 mb-3">
                        <label>Engineering Expert (name)</label>
                        <asp:TextBox ID="txtEngineerName" runat="server" CssClass="form-control" />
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