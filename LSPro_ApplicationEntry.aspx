<%@ Page Title="LSPro Application Entry" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSPro_ApplicationEntry.aspx.cs" Inherits="LIMS.LSPro_ApplicationEntry" %>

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
                        <h3 class="panel-title">Certification Application</h3>
                        <p>PT Qualis ERP - LSPro - Applicant details, certification scope and requested products.</p>
                    </div>
                    <asp:HyperLink runat="server" NavigateUrl="LSPro_ApplicationList.aspx" CssClass="btn btn-default">Back to List</asp:HyperLink><br />

                    <asp:HiddenField ID="hfApplicationID" runat="server" />

                    <div class="row">
                        <div class="col-md-12">
                            <div class="lspro-card shadow-sm">
                                <h4>1. Application Details</h4>
                                <div class="row">
                                    <div class="col-md-3">
                                        <label>Application No.</label><asp:TextBox ID="txtApplicationNo" runat="server" CssClass="form-control" ReadOnly="true" placeholder="Generated on save" />
                                        <asp:HiddenField ID="hdInquiryId" runat="server" />
                                    </div>
                                    <div class="col-md-3">
                                        <label class="required">Application Date</label><asp:TextBox ID="txtApplicationDate" runat="server" TextMode="Date" CssClass="form-control" />
                                    </div>
                                    <div class="col-md-3">
                                        <label class="required">Application Type</label><asp:DropDownList ID="ddlApplicationType" runat="server" CssClass="form-control">
                                            <asp:ListItem Value="">Select</asp:ListItem>
                                            <asp:ListItem Value="1">New Certification</asp:ListItem>
                                            <asp:ListItem Value="2">Surveillance</asp:ListItem>
                                            <asp:ListItem Value="3">Recertification</asp:ListItem>
                                            <asp:ListItem Value="4">Scope / Type Addition</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-3">
                                        <label class="required">Certification Scheme</label><asp:DropDownList ID="ddlScheme" runat="server" CssClass="form-control">
                                            <asp:ListItem Value="">Select Scheme</asp:ListItem>
                                            <asp:ListItem Value="1">System 1b</asp:ListItem>
                                            <asp:ListItem Value="5">System 5</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-12">
                            <div class="lspro-card shadow-sm">
                                <h4>2. Applicant / Company</h4>
                                <div class="row">
                                    <div class="col-md-8">
                                        <label class="required">Company</label><asp:DropDownList ID="ddlCompany" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlCompany_SelectedIndexChanged" />
                                    </div>
                                    <div class="col-md-4">
                                        <label>VAT / Tax ID</label><asp:TextBox ID="txtVAT" runat="server" CssClass="form-control" ReadOnly="true" />
                                    </div>
                                    <div class="col-md-6">
                                        <label>Trading Name</label><asp:TextBox ID="txtTradingName" runat="server" CssClass="form-control" ReadOnly="true" />
                                    </div>
                                    <div class="col-md-6">
                                        <asp:HiddenField ID="hdCustomerMasterID" runat="server"/>
                                    </div>
                                    <div class="col-md-4">
                                        <label>Contact Person</label><asp:DropDownList ID="ddlContactPerson" runat="server" CssClass="form-control"></asp:DropDownList>
                                    </div>
                                    <div class="col-md-4">
                                        <label>Contact Email</label><asp:TextBox ID="txtContactEmail" runat="server" CssClass="form-control" TextMode="Email" />
                                    </div>
                                    <div class="col-md-4">
                                        <label>Contact Phone</label><asp:TextBox ID="txtContactPhone" runat="server" CssClass="form-control" />
                                    </div>
                                    <div class="col-md-12">
                                        <label>Applicant Address</label><asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            <div class="lspro-card shadow-sm">
                                <h4>3. Manufacturer and Factory Details</h4>
                                <div class="row">
                                    <div class="col-md-6">
                                        <label>Manufacturer Name</label><asp:TextBox ID="txtManufacturer" runat="server" CssClass="form-control" />
                                    </div>
                                    <div class="col-md-6">
                                        <label>Factory Name</label><asp:TextBox ID="txtFactoryName" runat="server" CssClass="form-control" />
                                    </div>
                                    <div class="col-md-6">
                                        <label>Manufacturer Address</label><asp:TextBox ID="txtManufacturerAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
                                    </div>
                                    <div class="col-md-6">
                                        <label>Factory Address</label><asp:TextBox ID="txtFactoryAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-12">
                            <div class="lspro-card shadow-sm">
                                <div class="lspro-card-heading">
                                    <h4>4. Products Submitted for Certification</h4>
                                    <asp:Button ID="btnAddProduct" runat="server" Text="+ Add Product" CssClass="btn btn-default btn-sm" OnClick="btnAddProduct_Click" CausesValidation="false" />
                                </div>
                                <div class="table-responsive">
                                    <asp:GridView ID="gvProducts" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered" GridLines="None" OnRowCommand="gvProducts_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Product Name">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtProductName" runat="server" CssClass="form-control" Text='<%# Eval("ProductName") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Category">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtCategory" runat="server" CssClass="form-control" Text='<%# Eval("Category") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Brand">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtBrand" runat="server" CssClass="form-control" Text='<%# Eval("Brand") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Type / Model">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtType" runat="server" CssClass="form-control" Text='<%# Eval("TypeModel") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="SNI Standard">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtStandard" runat="server" CssClass="form-control" Text='<%# Eval("Standard") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Action">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkRemove" runat="server" CommandName="RemoveProduct" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn btn-xs btn-danger" CausesValidation="false">Remove</asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            <div class="lspro-card shadow-sm">
                                <h4>5. Declaration and Remarks</h4>
                                <div class="row">
                                    <div class="col-md-8">
                                        <label>Remarks</label><asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
                                    </div>
                                    <div class="col-md-4">
                                        <label>Declaration</label><div class="checkbox">
                                            <asp:CheckBox ID="chkDeclaration" runat="server" Text="Applicant confirms the information provided is correct." />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                        <div class="lspro-actions">
                            <asp:Button ID="btnSaveDraft" runat="server" Text="Save Draft" CssClass="btn btn-default" OnClick="btnSaveDraft_Click" />
                            <asp:Button ID="btnSubmit" runat="server" Text="Submit Application" CssClass="btn btn-primary" OnClick="btnSubmit_Click" OnClientClick="return LSProConfirm('Submit this application for verification?');" />
                        </div>
                        <asp:Label ID="lblMessage" runat="server" />
                    </div>
                        </div><br />
                    <script src="<%= ResolveUrl("~/assets/js/LSPro_Scripts.js") %>"></script>
                </div>
        </div>
            </div>
    </div>
</asp:Content>
