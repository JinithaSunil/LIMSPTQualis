<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSPRO_PanelTeamEvaluation.aspx.cs" Inherits="LIMS.LSPRO_PanelTeamEvaluation" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="container-fluid">
        <div class="panel panel-primary">
            <div class="panel-heading">
                <h4>Panel Team Evaluation (TSQ-LSP-QAF-045)</h4>
            </div>
            <div class="panel-body">
                <asp:HiddenField ID="hfRequestID" runat="server" />

                <!-- Header Information -->
                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label>Company name</label>
                        <asp:TextBox ID="txtCompanyName" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-6 mb-3">
                        <label>Types of products</label>
                        <asp:TextBox ID="txtProductTypes" runat="server" CssClass="form-control" />
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label>Standard / Spec.</label>
                        <asp:TextBox ID="txtStandardSpec" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-6 mb-3">
                        <label>No. LHU</label>
                        <asp:TextBox ID="txtNoLHU" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <hr />

                <!-- Dynamic Table Inputs -->
                <div class="row">
                    <div class="col-md-4 mb-3">
                        <label>Description</label>
                        <asp:TextBox ID="txtDesc" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-3 mb-3">
                        <label>Result</label>
                        <asp:RadioButtonList ID="rblYesNo" runat="server" RepeatDirection="Horizontal" CssClass="form-control" style="border:none; padding-top:5px;">
                            <asp:ListItem Text="Yes" Value="Yes" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="No" Value="No"></asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                    <div class="col-md-3 mb-3">
                        <label>Information</label>
                        <asp:TextBox ID="txtInfo" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-2 mb-3">
                        <label>&nbsp;</label>
                        <asp:Button ID="btnAdd" runat="server" Text="+ Add" CssClass="btn btn-primary btn-block" OnClick="btnAdd_Click" />
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-12">
                        <asp:GridView ID="gvItems" runat="server" AutoGenerateColumns="false" OnRowDeleting="gvItems_RowDeleting"
                            CssClass="table table-bordered table-striped" EmptyDataText="No items added yet.">
                            <Columns>
                                <asp:TemplateField HeaderText="No.">
                                    <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="Description" HeaderText="Description" />
                                <asp:BoundField DataField="YesNo" HeaderText="Yes / No" />
                                <asp:BoundField DataField="Info" HeaderText="Information" />
                                <asp:CommandField ShowDeleteButton="true" DeleteText="Remove" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>

                <hr />

                <!-- Signatures -->
                <div class="row">
                    <div class="col-md-4 mb-3">
                        <label>Date (Tangerang)</label>
                        <asp:TextBox ID="txtSignDate" runat="server" CssClass="form-control" TextMode="Date" />
                    </div>
                    <div class="col-md-8 mb-3">
                        <label>Team Names</label>
                        <div class="row">
                            <div class="col-md-4"><asp:TextBox ID="txtTeam1" runat="server" CssClass="form-control" placeholder="Member 1" /></div>
                            <div class="col-md-4"><asp:TextBox ID="txtTeam2" runat="server" CssClass="form-control" placeholder="Member 2" /></div>
                            <div class="col-md-4"><asp:TextBox ID="txtTeam3" runat="server" CssClass="form-control" placeholder="Member 3" /></div>
                        </div>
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
