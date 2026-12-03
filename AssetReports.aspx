<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="AssetReports.aspx.cs"
    MasterPageFile="~/PTQualisMaster.Master"
    Inherits="LIMS.AssetReports" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <title>Asset Reports</title>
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

        .summary-card {
            background: #f7f7fb;
            border: 1px solid #e5e5ed;
            border-radius: 7px;
            padding: 15px;
            height: 100%;
        }

        .summary-label {
            color: #777;
            font-size: 13px;
        }

        .summary-value {
            font-size: 22px;
            font-weight: 600;
            margin-top: 5px;
        }

        .report-grid th {
            white-space: nowrap;
            background: #f5f5f9;
        }

        .report-grid td {
            white-space: nowrap;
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
                            <h2>ASSET REPORTS</h2>
                            <asp:Label ID="lblMessage" runat="server"
                                EnableViewState="false" />
                        </div>
                    </div>
                </div>
                <!-- FILTER PANEL -->
                <div class="card mb-4">
                    <div class="card-body" style="padding:2%">

                        <div class="section-title">Report Filters</div>

                        <div class="row">

                            <div class="col-md-3 mb-3">
                                <label class="form-label">Report Type</label>
                                <asp:DropDownList ID="ddlReportType" runat="server"
                                    CssClass="form-control">
                                    <asp:ListItem Value="AssetRegister">Asset Register</asp:ListItem>
                                    <asp:ListItem Value="Depreciation">Depreciation Report</asp:ListItem>
                                    <asp:ListItem Value="Maintenance">Maintenance Report</asp:ListItem>
                                    <asp:ListItem Value="Disposal">Disposal Report</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-md-2 mb-3">
                                <label class="form-label">From Date</label>
                                <asp:TextBox ID="txtFromDate" runat="server"
                                    CssClass="form-control" TextMode="Date" />
                            </div>

                            <div class="col-md-2 mb-3">
                                <label class="form-label">To Date</label>
                                <asp:TextBox ID="txtToDate" runat="server"
                                    CssClass="form-control" TextMode="Date" />
                            </div>

                            <div class="col-md-3 mb-3">
                                <label class="form-label">Asset Category</label>
                                <asp:DropDownList ID="ddlCategory" runat="server"
                                    CssClass="form-control" />
                            </div>

                            <div class="col-md-2 mb-3">
                                <label class="form-label">Status</label>
                                <asp:DropDownList ID="ddlStatus" runat="server"
                                    CssClass="form-control">
                                    <asp:ListItem Value="">All Statuses</asp:ListItem>
                                    <asp:ListItem Value="Active">Active</asp:ListItem>
                                    <asp:ListItem Value="Disposed">Disposed</asp:ListItem>
                                    <asp:ListItem Value="Draft">Draft</asp:ListItem>
                                    <asp:ListItem Value="Pending Approval">Pending Approval</asp:ListItem>
                                    <asp:ListItem Value="Approved">Approved</asp:ListItem>
                                    <asp:ListItem Value="Rejected">Rejected</asp:ListItem>
                                    <asp:ListItem Value="Scheduled">Scheduled</asp:ListItem>
                                    <asp:ListItem Value="In Progress">In Progress</asp:ListItem>
                                    <asp:ListItem Value="Completed">Completed</asp:ListItem>
                                    <asp:ListItem Value="Cancelled">Cancelled</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                        </div>

                        <asp:Button ID="btnGenerate" runat="server"
                            Text="Generate Report"
                            CssClass="btn btn-primary"
                            OnClick="btnGenerate_Click" />

                        <asp:Button ID="btnExport" runat="server"
                            Text="Export to Excel"
                            CssClass="btn btn-success"
                            OnClick="btnExport_Click"
                            CausesValidation="false" />

                        <asp:Button ID="btnClear" runat="server"
                            Text="Clear Filters"
                            CssClass="btn btn-secondary"
                            OnClick="btnClear_Click"
                            CausesValidation="false" />

                    </div>
                </div>

                <!-- SUMMARY -->
                <div class="row mb-4">

                    <div class="col-md-3 mb-3">
                        <div class="summary-card">
                            <div class="summary-label">
                                Total Records
                   
                            </div>
                            <div class="summary-value">
                                <asp:Label ID="lblTotalRecords" runat="server" Text="0" />
                            </div>
                        </div>
                    </div>

                    <div class="col-md-3 mb-3">
                        <div class="summary-card">
                            <div class="summary-label">
                                Total Asset Cost
                   
                            </div>
                            <div class="summary-value">
                                <asp:Label ID="lblTotalCost" runat="server" Text="0.00" />
                            </div>
                        </div>
                    </div>

                    <div class="col-md-3 mb-3">
                        <div class="summary-card">
                            <div class="summary-label">
                                Total Depreciation / Expenses
                   
                            </div>
                            <div class="summary-value">
                                <asp:Label ID="lblTotalDepreciation" runat="server" Text="0.00" />
                            </div>
                        </div>
                    </div>

                    <div class="col-md-3 mb-3">
                        <div class="summary-card">
                            <div class="summary-label">
                                Total Book Value / Proceeds
                   
                            </div>
                            <div class="summary-value">
                                <asp:Label ID="lblTotalBookValue" runat="server" Text="0.00" />
                            </div>
                        </div>
                    </div>

                </div>

                <!-- REPORT GRID -->
                <div class="card">
                    <div class="card-body" style="padding:2%">

                        <div class="section-title">
                            <asp:Label ID="lblReportHeading" runat="server"
                                Text="Asset Register" />
                        </div>

                        <div class="table-responsive">

                            <asp:GridView ID="gvAssetReport" runat="server"
                                AutoGenerateColumns="true"
                                CssClass="table table-bordered table-hover report-grid"
                                EmptyDataText="No records found for the selected filters."
                                ShowFooter="true"
                                OnRowDataBound="gvAssetReport_RowDataBound">
                            </asp:GridView>

                        </div>

                    </div>
                </div>

            </div>
        </div>
    </div>
</asp:Content>
