<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="AssetDepreciationMethod.aspx.cs" Inherits="LIMS.AssetDepreciationMethod" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
        <title>Asset Depreciation Method</title>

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
                            <h2>Asset Depreciation Method Master</h2>
                        </div>
                    </div>
                    </div>
                 <div class="body">

        <asp:Label ID="lblMessage" runat="server"
            EnableViewState="false" />

        <!-- Entry Form -->
        <div class="asset-card">

            <h5 class="mb-3">Depreciation Method Details</h5>

            <asp:HiddenField ID="hfMethodID" runat="server" />

            <div class="row">

                <div class="col-md-3 mb-3">
                    <label>Method Code <span class="text-danger">*</span></label>
                    <asp:TextBox ID="txtMethodCode" runat="server"
                        CssClass="form-control" MaxLength="30" />
                </div>

                <div class="col-md-4 mb-3">
                    <label>Method Name <span class="text-danger">*</span></label>
                    <asp:TextBox ID="txtMethodName" runat="server"
                        CssClass="form-control" MaxLength="150" />
                </div>

                <div class="col-md-3 mb-3">
                    <label>Calculation Type <span class="text-danger">*</span></label>
                    <asp:DropDownList ID="ddlCalculationType" runat="server"
                        CssClass="form-control">
                        <asp:ListItem Text="-- Select Type --" Value="" />
                        <asp:ListItem Text="Straight Line Method (SLM)" Value="SLM" />
                        <asp:ListItem Text="Written Down Value (WDV)" Value="WDV" />
                        <asp:ListItem Text="Non-Depreciable" Value="NONE" />
                    </asp:DropDownList>
                </div>

                <div class="col-md-2 mb-3">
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
                Text="Save Method"
                CssClass="btn btn-primary-custom"
                OnClick="btnSave_Click" />

            <asp:Button ID="btnNew" runat="server"
                Text="New"
                CssClass="btn btn-secondary"
                CausesValidation="false"
                OnClick="btnNew_Click" />

        </div>

        <!-- Search and Grid -->
        <div class="asset-card">

            <h5 class="mb-3">Depreciation Method List</h5>

            <div class="row align-items-end">

                <div class="col-md-4 mb-2">
                    <label>Search</label>
                    <asp:TextBox ID="txtSearch" runat="server"
                        CssClass="form-control"
                        placeholder="Search code or method name" />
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

            <asp:GridView ID="gvDepreciationMethod" runat="server"
                AutoGenerateColumns="False"
                CssClass="table table-bordered table-hover mt-3"
                DataKeyNames="MethodID"
                EmptyDataText="No depreciation methods found."
                OnRowCommand="gvDepreciationMethod_RowCommand">

                <Columns>

                    <asp:BoundField DataField="MethodCode"
                        HeaderText="Method Code" />

                    <asp:BoundField DataField="MethodName"
                        HeaderText="Method Name" />

                    <asp:BoundField DataField="CalculationType"
                        HeaderText="Calculation Type" />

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
                                CommandName="EditMethod"
                                CommandArgument='<%# Eval("MethodID") %>'
                                CausesValidation="false"
                                CssClass="btn btn-sm btn-outline-primary" />
                        </ItemTemplate>
                    </asp:TemplateField>

                </Columns>

            </asp:GridView>

        </div>
</div></div></div>
    </div>

</asp:Content>
