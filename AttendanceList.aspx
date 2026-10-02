<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="AttendanceList.aspx.cs" Inherits="LIMS.AttendanceList" %>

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
                    <h2>DAFTAR HADIR PELAKSANAAN INSPEKSI</h2>
                </div>
                <div class="body">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>

                            <div class="doc-info">No. Dok: TSQ-LI-FM-019</div>

                            <h4 class="section-title">Daftar Hadir Pelaksanaan Inspeksi</h4>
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
                                            <asp:TextBox ID="txtAttendanceDate" runat="server" CssClass="form-control" TextMode="Date" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtAttendanceDate" Display="Dynamic"
                                                ErrorMessage="Please enter Tanggal" CssClass="error-message" ValidationGroup="vgForm" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>Waktu:</label>
                                            <asp:TextBox ID="txtTimeInfo" runat="server" CssClass="form-control" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Kegiatan:</label>
                                            <asp:TextBox ID="txtActivity" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtActivity" Display="Dynamic"
                                                ErrorMessage="Please enter Kegiatan" CssClass="error-message" ValidationGroup="vgForm" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-12">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Lokasi:</label>
                                            <asp:TextBox ID="txtLocation" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtLocation" Display="Dynamic"
                                                ErrorMessage="Please enter Lokasi" CssClass="error-message" ValidationGroup="vgForm" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <h4 class="section-title" style="margin-top:20px;">Peserta</h4>
                            <div class="row clearfix">
                                <div class="col-sm-12">
                                    <asp:Repeater ID="rptItems" runat="server" OnItemCommand="rptItems_ItemCommand">
                                        <HeaderTemplate>
                                            <table class="table table-bordered record-table">
                                                <thead>
                                                    <tr><th style="width:50px;">No</th><th>Nama</th><th>Instansi / Perusahaan</th><th>Jabatan / Peran</th><th>Nomor HP / Email</th><th style="width:90px;"></th></tr>
                                                </thead>
                                                <tbody>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <tr>
                                                <td><%# Container.ItemIndex + 1 %></td>
                                                <td><asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" Text='<%# Eval("FullName") %>' /></td><td><asp:TextBox ID="txtCompany" runat="server" CssClass="form-control" Text='<%# Eval("Company") %>' /></td><td><asp:TextBox ID="txtPosition" runat="server" CssClass="form-control" Text='<%# Eval("Position") %>' /></td><td><asp:TextBox ID="txtContact" runat="server" CssClass="form-control" Text='<%# Eval("Contact") %>' /></td>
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
