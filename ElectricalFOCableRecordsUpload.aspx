<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ElectricalFOCableRecordsUpload.aspx.cs" Inherits="LIMS.ElectricalFOCableRecordsUpload" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Test Results Form</title>
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" rel="stylesheet" />
    <style type="text/css">
        body {
            font-family: "Calibri", "Segoe UI", sans-serif;
        }

        .form-container {
            max-width: 1200px;
            margin: 0 auto;
            padding: 20px;
        }

        .checkbox-group {
            display: flex;
            flex-direction: column;
            gap: 10px;
        }

        .checkbox-row {
            display: flex;
            gap: 20px;
        }

        .checkbox-item {
            display: flex;
            align-items: center;
            white-space: nowrap;
            font-size: 18px;
        }

            .checkbox-item input[type="checkbox"] {
                width: 20px;
                height: 20px;
                margin-right: 8px;
            }

        .btn-container {
            text-align: center;
            margin-top: 20px;
        }

        .btn {
            padding: 10px 20px;
            margin: 5px;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            font-size: 14px;
        }

        .btn-save {
            background-color: #C4398B !important;
            color: white;
        }

        .btn-save1 {
            background-color: #404045 !important;
            color: white;
        }

        .btn-save2 {
            background-color: #4D5DF0 !important;
            color: white;
        }

        .btn-save3 {
            background-color: #b34788 !important;
            color: white;
        }

        .btn-report {
            background-color: #b34788 !important;
            color: black;
        }

        .btn:hover {
            opacity: 0.8;
        }

        .btn-submit {
            background-color: #28a745;
            color: #fff;
            padding: 8px 18px;
            border: none;
            border-radius: 4px;
            cursor: pointer;
        }

            .btn-submit:hover {
                background-color: #218838;
            }

        .table-responsive {
            width: 100%;
            overflow-x: auto;
            margin-bottom: 20px;
        }

        table {
            width: 100%;
            min-width: 800px;
            border-collapse: collapse;
            background-color: #fff;
        }

        table, th, td {
            border: 2px solid #333;
            text-align: left;
        }

        td {
            padding: 8px 10px;
            text-align: left;
            vertical-align: middle;
        }

        .info-table td:first-child,
        .info-table td:nth-child(3) {
            width: 20%;
        }

        input[type="text"], input[type="number"], input[type="date"],
        .form-control {
            width: 100%;
            max-width: 100%;
            padding: 6px 8px;
            border: 1px solid #ccc;
            border-radius: 4px;
            display: block;
            box-sizing: border-box;
        }

        .center-text {
            text-align: center;
        }

        .form-actions {
            margin-top: 20px;
            text-align: center;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="form-container">
            <div class="header">
                <h2>Test Result Entry Form :
                   
                    <asp:Label ID="lblReportName" runat="server"></asp:Label>
                </h2>
                <asp:Label ID="lblstandardID" runat="server" Visible="false"></asp:Label>
                <asp:Label ID="lblReportID" runat="server" Visible="false"></asp:Label>
                <asp:Label ID="lblSampleID" runat="server" Visible="false"></asp:Label>
            </div>
            <div class="table-responsive">
                <table class="info-table">

                    <tr>
                        <td style="background-color: #d1d0d0; font-weight: bold;">Type</td>
                        <td>
                            <asp:TextBox ID="txtType" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator ID="rfvType" runat="server"
                                ControlToValidate="txtType" ValidationGroup="DefaultDataUpperDetails"
                                ErrorMessage="Type is required" Display="Dynamic" ForeColor="Red" Text="Required" />
                        </td>
                    </tr>

                    <tr>
                        <td style="background-color: #d1d0d0; font-weight: bold;">Size</td>
                        <td>
                            <asp:TextBox ID="txtSize" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator ID="rfvSize" runat="server"
                                ControlToValidate="txtSize" ValidationGroup="DefaultDataUpperDetails"
                                ErrorMessage="Size is required" Display="Dynamic" ForeColor="Red" Text="Required" />
                        </td>
                    </tr>

                    <tr>
                        <td style="background-color: #d1d0d0; font-weight: bold;">Grade</td>
                        <td>
                            <asp:TextBox ID="txtGrade" runat="server" CssClass="form-control" />
                        </td>
                    </tr>

                    <tr>
                        <td style="background-color: #d1d0d0; font-weight: bold;">Voltage</td>
                        <td>
                            <asp:TextBox ID="txtVoltage" runat="server" CssClass="form-control" />
                        </td>
                    </tr>

                    <tr>
                        <td style="background-color: #d1d0d0; font-weight: bold;">Ref. Spec.</td>
                        <td>
                            <asp:TextBox ID="txtRefSpec" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator ID="rfvRefSpec" runat="server"
                                ControlToValidate="txtRefSpec" ValidationGroup="DefaultDataUpperDetails"
                                ErrorMessage="Ref. Spec. is required" Display="Dynamic" ForeColor="Red" Text="Required" />
                        </td>
                    </tr>

                    <tr>
                        <td style="background-color: #d1d0d0; font-weight: bold;">Test Method No.</td>
                        <td>
                            <asp:TextBox ID="txtTestMethodNo" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator ID="rfvTestMethodNo" runat="server"
                                ControlToValidate="txtTestMethodNo" ValidationGroup="DefaultDataUpperDetails"
                                ErrorMessage="Test Method No. is required" Display="Dynamic" ForeColor="Red" Text="Required" />
                        </td>
                    </tr>

                    <tr>
                        <td style="background-color: #d1d0d0; font-weight: bold;">Job Order No.</td>
                        <td>
                            <asp:TextBox ID="txtJobOrderNo" runat="server" CssClass="form-control" />
                        </td>
                    </tr>

                    <tr>
                        <td style="background-color: #d1d0d0; font-weight: bold;">Work Sheet No.</td>
                        <td>
                            <asp:TextBox ID="txtWorkSheetNo" runat="server" CssClass="form-control" />
                        </td>
                    </tr>

                    <tr>
                        <td style="background-color: #d1d0d0; font-weight: bold;">Date</td>
                        <td>
                            <asp:TextBox ID="txtDate" runat="server" CssClass="form-control" TextMode="Date" />
                            <asp:RequiredFieldValidator ID="rfvDate" runat="server"
                                ControlToValidate="txtDate" ValidationGroup="DefaultDataUpperDetails"
                                ErrorMessage="Date is required" Display="Dynamic" ForeColor="Red" Text="Required" />
                        </td>
                    </tr>

                    <tr>
                        <td style="background-color: #d1d0d0; font-weight: bold;">Room No.</td>
                        <td>
                            <asp:TextBox ID="txtRoomNo" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator ID="rfvRoomNo" runat="server"
                                ControlToValidate="txtRoomNo" ValidationGroup="DefaultDataUpperDetails"
                                ErrorMessage="Room No. is required" Display="Dynamic" ForeColor="Red" Text="Required" />
                        </td>
                    </tr>

                    <tr>
                        <td style="background-color: #d1d0d0; font-weight: bold;">Room Temp. (°C)</td>
                        <td>
                            <asp:TextBox ID="txttemp" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator ID="rfvTemp" runat="server"
                                ControlToValidate="txttemp" ValidationGroup="DefaultDataUpperDetails"
                                ErrorMessage="Temperature is required" Display="Dynamic" ForeColor="Red" Text="Required" />
                        </td>
                    </tr>

                    <tr>
                        <td style="background-color: #d1d0d0; font-weight: bold;">Room Humidity (%)</td>
                        <td>
                            <asp:TextBox ID="txthumidity" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator ID="rfvHumidity" runat="server"
                                ControlToValidate="txthumidity" ValidationGroup="DefaultDataUpperDetails"
                                ErrorMessage="Humidity is required" Display="Dynamic" ForeColor="Red" Text="Required" />
                        </td>
                    </tr>

                    <tr>
                        <td style="background-color: #d1d0d0; font-weight: bold;">Equipment No.</td>
                        <td>
                            <asp:TextBox ID="txtTestEquipmentNo" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server"
                                ControlToValidate="txtTestEquipmentNo" ValidationGroup="DefaultDataUpperDetails"
                                ErrorMessage="Equipment No. is required" Display="Dynamic" ForeColor="Red" Text="Required" />
                        </td>
                    </tr>

                    <tr>
                        <td style="background-color: #d1d0d0; font-weight: bold;">Equipment</td>
                        <td colspan="3">
                            <asp:TextBox ID="txtEquipment" runat="server" CssClass="form-control" />
                        </td>
                    </tr>
                </table>
            </div>

            <br />
            <br />
            <br />

            <div id="FileUploadDiv" runat="server">
                <div class="row">
                    <div class="col-md-4">Record File Select : </div>
                    <div class="col-md-4">
                        <asp:FileUpload ID="FileUpload1" runat="server" />
                    </div>
                    <div class="col-md-4">
                        <asp:Button ID="btnFileUpload" runat="server" Text="Upload" CssClass="btn btn-save3" OnClick="btnFileUpload_Click" CausesValidation="true" ValidationGroup="DefaultDataUpperDetails" />
                    </div>
                </div>
            </div>

            <div class="btn-container">
                <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" CssClass="btn btn-save" CausesValidation="true" ValidationGroup="DefaultDataUpperDetails" />

                <asp:Button ID="btnPreView" runat="server" Text="Preview" OnClick="btnPreView_Click" CssClass="btn btn-save1" CausesValidation="true" ValidationGroup="DefaultDataUpperDetails" />

                <asp:Button ID="btnDownload" runat="server" Text="Download Word File" OnClick="btnDownload_Click" CssClass="btn btn-save2" CausesValidation="true" ValidationGroup="DefaultDataUpperDetails" />

                <asp:Button ID="btnSubmit" runat="server" Text="Submit"
                    CssClass="btn btn-submit"
                    OnClientClick="return confirm('Are you sure you want to submit the result? Once submitted, you cannot edit it.');"
                    OnClick="btnSubmit_Click"
                    CausesValidation="true"
                    ValidationGroup="DefaultDataUpperDetails" />
            </div>

        </div>

    </form>
</body>
</html>
