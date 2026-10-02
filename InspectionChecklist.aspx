<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="InspectionChecklist.aspx.cs" Inherits="LIMS.InspectionChecklist" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .form-control { width: 100%; }
        .required-field::after { content: "*"; color: red; margin-left: 4px; }
        .section-title { border-bottom: 2px solid #b34788; color: #555; padding-bottom: 6px; margin-bottom: 15px; }
        .record-table th, .record-table td { vertical-align: middle; }
        .doc-info { color: #777; font-size: 12px; margin-bottom: 15px; }
        .statement { background: #fafafa; border: 1px solid #e5e5e5; padding: 12px 16px; margin-bottom: 15px; text-align: justify; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <div class="row clearfix">
        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
            <div class="card">
                <hr class="violet">
                <div class="header">
                    <h2>CHECKLIST KELENGKAPAN DOKUMEN INSPEKSI</h2>
                </div>
                <div class="body">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>

                            <div class="doc-info">No. Dokumen: TSQ-LI-FM-073 | No. Revisi: 02 | Tanggal Efektif: 4 Oktober 2018</div>

                            <h4 class="section-title">Checklist Kelengkapan Dokumen Inspeksi</h4>
                            <div class="row clearfix">
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Department:</label>
                                            <asp:DropDownList ID="ddlDeptCode" runat="server" CssClass="form-control">
                                                <asp:ListItem Text="-- Select --" Value="" />
                                                <asp:ListItem Text="Textile" Value="TEXTILE" />
                                                <asp:ListItem Text="IAT" Value="IAT" />
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlDeptCode" InitialValue="" Display="Dynamic"
                                                ErrorMessage="Please select Department" CssClass="error-message" ValidationGroup="vgForm" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Nama Klien:</label>
                                            <asp:TextBox ID="txtClientName" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtClientName" Display="Dynamic"
                                                ErrorMessage="Please enter Nama Klien" CssClass="error-message" ValidationGroup="vgForm" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>No. Booking Form:</label>
                                            <asp:TextBox ID="txtBookingFormNo" runat="server" CssClass="form-control" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">No. SPK:</label>
                                            <asp:TextBox ID="txtSPKNo" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtSPKNo" Display="Dynamic"
                                                ErrorMessage="Please enter No. SPK" CssClass="error-message" ValidationGroup="vgForm" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Tanggal:</label>
                                            <asp:TextBox ID="txtChecklistDate" runat="server" CssClass="form-control" TextMode="Date" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtChecklistDate" Display="Dynamic"
                                                ErrorMessage="Please enter Tanggal" CssClass="error-message" ValidationGroup="vgForm" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>Paraf Verifikator (Nama):</label>
                                            <asp:TextBox ID="txtVerifierName" runat="server" CssClass="form-control" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <h4 class="section-title" style="margin-top:20px;">Kelengkapan yang Diverifikasi</h4>
                            <div class="row clearfix">
                                <div class="col-sm-12">
                                    <asp:Repeater ID="rptItems" runat="server" OnItemCommand="rptItems_ItemCommand">
                                        <HeaderTemplate>
                                            <table class="table table-bordered record-table">
                                                <thead>
                                                    <tr><th style="width:50px;">No</th><th>Kategori</th><th>Kelengkapan yang Diverifikasi</th><th>Ketersediaan</th><th>Keterangan</th><th style="width:90px;"></th></tr>
                                                </thead>
                                                <tbody>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <tr>
                                                <td><%# Container.ItemIndex + 1 %></td>
                                                <td><asp:DropDownList ID="ddlSection" runat="server" CssClass="form-control" SelectedValue='<%# Eval("Section") %>'><asp:ListItem Text="Dokumen" Value="Dokumen" /><asp:ListItem Text="Peralatan" Value="Peralatan" /><asp:ListItem Text="Alat Pelindung Diri" Value="Alat Pelindung Diri" /></asp:DropDownList></td>
                                                <td><asp:TextBox ID="txtItemName" runat="server" CssClass="form-control" Text='<%# Eval("ItemName") %>' /></td>
                                                <td><asp:DropDownList ID="ddlAvailability" runat="server" CssClass="form-control" SelectedValue='<%# Eval("Availability") %>'><asp:ListItem Text="Ya" Value="Ya" /><asp:ListItem Text="Tidak" Value="Tidak" /></asp:DropDownList></td>
                                                <td><asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" Text='<%# Eval("Remarks") %>' /></td>
                                                <td><asp:LinkButton ID="lnkRemove" runat="server" CommandName="Remove" CommandArgument='<%# Container.ItemIndex %>' CausesValidation="false" Text="Remove" /></td>
                                            </tr>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                                </tbody>
                                            </table>
                                        </FooterTemplate>
                                    </asp:Repeater>
                                    <asp:Button ID="btnAddRow" runat="server" Text="Add Row" CssClass="btn btn-default" OnClick="btnAddRow_Click" CausesValidation="false" />
                                </div>
                            </div>

                            <div class="row clearfix" style="margin-top:20px;">
                                <div class="col-sm-2">
                                    <div class="form-group">
                                        <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="btn btn-primary" OnClick="btnSubmit_Click" ValidationGroup="vgForm" />
                                    </div>
                                </div>
                                <div class="col-sm-2">
                                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-warning" OnClick="btnClear_Click" CausesValidation="false" />
                                </div>
                            </div>

                            <asp:Label ID="lblMessage" runat="server" ForeColor="Green" Font-Bold="true"></asp:Label>

                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
