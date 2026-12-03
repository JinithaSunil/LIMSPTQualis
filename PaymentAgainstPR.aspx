
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="PaymentAgainstPR.aspx.cs"
    Inherits="LIMS.PaymentAgainstPR" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Payment Against Requisition</title>

    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <link href="css/bootstrap.min.css" rel="stylesheet" />

    <style>
        body {
            background: #f5f6fa;
            font-family: Arial, sans-serif;
            font-size: 13px;
            color: #444;
        }

        .page-container {
            padding: 20px;
        }

        .page-title {
            font-size: 21px;
            font-weight: 600;
            margin-bottom: 18px;
            color: #42465a;
        }

        .payment-card {
            background: #fff;
            border-radius: 8px;
            padding: 18px;
            margin-bottom: 18px;
            border: 1px solid #e8e8ef;
            box-shadow: 0 2px 6px rgba(0,0,0,.03);
        }

        .section-title {
            font-size: 15px;
            font-weight: 600;
            color: #444;
            padding-bottom: 12px;
            border-bottom: 1px solid #eee;
            margin-bottom: 15px;
        }

        .form-label {
            font-weight: 600;
            margin-bottom: 5px;
            color: #555;
        }

        .form-control, .form-select {
            font-size: 13px;
            min-height: 36px;
        }

        .summary-box {
            padding: 14px;
            border-radius: 7px;
            background: #f8f8fb;
            min-height: 78px;
        }

        .summary-label {
            font-size: 11px;
            color: #888;
            text-transform: uppercase;
            margin-bottom: 6px;
        }

        .summary-value {
            font-size: 21px;
            font-weight: 600;
            color: #444;
        }

        .text-green { color: #198754 !important; }
        .text-orange { color: #d68a19 !important; }
        .text-purple { color: #b34788 !important; }

        .table th {
            background: #f5f5f9;
            font-weight: 600;
            white-space: nowrap;
        }

        .table td, .table th {
            vertical-align: middle;
            padding: 9px;
        }

        .amount-input {
            text-align: right;
            min-width: 100px;
        }

        .total-row {
            background: #f5f5f9;
            font-weight: 600;
        }

        .payment-progress {
            height: 8px;
            background: #e9e9ee;
            border-radius: 10px;
            overflow: hidden;
        }

        .payment-progress-bar {
            height: 8px;
            background: #28a745;
            width: 0%;
        }

        .actual-payment-box {
            background: #eef8f2;
            border: 1px solid #d5eddf;
            border-radius: 8px;
            padding: 18px;
        }

        .actual-payment-amount {
            font-size: 28px;
            font-weight: 700;
            color: #198754;
        }

        .status-badge {
            padding: 5px 12px;
            border-radius: 20px;
            font-size: 11px;
            font-weight: 600;
        }

        .status-partial {
            background: #fff3cd;
            color: #856404;
        }

        .status-paid {
            background: #d1e7dd;
            color: #0f5132;
        }

        .status-unpaid {
            background: #e9ecef;
            color: #555;
        }

        .btn-primary {
            background: #b34788;
            border-color: #b34788;
        }

        .btn-primary:hover {
            background: #96386f;
            border-color: #96386f;
        }

        .calculation-note {
            color: #888;
            font-size: 11px;
        }

        .validation-error {
            color: #dc3545;
            font-size: 12px;
            margin-top: 10px;
        }

        @media(max-width:768px) {
            .page-container { padding: 10px; }
            .payment-card { padding: 12px; }
            .table-responsive { overflow-x: auto; }
        }
    </style>
</head>

<body>
<form id="form1" runat="server">

    <asp:ScriptManager ID="ScriptManager1"
        runat="server" />
    <div class="container-fluid">

    <!-- 1. Payment Requisition Selection -->
    <div class="card mb-3">
        <div class="card-header">
            <h5>Select Approved Payment Requisition</h5>
        </div>

        <div class="card-body">

            <asp:GridView ID="gvPaymentRequisitions"
                runat="server"
                AutoGenerateColumns="False"
                CssClass="table table-bordered table-hover"
                DataKeyNames="PRID"
                EmptyDataText="No outstanding payment requisitions found."
                OnSelectedIndexChanged="gvPaymentRequisitions_SelectedIndexChanged">

                <Columns>
                    <asp:CommandField ShowSelectButton="True"
                        SelectText="Select" />

                    <asp:BoundField DataField="PRNumber"
                        HeaderText="PR Number" />

                    <asp:BoundField DataField="RequisitionDate"
                        HeaderText="Date"
                        DataFormatString="{0:dd-MMM-yyyy}" />

                    <asp:BoundField DataField="PRAmount"
                        HeaderText="PR Amount"
                        DataFormatString="{0:N2}" />

                    <asp:BoundField DataField="SettledAmount"
                        HeaderText="Paid"
                        DataFormatString="{0:N2}" />

                    <asp:BoundField DataField="OutstandingAmount"
                        HeaderText="Outstanding"
                        DataFormatString="{0:N2}" />
                </Columns>

            </asp:GridView>

        </div>
    </div>

    <!-- 2. Selected PR Details -->
    <asp:Panel ID="pnlSettlementDetails"
        runat="server" Visible="false">

       <asp:Repeater ID="rptPRSettlementDetails" runat="server">
    <HeaderTemplate>
        <table class="table table-bordered table-hover">
            <thead>
                <tr>
                    <th>Description</th>
                    <th>Quantity</th>
                    <th>Unit Price</th>
                    <th>PR Amount</th>
                    <th>Previously Settled</th>
                    <th>Outstanding</th>
                    <th>Current Settlement</th>
                </tr>
            </thead>
            <tbody>
    </HeaderTemplate>

    <ItemTemplate>
        <tr>
            <td><%# Eval("Description") %></td>
            <td><%# Eval("Quantity") %></td>
            <td><%# Eval("UnitPrice", "{0:N2}") %></td>
            <td><%# Eval("PRAmount", "{0:N2}") %></td>
            <td><%# Eval("SettledAmount", "{0:N2}") %></td>
            <td>
                <%# Eval("OutstandingAmount", "{0:N2}") %>
            </td>
            <td>
                <asp:HiddenField
                    ID="hdnPRDetailID"
                    runat="server"
                    Value='<%# Eval("PRDetailID") %>' />

                <asp:TextBox
                    ID="txtSettlementAmount"
                    runat="server"
                    CssClass="form-control settlement-amount"
                    Text='<%# Eval("OutstandingAmount", "{0:0.00}") %>'
                    TextMode="Number" />
            </td>
        </tr>
    </ItemTemplate>

    <FooterTemplate>
            </tbody>
        </table>
    </FooterTemplate>
</asp:Repeater>

    </asp:Panel>

</div>
    <div class="page-container">

        <!-- PAGE HEADER -->

        <div class="d-flex justify-content-between align-items-center mb-3">
            <div>
                <div class="page-title">
                    Payment Against Payment Requisition
                </div>
                <small class="text-muted">
                    Process partial or full payments against approved requisitions
                </small>
            </div>

            <asp:Label ID="lblPaymentStatus"
                runat="server"
                CssClass="status-badge status-partial"
                Text="Partially Paid" />
        </div>


        <!-- PR DETAILS -->

        <div class="payment-card">

            <div class="section-title">
                1. Payment Requisition Details
            </div>

            <div class="row g-3">

                <div class="col-md-3">
                    <label class="form-label">Payment Requisition No.</label>

                    <asp:DropDownList ID="ddlPR"
                        runat="server"
                        ClientIDMode="Static"
                        CssClass="form-select"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="ddlPR_SelectedIndexChanged">

                        <asp:ListItem Value="">Select PR</asp:ListItem>
                        <asp:ListItem Value="125">
                            PR-00125
                        </asp:ListItem>

                    </asp:DropDownList>
                    <asp:HiddenField ID="hfPRID" runat="server" />
                </div>

                <div class="col-md-3">
                    <label class="form-label">Payee</label>

                    <asp:TextBox ID="txtPayee"
                        runat="server"
                        ClientIDMode="Static"
                        CssClass="form-control"
                        ReadOnly="true"
                        Text="Auditor" />
                </div>

                <div class="col-md-2">
                    <label class="form-label">PR Date</label>

                    <asp:TextBox ID="txtPRDate"
                        runat="server"
                        CssClass="form-control"
                        ReadOnly="true"
                        Text="21-Nov-2026" />
                </div>

                <div class="col-md-2">
                    <label class="form-label">Currency</label>

                    <asp:TextBox ID="txtCurrency"
                        runat="server"
                        CssClass="form-control"
                        ReadOnly="true"
                        Text="IDR" />
                </div>

                <div class="col-md-2">
                    <label class="form-label">Payment Date</label>

                    <asp:TextBox ID="txtPaymentDate"
                        runat="server"
                        TextMode="Date"
                        CssClass="form-control" />
                </div>

            </div>

            <hr />

            <div class="row g-3">

                <div class="col-md-3">
                    <div class="summary-box">
                        <div class="summary-label">Approved PR Amount</div>
                        <div class="summary-value" id="spnPRAmount">
                            5,000.00
                        </div>
                    </div>
                </div>

                <div class="col-md-3">
                    <div class="summary-box">
                        <div class="summary-label">Previously Settled</div>
                        <div class="summary-value text-green" id="spnPrevious">
                            0.00
                        </div>
                    </div>
                </div>

                <div class="col-md-3">
                    <div class="summary-box">
                        <div class="summary-label">Current Balance</div>
                        <div class="summary-value text-orange" id="spnBalance">
                            5,000.00
                        </div>
                    </div>
                </div>

                <div class="col-md-3">
                    <div class="summary-box">
                        <div class="summary-label">Payment Status</div>
                        <div class="summary-value text-purple"
                            id="spnStatus">Unpaid</div>
                    </div>
                </div>

            </div>

            <div class="mt-3 payment-progress">
                <div id="progressBar"
                    class="payment-progress-bar"></div>
            </div>

        </div>


        <!-- LINE ITEM ALLOCATION -->

        <div class="payment-card">

            <div class="section-title">
                2. Allocate Payment Against PR Line Items
            </div>

            <div class="row mb-3">
                <div class="col-md-4">
    <label class="form-label">
        Gross Settlement Amount
    </label>

    <asp:TextBox ID="txtGrossSettlement"
        runat="server"
        ClientIDMode="Static"
        CssClass="form-control"
        Text="4000"
        TextMode="Number"
        step="0.01" />
</div>
                <div class="col-md-4">
                    <label class="form-label">
                        Allocation Method
                    </label>

                    <asp:DropDownList ID="ddlAllocationMethod"
                        runat="server"
                        ClientIDMode="Static"
                        CssClass="form-select">

                        <asp:ListItem Value="Proportional">
                            Proportional Distribution
                        </asp:ListItem>

                        <asp:ListItem Value="FIFO">
                            FIFO Distribution
                        </asp:ListItem>

                        <asp:ListItem Value="Manual">
                            Manual Allocation
                        </asp:ListItem>

                    </asp:DropDownList>
                </div>

                <div class="col-md-4 d-flex align-items-end">

                    <button type="button"
                        class="btn btn-outline-primary"
                        onclick="allocatePayment()">
                        Calculate Allocation
                    </button>

                </div>

                <div class="col-md-4 text-end">
                    <div class="calculation-note mt-4">
                        Allocations must equal gross settlement amount.
                    </div>
                </div>

            </div>

            <div class="table-responsive">

                <table class="table table-bordered"
                    id="tblAllocation">

                    <thead>
                        <tr>
                            <th>PR Item</th>
                            <th class="text-end">Original Amount</th>
                            <th class="text-end">Previously Settled</th>
                            <th class="text-end">Outstanding</th>
                            <th class="text-end">Current Settlement</th>
                            <th class="text-end">Balance After Payment</th>
                        </tr>
                    </thead>

                    <tbody>

                        <tr data-original="2000" data-previous="0">
                            <td>Auditor Fee</td>
                            <td class="text-end">2,000.00</td>
                            <td class="text-end">0.00</td>
                            <td class="text-end">2,000.00</td>
                            <td>
                                <input type="number"
                                    class="form-control amount-input allocation"
                                    value="1600"
                                    min="0"
                                    step="0.01" />
                            </td>
                            <td class="text-end balance-after">400.00</td>
                        </tr>

                        <tr data-original="1000" data-previous="0">
                            <td>Travel</td>
                            <td class="text-end">1,000.00</td>
                            <td class="text-end">0.00</td>
                            <td class="text-end">1,000.00</td>
                            <td>
                                <input type="number"
                                    class="form-control amount-input allocation"
                                    value="800"
                                    min="0"
                                    step="0.01" />
                            </td>
                            <td class="text-end balance-after">200.00</td>
                        </tr>

                        <tr data-original="800" data-previous="0">
                            <td>Accommodation</td>
                            <td class="text-end">800.00</td>
                            <td class="text-end">0.00</td>
                            <td class="text-end">800.00</td>
                            <td>
                                <input type="number"
                                    class="form-control amount-input allocation"
                                    value="640"
                                    min="0"
                                    step="0.01" />
                            </td>
                            <td class="text-end balance-after">160.00</td>
                        </tr>

                        <tr data-original="700" data-previous="0">
                            <td>Documentation</td>
                            <td class="text-end">700.00</td>
                            <td class="text-end">0.00</td>
                            <td class="text-end">700.00</td>
                            <td>
                                <input type="number"
                                    class="form-control amount-input allocation"
                                    value="560"
                                    min="0"
                                    step="0.01" />
                            </td>
                            <td class="text-end balance-after">140.00</td>
                        </tr>

                        <tr data-original="500" data-previous="0">
                            <td>Other</td>
                            <td class="text-end">500.00</td>
                            <td class="text-end">0.00</td>
                            <td class="text-end">500.00</td>
                            <td>
                                <input type="number"
                                    class="form-control amount-input allocation"
                                    value="400"
                                    min="0"
                                    step="0.01" />
                            </td>
                            <td class="text-end balance-after">100.00</td>
                        </tr>

                    </tbody>

                    <tfoot>
                        <tr class="total-row">
                            <td>Total</td>
                            <td class="text-end" id="totalOriginal">
                                5,000.00
                            </td>
                            <td class="text-end" id="totalPrevious">
                                0.00
                            </td>
                            <td class="text-end" id="totalOutstanding">
                                5,000.00
                            </td>
                            <td class="text-end" id="totalAllocated">
                                4,000.00
                            </td>
                            <td class="text-end" id="totalRemaining">
                                1,000.00
                            </td>
                        </tr>
                    </tfoot>

                </table>

            </div>

            <asp:HiddenField ID="hdnAllocationData"
                runat="server"
                ClientIDMode="Static" />

            <div id="allocationError"
                class="validation-error"></div>

        </div>


        <!-- WITHHOLDING TAX -->

        <div class="payment-card">

            <div class="section-title">
                3. Withholding Tax and Other Deductions
            </div>

            <div class="table-responsive">

                <table class="table table-bordered"
                    id="tblDeductions">

                    <thead>
                        <tr>
                            <th>Deduction Type</th>
                            <th>Account / COA</th>
                            <th class="text-end">Amount</th>
                        </tr>
                    </thead>

                    <tbody>

                        <tr>
                            <td>
                                <div class="form-check">
                                    <input type="checkbox"
                                        class="form-check-input"
                                        id="chkWithholding"
                                        checked />
                                    <label class="form-check-label"
                                        for="chkWithholding">
                                        Withholding Tax (PPh 21)
                                    </label>
                                </div>
                            </td>

                            <td>
                                <select class="form-select"
                                    id="ddlWithholdingAccount">
                                    <option value="PPh21">
                                        Withholding Tax Payable
                                    </option>
                                </select>
                            </td>

                            <td>
                                <input type="number"
                                    id="txtWithholding"
                                    class="form-control amount-input deduction"
                                    value="50"
                                    min="0"
                                    step="0.01" />
                            </td>
                        </tr>

                        <tr>
                            <td>Other Deductions</td>

                            <td>
                                <select class="form-select"
                                    id="ddlOtherAccount">
                                    <option value="">Select COA</option>
                                </select>
                            </td>

                            <td>
                                <input type="number"
                                    id="txtOtherDeduction"
                                    class="form-control amount-input deduction"
                                    value="0"
                                    min="0"
                                    step="0.01" />
                            </td>
                        </tr>

                    </tbody>

                </table>

            </div>

        </div>


        <!-- BANK DETAILS -->

        <div class="payment-card">

            <div class="section-title">
                4. Bank Payment Details
            </div>

            <div class="row g-3">

                <div class="col-md-4">
                    <label class="form-label">
                        Bank Account
                    </label>

                    <asp:DropDownList ID="ddlBankAccount"
                        runat="server"
                        CssClass="form-select">

                        <asp:ListItem Value="">
                            Select Bank Account
                        </asp:ListItem>

                    </asp:DropDownList>
                </div>

                <div class="col-md-4">
                    <label class="form-label">
                        Bank Charges
                    </label>

                    <input type="number"
                        id="txtBankCharges"
                        class="form-control amount-input"
                        value="25"
                        min="0"
                        step="0.01" />

                </div>

                <div class="col-md-4">
                    <label class="form-label">
                        Bank Transaction Reference
                    </label>

                    <asp:TextBox ID="txtBankReference"
                        runat="server"
                        CssClass="form-control"
                        placeholder="Bank transaction reference" />
                </div>

                <div class="col-md-12">
                    <label class="form-label">Remarks</label>

                    <asp:TextBox ID="txtRemarks"
                        runat="server"
                        CssClass="form-control"
                        TextMode="MultiLine"
                        Rows="2" />
                </div>

            </div>

        </div>


        <!-- PAYMENT SUMMARY -->

        <div class="payment-card">

            <div class="section-title">
                5. Payment Calculation Summary
            </div>

            <div class="row g-3">

                <div class="col-md-6">

                    <table class="table">

                        <tr>
                            <td>Gross PR Settlement</td>
                            <td class="text-end fw-bold"
                                id="sumGross">4,000.00</td>
                        </tr>

                        <tr>
                            <td>Less: Withholding Tax</td>
                            <td class="text-end"
                                id="sumWithholding">50.00</td>
                        </tr>

                        <tr>
                            <td>Less: Other Deductions</td>
                            <td class="text-end"
                                id="sumOther">0.00</td>
                        </tr>

                        <tr class="total-row">
                            <td>Net Payment to Vendor</td>
                            <td class="text-end"
                                id="sumNet">3,950.00</td>
                        </tr>

                        <tr>
                            <td>Add: Bank Charges</td>
                            <td class="text-end"
                                id="sumCharges">25.00</td>
                        </tr>

                    </table>

                </div>

                <div class="col-md-6">

                    <div class="actual-payment-box">

                        <div class="summary-label">
                            Actual Payment Through Bank
                        </div>

                        <div class="actual-payment-amount"
                            id="sumBankPayment">
                            3,975.00
                        </div>

                        <small class="text-muted">
                            Must match the Bank credit entry in the voucher.
                        </small>

                    </div>

                </div>

            </div>

        </div>


        <!-- VOUCHER PREVIEW -->

        <div class="payment-card">

            <div class="section-title">
                6. Accounting Voucher Preview
            </div>

            <div class="table-responsive">

                <table class="table table-bordered"
                    id="tblVoucher">

                    <thead>
                        <tr>
                            <th>Account</th>
                            <th class="text-end">Debit</th>
                            <th class="text-end">Credit</th>
                        </tr>
                    </thead>

                    <tbody>

                        <tr>
                            <td>PR Expense Accounts</td>
                            <td class="text-end" id="vExpense">
                                4,000.00
                            </td>
                            <td class="text-end">-</td>
                        </tr>

                        <tr>
                            <td>Bank Charges Expense</td>
                            <td class="text-end" id="vCharges">
                                25.00
                            </td>
                            <td class="text-end">-</td>
                        </tr>

                        <tr>
                            <td>Withholding Tax Payable</td>
                            <td class="text-end">-</td>
                            <td class="text-end" id="vTax">
                                50.00
                            </td>
                        </tr>

                        <tr>
                            <td>Other Deduction Payable</td>
                            <td class="text-end">-</td>
                            <td class="text-end" id="vOther">
                                0.00
                            </td>
                        </tr>

                        <tr>
                            <td>Bank Account</td>
                            <td class="text-end">-</td>
                            <td class="text-end" id="vBank">
                                3,975.00
                            </td>
                        </tr>

                    </tbody>

                    <tfoot>
                        <tr class="total-row">
                            <td>Total</td>
                            <td class="text-end" id="vTotalDebit">
                                4,025.00
                            </td>
                            <td class="text-end" id="vTotalCredit">
                                4,025.00
                            </td>
                        </tr>
                    </tfoot>

                </table>

            </div>

            <div id="voucherValidation"
                class="text-green fw-bold"></div>

        </div>


        <!-- BUTTONS -->

        <div class="payment-card">

            <div class="d-flex justify-content-between flex-wrap gap-2">

                <asp:Button ID="btnCancel"
                    runat="server"
                    Text="Cancel"
                    CssClass="btn btn-outline-secondary"
                    CausesValidation="false"
                    OnClick="btnCancel_Click" />

                <div class="d-flex gap-2">

                    <asp:Button ID="btnSaveDraft"
                        runat="server"
                        Text="Save Draft"
                        CssClass="btn btn-outline-primary"
                        OnClientClick="return validatePayment();"
                        OnClick="btnSaveDraft_Click" />

                    <asp:Button ID="btnPostVoucher"
                        runat="server"
                        Text="Post Voucher"
                        CssClass="btn btn-primary"
                        OnClientClick="return validatePayment();"
                        OnClick="btnPostVoucher_Click" />

                </div>

            </div>

            <asp:Label ID="lblMessage"
                runat="server"
                EnableViewState="false" />

        </div>

    </div>


    <script src="NewAssets/js/bootstrap.bundle.min.js"></script>

    <script>

        const prAmount = 5000;
        const previousSettlement = 0;

        function numberValue(id) {
            return Math.max(0,
                parseFloat(document.getElementById(id).value) || 0);
        }

        function formatAmount(value) {
            return Number(value).toLocaleString('en-IN', {
                minimumFractionDigits: 2,
                maximumFractionDigits: 2
            });
        }

        function getRows() {
            return Array.from(
                document.querySelectorAll("#tblAllocation tbody tr"));
        }

        function getGross() {
            return getRows().reduce((sum, row) => {
                return sum + (
                    parseFloat(row.querySelector(".allocation").value) || 0
                );
            }, 0);
        }

        function allocatePayment() {

            const rows = getRows();

            const totalOutstanding = rows.reduce((sum, row) => {
                return sum + (
                    parseFloat(row.dataset.original) -
                    parseFloat(row.dataset.previous)
                );
            }, 0);

            const method = document.getElementById(
                "ddlAllocationMethod").value;

            const gross = parseFloat(
                document.getElementById("txtGrossSettlement")
                    ?.value || "0");

            // If a separate gross settlement field is not present,
            // use the current allocation total as the target.
            const target = gross > 0 ? gross : getGross();

            if (target > totalOutstanding) {
                alert("Settlement exceeds outstanding PR amount.");
                return;
            }

            let remaining = target;

            rows.forEach((row, index) => {

                const original = parseFloat(row.dataset.original);
                const previous = parseFloat(row.dataset.previous);
                const outstanding = original - previous;

                let allocation = 0;

                if (method === "FIFO") {

                    allocation = Math.min(
                        outstanding, remaining);

                } else if (method === "Proportional") {

                    if (index === rows.length - 1) {
                        allocation = remaining;
                    } else {
                        allocation = Math.min(
                            outstanding,
                            Math.round(
                                target * outstanding /
                                totalOutstanding * 100
                            ) / 100
                        );
                    }

                } else {
                    return;
                }

                allocation = Math.max(0, allocation);

                row.querySelector(".allocation").value =
                    allocation.toFixed(2);

                remaining = Math.round(
                    (remaining - allocation) * 100) / 100;

            });

            updatePayment();
        }

        function updatePayment() {

            const rows = getRows();

            let originalTotal = 0;
            let previousTotal = 0;
            let outstandingTotal = 0;
            let allocatedTotal = 0;

            const allocations = [];

            rows.forEach(row => {

                const original = parseFloat(row.dataset.original);
                const previous = parseFloat(row.dataset.previous);

                const allocation = parseFloat(
                    row.querySelector(".allocation").value) || 0;

                const outstanding = original - previous;

                const remaining = outstanding - allocation;

                originalTotal += original;
                previousTotal += previous;
                outstandingTotal += outstanding;
                allocatedTotal += allocation;

                row.querySelector(".balance-after").textContent =
                    formatAmount(remaining);

                allocations.push({
                    PRDetailID: row.dataset.detailid || "",
                    Amount: allocation
                });
            });

            const taxEnabled =
                document.getElementById("chkWithholding").checked;

            const withholding = taxEnabled
                ? numberValue("txtWithholding") : 0;

            const other = numberValue("txtOtherDeduction");

            const charges = numberValue("txtBankCharges");

            const gross = allocatedTotal;

            const net = gross - withholding - other;

            const bankPayment = net + charges;

            const remainingPR =
                outstandingTotal - allocatedTotal;

            const totalDebit = gross + charges;

            const totalCredit =
                withholding + other + bankPayment;

            document.getElementById("totalOriginal").textContent =
                formatAmount(originalTotal);

            document.getElementById("totalPrevious").textContent =
                formatAmount(previousTotal);

            document.getElementById("totalOutstanding").textContent =
                formatAmount(outstandingTotal);

            document.getElementById("totalAllocated").textContent =
                formatAmount(allocatedTotal);

            document.getElementById("totalRemaining").textContent =
                formatAmount(remainingPR);

            document.getElementById("spnPRAmount").textContent =
                formatAmount(originalTotal);

            document.getElementById("spnPrevious").textContent =
                formatAmount(previousTotal);

            document.getElementById("spnBalance").textContent =
                formatAmount(remainingPR);

            document.getElementById("spnStatus").textContent =
                remainingPR <= 0.005 ? "Fully Paid" :
                allocatedTotal > 0 ? "Partially Paid" : "Unpaid";

            document.getElementById("progressBar").style.width =
                Math.min(100,
                    ((previousTotal + allocatedTotal) /
                    originalTotal) * 100) + "%";

            document.getElementById("sumGross").textContent =
                formatAmount(gross);

            document.getElementById("sumWithholding").textContent =
                formatAmount(withholding);

            document.getElementById("sumOther").textContent =
                formatAmount(other);

            document.getElementById("sumNet").textContent =
                formatAmount(net);

            document.getElementById("sumCharges").textContent =
                formatAmount(charges);

            document.getElementById("sumBankPayment").textContent =
                formatAmount(bankPayment);

            document.getElementById("vExpense").textContent =
                formatAmount(gross);

            document.getElementById("vCharges").textContent =
                formatAmount(charges);

            document.getElementById("vTax").textContent =
                formatAmount(withholding);

            document.getElementById("vOther").textContent =
                formatAmount(other);

            document.getElementById("vBank").textContent =
                formatAmount(bankPayment);

            document.getElementById("vTotalDebit").textContent =
                formatAmount(totalDebit);

            document.getElementById("vTotalCredit").textContent =
                formatAmount(totalCredit);

            const error = document.getElementById("allocationError");

            if (allocatedTotal > outstandingTotal + 0.005) {
                error.textContent =
                    "Payment allocation exceeds PR outstanding balance.";
            } else if (withholding + other > gross + 0.005) {
                error.textContent =
                    "Deductions cannot exceed gross settlement.";
            } else if (Math.abs(totalDebit - totalCredit) > 0.005) {
                error.textContent =
                    "Voucher debit and credit totals do not match.";
            } else {
                error.textContent = "";
            }

            document.getElementById("hdnAllocationData").value =
                JSON.stringify(allocations);
        }

        function validatePayment() {

            updatePayment();

            const rows = getRows();

            const gross = getGross();

            const withholding =
                document.getElementById("chkWithholding").checked
                ? numberValue("txtWithholding") : 0;

            const other = numberValue("txtOtherDeduction");

            const totalOutstanding = rows.reduce((sum, row) => {
                return sum +
                    parseFloat(row.dataset.original) -
                    parseFloat(row.dataset.previous);
            }, 0);

            const allocationError =
                document.getElementById("allocationError");

            if (gross <= 0) {
                alert("Enter a valid payment allocation.");
                return false;
            }

            if (gross > totalOutstanding + 0.005) {
                alert("Payment exceeds PR outstanding amount.");
                return false;
            }

            if (withholding + other > gross + 0.005) {
                alert("Deductions cannot exceed gross settlement.");
                return false;
            }

            for (let row of rows) {

                const original = parseFloat(row.dataset.original);
                const previous = parseFloat(row.dataset.previous);

                const allocation = parseFloat(
                    row.querySelector(".allocation").value) || 0;

                if (allocation < 0 ||
                    allocation > original - previous + 0.005) {

                    alert("Invalid allocation against PR line item.");
                    return false;
                }
            }

            const allocationSum = rows.reduce((sum, row) => {
                return sum +
                    (parseFloat(
                        row.querySelector(".allocation").value) || 0);
            }, 0);

            if (Math.abs(allocationSum - gross) > 0.005) {
                alert("Allocation total does not match gross settlement.");
                return false;
            }

            if (allocationError.textContent !== "") {
                alert(allocationError.textContent);
                return false;
            }

            if (numberValue("txtBankCharges") < 0) {
                return false;
            }

            return true;
        }

        document.addEventListener("input", function (e) {

            if (e.target.matches(
                ".allocation, .deduction, #txtBankCharges")) {
                updatePayment();
            }

        });

        document.addEventListener("change", function (e) {

            if (e.target.id === "chkWithholding") {
                updatePayment();
            }

        });

        document.addEventListener("DOMContentLoaded", function () {

            updatePayment();

        });

        updatePayment();

    </script>

</form>
</body>
</html>
