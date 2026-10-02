<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="Toolhandover.aspx.cs" Inherits="LIMS.Toolhandover" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .form-control {
            width: 100%;
        }

        .required-field::after {
            content: "*";
            color: red;
            margin-left: 4px;
        }

        .section-title {
            border-bottom: 2px solid #b34788;
            color: #555;
            padding-bottom: 6px;
            margin-bottom: 15px;
        }

        .record-table th, .record-table td {
            vertical-align: middle;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <div class="row clearfix">
        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
            <div class="card">
                <hr class="violet">
                <div class="header">
                    <h2>Tool HANDOVER</h2>
                </div>
                <div class="body">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>

                            <h4 class="section-title">Handover Information</h4>
                            <div class="row clearfix">
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>Date:</label>
                                            <asp:TextBox ID="txtDate" runat="server" CssClass="form-control" TextMode="Date" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Name:</label>
                                            <asp:TextBox ID="txtGiverName" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtGiverName" Display="Dynamic"
                                                ErrorMessage="Please enter Name" CssClass="error-message" ValidationGroup="vgToolHandover" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Department:</label>
                                            <asp:TextBox ID="txtDepartment" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtDepartment" Display="Dynamic"
                                                ErrorMessage="Please enter Department" CssClass="error-message" ValidationGroup="vgToolHandover" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Handed Over To:</label>
                                            <asp:TextBox ID="txtRecipientName" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtRecipientName" Display="Dynamic"
                                                ErrorMessage="Please enter Recipient Name" CssClass="error-message" ValidationGroup="vgToolHandover" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <h4 class="section-title" style="margin-top:20px;">Tool Details</h4>
                            <div class="row clearfix">
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Tool Name:</label>
                                            <asp:TextBox ID="txtToolName" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtToolName" Display="Dynamic"
                                                ErrorMessage="Please enter Tool Name" CssClass="error-message" ValidationGroup="vgToolHandover" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Inventory Code:</label>
                                            <asp:TextBox ID="txtInventoryCode" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtInventoryCode" Display="Dynamic"
                                                ErrorMessage="Please enter Inventory Code" CssClass="error-message" ValidationGroup="vgToolHandover" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>Specification:</label>
                                            <asp:TextBox ID="txtSpecification" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="1" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="row clearfix">
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Quantity:</label>
                                            <asp:TextBox ID="txtQuantity" runat="server" CssClass="form-control" TextMode="Number" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtQuantity" Display="Dynamic"
                                                ErrorMessage="Please enter Quantity" CssClass="error-message" ValidationGroup="vgToolHandover" />
                                            <asp:CompareValidator runat="server" ControlToValidate="txtQuantity" Display="Dynamic"
                                                ErrorMessage="Quantity must be a number" CssClass="error-message" ValidationGroup="vgToolHandover"
                                                Operator="DataTypeCheck" Type="Integer" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>Planned Return Date:</label>
                                            <asp:TextBox ID="txtPlannedReturnDate" runat="server" CssClass="form-control" TextMode="Date" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <h4 class="section-title" style="margin-top:20px;">Borrow &amp; Return Record</h4>
                            <div class="row clearfix">
                                <div class="col-sm-12">
                                    <table class="table table-bordered record-table">
                                        <thead>
                                            <tr>
                                                <th>Borrow Date</th>
                                                <th>Return Date</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr>
                                                <td>
                                                    <asp:TextBox ID="txtBorrowDate" runat="server" CssClass="form-control" TextMode="Date" />
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtActualReturnDate" runat="server" CssClass="form-control" TextMode="Date" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <label>Signature (Borrow):</label>
                                                    <asp:TextBox ID="txtBorrowSignatoryName" runat="server" CssClass="form-control" placeholder="Name of signatory" />
                                                </td>
                                                <td>
                                                    <label>Signature (Return):</label>
                                                    <asp:TextBox ID="txtReturnSignatoryName" runat="server" CssClass="form-control" placeholder="Name of signatory" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <label>Tool Condition (Borrow):</label>
                                                    <asp:TextBox ID="txtBorrowCondition" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
                                                </td>
                                                <td>
                                                    <label>Tool Condition (Return):</label>
                                                    <asp:TextBox ID="txtReturnCondition" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </div>

                            <div class="row clearfix" style="margin-top:20px;">
                                <div class="col-sm-2">
                                    <div class="form-group">
                                        <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="btn btn-primary" OnClick="btnSubmit_Click" ValidationGroup="vgToolHandover" />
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
