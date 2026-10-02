<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ElectricalAccessoriesRecordsUpload.aspx.cs" Inherits="LIMS.ElectricalAccessoriesRecordsUpload" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Test Results Form</title>
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" rel="stylesheet" />
    <style type="text/css">
        body {
            font-family: "Calibri", "Segoe UI", sans-serif;
            /*font-size: 14px;*/
        }

        .form-container {
            max-width: 1200px;
            margin: 0 auto;
            padding: 20px;
        }

        .clause-table {
            border-collapse: collapse;
            width: 100%;
            margin-bottom: 20px;
            border: 2px solid #333;
        }

        .header-row {
            color: black;
            font-weight: bold;
        }

        .sub-header-row {
            background-color: #d1d0d0;
            font-weight: bold;
        }

        .clause-table td, .clause-table th {
            border: 1px solid black;
            padding: 8px;
            text-align: left;
            vertical-align: top;
        }

        .clause-number {
            width: 10%;
            font-weight: bold;
        }

        .requirement {
            width: 45%;
        }

        .result {
            width: 25%;
        }

        .remark {
            width: 20%;
        }

        /*.checkbox-group label {
            display: block;
            margin-bottom: 5px;
        }*/

        .checkbox-group {
            display: flex;
            flex-direction: column;
            gap: 10px; /* spacing between rows */
        }

        .checkbox-row {
            display: flex;
            gap: 20px; /* spacing between items in a row */
        }

        .checkbox-item {
            display: flex;
            align-items: center;
            white-space: nowrap;
        }

        .checkbox-item {
            display: flex;
            align-items: center;
            white-space: nowrap;
            font-size: 18px; /* Increase font size */
        }

            .checkbox-item input[type="checkbox"] {
                width: 20px; /* Increase checkbox width */
                height: 20px; /* Increase checkbox height */
                margin-right: 8px; /* Space between checkbox and label */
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
            /*background-color: #4CAF50;*/
            background-color: #C4398B !important;
            color: white;
        }

        .btn-save1 {
            /*background-color: #4CAF50;*/
            background-color: #404045 !important;
            color: white;
        }

        .btn-save2 {
            /*background-color: #4CAF50;*/
            background-color: #4D5DF0 !important;
            color: white;
        }

        .btn-save3 {
            /*background-color: #4CAF50;*/
            background-color: #b34788 !important;
            color: white;
        }

        .btn-save4 {
            /*background-color: #4CAF50;*/
            background-color: #0d6efd !important;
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
            min-width: 800px; /* More room for fields */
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
            text-align: left;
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

        .upload-row {
            display: flex;
            justify-content: space-between;
            align-items: center;
            gap: 20px;
            flex-wrap: wrap;
        }

        .upload-item {
            display: flex;
            align-items: center;
            gap: 10px;
            flex: 1 1 45%;
            white-space: nowrap;
        }

            .upload-item span {
                font-weight: bold;
                color: #333;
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
                        <td style="background-color: #d1d0d0; font-weight: bold;">Request Number</td>
                        <td colspan="3">
                            <asp:TextBox ID="txtRequestNo" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server"
                                ControlToValidate="txtRequestNo" ValidationGroup="DefaultDataUpperDetails"
                                ErrorMessage="required" Display="Dynamic" ForeColor="Red" Text="Required" />
                        </td>
                    </tr>

                    <tr>
                        <td style="background-color: #d1d0d0; font-weight: bold;">Order Number (WO)</td>
                        <td colspan="3">
                            <asp:TextBox ID="txtworkorder" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server"
                                ControlToValidate="txtworkorder" ValidationGroup="DefaultDataUpperDetails"
                                ErrorMessage=" required" Display="Dynamic" ForeColor="Red" Text="Required" />
                        </td>
                    </tr>

                    <tr>
                        <td style="background-color: #d1d0d0; font-weight: bold;">Test Category</td>
                        <td colspan="3">
                            <asp:TextBox ID="txtTestCategory" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server"
                                ControlToValidate="txtTestCategory" ValidationGroup="DefaultDataUpperDetails"
                                ErrorMessage=" required" Display="Dynamic" ForeColor="Red" Text="Required" />
                        </td>
                    </tr>

                    <tr>
                        <td style="background-color: #d1d0d0; font-weight: bold;">Product</td>
                        <td>
                            <asp:TextBox ID="txtProduct" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server"
                                ControlToValidate="txtProduct" ValidationGroup="DefaultDataUpperDetails"
                                ErrorMessage="Product is required" Display="Dynamic" ForeColor="Red" Text="Required" />
                        </td>
                    </tr>

                    <tr>
                        <td style="background-color: #d1d0d0; font-weight: bold;">Brand</td>
                        <td>
                            <asp:TextBox ID="txtBrand" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server"
                                ControlToValidate="txtType" ValidationGroup="DefaultDataUpperDetails"
                                ErrorMessage="Brand is required" Display="Dynamic" ForeColor="Red" Text="Required" />
                        </td>
                    </tr>


                    <tr>
                        <td style="background-color: #d1d0d0; font-weight: bold;">Type/Model</td>
                        <td>
                            <asp:TextBox ID="txtType" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server"
                                ControlToValidate="txtType" ValidationGroup="DefaultDataUpperDetails"
                                ErrorMessage="Type/Model is required" Display="Dynamic" ForeColor="Red" Text="Required" />
                        </td>
                    </tr>

                    <tr>
                        <td style="background-color: #d1d0d0; font-weight: bold;">Standard Number/Test Method</td>
                        <td>
                            <asp:TextBox ID="txtstandard" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server"
                                ControlToValidate="txtstandard" ValidationGroup="DefaultDataUpperDetails"
                                ErrorMessage="Standard is required" Display="Dynamic" ForeColor="Red" Text="Required" />
                        </td>
                    </tr>



                    <tr>
                        <td style="background-color: #d1d0d0; font-weight: bold;">Room Temperature(°C)</td>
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
                        <td style="background-color: #d1d0d0; font-weight: bold;">Test Sample Receipt Date</td>
                        <td>
                            <asp:TextBox ID="txtTestSampleReceiptDate" runat="server" CssClass="form-control" TextMode="Date" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server"
                                ControlToValidate="txtTestSampleReceiptDate" ValidationGroup="DefaultDataUpperDetails"
                                ErrorMessage="Test Receipt Date is required" Display="Dynamic" ForeColor="Red" Text="Required" />
                        </td>
                    </tr>

                    <tr>
                        <td style="background-color: #d1d0d0; font-weight: bold;">Date of Test Implementation</td>
                        <td>
                            <asp:TextBox ID="txtstartingdate" runat="server" CssClass="form-control" TextMode="Date" />
                            <asp:RequiredFieldValidator ID="rfvStartingDate" runat="server"
                                ControlToValidate="txtstartingdate" ValidationGroup="DefaultDataUpperDetails"
                                ErrorMessage="Test Implementation Date is required" Display="Dynamic" ForeColor="Red" Text="Required" />
                        </td>
                    </tr>

                    <tr>
                        <td style="background-color: #d1d0d0; font-weight: bold;">Test Equipment</td>
                        <td>
                            <asp:TextBox ID="txtTestEquipmentNo" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server"
                                ControlToValidate="txtTestEquipmentNo" ValidationGroup="DefaultDataUpperDetails"
                                ErrorMessage="Test Equipment is required" Display="Dynamic" ForeColor="Red" Text="Required" />
                        </td>
                    </tr>

                    <tr>
                        <td style="background-color: #d1d0d0; font-weight: bold;">Equipment</td>
                        <td colspan="3">
                            <asp:CheckBoxList ID="chkEquipmentList" runat="server" RepeatColumns="1" RepeatDirection="Horizontal">
                            </asp:CheckBoxList>
                        </td>
                    </tr>
                </table>
            </div>

            <br />
            <br />
            <br />

            <%--<div id="FileUploadDiv" runat="server">
                <div class="row">
                    <div class="col-md-6 d-flex align-items-center gap-2">
                        Record File Select :
                        <asp:FileUpload ID="FileUpload1" runat="server" />
                        <asp:Button ID="btnFileUpload" runat="server" Text="Record Upload" CssClass="btn btn-save3" OnClick="btnFileUpload_Click" CausesValidation="true" ValidationGroup="DefaultDataUpperDetails" />
                    </div>
                    <div class="col-md-6 d-flex align-items-center gap-2">
                        Report File Select :
                        <asp:FileUpload ID="FileUpload2" runat="server" />
                        <asp:Button ID="btnReportUpload" runat="server" Text="Report Upload" CssClass="btn btn-save4" CausesValidation="true" ValidationGroup="DefaultDataUpperDetails" />
                    </div>
                </div>
            </div>--%>


            <div id="FileUploadDiv" runat="server">
                <div class="upload-row">
                    <!-- Record Section -->
                    <div class="upload-item">
                        <span>Record File Select :</span>
                        <asp:FileUpload ID="FileUpload1" runat="server" />
                        <asp:Button ID="btnFileUpload" runat="server" Text="Record Upload" CssClass="btn btn-save3" OnClick="btnFileUpload_Click" CausesValidation="true" ValidationGroup="DefaultDataUpperDetails" />
                    </div>

                    <!-- Report Section -->
                    <div class="upload-item">
                        <span>Report File Select :</span>
                        <asp:FileUpload ID="FileUpload2" runat="server" />
                        <asp:Button ID="btnReportUpload" runat="server" Text="Report Upload" CssClass="btn btn-save4" OnClick="btnReportUpload_Click" CausesValidation="true" ValidationGroup="DefaultDataUpperDetails" />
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
