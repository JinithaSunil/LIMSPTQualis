<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" Async="true" AutoEventWireup="true" CodeBehind="AccountsReceivable.aspx.cs" Inherits="LIMS.AccountsReceivable" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <style>
        /* ASP.NET CheckBox wrapper */
        .invoice-checkbox {
            display: inline-flex !important;
            align-items: center;
            width: auto !important;
            height: auto !important;
            visibility: visible !important;
            opacity: 1 !important;
        }

            /* Actual checkbox input */
            .invoice-checkbox input[type="checkbox"] {
                display: inline-block !important;
                visibility: visible !important;
                opacity: 1 !important;
                position: static !important;
                appearance: auto !important;
                -webkit-appearance: checkbox !important;
                width: 18px !important;
                height: 18px !important;
                min-width: 18px !important;
                margin: 0 8px 0 0 !important;
                cursor: pointer !important;
                clip: auto !important;
            }

        /* Invoice number */
        .invoice-link {
            color: #b34788;
            text-decoration: underline;
            cursor: pointer;
        }

            .invoice-link:hover {
                color: #b34788;
                text-decoration: underline;
            }

        .cb label {
            height: 43px;
        }

        .rbWidth label {
            height: 40px;
        }

        [type="radio"]:not(:checked) + label {
            padding-left: 26px;
            height: 43px;
            line-height: 25px;
            font-size: 13px;
            font-weight: normal;
        }

        [type="radio"]:checked + label {
            padding-left: 26px;
            height: 43px;
            line-height: 25px;
            font-size: 13px;
            font-weight: normal;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <!-- Basic Examples -->
    <div class="row clearfix">
        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
            <div class="card">
                <hr class="violet">
                <div class="header">
                    <div class="row">
                        <div class="col-sm-12">
                            <h2>ACCOUNTS RECEIVABLE</h2>
                        </div>
                    </div>
                    <br />
                </div>
                <div class="body">
                    <div class="row">
                        <div class="col-sm-12">
                            <%--                            <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>
                                    <fieldset>--%>
                            <div class="row">
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <b>Customers</b>
                                        <div class="form-line">
                                            <asp:DropDownList ID="ddlCustomers" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddlCustomers_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <b>Invoice List</b>

                                        <asp:Repeater ID="rptInvoice" runat="server">
                                            <ItemTemplate>
                                                <div class="invoice-item">

                                                    <asp:CheckBox
                                                        ID="chkInvoice"
                                                        runat="server"
                                                        AutoPostBack="true"
                                                        OnCheckedChanged="chkInvoice_CheckedChanged"
                                                        CssClass="invoice-checkbox" />

                                                    <asp:HiddenField
                                                        ID="hfInvoiceID"
                                                        runat="server"
                                                        Value='<%# Eval("InvoiceID") %>' />

                                                    <asp:HiddenField
                                                        ID="hfInvoiceNumber"
                                                        runat="server"
                                                        Value='<%# Eval("InvoiceNumber") %>' />

                                                    <a href='<%# "GenerateInvoice.aspx?ID=" + Eval("InvoiceID") %>'
                                                        target="_blank"
                                                        class="invoice-link">
                                                        <%# Eval("InvoiceNumber") %>
                                                    </a>
                                                </div>
                                            </ItemTemplate>
                                        </asp:Repeater>

                                        <asp:HiddenField ID="hdInvoiceNumber" runat="server" />
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <b>Currency</b>
                                        <div class="form-line">
                                            <asp:DropDownList ID="ddlCurrency" runat="server" CssClass="form-control">
                                                <asp:ListItem>IDR</asp:ListItem>
                                                <asp:ListItem>USD</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <b>Amount</b>
                                        <div class="form-line">
                                            <asp:TextBox ID="txtAmount" runat="server" CssClass="form-control" Placeholder="Amount"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                    <div class="col-9">

                                        <asp:GridView ID="gvSelectedInvoices" runat="server"
                                            AutoGenerateColumns="False"
                                            ShowFooter="True" OnRowDataBound="gvSelectedInvoices_RowDataBound"
                                            CssClass="table table-bordered table-striped">

                                            <Columns>

                                                <asp:TemplateField HeaderText="Sl.No">
                                                    <ItemTemplate>
                                                        <%# Container.DataItemIndex + 1 %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:BoundField DataField="InvoiceNumber"
                                                    HeaderText="Invoice Number" />

                                                <asp:BoundField DataField="InvoiceDate"
                                                    HeaderText="Invoice Date"
                                                    DataFormatString="{0:dd-MM-yyyy}" />

                                                <asp:BoundField DataField="TotalAmount"
                                                    HeaderText="Invoice Amount"
                                                    DataFormatString="{0:N2}"
                                                    ItemStyle-HorizontalAlign="Right" />

                                                <asp:TemplateField HeaderText="Paid Amount" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                                                    <ItemTemplate>
                                                        <%# Eval("AmountPaid", "{0:N2}") %>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <b>Total:</b>
                                                    </FooterTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Balance" ItemStyle-HorizontalAlign="Right">
                                                    <ItemTemplate>
                                                        <%# Convert.ToDecimal(Eval("TotalAmount")) -
                                                        Convert.ToDecimal(Eval("AmountPaid")) %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>

                                        </asp:GridView>
                                        </div>
                                </div>
                                    </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <b>Invoice Date</b>
                                        <div class="form-line">
                                            <asp:TextBox ID="txtInvoiceDate" runat="server" CssClass="form-control" Placeholder="yyyy-mm-dd" TextMode="Date"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <b>Due Date</b>
                                        <div class="form-line">
                                            <asp:TextBox ID="txtDueDate" runat="server" CssClass="form-control" Placeholder="yyyy-mm-dd" TextMode="Date"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>


                                <div class="col-sm-3">
                                    <asp:Button ID="btnAddInvoice" runat="server" CssClass="btn btn-primary" Text="Add Invoice" OnClick="btnAddInvoice_Click" />
                                </div>
                            </div>
                            <asp:RadioButtonList ID="radFilter" runat="server" RepeatDirection="Horizontal" OnSelectedIndexChanged="radFilter_SelectedIndexChanged" AutoPostBack="true">
                                <asp:ListItem Value="1" Selected="True">Invoiced - Unpaid</asp:ListItem>
                                <asp:ListItem Value="2">Invoiced - Paid</asp:ListItem>
                                <asp:ListItem Value="3">UnInvoiced</asp:ListItem>
                            </asp:RadioButtonList>
                            <asp:GridView ID="gvInvoices" runat="server" OnRowDataBound="gvInvoices_RowDataBound" OnRowCommand="gvInvoices_RowCommand"
                                DataKeyNames="InvoiceARId" class="table table-bordered table-striped table-hover js-basic-example dataTable" AllowSorting="true" OnSorting="gvInvoices_Sorting"
                                AutoGenerateColumns="false">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sl.No">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                            <%--<asp:Label ID="lblInvoiceID" runat="server" Text='<%#Eval("InvoiceID") %>' Visible="false"></asp:Label>
                                            <asp:Label ID="lblCustomerID" runat="server" Text='<%#Eval("CompanyID") %>' Visible="false"></asp:Label>--%>
                                        </ItemTemplate>
                                        <ItemStyle Width="10%"></ItemStyle>
                                    </asp:TemplateField>
                                    <%-- <asp:TemplateField HeaderText="InvoiceDate" SortExpression="TotalAmount">
                                        <ItemTemplate>
                                            <asp:Label ID="lblInvoiceDate" runat="server" Text='<%#Eval("InvoiceDate", "{0:dd MMM yyyy}") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="15%" />
                                    </asp:TemplateField>--%>
                                    <asp:BoundField DataField="CompanyName" HeaderText="Customer Name" SortExpression="CompanyName" ItemStyle-Width="20%" />
                                    <asp:TemplateField HeaderText="Invoice#" SortExpression="InvoiceNumber">
                                        <ItemTemplate>
                                            <asp:Label ID="lblInvoiceID" runat="server" Visible="false" Text='<%#Eval("InvoiceID") %>'></asp:Label>
                                            <asp:Label ID="lblInvoiceNumber" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="20%" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="TotalAmount" SortExpression="TotalAmount">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotalAmount" runat="server" Text='<%#Eval("TotalAmount") %>'></asp:Label>

                                        </ItemTemplate>
                                        <ItemStyle Width="15%" />
                                    </asp:TemplateField>
                                    <%-- <asp:TemplateField HeaderText="Status" ItemStyle-HorizontalAlign="Center" SortExpression="Status">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkStatus" runat="server" CssClass="badge bg-primary"
                                                Text='<%# Eval("Status") == DBNull.Value ? "UnInvoiced" : "Invoiced" %>'
                                                Style='<%# Eval("Status") == DBNull.Value ? "background-color:red;color:white": "background-color:green;color:white" %>'
                                                CommandName="SelectInvoice" CommandArgument='<%# Eval("InvoiceID") %>'>
                                            </asp:LinkButton>
                                        </ItemTemplate>
                                        <ItemStyle Width="30px"></ItemStyle>
                                    </asp:TemplateField>--%>
                                    <asp:TemplateField HeaderText="Paid Amt." ItemStyle-Width="20%" ItemStyle-Font-Bold="true">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkPayment" runat="server"
                                                Text='<%#Eval("AmountPaid") %>' CommandName="Payments" CommandArgument='<%# ((GridViewRow)Container).RowIndex %>'>
                                            </asp:LinkButton>
                                        </ItemTemplate>
                                        <ItemStyle Width="30px"></ItemStyle>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                            <asp:HiddenField ID="hdInvoiceID" runat="server" />
                            <asp:HiddenField ID="hdAmountPaid" runat="server" />
                            <%--<asp:Button ID="btnReceipt" runat="server" Text="Receive Payment" CssClass="btn btn-primary" OnClick="btnReceipt_Click" />--%>
                            <asp:GridView ID="gvQuotation" runat="server"
                                DataKeyNames="QuotationMasterID,RevisionCount" class="table table-bordered table-striped table-hover js-basic-example dataTable" AllowSorting="true" OnSorting="gvInvoices_Sorting"
                                AutoGenerateColumns="false" OnRowCommand="gvQuotation_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sl.No">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                        </ItemTemplate>
                                        <ItemStyle Width="10%"></ItemStyle>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="CustomerName" HeaderText="Customer Name" SortExpression="CompanyName" ItemStyle-Width="20%" />
                                    <asp:TemplateField HeaderText="Quotation#" SortExpression="QuotationNumber">
                                        <ItemTemplate>
                                            <asp:Label ID="lblQuotationID" runat="server" Visible="false" Text='<%#Eval("QuotationMasterID") %>'></asp:Label>
                                            <asp:Label ID="lblQuotationNumber" runat="server" Text='<%#Eval("QuotationNumber") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="20%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="TotalAmount" SortExpression="TotalAmount">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkInvoice" runat="server"
                                                Text='<%#Eval("QuotationAmount") %>' CommandName="InvoiceGenerate" CommandArgument='<%# ((GridViewRow)Container).RowIndex %>'>
                                            </asp:LinkButton>
                                        </ItemTemplate>
                                        <ItemStyle Width="15%" />
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="InvoicedAmount" HeaderText="Invoiced Amt." SortExpression="InvoicedAmount" ItemStyle-Width="20%" />
                                    <asp:BoundField DataField="UnInvoicedAmount" HeaderText="UnInvoiced Amt." SortExpression="UnInvoicedAmount" ItemStyle-Width="20%" />
                                </Columns>
                            </asp:GridView>
                            <br />
                        </div>
                    </div>

                </div>
            </div>
        </div>
    </div>
</asp:Content>
