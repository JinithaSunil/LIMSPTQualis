<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="ToolLogBook.aspx.cs" Inherits="LIMS.ToolLogBook" %>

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
                    <h2>LOG BOOK ALAT</h2>
                </div>
                <div class="body">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>

                            <div class="doc-info">No Dok: TSQ-LI-FM-048 | No. Rev: 00 | Tgl Efektif: 05 Sept 2016</div>

                            <h4 class="section-title">Log Book Alat</h4>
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
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Nama Alat:</label>
                                            <asp:TextBox ID="txtToolName" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtToolName" Display="Dynamic"
                                                ErrorMessage="Please enter Nama Alat" CssClass="error-message" ValidationGroup="vgForm" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">No. Inventari Alat:</label>
                                            <asp:TextBox ID="txtInventoryNo" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtInventoryNo" Display="Dynamic"
                                                ErrorMessage="Please enter No. Inventari Alat" CssClass="error-message" ValidationGroup="vgForm" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <h4 class="section-title" style="margin-top:20px;">Riwayat Peminjaman</h4>
                            <div class="row clearfix">
                                <div class="col-sm-12">
                                    <asp:Repeater ID="rptItems" runat="server" OnItemCommand="rptItems_ItemCommand">
                                        <HeaderTemplate>
                                            <table class="table table-bordered record-table">
                                                <thead>
                                                    <tr><th style="width:50px;">No</th><th>Tanggal Peminjaman</th><th>Kondisi Alat</th><th>Tanggal Pengembalian</th><th>Kondisi Alat</th><th>Nama Peminjam</th><th style="width:90px;"></th></tr>
                                                </thead>
                                                <tbody>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <tr>
                                                <td><%# Container.ItemIndex + 1 %></td>
                                                <td><asp:TextBox ID="txtBorrowDate" runat="server" CssClass="form-control" TextMode="Date" Text='<%# Eval("BorrowDate") %>' /></td>
                                                <td><asp:TextBox ID="txtBorrowCondition" runat="server" CssClass="form-control" Text='<%# Eval("BorrowCondition") %>' /></td>
                                                <td><asp:TextBox ID="txtReturnDate" runat="server" CssClass="form-control" TextMode="Date" Text='<%# Eval("ReturnDate") %>' /></td>
                                                <td><asp:TextBox ID="txtReturnCondition" runat="server" CssClass="form-control" Text='<%# Eval("ReturnCondition") %>' /></td>
                                                <td><asp:TextBox ID="txtBorrowerName" runat="server" CssClass="form-control" Text='<%# Eval("BorrowerName") %>' /></td>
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
