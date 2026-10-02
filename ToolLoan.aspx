<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="ToolLoan.aspx.cs" Inherits="LIMS.ToolLoan" %>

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
                    <h2>FORM PEMINJAMAN ALAT</h2>
                </div>
                <div class="body">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>

                            <div class="doc-info">No. Dok: TSQ-LI-FM-056 | No. Rev: 00 | Tgl Efektif: 05 Sept. 2016</div>

                            <h4 class="section-title">Peminjaman Alat</h4>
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
                                            <label class="required-field">Nama Peminjam:</label>
                                            <asp:TextBox ID="txtBorrowerName" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtBorrowerName" Display="Dynamic"
                                                ErrorMessage="Please enter Nama Peminjam" CssClass="error-message" ValidationGroup="vgForm" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Departemen Peminjam:</label>
                                            <asp:TextBox ID="txtBorrowerDept" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtBorrowerDept" Display="Dynamic"
                                                ErrorMessage="Please enter Departemen Peminjam" CssClass="error-message" ValidationGroup="vgForm" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Departemen yang Dituju:</label>
                                            <asp:TextBox ID="txtTargetDept" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTargetDept" Display="Dynamic"
                                                ErrorMessage="Please enter Departemen yang Dituju" CssClass="error-message" ValidationGroup="vgForm" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <h4 class="section-title" style="margin-top:20px;">Meminjam Peralatan</h4>
                            <div class="row clearfix">
                                <div class="col-sm-12">
                                    <asp:Repeater ID="rptItems" runat="server" OnItemCommand="rptItems_ItemCommand">
                                        <HeaderTemplate>
                                            <table class="table table-bordered record-table">
                                                <thead>
                                                    <tr><th style="width:50px;">No</th><th>Kode Alat</th><th>Nama Alat</th><th>Spesifikasi</th><th>Jumlah</th><th>Waktu</th><th>Keterangan</th><th style="width:90px;"></th></tr>
                                                </thead>
                                                <tbody>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <tr>
                                                <td><%# Container.ItemIndex + 1 %></td>
                                                <td><asp:TextBox ID="txtToolCode" runat="server" CssClass="form-control" Text='<%# Eval("ToolCode") %>' /></td><td><asp:TextBox ID="txtToolName" runat="server" CssClass="form-control" Text='<%# Eval("ToolName") %>' /></td><td><asp:TextBox ID="txtSpecification" runat="server" CssClass="form-control" Text='<%# Eval("Specification") %>' /></td><td><asp:TextBox ID="txtQuantity" runat="server" CssClass="form-control" Text='<%# Eval("Quantity") %>' /></td><td><asp:TextBox ID="txtDuration" runat="server" CssClass="form-control" Text='<%# Eval("Duration") %>' /></td><td><asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" Text='<%# Eval("Remarks") %>' /></td>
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

                            <h4 class="section-title" style="margin-top:20px;">Untuk Keperluan</h4>
                            <div class="row clearfix">
                                <div class="col-sm-12">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>Keperluan:</label>
                                            <asp:TextBox ID="txtPurpose" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <h4 class="section-title" style="margin-top:20px;">Pinjam & Kembali</h4>
                            <div class="row clearfix">
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>Tgl. Pinjam:</label>
                                            <asp:TextBox ID="txtBorrowDate" runat="server" CssClass="form-control" TextMode="Date" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>TTD Pinjam (Nama):</label>
                                            <asp:TextBox ID="txtBorrowSignName" runat="server" CssClass="form-control" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>Kondisi Alat (Pinjam):</label>
                                            <asp:TextBox ID="txtBorrowCondition" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>Tgl. Kembali:</label>
                                            <asp:TextBox ID="txtReturnDate" runat="server" CssClass="form-control" TextMode="Date" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>TTD Kembali (Nama):</label>
                                            <asp:TextBox ID="txtReturnSignName" runat="server" CssClass="form-control" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>Kondisi Alat (Kembali):</label>
                                            <asp:TextBox ID="txtReturnCondition" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-12">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>Keterangan:</label>
                                            <asp:TextBox ID="txtLoanRemarks" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <h4 class="section-title" style="margin-top:20px;">Persetujuan</h4>
                            <div class="row clearfix">
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>Pemohon:</label>
                                            <asp:TextBox ID="txtApplicantName" runat="server" CssClass="form-control" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>Menyetujui:</label>
                                            <asp:TextBox ID="txtApproverName" runat="server" CssClass="form-control" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>Tempat:</label>
                                            <asp:TextBox ID="txtSignPlace" runat="server" CssClass="form-control" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>Tanggal:</label>
                                            <asp:TextBox ID="txtSignDate" runat="server" CssClass="form-control" TextMode="Date" />
                                        </div>
                                    </div>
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
