<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSPRO_Certificate.aspx.cs" Inherits="LIMS.LSPRO_Certificate" EnableSessionState="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .form-row-gap { margin-bottom: 12px; }
        .field-label { font-weight: bold; padding-top: 7px; }
        .section-header { background-color: #f5f5f5; padding: 10px; margin-top: 20px; margin-bottom: 15px; border-left: 4px solid #337ab7; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="container-fluid">
        <asp:Label runat="server" ID="lblMessage"></asp:Label>

        <!-- APPLICATION SELECTION -->
        <div class="panel panel-primary" style="margin-top: 22px;">
            <div class="panel-heading">
                <h4 class="panel-title">LSPRO Certificate Generation</h4>
            </div>
            <div class="panel-body">
                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Application Number <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:DropDownList runat="server" ID="ddlApplicationNumber" CssClass="form-control"
                            AutoPostBack="true" OnSelectedIndexChanged="ddlApplicationNumber_SelectedIndexChanged" />
                        <asp:RequiredFieldValidator ID="rfvApp" runat="server" ControlToValidate="ddlApplicationNumber"
                            ValidationGroup="vgMain" InitialValue="0" Display="Dynamic" CssClass="text-danger" ErrorMessage="Required." />
                    </div>
                </div>
            </div>
        </div>

        <!-- MAIN CERTIFICATE DATA -->
        <div class="panel panel-default">
            <div class="panel-heading"><h4 class="panel-title">Certificate Details</h4></div>
            <div class="panel-body">
                
                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Certificate Number <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtCertificateNumber" runat="server" CssClass="form-control" />
                        <asp:RequiredFieldValidator ID="rfvCertNo" runat="server" ControlToValidate="txtCertificateNumber" ValidationGroup="vgMain" Display="Dynamic" CssClass="text-danger" ErrorMessage="Required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Date of Issuance <span class="text-danger">*</span></div>
                    <div class="col-md-4">
                        <asp:TextBox ID="txtDateOfIssuance" runat="server" CssClass="form-control" TextMode="Date" />
                        <asp:RequiredFieldValidator ID="rfvIssuance" runat="server" ControlToValidate="txtDateOfIssuance" ValidationGroup="vgMain" Display="Dynamic" CssClass="text-danger" ErrorMessage="Required." />
                    </div>
                    <div class="col-md-1 field-label text-center">Expiry</div>
                    <div class="col-md-4">
                        <asp:TextBox ID="txtDateOfExpiry" runat="server" CssClass="form-control" TextMode="Date" />
                        <asp:RequiredFieldValidator ID="rfvExpiry" runat="server" ControlToValidate="txtDateOfExpiry" ValidationGroup="vgMain" Display="Dynamic" CssClass="text-danger" ErrorMessage="Required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Company / Client Name <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtCompanyOrClientName" runat="server" CssClass="form-control" />
                        <asp:RequiredFieldValidator ID="rfvCompName" runat="server" ControlToValidate="txtCompanyOrClientName" ValidationGroup="vgMain" Display="Dynamic" CssClass="text-danger" ErrorMessage="Required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Office Address <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtOfficeAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
                        <asp:RequiredFieldValidator ID="rfvOffAddr" runat="server" ControlToValidate="txtOfficeAddress" ValidationGroup="vgMain" Display="Dynamic" CssClass="text-danger" ErrorMessage="Required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Factory Address <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtFactoryAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
                        <asp:RequiredFieldValidator ID="rfvFactAddr" runat="server" ControlToValidate="txtFactoryAddress" ValidationGroup="vgMain" Display="Dynamic" CssClass="text-danger" ErrorMessage="Required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Director <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtDirector" runat="server" CssClass="form-control" />
                        <asp:RequiredFieldValidator ID="rfvDir" runat="server" ControlToValidate="txtDirector" ValidationGroup="vgMain" Display="Dynamic" CssClass="text-danger" ErrorMessage="Required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Product Name <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtProductName" runat="server" CssClass="form-control" />
                        <asp:RequiredFieldValidator ID="rfvProdName" runat="server" ControlToValidate="txtProductName" ValidationGroup="vgMain" Display="Dynamic" CssClass="text-danger" ErrorMessage="Required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Brand <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtProductBrand" runat="server" CssClass="form-control" />
                        <asp:RequiredFieldValidator ID="rfvBrand" runat="server" ControlToValidate="txtProductBrand" ValidationGroup="vgMain" Display="Dynamic" CssClass="text-danger" ErrorMessage="Required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">No. Agreement (MoU No.)</div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtAggrementOrMOUNO" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Minister of Industry Number</div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtMinisterOfIndustryNumber" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Product Cable</div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtProductCable" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Standard Name</div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtStandardName" runat="server" CssClass="form-control" />
                    </div>
                </div>
                
                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Product Description</div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtProductDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Electronically Signed By</div>
                    <div class="col-md-4">
                        <asp:TextBox ID="txtElectronicallySignedBy" runat="server" CssClass="form-control" placeholder="Name" />
                    </div>
                    <div class="col-md-5">
                        <asp:TextBox ID="txtElectronicallyPersonsRole" runat="server" CssClass="form-control" placeholder="Role" />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Digitally Signed By</div>
                    <div class="col-md-4">
                        <asp:TextBox ID="txtDigitallySignedBy" runat="server" CssClass="form-control" placeholder="Name" />
                    </div>
                    <div class="col-md-5">
                        <asp:TextBox ID="txtDigitallyPersonsRole" runat="server" CssClass="form-control" placeholder="Role" />
                    </div>
                </div>
            </div>
        </div>

        <!-- APPENDIX 1 DATA -->
        <div class="panel panel-default">
            <div class="panel-heading"><h4 class="panel-title">Appendix 1 (Certificate Product Grouping Table)</h4></div>
            <div class="panel-body">
                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">CPG Table No</div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtCPGTableNo" runat="server" CssClass="form-control" />
                    </div>
                </div>
                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Product Standard</div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtProductStandard" runat="server" CssClass="form-control" TextMode="MultiLine" />
                    </div>
                </div>
                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Cable Type & Rated Voltage</div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtCableTypeRatedVoltage" runat="server" CssClass="form-control" />
                    </div>
                </div>
                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Size (Number of Cores & Cross-Section Area)</div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtSizeNumberCores" runat="server" CssClass="form-control" />
                    </div>
                </div>
                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Test Result Report No.</div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtTestResultReportNo" runat="server" CssClass="form-control" />
                    </div>
                </div>
            </div>
        </div>

        <asp:ValidationSummary ID="vsMain" runat="server" ValidationGroup="vgMain" CssClass="alert alert-danger" HeaderText="Please correct the following:" DisplayMode="BulletList" />

        <!-- ACTIONS -->
        <div class="text-end mt-4" style="margin-bottom: 30px;">
            <asp:Button ID="btnSave" runat="server" Text="Save Data" CssClass="btn btn-primary" OnClick="btnSave_Click" ValidationGroup="vgMain" />
            <asp:Button ID="btnGenerate" runat="server" Text="Generate Word & PDF" CssClass="btn btn-success" OnClick="btnGenerate_Click" ValidationGroup="vgMain" />
            <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="btn btn-info" OnClick="btnPrint_Click" CausesValidation="false" />
            <asp:Button ID="btnWordFileDownload" runat="server" Text="Word file Download" CssClass="btn btn-info" OnClick="btnWordFileDownload_Click" CausesValidation="false" />
            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-default" OnClick="btnClear_Click" CausesValidation="false" />
        </div>

        <!-- UPLOAD & CONVERT SECTION (New Feature) -->
        <div class="panel panel-info">
            <div class="panel-heading">
                <h4 class="panel-title">Upload Signed Word & Generate Final PDF</h4>
            </div>
            <div class="panel-body">
                <p>If you manually edit or sign the generated Word document, upload it here to convert it back to a final PDF.</p>
                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Select Word File (.docx)</div>
                    <div class="col-md-9">
                        <asp:FileUpload ID="fuWordDoc" runat="server" CssClass="form-control" />
                    </div>
                </div>
                <div class="row form-row-gap">
                    <div class="col-md-9 col-md-offset-3">
                        <asp:Button ID="btnUploadAndConvert" runat="server" Text="Upload & Convert to PDF" CssClass="btn btn-warning" OnClick="btnUploadAndConvert_Click" CausesValidation="false" />
                    </div>
                </div>
            </div>
        </div>

    </div>
</asp:Content>
