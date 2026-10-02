<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="Toolverification.aspx.cs" Inherits="LIMS.Toolverification" %>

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

        .schedule-table th, .schedule-table td {
            vertical-align: middle;
        }

        .schedule-table td {
            font-size: 13px;
        }

        .section-title {
            border-bottom: 2px solid #b34788;
            color: #555;
            padding-bottom: 6px;
            margin-bottom: 15px;
        }

        .question-cell {
            min-width: 220px;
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
                    <h2>TOOL VERIFICATION</h2>
                </div>
                <div class="body">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>

                            <h4 class="section-title">Tool Information</h4>
                            <div class="row clearfix">
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Tool Name:</label>
                                            <asp:TextBox ID="txtToolName" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtToolName" Display="Dynamic"
                                                ErrorMessage="Please enter Tool Name" CssClass="error-message" ValidationGroup="vgToolVerification" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Tool Code:</label>
                                            <asp:TextBox ID="txtToolCode" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtToolCode" Display="Dynamic"
                                                ErrorMessage="Please enter Tool Code" CssClass="error-message" ValidationGroup="vgToolVerification" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>Date:</label>
                                            <asp:TextBox ID="txtDate" runat="server" CssClass="form-control" TextMode="Date" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <h4 class="section-title" style="margin-top:20px;">Verification Checklist</h4>
                            <div class="row clearfix">
                                <div class="col-sm-12">
                                    <asp:GridView ID="gvChecklist" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered schedule-table"
                                        DataKeyNames="SNo" ShowFooter="false" GridLines="None">
                                        <Columns>
                                            <asp:TemplateField HeaderText="No." ItemStyle-Width="40px">
                                                <ItemTemplate>
                                                    <%# Eval("SNo") %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Compliance Question" ItemStyle-CssClass="question-cell">
                                                <ItemTemplate>
                                                    <%# Eval("Question") %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Actual">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtActual" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" Text='<%# Eval("ActualCondition") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Supporting Document">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtSupportingDocument" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" Text='<%# Eval("SupportingDocument") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Verification" ItemStyle-Width="120px">
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddlVerification" runat="server" CssClass="form-control">
                                                        <asp:ListItem Text="Select" Value="" />
                                                        <asp:ListItem Text="OK" Value="OK" />
                                                        <asp:ListItem Text="Not OK" Value="Not OK" />
                                                    </asp:DropDownList>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>

                            <h4 class="section-title" style="margin-top:20px;">Verifier</h4>
                            <div class="row clearfix">
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">City:</label>
                                            <asp:TextBox ID="txtCity" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCity" Display="Dynamic"
                                                ErrorMessage="Please enter City" CssClass="error-message" ValidationGroup="vgToolVerification" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Verifier Name:</label>
                                            <asp:TextBox ID="txtVerifierName" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtVerifierName" Display="Dynamic"
                                                ErrorMessage="Please enter Verifier Name" CssClass="error-message" ValidationGroup="vgToolVerification" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="row clearfix" style="margin-top:20px;">
                                <div class="col-sm-2">
                                    <div class="form-group">
                                        <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="btn btn-primary" OnClick="btnSubmit_Click" ValidationGroup="vgToolVerification" />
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
