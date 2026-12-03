<%@ Page Language="C#" AutoEventWireup="true"
    MasterPageFile="~/PTQualisMaster.Master"
    CodeBehind="AssetRegister.aspx.cs"
    Inherits="LIMS.AssetRegister" %>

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
                            <h2>ASSET REGISTER</h2>
                            <small class="text-muted">Manage fixed assets, financial details and depreciation
                            </small>
                        </div>
                    </div>
                </div>
                <div class="body">
                    <div class="row">
                    </div>

                    <asp:Button ID="btnNewAsset" runat="server"
                        Text="+ New Asset"
                        CssClass="btn btn-primary"
                        OnClick="btnNewAsset_Click" />


                    <asp:HiddenField ID="hdnAssetID" runat="server" />

                    <!-- ASSET FORM -->
                    <div class="card mb-4">

                        <div class="card-header">
                            <h5 class="mb-0">Asset Information</h5>
                        </div>

                        <div class="card-body">

                            <div class="row g-3">

                                <!-- BASIC INFORMATION -->

                                <div class="col-md-3">
                                    <label class="form-label">Asset Code</label>
                                    <asp:TextBox ID="txtAssetCode" runat="server"
                                        CssClass="form-control"
                                        ReadOnly="true" />
                                </div>

                                <div class="col-md-3">
                                    <label class="form-label">
                                        Asset Name <span class="text-danger">*</span>
                                    </label>
                                    <asp:TextBox ID="txtAssetName" runat="server"
                                        CssClass="form-control"
                                        MaxLength="200" />
                                </div>

                                <div class="col-md-3">
                                    <label class="form-label">
                                        Asset Category <span class="text-danger">*</span>
                                    </label>
                                    <asp:DropDownList ID="ddlCategory" runat="server"
                                        CssClass="form-control" />
                                </div>

                                <div class="col-md-3">
                                    <label class="form-label">Asset Status</label>
                                    <asp:DropDownList ID="ddlAssetStatus" runat="server"
                                        CssClass="form-control">
                                        <asp:ListItem Value="Active">Active</asp:ListItem>
                                        <asp:ListItem Value="Under Maintenance">
                            Under Maintenance
                                        </asp:ListItem>
                                        <asp:ListItem Value="Disposed">Disposed</asp:ListItem>
                                    </asp:DropDownList>
                                </div>

                                <div class="col-md-3">
                                    <label class="form-label">Manufacturer</label>
                                    <asp:TextBox ID="txtManufacturer" runat="server"
                                        CssClass="form-control" />
                                </div>

                                <div class="col-md-3">
                                    <label class="form-label">Model Number</label>
                                    <asp:TextBox ID="txtModelNumber" runat="server"
                                        CssClass="form-control" />
                                </div>

                                <div class="col-md-3">
                                    <label class="form-label">Serial Number</label>
                                    <asp:TextBox ID="txtSerialNumber" runat="server"
                                        CssClass="form-control" />
                                </div>

                                <div class="col-md-3">
                                    <label class="form-label">Supplier</label>
                                    <asp:DropDownList ID="ddlSupplier" runat="server"
                                        CssClass="form-control" OnSelectedIndexChanged="ddlSupplier_SelectedIndexChanged" AutoPostBack="true" />
                                </div>
                            </div>
                            <div class="clearfix">
                                <!-- PURCHASE INFORMATION -->

                                <div class="col-12 mt-4">
                                    <h6 class="text-primary">Purchase Information</h6>
                                    <hr />
                                </div>
                            </div>
                            <div class="row clearfix">
                                <div class="col-md-3">
                                    <label class="form-label">Purchase Date</label>
                                    <asp:TextBox ID="txtPurchaseDate" runat="server"
                                        TextMode="Date"
                                        CssClass="form-control" />
                                </div>

                                <div class="col-md-3">
                                    <label class="form-label">
                                        Capitalization Date *
                                    </label>
                                    <asp:TextBox ID="txtCapitalizationDate" runat="server"
                                        TextMode="Date"
                                        CssClass="form-control" />
                                </div>

                                <div class="col-md-3">
                                    <label class="form-label">GRN Number</label>
                                    <asp:DropDownList ID="ddlGRN" runat="server"
                                        CssClass="form-control" />
                                </div>

                                <div class="col-md-3">
                                    <label class="form-label">Purchase Invoice</label>
                                    <asp:TextBox ID="txtInvoiceNumber" runat="server"
                                        CssClass="form-control" />
                                </div>
                            </div>
                            <div class="clearfix">
                                <!-- FINANCIAL INFORMATION -->

                                <div class="col-12 mt-4">
                                    <h6 class="text-primary">Financial Information</h6>
                                    <hr />
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-3">
                                    <label class="form-label">Purchase Cost *</label>
                                    <asp:TextBox ID="txtPurchaseCost" runat="server"
                                        CssClass="form-control"
                                        Text="0.00" />
                                </div>

                                <div class="col-md-3">
                                    <label class="form-label">Additional Capitalized Cost</label>
                                    <asp:TextBox ID="txtAdditionalCost" runat="server"
                                        CssClass="form-control"
                                        Text="0.00" />
                                </div>

                                <div class="col-md-3">
                                    <label class="form-label">Residual Value</label>
                                    <asp:TextBox ID="txtResidualValue" runat="server"
                                        CssClass="form-control"
                                        Text="0.00" />
                                </div>

                                <div class="col-md-3">
                                    <label class="form-label">Capitalized Asset Cost</label>
                                    <asp:TextBox ID="txtCapitalizedCost" runat="server"
                                        CssClass="form-control"
                                        ReadOnly="true"
                                        Text="0.00" />
                                </div>
                                </div>
                                <!-- DEPRECIATION -->
                                <div class="clearfix">
                                    <div class="col-12 mt-4">
                                        <h6 class="text-primary">Depreciation Information</h6>
                                        <hr />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-3">
                                        <label class="form-label">Depreciation Method</label>
                                        <asp:DropDownList ID="ddlDepMethod" runat="server"
                                            CssClass="form-control">
                                            <asp:ListItem Value="SLM">
                            Straight Line Method
                                            </asp:ListItem>
                                            <asp:ListItem Value="WDV">
                            Written Down Value
                                            </asp:ListItem>
                                            <asp:ListItem Value="None">
                            No Depreciation
                                            </asp:ListItem>
                                        </asp:DropDownList>
                                    </div>

                                    <div class="col-md-3">
                                        <label class="form-label">Useful Life (Months)</label>
                                        <asp:TextBox ID="txtUsefulLife" runat="server"
                                            CssClass="form-control" />
                                    </div>

                                    <div class="col-md-3">
                                        <label class="form-label">Depreciation Rate (%)</label>
                                        <asp:TextBox ID="txtDepRate" runat="server"
                                            CssClass="form-control" />
                                    </div>

                                    <div class="col-md-3">
                                        <label class="form-label">Monthly Depreciation</label>
                                        <asp:TextBox ID="txtMonthlyDep" runat="server"
                                            CssClass="form-control"
                                            ReadOnly="true" />
                                    </div>
                                </div>
                                <!-- ALLOCATION -->
                            <div class="clearfix">
                                <div class="col-12 mt-4">
                                    <h6 class="text-primary">Asset Allocation</h6>
                                    <hr />
                                </div>
                                </div>
                                <div class="row">
                                <div class="col-md-4">
                                    <label class="form-label">Department</label>
                                    <asp:DropDownList ID="ddlDepartment" runat="server"
                                        CssClass="form-control" />
                                </div>

                                <div class="col-md-4">
                                    <label class="form-label">Asset Location</label>
                                    <asp:DropDownList ID="ddlLocation" runat="server"
                                        CssClass="form-control" />
                                </div>

                                <div class="col-md-4">
                                    <label class="form-label">Custodian / Assigned To</label>
                                    <asp:TextBox ID="txtCustodian" runat="server"
                                        CssClass="form-control" />
                                </div>
