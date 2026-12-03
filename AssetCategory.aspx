<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="AssetCategory.aspx.cs" Inherits="LIMS.AssetCategory" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Asset Category</title>
    <style>
        .page-title {
            font-size: 22px;
            font-weight: 600;
            margin-bottom: 20px;
        }

        .section-title {
            font-size: 16px;
            font-weight: 600;
            margin-bottom: 18px;
        }

        .form-label {
            font-weight: 500;
            margin-bottom: 5px;
        }

        .form-card {
            border: 1px solid #eee;
            border-radius: 7px;
        }

        .table th {
            background: #f7f7fa;
            white-space: nowrap;
        }

        .table td {
            vertical-align: middle;
        }

        .required {
            color: #dc3545;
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
                            <h2>ASSET CATEGORY</h2>
                        </div>
                    </div>
                    </div>
                 <div class="body">
                    <div class="row">
                        <asp:Label ID="lblMessage" runat="server"
                            EnableViewState="false" />

                        <!-- CATEGORY FORM -->
                        <div class="card form-card mb-4">
                            <div class="card-body">

                                <div class="section-title">Category Details</div>

                                <asp:HiddenField ID="hfAssetCategoryID" runat="server" />

                                <div class="row">

                                    <div class="col-md-3 mb-3">
                                        <label class="form-label">
                                            Category Code <span class="required">*</span>
                                        </label>
                                        <asp:TextBox ID="txtCategoryCode" runat="server"
                                            CssClass="form-control"
                                            MaxLength="30"
                                            placeholder="e.g. LAB" />
                                    </div>

                                    <div class="col-md-5 mb-3">
                                        <label class="form-label">
                                            Category Name <span class="required">*</span>
                                        </label>
                                        <asp:TextBox ID="txtCategoryName" runat="server"
                                            CssClass="form-control"
                                            MaxLength="150"
                                            placeholder="Enter category name" />
                                    </div>

                                    <div class="col-md-2 mb-3">
                                        <label class="form-label">Depreciable</label>
                                        <asp:DropDownList ID="ddlIsDepreciable" runat="server"
                                            CssClass="form-control">
                                            <asp:ListItem Value="1">Yes</asp:ListItem>
                                            <asp:ListItem Value="0">No</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>

                                    <div class="col-md-2 mb-3">
                                        <label class="form-label">Status</label>
                                        <asp:DropDownList ID="ddlIsActive" runat="server"
                                            CssClass="form-control">
                                            <asp:ListItem Value="1">Active</asp:ListItem>
                                            <asp:ListItem Value="0">Inactive</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>

                                </div>

                                <hr />

                                <div class="section-title">
                                    Accounting Configuration
                                </div>

                                <div class="row">

                                    <div class="col-md-3 mb-3">
                                        <label class="form-label">Asset GL Account ID</label>
                                        <asp:TextBox ID="txtAssetGLAccountID" runat="server"
                                            CssClass="form-control"
                                            TextMode="Number"
                                            placeholder="COA Account ID" />
                                    </div>

                                    <div class="col-md-3 mb-3">
                                        <label class="form-label">Depreciation Expense GL ID</label>
                                        <asp:TextBox ID="txtDepreciationGLAccountID" runat="server"
                                            CssClass="form-control"
                                            TextMode="Number"
                                            placeholder="COA Account ID" />
                                    </div>

                                    <div class="col-md-3 mb-3">
                                        <label class="form-label">Accumulated Depreciation GL ID</label>
                                        <asp:TextBox ID="txtAccumulatedDepGLAccountID" runat="server"
                                            CssClass="form-control"
                                            TextMode="Number"
                                            placeholder="COA Account ID" />
                                    </div>

                                    <div class="col-md-3 mb-3">
                                        <label class="form-label">Disposal GL Account ID</label>
                                        <asp:TextBox ID="txtDisposalGLAccountID" runat="server"
                                            CssClass="form-control"
                                            TextMode="Number"
                                            placeholder="COA Account ID" />
                                    </div>

                                </div>

                                <div class="mt-2">

                                    <asp:Button ID="btnSave" runat="server"
                                        Text="Save Category"
                                        CssClass="btn btn-primary"
                                        OnClick="btnSave_Click" />

                                    <asp:Button ID="btnClear" runat="server"
                                        Text="Clear"
                                        CssClass="btn btn-secondary"
                                        CausesValidation="false"
                                        OnClick="btnClear_Click" />

                                </div>

                            </div>
                        </div>

                        <!-- CATEGORY LIST -->
                        <div class="card">
                            <div class="card-body">

                                <div class="section-title">Asset Category List</div>

                                <div class="row mb-3">

                                    <div class="col-md-4">
                                        <asp:TextBox ID="txtSearch" runat="server"
                                            CssClass="form-control"
                                            placeholder="Search category code or name"
                                            AutoPostBack="true"
                                            OnTextChanged="txtSearch_TextChanged" />
                                    </div>

                                    <div class="col-md-3">
                                        <asp:DropDownList ID="ddlFilterStatus" runat="server"
                                            CssClass="form-control"
                                            AutoPostBack="true"
                                            OnSelectedIndexChanged="ddlFilterStatus_SelectedIndexChanged">
                                            <asp:ListItem Value="">All Statuses</asp:ListItem>
                                            <asp:ListItem Value="1">Active</asp:ListItem>
                                            <asp:ListItem Value="0">Inactive</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>

                                </div>

                                <div class="table-responsive">

                                    <asp:GridView ID="gvAssetCategory" runat="server"
                                        AutoGenerateColumns="false"
                                        CssClass="table table-bordered table-hover"
                                        DataKeyNames="AssetCategoryID"
                                        EmptyDataText="No asset categories found."
                                        OnRowCommand="gvAssetCategory_RowCommand">

                                        <Columns>

                                            <asp:BoundField DataField="CategoryCode"
                                                HeaderText="Category Code" />

                                            <asp:BoundField DataField="CategoryName"
                                                HeaderText="Category Name" />

                                            <asp:TemplateField HeaderText="Depreciable">
                                                <ItemTemplate>
                                                    <%# Convert.ToBoolean(Eval("IsDepreciable"))
                                        ? "Yes" : "No" %>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:BoundField DataField="AssetGLAccountID"
                                                HeaderText="Asset GL ID" />

                                            <asp:BoundField DataField="DepreciationGLAccountID"
                                                HeaderText="Depreciation GL ID" />

                                            <asp:BoundField DataField="AccumulatedDepGLAccountID"
                                                HeaderText="Accumulated Dep. GL ID" />

                                            <asp:BoundField DataField="DisposalGLAccountID"
                                                HeaderText="Disposal GL ID" />

                                            <asp:TemplateField HeaderText="Status">
                                                <ItemTemplate>
                                                    <%# Convert.ToBoolean(Eval("IsActive"))
                                        ? "Active" : "Inactive" %>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Action">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkEdit" runat="server"
                                                        Text="Edit"
                                                        CommandName="EditRecord"
                                                        CommandArgument='<%# Eval("AssetCategoryID") %>'
                                                        CausesValidation="false" />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>

                                    </asp:GridView>

                                </div>

                            </div>
                        </div>

                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
