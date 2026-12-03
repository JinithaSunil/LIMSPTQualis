<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSPRO_SamplingReport.aspx.cs" Inherits="LIMS.LSPRO_SamplingReport" EnableSessionState="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .form-row-gap { margin-bottom: 12px; }
        .field-label { font-weight: bold; padding-top: 7px; }
        .report-section { margin-top: 22px; }
        .report-table { width: 100%; border-collapse: collapse; }
        .report-table td { border: 1px solid #000; padding: 4px 6px; vertical-align: top; }
        .report-table td:first-child { width: 35%; font-weight: bold; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="container-fluid">

        <asp:Label runat="server" ID="lblMessage"></asp:Label>

        <!-- ================= SAMPLING REPORT HEADER ================= -->
        <div class="panel panel-primary" style="margin-top: 22px;">
            <div class="panel-heading">
                <h4 class="panel-title">Sampling Report - LSPRO</h4>
            </div>
            <div class="panel-body">

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Application Number <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:DropDownList runat="server" ID="ddlApplicationNumber" CssClass="form-control"
                            AutoPostBack="true" OnSelectedIndexChanged="ddlApplicationNumber_SelectedIndexChanged" />
                        <asp:RequiredFieldValidator ID="rfvApplicationNumber" runat="server"
                            ControlToValidate="ddlApplicationNumber" ValidationGroup="vgMain"
                            InitialValue="0" Display="Dynamic" CssClass="text-danger"
                            ErrorMessage="Application Number is required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Report Number <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtReportNumber" runat="server" CssClass="form-control" MaxLength="100" />
                        <asp:RequiredFieldValidator ID="rfvReportNumber" runat="server"
                            ControlToValidate="txtReportNumber" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Report Number is required." />
                    </div>
                </div>

                <hr />

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Day <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:DropDownList ID="ddlDay" runat="server" CssClass="form-control">
                            <asp:ListItem Text="-- Select --" Value="" />
                            <asp:ListItem Text="Monday" Value="Monday" />
                            <asp:ListItem Text="Tuesday" Value="Tuesday" />
                            <asp:ListItem Text="Wednesday" Value="Wednesday" />
                            <asp:ListItem Text="Thursday" Value="Thursday" />
                            <asp:ListItem Text="Friday" Value="Friday" />
                            <asp:ListItem Text="Saturday" Value="Saturday" />
                            <asp:ListItem Text="Sunday" Value="Sunday" />
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvDay" runat="server"
                            ControlToValidate="ddlDay" ValidationGroup="vgMain" InitialValue=""
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Day is required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Date <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtDate" runat="server" CssClass="form-control" TextMode="Date" />
                        <asp:RequiredFieldValidator ID="rfvDate" runat="server"
                            ControlToValidate="txtDate" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Date is required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Month <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:DropDownList ID="ddlMonth" runat="server" CssClass="form-control">
                            <asp:ListItem Text="-- Select --" Value="" />
                            <asp:ListItem Text="January" Value="January" />
                            <asp:ListItem Text="February" Value="February" />
                            <asp:ListItem Text="March" Value="March" />
                            <asp:ListItem Text="April" Value="April" />
                            <asp:ListItem Text="May" Value="May" />
                            <asp:ListItem Text="June" Value="June" />
                            <asp:ListItem Text="July" Value="July" />
                            <asp:ListItem Text="August" Value="August" />
                            <asp:ListItem Text="September" Value="September" />
                            <asp:ListItem Text="October" Value="October" />
                            <asp:ListItem Text="November" Value="November" />
                            <asp:ListItem Text="December" Value="December" />
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvMonth" runat="server"
                            ControlToValidate="ddlMonth" ValidationGroup="vgMain" InitialValue=""
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Month is required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Year <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtYear" runat="server" CssClass="form-control" MaxLength="4" />
                        <asp:RequiredFieldValidator ID="rfvYear" runat="server"
                            ControlToValidate="txtYear" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Year is required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Certification Body <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtCertificationBody" runat="server" CssClass="form-control" MaxLength="200" Text="PT. Qualis Indonesia Certification Body" />
                        <asp:RequiredFieldValidator ID="rfvCertificationBody" runat="server"
                            ControlToValidate="txtCertificationBody" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Certification Body is required." />
                    </div>
                </div>

                <hr />

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Commodity Standard Number <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtCommodityStandardNumber" runat="server" CssClass="form-control" MaxLength="200" />
                        <asp:RequiredFieldValidator ID="rfvCommodityStandardNumber" runat="server"
                            ControlToValidate="txtCommodityStandardNumber" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Commodity Standard Number is required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Standard Title <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtStandardTitle" runat="server" CssClass="form-control" Rows="2" TextMode="MultiLine" MaxLength="500" />
                        <asp:RequiredFieldValidator ID="rfvStandardTitle" runat="server"
                            ControlToValidate="txtStandardTitle" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Standard Title is required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Product Types <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtProductTypes" runat="server" CssClass="form-control" Rows="2" TextMode="MultiLine" MaxLength="500" />
                        <asp:RequiredFieldValidator ID="rfvProductTypes" runat="server"
                            ControlToValidate="txtProductTypes" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Product Types is required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Product Brands <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtProductBrands" runat="server" CssClass="form-control" MaxLength="300" />
                        <asp:RequiredFieldValidator ID="rfvProductBrands" runat="server"
                            ControlToValidate="txtProductBrands" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Product Brands is required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Company Name <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtCompanyName" runat="server" CssClass="form-control" MaxLength="300" />
                        <asp:RequiredFieldValidator ID="rfvCompanyName" runat="server"
                            ControlToValidate="txtCompanyName" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Company Name is required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Company Address <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtCompanyAddress" runat="server" CssClass="form-control" Rows="2" TextMode="MultiLine" MaxLength="500" />
                        <asp:RequiredFieldValidator ID="rfvCompanyAddress" runat="server"
                            ControlToValidate="txtCompanyAddress" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Company Address is required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Factory Address <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtFactoryAddress" runat="server" CssClass="form-control" Rows="2" TextMode="MultiLine" MaxLength="500" />
                        <asp:RequiredFieldValidator ID="rfvFactoryAddress" runat="server"
                            ControlToValidate="txtFactoryAddress" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Factory Address is required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Label / Code Number <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtLabelOrCodeNumber" runat="server" CssClass="form-control" MaxLength="200" />
                        <asp:RequiredFieldValidator ID="rfvLabelOrCodeNumber" runat="server"
                            ControlToValidate="txtLabelOrCodeNumber" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Label / Code Number is required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Amount <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtAmount" runat="server" CssClass="form-control" MaxLength="100" />
                        <asp:RequiredFieldValidator ID="rfvAmount" runat="server"
                            ControlToValidate="txtAmount" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Amount is required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Representing the Quantity of <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtRepresentingTheQuantity" runat="server" CssClass="form-control" MaxLength="200" />
                        <asp:RequiredFieldValidator ID="rfvRepresentingTheQuantity" runat="server"
                            ControlToValidate="txtRepresentingTheQuantity" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Representing the Quantity is required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Production Date / Code / Serial Number <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtProductionDateOrCodeOrSerialNumber" runat="server" CssClass="form-control" MaxLength="200" />
                        <asp:RequiredFieldValidator ID="rfvProductionDateOrCodeOrSerialNumber" runat="server"
                            ControlToValidate="txtProductionDateOrCodeOrSerialNumber" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Production Date / Code / Serial Number is required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Sampling Method <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtSamplingMethod" runat="server" CssClass="form-control" Rows="2" TextMode="MultiLine" MaxLength="500" />
                        <asp:RequiredFieldValidator ID="rfvSamplingMethod" runat="server"
                            ControlToValidate="txtSamplingMethod" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Sampling Method is required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Name of Sampling Location <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtNameOfSamplingLocation" runat="server" CssClass="form-control" MaxLength="300" />
                        <asp:RequiredFieldValidator ID="rfvNameOfSamplingLocation" runat="server"
                            ControlToValidate="txtNameOfSamplingLocation" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Name of Sampling Location is required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Address of Sampling Location <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtAddressOfSamplingLocation" runat="server" CssClass="form-control" Rows="2" TextMode="MultiLine" MaxLength="500" />
                        <asp:RequiredFieldValidator ID="rfvAddressOfSamplingLocation" runat="server"
                            ControlToValidate="txtAddressOfSamplingLocation" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Address of Sampling Location is required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Witness 1</div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtWitness1" runat="server" CssClass="form-control" MaxLength="200" />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Witness 2</div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtWitness2" runat="server" CssClass="form-control" MaxLength="200" />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Sampling Officer <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtSamplingOfficer" runat="server" CssClass="form-control" MaxLength="200" />
                        <asp:RequiredFieldValidator ID="rfvSamplingOfficer" runat="server"
                            ControlToValidate="txtSamplingOfficer" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Sampling Officer is required." />
                    </div>
                </div>

            </div>
        </div>

        <asp:ValidationSummary ID="vsMain" runat="server" ValidationGroup="vgMain"
            CssClass="alert alert-danger" HeaderText="Please correct the following:" DisplayMode="BulletList" />

        <!-- ================= BUTTONS ================= -->
        <div class="text-end mt-4" style="margin-bottom: 30px;">
            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary"
                OnClick="btnSave_Click" ValidationGroup="vgMain" />
            <asp:Button ID="btnGenerate" runat="server" Text="Generate Report" CssClass="btn btn-success"
                OnClick="btnGenerate_Click" ValidationGroup="vgMain" />
            <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="btn btn-info"
                OnClick="btnPrint_Click" CausesValidation="false" />
            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-default"
                OnClick="btnClear_Click" CausesValidation="false" />
        </div>
    </div>
</asp:Content>
