using LIMS.DAL;
using OpenXmlPowerTools;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class AP : System.Web.UI.Page
    {
        DAL.APModule _ap = new DAL.APModule();
        DAL.CM _cm = new DAL.CM();
        decimal grandTotal = 0;
        decimal subTotal = 0;
        decimal ppnRate = 0.11m; // 11% PPN (change if needed)
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadVendors();
                LoadInvoices();
                BindCurrency();
                Populate();
            }
        }
        private void Populate()
        {
            DataTable dt = _cm.getPurchasePaymentTerms();
            if (dt.Rows.Count > 0)
            {
                ddlPaymentTerms.DataSource = dt;
                ddlPaymentTerms.DataTextField = "PaymentTermName";
                ddlPaymentTerms.DataValueField = "PaymentTermID";
                ddlPaymentTerms.DataBind();
                ddlPaymentTerms.Items.Insert(0, "--Select Payment Terms--");
            }
        }
        private void BindCurrency()
        {
            ddlCurrency.DataSource = _cm.getCurrency();
            ddlCurrency.DataTextField = "CurrencyCode";
            ddlCurrency.DataValueField = "CurrencyID"; // or CurrencyCode
            ddlCurrency.DataBind();

            ddlCurrency.Items.Insert(0, new ListItem("--Select--", ""));
        }

        private void LoadVendors()
        {
            var vendors = _cm.getPOVendor();

            ddlVendors.DataSource = vendors;
            ddlVendors.DataTextField = "VendorName";
            ddlVendors.DataValueField = "VendorId";
            ddlVendors.DataBind();
            ddlVendors.Items.Insert(0, "Select Vendor");
        }

        private void LoadInvoices()
        {
            if (radFilter.SelectedIndex != -1)
            {
                DataTable dt1 = APModule.GetInvoices(radFilter.SelectedValue);
                gvInvoices.DataSource = dt1;
                gvInvoices.DataBind();
                ViewState["dirState"] = dt1;
                ViewState["sortdr"] = "Asc";
            }
        }
        private DataTable CalculateGRNAllocations(
    DataTable dtGRN,
    decimal subTotal,
    decimal ppn,
    decimal percentage)
        {
            DataTable dtAllocation = new DataTable();

            dtAllocation.Columns.Add("InwardID", typeof(int));
            dtAllocation.Columns.Add("SubTotalAmount", typeof(decimal));
            dtAllocation.Columns.Add("VATPercentage", typeof(decimal));
            dtAllocation.Columns.Add("VATAmount", typeof(decimal));
            dtAllocation.Columns.Add("InvoiceAmount", typeof(decimal));

            var grnGroups = dtGRN.AsEnumerable()
                .GroupBy(r => Convert.ToInt32(r["InwardID"]))
                .Select(g => new
                {
                    InwardID = g.Key,
                    Amount = g.Sum(r => Convert.ToDecimal(r["amount"]))
                })
                .OrderBy(x => x.InwardID)
                .ToList();

            decimal allocatedVAT = 0;

            for (int i = 0; i < grnGroups.Count; i++)
            {
                var grn = grnGroups[i];

                decimal grnVAT = 0;

                if (subTotal > 0 && i == grnGroups.Count - 1)
                {
                    grnVAT = ppn - allocatedVAT;
                }
                else if (subTotal > 0)
                {
                    grnVAT = Math.Round(
                        grn.Amount / subTotal * ppn,
                        2,
                        MidpointRounding.AwayFromZero);

                    allocatedVAT += grnVAT;
                }

                DataRow dr = dtAllocation.NewRow();

                dr["InwardID"] = grn.InwardID;
                dr["SubTotalAmount"] = grn.Amount;
                dr["VATPercentage"] = percentage;
                dr["VATAmount"] = grnVAT;
                dr["InvoiceAmount"] = grn.Amount + grnVAT;

                dtAllocation.Rows.Add(dr);
            }

            return dtAllocation;
        }
        protected void btnAddInvoice_Click(object sender, EventArgs e)
        {
            int flag = 0;

            DataTable dtGRN = Session["DT"] as DataTable;

            if (dtGRN == null || dtGRN.Rows.Count == 0)
            {
                ScriptManager.RegisterStartupScript(
                    this, GetType(), "msg",
                    "alert('No items found. Please add at least one GRN.');",
                    true);

                return;
            }

            if (txtVendorTaxInvoiceNumber.Text == "")
            {
                flag = 1;
                txtVendorTaxInvoiceNumber.BackColor = Color.LightPink;
            }
            else
                txtVendorTaxInvoiceNumber.BackColor = Color.Empty;

            if (txtInvoiceNumber.Text == "")
            {
                flag = 1;
                txtInvoiceNumber.BackColor = Color.LightPink;
            }
            else
                txtInvoiceNumber.BackColor = Color.Empty;

            if (txtInvoiceDate.Text == "")
            {
                flag = 1;
                txtInvoiceDate.BackColor = Color.LightPink;
            }
            else
                txtInvoiceDate.BackColor = Color.Empty;

            if (txtDueDate.Text == "")
            {
                flag = 1;
                txtDueDate.BackColor = Color.LightPink;
            }
            else
                txtDueDate.BackColor = Color.Empty;

            if (ddlPO.SelectedIndex == 0)
            {
                flag = 1;
                ddlPO.BackColor = Color.LightPink;
            }
            else
                ddlPO.BackColor = Color.Empty;

            if (ddlCurrency.SelectedIndex == 0)
            {
                flag = 1;
                ddlCurrency.BackColor = Color.LightPink;
            }
            else
                ddlCurrency.BackColor = Color.Empty;

            if (flag != 0)
                return;

            try
            {
                // 1. Recalculate subtotal from selected GRN records

                decimal subTotal = dtGRN.AsEnumerable()
                    .Sum(r => Convert.ToDecimal(r["amount"]));

                // 2. Calculate VAT

                decimal percentage = Convert.ToDecimal(hdPercentage.Value);

                decimal ppn = 0;

                if (hdVAT.Value == "1")
                {
                    ppn = Math.Round(
                        subTotal * percentage / 100,
                        2,
                        MidpointRounding.AwayFromZero);
                }

                decimal total = subTotal + ppn;

                // 3. Update invoice amounts

                hdTotal.Value = total.ToString();
                hdTotalVAT.Value = ppn.ToString();

                // 4. Calculate GRN-wise allocations

                DataTable dtAllocation = CalculateGRNAllocations(
                    dtGRN,
                    subTotal,
                    ppn,
                    percentage
                );

                // 5. Assign existing PI properties

                if (Session["EmployeeID"] != null)
                {
                    _ap.EmployeeID = Convert.ToInt32(
                        Session["EmployeeID"]);
                }

                _ap.VendorID = int.Parse(ddlVendors.SelectedValue);

                _ap.VendorTaxInvoiceNumber =
                    txtVendorTaxInvoiceNumber.Text;

                _ap.InvoiceNumber = txtInvoiceNumber.Text;

                _ap.InvoiceDate = DateTime.Parse(txtInvoiceDate.Text);

                _ap.DueDate = DateTime.Parse(txtDueDate.Text);

                _ap.CurrencyCode = ddlCurrency.SelectedItem.ToString();

                _ap.TotalAmount = total;

                _ap.TotalVAT = ppn;

                _ap.Status = "Pending";

                _ap.PurchaseOrderID = int.Parse(ddlPO.SelectedValue);

                _ap.AmountPaid = 0;

                _ap.Year = _ap.InvoiceDate.ToString("yyyy");

                // 6. Generate GRN IDs from Session data
                // Do not depend on hidden field values.

                string grnIDs = string.Join(",",
                    dtGRN.AsEnumerable()
                        .Select(r => Convert.ToInt32(r["InwardID"]))
                        .Distinct()
                        .OrderBy(id => id));

                _ap.GRNIDs = grnIDs;

                // 7. Generate PI number

                DataTable dtLast = _ap.GetLast("InvoiceAP", "PIYear", _ap.Year);

                if (dtLast.Rows.Count == 0)
                    _ap.Counter = 1;
                else
                    _ap.Counter = dtLast.Rows.Count + 1;

                _ap.Number =
                    _ap.Counter.ToString("D4") + "-" +
                    _ap.InvoiceDate.ToString("MM") + "-" +
                    _ap.Year + "/PQI-PI";

                // 8. Save PI and allocations together
                // Implement this method in your AP data-access class.

                int InvoiceID = _ap.AddInvoiceWithGRNAllocations(
                    _ap,
                    dtGRN,
                    dtAllocation
                );

                if (InvoiceID <= 0)
                {
                    throw new Exception("Purchase Invoice could not be saved.");
                }

                // 9. Clear session only after successful save

                Session.Remove("DT");

                Clear();
                ddlVendors.ClearSelection();

                LoadInvoices();

                string url = "generatePurchaseInvoice.aspx?i=" + InvoiceID;

                ScriptManager.RegisterStartupScript(
                    this,
                    this.GetType(),
                    "OpenInvoice",
                    $"window.open('{url}', '_blank');",
                    true
                );
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(
                    this,
                    GetType(),
                    "Error",
                    "alert('Error saving Purchase Invoice: " +
                    HttpUtility.JavaScriptStringEncode(ex.Message) +
                    "');",
                    true
                );
            }
        }
        protected void Clear()
        {
            // Clear Vendor and PO selection
            
            ddlPO.ClearSelection();

            // Clear invoice fields
            txtAmount.Text = "";
            txtVendorTaxInvoiceNumber.Text = "";
            txtInvoiceNumber.Text = "";
            txtInvoiceDate.Text = "";
            txtDueDate.Text = "";

            // Clear selected PO data
            ViewState["SelectedPO"] = null;
            ViewState["TotalPOAmount"] = 0m;

            gvSelectedPO.DataSource = null;
            gvSelectedPO.DataBind();

            // Clear GRN session data
            Session.Remove("DT");

            gvGRN.DataSource = null;
            gvGRN.DataBind();

            // Clear selected GRN if applicable
            if (ddlGRN.Items.Count > 0)
                ddlGRN.ClearSelection();
        }
        protected void getVendorDetails(string VendorID)
        {
            DataTable dt = _cm.GetVendor(VendorID);
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["VAT"].ToString() == "")
                {

                }
                else
                {
                    hdVAT.Value = dt.Rows[0]["VAT"].ToString();
                }
            }
        }
        protected void getPOList(string VendorID)
        {
            var invoices = APModule.GetPendingPurchaseInvoices(VendorID);
            if (invoices != null)
            {
                ddlPO.DataSource = invoices;
                ddlPO.DataTextField = "PONumber";
                ddlPO.DataValueField = "PurchaseOrderID";
                ddlPO.DataBind();
                ddlPO.Items.Insert(0, "Select PO");
                Session.Remove("DT");
                gvGRN.DataSource = null;
                gvGRN.DataBind();
            }
            else
            {
                ddlPO.DataSource = null;
                ddlPO.DataBind();
            }
        }
        protected void ddlPO_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlPO.SelectedIndex != 0)
            {
                DataTable dtGRN = _cm.getPOGRN(ddlPO.SelectedValue);
                if (dtGRN.Rows.Count > 0)
                {
                    ddlGRN.DataSource = dtGRN;
                    ddlGRN.DataTextField = "GRNNumber";
                    ddlGRN.DataValueField = "InwardID";
                    ddlGRN.DataBind();
                    ddlGRN.Items.Insert(0, "Select GRN");
                }
                else
                {
                    ddlGRN.DataSource = null;
                    ddlGRN.Items.Clear();
                    ddlGRN.DataBind();
                }
                    DataTable dtCurrency = _cm.getPOCurrency(ddlPO.SelectedValue);
                if (dtCurrency.Rows.Count > 0)
                {
                    ddlCurrency.ClearSelection();
                    ddlCurrency.Items.FindByText(dtCurrency.Rows[0]["CurrencyCode"].ToString()).Selected = true;
                    ddlCurrency.Enabled = false;
                }
                var PO = APModule.GetPO(ddlPO.SelectedValue);
                if (PO != null)
                {
                    ListItem item = ddlPaymentTerms.Items.FindByText(PO.Rows[0]["Payment"].ToString());

                    if (item != null)
                    {
                        ddlPaymentTerms.ClearSelection();
                        item.Selected = true;
                        ddlPaymentTerms.Enabled = false;
                        txtDueDate.Text = Convert.ToDateTime(PO.Rows[0]["DueDate"]).ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        ddlPaymentTerms.SelectedIndex = 0; // default item
                    }
                    txtAmount.Text = PO.Rows[0]["GrandTotal"].ToString();
                }

            }
        }

        protected void gvInvoices_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string POID = "", vendorID = "", PurchaseOrderID = "", purchaseInvoiceID="";

            int rowIndex = Convert.ToInt32(e.CommandArgument);
            POID = gvInvoices.DataKeys[rowIndex].Values["PurchaseOrderID"].ToString();
            purchaseInvoiceID = gvInvoices.DataKeys[rowIndex].Values["InvoiceID"].ToString();

            if (e.CommandName == "SelectPO")
            {
                // Retrieve the CommandArgument to identify the clicked row
                POID = e.CommandArgument.ToString();
                var PO = APModule.GetPO(POID);
                if (PO != null)
                {
                    vendorID = PO.Rows[0]["VendorID"].ToString();
                    PurchaseOrderID = PO.Rows[0]["PurchaseOrderID"].ToString();
                    string s = vendorID;
                    txtAmount.Text = PO.Rows[0]["GrandTotal"].ToString();
                }
            }
            if (e.CommandName == "Payments")
            {
                GridViewRow row = gvInvoices.Rows[rowIndex];
                LinkButton lnkPayment = (LinkButton)row.FindControl("lnkPayment");

                var PO = APModule.GetPO(POID);
                if (PO != null)
                {
                    _ap.apVar.purchaseInvoiceID = purchaseInvoiceID;
                    _ap.apVar.vendorID = vendorID;
                    _ap.apVar.PurchaseOrderID = PO.Rows[0]["PurchaseOrderID"].ToString();
                    _ap.apVar.PONumber = PO.Rows[0]["PONumber"].ToString();
                    _ap.apVar.SupplierInvoiceNo = PO.Rows[0]["InvoiceNumber"].ToString();
                    _ap.apVar.PayeeType = "Vendor";
                    vendorID = PO.Rows[0]["VendorID"].ToString();
                    string s = PO.Rows[0]["VendorName"].ToString();
                    _ap.apVar.PaymentType = "Vendor Payment";
                    _ap.apVar.PayeeName = s;
                    _ap.apVar.PODate = Convert.ToDateTime(PO.Rows[0]["PODate"].ToString());
                    _ap.apVar.POAmount = Convert.ToDecimal(PO.Rows[0]["GrandTotal"].ToString());
                    _ap.apVar.AmountPaid = Convert.ToDecimal(lnkPayment.Text);
                    Session["APVariables"] = _ap.apVar;
                    //Response.Redirect("Payments.aspx");
                    string url = "Payments.aspx";
                    ScriptManager.RegisterStartupScript(
                        this,
                        this.GetType(),
                        "OpenNewTab",
                        $"window.open('{url}', '_blank');",
                        true
                    );
                }
            }
        }

        protected void gvInvoices_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton lnkPayment = (e.Row.FindControl("lnkPayment") as LinkButton);
                HyperLink hypGRNReceipt = (e.Row.FindControl("hypGRNReceipt") as HyperLink);
                int PurchaseOrderID = Convert.ToInt32(gvInvoices.DataKeys[e.Row.RowIndex].Values["PurchaseOrderID"]);
                string InvoiceID = gvInvoices.DataKeys[e.Row.RowIndex].Values["InvoiceID"].ToString();
                DataTable dtPaid = _ap.GetPayments(PurchaseOrderID);
                if (dtPaid.Rows.Count > 0)
                {
                    lnkPayment.Text = dtPaid.Rows[0]["TotalPayments"].ToString();
                }
               
                string encodedInvoiceID = _cm.Encode(InvoiceID);

                hypGRNReceipt.NavigateUrl = "generategrnreceipt.aspx?ID=" + encodedInvoiceID;
            }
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

        protected void radFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadInvoices();
        }
        
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            if (ddlGRN.SelectedIndex != 0)
            {
                dt = _cm.GetGRNDetailsForPI(Convert.ToInt32(ddlGRN.SelectedValue));
                DataTable dtSession;

                if (Session["DT"] == null)
                {
                    Session["DT"] = dt;
                }
                else
                {
                    dtSession = (DataTable)Session["DT"];
                    int selectedGRNID = Convert.ToInt32(ddlGRN.SelectedValue);

                    bool grnExists = dtSession.AsEnumerable()
                        .Any(r => r.Field<int>("InwardID") == selectedGRNID);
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
                    gvGRN.DataSource = dt;
                    gvGRN.DataBind();
                }
                else
                {
                    gvGRN.DataSource = null;
                    gvGRN.DataBind();
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Session.Remove("DT");
            gvGRN.DataSource = null;
            gvGRN.DataBind();
        }

        protected void gvGRN_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                decimal amount = DataBinder.Eval(e.Row.DataItem, "Amount") == DBNull.Value
                    ? 0
                    : Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Amount"));

                subTotal += amount;
                // Get DataKey value
                string id = gvGRN.DataKeys[e.Row.RowIndex]["InwardID"].ToString();
                string VAT = gvGRN.DataKeys[e.Row.RowIndex]["VAT"].ToString();
                hdPercentage.Value = Convert.ToDecimal(gvGRN.DataKeys[e.Row.RowIndex]["Percentage"].ToString()).ToString();

                // Append to HiddenField
                if (string.IsNullOrEmpty(hdGRNID.Value))
                {
                    hdGRNID.Value = id;
                }
                else
                {
                    // split existing values
                    var ids = hdGRNID.Value.Split(',');

                    // add only if not already present
                    if (!ids.Contains(id))
                    {
                        hdGRNID.Value += "," + id;
                    }
                }
            }
            // Footer formatting
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                decimal ppn = 0; decimal total = 0;
                if (hdVAT.Value == "1")
                {
                    decimal Percentage = Convert.ToDecimal(hdPercentage.Value);
                    ppn = Math.Round(subTotal * (Percentage / 100), 2);
                    total = subTotal + ppn;
                    hdTotal.Value = total.ToString();
                    hdTotalVAT.Value = ppn.ToString();
                }
                else
                {
                    total = subTotal;
                    hdTotal.Value = total.ToString();
                    hdTotalVAT.Value = "0";
                }

                // --- MERGE columns 0 to 6 (up to Price-1) ---
                e.Row.Cells[0].ColumnSpan = 8;
                e.Row.Cells[0].Text =
                    "<div style='text-align:right'>Sub Total<br/>PPN<br/><b>Total</b></div>";

                // Hide merged cells
                for (int i = 1; i <= 7; i++)
                {
                    e.Row.Cells[i].Visible = false;
                }

                // Amount column
                e.Row.Cells[8].Text =
                    $"Rp {_cm.ToAnyCurrency("IDR", subTotal)}<br/>" +
                    $"Rp {_cm.ToAnyCurrency("IDR", ppn)}<br/>" +
                    $"<b>Rp {_cm.ToAnyCurrency("IDR", total)}</b>";

                e.Row.Cells[7].HorizontalAlign = HorizontalAlign.Right;
            }
        }

        protected void ddlVendors_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Retain selected vendor
            string selectedVendor = ddlVendors.SelectedItem.Text;

            // Clear everything else
            Clear();

            // Restore selected vendor
            if (ddlVendors.Items.FindByText(selectedVendor) != null)
            {
                ddlVendors.Items.FindByText(selectedVendor).Selected = true;
                getVendorDetails(ddlVendors.SelectedValue);
                getPOList(ddlVendors.SelectedValue);
            }            
        }
        protected string ToIDR(decimal value)
        {
            return _cm.ToAnyCurrency("IDR", value);
        }
        protected void btnAddPO_Click(object sender, EventArgs e)
        {
            if (ddlPO.SelectedIndex <= 0)
                return;

            string poID = ddlPO.SelectedValue;

            DataTable dtSelectedPO = ViewState["SelectedPO"] as DataTable;

            if (dtSelectedPO == null)
            {
                dtSelectedPO = new DataTable();

                dtSelectedPO.Columns.Add("POID", typeof(int));
                dtSelectedPO.Columns.Add("PONumber", typeof(string));
                dtSelectedPO.Columns.Add("PODate", typeof(DateTime));
                dtSelectedPO.Columns.Add("TotalAmount", typeof(decimal));
                dtSelectedPO.Columns.Add("Quantity", typeof(decimal));
                dtSelectedPO.Columns.Add("Discount", typeof(decimal));
            }

            bool exists = dtSelectedPO.AsEnumerable()
                            .Any(r => Convert.ToString(r["POID"]) == poID);

            if (exists)
            {
                BindSelectedPO(dtSelectedPO);
                return;
            }

            // Replace this with your existing PO details retrieval method
            DataTable dt = _cm.GetPODetails(poID);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];

                DataRow newRow = dtSelectedPO.NewRow();

                newRow["POID"] = poID;
                newRow["PONumber"] = dr["PONumber"];
                newRow["PODate"] = Convert.ToDateTime(dr["PODate"]);
                newRow["TotalAmount"] = Convert.ToDecimal(dr["TotalAmount"]);
                newRow["Quantity"] = Convert.ToDecimal(dr["Quantity"]);
                newRow["Discount"] = Convert.ToDecimal(dr["Discount"]);

                dtSelectedPO.Rows.Add(newRow);
            }

            ViewState["SelectedPO"] = dtSelectedPO;

            BindSelectedPO(dtSelectedPO);
        }
        private void BindSelectedPO(DataTable dt)
        {
            decimal totalAmount = 0;

            if (dt != null && dt.Rows.Count > 0)
            {
                totalAmount = Convert.ToDecimal(
                    dt.Compute("SUM(TotalAmount)", ""));
            }

            ViewState["TotalPOAmount"] = totalAmount;

            gvSelectedPO.DataSource = dt;
            gvSelectedPO.DataBind();

            txtAmount.Text = totalAmount.ToString("0.00");
        }
        protected void gvSelectedPO_RowDataBound(
    object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[1].Text = "TOTAL";

                e.Row.Cells[3].Text =
                    Convert.ToDecimal(ViewState["TotalPOAmount"] ?? 0)
                        .ToString("N2");

                e.Row.Cells[3].HorizontalAlign = HorizontalAlign.Right;

                e.Row.Font.Bold = true;
            }
        }
        protected void btnViewGRN_Click(object sender, EventArgs e)
        {
            if (ddlGRN.SelectedIndex <= 0)
                return;

            string grnID = ddlGRN.SelectedValue;
            string encodedEventID = _cm.Encode(grnID);
            string url = ResolveUrl("~/GenerateGRN.aspx?ID=" + encodedEventID);

            ScriptManager.RegisterStartupScript(
                this, GetType(), "ViewGRN",
                "window.open('" + url + "', '_blank');", true);
        }
    }
}