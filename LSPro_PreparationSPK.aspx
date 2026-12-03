<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSPro_PreparationSPK.aspx.cs" Inherits="LIMS.LSPro_PreparationSPK" EnableSessionState="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .form-row-gap { margin-bottom: 12px; }
        .field-label { font-weight: bold; padding-top: 7px; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="container-fluid">

        <asp:Label runat="server" ID="lblMessage"></asp:Label>

        <!-- ================= WORK ORDER HEADER ================= -->
        <div class="panel panel-primary" style="margin-top: 22px;">
            <div class="panel-heading">
                <h4 class="panel-title">Work Order (SPK) - Audit &amp; Sampling Preparation</h4>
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
                    <div class="col-md-3 field-label">Letter No <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtLetterNo" runat="server" CssClass="form-control" MaxLength="100" />
                        <asp:RequiredFieldValidator ID="rfvLetterNo" runat="server"
                            ControlToValidate="txtLetterNo" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Letter No is required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Date <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtLetterDate" runat="server" CssClass="form-control" TextMode="Date" />
                        <asp:RequiredFieldValidator ID="rfvLetterDate" runat="server"
                            ControlToValidate="txtLetterDate" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Date is required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Attachment</div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtAttachment" runat="server" CssClass="form-control" MaxLength="100" Text="-" />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Subject <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:DropDownList ID="ddlSubject" runat="server" CssClass="form-control">
                            <asp:ListItem Text="-- Select --" Value="" />
                            <asp:ListItem Text="Initial Audit" Value="Initial Audit" />
                            <asp:ListItem Text="Surveillance 1" Value="Surveillance 1" />
                            <asp:ListItem Text="Surveillance 2" Value="Surveillance 2" />
                            <asp:ListItem Text="Recertification" Value="Recertification" />
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvSubject" runat="server"
                            ControlToValidate="ddlSubject" ValidationGroup="vgMain" InitialValue=""
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Subject is required." />
                    </div>
                </div>

                <hr />

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Company <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtCompany" runat="server" CssClass="form-control" MaxLength="300" />
                        <asp:RequiredFieldValidator ID="rfvCompany" runat="server"
                            ControlToValidate="txtCompany" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Company is required." />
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
                    <div class="col-md-3 field-label">Factory <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtFactory" runat="server" CssClass="form-control" MaxLength="300" />
                        <asp:RequiredFieldValidator ID="rfvFactory" runat="server"
                            ControlToValidate="txtFactory" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Factory is required." />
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
                    <div class="col-md-3 field-label">Product <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtProduct" runat="server" CssClass="form-control" Rows="2" TextMode="MultiLine" MaxLength="500"
                            placeholder="Mandatory SNI / Voluntary SNI Products..." />
                        <asp:RequiredFieldValidator ID="rfvProduct" runat="server"
                            ControlToValidate="txtProduct" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Product is required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Product Standard <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtProductStandard" runat="server" CssClass="form-control" MaxLength="300" />
                        <asp:RequiredFieldValidator ID="rfvProductStandard" runat="server"
                            ControlToValidate="txtProductStandard" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Product Standard is required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Related Regulations</div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtRelatedRegulations" runat="server" CssClass="form-control" Rows="2" TextMode="MultiLine" MaxLength="500" />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Brand <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtBrand" runat="server" CssClass="form-control" MaxLength="200" />
                        <asp:RequiredFieldValidator ID="rfvBrand" runat="server"
                            ControlToValidate="txtBrand" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Brand is required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Audit Date <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <div class="row">
                            <div class="col-md-4">
                                <asp:TextBox ID="txtAuditStartDate" runat="server" CssClass="form-control" TextMode="Date" />
                                <asp:RequiredFieldValidator ID="rfvAuditStartDate" runat="server"
                                    ControlToValidate="txtAuditStartDate" ValidationGroup="vgMain"
                                    Display="Dynamic" CssClass="text-danger" ErrorMessage="Start date is required." />
                            </div>
                            <div class="col-md-1 text-center field-label">to</div>
                            <div class="col-md-4">
                                <asp:TextBox ID="txtAuditEndDate" runat="server" CssClass="form-control" TextMode="Date" />
                                <asp:RequiredFieldValidator ID="rfvAuditEndDate" runat="server"
                                    ControlToValidate="txtAuditEndDate" ValidationGroup="vgMain"
                                    Display="Dynamic" CssClass="text-danger" ErrorMessage="End date is required." />
                                <asp:CompareValidator ID="cvAuditDateRange" runat="server"
                                    ControlToValidate="txtAuditEndDate" ControlToCompare="txtAuditStartDate"
                                    Operator="GreaterThanEqual" Type="Date" ValidationGroup="vgMain"
                                    Display="Dynamic" CssClass="text-danger"
                                    ErrorMessage="End date must be on/after start date." />
                            </div>
                        </div>
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">PIC / Contact No. <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtPicContact" runat="server" CssClass="form-control" MaxLength="200" />
                        <asp:RequiredFieldValidator ID="rfvPicContact" runat="server"
                            ControlToValidate="txtPicContact" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="PIC / Contact No. is required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Sampling Address <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtSamplingAddress" runat="server" CssClass="form-control" Rows="2" TextMode="MultiLine" MaxLength="500" />
                        <asp:RequiredFieldValidator ID="rfvSamplingAddress" runat="server"
                            ControlToValidate="txtSamplingAddress" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger" ErrorMessage="Sampling Address is required." />
                    </div>
                </div>
            </div>
        </div>

        <!-- ================= AUDITOR TEAM ================= -->
        <div class="panel panel-default">
            <div class="panel-heading">
                <h4 class="panel-title">Auditor Team Assigned</h4>
            </div>
            <div class="panel-body">

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Lead Auditor, Technical Auditor and Sampling Officer <span class="text-danger">*</span></div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtLeadTechSampling" runat="server" CssClass="form-control" Rows="2" TextMode="MultiLine" MaxLength="500" />
                        <asp:RequiredFieldValidator ID="rfvLeadTechSampling" runat="server"
                            ControlToValidate="txtLeadTechSampling" ValidationGroup="vgMain"
                            Display="Dynamic" CssClass="text-danger"
                            ErrorMessage="Lead Auditor, Technical Auditor and Sampling Officer is required." />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Auditor System</div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtAuditorSystem" runat="server" CssClass="form-control" MaxLength="300" />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Observer</div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtObserver" runat="server" CssClass="form-control" MaxLength="300" />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Witness ESDM</div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtWitnessESDM" runat="server" CssClass="form-control" MaxLength="300" />
                    </div>
                </div>

                <asp:GridView ID="gvTeam" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered"
                    EmptyDataText="No auditor team found for this application.">
                    <Columns>
                        <asp:TemplateField HeaderText="#">
                            <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="AuditorTeamEmaployeeName" HeaderText="Employee Name" />
                        <asp:BoundField DataField="RoleName" HeaderText="Role" />
                        <asp:BoundField DataField="ContactNumber" HeaderText="ContactNumber" />
                        <asp:BoundField DataField="Mobile" HeaderText="Mobile" />
                        <asp:BoundField DataField="Email" HeaderText="Email" />
                        <asp:TemplateField HeaderText="Team Lead">
                            <ItemTemplate><%# Convert.ToBoolean(Eval("IsLeadAuditor")) ? "Yes" : "No" %></ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>

        <asp:ValidationSummary ID="vsMain" runat="server" ValidationGroup="vgMain"
            CssClass="alert alert-danger" HeaderText="Please correct the following:" DisplayMode="BulletList" />

        <!-- ================= BUTTONS ================= -->
        <div class="text-end mt-4" style="margin-bottom: 30px;">
            <asp:Button ID="btnGenerate" runat="server" Text="Generate SPK" CssClass="btn btn-success"
                OnClick="btnGenerate_Click" ValidationGroup="vgMain" />
            <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="btn btn-info"
                OnClick="btnPrint_Click" CausesValidation="false" />
            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-default"
                OnClick="btnClear_Click" CausesValidation="false" />
        </div>
    </div>
</asp:Content>
