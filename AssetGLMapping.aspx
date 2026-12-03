<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="AssetGLMapping.aspx.cs" Inherits="LIMS.AssetGLMapping" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Asset GL Mapping</title>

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

        .mapping-label {
            font-weight: 500;
            margin-bottom: 5px;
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
                            <h2>ASSET GL MAPPING</h2>
                        </div>
                    </div>
                </div>
                <div class="body">
                    <asp:Label ID="lblMessage" runat="server"
                        EnableViewState="false" />

                    <div class="asset-card">

                        <h5 class="mb-3">Category GL Account Mapping</h5>

                        <div class="row">

                            <div class="col-md-6 mb-3">
                                <label>Asset Category <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddlAssetCategory" runat="server"
                                    CssClass="form-control"
                                    AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlAssetCategory_SelectedIndexChanged">
                                    <asp:ListItem Text="-- Select Category --" Value="" />
                                </asp:DropDownList>
                            </div>

                        </div>

                        <hr />

                        <h6 class="mb-3">General Ledger Accounts</h6>

                        <div class="row">

                            <div class="col-md-6 mb-3">
                                <label class="mapping-label">
                                    Asset GL Account
                                </label>
                                <asp:TextBox ID="txtAssetGLAccountID" runat="server"
                                    CssClass="form-control"
                                    placeholder="Enter Asset GL Account ID" />
                                <small class="text-muted">Account used to record asset cost.
                                </small>
                            </div>

                            <div class="col-md-6 mb-3">
                                <label class="mapping-label">
                                    Depreciation Expense GL Account
                                </label>
                                <asp:TextBox ID="txtDepreciationGLAccountID" runat="server"
                                    CssClass="form-control"
                                    placeholder="Enter Depreciation GL Account ID" />
                                <small class="text-muted">Account used to record depreciation expense.
                                </small>
                            </div>

                            <div class="col-md-6 mb-3">
                                <label class="mapping-label">
                                    Accumulated Depreciation GL Account
                                </label>
                                <asp:TextBox ID="txtAccumulatedDepGLAccountID" runat="server"
                                    CssClass="form-control"
                                    placeholder="Enter Accumulated Depreciation GL Account ID" />
                                <small class="text-muted">Contra-asset account for accumulated depreciation.
                                </small>
                            </div>

                            <div class="col-md-6 mb-3">
                                <label class="mapping-label">
                                    Disposal GL Account
                                </label>
                                <asp:TextBox ID="txtDisposalGLAccountID" runat="server"
                                    CssClass="form-control"
                                    placeholder="Enter Disposal GL Account ID" />
                                <small class="text-muted">Account used for asset disposal transactions.
                                </small>
                            </div>

                        </div>

                        <asp:Button ID="btnSave" runat="server"
                            Text="Save GL Mapping"
                            CssClass="btn btn-primary-custom"
                            OnClick="btnSave_Click" />

                        <asp:Button ID="btnClear" runat="server"
                            Text="Clear"
                            CssClass="btn btn-secondary"
                            CausesValidation="false"
                            OnClick="btnClear_Click" />

                    </div>

                    <div class="asset-card">

                        <h5 class="mb-3">Asset Category GL Mapping List</h5>

                        <div class="row align-items-end">

                            <div class="col-md-4 mb-2">
                                <label>Search Category</label>
                                <asp:TextBox ID="txtSearch" runat="server"
                                    CssClass="form-control"
                                    placeholder="Search category code or name" />
                            </div>

                            <div class="col-md-2 mb-2">
                                <asp:Button ID="btnSearch" runat="server"
                                    Text="Search"
                                    CssClass="btn btn-primary-custom"
                                    CausesValidation="false"
                                    OnClick="btnSearch_Click" />
                            </div>

                            <div class="col-md-2 mb-2">
                                <asp:Button ID="btnClearSearch" runat="server"
                                    Text="Clear"
                                    CssClass="btn btn-secondary"
                                    CausesValidation="false"
                                    OnClick="btnClearSearch_Click" />
                            </div>

                        </div>

                        <asp:GridView ID="gvAssetGLMapping" runat="server"
                            AutoGenerateColumns="False"
                            CssClass="table table-bordered table-hover mt-3"
                            DataKeyNames="AssetCategoryID"
                            EmptyDataText="No asset GL mappings found."
                            OnRowCommand="gvAssetGLMapping_RowCommand">

                            <Columns>

                                <asp:BoundField DataField="CategoryCode"
                                    HeaderText="Category Code" />

                                <asp:BoundField DataField="CategoryName"
                                    HeaderText="Asset Category" />

                                <asp:BoundField DataField="AssetGLAccountID"
                                    HeaderText="Asset GL ID" />

                                <asp:BoundField DataField="DepreciationGLAccountID"
                                    HeaderText="Depreciation Expense GL ID" />

                                <asp:BoundField DataField="AccumulatedDepGLAccountID"
                                    HeaderText="Accumulated Depreciation GL ID" />

                                <asp:BoundField DataField="DisposalGLAccountID"
                                    HeaderText="Disposal GL ID" />

                                <asp:TemplateField HeaderText="Action">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkEdit" runat="server"
                                            Text="Edit"
                                            CommandName="EditMapping"
                                            CommandArgument='<%# Eval("AssetCategoryID") %>'
                                            CausesValidation="false"
                                            CssClass="btn btn-sm btn-outline-primary" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>

                        </asp:GridView>

                    </div>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
