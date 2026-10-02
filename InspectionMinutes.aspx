<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="InspectionMinutes.aspx.cs" Inherits="LIMS.InspectionMinutes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .form-control { width: 100%; }
        .required-field::after { content: "*"; color: red; margin-left: 4px; }
        .section-title { border-bottom: 2px solid #b34788; color: #555; padding-bottom: 6px; margin-bottom: 15px; }
        .record-table th, .record-table td { vertical-align: middle; }
        .doc-info { color: #777; font-size: 12px; margin-bottom: 15px; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <div class="row clearfix">
        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
            <div class="card">
                <hr class="violet">
                <div class="header">
                    <h2>BERITA ACARA INSPEKSI</h2>
                </div>
                <div class="body">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>

                            <div class="doc-info">No. Dok: TSQ-IAT-FM-035 | Revisi: 01 | Tanggal Efektif: 27 Jan 2026</div>

                            <h4 class="section-title">Informasi Berita Acara</h4>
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
                                            <label class="required-field">Tanggal:</label>
                                            <asp:TextBox ID="txtMinutesDate" runat="server" CssClass="form-control" TextMode="Date" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtMinutesDate" Display="Dynamic"
                                                ErrorMessage="Please enter Tanggal" CssClass="error-message" ValidationGroup="vgForm" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Kota:</label>
                                            <asp:TextBox ID="txtCity" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCity" Display="Dynamic"
                                                ErrorMessage="Please enter Kota" CssClass="error-message" ValidationGroup="vgForm" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Perihal:</label>
                                            <asp:TextBox ID="txtSubject" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtSubject" Display="Dynamic"
                                                ErrorMessage="Please enter Perihal" CssClass="error-message" ValidationGroup="vgForm" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-12">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Lokasi Kegiatan:</label>
                                            <asp:TextBox ID="txtLocation" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtLocation" Display="Dynamic"
                                                ErrorMessage="Please enter Lokasi Kegiatan" CssClass="error-message" ValidationGroup="vgForm" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <h4 class="section-title" style="margin-top:20px;">A. Ruang Lingkup Inspeksi</h4>
                            <div class="row clearfix">
                                <div class="col-sm-12">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>Ruang Lingkup (satu baris per butir):</label>
                                            <asp:TextBox ID="txtScope" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <h4 class="section-title" style="margin-top:20px;">B. Informasi Pihak Terkait</h4>
                            <div class="row clearfix">
                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Pelaksana Inspeksi:</label>
                                            <asp:TextBox ID="txtExecutorName" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtExecutorName" Display="Dynamic"
                                                ErrorMessage="Please enter Pelaksana Inspeksi" CssClass="error-message" ValidationGroup="vgForm" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Pemohon Inspeksi:</label>
                                            <asp:TextBox ID="txtRequesterName" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtRequesterName" Display="Dynamic"
                                                ErrorMessage="Please enter Pemohon Inspeksi" CssClass="error-message" ValidationGroup="vgForm" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-12">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>Pihak Saksi / Witness (satu baris per pihak):</label>
                                            <asp:TextBox ID="txtWitnesses" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <h4 class="section-title" style="margin-top:20px;">D. Pengesahan dan Tanda Tangan</h4>
                            <div class="row clearfix">
                                <div class="col-sm-12">
                                    <asp:Repeater ID="rptItems" runat="server" OnItemCommand="rptItems_ItemCommand">
                                        <HeaderTemplate>
                                            <table class="table table-bordered record-table">
                                                <thead>
                                                    <tr><th style="width:50px;">No</th><th>Pihak</th><th>Nama</th><th>Jabatan</th><th style="width:90px;"></th></tr>
                                                </thead>
                                                <tbody>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <tr>
                                                <td><%# Container.ItemIndex + 1 %></td>
                                                <td><asp:TextBox ID="txtPartyName" runat="server" CssClass="form-control" Text='<%# Eval("PartyName") %>' /></td><td><asp:TextBox ID="txtPersonName" runat="server" CssClass="form-control" Text='<%# Eval("PersonName") %>' /></td><td><asp:TextBox ID="txtPosition" runat="server" CssClass="form-control" Text='<%# Eval("Position") %>' /></td>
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
