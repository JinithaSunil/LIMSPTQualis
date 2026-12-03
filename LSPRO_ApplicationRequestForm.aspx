<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSPRO_ApplicationRequestForm.aspx.cs" Inherits="LIMS.LSPRO_ApplicationRequestForm" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="container-fluid">
        <div class="panel panel-primary">
            <div class="panel-heading">
                <h4>Application Request Form </h4>
            </div><asp:HiddenField ID="hdInquiryId" runat="server" /><asp:HiddenField ID="hdCustomerMasterID" runat="server" />

        <asp:Label ID="lblInquiryID" runat="server" Font-Bold="true" Visible="False"/>
            <div class="panel-body">
                <asp:HiddenField ID="hfRequestID" runat="server" Value="0" Visible="False" />

                <div class="row">
                    <div class="panel panel-default">
                        <div class="panel-heading"><h4 class="panel-title">Applicant (Certificate Owner)</h4></div>
                        <div class="panel-body">
                            <div class="col-md-6 mb-3">
                                <label>Company Name <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtAppCompany" runat="server" CssClass="form-control" MaxLength="300" />
                                <asp:RequiredFieldValidator ID="rfvAppCompany" runat="server" ControlToValidate="txtAppCompany"
                                    ErrorMessage="Company name is required" CssClass="text-danger" Display="Dynamic" ValidationGroup="LSPRO" />
                            </div>
                            <div class="col-md-6 mb-3">
                                <label>Correspondent (PIC) <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtAppPIC" runat="server" CssClass="form-control" MaxLength="200" />
                                <asp:RequiredFieldValidator ID="rfvAppPIC" runat="server" ControlToValidate="txtAppPIC"
                                    ErrorMessage="PIC is required" CssClass="text-danger" Display="Dynamic" ValidationGroup="LSPRO" />
                            </div>
                            <div class="col-md-12 mb-3">
                                <label>Address <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtAppAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="500" />
                                <asp:RequiredFieldValidator ID="rfvAppAddress" runat="server" ControlToValidate="txtAppAddress"
                                    ErrorMessage="Address is required" CssClass="text-danger" Display="Dynamic" ValidationGroup="LSPRO" />
                            </div>
                            <div class="col-md-4 mb-3">
                                <label>Position</label>
                                <asp:TextBox ID="txtAppPosition" runat="server" CssClass="form-control" MaxLength="200" />
                            </div>
                            <div class="col-md-4 mb-3">
                                <label>Telephone <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtAppTelephone" runat="server" CssClass="form-control" MaxLength="50" />
                                <asp:RequiredFieldValidator ID="rfvAppTel" runat="server" ControlToValidate="txtAppTelephone"
                                    ErrorMessage="Telephone is required" CssClass="text-danger" Display="Dynamic" ValidationGroup="LSPRO" />
                            </div>
                            <div class="col-md-4 mb-3">
                                <label>Fax</label>
                                <asp:TextBox ID="txtAppFax" runat="server" CssClass="form-control" MaxLength="50" />
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Producer -->
                <div class="row">
                    <div class="panel panel-default">
                        <div class="panel-heading"><h4 class="panel-title">Producer</h4></div>
                        <div class="panel-body">
                            <div class="col-md-6 mb-3">
                                <label>Company Name</label>
                                <asp:TextBox ID="txtProdCompany" runat="server" CssClass="form-control" MaxLength="300" />
                            </div>
                            <div class="col-md-6 mb-3">
                                <label>Correspondent (PIC)</label>
                                <asp:TextBox ID="txtProdPIC" runat="server" CssClass="form-control" MaxLength="200" />
                            </div>
                            <div class="col-md-12 mb-3">
                                <label>Address</label>
                                <asp:TextBox ID="txtProdAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="500" />
                            </div>
                            <div class="col-md-6 mb-3">
                                <label>Telephone</label>
                                <asp:TextBox ID="txtProdTelephone" runat="server" CssClass="form-control" MaxLength="50" />
                            </div>
                            <div class="col-md-6 mb-3">
                                <label>Email</label>
                                <asp:TextBox ID="txtProdEmail" runat="server" CssClass="form-control" MaxLength="100" />
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Factory -->
                <div class="row">
                    <div class="panel panel-default">
                        <div class="panel-heading">
                            <h4 class="panel-title">Factory <small>(fill in if different from the manufacturer / subcontracted)</small></h4>
                        </div>
                        <div class="panel-body">
                            <div class="col-md-6 mb-3">
                                <label>Company Name</label>
                                <asp:TextBox ID="txtFactCompany" runat="server" CssClass="form-control" MaxLength="300" />
                            </div>
                            <div class="col-md-6 mb-3">
                                <label>Correspondent (PIC)</label>
                                <asp:TextBox ID="txtFactPIC" runat="server" CssClass="form-control" MaxLength="200" />
                            </div>
                            <div class="col-md-12 mb-3">
                                <label>Address</label>
                                <asp:TextBox ID="txtFactAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="500" />
                            </div>
                            <div class="col-md-6 mb-3">
                                <label>Telephone</label>
                                <asp:TextBox ID="txtFactTelephone" runat="server" CssClass="form-control" MaxLength="50" />
                            </div>
                            <div class="col-md-6 mb-3">
                                <label>Email</label>
                                <asp:TextBox ID="txtFactEmail" runat="server" CssClass="form-control" MaxLength="100" />
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Product -->
                <div class="row">
                    <div class="panel panel-default">
                        <div class="panel-heading"><h4 class="panel-title">Product</h4></div>
                        <div class="panel-body">
                            <div class="col-md-4 mb-3">
                                <label>Product Name <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtProductName" runat="server" CssClass="form-control" MaxLength="300" />
                                <asp:RequiredFieldValidator ID="rfvProduct" runat="server" ControlToValidate="txtProductName"
                                    ErrorMessage="Product name is required" CssClass="text-danger" Display="Dynamic" ValidationGroup="LSPRO" />
                            </div>
                            <div class="col-md-2 mb-3">
                                <label>Type</label>
                                <asp:TextBox ID="txtProductType" runat="server" CssClass="form-control" MaxLength="200" />
                            </div>
                            <div class="col-md-2 mb-3">
                                <label>Brand</label>
                                <asp:TextBox ID="txtBrand" runat="server" CssClass="form-control" MaxLength="200" />
                            </div>
                            <div class="col-md-2 mb-3">
                                <label>SNI Number</label>
                                <asp:TextBox ID="txtSNINumber" runat="server" CssClass="form-control" MaxLength="100" />
                            </div>
                            <div class="col-md-2 mb-3">
                                <label>Size</label>
                                <asp:TextBox ID="txtSize" runat="server" CssClass="form-control" MaxLength="100" />
                            </div>
                                                  
                                                        <div class="col-md-2 mb-3">
                                <label>Request No</label>
                                <asp:TextBox ID="txtrequestNo" runat="server" CssClass="form-control" Visible="false"/>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Terms and declaration -->
                <div class="row">
                    <div class="panel panel-default">
                        <div class="panel-heading">
                            <h4 class="panel-title">Terms and Conditions for SNI Certification Applications with LSPro Qualis</h4>
                        </div>
                        <div class="panel-body">
                            <div style="height: 180px; overflow-y: auto; border: 1px solid #ddd; padding: 15px; margin-bottom: 15px;">
                                <p><b>1. LSPro Qualis is obliged to:</b> determine the field audit schedule and surveillance agenda; do the field audit after all documents and requirements are fulfilled; do surveillance according to regulations or schemes; notify the Client of changes to the scheme and requirements; issue the certificate when all requirements are met; notify the regulator of issuance, suspension and revocation; inform the Client if the laboratory is subcontracted; keep all Client documents confidential; provide a copy of the Audit Report and Test Result Report.</p>
                                <p><b>2. LSPro Qualis has the right to:</b> suspend the field audit and sampling or the certification process if requirements are not met; do surveillance audits; investigate complaints about use of the Product Certificate; retest twice if the product fails (maximum 6 months for repairs).</p>
                                <p><b>3. The client is obliged to:</b> prepare all documents as required; pay certification costs per agreement; confirm willingness to undergo field audits, sampling and surveillance; do corrective action when audits find non-conformity to the SNI; send samples to the appointed laboratory; be responsible for IPR of the product; inform of changes to materials, design or machines and of subcontracted production; approve all audit and sampling documents with signature and company stamp.</p>
                                <p><b>4. The client has the right to:</b> get the Product Certificate and sub-license for the conformity mark; put the conformity mark on the product as regulated; get information on changes to certification requirements; obtain a copy of the audit report and test result report.</p>
                            </div>
                            <asp:CheckBox ID="chkAgree" runat="server" Text=" We declare that we will follow these rules and requirements." />
                            <br /><br />
                            <div class="col-md-4 mb-3">
                                <label>Place</label>
                                <asp:TextBox ID="txtSignPlace" runat="server" CssClass="form-control" MaxLength="200" />
                            </div>
                            <div class="col-md-4 mb-3">
                                <label>Date</label>
                                <asp:TextBox ID="txtSignDate" runat="server" CssClass="form-control" TextMode="Date" />
                            </div>
                            <div class="col-md-4 mb-3">
                                <label>Name</label>
                                <asp:TextBox ID="txtSignName" runat="server" CssClass="form-control" MaxLength="200" />
                            </div>
                        </div>
                    </div>
                </div>

    <div class="row">
    <div class="col-md-12 text-right" style="margin-bottom: 15px;">
        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary"
            ValidationGroup="LSPRO" OnClick="btnSave_Click" />
    </div>
</div>

<div class="row">
    <div class="panel panel-default">
        <div class="panel-heading">
            <h4 class="panel-title">Application Request Form (Word / PDF)</h4>
        </div>
        <div class="panel-body">
            <div class="col-md-3">
                <label>1. Download the filled form</label><br />
                <asp:Button ID="btnDownloadWord" runat="server" Text="Download Word"
                    CssClass="btn btn-warning" OnClick="btnDownloadWord_Click" />
            </div>
            <div class="col-md-5">
                <label>2. Upload the edited Word file</label><br />
                <asp:FileUpload ID="fuRequestWord" runat="server" accept=".docx" />
            </div>
            <div class="col-md-4">
                <label>&nbsp;</label><br />
                <asp:Button ID="btnUploadRequest" runat="server" Text="Upload"
                    CssClass="btn btn-primary" OnClick="btnUploadRequest_Click" />
                <asp:HyperLink ID="hlRequestPdf" runat="server" Target="_blank" Visible="false"
                    Text="Open PDF" CssClass="btn btn-success" />
            </div>
        </div>
    </div>
</div>

    </div>
            </div></div>
</asp:Content>