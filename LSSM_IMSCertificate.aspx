<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSSM_IMSCertificate.aspx.cs" Inherits="LIMS.LSSM_S2_IMSCertificate" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <asp:MultiView ID="mvWizard" runat="server">
        <asp:View ID="vwAuditReportStage1" runat="server">
            <div class="container-fluid">
                <div class="panel panel-primary" style="margin-top: 22px;">
                    <div class="panel-heading">
                        <h4 class="panel-title">Integrated Management System Certificate</h4>
                    </div>

                    <div class="panel-body">
                        <asp:HiddenField ID="hfCertificateID" runat="server" />

                        <div class="row">
                            <div class="col-md-3">
                                <label>Certificate No</label>
                                <asp:TextBox ID="txtCertificateNo" runat="server" CssClass="form-control" />
                            </div>

                            <div class="col-md-3">
                                <label>Issue Date</label>
                                <asp:TextBox ID="txtIssueDate" runat="server" CssClass="form-control" TextMode="Date" />
                            </div>

                            <div class="col-md-3">
                                <label>Valid From</label>
                                <asp:TextBox ID="txtValidFrom" runat="server" CssClass="form-control" TextMode="Date" />
                            </div>

                            <div class="col-md-3">
                                <label>Valid To</label>
                                <asp:TextBox ID="txtValidTo" runat="server" CssClass="form-control" TextMode="Date" />
                            </div>
                        </div>

                    </div>

                </div>

                <div class="panel panel-default">
                    <div class="panel-heading">
                        <h4 class="panel-title">Organization Information</h4>
                    </div>
                    <div class="panel-body">

                        <div class="row">
                            <div class="col-md-12">
                                <label>Company Name</label>
                                <asp:TextBox ID="txtCompany" runat="server" CssClass="form-control" ReadOnly="true" />
                            </div>
                        </div>
                        <br />

                        <div class="row">
                            <div class="col-md-6">
                                <label>Office Address</label>
                                <asp:TextBox ID="txtOffice" runat="server" Rows="3" ReadOnly="true" CssClass="form-control" TextMode="MultiLine" />
                            </div>

                            <div class="col-md-6">
                                <label>Factory Address</label>
                                <asp:TextBox ID="txtFactory" runat="server" Rows="3" ReadOnly="true" CssClass="form-control" TextMode="MultiLine" />
                            </div>
                        </div>

                    </div>
                </div>

                <div class="panel panel-default">
                    <div class="panel-heading">
                        <h4 class="panel-title">Integrated Standards</h4>
                    </div>
                    <div class="panel-body">
                        <asp:CheckBoxList ID="chkStandards" runat="server">
                            <asp:ListItem Value="ISO 9001">  ISO 9001:2015 - Quality Management System </asp:ListItem>
                            <asp:ListItem Value="ISO 14001"> ISO 14001:2015 - Environmental Management System </asp:ListItem>
                            <asp:ListItem Value="ISO 45001"> ISO 45001:2018 - Occupational Health &amp; Safety </asp:ListItem>
                            <asp:ListItem Value="ISO 22000"> ISO 22000:2018 </asp:ListItem>
                            <asp:ListItem Value="ISO 27001"> ISO 27001:2022 </asp:ListItem>
                            <asp:ListItem Value="ISO 50001"> ISO 50001 </asp:ListItem>
                        </asp:CheckBoxList>
                    </div>
                </div>

                <div class="panel panel-default">
                    <div class="panel-heading">
                        <h4 class="panel-title">Certification Scope</h4>
                    </div>
                    <div class="panel-body">
                        <label>Scope of Activities</label>
                        <asp:TextBox ID="txtScope" runat="server" Rows="5" CssClass="form-control" TextMode="MultiLine" />
                        <br />

                        <div class="row">
                            <div class="col-md-4">
                                <label>Sector Code</label>
                                <asp:TextBox ID="txtSectorCode" runat="server" CssClass="form-control" />
                            </div>

                            <div class="col-md-4">
                                <label>Certificate Since</label>
                                <asp:TextBox ID="txtCertificateSince" runat="server" CssClass="form-control" TextMode="Date" />
                            </div>

                            <div class="col-md-4">
                                <label>Status</label>
                                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control">
                                    <asp:ListItem>Active</asp:ListItem>
                                    <asp:ListItem>Suspended</asp:ListItem>
                                    <asp:ListItem>Withdrawn</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="panel panel-default">
                    <div class="panel-heading">
                        <h4 class="panel-title">Digital Authentication</h4>
                    </div>
                    <div class="panel-body">
                        <div class="row">

                            <asp:Label ID="lblApplicationID" runat="server"></asp:Label>

                            <div class="col-md-4">
                                <label>Certification Manager</label>
                                <asp:DropDownList ID="ddlManager" runat="server" CssClass="form-control" />
                            </div>

                            <div class="col-md-4">
                                <label>Digital Signature</label>
                                <asp:FileUpload ID="fuSignature" runat="server" CssClass="form-control" />
                            </div>

                            <div class="col-md-4">
                                <label>QR Code</label>
                                <asp:Image ID="imgQRCode" runat="server" Width="140" Height="140" />
                            </div>
                        </div>
                    </div>
                </div>

                <div class="panel panel-default">
                    <div class="panel-heading">
                        <h4 class="panel-title">Certificate Notes</h4>
                    </div>
                    <div class="panel-body">
                        <asp:TextBox ID="txtNotes" runat="server" Rows="5" CssClass="form-control" TextMode="MultiLine" />
                    </div>

                </div>

                <div class="text-end mt-4">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                    <asp:Button ID="btnGenerate" runat="server" Text="Generate IMS Certificate" CssClass="btn btn-success" OnClick="btnGenerate_Click" />
                    <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="btn btn-secondary" OnClick="btnPrint_Click" />
                    <asp:Button ID="btnEmail" runat="server" Text="Email" CssClass="btn btn-dark" OnClick="btnEmail_Click" />
                </div>
            </div>
        </asp:View>
    </asp:MultiView>
</asp:Content>

