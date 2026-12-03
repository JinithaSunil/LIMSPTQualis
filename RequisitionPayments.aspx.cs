using DocumentFormat.OpenXml.Math;
using LIMS.DAL;
using PuppeteerSharp.Mobile;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static LIMS.DAL.GLModule;

namespace LIMS
{
    public partial class RequisitionPayments : System.Web.UI.Page
    {
        DAL.GLModule _gl = new GLModule();
        DAL.APModule _ap = new DAL.APModule();
        DAL.Journal _jl = new DAL.Journal();
        DAL.BankingModule _bk = new DAL.BankingModule();
        DAL.CM _cm = new DAL.CM();
        decimal totalAmount = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session.Remove("DT");

                if (Session["prVariables"] != null)
                {
                    //BindRequisition();
                    LoadPayeeDetails();
                    ToggleSaveButton();
                }
                else
                {
                    LoadPayments();
                }
            }
        }
        protected void LoadBanks(DropDownList ddlBank)
        {
            DataTable dt = _cm.GetCOAAccountDetails("Bank");
            if (dt.Rows.Count > 0)
            {
                ddlBank.DataSource = dt;
                ddlBank.DataTextField = "AccountName";
                ddlBank.DataValueField = "AccountID";
                ddlBank.DataBind();
                ddlBank.Items.Insert(0, "Select Bank");
            }
        }
        private void LoadPayments()
        {
            if (Request.QueryString["a"] != null)
            {
                gvPayments.DataSource = _ap.GetPayments(ddlPayeeType.SelectedItem.Text);
                gvPayments.DataBind();
            }
            if (Request.QueryString["e"] != null)
            {
                int EmployeeID = Convert.ToInt32(Session["EmployeeID"].ToString());
                gvPayments.DataSource = _ap.GetPayments(EmployeeID, 1);
                gvPayments.DataBind();
            }

        }
        private void ToggleSaveButton()
        {
            btnSave.Visible = AllRowsHaveRequiredValues();
        }
        private void LoadPayeeDetails()
        {
            _ap.prVar = (APModule.PRVariables)Session["PRVariables"];
            hdPaymentRequisitionID.Value = _ap.prVar.PaymentRequisitionID;
            LoadPaymentInformation(Convert.ToInt32(hdPaymentRequisitionID.Value));
            if (radOption.SelectedItem.ToString() == "Single")
            {
                txtReference.Text = "Accounts Payable — " + _ap.prVar.PayeeName + " - " + _ap.prVar.PaymentRequisitionNumber + " — " + _ap.prVar.RequisitionDate.ToString("yyyy-MM-dd");
            }
            else
            {
                txtReference.Text = "Accounts Payable — " + _ap.prVar.PayeeName + " - " + _ap.prVar.RequisitionDate.ToString("yyyy-MM-dd");
            }
            ddlPayeeType.SelectedValue = "Employee";
            BindPayee();
            ddlPayee.ClearSelection();
            ddlPayee.Items.FindByText(_ap.prVar.PayeeName).Selected = true;
            hdPayeeID.Value = ddlPayee.SelectedValue;
            BindPaymentRequisitions();
            ddlPaymentRequisition.ClearSelection();
            ddlPaymentRequisition.Items.FindByText(_ap.prVar.PaymentRequisitionNumber).Selected = true;
            txtDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            ddlPaymentRequisition.Items.FindByText(_ap.prVar.PaymentRequisitionNumber);
            ddlPaymentRequisition.Enabled = false;
            //txtTotalAmount.Text = _ap.prVar.TotalAmount.ToString();
            //txtAmountPaid.Text = _ap.prVar.PrevAmountPaid.ToString();
            //txtPayAmount.Text = (_ap.prVar.TotalAmount - _ap.prVar.PrevAmountPaid).ToString("0.00");
            //txtBalance.Text = (_ap.prVar.TotalAmount - _ap.prVar.PrevAmountPaid).ToString("0.00");
            BindDetails();
        }


        protected void BindDetails()
        {
            DataTable dtPRDetails = _ap.GetRequisitionPayment(Convert.ToInt32(hdPaymentRequisitionID.Value));
            if (dtPRDetails.Columns.Count == 0)
            {
                dtPRDetails.Columns.Add("COAAccountIDDr", typeof(int));
                dtPRDetails.Columns.Add("COAAccountCode", typeof(string));
                dtPRDetails.Columns.Add("COAAccountNameDr", typeof(string));
                dtPRDetails.Columns.Add("COAAccountIDCr", typeof(int));
                dtPRDetails.Columns.Add("COAAccountCodeCr", typeof(string));
                dtPRDetails.Columns.Add("COAAccountNameCr", typeof(string));
                dtPRDetails.Columns.Add("BankAccountCode", typeof(string));
                dtPRDetails.Columns.Add("Amount", typeof(decimal));
                dtPRDetails.Columns.Add("ID", typeof(int));
                dtPRDetails.Columns.Add("PaymentDescription", typeof(string));
            }
            Session["GridData"] = dtPRDetails;
        }



        protected void ddlPayeeType_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindPayee();
        }
        protected void BindPayee()
        {
            if (ddlPayeeType.SelectedItem.ToString() == "Employee")
            {
                ddlPayee.DataSource = _ap.GetEmployees();
                ddlPayee.DataTextField = "EmployeeName";
                ddlPayee.DataValueField = "ID";
                ddlPayee.DataBind();
                ddlPayee.Items.Insert(0, "Select Payee");
            }
        }

        protected void BindPaymentRequisitions()
        {
            ViewState.Clear();
            DataTable dtPR = _ap.GetEmployeePaymentRequisition(hdPayeeID.Value);
            if (dtPR.Rows.Count > 0)
            {
                ddlPaymentRequisition.DataSource = dtPR;
                ddlPaymentRequisition.DataTextField = "RequisitionNumber";
                ddlPaymentRequisition.DataValueField = "PaymentRequisitionID";
                ddlPaymentRequisition.DataBind();
                ddlPaymentRequisition.Items.Insert(0, "Select Payment Requisition");
                ViewState["PaymentRequisition"] = dtPR;
            }
            else
            {
                ddlPaymentRequisition.DataSource = null;
                ddlPaymentRequisition.DataBind();
            }
        }
        private bool AllRowsHaveRequiredValues()
        {
            //DataTable dt = Session["GridData"] as DataTable;

            //if (dt == null || dt.Rows.Count == 0)
            //    return false;

            //decimal diff = 0;
            //if (txtDifference.Text != "")
            //{
            //    diff = Convert.ToDecimal(txtDifference.Text);
            //}
            return true;
        }

        protected void gvPaymentRequisition_RowDataBound(
                        object sender,
                        GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow)
                return;

            HiddenField hf =
                e.Row.FindControl(
                    "hfPaymentRequisitionDetailsID")
                as HiddenField;

            if (hf == null)
                return;

            long detailsID;

            if (!long.TryParse(
                hf.Value,
                out detailsID))
                return;

            GridView gvJournal =
                e.Row.FindControl("gvLineJournal")
                as GridView;

            Panel pnlJournal =
                e.Row.FindControl("pnlLineJournal")
                as Panel;

            if (gvJournal == null)
                return;

            object openID =
                Session["OpenJournalDetailsID"];

            if (openID == null)
                return;

            long openDetailsID;

            if (!long.TryParse(
                openID.ToString(),
                out openDetailsID))
                return;

            if (detailsID != openDetailsID)
                return;

            DataTable dtJournal =
                Session["Journal_" + detailsID]
                as DataTable;

            if (dtJournal == null)
                return;

            gvJournal.DataSource = dtJournal;
            gvJournal.DataBind();

            if (pnlJournal != null)
                pnlJournal.Visible = true;
        }


        protected void gvPayment_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            DataTable dt = Session["GridData"] as DataTable;

            if (dt != null)
            {
                // Delete the row using the GridView row index
                dt.Rows.RemoveAt(e.RowIndex);

                // Accept changes (optional)
                dt.AcceptChanges();

                // Save back to Session
                Session["GridData"] = dt;
            }
        }

        protected void txtPayAmount_TextChanged(object sender, EventArgs e)
        {
            //CalculatePaymentAmounts();
            CalculatePaymentSummary();
        }

        protected void ddlPaymentRequisition_SelectedIndexChanged(object sender, EventArgs e)
        {
            int paymentRequisitionID = Convert.ToInt32(ddlPaymentRequisition.SelectedValue);

            // LoadPaymentInformation(paymentRequisitionID);

            //LoadPaymentRequisitionItems(paymentRequisitionID);
        }
        private void LoadPaymentInformation(int paymentRequisitionID)
        {
            DataTable dt = _cm.GetPaymentRequisition(paymentRequisitionID);

            if (dt.Rows.Count == 0)
                return;

            DataRow dr = dt.Rows[0];

            ddlPayeeType.SelectedValue = dr["PayeeType"].ToString();

            hdPayeeID.Value = dr["PayeeID"].ToString();

            ddlPayee.SelectedValue = dr["PayeeID"].ToString();

            txtReference.Text = dr["ReferenceNo"].ToString();

            txtTotalAmount.Text = Convert.ToDecimal(dr["TotalAmount"]).ToString("N2");

            txtAmountPaid.Text = Convert.ToDecimal(dr["AmountPaid"]).ToString("N2");

            hdBalance.Value = Convert.ToDecimal(dr["BalanceAmount"]).ToString("N2");

            // Default payment amount = remaining balance
            txtTotalDebit.Text = hdBalance.Value;

            txtTotalCredit.Text = "0.00";

            //txtNotes.Text = dr["Notes"].ToString();
        }
        //private void LoadPaymentRequisitionItems(int paymentRequisitionID)
        //{
        //    DataTable dt = _cm.GetPaymentRequisitionDetails(paymentRequisitionID);

        //    gvPaymentRequisition.DataSource = dt;
        //    gvPaymentRequisition.DataBind();
        //}


        private void GenerateJournal(
    int templateID,
    DataRow requisitionLine,
    DataTable dtJournal)
        {
            // Your requisition line appears to use TotalPrice
            decimal amount = GetDecimal(requisitionLine, "TotalPrice");

            decimal bankCharge =
                GetDecimal(requisitionLine, "BankCharge");

            decimal withholdingTax =
                GetDecimal(requisitionLine, "WithholdingTax");

            int HWHT = withholdingTax > 0 ? 1 : 0;

            decimal netAmount =
                amount + bankCharge - withholdingTax;

            System.Diagnostics.Debug.WriteLine(
                $"TemplateID={templateID}, " +
                $"Amount={amount}, " +
                $"BankCharge={bankCharge}, " +
                $"WHT={withholdingTax}, " +
                $"HWHT={HWHT}");

            // Get template lines
            DataTable dtTemplate =
                _cm.GetJournalTemplateDetails(templateID);

            if (dtTemplate == null || dtTemplate.Rows.Count == 0)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"NO TEMPLATE DETAILS FOUND FOR TemplateID={templateID}");

                return;
            }

            System.Diagnostics.Debug.WriteLine(
                $"Template rows = {dtTemplate.Rows.Count}");

            int requisitionLineID =
                Convert.ToInt32(
                    requisitionLine["PaymentRequisitionDetailsID"]);

            foreach (DataRow templateRow in dtTemplate.Rows)
            {
                string entryType =
                    templateRow["EntryType"].ToString().Trim();

                int accountID =
                    Convert.ToInt32(templateRow["AccountID"]);

                int sequenceNo =
                    Convert.ToInt32(templateRow["SequenceNo"]);

                string amountType =
                    templateRow["AmountTypeName"]
                        .ToString()
                        .Trim()
                        .ToUpper();

                int templateHWHT = 0;

                if (dtTemplate.Columns.Contains("HWHT") &&
                    templateRow["HWHT"] != DBNull.Value)
                {
                    templateHWHT =
                        Convert.ToInt32(templateRow["HWHT"]);
                }

                // Skip WHT lines when there is no withholding tax
                if (templateHWHT == 1 && HWHT == 0)
                    continue;

                decimal journalAmount = 0;

                switch (amountType)
                {
                    case "AMOUNT":
                    case "TOTALAMOUNT":
                    case "GROSSAMOUNT":
                        journalAmount = amount;
                        break;

                    case "BANKCHARGE":
                        journalAmount = bankCharge;
                        break;

                    case "WITHHOLDINGTAX":
                    case "WHT":
                    case "TAX":
                        journalAmount = withholdingTax;
                        break;

                    case "NETAMOUNT":
                    case "NETPAYMENT":
                        journalAmount = netAmount;
                        break;
                }

                System.Diagnostics.Debug.WriteLine(
                    $"Seq={sequenceNo}, " +
                    $"DrCr={entryType}, " +
                    $"AccountID={accountID}, " +
                    $"AmountType={amountType}, " +
                    $"Amount={journalAmount}");

                // Don't add zero-value lines
                if (journalAmount <= 0)
                    continue;

                DataTable dtAccount =
                    _cm.GetCOAAccountDetails(accountID);

                string accountCode = "";
                string accountName = "";

                if (dtAccount != null &&
                    dtAccount.Rows.Count > 0)
                {
                    accountCode =
                        dtAccount.Rows[0]["AccountCode"].ToString();

                    accountName =
                        dtAccount.Rows[0]["AccountName"].ToString();
                }

                DataRow journalRow =
                    dtJournal.NewRow();

                journalRow["PaymentRequisitionDetailsID"] =
                    requisitionLineID;

                journalRow["SequenceNo"] =
                    sequenceNo;

                journalRow["EntryType"] =
                    entryType;

                journalRow["AccountID"] =
                    accountID;

                journalRow["AccountCode"] =
                    accountCode;

                journalRow["AccountName"] =
                    accountName;

                journalRow["Description"] =
                    dtTemplate.Columns.Contains("Description") &&
                    templateRow["Description"] != DBNull.Value
                        ? templateRow["Description"].ToString()
                        : "";

                if (entryType.Equals(
                    "Dr",
                    StringComparison.OrdinalIgnoreCase))
                {
                    journalRow["Debit"] = journalAmount;
                    journalRow["Credit"] = 0m;
                }
                else if (entryType.Equals(
                    "Cr",
                    StringComparison.OrdinalIgnoreCase))
                {
                    journalRow["Debit"] = 0m;
                    journalRow["Credit"] = journalAmount;
                }
                else
                {
                    continue;
                }

                dtJournal.Rows.Add(journalRow);
            }
        }
        private decimal GetDecimal(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName))
                return 0;

            if (row[columnName] == DBNull.Value)
                return 0;

            decimal value;

            if (decimal.TryParse(
                row[columnName].ToString(),
                out value))
            {
                return value;
            }

            return 0;
        }

        private DataTable CreateJournalTable()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("JournalID", typeof(int));
            dt.Columns.Add("SequenceNo", typeof(int));

            dt.Columns.Add("EntryType", typeof(string));      // D / C

            dt.Columns.Add("AccountID", typeof(int));
            dt.Columns.Add("AccountCode", typeof(string));
            dt.Columns.Add("AccountName", typeof(string));

            dt.Columns.Add("Description", typeof(string));

            dt.Columns.Add("AmountType", typeof(string));     // PAYMENT,BANKCHARGE,WHT,BALANCE
            dt.Columns.Add("Amount", typeof(decimal));

            dt.Columns.Add("BankID", typeof(int));
            dt.Columns.Add("BankName", typeof(string));

            dt.Columns.Add("IsBankAccount", typeof(bool));
            dt.Columns.Add("IsEditable", typeof(bool));

            dt.Columns.Add("CostCenterID", typeof(int));
            dt.Columns.Add("ProjectID", typeof(int));

            return dt;
        }
        protected void btnSaveDraft_Click(object sender, EventArgs e)
        {

        }
        protected void gvPaymentRequisition_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            long detailsID;

            if (!long.TryParse(e.CommandArgument.ToString(), out detailsID))
            {
                return;
            }

            if (e.CommandName.Equals("Journal", StringComparison.OrdinalIgnoreCase))
            {
                int requisitionLineID;

                if (!int.TryParse(e.CommandArgument.ToString(), out requisitionLineID))
                {
                    return;
                }

                // Find the row that was clicked
                GridViewRow row =
                    (GridViewRow)((Control)e.CommandSource).NamingContainer;

                // Find controls inside that row
                Panel pnlLineJournal =
                    (Panel)row.FindControl("pnlLineJournal");

                GridView gvLineJournal =
                    (GridView)row.FindControl("gvLineJournal");

                Label lblLineDebit =
                    (Label)row.FindControl("lblLineDebit");

                Label lblLineCredit =
                    (Label)row.FindControl("lblLineCredit");

                Label lblLineDifference =
                    (Label)row.FindControl("lblLineDifference");

                if (pnlLineJournal == null ||
                    gvLineJournal == null)
                    return;

                // Get requisition line
                DataTable dtLine =
                    _cm.GetPaymentRequisitionLine(requisitionLineID);

                if (dtLine == null ||
                    dtLine.Rows.Count == 0)
                    return;

                DataRow dr = dtLine.Rows[0];

                // Withholding Tax
                decimal withholdingTax =
                    GetDecimal(dr, "WithholdingTax");

                int hasWithholdingTax =
                    withholdingTax > 0 ? 1 : 0;

                // Payee Type
                string payeeType = "Vendor";//dr["PayeeType"].ToString();

                // Get accounting template
                int templateID =
                    _cm.GetTemplateID(
                        "Payment",
                        payeeType,
                        hasWithholdingTax);

                if (templateID <= 0)
                {
                    lblLineDifference.Text =
                        "Template not found";

                    pnlLineJournal.Visible = true;
                    return;
                }

                // Create journal table
                DataTable dtJournal = CreateJournalTable();

                // Generate journal entries
                GenerateJournal(
                    templateID,
                    dr,
                    dtJournal);

                Session["OpenJournalDetailsID"] = requisitionLineID;
                Session["Journal_" + requisitionLineID] = dtJournal;

                // Bind journal for THIS requisition line
                gvLineJournal.DataSource = dtJournal;
                gvLineJournal.DataBind();

                // Calculate totals
                decimal debit = 0;
                decimal credit = 0;

                foreach (DataRow jr in dtJournal.Rows)
                {
                    debit += GetDecimal(jr, "Debit");
                    credit += GetDecimal(jr, "Credit");
                }

                decimal difference = debit - credit;

                lblLineDebit.Text =
                    debit.ToString("N2");

                lblLineCredit.Text =
                    credit.ToString("N2");

                lblLineDifference.Text =
                    difference.ToString("N2");

                lblLineDifference.ForeColor =
                    difference == 0
                        ? System.Drawing.Color.Green
                        : System.Drawing.Color.Red;



                // Change button text
                LinkButton lnkJournal =
                    (LinkButton)row.FindControl("lnkJournal");

                // Show journal
                if (pnlLineJournal.Visible)
                {
                    pnlLineJournal.Visible = false;
                    lnkJournal.Text = "View Journal";
                }
                else
                {
                    pnlLineJournal.Visible = true;
                    lnkJournal.Text = "Hide Journal";
                }
                //if (lnkJournal != null)
                //    lnkJournal.Text = "Hide Journal";
            }
            if (e.CommandName == "AddJournal")
            {
                // AddJournalLine(detailsID);
            }

        }
        protected void gvLineJournal_RowCommand(
                        object sender,
                        GridViewCommandEventArgs e)
        {
            try
            {
                // Get the clicked journal row
                LinkButton btn =
                    e.CommandSource as LinkButton;

                if (btn == null)
                    return;

                GridViewRow journalRow =
                    btn.NamingContainer as GridViewRow;

                if (journalRow == null)
                    return;

                // Get the nested GridView
                GridView gvJournal =
                    sender as GridView;

                if (gvJournal == null)
                    return;

                // Get the parent Payment Requisition row
                GridViewRow paymentRow =
                    gvJournal.NamingContainer as GridViewRow;

                if (paymentRow == null)
                    return;
                // Get PaymentRequisitionDetailsID
                HiddenField hfDetailsID =
                    paymentRow.FindControl(
                        "hfPaymentRequisitionDetailsID")
                    as HiddenField;

                if (hfDetailsID == null)
                {
                    lblMessage.Text =
                        "Payment Requisition Details ID not found.";

                    lblMessage.Visible = true;
                    return;
                }

                long detailsID;

                if (!long.TryParse(
                    hfDetailsID.Value,
                    out detailsID))
                {
                    // Save the complete journal for this requisition
                    //SaveJournal(detailsID);
                }
                if (e.CommandName == "SaveJournal")
                {
                    long journalLineID;

                    if (!long.TryParse(
                        Convert.ToString(e.CommandArgument),
                        out journalLineID))
                    {
                        lblMessage.Text = "Invalid Journal Line ID.";
                        lblMessage.Visible = true;
                        return;
                    }

                    // Save the complete journal for this requisition
                    // SaveJournal(detailsID);
                }
                else if (e.CommandName == "DeleteJournal")
                {
                    long journalLineID;

                    if (!long.TryParse(
                        Convert.ToString(e.CommandArgument),
                        out journalLineID))
                    {
                        return;
                    }

                    _cm.DeleteJournalLine(journalLineID);

                    BindLineJournal(
                        gvJournal,
                        detailsID);
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text =
                    "Journal operation failed: " +
                    ex.Message;

                lblMessage.Visible = true;
            }
        }
        private void BindLineJournal(GridView gvLineJournal, long detailsID)
        {
            DataTable dt = _cm.GetJournalLines(detailsID);

            gvLineJournal.DataSource = dt;
            gvLineJournal.DataBind();
        }
        protected void gvLineJournal_RowDataBound(
                object sender,
                GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow)
                return;

            DropDownList ddl =
                (DropDownList)e.Row.FindControl("ddlAccount");

            if (ddl == null)
                return;

            //BindCOA(ddl);

            DataRowView row =
                (DataRowView)e.Row.DataItem;

            if (row.DataView.Table.Columns.Contains("AccountID"))
            {
                string accountID =
                    row["AccountID"].ToString();

                if (ddl.Items.FindByValue(accountID) != null)
                {
                    ddl.SelectedValue = accountID;
                }
            }
        }

        private void BindCOA(DropDownList ddl, string accountType)
        {
            if (ddl == null)
                return;

            DataTable dt = _gl.GetCOA(accountType);
            if (dt == null)
                dt = new DataTable();

            if (!dt.Columns.Contains("DisplayText"))
                dt.Columns.Add("DisplayText", typeof(string));

            string accountIdColumn = null;
            foreach (DataColumn column in dt.Columns)
            {
                if (string.Equals(column.ColumnName, "AccountID", StringComparison.OrdinalIgnoreCase))
                {
                    accountIdColumn = column.ColumnName;
                    break;
                }
            }

            if (accountIdColumn == null)
            {
                dt.Columns.Add("AccountID", typeof(int));
                accountIdColumn = "AccountID";

                foreach (DataRow row in dt.Rows)
                {
                    if (dt.Columns.Contains("ID"))
                        row[accountIdColumn] = row["ID"];
                }
            }

            foreach (DataRow row in dt.Rows)
            {
                string code = dt.Columns.Contains("AccountCode")
                    ? Convert.ToString(row["AccountCode"])
                    : "";
                string name = dt.Columns.Contains("AccountName")
                    ? Convert.ToString(row["AccountName"])
                    : "";

                row["DisplayText"] = code + " - " + name;
            }

            ddl.DataSource = dt;
            ddl.DataTextField = "DisplayText";
            ddl.DataValueField = accountIdColumn;
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("-- Select Account --", ""));
        }

        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;
            lblMessage.Visible = true;

            if (type == "success")
            {
                lblMessage.CssClass = "alert alert-success";
            }
            else if (type == "danger")
            {
                lblMessage.CssClass = "alert alert-danger";
            }
            else if (type == "warning")
            {
                lblMessage.CssClass = "alert alert-warning";
            }
            else
            {
                lblMessage.CssClass = "alert alert-info";
            }
        }
        protected void btnSaveJournal_Click(object sender, EventArgs e)
        {
            long detailsID = 0;

            Button btn = sender as Button;

            if (btn == null)
                return;

            GridViewRow paymentRow =
                btn.NamingContainer as GridViewRow;

            if (paymentRow == null)
                return;

            HiddenField hf =
                paymentRow.FindControl(
                    "hfPaymentRequisitionDetailsID")
                as HiddenField;

            if (hf == null ||
                !long.TryParse(hf.Value, out detailsID))
            {
                ShowMessage(
                    "Payment Requisition Details ID not found.",
                    "danger");

                return;
            }

            //SaveJournal(detailsID);
        }
        protected void lnkSaveJournal_Click(
     object sender,
     EventArgs e)
        {
            try
            {
                LinkButton btn =
                    sender as LinkButton;

                if (btn == null)
                    return;

                long detailsID;

                if (!long.TryParse(
                    btn.CommandArgument,
                    out detailsID))
                {
                    ShowMessage(
                        "Invalid Payment Requisition Details ID.",
                        "danger");

                    return;
                }

                //SaveJournal(detailsID);
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Unable to save journal: " + ex.Message,
                    "danger");
            }
        }

        // Each requisition keeps its own paired debit/credit lines in ViewState.
        private DataTable CreateDebitCreditLines()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("DebitCOAID", typeof(string));
            dt.Columns.Add("DebitAmount", typeof(decimal));
            dt.Columns.Add("CreditCOAID", typeof(string));
            dt.Columns.Add("CreditAmount", typeof(decimal));
            return dt;
        }

        private string GetDebitCreditViewStateKey(string requisitionID)
        {
            return "DebitCreditLines_" + requisitionID;
        }

        private DataTable CreateInitialDebitCreditLines(decimal remainingAmount)
        {
            DataTable dt = CreateDebitCreditLines();
            DataRow dr = dt.NewRow();
            dr["DebitCOAID"] = "";
            dr["DebitAmount"] = remainingAmount;
            dr["CreditCOAID"] = "";
            dr["CreditAmount"] = 0m;
            dt.Rows.Add(dr);
            return dt;
        }

        private DataTable GetDebitCreditLines(GridView gvDebitLines)
        {
            DataTable dt = CreateDebitCreditLines();

            if (gvDebitLines == null)
                return dt;

            foreach (GridViewRow row in gvDebitLines.Rows)
            {
                if (row.RowType != DataControlRowType.DataRow)
                    continue;

                DropDownList ddlDebitCOA =
                    row.FindControl("ddlDebitCOA") as DropDownList;
                TextBox txtDebitPayAmount =
                    row.FindControl("txtDebitPayAmount") as TextBox;
                DropDownList ddlCreditCOA =
                    row.FindControl("ddlCreditCOA") as DropDownList;
                TextBox txtCreditPayAmount =
                    row.FindControl("txtCreditPayAmount") as TextBox;

                decimal debitAmount = 0m;
                decimal creditAmount = 0m;

                if (txtDebitPayAmount != null)
                    decimal.TryParse(txtDebitPayAmount.Text.Trim().Replace(",", ""), out debitAmount);

                if (txtCreditPayAmount != null)
                    decimal.TryParse(txtCreditPayAmount.Text.Trim().Replace(",", ""), out creditAmount);

                DataRow dr = dt.NewRow();
                dr["DebitCOAID"] = ddlDebitCOA != null ? ddlDebitCOA.SelectedValue : "";
                dr["DebitAmount"] = debitAmount;
                dr["CreditCOAID"] = ddlCreditCOA != null ? ddlCreditCOA.SelectedValue : "";
                dr["CreditAmount"] = creditAmount;
                dt.Rows.Add(dr);
            }

            return dt;
        }

        private decimal GetRowDecimal(DataRowView row, string columnName)
        {
            if (row == null || row.DataView == null ||
                !row.DataView.Table.Columns.Contains(columnName) ||
                row[columnName] == DBNull.Value)
                return 0m;

            decimal value;
            decimal.TryParse(Convert.ToString(row[columnName]).Replace(",", ""), out value);
            return value;
        }

        private string GetAccountCodeFromText(string displayText)
        {
            if (string.IsNullOrWhiteSpace(displayText))
                return "";

            int separator = displayText.IndexOf(" - ", StringComparison.Ordinal);
            return separator >= 0 ? displayText.Substring(0, separator).Trim() : displayText.Trim();
        }

        private string GetAccountNameFromText(string displayText)
        {
            if (string.IsNullOrWhiteSpace(displayText))
                return "";

            int separator = displayText.IndexOf(" - ", StringComparison.Ordinal);
            return separator >= 0 ? displayText.Substring(separator + 3).Trim() : displayText.Trim();
        }

        private void RebindDebitCreditLines(GridView gvDebitLines, DataTable dt)
        {
            if (gvDebitLines == null)
                return;

            gvDebitLines.DataSource = dt;
            gvDebitLines.DataBind();
        }

        private bool IsDropdownSelected(DropDownList ddl)
        {
            return ddl != null &&
                   ddl.SelectedIndex > 0 &&
                   !string.IsNullOrWhiteSpace(ddl.SelectedValue) &&
                   ddl.SelectedValue != "0";
        }

        private decimal ParseAmount(TextBox txt)
        {
            decimal amount = 0m;
            if (txt != null)
                decimal.TryParse(txt.Text.Trim().Replace(",", ""), out amount);
            return amount;
        }

        private DataTable CreatePaymentJournalTable()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("PaymentDescription", typeof(string));
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("BankAccountCode", typeof(string));

            dt.Columns.Add("COAAccountCode", typeof(string));
            dt.Columns.Add("COAAccountIDDr", typeof(long));
            dt.Columns.Add("COAAccountNameDr", typeof(string));
            dt.Columns.Add("AmountDr", typeof(decimal));

            dt.Columns.Add("COAAccountIDCr", typeof(long));
            dt.Columns.Add("COAAccountCodeCr", typeof(string));
            dt.Columns.Add("COAAccountNameCr", typeof(string));
            dt.Columns.Add("AmountCr", typeof(decimal));

            return dt;
        }


        protected void btnSave_Click1(object sender, EventArgs e)
        {
            DateTime paymentDate = DateTime.Today;

            txtDate.BackColor = Color.Empty;
            txtReference.BackColor = Color.Empty;
            ddlPayee.BackColor = Color.Empty;

            bool headerValid = true;

            if (string.IsNullOrWhiteSpace(txtDate.Text) ||
                !DateTime.TryParse(txtDate.Text, out paymentDate))
            {
                txtDate.BackColor = Color.LightPink;
                headerValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtReference.Text))
            {
                txtReference.BackColor = Color.LightPink;
                headerValid = false;
            }

            if (ddlPayee.SelectedIndex <= 0)
            {
                ddlPayee.BackColor = Color.LightPink;
                headerValid = false;
            }

            if (!headerValid)
            {
                ShowMessage("Please complete the payment header details.", "danger");
                return;
            }

            DataTable dtPaymentJournal = CreatePaymentJournalTable();

            decimal totalDebit = 0m;
            decimal totalCredit = 0m;

            int selectedPRCount = 0;
            List<string> selectedPRNumbers = new List<string>();

            try
            {
                foreach (GridViewRow parentRow in gvPaymentRequisitions.Rows)
                {
                    if (parentRow.RowType != DataControlRowType.DataRow)
                        continue;

                    selectedPRCount++;

                    HiddenField hfPRID =
                        parentRow.FindControl("hfPaymentRequisitionID") as HiddenField;

                    Label lblRequisitionNumber =
                        parentRow.FindControl("lblRequisitionNumber") as Label;

                    DropDownList ddlBank =
                        parentRow.FindControl("ddlBank") as DropDownList;

                    GridView gvDebitLines =
                        parentRow.FindControl("gvDebitLines") as GridView;

                    long paymentRequisitionID;

                    if (hfPRID == null ||
                        !long.TryParse(hfPRID.Value, out paymentRequisitionID))
                    {
                        throw new Exception(
                            "A selected payment requisition has an invalid ID.");
                    }

                    string requisitionNumber =
                        lblRequisitionNumber != null
                            ? lblRequisitionNumber.Text.Trim()
                            : paymentRequisitionID.ToString();

                    if (ddlBank == null || ddlBank.SelectedIndex <= 0)
                    {
                        throw new Exception(
                            "Please select a bank for requisition " +
                            requisitionNumber + ".");
                    }

                    if (gvDebitLines == null || gvDebitLines.Rows.Count == 0)
                    {
                        throw new Exception(
                            "Add at least one debit/credit line for requisition " +
                            requisitionNumber + ".");
                    }

                    string bankAccountCode = ddlBank.SelectedItem.Text;

                    decimal requisitionDebit = 0m;
                    decimal requisitionCredit = 0m;

                    // Read all debit/credit lines for this requisition
                    foreach (GridViewRow lineRow in gvDebitLines.Rows)
                    {
                        if (lineRow.RowType != DataControlRowType.DataRow)
                            continue;

                        DropDownList ddlDebitCOA =
                            lineRow.FindControl("ddlDebitCOA") as DropDownList;

                        TextBox txtDebitPayAmount =
                            lineRow.FindControl("txtDebitPayAmount") as TextBox;

                        DropDownList ddlCreditCOA =
                            lineRow.FindControl("ddlCreditCOA") as DropDownList;

                        TextBox txtCreditPayAmount =
                            lineRow.FindControl("txtCreditPayAmount") as TextBox;

                        decimal amountDr = ParseAmount(txtDebitPayAmount);
                        decimal amountCr = ParseAmount(txtCreditPayAmount);

                        if (!IsDropdownSelected(ddlDebitCOA))
                        {
                            throw new Exception(
                                "Select a Debit COA for requisition " +
                                requisitionNumber + ".");
                        }

                        if (!IsDropdownSelected(ddlCreditCOA))
                        {
                            throw new Exception(
                                "Select a Credit COA for requisition " +
                                requisitionNumber + ".");
                        }

                        if (amountDr <= 0m || amountCr <= 0m)
                        {
                            throw new Exception(
                                "Debit and credit amounts must be greater than zero " +
                                "for every paired line in requisition " +
                                requisitionNumber + ".");
                        }

                        long coaAccountIDDr;
                        long coaAccountIDCr;

                        if (!long.TryParse(
                                ddlDebitCOA.SelectedValue, out coaAccountIDDr) ||
                            !long.TryParse(
                                ddlCreditCOA.SelectedValue, out coaAccountIDCr))
                        {
                            throw new Exception(
                                "Invalid COA selection for requisition " +
                                requisitionNumber + ".");
                        }

                        string debitDisplay = ddlDebitCOA.SelectedItem.Text;
                        string creditDisplay = ddlCreditCOA.SelectedItem.Text;

                        DataRow dr = dtPaymentJournal.NewRow();

                        dr["PaymentDescription"] =
                            "Accounts Payable — " + ddlPayee.SelectedItem.Text +
                            " - " + requisitionNumber +
                            " — " + paymentDate.ToString("yyyy-MM-dd");

                        dr["ID"] = paymentRequisitionID.ToString();
                        dr["BankAccountCode"] = bankAccountCode;

                        dr["COAAccountCode"] =
                            GetAccountCodeFromText(debitDisplay);

                        dr["COAAccountIDDr"] = coaAccountIDDr;
                        dr["COAAccountNameDr"] =
                            GetAccountNameFromText(debitDisplay);

                        dr["AmountDr"] = amountDr;

                        dr["COAAccountIDCr"] = coaAccountIDCr;

                        dr["COAAccountCodeCr"] =
                            GetAccountCodeFromText(creditDisplay);

                        dr["COAAccountNameCr"] =
                            GetAccountNameFromText(creditDisplay);

                        dr["AmountCr"] = amountCr;

                        dtPaymentJournal.Rows.Add(dr);

                        requisitionDebit += amountDr;
                        requisitionCredit += amountCr;
                    }

                    // Get requisition total and previously paid amount
                    Label lblPRTotal =
                        parentRow.FindControl("lblTotalAmount") as Label;

                    Label lblPRPaid =
                        parentRow.FindControl("lblAmountPaid") as Label;

                    if (lblPRTotal == null || lblPRPaid == null)
                    {
                        throw new Exception(
                            "Unable to retrieve requisition amount details for " +
                            requisitionNumber + ".");
                    }

                    decimal prTotalAmount = 0m;
                    decimal prAlreadyPaid = 0m;

                    if (!decimal.TryParse(
                        lblPRTotal.Text.Trim().Replace(",", ""),
                        out prTotalAmount))
                    {
                        throw new Exception(
                            "Invalid requisition total for " + requisitionNumber + ".");
                    }

                    if (!decimal.TryParse(
                        lblPRPaid.Text.Trim().Replace(",", ""),
                        out prAlreadyPaid))
                    {
                        throw new Exception(
                            "Invalid amount paid for requisition " +
                            requisitionNumber + ".");
                    }

                    // Calculate outstanding requisition amount
                    decimal prOutstanding =
                        Math.Max(0m, prTotalAmount - prAlreadyPaid);

                    //// 1. Debit and Credit must balance
                    //if (Math.Round(requisitionDebit, 2) !=
                    //    Math.Round(requisitionCredit, 2))
                    //{
                    //    throw new Exception(
                    //        "Debit and credit totals do not match for requisition " +
                    //        requisitionNumber + ". Debit: " +
                    //        requisitionDebit.ToString("N2") +
                    //        ", Credit: " +
                    //        requisitionCredit.ToString("N2") + ".");
                    //}

                    //// 2. Total Debit must equal the outstanding PR amount
                    //if (Math.Round(requisitionDebit, 2) !=
                    //    Math.Round(prOutstanding, 2))
                    //{
                    //    throw new Exception(
                    //        "Total Debit must equal the outstanding requisition " +
                    //        "amount for " + requisitionNumber +
                    //        ". Required: " + prOutstanding.ToString("N2") +
                    //        ", Entered: " + requisitionDebit.ToString("N2") + ".");
                    //}

                    // 3. Total Credit must equal the outstanding PR amount
                    if (Math.Round(requisitionDebit + requisitionCredit, 2) !=
                        Math.Round(prOutstanding, 2))
                    {
                        throw new Exception(
                            "Total of Debit and Credit must equal the outstanding requisition " +
                            "amount for " + requisitionNumber +
                            ". Required: " + prOutstanding.ToString("N2") +
                            ", Entered: " + (requisitionDebit + requisitionCredit).ToString("N2") + ".");
                    }

                    // Add this requisition to the combined voucher totals
                    totalDebit += requisitionDebit;
                    totalCredit += requisitionCredit;

                    selectedPRNumbers.Add(requisitionNumber);
                }

                // At least one PR must be selected
                if (selectedPRCount == 0 || dtPaymentJournal.Rows.Count == 0)
                {
                    ShowMessage(
                        "Please select at least one payment requisition.",
                        "warning");
                    return;
                }

                //// Final voucher-level debit/credit validation
                //if (Math.Round(totalDebit, 2) !=
                //    Math.Round(totalCredit, 2))
                //{
                //    ShowMessage(
                //        "Total debit and credit amounts do not match. Debit: " +
                //        totalDebit.ToString("N2") +
                //        ", Credit: " +
                //        totalCredit.ToString("N2") + ".",
                //        "danger");
                //    return;
                //}

                // Populate payment voucher header
                _ap.PayeeId = Convert.ToInt32(ddlPayee.SelectedValue);
                _ap.PaymentDate = paymentDate;
                _ap.PaymentAmount = totalDebit;

                decimal previousPaid = 0m;
                decimal outstandingTotal = 0m;

                decimal.TryParse(
                    txtAmountPaid.Text.Trim().Replace(",", ""),
                    out previousPaid);

                decimal.TryParse(
                    txtTotalAmount.Text.Trim().Replace(",", ""),
                    out outstandingTotal);

                _ap.PrevPaymentAmount = previousPaid;
                _ap.TotalAmount = outstandingTotal;
                _ap.BalanceAmount = outstandingTotal - totalDebit;

                _ap.PaymentMethod = "Bank";
                _ap.ReferenceNo = txtReference.Text.Trim();
                _ap.Notes = "";
                _ap.JournalId = 0;
                _ap.CreatedOn = DateTime.Now;
                _ap.PayeeType = ddlPayeeType.SelectedItem.Text;
                _ap.PayeeName = ddlPayee.SelectedItem.Text;
                _ap.SupplierInvoiceNo = "";

                // One PR: retain PR reference in voucher header.
                // Multiple PRs: each journal row carries its own PR ID.
                if (selectedPRCount == 1)
                {
                    _ap.PONumber = selectedPRNumbers[0];

                    if (ddlPaymentRequisition.SelectedIndex > 0)
                    {
                        int selectedId;

                        if (int.TryParse(
                            ddlPaymentRequisition.SelectedValue,
                            out selectedId))
                        {
                            _ap.PurchaseOrderID = selectedId;
                        }

                        _ap.prVar.PaymentRequisitionID =
                            ddlPaymentRequisition.SelectedValue;
                    }
                    else
                    {
                        _ap.PurchaseOrderID = 0;
                    }
                }
                else
                {
                    _ap.PONumber = "";
                    _ap.PurchaseOrderID = 0;
                    _ap.prVar.PaymentRequisitionID = "";
                }

                _ap.Year = _ap.PaymentDate.ToString("yyyy");

                DataTable dtLast =
                    _ap.GetLast("Payments", "VoucherYear", _ap.Year);

                _ap.Counter =
                    (dtLast == null || dtLast.Rows.Count == 0)
                        ? 1
                        : dtLast.Rows.Count + 1;

                _ap.Number =
                    _ap.Counter.ToString("D4") + "-" +
                    _ap.PaymentDate.ToString("MM") + "-" +
                    _ap.Year + "/" + _ap.Number;

                // Save one combined voucher containing all selected PRs
                int paymentID = _ap.AddPayment(_ap, dtPaymentJournal);

                if (paymentID <= 0)
                {
                    throw new Exception(
                        "The payment voucher could not be created.");
                }

                Response.Redirect(
                    "generateVoucher.aspx?o=2&x=" + paymentID.ToString(),
                    false);

                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Unable to save payment: " + ex.Message,
                    "danger");
            }
        }


        protected void radOption_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (radOption.SelectedItem.ToString() == "Single") { ddlPaymentRequisition.Enabled = false; btnAddAll.Enabled = false; }
            if (radOption.SelectedItem.ToString() == "Multiple") { ddlPaymentRequisition.Enabled = true; btnAddAll.Enabled = true; }
            LoadPayeeDetails();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            if (ddlPaymentRequisition.SelectedIndex != 0)
            {
                dt = _cm.GetPaymentRequisitionMaster(Convert.ToInt32(ddlPaymentRequisition.SelectedValue));
                DataTable dtSession;

                if (Session["DT"] == null)
                {
                    Session["DT"] = dt;
                }
                else
                {
                    dtSession = (DataTable)Session["DT"];
                    bool grnExists = dtSession.AsEnumerable()
                       .Any(r => r.Field<string>("RequisitionNumber") == ddlPaymentRequisition.SelectedItem.ToString());

                    if (!grnExists)
                    {
                        foreach (DataRow row in dt.Rows)
                        {
                            dtSession.ImportRow(row);
                        }

                        Session["DT"] = dtSession;
                    }
                }
                dt = (DataTable)Session["DT"];
                if (dt.Rows.Count > 0)
                {
                    gvPaymentRequisitions.DataSource = dt;
                    gvPaymentRequisitions.DataBind();
                }
                else
                {
                    gvPaymentRequisitions.DataSource = null;
                    gvPaymentRequisitions.DataBind();
                }
            }
            ClearAmounts();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Session.Remove("DT");
            gvPaymentRequisitions.DataSource = null;
            gvPaymentRequisitions.DataBind();

            ClearAmounts();
        }

        protected void ddlPayee_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlPayee.SelectedIndex != 0)
            {

            }
        }

        protected void btnAddAll_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            if (ViewState["PaymentRequisition"] != null)
            {
                dt = (DataTable)ViewState["PaymentRequisition"];
                gvPaymentRequisitions.DataSource = dt;
                gvPaymentRequisitions.DataBind();
            }
            else
            {
                gvPaymentRequisitions.DataSource = null;
                gvPaymentRequisitions.DataBind();
            }
            ClearAmounts();
        }
        protected void ClearAmounts()
        {
            txtTotalAmount.Text = "0.0";
            txtAmountPaid.Text = "0.0";
        }
        private List<int> GetSelectedPRIds()
        {
            List<int> selectedPRIds = new List<int>();

            foreach (GridViewRow row in gvPaymentRequisitions.Rows)
            {
                CheckBox chk = row.FindControl("chkPR") as CheckBox;

                if (chk != null && chk.Checked)
                {
                    int prId = Convert.ToInt32(
                        gvPaymentRequisitions.DataKeys[row.RowIndex].Value
                    );

                    selectedPRIds.Add(prId);
                }
            }

            return selectedPRIds;
        }
        //protected void chkPR_CheckedChanged(object sender, EventArgs e)
        //{
        //    decimal totalAmount = 0;
        //    decimal amountPaid = 0;
        //    decimal totalDebit = 0;
        //    decimal totalCredit = 0;
        //    decimal debitTotal = 0m;
        //    decimal creditAmount = 0m;


        //    CheckBox chkPR = sender as CheckBox;
        //    if (chkPR == null)
        //        return;

        //    GridViewRow row1 = chkPR.NamingContainer as GridViewRow;
        //    if (row1 == null)
        //        return;

        //    // Only validate when the user is CHECKING the row
        //    if (chkPR.Checked)
        //    {

        //        TextBox txtDebitPayAmount1 =
        //            row1.FindControl("txtDebitPayAmount") as TextBox;

        //        DropDownList ddlDebitCOA =
        //            row1.FindControl("ddlDebitCOA") as DropDownList;

        //        DropDownList ddlBank =
        //            row1.FindControl("ddlBank") as DropDownList;

        //        TextBox txtCreditPayAmount1 =
        //            row1.FindControl("txtCreditPayAmount") as TextBox;

        //        DropDownList ddlCreditCOA =
        //            row1.FindControl("ddlCreditCOA") as DropDownList;

        //        decimal debitAmount = 0;
        //        decimal creditAmount = 0;

        //        bool valid = true;

        //        // Debit Pay Amount
        //        if (txtDebitPayAmount1 == null ||
        //            !decimal.TryParse(txtDebitPayAmount1.Text.Trim(), out debitAmount) ||
        //            debitAmount < 0)
        //        {
        //            valid = false;
        //        }

        //        // Debit COA
        //        if (ddlDebitCOA == null ||
        //            string.IsNullOrEmpty(ddlDebitCOA.SelectedValue) ||
        //            ddlDebitCOA.SelectedValue == "0")
        //        {
        //            valid = false;
        //        }

        //        // Bank
        //        if (ddlBank == null ||
        //            string.IsNullOrEmpty(ddlBank.SelectedValue) ||
        //            ddlBank.SelectedValue == "0")
        //        {
        //            valid = false;
        //        }

        //        // Credit Pay Amount
        //        if (txtCreditPayAmount1 == null ||
        //            !decimal.TryParse(txtCreditPayAmount1.Text.Trim(), out creditAmount) ||
        //            creditAmount < 0)
        //        {
        //            valid = false;
        //        }

        //        // Credit COA
        //        if (ddlCreditCOA == null ||
        //            string.IsNullOrEmpty(ddlCreditCOA.SelectedValue) ||
        //            ddlCreditCOA.SelectedValue == "0")
        //        {
        //            valid = false;
        //        }

        //        // Invalid row -> uncheck and DO NOT recalculate
        //        if (!valid)
        //        {
        //            chkPR.Checked = false;

        //            ScriptManager.RegisterStartupScript(
        //                this,
        //                GetType(),
        //                "invalidPR",
        //                "alert('Please fill all Debit, Credit and Bank fields before selecting this requisition.');",
        //                true
        //            );

        //            return;
        //        }
        //    }
        //    foreach (GridViewRow currentRow in gvPaymentRequisitions.Rows)
        //    {
        //        CheckBox chk =
        //            currentRow.FindControl("chkPR") as CheckBox;

        //        if (chk == null || !chk.Checked)
        //            continue;

        //        int index = currentRow.RowIndex;

        //        // -----------------------------
        //        // Total Amount
        //        // -----------------------------
        //        object totalObj =
        //            gvPaymentRequisitions.DataKeys[index]["TotalAmount"];

        //        object paidObj =
        //            gvPaymentRequisitions.DataKeys[index]["AmountPaid"];

        //        decimal rowTotal = 0;
        //        decimal rowPaid = 0;

        //        if (totalObj != null && totalObj != DBNull.Value)
        //            decimal.TryParse(totalObj.ToString(), out rowTotal);

        //        if (paidObj != null && paidObj != DBNull.Value)
        //            decimal.TryParse(paidObj.ToString(), out rowPaid);

        //        totalAmount += rowTotal;
        //        amountPaid += rowPaid;

        //        // -----------------------------
        //        // Debit
        //        // -----------------------------
        //        TextBox txtDebit =
        //            currentRow.FindControl("txtDebitPayAmount") as TextBox;

        //        if (txtDebit != null)
        //        {
        //            decimal debit = 0;

        //            if (decimal.TryParse(txtDebit.Text.Trim(), out debit))
        //                totalDebit += debit;
        //        }

        //        // -----------------------------
        //        // Credit
        //        // -----------------------------
        //        TextBox txtCredit =
        //            currentRow.FindControl("txtCreditPayAmount") as TextBox;

        //        if (txtCredit != null)
        //        {
        //            decimal credit = 0;

        //            if (decimal.TryParse(txtCredit.Text.Trim(), out credit))
        //                totalCredit += credit;
        //        }
        //    }

        //    // -----------------------------
        //    // Update header totals
        //    // -----------------------------
        //    txtTotalAmount.Text = totalAmount.ToString("0.00");
        //    txtAmountPaid.Text = amountPaid.ToString("0.00");
        //    txtTotalDebit.Text = totalDebit.ToString("0.00");
        //    txtTotalCredit.Text = totalCredit.ToString("0.00");

        //}




        private void CalculatePaymentSummary()
        {
            decimal totalAmount = 0m;
            decimal totalDebit = 0m;
            decimal totalCredit = 0m;
            decimal amountPaid = 0m;

            foreach (GridViewRow parentRow in gvPaymentRequisitions.Rows)
            {
                if (parentRow.RowType != DataControlRowType.DataRow)
                    continue;

                CheckBox chkPR = parentRow.FindControl("chkPR") as CheckBox;
                if (chkPR == null || !chkPR.Checked)
                    continue;

                decimal rowTotal = 0m;
                decimal rowPaid = 0m;

                Label lblTotalAmount = parentRow.FindControl("lblTotalAmount") as Label;
                Label lblAmountPaid = parentRow.FindControl("lblAmountPaid") as Label;

                if (lblTotalAmount != null)
                    decimal.TryParse(lblTotalAmount.Text.Trim().Replace(",", ""), out rowTotal);
                if (lblAmountPaid != null)
                    decimal.TryParse(lblAmountPaid.Text.Trim().Replace(",", ""), out rowPaid);

                totalAmount += rowTotal - rowPaid;
                amountPaid += rowPaid;

                GridView gvDebitLines = parentRow.FindControl("gvDebitLines") as GridView;
                if (gvDebitLines == null)
                    continue;

                foreach (GridViewRow lineRow in gvDebitLines.Rows)
                {
                    if (lineRow.RowType != DataControlRowType.DataRow)
                        continue;

                    TextBox txtDebit = lineRow.FindControl("txtDebitPayAmount") as TextBox;
                    TextBox txtCredit = lineRow.FindControl("txtCreditPayAmount") as TextBox;

                    totalDebit += ParseAmount(txtDebit);
                    totalCredit += ParseAmount(txtCredit);
                }
            }

            txtTotalAmount.Text = totalAmount.ToString("0.00");
            txtAmountPaid.Text = amountPaid.ToString("0.00");
            txtTotalDebit.Text = totalDebit.ToString("0.00");
            txtTotalCredit.Text = totalCredit.ToString("0.00");
        }

        private void CalculatePaymentAmounts()
        {
            decimal totalAmount = 0;
            decimal amountPaid = 0;
            decimal payAmount = 0;

            foreach (GridViewRow row in gvPaymentRequisitions.Rows)
            {
                if (row.RowType != DataControlRowType.DataRow)
                    continue;

                CheckBox chkPR = row.FindControl("chkPR") as CheckBox;

                if (chkPR == null || !chkPR.Checked)
                    continue;

                // Get the PR amount from the GridView
                decimal prAmount = 0;
                decimal prAmountPaid = 0;

                if (gvPaymentRequisitions.DataKeys[row.RowIndex]["TotalAmount"] != null)
                {
                    decimal.TryParse(
                        gvPaymentRequisitions.DataKeys[row.RowIndex]["TotalAmount"].ToString(),
                        out prAmount
                    );
                }

                if (gvPaymentRequisitions.DataKeys[row.RowIndex]["AmountPaid"] != null)
                {
                    decimal.TryParse(
                        gvPaymentRequisitions.DataKeys[row.RowIndex]["AmountPaid"].ToString(),
                        out prAmountPaid
                    );
                }

                totalAmount += prAmount;
                amountPaid += prAmountPaid;
            }

            // Outstanding amount for selected PRs

            decimal balanceAmount = totalAmount - amountPaid;


            // Difference
            balanceAmount = balanceAmount - payAmount;

            // Display
            txtTotalAmount.Text = totalAmount.ToString("#,##0.00");
            txtAmountPaid.Text = amountPaid.ToString("#,##0.00");
            txtTotalCredit.Text = balanceAmount.ToString("#,##0.00");
        }



        protected void chkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chkSelectAll = sender as CheckBox;

            if (chkSelectAll == null)
                return;

            foreach (GridViewRow row in gvPaymentRequisitions.Rows)
            {
                if (row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkPR = row.FindControl("chkPR") as CheckBox;

                    if (chkPR != null)
                    {
                        chkPR.Checked = chkSelectAll.Checked;
                    }
                }
            }
            //CalculatePaymentAmounts();
            CalculatePaymentSummary();
        }


        protected void chkPR_CheckedChanged(object sender, EventArgs e)
        {
            // Selection is allowed before all lines are complete.
            // Full validation is performed when the voucher is saved.
            CalculatePaymentSummary();
        }

        protected void txtTotalAmount_TextChanged(object sender, EventArgs e)
        {
            //CalculatePaymentAmounts();
            CalculatePaymentSummary();
        }


        protected void gvPaymentRequisitions_RowDataBound(
            object sender,
            GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow)
                return;

            DataRowView drv = e.Row.DataItem as DataRowView;
            decimal total = GetRowDecimal(drv, "TotalAmount");
            decimal paid = GetRowDecimal(drv, "AmountPaid");
            decimal remaining = Math.Max(0m, total - paid);

            HiddenField hfPRID =
                e.Row.FindControl("hfPaymentRequisitionID") as HiddenField;

            GridView gvDebitLines =
                e.Row.FindControl("gvDebitLines") as GridView;

            DropDownList ddlBank =
                e.Row.FindControl("ddlBank") as DropDownList;

            if (ddlBank != null)
                LoadBanks(ddlBank);

            if (hfPRID == null || gvDebitLines == null)
                return;

            string key = GetDebitCreditViewStateKey(hfPRID.Value);
            DataTable dt = ViewState[key] as DataTable;

            if (dt == null)
            {
                dt = CreateInitialDebitCreditLines(remaining);
                ViewState[key] = dt;
            }

            RebindDebitCreditLines(gvDebitLines, dt);
        }


        protected void txtDebitPayAmount_TextChanged(object sender, EventArgs e)
        {
            CalculatePaymentSummary();
        }


        protected void txtCreditPayAmount_TextChanged(object sender, EventArgs e)
        {
            CalculatePaymentSummary();
        }


        protected void gvDebitLines_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!string.Equals(e.CommandName, "RemoveDebit", StringComparison.OrdinalIgnoreCase))
                return;

            GridView gvDebitLines = sender as GridView;
            if (gvDebitLines == null)
                return;

            GridViewRow outerRow = gvDebitLines.NamingContainer as GridViewRow;
            if (outerRow == null)
                return;

            HiddenField hfPRID =
                outerRow.FindControl("hfPaymentRequisitionID") as HiddenField;
            if (hfPRID == null || string.IsNullOrWhiteSpace(hfPRID.Value))
                return;

            int rowIndex;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out rowIndex))
                return;

            string key = GetDebitCreditViewStateKey(hfPRID.Value);
            DataTable dt = GetDebitCreditLines(gvDebitLines);

            if (rowIndex >= 0 && rowIndex < dt.Rows.Count)
                dt.Rows.RemoveAt(rowIndex);

            if (dt.Rows.Count == 0)
                dt = CreateInitialDebitCreditLines(0m);

            ViewState[key] = dt;
            RebindDebitCreditLines(gvDebitLines, dt);
            CalculatePaymentSummary();
        }


        protected void btnAddDebitLine_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null)
                return;

            GridViewRow parentRow = btn.NamingContainer as GridViewRow;
            if (parentRow == null)
                return;

            HiddenField hfPRID =
                parentRow.FindControl("hfPaymentRequisitionID") as HiddenField;
            GridView gvDebitLines =
                parentRow.FindControl("gvDebitLines") as GridView;

            if (hfPRID == null || gvDebitLines == null ||
                string.IsNullOrWhiteSpace(hfPRID.Value))
                return;

            DataTable dt = GetDebitCreditLines(gvDebitLines);

            DataRow newRow = dt.NewRow();
            newRow["DebitCOAID"] = "";
            newRow["DebitAmount"] = 0m;
            newRow["CreditCOAID"] = "";
            newRow["CreditAmount"] = 0m;
            dt.Rows.Add(newRow);

            ViewState[GetDebitCreditViewStateKey(hfPRID.Value)] = dt;
            RebindDebitCreditLines(gvDebitLines, dt);
            CalculatePaymentSummary();
        }


        protected void gvDebitLines_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            GridView gv = sender as GridView;

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DropDownList ddlDebitCOA =
                    e.Row.FindControl("ddlDebitCOA") as DropDownList;
                DropDownList ddlCreditCOA =
                    e.Row.FindControl("ddlCreditCOA") as DropDownList;

                DataRowView drv = e.Row.DataItem as DataRowView;

                if (ddlDebitCOA != null)
                {
                    BindCOA(ddlDebitCOA, "Accounts Payable");
                    string debitID = drv == null ? "" : Convert.ToString(drv["DebitCOAID"]);
                    if (!string.IsNullOrWhiteSpace(debitID) &&
                        ddlDebitCOA.Items.FindByValue(debitID) != null)
                        ddlDebitCOA.SelectedValue = debitID;
                }

                if (ddlCreditCOA != null)
                {
                    BindCOA(ddlCreditCOA, "Accounts Receivable");
                    string creditID = drv == null ? "" : Convert.ToString(drv["CreditCOAID"]);
                    if (!string.IsNullOrWhiteSpace(creditID) &&
                        ddlCreditCOA.Items.FindByValue(creditID) != null)
                        ddlCreditCOA.SelectedValue = creditID;
                }
            }
            else if (e.Row.RowType == DataControlRowType.Footer && gv != null)
            {
                decimal debitTotal = 0m;
                decimal creditTotal = 0m;

                foreach (GridViewRow lineRow in gv.Rows)
                {
                    TextBox txtDebit =
                        lineRow.FindControl("txtDebitPayAmount") as TextBox;
                    TextBox txtCredit =
                        lineRow.FindControl("txtCreditPayAmount") as TextBox;

                    debitTotal += ParseAmount(txtDebit);
                    creditTotal += ParseAmount(txtCredit);
                }

                Label lblDebitTotal =
                    e.Row.FindControl("lblDebitFooterTotal") as Label;
                Label lblCreditTotal =
                    e.Row.FindControl("lblCreditFooterTotal") as Label;

                if (lblDebitTotal != null)
                    lblDebitTotal.Text = debitTotal.ToString("N2");
                if (lblCreditTotal != null)
                    lblCreditTotal.Text = creditTotal.ToString("N2");
            }
        }


    }
}
