<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="SafetyInductionIAT.aspx.cs" Inherits="LIMS.SafetyInductionIAT" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .form-control { width: 100%; }
        .required-field::after { content: "*"; color: red; margin-left: 4px; }
        .section-title { border-bottom: 2px solid #b34788; color: #555; padding-bottom: 6px; margin-bottom: 15px; }
        .record-table th, .record-table td { vertical-align: middle; }
        .doc-info { color: #777; font-size: 12px; margin-bottom: 15px; }
        .center-col { text-align: center; width: 160px; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <div class="row clearfix">
        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
            <div class="card">
                <hr class="violet">
                <div class="header">
                    <h2>SAFETY INDUCTION - IAT</h2>
                </div>
                <div class="body">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>

                            <div class="doc-info">No. Dokumen: TSQ-LI-FM-038 | No. Revisi: 01 | Tanggal Efektif: 27 Januari 2026</div>

                            <h4 class="section-title">Form Safety Induction</h4>
                            <div class="row clearfix">
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Tanggal:</label>
                                            <asp:TextBox ID="txtDate" runat="server" CssClass="form-control" TextMode="Date" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtDate" Display="Dynamic"
                                                ErrorMessage="Please enter Tanggal" CssClass="error-message" ValidationGroup="vgSafety" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Nama:</label>
                                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" Display="Dynamic"
                                                ErrorMessage="Please enter Nama" CssClass="error-message" ValidationGroup="vgSafety" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Jabatan:</label>
                                            <asp:TextBox ID="txtPosition" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPosition" Display="Dynamic"
                                                ErrorMessage="Please enter Jabatan" CssClass="error-message" ValidationGroup="vgSafety" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Perusahaan:</label>
                                            <asp:TextBox ID="txtCompany" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCompany" Display="Dynamic"
                                                ErrorMessage="Please enter Perusahaan" CssClass="error-message" ValidationGroup="vgSafety" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-12">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Lokasi:</label>
                                            <asp:TextBox ID="txtLocation" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtLocation" Display="Dynamic"
                                                ErrorMessage="Please enter Lokasi" CssClass="error-message" ValidationGroup="vgSafety" />
                                        </div>
                                    </div>
                                </div>

                            </div>

                            <h4 class="section-title" style="margin-top:20px;">Aspek Safety Induction</h4>
                            <div class="row clearfix">
                                <div class="col-sm-12">
                                    <table class="table table-bordered record-table">
                                        <thead>
                                            <tr>
                                                <th style="width:50px;">No</th>
                                                <th>Aspek safety induction</th>
                                                <th class="center-col">Kesesuaian Proses</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr>
                                                <td>1</td>
                                                <td>Apakah anda sudah mengisi daftar tamu dibuku tamu?</td>
                                                <td class="center-col">
                                                    <asp:RadioButtonList ID="rblQ1" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow">
                                                        <asp:ListItem Text="Ya&nbsp;&nbsp;" Value="Ya" />
                                                        <asp:ListItem Text="Tidak&nbsp;&nbsp;" Value="Tidak" />
                                                        <asp:ListItem Text="NA" Value="NA" />
                                                    </asp:RadioButtonList>
                                                    <asp:RequiredFieldValidator runat="server" ControlToValidate="rblQ1" Display="Dynamic"
                                                        ErrorMessage="Pilih salah satu" CssClass="error-message" ValidationGroup="vgSafety" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>2</td>
                                                <td>Apakah anda sudah mengikuti pengarahan induksi keamanan yang diberikan?</td>
                                                <td class="center-col">
                                                    <asp:RadioButtonList ID="rblQ2" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow">
                                                        <asp:ListItem Text="Ya&nbsp;&nbsp;" Value="Ya" />
                                                        <asp:ListItem Text="Tidak&nbsp;&nbsp;" Value="Tidak" />
                                                        <asp:ListItem Text="NA" Value="NA" />
                                                    </asp:RadioButtonList>
                                                    <asp:RequiredFieldValidator runat="server" ControlToValidate="rblQ2" Display="Dynamic"
                                                        ErrorMessage="Pilih salah satu" CssClass="error-message" ValidationGroup="vgSafety" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>3</td>
                                                <td>Apakah anda sudah mengerti dengan arahan dari petugas mengenai induksi keselamatan?</td>
                                                <td class="center-col">
                                                    <asp:RadioButtonList ID="rblQ3" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow">
                                                        <asp:ListItem Text="Ya&nbsp;&nbsp;" Value="Ya" />
                                                        <asp:ListItem Text="Tidak&nbsp;&nbsp;" Value="Tidak" />
                                                        <asp:ListItem Text="NA" Value="NA" />
                                                    </asp:RadioButtonList>
                                                    <asp:RequiredFieldValidator runat="server" ControlToValidate="rblQ3" Display="Dynamic"
                                                        ErrorMessage="Pilih salah satu" CssClass="error-message" ValidationGroup="vgSafety" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>4</td>
                                                <td>Apakah anda sudah mengetahui rute evakuasi jika terjadi situasi darurat?</td>
                                                <td class="center-col">
                                                    <asp:RadioButtonList ID="rblQ4" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow">
                                                        <asp:ListItem Text="Ya&nbsp;&nbsp;" Value="Ya" />
                                                        <asp:ListItem Text="Tidak&nbsp;&nbsp;" Value="Tidak" />
                                                        <asp:ListItem Text="NA" Value="NA" />
                                                    </asp:RadioButtonList>
                                                    <asp:RequiredFieldValidator runat="server" ControlToValidate="rblQ4" Display="Dynamic"
                                                        ErrorMessage="Pilih salah satu" CssClass="error-message" ValidationGroup="vgSafety" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>5</td>
                                                <td>Apakah anda sudah mengetahui letak titik berkumpul jika terjadi keadaan darurat?</td>
                                                <td class="center-col">
                                                    <asp:RadioButtonList ID="rblQ5" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow">
                                                        <asp:ListItem Text="Ya&nbsp;&nbsp;" Value="Ya" />
                                                        <asp:ListItem Text="Tidak&nbsp;&nbsp;" Value="Tidak" />
                                                        <asp:ListItem Text="NA" Value="NA" />
                                                    </asp:RadioButtonList>
                                                    <asp:RequiredFieldValidator runat="server" ControlToValidate="rblQ5" Display="Dynamic"
                                                        ErrorMessage="Pilih salah satu" CssClass="error-message" ValidationGroup="vgSafety" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>6</td>
                                                <td>Apakah anda sudah menggunakan APD (Alat Pelindung Diri)?</td>
                                                <td class="center-col">
                                                    <asp:RadioButtonList ID="rblQ6" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow">
                                                        <asp:ListItem Text="Ya&nbsp;&nbsp;" Value="Ya" />
                                                        <asp:ListItem Text="Tidak&nbsp;&nbsp;" Value="Tidak" />
                                                        <asp:ListItem Text="NA" Value="NA" />
                                                    </asp:RadioButtonList>
                                                    <asp:RequiredFieldValidator runat="server" ControlToValidate="rblQ6" Display="Dynamic"
                                                        ErrorMessage="Pilih salah satu" CssClass="error-message" ValidationGroup="vgSafety" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>7</td>
                                                <td>Apakah anda sudah mengetahui potensi bahaya dan factor bahaya di sana?</td>
                                                <td class="center-col">
                                                    <asp:RadioButtonList ID="rblQ7" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow">
                                                        <asp:ListItem Text="Ya&nbsp;&nbsp;" Value="Ya" />
                                                        <asp:ListItem Text="Tidak&nbsp;&nbsp;" Value="Tidak" />
                                                        <asp:ListItem Text="NA" Value="NA" />
                                                    </asp:RadioButtonList>
                                                    <asp:RequiredFieldValidator runat="server" ControlToValidate="rblQ7" Display="Dynamic"
                                                        ErrorMessage="Pilih salah satu" CssClass="error-message" ValidationGroup="vgSafety" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>8</td>
                                                <td>Apakah anda sudah mengetahui tentang tanda - tanda keselamatan di area kerja?</td>
                                                <td class="center-col">
                                                    <asp:RadioButtonList ID="rblQ8" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow">
                                                        <asp:ListItem Text="Ya&nbsp;&nbsp;" Value="Ya" />
                                                        <asp:ListItem Text="Tidak&nbsp;&nbsp;" Value="Tidak" />
                                                        <asp:ListItem Text="NA" Value="NA" />
                                                    </asp:RadioButtonList>
                                                    <asp:RequiredFieldValidator runat="server" ControlToValidate="rblQ8" Display="Dynamic"
                                                        ErrorMessage="Pilih salah satu" CssClass="error-message" ValidationGroup="vgSafety" />
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </div>

                            <h4 class="section-title" style="margin-top:20px;">Paraf</h4>
                            <div class="row clearfix">
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>Tanggal:</label>
                                            <asp:TextBox ID="txtParafDate" runat="server" CssClass="form-control" TextMode="Date" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>Paraf (Nama Penanda Tangan):</label>
                                            <asp:TextBox ID="txtParafName" runat="server" CssClass="form-control" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="row clearfix" style="margin-top:20px;">
                                <div class="col-sm-2">
                                    <div class="form-group">
                                        <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="btn btn-primary" OnClick="btnSubmit_Click" ValidationGroup="vgSafety" />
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
