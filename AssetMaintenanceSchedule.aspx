<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="AssetMaintenanceSchedule.aspx.cs" Inherits="LIMS.AssetMaintenanceSchedule" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Asset Maintenance Schedule</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="row clearfix">
        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
            <div class="card">
                <hr class="violet">
                <div class="header">
                    <div class="row">
                        <div class="col-sm-6">
                            <h2>ASSET MAINTENANCE SCHEDULE</h2>
            <small class="text-muted">Plan and monitor preventive maintenance</small>
        </div>
        <asp:Button ID="btnNew" runat="server" Text="+ New Schedule"
            CssClass="btn btn-primary" CausesValidation="false"
            OnClick="btnNew_Click" />
    </div>

    <asp:HiddenField ID="hdnScheduleID" runat="server" />

    <div class="card mb-4">
        <div class="card-header"><h5 class="mb-0">Schedule Information</h5></div>
        <div class="card-body">
            <div class="row g-3">

                <div class="col-md-4">
                    <label>Asset *</label>
                    <asp:DropDownList ID="ddlAsset" runat="server"
                        CssClass="form-control" />
                </div>

                <div class="col-md-4">
                    <label>Maintenance Type *</label>
                    <asp:DropDownList ID="ddlMaintenanceType" runat="server"
                        CssClass="form-control">
                        <asp:ListItem Value="">-- Select Type --</asp:ListItem>
                        <asp:ListItem>Preventive</asp:ListItem>
                        <asp:ListItem>Calibration</asp:ListItem>
                        <asp:ListItem>Inspection</asp:ListItem>
                        <asp:ListItem>Servicing</asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div class="col-md-4">
                    <label>Frequency (Days) *</label>
                    <asp:TextBox ID="txtFrequencyDays" runat="server"
                        CssClass="form-control" TextMode="Number" />
                </div>

                <div class="col-md-4">
                    <label>Last Maintenance Date</label>
                    <asp:TextBox ID="txtLastMaintenanceDate" runat="server"
                        CssClass="form-control" TextMode="Date" />
                </div>

                <div class="col-md-4">
                    <label>Next Due Date *</label>
                    <asp:TextBox ID="txtNextDueDate" runat="server"
                        CssClass="form-control" TextMode="Date" />
                </div>

                <div class="col-md-4">
                    <label>Vendor ID</label>
                    <asp:TextBox ID="txtVendorID" runat="server"
                        CssClass="form-control" TextMode="Number" />
                </div>

                <div class="col-md-4">
                    <label>Estimated Cost</label>
                    <asp:TextBox ID="txtEstimatedCost" runat="server"
                        CssClass="form-control" Text="0.00" />
                </div>

                <div class="col-md-4">
                    <label>Status</label>
                    <asp:DropDownList ID="ddlStatus" runat="server"
                        CssClass="form-control">
                        <asp:ListItem Value="1">Active</asp:ListItem>
                        <asp:ListItem Value="0">Inactive</asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div class="col-md-12">
                    <label>Description</label>
                    <asp:TextBox ID="txtDescription" runat="server"
                        CssClass="form-control" TextMode="MultiLine" Rows="2" />
                </div>

            </div>

            <div class="mt-3">
                <asp:Button ID="btnSave" runat="server" Text="Save Schedule"
                    CssClass="btn btn-primary" OnClick="btnSave_Click" />
                <asp:Button ID="btnClear" runat="server" Text="Clear"
                    CssClass="btn btn-outline-secondary" CausesValidation="false"
                    OnClick="btnClear_Click" />
                <asp:Label ID="lblMessage" runat="server"
                    CssClass="ms-3" />
            </div>
        </div>
    </div>

    <div class="card">
        <div class="card-header"><h5 class="mb-0">Maintenance Schedule Register</h5></div>
        <div class="card-body">

            <div class="row mb-3">
                <div class="col-md-4">
                    <asp:TextBox ID="txtSearch" runat="server"
                        CssClass="form-control" placeholder="Search asset or maintenance type" />
                </div>
                <div class="col-md-2">
                    <asp:Button ID="btnSearch" runat="server" Text="Search"
                        CssClass="btn btn-outline-primary" CausesValidation="false"
                        OnClick="btnSearch_Click" />
                </div>
            </div>

            <div class="table-responsive">
                <asp:GridView ID="gvSchedules" runat="server"
                    AutoGenerateColumns="false"
                    CssClass="table table-bordered table-hover"
                    DataKeyNames="ScheduleID"
                    OnRowCommand="gvSchedules_RowCommand"
                    EmptyDataText="No maintenance schedules found.">

                    <Columns>
                        <asp:BoundField DataField="ScheduleID" HeaderText="ID" />
                        <asp:BoundField DataField="AssetCode" HeaderText="Asset Code" />
                        <asp:BoundField DataField="AssetName" HeaderText="Asset Name" />
                        <asp:BoundField DataField="MaintenanceType" HeaderText="Type" />
                        <asp:BoundField DataField="FrequencyDays" HeaderText="Frequency (Days)" />
                        <asp:BoundField DataField="LastMaintenanceDate" HeaderText="Last Maintenance"
                            DataFormatString="{0:dd-MMM-yyyy}" />
                        <asp:BoundField DataField="NextDueDate" HeaderText="Next Due"
                            DataFormatString="{0:dd-MMM-yyyy}" />
                        <asp:BoundField DataField="EstimatedCost" HeaderText="Estimated Cost"
                            DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="DueStatus" HeaderText="Due Status" />

                        <asp:TemplateField HeaderText="Status">
                            <ItemTemplate>
                                <%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkEdit" runat="server"
                                    Text="Edit" CommandName="EditSchedule"
                                    CommandArgument='<%# Eval("ScheduleID") %>'
                                    CausesValidation="false" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>

                </asp:GridView>
            </div>
        </div>
    </div>
</div></div></div>
</div>
</asp:Content>
