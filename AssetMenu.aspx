<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="AssetMenu.aspx.cs" Inherits="LIMS.AssetMenu" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
        <title>Asset Management Menu</title>

    <link href="css/bootstrap.min.css" rel="stylesheet" />

    <style>
        body {
            background: #f5f6fa;
            font-family: Arial, sans-serif;
        }

        .menu-header {
            background: #b34788;
            color: white;
            padding: 15px 18px;
            font-size: 15px;
            font-weight: 500;
            margin-bottom: 16px;
            box-shadow: 0 2px 5px rgba(0,0,0,.12);
        }

        .menu-section {
            background: #fff;
            padding: 18px;
            margin-bottom: 20px;
            border-radius: 3px;
            box-shadow: 0 2px 9px rgba(0,0,0,.13);
        }

        .section-heading {
            font-size: 14px;
            font-weight: 600;
            color: #344054;
            border-bottom: 1px solid #e5e5e5;
            padding-bottom: 10px;
            margin-bottom: 12px;
        }

        .section-heading i {
            color: #4778e8;
            margin-right: 7px;
        }

        .menu-grid {
            display: grid;
            grid-template-columns: repeat(4, minmax(0, 1fr));
            gap: 12px;
        }

        .menu-item {
            display: flex;
            align-items: center;
            min-height: 40px;
            padding: 10px;
            border: 1px solid #eeeeee;
            border-radius: 7px;
            text-decoration: none !important;
            color: #b34788 !important;
            font-size: 12px;
            font-weight: 600;
            transition: all .2s ease;
            background: #fff;
        }

        .menu-item i {
            font-size: 15px;
            margin-right: 10px;
            min-width: 16px;
        }

        .menu-item:hover {
            background: #fbf3f8;
            border-color: #b34788;
            box-shadow: 0 2px 5px rgba(179,71,136,.12);
        }

        .menu-item.disabled {
            opacity: .5;
            cursor: not-allowed;
        }

        @media(max-width: 1100px) {
            .menu-grid {
                grid-template-columns: repeat(3, minmax(0, 1fr));
            }
        }

        @media(max-width: 767px) {
            .menu-grid {
                grid-template-columns: repeat(2, minmax(0, 1fr));
            }
        }

        @media(max-width: 480px) {
            .menu-grid {
                grid-template-columns: 1fr;
            }
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="container-fluid">

        <div class="menu-header">
            ASSET MANAGEMENT
        </div>

        <!-- ASSET OVERVIEW -->
        <div class="menu-section">

            <div class="section-heading">
                <i class="fas fa-chart-pie"></i>
                ASSET OVERVIEW
            </div>

            <div class="menu-grid">

                <a href="AssetDashboard.aspx" class="menu-item">
                    <i class="fas fa-chart-line"></i>
                    Asset Dashboard
                </a>

                <a href="AssetRegister.aspx" class="menu-item">
                    <i class="fas fa-list"></i>
                    Asset Register
                </a>

            </div>
        </div>

        <!-- ASSET MASTERS -->
        <div class="menu-section">

            <div class="section-heading">
                <i class="fas fa-database"></i>
                ASSET MASTERS
            </div>

            <div class="menu-grid">

                <a href="AssetCategory.aspx" class="menu-item">
                    <i class="fas fa-layer-group"></i>
                    Asset Category
                </a>

                <a href="AssetLocation.aspx" class="menu-item">
                    <i class="fas fa-map-marker-alt"></i>
                    Asset Location
                </a>

                <a href="AssetType.aspx" class="menu-item">
                    <i class="fas fa-box"></i>
                    Asset Type
                </a>

                <a href="AssetDepreciationMethod.aspx" class="menu-item">
                    <i class="fas fa-calculator"></i>
                    Depreciation Method
                </a>

                <a href="AssetGLMapping.aspx" class="menu-item">
                    <i class="fas fa-link"></i>
                    Asset GL Mapping
                </a>

                <a href="AssetMaintenanceType.aspx" class="menu-item">
                    <i class="fas fa-tools"></i>
                    Maintenance Type
                </a>

            </div>
        </div>

        <!-- ASSET TRANSACTIONS -->
        <div class="menu-section">

            <div class="section-heading">
                <i class="fas fa-file-invoice"></i>
                ASSET TRANSACTIONS
            </div>

            <div class="menu-grid">

                <a href="AssetAcquisition.aspx" class="menu-item">
                    <i class="fas fa-cart-plus"></i>
                    Asset Acquisition
                </a>

                <a href="AssetRegister.aspx" class="menu-item">
                    <i class="fas fa-clipboard-list"></i>
                    Asset Register
                </a>

                <a href="AssetTransfer.aspx" class="menu-item">
                    <i class="fas fa-exchange-alt"></i>
                    Asset Transfer
                </a>

                <a href="AssetDisposal.aspx" class="menu-item">
                    <i class="fas fa-trash-alt"></i>
                    Asset Disposal
                </a>

            </div>
        </div>

        <!-- DEPRECIATION -->
        <div class="menu-section">

            <div class="section-heading">
                <i class="fas fa-calculator"></i>
                DEPRECIATION MANAGEMENT
            </div>

            <div class="menu-grid">

                <a href="AssetDepreciation.aspx" class="menu-item">
                    <i class="fas fa-calculator"></i>
                    Depreciation Calculation
                </a>

                <a href="AssetDepreciation.aspx" class="menu-item">
                    <i class="fas fa-check-circle"></i>
                    Depreciation Approval
                </a>

                <a href="AssetDepreciation.aspx" class="menu-item">
                    <i class="fas fa-book"></i>
                    Depreciation Posting
                </a>

                <a href="AssetDepreciation.aspx" class="menu-item">
                    <i class="fas fa-history"></i>
                    Depreciation History
                </a>

            </div>
        </div>

        <!-- MAINTENANCE -->
        <div class="menu-section">

            <div class="section-heading">
                <i class="fas fa-tools"></i>
                MAINTENANCE MANAGEMENT
            </div>

            <div class="menu-grid">

                <a href="AssetMaintenance.aspx" class="menu-item">
                    <i class="fas fa-wrench"></i>
                    Asset Maintenance
                </a>

                <a href="AssetMaintenanceSchedule.aspx" class="menu-item">
                    <i class="fas fa-calendar-alt"></i>
                    Preventive Maintenance Schedule
                </a>

                <a href="AssetMaintenance.aspx" class="menu-item">
                    <i class="fas fa-clock"></i>
                    Maintenance Due List
                </a>

                <a href="AssetMaintenance.aspx" class="menu-item">
                    <i class="fas fa-history"></i>
                    Maintenance History
                </a>

            </div>
        </div>

        <!-- ASSET VERIFICATION -->
        <div class="menu-section">

            <div class="section-heading">
                <i class="fas fa-clipboard-check"></i>
                ASSET VERIFICATION
            </div>

            <div class="menu-grid">

                <a href="AssetVerification.aspx" class="menu-item">
                    <i class="fas fa-check-square"></i>
                    Physical Verification
                </a>

                <a href="AssetAllocation.aspx" class="menu-item">
                    <i class="fas fa-user-tag"></i>
                    Asset Allocation
                </a>

                <a href="AssetTransfer.aspx" class="menu-item">
                    <i class="fas fa-exchange-alt"></i>
                    Movement History
                </a>

                <a href="AssetBarcode.aspx" class="menu-item">
                    <i class="fas fa-qrcode"></i>
                    Barcode / QR Labels
                </a>

            </div>
        </div>

        <!-- REPORTS -->
        <div class="menu-section">

            <div class="section-heading">
                <i class="fas fa-chart-bar"></i>
                REPORTS & MANAGEMENT
            </div>

            <div class="menu-grid">

                <a href="AssetReports.aspx" class="menu-item">
                    <i class="fas fa-file-alt"></i>
                    Asset Reports
                </a>

                <a href="AssetReports.aspx?Report=Acquisition" class="menu-item">
                    <i class="fas fa-file-invoice"></i>
                    Acquisition Report
                </a>

                <a href="AssetReports.aspx?Report=Depreciation" class="menu-item">
                    <i class="fas fa-chart-line"></i>
                    Depreciation Report
                </a>

                <a href="AssetReports.aspx?Report=Maintenance" class="menu-item">
                    <i class="fas fa-tools"></i>
                    Maintenance Report
                </a>

                <a href="AssetReports.aspx?Report=Transfer" class="menu-item">
                    <i class="fas fa-exchange-alt"></i>
                    Transfer Report
                </a>

                <a href="AssetReports.aspx?Report=Disposal" class="menu-item">
                    <i class="fas fa-trash-alt"></i>
                    Disposal Report
                </a>

                <a href="AssetReports.aspx?Report=Valuation" class="menu-item">
                    <i class="fas fa-coins"></i>
                    Asset Valuation Report
                </a>

                <a href="AssetReports.aspx?Report=Category" class="menu-item">
                    <i class="fas fa-layer-group"></i>
                    Category-wise Report
                </a>

            </div>
        </div>

    </div>

</asp:Content>
