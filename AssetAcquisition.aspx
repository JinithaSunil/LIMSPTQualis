<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="AssetAcquisition.aspx.cs" Inherits="LIMS.AssetAcquisition" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Asset Acquisition</title>

    <link href="css/bootstrap.min.css" rel="stylesheet" />

    <style>
        .page-title {
            color: #b34788;
            font-weight: 600;
        }

        .asset-card {
            background: #fff;
            border: 1px solid #e8e8e8;
            border-radius: 8px;
            padding: 20px;
            margin-bottom: 20px;
        }

        .btn-primary-custom {
            background: #b34788;
            border-color: #b34788;
            color: #fff;
        }

            .btn-primary-custom:hover {
                background: #96396f;
                color: #fff;
            }

        .table th {
            background: #f8f1f6;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="row clearfix">
        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
            <div class="card">
                <hr class="violet">
                <div class="header">
                    <div class="row">
                        <div class="col-sm-6">
                            <h2>ASSET ACQUISITION</h2>
                            <small class="text-muted">Register and capitalize newly acquired assets
                            </small>
                        </div>
                    </div>
                </div>
                <div class="body">
                <asp:Button ID="btnNew" runat="server"
                    Text="+ New Acquisition"
                    CssClass="btn btn-primary"
                    CausesValidation="false"
                    OnClick="btnNew_Click" />
            </div>

            <asp:HiddenField ID="hdnAcquisitionID" runat="server" />

            <!-- ACQUISITION HEADER -->
            <div class="card mb-4">

                <div class="card-header" style="padding:2%">
                    <h5>Acquisition Information</h5>
                </div>

                <div class="card-body" style="padding:2%">

                    <div class="row g-3">

                        <div class="col-md-3">
                            <label>Acquisition Number</label>
                            <asp:TextBox ID="txtAcquisitionNo" runat="server"
                                CssClass="form-control"
                                ReadOnly="true" />
                        </div>

                        <div class="col-md-3">
                            <label>Acquisition Date *</label>
                            <asp:TextBox ID="txtAcquisitionDate" runat="server"
                                TextMode="Date"
                                CssClass="form-control" />
                        </div>

                        <div class="col-md-3">
                            <label>Acquisition Type *</label>
                            <asp:DropDownList ID="ddlAcquisitionType" runat="server"
                                CssClass="form-control"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="ddlAcquisitionType_SelectedIndexChanged">
                                <asp:ListItem Value="Direct">Direct Acquisition</asp:ListItem>
                                <asp:ListItem Value="GRN">Against GRN</asp:ListItem>
                                <asp:ListItem Value="Invoice">Against Purchase Invoice</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="col-md-3">
                            <label>Status</label>
                            <asp:TextBox ID="txtStatus" runat="server"
                                CssClass="form-control"
                                Text="Draft"
                                ReadOnly="true" />
                        </div>

                        <div class="col-md-3">
                            <label>Supplier ID</label>
                            <asp:TextBox ID="txtSupplierID" runat="server"
                                CssClass="form-control" />
                        </div>

                        <div class="col-md-3">
                            <label>GRN ID</label>
                            <asp:TextBox ID="txtGRNID" runat="server"
                                CssClass="form-control" />
                        </div>

                        <div class="col-md-3">
                            <label>Purchase Invoice ID</label>
                            <asp:TextBox ID="txtPurchaseInvoiceID" runat="server"
                                CssClass="form-control" />
                        </div>

                        <div class="col-md-3">
                            <label>Capitalization Date</label>
                            <asp:TextBox ID="txtCapitalizationDate" runat="server"
                                TextMode="Date"
                                CssClass="form-control" />
                        </div>

                        <div class="col-md-12">
                            <label>Remarks</label>
                            <asp:TextBox ID="txtRemarks" runat="server"
                                CssClass="form-control"
                                TextMode="MultiLine"
                                Rows="2" />
                        </div>

                    </div>

                </div>
            </div>

            <!-- ASSET DETAILS -->
            <div class="card mb-4" style="padding:2%">

                <div class="card-header d-flex justify-content-between align-items-center">

                    <h5 class="mb-0">Acquisition Asset Details</h5>

                    <asp:Button ID="btnAddRow" runat="server"
                        Text="+ Add Asset"
                        CssClass="btn btn-sm btn-outline-primary"
                        CausesValidation="false"
                        OnClick="btnAddRow_Click" />

                </div>

                <div class="card-body">

                    <div class="table-responsive">

                        <asp:GridView ID="gvAcquisitionDetails" runat="server"
                            AutoGenerateColumns="false"
                            CssClass="table table-bordered table-hover"
                            GridLines="None"
                            DataKeyNames="RowID"
                            OnRowDataBound="gvAcquisitionDetails_RowDataBound"
                            OnRowCommand="gvAcquisitionDetails_RowCommand">

                            <Columns>

                                <asp:TemplateField HeaderText="Asset Name">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtLineAssetName"
                                            runat="server"
                                            CssClass="form-control"
                                            Text='<%# Bind("AssetName") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Category">
                                    <ItemTemplate>
                                        <asp:DropDownList ID="ddlLineCategory"
                                            runat="server"
                                            CssClass="form-control">
                                        </asp:DropDownList>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Serial Number">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtLineSerial"
                                            runat="server"
                                            CssClass="form-control"
                                            Text='<%# Bind("SerialNumber") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Quantity">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtLineQty"
                                            runat="server"
                                            CssClass="form-control"
                                            Text='<%# Bind("Quantity") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Unit Cost">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtLineUnitCost"
                                            runat="server"
                                            CssClass="form-control"
                                            Text='<%# Bind("UnitCost") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Additional Cost">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtLineAdditionalCost"
                                            runat="server"
                                            CssClass="form-control"
                                            Text='<%# Bind("AdditionalCost") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Total Cost">
                                    <ItemTemplate>
                                        <asp:Label ID="lblLineTotal"
                                            runat="server"
                                            Text='<%# Eval("TotalCost", "{0:N2}") %>'
                                            CssClass="fw-bold" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Useful Life (Months)">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtLineLife"
                                            runat="server"
                                            CssClass="form-control"
                                            Text='<%# Bind("UsefulLifeMonths") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Action">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkRemove"
                                            runat="server"
                                            Text="Remove"
                                            CommandName="RemoveLine"
                                            CommandArgument='<%# Container.DataItemIndex %>'
                                            CssClass="text-danger"
                                            CausesValidation="false" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>

                        </asp:GridView>

                    </div>

                    <div class="row justify-content-end mt-3">

                        <div class="col-md-3">
                            <label class="fw-bold">Total Acquisition Amount</label>

                            <asp:TextBox ID="txtTotalAmount" runat="server"
                                CssClass="form-control text-end fw-bold"
                                ReadOnly="true"
                                Text="0.00" />
                        </div>

                    </div>

                </div>
            </div>

            <!-- ACTIONS -->

            <div class="card">
                <div class="card-body">

                    <asp:Button ID="btnSaveDraft" runat="server"
                        Text="Save Draft"
                        CssClass="btn btn-primary"
                        OnClick="btnSaveDraft_Click" />

                    <asp:Button ID="btnSubmit" runat="server"
                        Text="Submit for Approval"
                        CssClass="btn btn-success"
                        OnClick="btnSubmit_Click" />

                    <asp:Button ID="btnClear" runat="server"
                        Text="Clear"
                        CssClass="btn btn-outline-secondary"
                        CausesValidation="false"
                        OnClick="btnClear_Click" />

                    <asp:Label ID="lblMessage" runat="server"
                        CssClass="d-block mt-3" />

                </div>
            </div>

        </div>
        </div>
</asp:Content>
