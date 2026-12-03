<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="AssetMaintenanceType.aspx.cs" Inherits="LIMS.AssetMaintenanceType" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="row clearfix">
        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
            <div class="card">
                <hr class="violet">
                <div class="header">
                    <div class="row">
                        <div class="col-sm-6">
                            <h2>Asset Maintenance Type Master</h2>
                        </div>
                    </div>
                </div>
                <div class="body">

        <asp:Label ID="lblMessage" runat="server"
            EnableViewState="false" />

        <!-- Entry Form -->
        <div class="asset-card">

            <h5 class="mb-3">Maintenance Type Details</h5>

            <asp:HiddenField ID="hfMaintenanceTypeID" runat="server" />

            <div class="row">

                <div class="col-md-3 mb-3">
                    <label>Type Code <span class="text-danger">*</span></label>
                    <asp:TextBox ID="txtMaintenanceTypeCode" runat="server"
                        CssClass="form-control" MaxLength="30" />
                </div>

                <div class="col-md-4 mb-3">
                    <label>Maintenance Type Name <span class="text-danger">*</span></label>
                    <asp:TextBox ID="txtMaintenanceTypeName" runat="server"
                        CssClass="form-control" MaxLength="150" />
                </div>

                <div class="col-md-3 mb-3">
                    <label>Maintenance Classification</label>
                    <asp:DropDownList ID="ddlIsPreventive" runat="server"
                        CssClass="form-control">
                        <asp:ListItem Text="Corrective / Other" Value="0" />
                        <asp:ListItem Text="Preventive" Value="1" />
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
                Text="Save Maintenance Type"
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

            <h5 class="mb-3">Maintenance Type List</h5>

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

            <asp:GridView ID="gvMaintenanceType" runat="server"
                AutoGenerateColumns="False"
                CssClass="table table-bordered table-hover mt-3"
                DataKeyNames="MaintenanceTypeID"
                EmptyDataText="No maintenance types found."
                OnRowCommand="gvMaintenanceType_RowCommand">

                <Columns>

                    <asp:BoundField DataField="MaintenanceTypeCode"
                        HeaderText="Type Code" />

                    <asp:BoundField DataField="MaintenanceTypeName"
                        HeaderText="Maintenance Type" />

                    <asp:TemplateField HeaderText="Classification">
                        <ItemTemplate>
                            <%# Convert.ToBoolean(Eval("IsPreventive"))
                                ? "Preventive"
                                : "Corrective / Other" %>
                        </ItemTemplate>
                    </asp:TemplateField>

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
                                CommandName="EditMaintenanceType"
                                CommandArgument='<%# Eval("MaintenanceTypeID") %>'
                                CausesValidation="false"
                                CssClass="btn btn-sm btn-outline-primary" />
                        </ItemTemplate>
                    </asp:TemplateField>

                </Columns>

            </asp:GridView>

        </div>

    </div></div></div></div>

</asp:Content>
