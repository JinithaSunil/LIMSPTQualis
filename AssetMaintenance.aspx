<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="AssetMaintenance.aspx.cs"
    MasterPageFile="~/PTQualisMaster.Master"
    Inherits="LIMS.AssetMaintenance" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <title>Asset Maintenance</title>
    <link href="Content/bootstrap.min.css" rel="stylesheet" />

    <style>
        .page-title {
            font-size: 22px;
            font-weight: 600;
            margin-bottom: 20px;
        }

        .section-title {
            font-size: 16px;
            font-weight: 600;
            margin-bottom: 15px;
        }

        .form-label {
            font-weight: 500;
            margin-bottom: 5px;
        }

        .status-badge {
            padding: 5px 10px;
            border-radius: 12px;
            font-size: 12px;
        }

        .asset-info {
            background: #f7f7fb;
            border: 1px solid #e5e5ed;
            padding: 12px;
            border-radius: 6px;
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
                            <h2>ASSET MAINTENANCE</h2>

                            <asp:ScriptManager ID="ScriptManager1" runat="server" />


                            <asp:Label ID="lblMessage" runat="server"
                                EnableViewState="false" />
                        </div>
                    </div>
                 <div class="clearfix">
                            <div class="card mb-4" style="padding:2%">
                                <div class="card-body">

                                    <div class="section-title">Maintenance Details</div>

                                    <asp:HiddenField ID="hfMaintenanceID" runat="server" />

                                    <div class="row">

                                        <div class="col-md-3 mb-3">
                                            <label class="form-label">Maintenance No.</label>
                                            <asp:TextBox ID="txtMaintenanceNo" runat="server"
                                                CssClass="form-control" ReadOnly="true" />
                                        </div>

                                        <div class="col-md-3 mb-3">
                                            <label class="form-label">Asset</label>
                                            <asp:DropDownList ID="ddlAsset" runat="server"
                                                CssClass="form-control"
                                                AutoPostBack="true"
                                                OnSelectedIndexChanged="ddlAsset_SelectedIndexChanged" />
                                        </div>

                                        <div class="col-md-3 mb-3">
                                            <label class="form-label">Maintenance Type</label>
                                            <asp:DropDownList ID="ddlMaintenanceType" runat="server"
                                                CssClass="form-control">
                                                <asp:ListItem Value="">-- Select --</asp:ListItem>
                                                <asp:ListItem Value="Preventive">Preventive</asp:ListItem>
                                                <asp:ListItem Value="Breakdown">Breakdown</asp:ListItem>
                                                <asp:ListItem Value="Repair">Repair</asp:ListItem>
                                                <asp:ListItem Value="Inspection">Inspection</asp:ListItem>
                                                <asp:ListItem Value="Calibration">Calibration</asp:ListItem>
                                                <asp:ListItem Value="Other">Other</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>

                                        <div class="col-md-3 mb-3">
                                            <label class="form-label">Status</label>
                                            <asp:DropDownList ID="ddlStatus" runat="server"
                                                CssClass="form-control">
                                                <asp:ListItem Value="Scheduled">Scheduled</asp:ListItem>
                                                <asp:ListItem Value="In Progress">In Progress</asp:ListItem>
                                                <asp:ListItem Value="Completed">Completed</asp:ListItem>
                                                <asp:ListItem Value="Cancelled">Cancelled</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>

                                    </div>

                                    <div class="asset-info mb-3">
                                        <div class="row">
                                            <div class="col-md-4">
                                                <strong>Asset Code:</strong>
                                                <asp:Label ID="lblAssetCode" runat="server" Text="-" />
                                            </div>
                                            <div class="col-md-4">
                                                <strong>Asset Name:</strong>
                                                <asp:Label ID="lblAssetName" runat="server" Text="-" />
                                            </div>
                                            <div class="col-md-4">
                                                <strong>Location:</strong>
                                                <asp:Label ID="lblAssetLocation" runat="server" Text="-" />
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">

                                        <div class="col-md-3 mb-3">
                                            <label class="form-label">Scheduled Date</label>
                                            <asp:TextBox ID="txtScheduledDate" runat="server"
                                                CssClass="form-control" TextMode="Date" />
                                        </div>

                                        <div class="col-md-3 mb-3">
                                            <label class="form-label">Maintenance Date</label>
                                            <asp:TextBox ID="txtMaintenanceDate" runat="server"
                                                CssClass="form-control" TextMode="Date" />
                                        </div>

                                        <div class="col-md-3 mb-3">
                                            <label class="form-label">Completed Date</label>
                                            <asp:TextBox ID="txtCompletedDate" runat="server"
                                                CssClass="form-control" TextMode="Date" />
                                        </div>

                                        <div class="col-md-3 mb-3">
                                            <label class="form-label">Next Maintenance Date</label>
                                            <asp:TextBox ID="txtNextMaintenanceDate" runat="server"
                                                CssClass="form-control" TextMode="Date" />
                                        </div>

                                        <div class="col-md-4 mb-3">
                                            <label class="form-label">Service Provider</label>
                                            <asp:TextBox ID="txtServiceProvider" runat="server"
                                                CssClass="form-control" MaxLength="200" />
                                        </div>

                                        <div class="col-md-4 mb-3">
                                            <label class="form-label">Technician</label>
                                            <asp:TextBox ID="txtTechnician" runat="server"
                                                CssClass="form-control" MaxLength="150" />
                                        </div>

                                        <div class="col-md-4 mb-3">
                                            <label class="form-label">Maintenance Cost</label>
                                            <asp:TextBox ID="txtMaintenanceCost" runat="server"
                                                CssClass="form-control" Text="0"
                                                TextMode="Number" />
                                        </div>

                                        <div class="col-md-6 mb-3">
                                            <label class="form-label">Description / Problem</label>
                                            <asp:TextBox ID="txtDescription" runat="server"
                                                CssClass="form-control" TextMode="MultiLine"
                                                Rows="3" />
                                        </div>

                                        <div class="col-md-6 mb-3">
                                            <label class="form-label">Work Performed</label>
                                            <asp:TextBox ID="txtWorkPerformed" runat="server"
                                                CssClass="form-control" TextMode="MultiLine"
                                                Rows="3" />
                                        </div>

                                        <div class="col-md-12 mb-3">
                                            <label class="form-label">Remarks</label>
                                            <asp:TextBox ID="txtRemarks" runat="server"
                                                CssClass="form-control" TextMode="MultiLine"
                                                Rows="2" />
                                        </div>

                                    </div>

                                    <asp:Button ID="btnSave" runat="server"
                                        Text="Save Maintenance"
                                        CssClass="btn btn-primary"
                                        OnClick="btnSave_Click" />

                                    <asp:Button ID="btnClear" runat="server"
                                        Text="Clear"
                                        CssClass="btn btn-secondary"
                                        CausesValidation="false"
                                        OnClick="btnClear_Click" />

                                </div>
                            </div>

                            <div class="card">
                                <div class="card-body">

                                    <div class="section-title">Maintenance History</div>

                                    <div class="row mb-3">
                                        <div class="col-md-4">
                                            <asp:DropDownList ID="ddlFilterAsset" runat="server"
                                                CssClass="form-control"
                                                AutoPostBack="true"
                                                OnSelectedIndexChanged="ddlFilterAsset_SelectedIndexChanged" />
                                        </div>
                                        <div class="col-md-3">
                                            <asp:DropDownList ID="ddlFilterStatus" runat="server"
                                                CssClass="form-control"
                                                AutoPostBack="true"
                                                OnSelectedIndexChanged="ddlFilterStatus_SelectedIndexChanged">
                                                <asp:ListItem Value="">All Statuses</asp:ListItem>
                                                <asp:ListItem>Scheduled</asp:ListItem>
                                                <asp:ListItem>In Progress</asp:ListItem>
                                                <asp:ListItem>Completed</asp:ListItem>
                                                <asp:ListItem>Cancelled</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="table-responsive">
                                        <asp:GridView ID="gvMaintenance" runat="server"
                                            AutoGenerateColumns="false"
                                            CssClass="table table-bordered table-hover"
                                            DataKeyNames="MaintenanceID"
                                            EmptyDataText="No maintenance records found."
                                            OnRowCommand="gvMaintenance_RowCommand">

                                            <Columns>
                                                <asp:BoundField DataField="MaintenanceNo"
                                                    HeaderText="Maintenance No." />

                                                <asp:BoundField DataField="AssetCode"
                                                    HeaderText="Asset Code" />

                                                <asp:BoundField DataField="AssetName"
                                                    HeaderText="Asset Name" />

                                                <asp:BoundField DataField="MaintenanceType"
                                                    HeaderText="Type" />

                                                <asp:BoundField DataField="ScheduledDate"
                                                    HeaderText="Scheduled"
                                                    DataFormatString="{0:dd-MMM-yyyy}" />

                                                <asp:BoundField DataField="CompletedDate"
                                                    HeaderText="Completed"
                                                    DataFormatString="{0:dd-MMM-yyyy}" />

                                                <asp:BoundField DataField="MaintenanceCost"
                                                    HeaderText="Cost"
                                                    DataFormatString="{0:N2}" />

                                                <asp:BoundField DataField="Status"
                                                    HeaderText="Status" />

                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkEdit" runat="server"
                                                            Text="Edit"
                                                            CommandName="EditRecord"
                                                            CommandArgument='<%# Eval("MaintenanceID") %>'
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
    </div>

</asp:Content>
