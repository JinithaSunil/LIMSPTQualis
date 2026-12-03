<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSPro_SummaryReport.aspx.cs" Inherits="LIMS.LSPro_SummaryReport" EnableSessionState="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .summary-table {
            width: 100%;
            border-collapse: collapse;
            margin-bottom: 20px;
        }

            .summary-table td, .summary-table th {
                border: 1px solid #000;
                padding: 8px;
                vertical-align: middle;
            }

        .label-col {
            width: 25%;
            font-weight: bold;
        }

        .colon-col {
            width: 2%;
            text-align: center;
        }

        .header-title {
            background-color: #c0c0c0;
            text-align: center;
            font-weight: bold;
            font-size: 24px;
        }

        .box-input {
            border: 2px solid #000;
            width: 60px;
            text-align: center;
            display: inline-block;
            margin: 0 10px;
        }

        .text-area-large {
            width: 100%;
            min-height: 100px;
            border: none;
            resize: vertical;
            outline: none;
        }

        .text-area-med {
            width: 100%;
            min-height: 60px;
            border: none;
            resize: vertical;
            outline: none;
        }

        .signature-section {
            display: flex;
            justify-content: space-between;
            margin-top: 30px;
        }

        .signature-box {
            width: 45%;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="container-fluid">
        <asp:Label runat="server" ID="lblMessage"></asp:Label>

        <!-- HEADER SECTION -->
        <table class="summary-table" style="margin-top: 20px;">
            <tr>
                <td style="width: 25%;">Doc.No.<br />
                    TSQ-LSP-QAF-141<br />
                    <br />
                    Rev. No.<br />
                    01
                </td>
                <td style="width: 25%;">Date<br />
                    March.5.2015<br />
                    <br />
                    Page No.<br />
                    Page 1 of 1
                </td>
                <td class="header-title" style="width: 35%;">SUMMARY REPORT
                </td>
                <td style="width: 15%; text-align: center;">
                    <!-- Replace with your actual logo image path -->
                    <img src="../assets/img/qualis-2.png" alt="Qualis" style="max-width: 100px;" />
                </td>
            </tr>
        </table>

        <!-- MAIN DETAILS TABLE -->
        <table class="summary-table">
            <tr>
                <td class="label-col">1. Audit Purpose</td>
                <td class="colon-col">:</td>
                <td>
                    <asp:TextBox ID="txtAuditPurpose" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" /></td>
            </tr>
            <tr>
                <td class="label-col">2. Company</td>
                <td class="colon-col">:</td>
                <td>
                    <asp:TextBox ID="txtCompany" runat="server" CssClass="form-control" /></td>
            </tr>
            <tr>
                <td class="label-col">3. Factory Address</td>
                <td class="colon-col">:</td>
                <td>
                    <asp:TextBox ID="txtFactoryAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" /></td>
            </tr>
            <tr>
                <td class="label-col">4. Audit Date</td>
                <td class="colon-col">:</td>
                <td>
                    <asp:TextBox ID="txtAuditDate" runat="server" CssClass="form-control" /></td>
            </tr>
            <tr>
                <td class="label-col">5. Audit Team</td>
                <td class="colon-col">:</td>
                <td>
                    <asp:TextBox ID="txtAuditTeam" runat="server" CssClass="form-control" /></td>
            </tr>
            <tr>
                <td class="label-col">6. Guidance Standard</td>
                <td class="colon-col">:</td>
                <td>
                    <asp:TextBox ID="txtGuidanceStandard" runat="server" CssClass="form-control" /></td>
            </tr>
            <tr>
                <td class="label-col">7. Product Name</td>
                <td class="colon-col">:</td>
                <td>
                    <asp:TextBox ID="txtProductName" runat="server" CssClass="form-control" /></td>
            </tr>
            <tr>
                <td class="label-col">8. Brand</td>
                <td class="colon-col">:</td>
                <td>
                    <asp:TextBox ID="txtBrand" runat="server" CssClass="form-control" /></td>
            </tr>
        </table>

        <!-- NON CONFORMANCE BOX -->
        <table class="summary-table">
            <tr>
                <td colspan="2" style="font-weight: bold; padding: 15px;">Non Conformance Number : 
                    <span style="margin-left: 20px;">Major :</span>
                    <asp:TextBox ID="txtMajor" runat="server" CssClass="box-input" TextMode="Number" Text="0" />
                    <span style="margin-left: 20px;">Minor:</span>
                    <asp:TextBox ID="txtMinor" runat="server" CssClass="box-input" TextMode="Number" Text="0" />
                    <span style="margin-left: 20px;">Obs :</span>
                    <asp:TextBox ID="txtObs" runat="server" CssClass="box-input" TextMode="Number" Text="0" />
                </td>
            </tr>
            <tr>
                <td colspan="2" style="padding: 15px;">
                    <div style="margin-bottom: 15px;">
                        <strong>Minor:</strong><br />
                        <asp:TextBox ID="txtMinorDetails" runat="server" CssClass="text-area-med" TextMode="MultiLine" />
                    </div>
                    <div style="margin-bottom: 15px;">
                        <strong>Observation:</strong><br />
                        <asp:TextBox ID="txtObservationDetails" runat="server" CssClass="text-area-med" TextMode="MultiLine" />
                    </div>
                    <div>
                        <strong>Positive Finding:</strong><br />
                        <asp:TextBox ID="txtPositiveFinding" runat="server" CssClass="text-area-med" TextMode="MultiLine" />
                    </div>
                </td>
            </tr>
            <tr>
                <td colspan="2" style="padding: 15px;">
                    <strong>Conclusion The Audit Result:</strong><br />
                    <asp:TextBox ID="txtConclusion" runat="server" CssClass="text-area-large" TextMode="MultiLine" />
                </td>
            </tr>
            <tr>
                <td colspan="2" >
                    <div class="signature-section">
                        <div class="signature-box" style="padding: 10px;">
                            <strong>Report by:</strong>
                            <asp:TextBox ID="txtReportBy" runat="server" CssClass="form-control" placeholder="Name" />
                        </div>

                        <div class="signature-box" style="padding: 10px;">
                            <strong>Confirm</strong>
                            <asp:TextBox ID="txtConfirm" runat="server" CssClass="form-control" placeholder="Name" />
                        </div>

                        <div class="signature-box" style="padding: 10px;">
                            <strong>Lead Auditor</strong><br />
                            <asp:TextBox ID="txtLeadAuditor" runat="server" CssClass="form-control" placeholder="Lead Auditor Name" />
                        </div>
                    </div>
                </td>
            </tr>
        </table>

        <!-- BUTTONS -->
        <div class="text-end mt-4" style="margin-bottom: 30px;">
            <asp:Button ID="btnSaveData" runat="server" Text="Save Data" CssClass="btn btn-info" OnClick="btnSaveData_Click" CausesValidation="false" />
            <asp:Button ID="btnGenerate" runat="server" Text="Generate Summary Report" CssClass="btn btn-success" OnClick="btnGenerate_Click" CausesValidation="false" />
            <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="btn btn-default" OnClick="btnPrint_Click" CausesValidation="false" />
            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-danger" OnClick="btnClear_Click" CausesValidation="false" />
        </div>
    </div>
</asp:Content>
