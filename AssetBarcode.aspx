<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="AssetBarcode.aspx.cs" Inherits="LIMS.AssetBarcode" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <title>Asset Barcode</title>

    <script src="https://cdn.jsdelivr.net/npm/jsbarcode@3.11.6/dist/JsBarcode.all.min.js"></script>

    <style>
        .barcode-card {
            border: 1px solid #e5e5e5;
            border-radius: 8px;
            padding: 15px;
            background: #fff;
            text-align: center;
            height: 100%;
        }

            .barcode-card svg {
                max-width: 100%;
                height: auto;
            }

        .barcode-code {
            font-weight: 600;
            color: #b34788;
            margin-top: 8px;
        }

        .barcode-name {
            font-size: 12px;
            color: #666;
        }

        @media print {
            .no-print {
                display: none !important;
            }

            .barcode-card {
                break-inside: avoid;
                border: 1px solid #ccc;
                margin-bottom: 10px;
            }

            .container-fluid {
                padding: 0 !important;
            }
        }

        @media print {

            /* Hide the complete ERP page */
            body * {
                visibility: hidden !important;
            }

            /* Show only barcode labels */
            #barcodePrintArea,
            #barcodePrintArea * {
                visibility: visible !important;
            }

            #barcodePrintArea {
                position: absolute;
                left: 0;
                top: 0;
                width: 100%;
                margin: 0;
                padding: 0;
            }

            .barcode-card {
                display: inline-block;
                width: 250px;
                padding: 10px;
                margin: 5px;
                border: 1px solid #ccc;
                border-radius: 5px;
                text-align: center;
                page-break-inside: avoid;
                break-inside: avoid;
            }

            /* Hide print controls */
            .no-print {
                display: none !important;
            }

            @page {
                margin: 10mm;
            }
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
                            <h2>ASSET BAR CODE GENERATION</h2>
                            <small class="text-muted">Generate and print asset barcode labels</small>
                        </div>

                        <asp:Button ID="btnPrint" runat="server"
                            Text="Print Barcodes"
                            CssClass="btn btn-primary no-print"
                            OnClientClick="window.print(); return false;" />
                    </div>

                    <div class="card mb-4 no-print">
                        <div class="card-body">

                            <div class="row g-3 align-items-end">

                                <div class="col-md-5">
                                    <label>Search Asset</label>
                                    <asp:TextBox ID="txtSearch" runat="server"
                                        CssClass="form-control"
                                        placeholder="Enter asset code or asset name" />
                                </div>

                                <div class="col-md-2">
                                    <asp:Button ID="btnSearch" runat="server"
                                        Text="Search"
                                        CssClass="btn btn-outline-primary"
                                        CausesValidation="false"
                                        OnClick="btnSearch_Click" />
                                </div>

                                <div class="col-md-2">
                                    <asp:Button ID="btnShowAll" runat="server"
                                        Text="Show All"
                                        CssClass="btn btn-outline-secondary"
                                        CausesValidation="false"
                                        OnClick="btnShowAll_Click" />
                                </div>

                            </div>

                        </div>
                    </div>

                    <div class="card">
                        <div class="card-header d-flex justify-content-between">
                            <h5 class="mb-0">Asset Barcode Labels</h5>
                            <asp:Label ID="lblCount" runat="server" CssClass="text-muted" />
                        </div>

                        <div class="card-body">

                            <asp:Label ID="lblMessage" runat="server"
                                CssClass="text-danger" />

                            <div class="row g-3">
                                <div id="barcodePrintArea">
                                    <asp:Repeater ID="rptAssets" runat="server">
                                        <ItemTemplate>

                                            <div class="col-6 col-md-4 col-lg-3">
                                                <div class="barcode-card">

                                                    <div class="barcode-name">
                                                        <%#: Eval("AssetName") %>
                                                    </div>

                                                    <svg class="asset-barcode"
                                                        data-code="<%#: Eval("AssetCode") %>">
                                                    </svg>

                                                    <div class="barcode-code">
                                                        <%#: Eval("AssetCode") %>
                                                    </div>

                                                </div>
                                            </div>

                                        </ItemTemplate>
                                    </asp:Repeater>
                                </div>
                            </div>

                        </div>
                    </div>

                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">

        function generateAssetBarcodes() {

            if (typeof JsBarcode === "undefined") {
                return;
            }

            document.querySelectorAll(".asset-barcode").forEach(function (barcode) {

                var assetCode = barcode.getAttribute("data-code");

                if (assetCode) {
                    JsBarcode(barcode, assetCode, {
                        format: "CODE128",
                        displayValue: false,
                        height: 55,
                        width: 1.6,
                        margin: 5
                    });
                }

            });
        }

        document.addEventListener("DOMContentLoaded", generateAssetBarcodes);

    </script>
</asp:Content>

