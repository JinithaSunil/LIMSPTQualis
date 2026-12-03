<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="AssetTransfer.aspx.cs" Inherits="LIMS.AssetTransfer" %>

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
                            <h2>ASSET TRANSFER</h2>

                            <small class="text-muted">Transfer assets between departments and locations
                            </small>
                        </div>

                        <asp:Button ID="btnNew" runat="server"
                            Text="+ New Transfer"
                            CssClass="btn btn-primary"
                            CausesValidation="false"
                            OnClick="btnNew_Click" />
                    </div>

                    <asp:HiddenField ID="hdnTransferID" runat="server" />

                    <!-- TRANSFER INFORMATION -->
                    <div class="card mb-4">

                        <div class="card-header">
                            <h5 class="mb-0">Transfer Information</h5>
                        </div>

                        <div class="card-body">

                            <div class="row g-3">

                                <div class="col-md-3">
                                    <label>Transfer Number</label>
                                    <asp:TextBox ID="txtTransferNo" runat="server"
                                        CssClass="form-control"
                                        ReadOnly="true" />
                                </div>

                                <div class="col-md-3">
                                    <label>Transfer Date *</label>
                                    <asp:TextBox ID="txtTransferDate" runat="server"
                                        TextMode="Date"
                                        CssClass="form-control" />
                                </div>

                                <div class="col-md-3">
                                    <label>Asset *</label>
                                    <asp:DropDownList ID="ddlAsset" runat="server"
                                        CssClass="form-control"
                                        AutoPostBack="true"
                                        OnSelectedIndexChanged="ddlAsset_SelectedIndexChanged" />
                                </div>

                                <div class="col-md-3">
                                    <label>Status</label>
                                    <asp:TextBox ID="txtStatus" runat="server"
                                        CssClass="form-control"
                                        ReadOnly="true"
                                        Text="Draft" />
                                </div>

                            </div>

                        </div>
                    </div>

                    <!-- CURRENT ALLOCATION -->
                    <div class="card mb-4">

                        <div class="card-header">
                            <h5 class="mb-0">Current Asset Allocation</h5>
                        </div>

                        <div class="card-body">

                            <div class="row g-3">

                                <div class="col-md-4">
                                    <label>Current Department ID</label>
                                    <asp:TextBox ID="txtFromDepartment" runat="server"
                                        CssClass="form-control"
                                        ReadOnly="true" />
                                </div>

                                <div class="col-md-4">
                                    <label>Current Location</label>
                                    <asp:DropDownList ID="ddlFromLocation" runat="server"
                                        CssClass="form-control"
                                        Enabled="false" />
                                </div>

                                <div class="col-md-4">
                                    <label>Current Custodian</label>
                                    <asp:TextBox ID="txtFromCustodian" runat="server"
                                        CssClass="form-control"
                                        ReadOnly="true" />
                                </div>

                            </div>

                        </div>
                    </div>

                    <!-- NEW ALLOCATION -->
                    <div class="card mb-4">

                        <div class="card-header">
                            <h5 class="mb-0">New Asset Allocation</h5>
                        </div>

                        <div class="card-body">

                            <div class="row g-3">

                                <div class="col-md-4">
                                    <label>New Department ID *</label>
                                    <asp:TextBox ID="txtToDepartment" runat="server"
                                        CssClass="form-control"
                                        placeholder="Enter department ID" />
                                </div>

                                <div class="col-md-4">
                                    <label>New Location *</label>
                                    <asp:DropDownList ID="ddlToLocation" runat="server"
                                        CssClass="form-control" />
                                </div>

                                <div class="col-md-4">
                                    <label>New Custodian</label>
                                    <asp:TextBox ID="txtToCustodian" runat="server"
                                        CssClass="form-control"
                                        placeholder="Employee name / ID" />
                                </div>

                                <div class="col-md-12">
                                    <label>Transfer Reason *</label>
                                    <asp:TextBox ID="txtReason" runat="server"
                                        CssClass="form-control"
                                        TextMode="MultiLine"
                                        Rows="3"
                                        MaxLength="500" />
                                </div>

                            </div>

                        </div>
                    </div>

                    <!-- ACTION BUTTONS -->
                    <div class="card mb-4">
                        <div class="card-body">

                            <asp:Button ID="btnSave" runat="server"
                                Text="Save Draft"
                                CssClass="btn btn-primary"
                                OnClick="btnSave_Click" />

                            <asp:Button ID="btnSubmit" runat="server"
                                Text="Submit for Approval"
                                CssClass="btn btn-success"
                                OnClick="btnSubmit_Click" />

                            <asp:Button ID="btnApprove" runat="server"
                                Text="Approve Transfer"
                                CssClass="btn btn-success"
                                CausesValidation="false"
                                OnClick="btnApprove_Click"
                                Visible="false" />

                            <asp:Button ID="btnReject" runat="server"
                                Text="Reject"
                                CssClass="btn btn-danger"
                                CausesValidation="false"
                                OnClick="btnReject_Click"
                                Visible="false" />

                            <asp:Button ID="btnClear" runat="server"
                                Text="Clear"
                                CssClass="btn btn-outline-secondary"
                                CausesValidation="false"
                                OnClick="btnClear_Click" />

                            <asp:Label ID="lblMessage" runat="server"
                                CssClass="d-block mt-3" />

                        </div>
                    </div>

                    <!-- TRANSFER HISTORY -->
                    <div class="card">

                        <div class="card-header">
                            <h5 class="mb-0">Asset Transfer History</h5>
                        </div>

                        <div class="card-body">

                            <div class="table-responsive">

                                <asp:GridView ID="gvTransferHistory" runat="server"
                                    AutoGenerateColumns="false"
                                    CssClass="table table-bordered table-hover"
                                    DataKeyNames="TransferID"
                                    EmptyDataText="No transfer records found"
                                    OnRowCommand="gvTransferHistory_RowCommand">

                                    <Columns>

                                        <asp:BoundField DataField="TransferNo"
                                            HeaderText="Transfer No" />

                                        <asp:BoundField DataField="AssetCode"
                                            HeaderText="Asset Code" />

                                        <asp:BoundField DataField="AssetName"
                                            HeaderText="Asset Name" />

                                        <asp:BoundField DataField="TransferDate"
                                            HeaderText="Transfer Date"
                                            DataFormatString="{0:dd-MMM-yyyy}" />

                                        <asp:BoundField DataField="FromLocation"
                                            HeaderText="From Location" />

                                        <asp:BoundField DataField="ToLocation"
                                            HeaderText="To Location" />

                                        <asp:BoundField DataField="Status"
                                            HeaderText="Status" />

                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkView"
                                                    runat="server"
                                                    Text="View"
                                                    CommandName="ViewTransfer"
                                                    CommandArgument='<%# Container.DataItemIndex %>'
                                                    CssClass="btn btn-sm btn-outline-primary"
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

</asp:Content>

