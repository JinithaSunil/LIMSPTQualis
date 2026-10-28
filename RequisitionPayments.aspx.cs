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
        private void BindCOA(DropDownList ddl, string AccountType)
        {
            DataTable dt = _gl.GetCOA(AccountType);

            dt.Columns.Add("DisplayText", typeof(string));
            dt.Columns.Add("AccountID", typeof(int));

            foreach (DataRow row in dt.Rows)
            {
                row["DisplayText"] =
                    row["AccountCode"].ToString()
                    + " - "
                    + row["AccountName"].ToString();
            }

            ddl.DataSource = dt;
            ddl.DataTextField = "DisplayText";
            ddl.DataValueField = "accountID";
            ddl.DataBind();

            ddl.Items.Insert(
                0,
                new ListItem("-- Select Account --", "")
            );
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
            int flag = 0; DataTable dtPaymentJournal = new DataTable();
            if (txtDate.Text == "") { txtDate.BackColor = Color.LightPink; flag = 1; } else { txtDate.BackColor = Color.Empty; }
            if (txtReference.Text == "") { txtReference.BackColor = Color.LightPink; flag = 1; } else { txtReference.BackColor = Color.Empty; }
            if (ddlPayee.SelectedIndex == 0) { ddlPayee.BackColor = Color.LightPink; flag = 1; } else { ddlPayee.BackColor = Color.Empty; }
            if (ddlPayee.SelectedIndex == 0) { ddlPayee.BackColor = Color.LightPink; flag = 1; } else { ddlPayee.BackColor = Color.Empty; }
            if (flag == 0)
            {
                //Payment Entry
                //--------------
                try
                {
                    dtPaymentJournal = CreatePaymentJournalTable();
                    foreach (GridViewRow row in gvPaymentRequisitions.Rows)
                    {
                        if (row.RowType != DataControlRowType.DataRow)
                            continue;

                        // -------------------------------------------------
                        // Get controls
                        // -------------------------------------------------

                        Label lblRequisitionNumber =
                            row.FindControl("lblRequisitionNumber")
                            as Label;

                        TextBox txtDebitPayAmount =
                            row.FindControl("txtDebitPayAmount")
                            as TextBox;

                        DropDownList ddlDebitCOA =
                            row.FindControl("ddlDebitCOA")
                            as DropDownList;

                        TextBox txtCreditPayAmount =
                            row.FindControl("txtCreditPayAmount")
                            as TextBox;

                        DropDownList ddlCreditCOA =
                            row.FindControl("ddlCreditCOA")
                            as DropDownList;

                        DropDownList ddlBank =
                            row.FindControl("ddlBank")
                            as DropDownList;

                        CheckBox chkPR =
                            row.FindControl("chkPR")
                            as CheckBox;

                        HiddenField hfPRID =
                            row.FindControl("hfPaymentRequisitionID")
                            as HiddenField;

                        // -------------------------------------------------
                        // Process only selected PR
                        // -------------------------------------------------

                        if (chkPR == null || !chkPR.Checked)
                            continue;

                        long paymentRequisitionID = 0;

                        if (hfPRID != null)
                        {
                            long.TryParse(
                                hfPRID.Value,
                                out paymentRequisitionID);
                        }

                        // -----------------------------
                        // Debit
                        // -----------------------------

                        decimal amountDr = 0;

                        decimal.TryParse(
                            txtDebitPayAmount?.Text,
                            out amountDr);

                        long coaAccountIDDr = 0;

                        long.TryParse(
                            ddlDebitCOA?.SelectedValue,
                            out coaAccountIDDr);


                        string coaAccountCodeDr = "";

                        string coaAccountNameDr = "";

                        if (ddlDebitCOA != null &&
                            ddlDebitCOA.SelectedIndex > 0)
                        {
                            ListItem item =
                                ddlDebitCOA.SelectedItem;

                            coaAccountCodeDr =
                                item.Text.Contains(" - ")
                                    ? item.Text.Split(
                                        new[] { " - " },
                                        StringSplitOptions.None)[0]
                                    : item.Text;

                            coaAccountNameDr =
                                item.Text.Contains(" - ")
                                    ? item.Text.Substring(
                                        item.Text.IndexOf(" - ") + 3)
                                    : item.Text;
                        }


                        // -----------------------------
                        // Credit
                        // -----------------------------

                        decimal amountCr = 0;

                        decimal.TryParse(
                            txtCreditPayAmount?.Text,
                            out amountCr);

                        long coaAccountIDCr = 0;

                        long.TryParse(
                            ddlCreditCOA?.SelectedValue,
                            out coaAccountIDCr);


                        string coaAccountCodeCr = "";

                        string coaAccountNameCr = "";

                        if (ddlCreditCOA != null &&
                            ddlCreditCOA.SelectedIndex > 0)
                        {
                            ListItem item =
                                ddlCreditCOA.SelectedItem;

                            coaAccountCodeCr =
                                item.Text.Contains(" - ")
                                    ? item.Text.Split(
                                        new[] { " - " },
                                        StringSplitOptions.None)[0]
                                    : item.Text;

                            coaAccountNameCr =
                                item.Text.Contains(" - ")
                                    ? item.Text.Substring(
                                        item.Text.IndexOf(" - ") + 3)
                                    : item.Text;
                        }


                        // -----------------------------
                        // Bank
                        // -----------------------------

                        string bankAccountCode = "";

                        if (ddlBank != null &&
                            ddlBank.SelectedIndex > 0)
                        {
                            bankAccountCode =
                                ddlBank.SelectedItem.Text;
                        }


                        // -----------------------------
                        // Add row
                        // -----------------------------

                        DataRow dr =
                            dtPaymentJournal.NewRow();

                        dr["PaymentDescription"] =
                            "Accounts Payable — " + _ap.prVar.PayeeName + " - " + lblRequisitionNumber.Text + " — " + _ap.prVar.RequisitionDate.ToString("yyyy-MM-dd"); ;

                        dr["ID"] =
                          hfPRID.Value;

                        dr["BankAccountCode"] =
                            bankAccountCode;

                        dr["COAAccountCode"] =
                            coaAccountCodeDr;

                        dr["COAAccountIDDr"] =
                            coaAccountIDDr;

                        dr["COAAccountNameDr"] =
                           coaAccountNameDr;

                        dr["AmountDr"] =
                            amountDr;

                        dr["COAAccountIDCr"] =
                            coaAccountIDCr;

                        dr["COAAccountCodeCr"] =
                            coaAccountCodeCr;

                        dr["COAAccountNameCr"] =
                            coaAccountNameCr;

                        dr["AmountCr"] =
                            amountCr;

                        dtPaymentJournal.Rows.Add(dr);
                    }

                }

                catch (Exception ex)
                {
                    ShowMessage(
                           "Unable to prepare payment journal: " +
                           ex.Message,
                           "danger");
                }

                if (dtPaymentJournal == null || dtPaymentJournal.Rows.Count == 0)
                {
                    return;
                }

                else
                {
                    _ap.PayeeId = Convert.ToInt32(ddlPayee.SelectedValue);
                    _ap.PaymentDate = Convert.ToDateTime(txtDate.Text);
                    _ap.PaymentAmount = Convert.ToDecimal(txtTotalDebit.Text);                    
                    _ap.PrevPaymentAmount = Convert.ToDecimal(txtAmountPaid.Text);
                    _ap.TotalAmount = Convert.ToDecimal(txtTotalAmount.Text);
                    _ap.BalanceAmount = _ap.TotalAmount - _ap.PaymentAmount;
                    _ap.PaymentMethod = "Bank";
                    _ap.ReferenceNo = txtReference.Text;
                    _ap.Notes = "";
                    _ap.JournalId = 0;// JournalID;
                    _ap.CreatedOn = DateTime.Now;
                    _ap.PayeeType = ddlPayeeType.SelectedItem.ToString();
                    _ap.PayeeName = ddlPayee.SelectedItem.ToString();
                    if (ddlPaymentRequisition.SelectedIndex != 0) { _ap.PONumber = ddlPaymentRequisition.SelectedItem.Text; } else { _ap.PONumber = ""; }
                    _ap.SupplierInvoiceNo = "";
                    if (ddlPaymentRequisition.SelectedIndex != 0)
                    {
                        _ap.PurchaseOrderID = Convert.ToInt32(ddlPaymentRequisition.SelectedValue.ToString());
                        _ap.prVar.PaymentRequisitionID = ddlPaymentRequisition.SelectedValue.ToString();
                    }
                    else { _ap.PurchaseOrderID = 0; }
                    _ap.Year = _ap.PaymentDate.ToString("yyyy");
                    DataTable dtLast = _ap.GetLast("Payments", "VoucherYear", _ap.Year);
                    if (dtLast.Rows.Count == 0) { _ap.Counter = 1; }
                    else
                    {
                        _ap.Counter = dtLast.Rows.Count + 1;
                    }
                    _ap.Number = _ap.Counter.ToString("D4") + "-" + _ap.PaymentDate.ToString("MM") + "-" + _ap.Year + "/" + _ap.Number;


                    int paymentID = _ap.AddPayment(_ap, dtPaymentJournal);
                    //if (txtAmountPaid.Text != "")
                    //{
                    //    //Update amount paid in Invoices and InvoiceAR tables
                    //    _ap.prVar.AmountPaid = Convert.ToDecimal(txtAmountPaid.Text) + Convert.ToDecimal(txtTotalAmount.Text);
                    //    _ap.UpdatePRAmountPaid(_ap);

                    //    Response.Redirect("generateVoucher.aspx?o=2&x=" + paymentID.ToString());
                    //}
                    Response.Redirect("generateVoucher.aspx?o=2&x=" + paymentID.ToString());
                }
            }
        }

        protected void radOption_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (radOption.SelectedItem.ToString() == "Single") { ddlPaymentRequisition.Enabled = false;btnAddAll.Enabled = false; }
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


        protected void chkPR_CheckedChanged(object sender, EventArgs e)
        {
            decimal totalAmount = 0m;
            decimal amountPaid = 0m;
            decimal totalDebit = 0m;
            decimal totalCredit = 0m;

            CheckBox chkPR = sender as CheckBox;
            if (chkPR == null)
                return;

            GridViewRow row1 = chkPR.NamingContainer as GridViewRow;
            if (row1 == null)
                return;

            if (chkPR.Checked)
            {
                // Get requisition total
                Label lblTotalAmount =
                    row1.FindControl("lblTotalAmount") as Label;

                decimal requisitionAmount = 0m;

                if (lblTotalAmount != null)
                {
                    decimal.TryParse(
                        lblTotalAmount.Text.Trim(),
                        out requisitionAmount);
                }

                bool valid = true;

                // Get controls from the current requisition row
                GridView gvDebitLines =
                    row1.FindControl("gvDebitLines") as GridView;

                DropDownList ddlBank =
                    row1.FindControl("ddlBank") as DropDownList;

                TextBox txtCreditPayAmount =
                    row1.FindControl("txtCreditPayAmount") as TextBox;

                DropDownList ddlCreditCOA =
                    row1.FindControl("ddlCreditCOA") as DropDownList;

                decimal debitTotal = 0m;
                decimal paymentAmount = 0m;
                decimal creditAmount = 0m;

                // Validate all debit lines
                if (gvDebitLines == null || gvDebitLines.Rows.Count == 0)
                {
                    valid = false;
                }
                else
                {
                    foreach (GridViewRow debitRow in gvDebitLines.Rows)
                    {
                        DropDownList ddlDebitCOA =
                            debitRow.FindControl("ddlDebitCOA") as DropDownList;

                        TextBox txtDebitPayAmount =
                            debitRow.FindControl("txtDebitPayAmount") as TextBox;

                        decimal debitAmount = 0m;

                        if (ddlDebitCOA == null ||
                            string.IsNullOrEmpty(ddlDebitCOA.SelectedValue) ||
                            ddlDebitCOA.SelectedValue == "0")
                        {
                            valid = false;
                        }

                        if (txtDebitPayAmount == null ||
                            !decimal.TryParse(
                                txtDebitPayAmount.Text.Trim(),
                                out debitAmount) ||
                            debitAmount < 0m)
                        {
                            valid = false;
                        }
                        else
                        {
                            debitTotal += debitAmount;
                        }
                    }
                }

                // Bank is mandatory
                if (ddlBank == null ||
                    string.IsNullOrEmpty(ddlBank.SelectedValue) ||
                    ddlBank.SelectedValue == "0")
                {
                    valid = false;
                }

             
                // Compare requisition amount with debit total
                bool hasDifference =
                    Math.Abs(Math.Round(requisitionAmount - debitTotal, 2)) >= 0.01m;

                // Credit fields are mandatory only when there is a difference
                if (hasDifference)
                {
                    if (txtCreditPayAmount == null ||
                        !decimal.TryParse(
                            txtCreditPayAmount.Text.Trim(),
                            out creditAmount) ||
                        creditAmount <= 0m)
                    {
                        valid = false;
                    }

                    if (ddlCreditCOA == null ||
                        string.IsNullOrEmpty(ddlCreditCOA.SelectedValue) ||
                        ddlCreditCOA.SelectedValue == "0")
                    {
                        valid = false;
                    }
                    string debitText = txtTotalDebit.Text.Trim();

                    if (!decimal.TryParse(
                            debitText,
                            System.Globalization.NumberStyles.Number,
                            System.Globalization.CultureInfo.CurrentCulture,
                            out totalDebit))
                    {
                        throw new Exception(
                            "Invalid Total Debit value: '" + debitText + "'");
                    }

                    txtTotalCredit.Text =
                        (Convert.ToDecimal(txtTotalAmount.Text)
                        - Convert.ToDecimal(txtAmountPaid.Text)
                        - Convert.ToDecimal(txtTotalDebit.Text)).ToString();
                }

                if (!valid)
                {
                    chkPR.Checked = false;

                    ScriptManager.RegisterStartupScript(
                        this,
                        GetType(),
                        "invalidPR",
                        "alert('Please check the debit lines, payment amount and bank. Credit account details are required when debit and payment amounts differ.');",
                        true
                    );

                    return;
                }
            }

            // Recalculate totals for all selected requisitions
            foreach (GridViewRow currentRow in gvPaymentRequisitions.Rows)
            {
                CheckBox chk =
                    currentRow.FindControl("chkPR") as CheckBox;

                if (chk == null || !chk.Checked)
                    continue;

                int index = currentRow.RowIndex;

                object totalObj =
                    gvPaymentRequisitions.DataKeys[index]["TotalAmount"];

                object paidObj =
                    gvPaymentRequisitions.DataKeys[index]["AmountPaid"];

                decimal rowTotal = 0m;
                decimal rowPaid = 0m;

                if (totalObj != null && totalObj != DBNull.Value)
                    decimal.TryParse(totalObj.ToString(), out rowTotal);

                if (paidObj != null && paidObj != DBNull.Value)
                    decimal.TryParse(paidObj.ToString(), out rowPaid);

                totalAmount += rowTotal;
                amountPaid += rowPaid;

                // Sum all debit lines in this requisition
                GridView gvDebitLines =
                    currentRow.FindControl("gvDebitLines") as GridView;

                if (gvDebitLines != null)
                {
                    foreach (GridViewRow debitRow in gvDebitLines.Rows)
                    {
                        TextBox txtDebit =
                            debitRow.FindControl("txtDebitPayAmount") as TextBox;

                        decimal debit = 0m;

                        if (txtDebit != null &&
                            decimal.TryParse(txtDebit.Text.Trim(), out debit))
                        {
                            totalDebit += debit;
                        }
                    }
                }

                // Sum credit amounts
                TextBox txtCredit =
                    currentRow.FindControl("txtCreditPayAmount") as TextBox;

                decimal credit = 0m;

                if (txtCredit != null &&
                    decimal.TryParse(txtCredit.Text.Trim(), out credit))
                {
                    totalCredit += credit;
                }
            }

            txtTotalAmount.Text = totalAmount.ToString("0.00");
            txtAmountPaid.Text = amountPaid.ToString("0.00");
            txtTotalDebit.Text = totalDebit.ToString("0.00");
            txtTotalCredit.Text = totalCredit.ToString("0.00");
        }
        private void CalculatePaymentSummary()
        {
            decimal totalAmount = 0m;
            decimal totalDebit = 0m;
            decimal totalCredit = 0m;
            decimal amountPaid = 0m;

            foreach (GridViewRow row in gvPaymentRequisitions.Rows)
            {
                CheckBox chkPR = row.FindControl("chkPR") as CheckBox;

                if (chkPR == null || !chkPR.Checked)
                    continue;

                // Total Amount and Amount Paid
                decimal rowTotal = 0m;
                decimal rowPaid = 0m;

                Label lblTotalAmount =
                    row.FindControl("lblTotalAmount") as Label;

                Label lblAmountPaid =
                    row.FindControl("lblAmountPaid") as Label;

                if (lblTotalAmount != null)
                    decimal.TryParse(lblTotalAmount.Text, out rowTotal);

                if (lblAmountPaid != null)
                    decimal.TryParse(lblAmountPaid.Text, out rowPaid);

                totalAmount += rowTotal - rowPaid;
                amountPaid += rowPaid;

                // Sum every debit line in this selected requisition
                GridView gvDebitLines =
                    row.FindControl("gvDebitLines") as GridView;

                if (gvDebitLines != null)
                {
                    foreach (GridViewRow debitRow in gvDebitLines.Rows)
                    {
                        TextBox txtDebit =
                            debitRow.FindControl("txtDebitPayAmount") as TextBox;

                        decimal debit = 0m;

                        if (txtDebit != null &&
                            decimal.TryParse(txtDebit.Text.Trim(), out debit))
                        {
                            totalDebit += debit;
                        }
                    }
                }

                // Sum credit amount for this selected requisition
                TextBox txtCredit =
                    row.FindControl("txtCreditPayAmount") as TextBox;

                decimal credit = 0m;

                if (txtCredit != null &&
                    decimal.TryParse(txtCredit.Text.Trim(), out credit))
                {
                    totalCredit += credit;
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
            txtTotalCredit.Text=balanceAmount.ToString("#,##0.00");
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

            decimal totalAmount = 0;
            decimal amountPaid = 0;

            DataRowView drv =
                e.Row.DataItem as DataRowView;

            if (drv != null)
            {
                if (drv["TotalAmount"] != DBNull.Value)
                {
                    decimal.TryParse(
                        drv["TotalAmount"].ToString(),
                        out totalAmount);
                }

                if (drv["AmountPaid"] != DBNull.Value)
                {
                    decimal.TryParse(
                        drv["AmountPaid"].ToString(),
                        out amountPaid);
                }
            }

            decimal remainingAmount =
                totalAmount - amountPaid;

            if (remainingAmount < 0)
                remainingAmount = 0;

            TextBox txtDebitPayAmount =
                e.Row.FindControl("txtDebitPayAmount")
                as TextBox;

            TextBox txtCreditPayAmount =
                e.Row.FindControl("txtCreditPayAmount")
                as TextBox;

            if (txtDebitPayAmount != null)
            {
                txtDebitPayAmount.Text =
                    remainingAmount.ToString("0.00");
            }

            if (txtCreditPayAmount != null)
            {
                txtCreditPayAmount.Text = "0.00";
            }

            // Your COA and Bank binding
            DropDownList ddlDebitCOA =
                e.Row.FindControl("ddlDebitCOA")
                as DropDownList;

            DropDownList ddlCreditCOA =
                e.Row.FindControl("ddlCreditCOA")
                as DropDownList;

            DropDownList ddlBank =
                e.Row.FindControl("ddlBank")
                as DropDownList;

            //BindCOA(ddlDebitCOA, "Accounts Payable");
            BindCOA(ddlCreditCOA, "Accounts Receivable");
            LoadBanks(ddlBank);
        }

        protected void txtDebitPayAmount_TextChanged(
     object sender,
     EventArgs e)
        {

            TextBox txtDebit =
                sender as TextBox;

            if (txtDebit == null)
                return;

            GridViewRow row =
                txtDebit.NamingContainer as GridViewRow;

            if (row == null)
                return;

            CheckBox chkPR = row.FindControl("chkPR") as CheckBox;

            if (chkPR != null)
            {
                chkPR.Checked = false;
            }
                // Get the original Total Amount and Amount Paid
                DataKey key =
                gvPaymentRequisitions.DataKeys[row.RowIndex];

            decimal totalAmount = 0;
            decimal amountPaid = 0;

            if (key["TotalAmount"] != null &&
                key["TotalAmount"] != DBNull.Value)
            {
                decimal.TryParse(
                    key["TotalAmount"].ToString(),
                    out totalAmount);
            }

            if (key["AmountPaid"] != null &&
                key["AmountPaid"] != DBNull.Value)
            {
                decimal.TryParse(
                    key["AmountPaid"].ToString(),
                    out amountPaid);
            }

            // Remaining amount before current payment
            decimal remainingAmount =
                totalAmount - amountPaid;

            if (remainingAmount < 0)
                remainingAmount = 0;

            // Current Debit entered by user
            decimal debitAmount = 0;

            decimal.TryParse(
                txtDebit.Text,
                out debitAmount);

            // Difference becomes Credit
            decimal creditAmount =
                remainingAmount - debitAmount;

            if (Math.Abs(creditAmount) < 0.01m)
                creditAmount = 0;

            // Don't allow negative credit
            if (creditAmount < 0)
                creditAmount = 0;

            TextBox txtCredit =
                row.FindControl("txtCreditPayAmount")
                as TextBox;

            if (txtCredit != null)
            {
                txtCredit.Text =
                    creditAmount.ToString("0.00");
            }
        }

        protected void txtCreditPayAmount_TextChanged(object sender, EventArgs e)
        {

        }

        protected void gvDebitLines_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "RemoveDebit")
                return;

            GridView gvDebitLines = (GridView)sender;

            // Find parent Payment Requisition row
            GridViewRow parentRow =
                (GridViewRow)gvDebitLines.NamingContainer;

            HiddenField hfPRID =
                (HiddenField)parentRow.FindControl(
                    "hfPaymentRequisitionID");

            int prID = Convert.ToInt32(hfPRID.Value);
            int rowIndex = Convert.ToInt32(e.CommandArgument);

            string viewStateKey = "DebitLines_" + prID;

            // Retrieve the existing debit lines
            DataTable dt = ViewState[viewStateKey] as DataTable;

            if (dt == null)
                return;

            // Preserve current textbox and dropdown values
            for (int i = 0; i < gvDebitLines.Rows.Count &&
                            i < dt.Rows.Count; i++)
            {
                GridViewRow row = gvDebitLines.Rows[i];

                TextBox txtAmount =
                    (TextBox)row.FindControl("txtDebitPayAmount");

                DropDownList ddlCOA =
                    (DropDownList)row.FindControl("ddlDebitCOA");

                decimal amount = 0;

                if (txtAmount != null)
                {
                    decimal.TryParse(
                        txtAmount.Text,
                        out amount);
                }

                dt.Rows[i]["DebitAmount"] = amount;

                if (ddlCOA != null)
                {
                    dt.Rows[i]["AccountCode"] =
                        ddlCOA.SelectedValue;
                }
            }

            // Remove selected debit line
            if (rowIndex >= 0 && rowIndex < dt.Rows.Count)
            {
                dt.Rows.RemoveAt(rowIndex);
            }

            // Keep at least one debit line
            if (dt.Rows.Count == 0)
            {
                DataRow newRow = dt.NewRow();
                newRow["AccountCode"] = 0;
                newRow["DebitAmount"] = 0m;
                dt.Rows.Add(newRow);
            }

            // Save updated data
            ViewState[viewStateKey] = dt;

            // Rebind only this requisition's debit lines
            gvDebitLines.DataSource = dt;
            gvDebitLines.DataBind();

            // Recalculate totals after postback
            ClientScript.RegisterStartupScript(
                this.GetType(),
                "RecalculateTotals",
                "calculatePaymentTotals();",
                true);
        }

        protected void btnAddDebitLine_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            // Get the selected Payment Requisition row
            GridViewRow parentRow = (GridViewRow)btn.NamingContainer;

            int rowIndex = parentRow.RowIndex;

            if (rowIndex < 0 || rowIndex >= gvPaymentRequisitions.Rows.Count)
                return;

            string requisitionID =
                gvPaymentRequisitions.DataKeys[rowIndex]
                    .Values["PaymentRequisitionID"].ToString();

            GridView gvDebitLines =
                (GridView)parentRow.FindControl("gvDebitLines");

            if (gvDebitLines == null)
                return;

            DataTable dt = new DataTable();
            dt.Columns.Add("AccountCode", typeof(string));
            dt.Columns.Add("DebitAmount", typeof(decimal));

            // Preserve existing selections and amounts
            foreach (GridViewRow debitRow in gvDebitLines.Rows)
            {
                DropDownList ddlDebitCOA =
                    (DropDownList)debitRow.FindControl("ddlDebitCOA");

                TextBox txtDebitPayAmount =
                    (TextBox)debitRow.FindControl("txtDebitPayAmount");

                string accountID = "";

                if (ddlDebitCOA != null && ddlDebitCOA.SelectedIndex > 0)
                {
                    accountID = ddlDebitCOA.SelectedValue;
                }
                decimal amount = 0m;

                if (txtDebitPayAmount != null)
                {
                    decimal.TryParse(txtDebitPayAmount.Text, out amount);
                }

                dt.Rows.Add(accountID, amount);
            }

            // Add a new empty debit line
            dt.Rows.Add("", 0m);

            // Save lines for this requisition
            ViewState["DebitLines_" + requisitionID] = dt;

            // Rebind only this nested GridView
            gvDebitLines.DataSource = dt;
            gvDebitLines.DataBind();
        }

        protected void gvDebitLines_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow)
                return;

            DropDownList ddlDebitCOA =
                (DropDownList)e.Row.FindControl("ddlDebitCOA");

            Label lblAccountCode =
            (Label)e.Row.FindControl("lblAccountCode");

            if (ddlDebitCOA == null || lblAccountCode == null)
                return;


            // Bind dropdown
            BindCOA(ddlDebitCOA, "Accounts Payable");

            string accountCode = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "AccountCode"));

            lblAccountCode.Text = accountCode;

            if (!string.IsNullOrEmpty(accountCode) &&
                ddlDebitCOA.Items.FindByValue(accountCode) != null)
            {
                ddlDebitCOA.SelectedValue = accountCode;
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                GridView gv = (GridView)sender;
                decimal debitTotal = 0m;

                foreach (GridViewRow row in gv.Rows)
                {
                    TextBox txt =
                        row.FindControl("txtDebitPayAmount") as TextBox;

                    decimal amount;

                    if (txt != null &&
                        decimal.TryParse(txt.Text.Trim(), out amount))
                    {
                        debitTotal += amount;
                    }
                }

                Label lblTotal =
                    e.Row.FindControl("lblDebitFooterTotal") as Label;

                if (lblTotal != null)
                    lblTotal.Text = debitTotal.ToString("N2");
            }
        }
    }
}
