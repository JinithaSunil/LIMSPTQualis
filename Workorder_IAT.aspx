<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="Workorder_IAT.aspx.cs" Inherits="LIMS.Workorder_IAT" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <fieldset>
                <div class="row clearfix">
                    <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                        <div class="card">
                            <hr class="violet">
                            <div class="header">
                                <h3>SURAT PERINTAH KERJA</h3>
                            </div>
                            <div class="body">
                                <table style="width: 100%; overflow: scroll">
                                    <tr>
                                        <td><b>No. Surat</b>
                                            <div class="form-group">
                                                <div class="form-line">
                                                    <asp:TextBox ID="txtNoSurat" class="form-control" runat="server" ReadOnly="true"></asp:TextBox>
                                                </div>
                                            </div>
                                        </td>
                                        <td style="padding-left: 20px"><b>Tanggal</b>
                                            <div class="form-group">
                                                <div class="form-line">
                                                    <asp:TextBox ID="txtTanggal" class="form-control" TextMode="Date" AutoComplete="off" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                        </td>
                                        <td style="padding-left: 20px"><b>Lampiran</b>
                                            <div class="form-group">
                                                <div class="form-line">
                                                    <asp:TextBox ID="txtLampiran" class="form-control" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="3" style="padding-top: 10px"><b>Perihal</b>
                                            <div class="form-group">
                                                <div class="form-line">
                                                    <asp:TextBox ID="txtPerihal" class="form-control" runat="server" Text="Surat Perintah Kerja untuk Inspeksi/ PPC"></asp:TextBox>
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                </table>

                                <br />
                                <p>Sehubungan dengan kegiatan inspeksi untuk tujuan inspeksi di Lembaga Inspeksi PT Qualis Indonesia dengan rincian sebagai berikut:</p>

                                <table style="width: 100%; overflow: scroll">
                                    <tr>
                                        <td><b>Nama Perusahaan</b>
                                            <div class="form-group">
                                                <div class="form-line">
                                                    <asp:TextBox ID="txtNamaPerusahaan" class="form-control" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                        </td>
                                        <td style="padding-left: 20px"><b>Alamat Perusahaan</b>
                                            <div class="form-group">
                                                <div class="form-line">
                                                    <asp:TextBox ID="txtAlamatPerusahaan" class="form-control" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td><b>Produk</b>
                                            <div class="form-group">
                                                <div class="form-line">
                                                    <asp:TextBox ID="txtProduk" class="form-control" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                        </td>
                                        <td style="padding-left: 20px"><b>PO Number</b>
                                            <div class="form-group">
                                                <div class="form-line">
                                                    <asp:TextBox ID="txtPONumber" class="form-control" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td><b>Quantity</b>
                                            <div class="form-group">
                                                <div class="form-line">
                                                    <asp:TextBox ID="txtQuantity" class="form-control" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                        </td>
                                        <td style="padding-left: 20px"><b>Tanggal Inspeksi</b>
                                            <div class="form-group">
                                                <div class="form-line">
                                                    <asp:TextBox ID="txtTanggalInspeksi" class="form-control" TextMode="Date" AutoComplete="off" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td><b>Contact Person</b>
                                            <div class="form-group">
                                                <div class="form-line">
                                                    <asp:TextBox ID="txtContactPerson" class="form-control" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                        </td>
                                        <td style="padding-left: 20px"><b>Alamat Inspeksi</b>
                                            <div class="form-group">
                                                <div class="form-line">
                                                    <asp:TextBox ID="txtAlamatInspeksi" class="form-control" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                </table>

                                <br />
                                <p>Dengan ini berikut Inspektur yang bertugas untuk melakukan inspeksi:</p>

                                <table style="width: 100%; overflow: scroll">
                                    <tr>
                                        <td colspan="3">
                                            <b>Nama Inspektur (one per line)</b>
                                            <div class="form-group">
                                                <div class="form-line">
                                                    <asp:TextBox ID="txtNamaInspektur" class="form-control" TextMode="MultiLine" Rows="4" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </div>

                            <div class="col-12" style="text-align: center">
                                <asp:Button ID="btnSave" runat="server" Text="Submit" CssClass="btn btn-primary" OnClick="btnSave_Click" /><br />
                                <br />
                            </div>
                        </div>
                    </div>
                </div>
                <asp:HiddenField ID="hdQuotationID" runat="server" />
                <asp:HiddenField ID="hdRequestID" runat="server" />
                <asp:HiddenField ID="hdRoleID" runat="server" />
                <asp:HiddenField ID="hdCustomerMasterID" runat="server" />
                <asp:HiddenField ID="hdDepartmentCode" runat="server" />
            </fieldset>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