</div>
                                 <div class="row">
                                <div class="col-md-12">
                                    <label class="form-label">Remarks</label>
                                    <asp:TextBox ID="txtRemarks" runat="server"
                                        CssClass="form-control"
                                        TextMode="MultiLine"
                                        Rows="2" />
                                </div>

                            </div>
                        </div>
                    <!-- ACTION BUTTONS -->

                    <div class="mt-4 d-flex gap-2">

                        <asp:Button ID="btnSave" runat="server"
                            Text="Save Asset"
                            CssClass="btn btn-primary"
                            OnClick="btnSave_Click" />

                        <asp:Button ID="btnClear" runat="server"
                            Text="Clear"
                            CssClass="btn btn-outline-secondary"
                            CausesValidation="false"
                            OnClick="btnClear_Click" />

                    </div>

                    <asp:Label ID="lblMessage" runat="server"
                        CssClass="d-block mt-3" />

                </div>
            </div>

            <!-- ASSET LIST -->

            <div class="card">

                <div class="card-header d-flex justify-content-between">
                    <h5 class="mb-0">Registered Assets</h5>
                </div>

                <div class="card-body">

                    <div class="row mb-3">
                        <div class="col-md-4">
                            <asp:TextBox ID="txtSearch" runat="server"
                                CssClass="form-control"
                                placeholder="Search Asset Code / Name / Serial Number" />
                        </div>

                        <div class="col-md-2">
                            <asp:Button ID="btnSearch" runat="server"
                                Text="Search"
                                CssClass="btn btn-primary"
                                OnClick="btnSearch_Click" />
                        </div>
                    </div>

                    <div class="table-responsive">

                        <asp:GridView ID="gvAssets" runat="server"
                            AutoGenerateColumns="false"
                            DataKeyNames="AssetID"
                            CssClass="table table-bordered table-hover"
                            GridLines="None"
                            OnRowCommand="gvAssets_RowCommand"
                            EmptyDataText="No assets found">

                            <Columns>

                                <asp:BoundField DataField="AssetCode"
                                    HeaderText="Asset Code" />

                                <asp:BoundField DataField="AssetName"
                                    HeaderText="Asset Name" />

                                <asp:BoundField DataField="CategoryName"
                                    HeaderText="Category" />

                                <asp:BoundField DataField="PurchaseCost"
                                    HeaderText="Asset Cost"
                                    DataFormatString="{0:N2}" />

                                <asp:BoundField DataField="AccumulatedDepreciation"
                                    HeaderText="Accumulated Depreciation"
                                    DataFormatString="{0:N2}" />

                                <asp:BoundField DataField="BookValue"
                                    HeaderText="Book Value"
                                    DataFormatString="{0:N2}" />

                                <asp:BoundField DataField="AssetStatus"
                                    HeaderText="Status" />

                                <asp:TemplateField HeaderText="Action">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkEdit"
                                            runat="server"
                                            Text="Edit"
                                            CommandName="EditAsset"
                                            CommandArgument='<%# Container.DataItemIndex %>'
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
    </div>
    </div>
</asp:Content>
