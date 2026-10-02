<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="InspectionReport.aspx.cs" Inherits="LIMS.InspectionReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .form-control {
            width: 100%;
        }

        .required-field::after {
            content: "*";
            color: red;
            margin-left: 4px;
        }

        .section-title {
            border-bottom: 2px solid #b34788;
            color: #555;
            padding-bottom: 6px;
            margin-bottom: 15px;
        }

        .record-table th, .record-table td {
            vertical-align: middle;
        }

        .dynamic-row {
            border: 1px solid #e0e0e0;
            border-radius: 4px;
            padding: 12px;
            margin-bottom: 12px;
        }

        .legend-box {
            border: 1px solid #ddd;
            background: #fafafa;
            padding: 12px 15px;
            margin-bottom: 15px;
            font-size: 13px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="row clearfix">
        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
            <div class="card">
                <hr class="violet">
                <div class="header">
                    <h2>INSPECTION REPORT</h2>
                </div>
                <div class="body">

                    <h4 class="section-title">Applicant Data</h4>
                    <div class="row clearfix">
                        <div class="col-sm-3">
                            <div class="form-group">
                                <div class="form-line">
                                    <label>Work Order No.:</label>
                                    <asp:TextBox ID="txtWorkOrderNo" runat="server" CssClass="form-control" />
                                </div>
                            </div>
                        </div>
                        <div class="col-sm-3">
                            <div class="form-group">
                                <div class="form-line">
                                    <label>Test Report No.:</label>
                                    <asp:TextBox ID="txtReportNo" runat="server" CssClass="form-control" />
                                </div>
                            </div>
                        </div>
                        <div class="col-sm-3">
                            <div class="form-group">
                                <div class="form-line">
                                    <label class="required-field">Company Name:</label>
                                    <asp:TextBox ID="txtCompanyName" runat="server" CssClass="form-control" />
                                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCompanyName" Display="Dynamic"
                                        ErrorMessage="Please enter Company Name" CssClass="error-message" ValidationGroup="vgSLI" />
                                </div>
                            </div>
                        </div>
                        <div class="col-sm-3">
                            <div class="form-group">
                                <div class="form-line">
                                    <label>Letter No.:</label>
                                    <asp:TextBox ID="txtLetterNo" runat="server" CssClass="form-control" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row clearfix">
                        <div class="col-sm-12">
                            <div class="form-group">
                                <div class="form-line">
                                    <label>Company's Address:</label>
                                    <asp:TextBox ID="txtCompanyAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <h4 class="section-title" style="margin-top: 20px;">Test Object</h4>
                    <div class="row clearfix">
                        <div class="col-sm-3">
                            <div class="form-group">
                                <div class="form-line">
                                    <label>Product Name:</label>
                                    <asp:TextBox ID="txtProductName" runat="server" CssClass="form-control" />
                                </div>
                            </div>
                        </div>
                        <div class="col-sm-3">
                            <div class="form-group">
                                <div class="form-line">
                                    <label>Product Brand:</label>
                                    <asp:TextBox ID="txtProductBrand" runat="server" CssClass="form-control" />
                                </div>
                            </div>
                        </div>
                        <div class="col-sm-3">
                            <div class="form-group">
                                <div class="form-line">
                                    <label>Product Type / Kind:</label>
                                    <asp:TextBox ID="txtProductType" runat="server" CssClass="form-control" />
                                </div>
                            </div>
                        </div>
                        <div class="col-sm-3">
                            <div class="form-group">
                                <div class="form-line">
                                    <label>Product Specifications:</label>
                                    <asp:TextBox ID="txtProductSpecification" runat="server" CssClass="form-control" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <h4 class="section-title" style="margin-top: 20px;">Inspected Area</h4>
                    <div class="row clearfix">
                        <div class="col-sm-3">
                            <div class="form-group">
                                <div class="form-line">
                                    <label>Inspected Location:</label>
                                    <asp:TextBox ID="txtInspectedLocation" runat="server" CssClass="form-control" />
                                </div>
                            </div>
                        </div>
                        <div class="col-sm-3">
                            <div class="form-group">
                                <div class="form-line">
                                    <label>Road Type / Classification:</label>
                                    <asp:TextBox ID="txtRoadClassification" runat="server" CssClass="form-control" />
                                </div>
                            </div>
                        </div>
                        <div class="col-sm-3">
                            <div class="form-group">
                                <div class="form-line">
                                    <label>Total Area Inspected:</label>
                                    <asp:TextBox ID="txtTotalAreaInspected" runat="server" CssClass="form-control" placeholder="Zone" />
                                </div>
                            </div>
                        </div>
                        <div class="col-sm-3">
                            <div class="form-group">
                                <div class="form-line">
                                    <label>Number of Points Inspected:</label>
                                    <asp:TextBox ID="txtNumberOfPointsInspected" runat="server" CssClass="form-control" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row clearfix">
                        <div class="col-sm-3">
                            <div class="form-group">
                                <div class="form-line">
                                    <label>Inspection Date:</label>
                                    <asp:TextBox ID="txtInspectionDate" runat="server" CssClass="form-control" TextMode="Date" />
                                </div>
                            </div>
                        </div>
                        <div class="col-sm-3">
                            <div class="form-group">
                                <div class="form-line">
                                    <label>Inspected By:</label>
                                    <asp:TextBox ID="txtInspectedBy" runat="server" CssClass="form-control" />
                                </div>
                            </div>
                        </div>
                        <div class="col-sm-6">
                            <div class="form-group">
                                <div class="form-line">
                                    <label>Document / Standard Inspection Number Used:</label>
                                    <asp:TextBox ID="txtStandardDocument" runat="server" CssClass="form-control" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row clearfix">
                        <div class="col-sm-12">
                            <div class="form-group">
                                <div class="form-line">
                                    <label>Notes:</label>
                                    <asp:TextBox ID="txtNotes" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <h4 class="section-title" style="margin-top: 20px;">1. Inspection Tools Used</h4>
                    <div class="row clearfix">
                        <div class="col-sm-12">
                            <div id="toolsContainer"></div>
                            <button type="button" class="btn btn-default" onclick="addToolRow()">+ Add Tool</button>
                            <input type="hidden" id="hidToolRowCount" name="hidToolRowCount" value="0" />
                        </div>
                    </div>

                    <h4 class="section-title" style="margin-top: 20px;">2. Pictures</h4>
                    <div class="row clearfix">
                        <div class="col-sm-12">
                            <div id="picturesContainer"></div>
                            <button type="button" class="btn btn-default" onclick="addPictureRow()">+ Add Picture</button>
                            <input type="hidden" id="hidPictureRowCount" name="hidPictureRowCount" value="0" />
                        </div>
                    </div>

                    <h4 class="section-title" style="margin-top: 20px;">3. Conclusion</h4>
                    <div class="row clearfix">
                        <div class="col-sm-12">
                            <table class="table table-bordered record-table">
                                <thead>
                                    <tr>
                                        <th style="width: 10%">Clause</th>
                                        <th>Inspection Description</th>
                                        <th>Standard / Inspection Method</th>
                                        <th style="width: 12%">Result</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr>
                                        <td>
                                            <asp:TextBox ID="txtConclusion1Clause" runat="server" CssClass="form-control" /></td>
                                        <td>
                                            <asp:TextBox ID="txtConclusion1Description" runat="server" CssClass="form-control" /></td>
                                        <td>
                                            <asp:TextBox ID="txtConclusion1Standard" runat="server" CssClass="form-control" /></td>
                                        <td>
                                            <asp:DropDownList ID="ddlConclusion1Result" runat="server" CssClass="form-control">
                                                <asp:ListItem Text="" Value="" />
                                                <asp:ListItem Text="L (Pass)" Value="L" />
                                                <asp:ListItem Text="TL (Fail)" Value="TL" />
                                                <asp:ListItem Text="TB (N/A)" Value="TB" />
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:TextBox ID="txtConclusion2Clause" runat="server" CssClass="form-control" /></td>
                                        <td>
                                            <asp:TextBox ID="txtConclusion2Description" runat="server" CssClass="form-control" /></td>
                                        <td>
                                            <asp:TextBox ID="txtConclusion2Standard" runat="server" CssClass="form-control" /></td>
                                        <td>
                                            <asp:DropDownList ID="ddlConclusion2Result" runat="server" CssClass="form-control">
                                                <asp:ListItem Text="" Value="" />
                                                <asp:ListItem Text="L (Pass)" Value="L" />
                                                <asp:ListItem Text="TL (Fail)" Value="TL" />
                                                <asp:ListItem Text="TB (N/A)" Value="TB" />
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:TextBox ID="txtConclusion3Clause" runat="server" CssClass="form-control" /></td>
                                        <td>
                                            <asp:TextBox ID="txtConclusion3Description" runat="server" CssClass="form-control" /></td>
                                        <td>
                                            <asp:TextBox ID="txtConclusion3Standard" runat="server" CssClass="form-control" /></td>
                                        <td>
                                            <asp:DropDownList ID="ddlConclusion3Result" runat="server" CssClass="form-control">
                                                <asp:ListItem Text="" Value="" />
                                                <asp:ListItem Text="L (Pass)" Value="L" />
                                                <asp:ListItem Text="TL (Fail)" Value="TL" />
                                                <asp:ListItem Text="TB (N/A)" Value="TB" />
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                            <div class="legend-box">
                                <strong>*Inspection result decision:</strong><br />
                                - Inspection results are in accordance with requirements : Pass (L)<br />
                                - Inspection results do not comply with requirements : Failed (TL)<br />
                                - Inspection results are not valid : Not Applicable (TB)
                           
                            </div>
                        </div>
                    </div>

                    <h4 class="section-title" style="margin-top: 20px;">4. Inspection Results</h4>

                    <label>a. Description of the Area Being Measured:</label>
                    <div class="row clearfix">
                        <div class="col-sm-12">
                            <div id="areaContainer"></div>
                            <button type="button" class="btn btn-default" onclick="addAreaRow()">+ Add Row</button>
                            <input type="hidden" id="hidAreaRowCount" name="hidAreaRowCount" value="0" />
                        </div>
                    </div>

                    <label style="margin-top: 15px; display: block;">b. Measurement Layout:</label>
                    <div class="row clearfix">
                        <div class="col-sm-12">
                            <div id="layoutContainer"></div>
                            <button type="button" class="btn btn-default" onclick="addLayoutRow()">+ Add Layout Image</button>
                            <input type="hidden" id="hidLayoutRowCount" name="hidLayoutRowCount" value="0" />
                        </div>
                    </div>

                    <label style="margin-top: 15px; display: block;">c. Measurement Results:</label>
                    <div class="row clearfix">
                        <div class="col-sm-12">
                            <div class="row clearfix" style="font-weight: bold; margin-bottom: 6px;">
                                <div class="col-sm-2">Point Measurement</div>
                                <div class="col-sm-3">Strong Lighting (Illuminance) lux</div>
                                <div class="col-sm-3">Luminance (cd/m2)</div>
                                <div class="col-sm-2">Notes</div>
                            </div>
                            <div id="measurementsContainer"></div>
                            <button type="button" class="btn btn-default" onclick="addMeasurementRow()">+ Add Point</button>
                            <input type="hidden" id="hidMeasurementRowCount" name="hidMeasurementRowCount" value="0" />
                        </div>
                    </div>

                    <label style="margin-top: 15px; display: block;">d. Summary of Results:</label>
                    <div class="row clearfix">
                        <div class="col-sm-12">
                            <table class="table table-bordered record-table">
                                <thead>
                                    <tr>
                                        <th>Measurement Point</th>
                                        <th>Average</th>
                                        <th>Minimum</th>
                                        <th>Maximum</th>
                                        <th>Standard Average</th>
                                        <th>Conclusion</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr>
                                        <td>Strong Lighting (Illuminance) lux</td>
                                        <td>
                                            <input type="text" id="summaryAverageIlluminance" name="SummaryAverageIlluminance" class="form-control" readonly /></td>
                                        <td>
                                            <input type="text" id="summaryMinimumIlluminance" name="SummaryMinimumIlluminance" class="form-control" readonly /></td>
                                        <td>
                                            <input type="text" id="summaryMaximumIlluminance" name="SummaryMaximumIlluminance" class="form-control" readonly /></td>
                                        <td>
                                            <input type="text" name="SummaryStandardAverageIlluminance" class="form-control" /></td>
                                        <td>
                                            <input type="text" name="SummaryConclusionIlluminance" class="form-control" /></td>
                                    </tr>
                                    <tr>
                                        <td>Luminance (cd/m2)</td>
                                        <td>
                                            <input type="text" id="summaryAverageLuminance" name="SummaryAverageLuminance" class="form-control" readonly /></td>
                                        <td>
                                            <input type="text" id="summaryMinimumLuminance" name="SummaryMinimumLuminance" class="form-control" readonly /></td>
                                        <td>
                                            <input type="text" id="summaryMaximumLuminance" name="SummaryMaximumLuminance" class="form-control" readonly /></td>
                                        <td>
                                            <input type="text" name="SummaryStandardAverageLuminance" class="form-control" /></td>
                                        <td>
                                            <input type="text" name="SummaryConclusionLuminance" class="form-control" /></td>
                                    </tr>
                                </tbody>
                            </table>
                            <div class="form-group">
                                <div class="form-line">
                                    <label>Notes:</label>
                                    <asp:TextBox ID="txtMeasurementResultNotes" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <h4 class="section-title" style="margin-top: 20px;">5. Appendix</h4>
                    <div class="row clearfix">
                        <div class="col-sm-12">
                            <div id="appendixContainer"></div>
                            <button type="button" class="btn btn-default" onclick="addAppendixRow()">+ Add Appendix Item</button>
                            <input type="hidden" id="hidAppendixRowCount" name="hidAppendixRowCount" value="0" />
                        </div>
                    </div>

                    <h4 class="section-title" style="margin-top: 20px;">Overall Conclusion</h4>
                    <div class="row clearfix">
                        <div class="col-sm-4">
                            <div class="form-group">
                                <div class="form-line">
                                    <label class="required-field">Based on the evaluation, the results are:</label>
                                    <asp:DropDownList ID="ddlConclusionResult" runat="server" CssClass="form-control">
                                        <asp:ListItem Text="" Value="" />
                                        <asp:ListItem Text="MEET" Value="MEET" />
                                        <asp:ListItem Text="DO NOT MEET" Value="DO NOT MEET" />
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlConclusionResult" Display="Dynamic"
                                        ErrorMessage="Please select a conclusion result" CssClass="error-message" ValidationGroup="vgSLI" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="row clearfix" style="margin-top: 20px;">
                        <div class="col-sm-2">
                            <div class="form-group">
                                <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="btn btn-primary" OnClick="btnSubmit_Click" ValidationGroup="vgSLI" />
                            </div>
                        </div>
                        <div class="col-sm-2">
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-warning" OnClick="btnClear_Click" CausesValidation="false" />
                        </div>
                    </div>

                    <asp:Label ID="lblMessage" runat="server" ForeColor="Green" Font-Bold="true"></asp:Label>

                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        function removeDynamicRow(rowId) {
            var row = document.getElementById(rowId);
            if (row) row.parentNode.removeChild(row);
        }

        var toolRowCount = 0;
        function addToolRow(value) {
            var idx = toolRowCount++;
            document.getElementById('hidToolRowCount').value = toolRowCount;
            var div = document.createElement('div');
            div.className = 'row clearfix';
            div.id = 'toolRow_' + idx;
            div.style.marginBottom = '8px';
            div.innerHTML =
                '<div class="col-sm-10"><input type="text" name="ToolName_' + idx + '" class="form-control" value="' + (value ? value : '') + '" /></div>' +
                '<div class="col-sm-2"><button type="button" class="btn btn-danger btn-sm" onclick="removeDynamicRow(\'toolRow_' + idx + '\')">Remove</button></div>';
            document.getElementById('toolsContainer').appendChild(div);
        }

        var pictureRowCount = 0;
        function addPictureRow() {
            var idx = pictureRowCount++;
            document.getElementById('hidPictureRowCount').value = pictureRowCount;
            var div = document.createElement('div');
            div.className = 'row clearfix dynamic-row';
            div.id = 'pictureRow_' + idx;
            div.innerHTML =
                '<div class="col-sm-3"><label>Label:</label><input type="text" name="PictureLabel_' + idx + '" class="form-control" placeholder="e.g. Figure 1" /></div>' +
                '<div class="col-sm-4"><label>Caption:</label><input type="text" name="PictureCaption_' + idx + '" class="form-control" placeholder="e.g. Field Briefing" /></div>' +
                '<div class="col-sm-4"><label>Image:</label><input type="file" name="PictureFile_' + idx + '" class="form-control" /></div>' +
                '<div class="col-sm-1"><label>&nbsp;</label><button type="button" class="btn btn-danger btn-sm" style="display:block;" onclick="removeDynamicRow(\'pictureRow_' + idx + '\')">Remove</button></div>';
            document.getElementById('picturesContainer').appendChild(div);
        }

        var areaRowCount = 0;
        function addAreaRow(label, value) {
            var idx = areaRowCount++;
            document.getElementById('hidAreaRowCount').value = areaRowCount;
            var div = document.createElement('div');
            div.className = 'row clearfix';
            div.id = 'areaRow_' + idx;
            div.style.marginBottom = '8px';
            div.innerHTML =
                '<div class="col-sm-5"><input type="text" name="AreaLabel_' + idx + '" class="form-control" placeholder="e.g. Pole height" value="' + (label ? label : '') + '" /></div>' +
                '<div class="col-sm-5"><input type="text" name="AreaValue_' + idx + '" class="form-control" placeholder="e.g. 13 meters" value="' + (value ? value : '') + '" /></div>' +
                '<div class="col-sm-2"><button type="button" class="btn btn-danger btn-sm" onclick="removeDynamicRow(\'areaRow_' + idx + '\')">Remove</button></div>';
            document.getElementById('areaContainer').appendChild(div);
        }

        var layoutRowCount = 0;
        function addLayoutRow() {
            var idx = layoutRowCount++;
            document.getElementById('hidLayoutRowCount').value = layoutRowCount;
            var div = document.createElement('div');
            div.className = 'row clearfix dynamic-row';
            div.id = 'layoutRow_' + idx;
            div.innerHTML =
                '<div class="col-sm-5"><label>Caption:</label><input type="text" name="LayoutCaption_' + idx + '" class="form-control" placeholder="e.g. Measurement Layout" /></div>' +
                '<div class="col-sm-5"><label>Image:</label><input type="file" name="LayoutFile_' + idx + '" class="form-control" /></div>' +
                '<div class="col-sm-2"><label>&nbsp;</label><button type="button" class="btn btn-danger btn-sm" style="display:block;" onclick="removeDynamicRow(\'layoutRow_' + idx + '\')">Remove</button></div>';
            document.getElementById('layoutContainer').appendChild(div);
        }

        var measurementRowCount = 0;
        function addMeasurementRow() {
            var idx = measurementRowCount++;
            document.getElementById('hidMeasurementRowCount').value = measurementRowCount;
            var div = document.createElement('div');
            div.className = 'row clearfix';
            div.id = 'measurementRow_' + idx;
            div.style.marginBottom = '8px';
            div.innerHTML =
                '<div class="col-sm-2"><input type="text" name="PointNo_' + idx + '" class="form-control point-no-input" readonly /></div>' +
                '<div class="col-sm-3"><input type="text" name="Illuminance_' + idx + '" class="form-control" placeholder="Illuminance" /></div>' +
                '<div class="col-sm-3"><input type="text" name="Luminance_' + idx + '" class="form-control" placeholder="Luminance" /></div>' +
                '<div class="col-sm-2"><input type="text" name="MeasurementNotes_' + idx + '" class="form-control" placeholder="Notes" /></div>' +
                '<div class="col-sm-2"><button type="button" class="btn btn-danger btn-sm" onclick="removeMeasurementRow(\'measurementRow_' + idx + '\')">Remove</button></div>';
            document.getElementById('measurementsContainer').appendChild(div);
            renumberMeasurementRows();
        }

        function removeMeasurementRow(rowId) {
            removeDynamicRow(rowId);
            renumberMeasurementRows();
            recalcMeasurementSummary();
        }

        function renumberMeasurementRows() {
            var rows = document.getElementById('measurementsContainer').children;
            for (var i = 0; i < rows.length; i++) {
                var pointInput = rows[i].querySelector('.point-no-input');
                if (pointInput) pointInput.value = (i + 1);
            }
        }

        function recalcMeasurementSummary() {
            var illuminanceValues = [];
            var luminanceValues = [];
            var rows = document.getElementById('measurementsContainer').children;
            for (var i = 0; i < rows.length; i++) {
                var illInput = rows[i].querySelector('input[name^="Illuminance_"]');
                var lumInput = rows[i].querySelector('input[name^="Luminance_"]');
                if (illInput) {
                    var v = parseFloat(illInput.value);
                    if (!isNaN(v)) illuminanceValues.push(v);
                }
                if (lumInput) {
                    var v2 = parseFloat(lumInput.value);
                    if (!isNaN(v2)) luminanceValues.push(v2);
                }
            }
            updateSummaryFields('Illuminance', illuminanceValues);
            updateSummaryFields('Luminance', luminanceValues);
        }

        function updateSummaryFields(prefix, values) {
            var avgEl = document.getElementById('summaryAverage' + prefix);
            var minEl = document.getElementById('summaryMinimum' + prefix);
            var maxEl = document.getElementById('summaryMaximum' + prefix);
            if (values.length === 0) {
                avgEl.value = '';
                minEl.value = '';
                maxEl.value = '';
                return;
            }
            var sum = 0, min = values[0], max = values[0];
            for (var i = 0; i < values.length; i++) {
                sum += values[i];
                if (values[i] < min) min = values[i];
                if (values[i] > max) max = values[i];
            }
            avgEl.value = (sum / values.length).toFixed(2);
            minEl.value = min.toFixed(2);
            maxEl.value = max.toFixed(2);
        }

        var appendixRowCount = 0;
        function addAppendixRow() {
            var idx = appendixRowCount++;
            document.getElementById('hidAppendixRowCount').value = appendixRowCount;
            var div = document.createElement('div');
            div.className = 'row clearfix dynamic-row';
            div.id = 'appendixRow_' + idx;
            div.innerHTML =
                '<div class="col-sm-5"><label>Title:</label><input type="text" name="AppendixTitle_' + idx + '" class="form-control" placeholder="e.g. Lux Meter Calibration Certificate" /></div>' +
                '<div class="col-sm-5"><label>Image:</label><input type="file" name="AppendixFile_' + idx + '" class="form-control" /></div>' +
                '<div class="col-sm-2"><label>&nbsp;</label><button type="button" class="btn btn-danger btn-sm" style="display:block;" onclick="removeDynamicRow(\'appendixRow_' + idx + '\')">Remove</button></div>';
            document.getElementById('appendixContainer').appendChild(div);
        }

        document.addEventListener('DOMContentLoaded', function () {
            addToolRow(); addToolRow(); addToolRow();
            addPictureRow();
            addAreaRow('Pole height', '');
            addAreaRow('Distance between poles', '');
            addAreaRow('Road width', '');
            addLayoutRow();
            addAppendixRow();
            addMeasurementRow();
            document.getElementById('measurementsContainer').addEventListener('input', function (e) {
                if (e.target && e.target.name && (e.target.name.indexOf('Illuminance_') === 0 || e.target.name.indexOf('Luminance_') === 0)) {
                    recalcMeasurementSummary();
                }
            });
        });
    </script>
</asp:Content>
