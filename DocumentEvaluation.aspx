<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="DocumentEvaluation.aspx.cs" Inherits="LIMS.DocumentEvaluation" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">

    <!-- Main Wrapper -->
    <div class="container-fluid">

        <!-- Main Panel with Pink Header -->
        <div class="panel panel-primary">
            <div class="panel-heading">
                <h4>Document Evaluation</h4>
            </div>

            <div class="panel-body">
                <asp:HiddenField ID="hfRequestID" runat="server" />

                <!-- ================================================= -->
                <!-- Section 1: Company Info -->
                <!-- ================================================= -->
                <div class="row">
                    <div class="col-md-12">
                        <label>Name of Industrial Company/Manufacturer Abroad</label>
                        <asp:TextBox ID="txtManufacturer" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <div class="row" style="margin-top: 15px;">
                    <div class="col-md-12">
                        <label>Name of Official Representative (For Overseas Manufacturers Only)</label>
                        <asp:TextBox ID="txtRepresentative" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <div class="row" style="margin-top: 15px;">
                    <div class="col-md-6">
                        <label>SNI Standards</label>
                        <asp:TextBox ID="txtSNIStandards" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-6">
                        <label>Certification Scheme</label>
                        <asp:TextBox ID="txtCertScheme" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <!-- FORM LINE -->
                <hr style="margin-top: 20px; margin-bottom: 20px; border-top: 1px solid #ddd;" />

                <!-- ================================================= -->
                <!-- Section 2: Product Details -->
                <!-- ================================================= -->
                <div class="row">
                    <div class="col-md-12" style="margin-bottom: 10px;">
                        <h4 style="font-weight: 600; font-size: 16px;">Product Details</h4>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-3">
                        <label>Product Name</label>
                        <asp:TextBox ID="txtProduct" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-3">
                        <label>Brand Name</label>
                        <asp:TextBox ID="txtBrand" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-3">
                        <label>Brand Owner Name</label>
                        <asp:TextBox ID="txtOwner" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-2">
                        <label>Brand Owner Status</label>
                        <asp:TextBox ID="txtStatus" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-1">
                        <label>&nbsp;</label>
                        <asp:Button ID="btnAddProduct" runat="server" Text="+" CssClass="btn btn-primary btn-block" OnClick="btnAddProduct_Click" />
                    </div>
                </div>

                <div class="row" style="margin-top: 15px;">
                    <div class="col-md-12">
                        <asp:GridView ID="gvProducts" runat="server" AutoGenerateColumns="false" OnRowDeleting="gvProducts_RowDeleting"
                            CssClass="table table-bordered table-striped" EmptyDataText="No products added yet.">
                            <Columns>
                                <asp:TemplateField HeaderText="#">
                                    <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="ProductName" HeaderText="Product Name" />
                                <asp:BoundField DataField="BrandName" HeaderText="Brand Name" />
                                <asp:BoundField DataField="OwnerName" HeaderText="Brand Owner Name" />
                                <asp:BoundField DataField="OwnerStatus" HeaderText="Brand Owner Status" />
                                <asp:CommandField ShowDeleteButton="true" DeleteText="Remove" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>

                <div class="row" style="margin-top: 15px;">
                    <div class="col-md-6">
                        <label>Name of Official Representative of Manufacturer Abroad (if there is brand cooperation)</label>
                        <asp:TextBox ID="txtBrandRep" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-6">
                        <label>Name of Company Representative Abroad (if any)</label>
                        <asp:TextBox ID="txtCompanyRep" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <!-- FORM LINE -->
                <hr style="margin-top: 20px; margin-bottom: 20px; border-top: 1px solid #ddd;" />

                <!-- ================================================= -->
                <!-- Section 3: Documents -->
                <!-- ================================================= -->
                <div class="row">
                    <div class="col-md-12" style="margin-bottom: 10px;">
                        <h4 style="font-weight: 600; font-size: 16px;">Document Upload</h4>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-5">
                        <label>Document Type</label>
                        <asp:DropDownList ID="ddlDocument" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-5">
                        <label>Upload File</label>
                        <asp:FileUpload ID="fuDocument" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-2">
                        <label>&nbsp;</label>
                        <asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="btn btn-primary btn-block" OnClick="btnAdd_Click" />
                        <asp:Button ID="btnCancelEdit" runat="server" Text="Cancel Edit" CssClass="btn btn-default btn-block" Visible="false"
                            CausesValidation="false" OnClick="btnCancelEdit_Click" />
                    </div>
                </div>

                <div class="row" style="margin-top: 15px;">
                    <div class="col-md-12">
                        <asp:GridView ID="gvDocuments" runat="server" AutoGenerateColumns="false" OnRowCommand="gvDocuments_RowCommand"
                            CssClass="table table-bordered table-striped" EmptyDataText="No documents added yet.">
                            <Columns>
                                <asp:TemplateField HeaderText="#">
                                    <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="DocumentName" HeaderText="Document Name" />
                                <asp:TemplateField HeaderText="File">
                                    <ItemTemplate>
                                        <asp:HyperLink runat="server" Target="_blank"
                                            NavigateUrl='<%# Eval("DocumentFile") %>'
                                            Text='<%# System.IO.Path.GetFileName(Eval("DocumentFile").ToString()) %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Action">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" Text="Edit" CommandName="EditDoc"
                                            CommandArgument='<%# Eval("DocumentID") %>' />
                                        &nbsp;|&nbsp;
                                        <asp:LinkButton runat="server" Text="Remove" CommandName="RemoveDoc"
                                            CommandArgument='<%# Eval("DocumentID") %>'
                                            OnClientClick="return confirm('Remove this document?');" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>

                <!-- FORM LINE -->
                <hr style="margin-top: 20px; margin-bottom: 20px; border-top: 1px solid #ddd;" />

                <!-- ================================================= -->
                <!-- Section 4: Actions & Upload PDF -->
                <!-- ================================================= -->
                <div class="row">
                    <div class="col-md-12" style="margin-bottom: 10px;">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-success" OnClick="btnSave_Click" />
                        <asp:Button ID="btnDownloadWord" runat="server" Text="Download Word" CssClass="btn btn-warning" OnClick="btnDownloadWord_Click" />
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-12">
                        <label>Upload edited Word file (creates the PDF)</label>
                        <div class="input-group" style="display: flex; gap: 10px;">
                            <asp:FileUpload ID="fuEvalWord" runat="server" CssClass="form-control" style="width: auto; flex-grow: 1;" />
                            <asp:Button ID="btnUploadEval" runat="server" Text="Upload &amp; Create PDF" CssClass="btn btn-danger" OnClick="btnUploadEval_Click" />
                            <asp:HyperLink ID="hlEvalPdf" runat="server" Target="_blank" Visible="false" CssClass="btn btn-success" Text="Open PDF" />
                        </div>
                    </div>
                </div>

            </div>
        </div>
    </div>
</asp:Content>