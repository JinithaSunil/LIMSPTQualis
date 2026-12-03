<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="AssetLocation.aspx.cs" Inherits="LIMS.AssetLocation" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
        <title>Asset Location</title>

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

        .message {
            display: block;
            margin-bottom: 12px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    
    <div class="container-fluid mt-4">

        <h4 class="page-title mb-3">Asset Location Master</h4>

        <asp:Label ID="lblMessage" runat="server"
            CssClass="message" EnableViewState="false" />

        <!-- Location Entry -->
        <div class="asset-card">

            <h5 class="mb-3">Location Details</h5>

            <asp:HiddenField ID="hfLocationID" runat="server" />

            <div class="row">

                <div class="col-md-3 mb-3">
                    <label>Location Code <span class="text-danger">*</span></label>
                    <asp:TextBox ID="txtLocationCode" runat="server"
                        CssClass="form-control" MaxLength="30" />
                </div>

                <div class="col-md-3 mb-3">
                    <label>Location Name <span class="text-danger">*</span></label>
                    <asp:TextBox ID="txtLocationName" runat="server"
                        CssClass="form-control" MaxLength="150" />
                </div>

                <div class="col-md-3 mb-3">
                    <label>Parent Location</label>
                    <asp:DropDownList ID="ddlParentLocation" runat="server"
                        CssClass="form-control"
                        AppendDataBoundItems="true">
                        <asp:ListItem Text="-- Main Location --" Value="" />
                    </asp:DropDownList>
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
                    <label>Address / Description</label>
                    <asp:TextBox ID="txtAddress" runat="server"
                        CssClass="form-control"
                        TextMode="MultiLine" Rows="2"
                        MaxLength="500" />
                </div>

            </div>

            <asp:Button ID="btnSave" runat="server"
                Text="Save Location"
                CssClass="btn btn-primary-custom"
                OnClick="btnSave_Click" />

            <asp:Button ID="btnNew" runat="server"
                Text="New"
                CssClass="btn btn-secondary"
                CausesValidation="false"
                OnClick="btnNew_Click" />

        </div>

        <!-- Search -->
        <div class="asset-card">

            <div class="row align-items-end">

                <div class="col-md-4 mb-2">
                    <label>Search Location</label>
                    <asp:TextBox ID="txtSearch" runat="server"
                        CssClass="form-control"
                        placeholder="Location code or name" />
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

            <!-- Location Grid -->
            <asp:GridView ID="gvAssetLocation" runat="server"
                AutoGenerateColumns="False"
                CssClass="table table-bordered table-hover mt-3"
                DataKeyNames="LocationID"
                EmptyDataText="No locations found."
                OnRowCommand="gvAssetLocation_RowCommand">

                <Columns>

                    <asp:BoundField DataField="LocationCode"
                        HeaderText="Location Code" />

                    <asp:BoundField DataField="LocationName"
                        HeaderText="Location Name" />

                    <asp:BoundField DataField="ParentLocationName"
                        HeaderText="Parent Location" />

                    <asp:BoundField DataField="Address"
                        HeaderText="Address / Description" />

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
                                CommandName="EditLocation"
                                CommandArgument='<%# Eval("LocationID") %>'
                                CausesValidation="false"
                                CssClass="btn btn-sm btn-outline-primary" />
                        </ItemTemplate>
                    </asp:TemplateField>

                </Columns>

            </asp:GridView>

        </div>

    </div>
</asp:Content>
