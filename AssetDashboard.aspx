
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="AssetDashboard.aspx.cs"
    MasterPageFile="~/PTQualisMaster.Master"
    Inherits="LIMS.AssetDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <title>Asset Dashboard</title>
    <link href="css/bootstrap.min.css" rel="stylesheet" />

    <script src="assets/js/chart.umd.min.js"></script>

    <style>
        .page-title {
            font-size: 23px;
            font-weight: 600;
            margin-bottom: 20px;
        }

        .asset-card {
            border: 1px solid #e8e8ee;
            border-radius: 9px;
            padding: 17px;
            background: #fff;
            height: 100%;
        }

        .asset-card .card-label {
            color: #777;
            font-size: 13px;
        }

        .asset-card .card-value {
            font-size: 25px;
            font-weight: 650;
            margin-top: 8px;
        }

        .asset-card .card-note {
            color: #999;
            font-size: 12px;
            margin-top: 5px;
        }

        .asset-icon {
            float: right;
            font-size: 23px;
            color: #8c8ca3;
        }

        .section-title {
            font-size: 16px;
            font-weight: 600;
            margin-bottom: 15px;
        }

        .chart-container {
            position: relative;
            height: 300px;
            width: 100%;
        }

        .dashboard-table th {
            background: #f7f7fa;
            white-space: nowrap;
        }

        .dashboard-table td {
            vertical-align: middle;
        }

        .dashboard-link {
            text-decoration: none;
            color: inherit;
        }

        .dashboard-link:hover .asset-card {
            border-color: #aaa;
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
                            <h2>ASSET MANAGEMENT DASHBOARD</h2>
            <asp:Label ID="lblAsOnDate" runat="server"
                CssClass="text-muted" />
        </div>

        <asp:Label ID="lblMessage" runat="server"
            EnableViewState="false" />
                        </div>
                    </div>
        <!-- ASSET SUMMARY -->
        <div class="row mb-3">

            <div class="col-xl-3 col-md-6 mb-3">
                <a href="AssetRegister.aspx" class="dashboard-link">
                    <div class="asset-card">
                        <span class="asset-icon">&#9635;</span>
                        <div class="card-label">Total Assets</div>
                        <div class="card-value">
                            <asp:Label ID="lblTotalAssets" runat="server" Text="0" />
                        </div>
                        <div class="card-note">Registered assets</div>
                    </div>
                </a>
            </div>

            <div class="col-xl-3 col-md-6 mb-3">
                <a href="AssetRegister.aspx" class="dashboard-link">
                    <div class="asset-card">
                        <span class="asset-icon">&#10003;</span>
                        <div class="card-label">Active Assets</div>
                        <div class="card-value">
                            <asp:Label ID="lblActiveAssets" runat="server" Text="0" />
                        </div>
                        <div class="card-note">Currently in service</div>
                    </div>
                </a>
            </div>

            <div class="col-xl-3 col-md-6 mb-3">
                <a href="AssetDisposal.aspx" class="dashboard-link">
                    <div class="asset-card">
                        <span class="asset-icon">&#8644;</span>
                        <div class="card-label">Disposed Assets</div>
                        <div class="card-value">
                            <asp:Label ID="lblDisposedAssets" runat="server" Text="0" />
                        </div>
                        <div class="card-note">Assets retired or disposed</div>
                    </div>
                </a>
            </div>

            <div class="col-xl-3 col-md-6 mb-3">
                <div class="asset-card">
                    <span class="asset-icon">&#8377;</span>
                    <div class="card-label">Total Capitalized Value</div>
                    <div class="card-value">
                        <asp:Label ID="lblCapitalizedValue" runat="server" Text="0.00" />
                    </div>
                    <div class="card-note">Total registered asset cost</div>
                </div>
            </div>

        </div>

        <!-- FINANCIAL SUMMARY -->
        <div class="row mb-4">

            <div class="col-xl-4 col-md-6 mb-3">
                <div class="asset-card">
                    <div class="card-label">Accumulated Depreciation</div>
                    <div class="card-value">
                        <asp:Label ID="lblAccumulatedDepreciation" runat="server" Text="0.00" />
                    </div>
                    <div class="card-note">Depreciation recorded to date</div>
                </div>
            </div>

            <div class="col-xl-4 col-md-6 mb-3">
                <div class="asset-card">
                    <div class="card-label">Net Book Value</div>
                    <div class="card-value">
                        <asp:Label ID="lblNetBookValue" runat="server" Text="0.00" />
                    </div>
                    <div class="card-note">Current value of active assets</div>
                </div>
            </div>

            <div class="col-xl-4 col-md-6 mb-3">
                <div class="asset-card">
                    <div class="card-label">Current Month Depreciation</div>
                    <div class="card-value">
                        <asp:Label ID="lblCurrentDepreciation" runat="server" Text="0.00" />
                    </div>
                    <div class="card-note">Recorded for the current month</div>
                </div>
            </div>

        </div>

        <!-- MAINTENANCE AND APPROVAL SUMMARY -->
        <div class="row mb-4">

            <div class="col-xl-3 col-md-6 mb-3">
                <a href="AssetMaintenance.aspx" class="dashboard-link">
                    <div class="asset-card">
                        <div class="card-label">Scheduled Maintenance</div>
                        <div class="card-value">
                            <asp:Label ID="lblScheduledMaintenance" runat="server" Text="0" />
                        </div>
                        <div class="card-note">Upcoming maintenance</div>
                    </div>
                </a>
            </div>

            <div class="col-xl-3 col-md-6 mb-3">
                <a href="AssetMaintenance.aspx" class="dashboard-link">
                    <div class="asset-card">
                        <div class="card-label">Overdue Maintenance</div>
                        <div class="card-value">
                            <asp:Label ID="lblOverdueMaintenance" runat="server" Text="0" />
                        </div>
                        <div class="card-note">Past scheduled date</div>
                    </div>
                </a>
            </div>

            <div class="col-xl-3 col-md-6 mb-3">
                <a href="AssetMaintenance.aspx" class="dashboard-link">
                    <div class="asset-card">
                        <div class="card-label">Maintenance In Progress</div>
                        <div class="card-value">
                            <asp:Label ID="lblMaintenanceInProgress" runat="server" Text="0" />
                        </div>
                        <div class="card-note">Currently being serviced</div>
                    </div>
                </a>
            </div>

            <div class="col-xl-3 col-md-6 mb-3">
                <a href="AssetDisposal.aspx" class="dashboard-link">
                    <div class="asset-card">
                        <div class="card-label">Pending Disposal Approval</div>
                        <div class="card-value">
                            <asp:Label ID="lblPendingDisposals" runat="server" Text="0" />
                        </div>
                        <div class="card-note">Awaiting authorization</div>
                    </div>
                </a>
            </div>

        </div>

        <!-- CHARTS -->
        <div class="row mb-4">

            <div class="col-lg-6 mb-3">
                <div class="card h-100">
                    <div class="card-body">
                        <div class="section-title">
                            Asset Value by Category
                        </div>
                        <div class="chart-container">
                            <canvas id="chartAssetCategory"></canvas>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-lg-6 mb-3">
                <div class="card h-100">
                    <div class="card-body">
                        <div class="section-title">
                            Monthly Depreciation
                        </div>
                        <div class="chart-container">
                            <canvas id="chartDepreciation"></canvas>
                        </div>
                    </div>
                </div>
            </div>

        </div>

        <!-- RECENT TRANSACTIONS -->
        <div class="row">

            <div class="col-lg-7 mb-4">
                <div class="card h-100">
                    <div class="card-body">

                        <div class="section-title">Recent Maintenance</div>

                        <div class="table-responsive">
                            <asp:GridView ID="gvRecentMaintenance" runat="server"
                                AutoGenerateColumns="false"
                                CssClass="table table-bordered table-hover dashboard-table"
                                EmptyDataText="No maintenance records found.">

                                <Columns>
                                    <asp:BoundField DataField="MaintenanceNo"
                                        HeaderText="Maintenance No." />
                                    <asp:BoundField DataField="AssetCode"
                                        HeaderText="Asset Code" />
                                    <asp:BoundField DataField="MaintenanceType"
                                        HeaderText="Type" />
                                    <asp:BoundField DataField="ScheduledDate"
                                        HeaderText="Scheduled Date"
                                        DataFormatString="{0:dd-MMM-yyyy}" />
                                    <asp:BoundField DataField="Status"
                                        HeaderText="Status" />
                                </Columns>

                            </asp:GridView>
                        </div>

                        <a href="AssetMaintenance.aspx">View all maintenance</a>

                    </div>
                </div>
            </div>

            <div class="col-lg-5 mb-4">
                <div class="card h-100">
                    <div class="card-body">

                        <div class="section-title">Recent Asset Disposals</div>

                        <div class="table-responsive">
                            <asp:GridView ID="gvRecentDisposals" runat="server"
                                AutoGenerateColumns="false"
                                CssClass="table table-bordered table-hover dashboard-table"
                                EmptyDataText="No disposal records found.">

                                <Columns>
                                    <asp:BoundField DataField="DisposalNo"
                                        HeaderText="Disposal No." />
                                    <asp:BoundField DataField="AssetCode"
                                        HeaderText="Asset Code" />
                                    <asp:BoundField DataField="DisposalDate"
                                        HeaderText="Date"
                                        DataFormatString="{0:dd-MMM-yyyy}" />
                                    <asp:BoundField DataField="GainLoss"
                                        HeaderText="Gain / Loss"
                                        DataFormatString="{0:N2}" />
                                    <asp:BoundField DataField="Status"
                                        HeaderText="Status" />
                                </Columns>

                            </asp:GridView>
                        </div>

                        <a href="AssetDisposal.aspx">View all disposals</a>

                    </div>
                </div>
            </div>

        </div>

        <asp:HiddenField ID="hfCategoryLabels" runat="server" />
        <asp:HiddenField ID="hfCategoryValues" runat="server" />
        <asp:HiddenField ID="hfDepreciationLabels" runat="server" />
        <asp:HiddenField ID="hfDepreciationValues" runat="server" />

    </div>

    <script>
        function readChartData(id) {
            var value = document.getElementById(id).value;
            return value ? JSON.parse(value) : [];
        }

        document.addEventListener("DOMContentLoaded", function () {

            var categoryLabels = readChartData('<%= hfCategoryLabels.ClientID %>');
            var categoryValues = readChartData('<%= hfCategoryValues.ClientID %>');

            var depreciationLabels = readChartData('<%= hfDepreciationLabels.ClientID %>');
            var depreciationValues = readChartData('<%= hfDepreciationValues.ClientID %>');

            new Chart(document.getElementById('chartAssetCategory'), {
                type: 'doughnut',
                data: {
                    labels: categoryLabels,
                    datasets: [{
                        data: categoryValues,
                        borderWidth: 1
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: { position: 'bottom' }
                    }
                }
            });

            new Chart(document.getElementById('chartDepreciation'), {
                type: 'bar',
                data: {
                    labels: depreciationLabels,
                    datasets: [{
                        label: 'Depreciation',
                        data: depreciationValues,
                        borderWidth: 1
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    scales: {
                        y: { beginAtZero: true }
                    }
                }
            });

        });
    </script>
</div></div>
   
</asp:Content>

