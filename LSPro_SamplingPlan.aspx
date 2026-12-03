<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSPro_SamplingPlan.aspx.cs" Inherits="LIMS.LSPro_SamplingPlan" EnableSessionState="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <style>
        /* --- GENERAL FORM STYLES --- */
        .form-container {
            border: 1px solid #ccc;
            padding: 25px;
            margin-bottom: 30px;
            background: #fff;
            box-shadow: 0 0 10px rgba(0,0,0,0.05);
        }

        .header-table {
            width: 100%;
            border-collapse: collapse;
            margin-bottom: 25px;
        }

            .header-table td {
                border: 1px solid #000;
                padding: 10px;
                vertical-align: middle;
            }

        .header-grey {
            background-color: #d9d9d9;
            text-align: center;
            font-weight: bold;
            font-size: 18px;
        }

        /* Uniform Row Alignment */
        .form-row {
            margin-bottom: 10px;
            display: flex;
            align-items: center;
        }

        .field-label {
            font-weight: normal;
            font-size: 14px;
            margin: 0;
        }

        .colon-col {
            text-align: center;
            font-weight: bold;
            padding: 0;
            margin: 0;
        }

        /* Ensure TextAreas don't push labels off-center */
        .form-row.align-top {
            align-items: flex-start;
        }

            .form-row.align-top .field-label, .form-row.align-top .colon-col {
                padding-top: 8px;
            }

        /* --- LARGE CUSTOM CHECKBOX STYLING --- */
        .custom-checkbox-container {
            display: inline-flex;
            align-items: center;
            margin-right: 15px;
            margin-bottom: 8px;
        }

            .custom-checkbox-container > span {
                display: inline-flex;
                align-items: center;
            }

            .custom-checkbox-container input[type="checkbox"] {
                position: absolute;
                opacity: 0;
                width: 0;
                height: 0;
            }

            .custom-checkbox-container label {
                display: inline-flex;
                align-items: center;
                cursor: pointer;
                font-weight: normal;
                margin: 0;
                padding: 0;
                font-size: 14px;
            }

                /* Unchecked box */
                .custom-checkbox-container label::before {
                    content: "" !important;
                    display: inline-block !important;
                    width: 18px;
                    height: 18px;
                    min-width: 18px;
                    border: 2px solid #333 !important;
                    background-color: #fff !important;
                    background-image: none !important;
                    margin-right: 8px;
                    border-radius: 2px;
                    box-sizing: border-box;
                    position: static !important;
                    transform: none !important;
                }

                /* Hide any theme-added ::after on the label */
                .custom-checkbox-container label::after {
                    display: none !important;
                    content: none !important;
                }

            /* Checked box: tick drawn as SVG, no font dependency */
            .custom-checkbox-container input[type="checkbox"]:checked + label::before {
                background-color: #333 !important;
                background-repeat: no-repeat !important;
                background-position: center !important;
                background-size: 12px 12px !important;
                background-image: url("data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 16 16'><path fill='none' stroke='white' stroke-width='3' stroke-linecap='round' stroke-linejoin='round' d='M3 8.5l3.5 3.5L13 4.5'/></svg>") !important;
            }

            /* Keyboard focus */
            .custom-checkbox-container input[type="checkbox"]:focus + label::before {
                box-shadow: 0 0 0 2px rgba(0,123,255,.4);
            }

        /* Align the "Others" textbox neatly next to the checkbox */
        .others-input {
            width: 130px !important;
            display: inline-block !important;
            margin-left: 5px;
            height: 30px;
            vertical-align: middle;
        }


        /* --- GRID STYLES --- */
        .grid-table {
            width: 100%;
            border-collapse: collapse;
            margin-bottom: 20px;
            font-size: 12px;
            text-align: center;
        }

            .grid-table th, .grid-table td {
                border: 1px solid #000;
                padding: 6px;
            }

            .grid-table .header-bg {
                background-color: #b4c6e7;
                font-weight: bold;
            }

        /* --- SIGNATURE SECTION --- */
        .signature-section {
            display: flex;
            justify-content: space-between;
            margin-top: 50px;
            padding: 0 50px;
        }

        .sig-box {
            text-align: center;
            font-size: 15px;
        }

        .sig-line {
            margin-top: 70px;
        }

        .entry-panel {
            background-color: #f8f9fa;
            border: 1px solid #ddd;
            padding: 15px;
            margin-bottom: 20px;
            border-radius: 5px;
        }
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="container-fluid">
        <asp:Label runat="server" ID="lblMessage"></asp:Label>

        <!-- ========================================================= -->
        <!-- PAGE 1 : HEADER & DETAILS                                 -->
        <!-- ========================================================= -->
        <div class="form-container">
            <!-- FORM HEADER -->
            <table class="header-table">
                <tr>
                    <td style="width: 20%; text-align: center;">
                        <img src="../assets/img/qualis-2.png" alt="Qualis" style="height: 100px;" />
                    </td>
                    <td class="header-grey" style="width: 50%;">FORM<br />
                        <br />
                        SAMPLING PLAN 1B SCHEME
                    </td>
                    <td style="width: 30%; font-size: 13px; padding: 0;">
                        <div style="border-bottom: 1px solid #000; padding: 8px;">Doc No : TSQ-LSP-DP-092.1</div>
                        <div style="border-bottom: 1px solid #000; padding: 8px;">Revision : 00</div>
                        <div style="border-bottom: 1px solid #000; padding: 8px;">Page : Page 1 of 2</div>
                        <div style="padding: 8px;">Date : 24/10/2023</div>
                    </td>
                </tr>
            </table>

            <!-- PAGE 1 INPUTS -->
            <div class="row">
                <!-- Left Column -->
                <div class="col-md-6">
                    <div class="row form-row">
                        <div class="col-md-4 field-label">ID</div>
                        <div class="col-md-1 colon-col">:</div>
                        <div class="col-md-7">
                            <asp:TextBox ID="txtIDRef" runat="server" CssClass="form-control" />
                        </div>
                    </div>
                    <div class="row form-row">
                        <div class="col-md-4 field-label">Company Name</div>
                        <div class="col-md-1 colon-col">:</div>
                        <div class="col-md-7">
                            <asp:TextBox ID="txtCompanyName" runat="server" CssClass="form-control" />
                        </div>
                    </div>
                    <div class="row form-row align-top">
                        <div class="col-md-4 field-label">Office Address</div>
                        <div class="col-md-1 colon-col">:</div>
                        <div class="col-md-7">
                            <asp:TextBox ID="txtOfficeAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
                        </div>
                    </div>
                    <div class="row form-row align-top">
                        <div class="col-md-4 field-label">Factory Address</div>
                        <div class="col-md-1 colon-col">:</div>
                        <div class="col-md-7">
                            <asp:TextBox ID="txtFactoryAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
                        </div>
                    </div>
                </div>

                <!-- Right Column -->
                <div class="col-md-6">
                    <div class="row form-row">
                        <div class="col-md-5 field-label">Responsible Company Name (import only)</div>
                        <div class="col-md-1 colon-col">:</div>
                        <div class="col-md-6">
                            <asp:TextBox ID="txtRespCompanyName" runat="server" CssClass="form-control" />
                        </div>
                    </div>
                    <div class="row form-row align-top">
                        <div class="col-md-5 field-label">Responsible Company Address (import only)</div>
                        <div class="col-md-1 colon-col">:</div>
                        <div class="col-md-6">
                            <asp:TextBox ID="txtRespCompanyAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
                        </div>
                    </div>
                    <div class="row form-row">
                        <div class="col-md-5 field-label">Number and date of assignment letter</div>
                        <div class="col-md-1 colon-col">:</div>
                        <div class="col-md-6">
                            <asp:TextBox ID="txtAssignmentLetterNo" runat="server" CssClass="form-control" />
                        </div>
                    </div>
                    <div class="row form-row">
                        <div class="col-md-5 field-label">Number and date of Sampling Report</div>
                        <div class="col-md-1 colon-col">:</div>
                        <div class="col-md-6">
                            <asp:TextBox ID="txtSamplingReportNo" runat="server" CssClass="form-control" />
                        </div>
                    </div>
                </div>
            </div>

            <hr style="margin-top: 10px; margin-bottom: 20px;" />

            <!-- CHECKBOX SECTIONS -->
            <%--<div style="padding-left: 15px;">
                <!-- Location of Sampling -->
                <div class="row form-row" style="align-items: center;">
                    <div class="col-md-2 field-label" style="padding-left: 0;">Location of Sampling</div>
                    <div class="col-md-1 colon-col">:</div>
                    <div class="col-md-9" style="display: flex; flex-wrap: wrap; align-items: center; padding-left: 0;">

                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkLocFactory" runat="server" />
                            <asp:Label AssociatedControlID="chkLocFactory" runat="server">Factory</asp:Label>
                        </div>

                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkLocMarket" runat="server" />
                            <asp:Label AssociatedControlID="chkLocMarket" runat="server">Market</asp:Label>
                        </div>

                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkLocPort" runat="server" />
                            <asp:Label AssociatedControlID="chkLocPort" runat="server">Port</asp:Label>
                        </div>

                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkLocOthers" runat="server" />
                            <asp:Label AssociatedControlID="chkLocOthers" runat="server">Others:</asp:Label>
                            <asp:TextBox ID="txtLocOthers" runat="server" CssClass="form-control others-input" />
                        </div>
                    </div>
                </div>

                <!-- Certification Process -->
                <div class="row form-row" style="align-items: flex-start; margin-top: 10px;">
                    <div class="col-md-2 field-label" style="padding-top: 5px; padding-left: 0;">Certification Process</div>
                    <div class="col-md-1 colon-col" style="padding-top: 5px;">:</div>
                    <div class="col-md-9" style="display: flex; flex-wrap: wrap; align-items: center; padding-left: 0;">

                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkCertNew" runat="server" />
                            <asp:Label AssociatedControlID="chkCertNew" runat="server">New</asp:Label>
                        </div>

                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkCertRecert" runat="server" />
                            <asp:Label AssociatedControlID="chkCertRecert" runat="server">Re-certification</asp:Label>
                        </div>

                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkCertSurveillance" runat="server" />
                            <asp:Label AssociatedControlID="chkCertSurveillance" runat="server">Surveillance</asp:Label>
                        </div>

                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkCertProdExt" runat="server" />
                            <asp:Label AssociatedControlID="chkCertProdExt" runat="server">Product Extension</asp:Label>
                        </div>

                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkCertBrandExt" runat="server" />
                            <asp:Label AssociatedControlID="chkCertBrandExt" runat="server">Brand Extension</asp:Label>
                        </div>

                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkCertTypeExt" runat="server" />
                            <asp:Label AssociatedControlID="chkCertTypeExt" runat="server">Type Extension</asp:Label>
                        </div>

                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkCertReSampling" runat="server" />
                            <asp:Label AssociatedControlID="chkCertReSampling" runat="server">Re-sampling</asp:Label>
                        </div>

                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkCertOthers" runat="server" />
                            <asp:Label AssociatedControlID="chkCertOthers" runat="server">Others:</asp:Label>
                            <asp:TextBox ID="txtCertOthers" runat="server" CssClass="form-control others-input" />
                        </div>
                    </div>
                </div>

                <!-- Certification System -->
                <div class="row form-row" style="align-items: center; margin-top: 10px;">
                    <div class="col-md-2 field-label" style="padding-left: 0;">Certification System</div>
                    <div class="col-md-1 colon-col">:</div>
                    <div class="col-md-9" style="display: flex; flex-wrap: wrap; align-items: center; padding-left: 0;">

                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkSys5" runat="server" />
                            <asp:Label AssociatedControlID="chkSys5" runat="server">System 5</asp:Label>
                        </div>

                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkSys1b" runat="server" />
                            <asp:Label AssociatedControlID="chkSys1b" runat="server">System 1b</asp:Label>
                        </div>

                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkSysOthers" runat="server" />
                            <asp:Label AssociatedControlID="chkSysOthers" runat="server">Others:</asp:Label>
                            <asp:TextBox ID="txtSysOthers" runat="server" CssClass="form-control others-input" />
                        </div>
                    </div>
                </div>
            </div>--%>

            <!-- CHECKBOX SECTIONS -->
            <div style="padding-left: 15px;">
                <!-- Location of Sampling -->
                <div class="row form-row" style="align-items: center;">
                    <div class="col-md-2 field-label" style="padding-left: 0;">Location of Sampling</div>
                    <div class="col-md-1 colon-col">:</div>
                    <div class="col-md-9" style="display: flex; flex-wrap: wrap; align-items: center; padding-left: 0;">

                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkLocFactory" runat="server" Text="Factory" />
                        </div>
                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkLocMarket" runat="server" Text="Market" />
                        </div>
                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkLocPort" runat="server" Text="Port" />
                        </div>
                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkLocOthers" runat="server" Text="Others:" />
                            <asp:TextBox ID="txtLocOthers" runat="server" CssClass="form-control others-input" />
                        </div>
                    </div>
                </div>

                <!-- Certification Process -->
                <div class="row form-row" style="align-items: flex-start; margin-top: 10px;">
                    <div class="col-md-2 field-label" style="padding-top: 5px; padding-left: 0;">Certification Process</div>
                    <div class="col-md-1 colon-col" style="padding-top: 5px;">:</div>
                    <div class="col-md-9" style="display: flex; flex-wrap: wrap; align-items: center; padding-left: 0;">

                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkCertNew" runat="server" Text="New" />
                        </div>
                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkCertRecert" runat="server" Text="Re-certification" />
                        </div>
                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkCertSurveillance" runat="server" Text="Surveillance" />
                        </div>
                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkCertProdExt" runat="server" Text="Product Extension" />
                        </div>
                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkCertBrandExt" runat="server" Text="Brand Extension" />
                        </div>
                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkCertTypeExt" runat="server" Text="Type Extension" />
                        </div>
                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkCertReSampling" runat="server" Text="Re-sampling" />
                        </div>
                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkCertOthers" runat="server" Text="Others:" />
                            <asp:TextBox ID="txtCertOthers" runat="server" CssClass="form-control others-input" />
                        </div>
                    </div>
                </div>

                <!-- Certification System -->
                <div class="row form-row" style="align-items: center; margin-top: 10px;">
                    <div class="col-md-2 field-label" style="padding-left: 0;">Certification System</div>
                    <div class="col-md-1 colon-col">:</div>
                    <div class="col-md-9" style="display: flex; flex-wrap: wrap; align-items: center; padding-left: 0;">

                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkSys5" runat="server" Text="System 5" />
                        </div>
                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkSys1b" runat="server" Text="System 1b" />
                        </div>
                        <div class="custom-checkbox-container">
                            <asp:CheckBox ID="chkSysOthers" runat="server" Text="Others:" />
                            <asp:TextBox ID="txtSysOthers" runat="server" CssClass="form-control others-input" />
                        </div>
                    </div>
                </div>
            </div>

            <hr style="margin-top: 20px; margin-bottom: 20px;" />

            <!-- BOTTOM INPUTS -->
            <div class="row">
                <div class="col-md-6">
                    <div class="row form-row">
                        <div class="col-md-4 field-label">Commodity</div>
                        <div class="col-md-1 colon-col">:</div>
                        <div class="col-md-7">
                            <asp:TextBox ID="txtCommodity" runat="server" CssClass="form-control" />
                        </div>
                    </div>
                    <div class="row form-row">
                        <div class="col-md-4 field-label">Standard Number and Title</div>
                        <div class="col-md-1 colon-col">:</div>
                        <div class="col-md-7">
                            <asp:TextBox ID="txtStandardNumber" runat="server" CssClass="form-control" />
                        </div>
                    </div>
                    <div class="row form-row">
                        <div class="col-md-4 field-label">Sampling Method</div>
                        <div class="col-md-1 colon-col">:</div>
                        <div class="col-md-7">
                            <asp:TextBox ID="txtSamplingMethod" runat="server" CssClass="form-control" />
                        </div>
                    </div>
                </div>

                <div class="col-md-6">
                    <div class="row form-row">
                        <div class="col-md-5 field-label">Sampling Date</div>
                        <div class="col-md-1 colon-col">:</div>
                        <div class="col-md-6">
                            <asp:TextBox ID="txtSamplingDate" runat="server" CssClass="form-control" TextMode="Date" />
                        </div>
                    </div>
                    <div class="row form-row align-top">
                        <div class="col-md-5 field-label">Name and Address of Sampling Locations</div>
                        <div class="col-md-1 colon-col">:</div>
                        <div class="col-md-6">
                            <asp:TextBox ID="txtSamplingLocations" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
                        </div>
                    </div>
                </div>
            </div>

            <div style="font-size: 12px; margin-top: 20px; color: #555;">
                <strong>Note:</strong><br />
                - For Retailer or Domestic Manufacture,<br />
                &nbsp;&nbsp;Sampling location at Manufacture's address<br />
                - For Importer, sampling location at Loading port's address
            </div>
        </div>

        <!-- ========================================================= -->
        <!-- PAGE 2 : GRID & SIGNATURES                                -->
        <!-- ========================================================= -->
        <div class="form-container">
            <!-- PAGE 2 HEADER -->
            <table class="header-table">
                <tr>
                    <td style="width: 20%; text-align: center;">
                        <img src="../assets/img/qualis-2.png" alt="Qualis" style="height: 100px;" />
                    </td>
                    <td class="header-grey" style="width: 50%;">FORM<br />
                        <br />
                        SAMPLING PLAN 1B SCHEME</td>
                    <td style="width: 30%; font-size: 13px; padding: 0;">
                        <div style="border-bottom: 1px solid #000; padding: 8px;">Doc No : TSQ-LSP-DP-092.1</div>
                        <div style="border-bottom: 1px solid #000; padding: 8px;">Revision : 00</div>
                        <div style="border-bottom: 1px solid #000; padding: 8px;">Page : Page 2 of 2</div>
                        <div style="padding: 8px;">Date : 24/10/2023</div>
                    </td>
                </tr>
            </table>

            <!-- GRID ENTRY FORM -->
            <div class="entry-panel">
                <h5 style="margin-top: 0; font-weight: bold; margin-bottom: 15px;">Add / Edit Grid Row</h5>
                <div class="row form-row">
                    <div class="col-md-2 field-label">Represent Brand</div>
                    <div class="col-md-2">
                        <asp:TextBox ID="txtRepBrand" runat="server" CssClass="form-control form-control-sm" />
                    </div>

                    <div class="col-md-2 field-label">Product Brand</div>
                    <div class="col-md-2">
                        <asp:TextBox ID="txtProdBrand" runat="server" CssClass="form-control form-control-sm" />
                    </div>

                    <div class="col-md-2 field-label">Total Sample (Pcs)</div>
                    <div class="col-md-2">
                        <asp:TextBox ID="txtTotalSample" runat="server" CssClass="form-control form-control-sm" />
                    </div>
                </div>

                <div class="row form-row">
                    <div class="col-md-2 field-label">Represent Type</div>
                    <div class="col-md-2">
                        <asp:TextBox ID="txtRepType" runat="server" CssClass="form-control form-control-sm" />
                    </div>

                    <div class="col-md-2 field-label">Product Type</div>
                    <div class="col-md-2">
                        <asp:TextBox ID="txtProdType" runat="server" CssClass="form-control form-control-sm" />
                    </div>

                    <div class="col-md-2 field-label">Test Sample (Pcs)</div>
                    <div class="col-md-2">
                        <asp:TextBox ID="txtTestSample" runat="server" CssClass="form-control form-control-sm" />
                    </div>
                </div>

                <div class="row form-row">
                    <div class="col-md-2 field-label">Represent Remarks</div>
                    <div class="col-md-2">
                        <asp:TextBox ID="txtRepRemarks" runat="server" CssClass="form-control form-control-sm" />
                    </div>

                    <div class="col-md-2 field-label">Product Remarks</div>
                    <div class="col-md-2">
                        <asp:TextBox ID="txtProdRemarks" runat="server" CssClass="form-control form-control-sm" />
                    </div>

                    <div class="col-md-2 field-label">Archive Sample (Pcs)</div>
                    <div class="col-md-2">
                        <asp:TextBox ID="txtArchiveSample" runat="server" CssClass="form-control form-control-sm" />
                    </div>
                </div>

                <div class="row form-row">
                    <div class="col-md-2 field-label">General Remarks</div>
                    <div class="col-md-10">
                        <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control form-control-sm" />
                    </div>
                </div>

                <div class="text-end mt-3">
                    <asp:Button ID="btnAdd" runat="server" Text="Add to Grid" CssClass="btn btn-primary btn-sm" OnClick="btnAdd_Click" CausesValidation="false" />
                    <asp:Button ID="btnUpdate" runat="server" Text="Update Selected" CssClass="btn btn-warning btn-sm" OnClick="btnUpdate_Click" CausesValidation="false" Visible="false" />
                    <asp:Button ID="btnCancelEdit" runat="server" Text="Cancel Edit" CssClass="btn btn-default btn-sm" OnClick="btnCancelEdit_Click" CausesValidation="false" Visible="false" />
                </div>
            </div>

            <asp:HiddenField ID="hfEditIndex" runat="server" Value="-1" />

            <!-- GRID VIEW -->
            <div class="table-responsive">
                <asp:GridView ID="gvSampling" runat="server" AutoGenerateColumns="False" CssClass="grid-table"
                    DataKeyNames="No" OnRowCommand="gvSampling_RowCommand" EmptyDataText="No rows added yet. Please use the form above.">
                    <Columns>
                        <asp:BoundField DataField="No" HeaderText="No" />
                        <asp:BoundField DataField="RepBrands" HeaderText="Rep. Brand" />
                        <asp:BoundField DataField="RepTypes" HeaderText="Rep. Type" />
                        <asp:BoundField DataField="RepRemarks" HeaderText="Rep. Remarks" />
                        <asp:BoundField DataField="ProdBrands" HeaderText="Prod. Brand" />
                        <asp:BoundField DataField="ProdTypes" HeaderText="Prod. Type" />
                        <asp:BoundField DataField="ProdRemarks" HeaderText="Prod. Remarks" />
                        <asp:BoundField DataField="TotalSample" HeaderText="Total" />
                        <asp:BoundField DataField="TestSample" HeaderText="Test" />
                        <asp:BoundField DataField="ArchiveSample" HeaderText="Archive" />
                        <asp:BoundField DataField="Remarks" HeaderText="Remarks" />
                        <asp:TemplateField HeaderText="Action" ItemStyle-Width="100px">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRow" CommandArgument='<%# Container.DataItemIndex %>' CssClass="btn btn-xs btn-warning" Style="font-size: 11px; padding: 2px 5px;">Edit</asp:LinkButton>
                                <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteRow" CommandArgument='<%# Container.DataItemIndex %>' CssClass="btn btn-xs btn-danger" Style="font-size: 11px; padding: 2px 5px;" OnClientClick="return confirm('Delete this row?');">Delete</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>

            <!-- SIGNATURES -->
            <div class="signature-section">
                <div class="sig-box">
                    Sampling Officer,
                    <div class="sig-line">( ____________________ )</div>
                </div>
                <div class="sig-box">
                    Lead Team/Management,
                    <div class="sig-line">( ____________________ )</div>
                </div>
            </div>
        </div>

        <!-- ========================================================= -->
        <!-- MAIN BUTTONS                                              -->
        <!-- ========================================================= -->
        <div class="text-end mt-4" style="margin-bottom: 40px;">
            <asp:Button ID="btnSaveData" runat="server" Text="Save All Data" CssClass="btn btn-info" OnClick="btnSaveData_Click" CausesValidation="false" />
            <asp:Button ID="btnGenerate" runat="server" Text="Generate Report (Word/PDF)" CssClass="btn btn-success" OnClick="btnGenerate_Click" CausesValidation="false" />
            <asp:Button ID="btnPrint" runat="server" Text="Print Generated Report" CssClass="btn btn-default" OnClick="btnPrint_Click" CausesValidation="false" />
            <asp:Button ID="btnClear" runat="server" Text="Clear / Reset" CssClass="btn btn-danger" OnClick="btnClear_Click" CausesValidation="false" />
        </div>
    </div>
</asp:Content>
