<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="AssetType.aspx.cs" Inherits="LIMS.AssetType" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Asset Type Master</title>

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
                            <h2>ASSET TYPE MASTER</h2>
                        </div>
                    </div>
                </div>
                <div class="body">

                    <asp:Label ID="lblMessage" runat="server"
                        EnableViewState="false" />

                    <div class="asset-card">

                        <h5 class="mb-3">Asset Type Details</h5>

                        <asp:HiddenField ID="hfAssetTypeID" runat="server" />

                        <div class="row">

                            <div class="col-md-3 mb-3">
                                <label>Type Code <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtAssetTypeCode" runat="server"
                                    CssClass="form-control" MaxLength="30" />
                            </div>

                            <div class="col-md-4 mb-3">
                                <label>Type Name <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtAssetTypeName" runat="server"
                                    CssClass="form-control" MaxLength="150" />
                            </div>

                            <div class="col-md-3 mb-3">
                                <label>Status</label>
                                <asp:DropDownList ID="ddlIsActive" runat="server"
                                    CssClass="form-control">
                                    <asp:ListItem Text="Active" Value="1" />
                                    <asp:ListItem Text="Inactive" Value="0" />
                                </asp:DropDownList>
                            </div>

                            <div class="col-md-12 mb-3">
                                <label>Description</label>
                                <asp:TextBox ID="txtDescription" runat="server"
                                    CssClass="form-control"
                                    TextMode="MultiLine" Rows="3"
                                    MaxLength="500" />
                            </div>

                        </div>

                        <asp:Button ID="btnSave" runat="server"
                            Text="Save Type"
                            CssClass="btn btn-primary-custom"
                            OnClick="btnSave_Click" />

                        <asp:Button ID="btnNew" runat="server"
                            Text="New"
                            CssClass="btn btn-secondary"
                            CausesValidation="false"
                            OnClick="btnNew_Click" />

                    </div>

                    <div class="asset-card">

                        <h5 class="mb-3">Asset Type List</h5>

                        <div class="row align-items-end">

                            <div class="col-md-4 mb-2">
                                <label>Search</label>
                                <asp:TextBox ID="txtSearch" runat="server"
                                    CssClass="form-control"
                                    placeholder="Search type code or name" />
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

                        <asp:GridView ID="gvAssetType" runat="server"
                            AutoGenerateColumns="False"
                            CssClass="table table-bordered table-hover mt-3"
                            DataKeyNames="AssetTypeID"
                            EmptyDataText="No asset types found."
                            OnRowCommand="gvAssetType_RowCommand">

                            <Columns>

                                <asp:BoundField DataField="AssetTypeCode"
                                    HeaderText="Type Code" />

                                <asp:BoundField DataField="AssetTypeName"
                                    HeaderText="Type Name" />

                                <asp:BoundField DataField="Description"
                                    HeaderText="Description" />

                                <asp:TemplateField HeaderText="Status">
                                    <ItemTemplate>
                                        <asp:Label ID="lblStatus" runat="server"
                                            Text='<%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %>'
                                            CssClass='<%# Convert.ToBoolean(Eval("IsActive")) ? "text-success" : "text-danger" %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Action">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkEdit" runat="server"
                                            Text="Edit"
                                            CommandName="EditType"
                                            CommandArgument='<%# Eval("AssetTypeID") %>'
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
