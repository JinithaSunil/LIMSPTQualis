using LIMS.DAL;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Data;
using System.Drawing;
using System.Web.UI.WebControls;
using DocumentFormat.OpenXml.Math;
using System.Web.UI;

namespace LIMS
{
    public partial class AccountsReceivable : System.Web.UI.Page
    {
        DAL.CM _cm = new DAL.CM();
        DAL.ARModule _ar = new DAL.ARModule();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCustomers();
                LoadInvoices();
            }
        }
        private void LoadCustomers()
        {
            var customers = ARModule.getARCustomers(radFilter.SelectedValue);

            ddlCustomers.DataSource = customers;
            ddlCustomers.DataTextField = "CompanyName";
            ddlCustomers.DataValueField = "CustomerMasterId";
            ddlCustomers.DataBind();
            ddlCustomers.Items.Insert(0, "Select Customer");
        }
        private void LoadInvoices()
        {
            if (radFilter.SelectedIndex != -1)
            {
                DataTable dt1 = ARModule.GetInvoices(radFilter.SelectedValue);
                gvInvoices.DataSource = dt1;
                gvInvoices.DataBind();
                ViewState["dirState"] = dt1;
                ViewState["sortdr"] = "Asc";
            }
        }
        private void LoadQuotations()
        {
            if (radFilter.SelectedIndex != -1)
            {
                DataTable dt1 = ARModule.GetInvoices(radFilter.SelectedValue);
                gvQuotation.DataSource = dt1;
                gvQuotation.DataBind();
                ViewState["dirState"] = dt1;
                ViewState["sortdr"] = "Asc";
            }
        }

        public class InvoiceView
        {
            public int InvoiceId { get; set; }
            public string CustomerName { get; set; }
            public DateTime InvoiceDate { get; set; }
            public DateTime DueDate { get; set; }
            public decimal TotalAmount { get; set; }
            public decimal AmountPaid { get; set; }
            public decimal Balance => TotalAmount - AmountPaid;
            public string Status { get; set; }
        }

        protected void ddlCustomers_SelectedIndexChanged(object sender, EventArgs e)
        {
            getInvoiceList();
        }
        protected void getInvoiceList()
        {
            if (ddlCustomers.SelectedIndex != -1)
            {
                var invoices = ARModule.GetPendingInvoices(ddlCustomers.SelectedValue);
                if (invoices != null)
                {

                    rptInvoice.DataSource = invoices;
                    rptInvoice.DataBind();
                }
                else
                {

                    rptInvoice.DataSource = null;
                    rptInvoice.DataBind();
                }
            }
        }
        //protected void btnAddInvoice_Click(object sender, EventArgs e)
        //{
        //    int flag = 0;
        //    if (ddlCustomers.SelectedIndex == 0) { flag = 1; ddlCustomers.BackColor = Color.LightPink; } else { ddlCustomers.BackColor = Color.Empty; }
        //    if (chkInvoice.SelectedIndex == -1) { flag = 1; chkInvoice.BackColor = Color.LightPink; } else { chkInvoice.BackColor = Color.Empty; }
        //    if (flag == 0)
        //    {
        //        if (Session["EmployeeID"] != null) { _ar.EmployeeID = Convert.ToInt32(Session["EmployeeID"]); }
        //        _ar.CustomerID = int.Parse(ddlCustomers.SelectedValue);
        //        _ar.CurrencyCode = ddlCurrency.SelectedValue;
        //        _ar.TotalAmount = decimal.Parse(txtAmount.Text);
        //        _ar.Status = "Pending";
        //        string value = "";
        //        string text = "";
        //        foreach (ListItem item in chkInvoice.Items)
        //        {
        //            if (item.Selected)
        //            {
        //                text += item.Text;     // display text
        //                value += item.Value +",";   // value

        //            }
        //        }
        //        if (value.Length > 0)
        //        {
        //            value = value.Remove(value.Length - 1);
        //        }
        //        _ar.InvoiceID = value;
        //        _ar.AmountPaid = 0;
        //        _ar.InvoiceARID = _ar.AddInvoice(_ar);

        //        Clear();
        //    }
        //    LoadInvoices();
        //}
        protected void btnAddInvoice_Click(object sender, EventArgs e)
        {
            int flag = 0;

            if (ddlCustomers.SelectedIndex == 0)
            {
                flag = 1;
                ddlCustomers.BackColor = Color.LightPink;
            }
            else
            {
                ddlCustomers.BackColor = Color.Empty;
            }

            // Get selected invoices from Repeater
            List<string> selectedInvoiceIDs = new List<string>();

            foreach (RepeaterItem item in rptInvoice.Items)
            {
                CheckBox chk = (CheckBox)item.FindControl("chkInvoice");
                HiddenField hf = (HiddenField)item.FindControl("hfInvoiceID");

                if (chk != null && chk.Checked && hf != null)
                {
                    selectedInvoiceIDs.Add(hf.Value);
                }
            }

            if (selectedInvoiceIDs.Count == 0)
            {
                flag = 1;
            }

            if (flag == 0)
            {
                if (Session["EmployeeID"] != null)
                {
                    _ar.EmployeeID = Convert.ToInt32(Session["EmployeeID"]);
                }

                _ar.CustomerID = int.Parse(ddlCustomers.SelectedValue);
                _ar.CurrencyCode = ddlCurrency.SelectedValue;
                _ar.TotalAmount = decimal.Parse(txtAmount.Text);
                _ar.Status = "Pending";

                // Maintain existing comma-separated InvoiceID format
                _ar.InvoiceID = string.Join(",", selectedInvoiceIDs);

                _ar.AmountPaid = 0;

                _ar.InvoiceARID = _ar.AddInvoice(_ar);

                Clear();
            }

            LoadInvoices();
        }
        protected void Clear()
        {
            ddlCustomers.ClearSelection();
            txtAmount.Text = "";
        }
        protected void radFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCustomers();
            if((radFilter.SelectedValue == "1")|| (radFilter.SelectedValue == "2"))
            {
                gvInvoices.Visible = true;
                gvQuotation.Visible = false;
                LoadInvoices();
            }
            else
            {
                gvInvoices.Visible = false;
                gvQuotation.Visible = true;
                LoadQuotations();
            }
        }

        protected void gvInvoices_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            string InvoiceARID = "", customerID = "";
            if (e.CommandName == "Payments")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gvInvoices.Rows[rowIndex];
                InvoiceARID = gvInvoices.DataKeys[rowIndex].Value.ToString();
                Label lblInvoiceNumber = (Label)row.FindControl("lblInvoiceNumber");
                LinkButton lnkPayment = (LinkButton)row.FindControl("lnkPayment");

                var Inv = _ar.GetARInvoiceDetails(Convert.ToInt32(InvoiceARID));
                if (Inv != null)
                {
                    _ar.arVar.InvoiceARID = InvoiceARID;
                    _ar.arVar.customerID = Inv.Rows[0]["customerID"].ToString();
                    _ar.arVar.InvoiceID = Inv.Rows[0]["InvoiceID"].ToString();
                    _ar.arVar.InvoiceNumber = lblInvoiceNumber.Text;
                    _ar.arVar.PayeeType = "Customer";
                    ddlCustomers.SelectedValue = _ar.arVar.customerID;
                    string s = ddlCustomers.SelectedItem.ToString();
                    _ar.arVar.PayerName = s;
                    _ar.arVar.InvoiceAmount = Convert.ToDecimal(Inv.Rows[0]["TotalAmount"].ToString());
                    _ar.arVar.AmountPaid = Convert.ToDecimal(lnkPayment.Text);
                    _ar.arVar.Reference = "Accounts Receivable — " + _ar.arVar.PayerName + " - " + _ar.arVar.InvoiceNumber;
                    Session["ARVariables"] = _ar.arVar;
                    //Response.Redirect("Receipts.aspx");
                    string url = "Receipts.aspx";
                    Response.Write("<script> window.open( '" + url + "','_blank' ); </script>");
                }
            }
            
        }

        protected void gvInvoices_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblInvoiceNumber = (e.Row.FindControl("lblInvoiceNumber") as Label);
                LinkButton lnkPayment = (e.Row.FindControl("lnkPayment") as LinkButton);
                int InvoiceARId = (int)gvInvoices.DataKeys[e.Row.RowIndex].Values[0];
                DataTable dtInvoices = new DataTable();
                if (radFilter.SelectedValue.ToString() != "3")
                {
                    dtInvoices = _ar.GetARInvoices(InvoiceARId);
                    if (dtInvoices.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dtInvoices.Rows)
                        {
                            lblInvoiceNumber.Text += dr["InvoiceNumber"].ToString() + ",";
                        }
                        lblInvoiceNumber.Text = lblInvoiceNumber.Text.Substring(0, lblInvoiceNumber.Text.Length - 1);
                    }
                    DataTable dtPaid = _ar.GetARReceipts(InvoiceARId);

                    if (dtPaid.Rows.Count > 0)
                    {
                        lnkPayment.Text = dtPaid.Rows[0]["TotalReceipt"].ToString();
                    }
                }
                else
                {
                    dtInvoices = _ar.GetInvoiceDetails(InvoiceARId);
                    if (dtInvoices.Rows.Count > 0)
                    {
                        decimal AmountPaid = 0;
                        foreach (DataRow dr in dtInvoices.Rows)
                        {
                            lblInvoiceNumber.Text += dr["InvoiceNumber"].ToString() + ",";
                            AmountPaid += Convert.ToDecimal(dr["AmountPaid"]);
                        }
                        lblInvoiceNumber.Text = lblInvoiceNumber.Text.Substring(0, lblInvoiceNumber.Text.Length - 1);
                        hdAmountPaid.Value = AmountPaid.ToString();
                    }
                    lnkPayment.Visible = false;
                }
               
            }
        }

        protected void btnReceipt_Click(object sender, EventArgs e)
        {
            List<string> selectedIDs = new List<string>();
            string InvoiceID = "";
            foreach (GridViewRow row in gvInvoices.Rows)
            {

                Label lblInvoiceID = row.FindControl("lblInvoiceID") as Label;
                Label lblCustomerID = row.FindControl("lblCustomerID") as Label;
                Label lblInvoiceNumber = row.FindControl("lblInvoiceNumber") as Label;
                Label lblTotalAmount = row.FindControl("lblTotalAmount") as Label;
                Label lblInvoiceDate = row.FindControl("lblInvoiceDate") as Label;
                LinkButton lnkPayment = (LinkButton)row.FindControl("lnkPayment");

                _ar.arVar.customerID = lblCustomerID.Text;
                Session["Invoices"] = lblInvoiceID.Text + ",";
                _ar.arVar.InvoiceNumber = lblInvoiceNumber.Text + ",";
                _ar.arVar.PayeeType = "Customer";
                ddlCustomers.Items.FindByValue(lblCustomerID.Text).Selected = true;
                string s = ddlCustomers.SelectedItem.ToString();
                _ar.arVar.PayerName = s;
                _ar.arVar.InvoiceAmount += Convert.ToDecimal(lblTotalAmount.Text);
                _ar.arVar.AmountPaid = Convert.ToDecimal(lnkPayment.Text);

            }

            Session["ARVariables"] = _ar.arVar;
            Response.Redirect("Receipts.aspx");
        }

        protected void gvInvoices_Sorting(object sender, GridViewSortEventArgs e)
        {
            DataTable dtrslt = (DataTable)ViewState["dirState"];
            if (dtrslt.Rows.Count > 0)
            {
                if (Convert.ToString(ViewState["sortdr"]) == "Asc")
                {
                    dtrslt.DefaultView.Sort = e.SortExpression + " Desc";
                    ViewState["sortdr"] = "Desc";
                }
                else
                {
                    dtrslt.DefaultView.Sort = e.SortExpression + " Asc";
                    ViewState["sortdr"] = "Asc";
                }
                gvInvoices.DataSource = dtrslt;
                gvInvoices.DataBind();


            }
        }

        protected void chkInvoice_CheckedChanged(object sender, EventArgs e)
        {
            decimal totalAmount = 0;
            string invoiceNo = "";
            decimal amountPaid = 0;

            foreach (RepeaterItem item in rptInvoice.Items)
            {
                CheckBox chk = (CheckBox)item.FindControl("chkInvoice");
                HiddenField hf = (HiddenField)item.FindControl("hfInvoiceID");

                if (chk != null && chk.Checked && hf != null)
                {
                    string invoiceID = hf.Value;

                    // Get invoice number
                    string text = "";

                    if (item.FindControl("lnkInvoice") is HyperLink lnk)
                    {
                        text = lnk.Text;
                    }

                    DataTable dt = _ar.GetInvoiceDetails(Convert.ToInt32(invoiceID));

                    if (dt.Rows.Count > 0)
                    {
                        invoiceNo += text + ",";

                        totalAmount += Convert.ToDecimal(dt.Rows[0]["TotalAmount"]);

                        amountPaid += Convert.ToDecimal(dt.Rows[0]["AmountPaid"]);
                    }
                }
            }

            if (invoiceNo.Length > 0)
            {
                invoiceNo = invoiceNo.TrimEnd(',');
            }

            hdInvoiceNumber.Value = invoiceNo;
            hdAmountPaid.Value = amountPaid.ToString("0.00");
            txtAmount.Text = totalAmount.ToString("0.00");
        }

        protected void gvQuotation_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "InvoiceGenerate")
            {
                Control ctl = e.CommandSource as Control;
                GridViewRow currentRow = ctl.NamingContainer as GridViewRow;
                int rowIndex = currentRow.RowIndex;
                int quotationMasterID = Convert.ToInt32(gvQuotation.DataKeys[rowIndex].Values["QuotationMasterID"]);
                int RevisionCount = Convert.ToInt32(gvQuotation.DataKeys[rowIndex].Values["RevisionCount"]);
                string url = "InvoiceGenerate.aspx?ID=" + quotationMasterID + "&c=" + RevisionCount.ToString();
                Response.Redirect(url);
            }
        }
    }
}