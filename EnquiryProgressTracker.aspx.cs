using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class EnquiryProgressTracker : Page
    {
        DAL.CM _cm = new DAL.CM();
        private const int PageSize = 8;
        private int CurrentPage
        {
            get { return ViewState["CurrentPage"] == null ? 0 : (int)ViewState["CurrentPage"]; }
            set { ViewState["CurrentPage"] = value; }
        }

        private DataTable AllEnquiries
        {
            get { return Session["EnquiryProgressTrackerData"] as DataTable; }
            set { Session["EnquiryProgressTrackerData"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //txtFromDate.Text = "";
                //txtToDate.Text = "";
                txtFromDate.Text = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).ToString("yyyy-MM-dd");
                txtToDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                txtFromDate.Text = "2026-09-01";
                txtToDate.Text = "2026-09-30";
                BindCustomerFilter();

                // DEMO ONLY: replace GetEnquiriesFromDatabase() with your SQL-backed query.
                AllEnquiries = _cm.GetEnquiriesFromDatabase();
                BindGrid();
            }
        }

        private void BindCustomerFilter()
        {
            ddlCustomer.Items.Clear();            
            DataTable dt = _cm.getEnquiryCompanies();
            if (dt.Rows.Count > 0)
            {
                ddlCustomer.DataSource = dt;
                ddlCustomer.DataTextField = "CompanyName";
                ddlCustomer.DataValueField = "CustomerMasterID";
                ddlCustomer.DataBind();
                ddlCustomer.Items.Insert(0, "All Customers");
            }
        }

        private DataTable GetDemoData()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("EnquiryID", typeof(int));
            dt.Columns.Add("EnquiryNo", typeof(string));
            dt.Columns.Add("CustomerName", typeof(string));
            dt.Columns.Add("EnquiryDate", typeof(DateTime));
            dt.Columns.Add("QuotationDate", typeof(DateTime));
            dt.Columns.Add("SampleDate", typeof(DateTime));
            dt.Columns.Add("TestingDate", typeof(DateTime));
            dt.Columns.Add("ReviewedDate", typeof(DateTime));
            dt.Columns.Add("AcceptedDate", typeof(DateTime));
            dt.Columns.Add("CurrentStage", typeof(int));
            dt.Columns.Add("Rejected", typeof(bool));
            dt.Columns.Add("ReportNo", typeof(string));
            dt.Columns.Add("ReportStatus", typeof(string));
            dt.Columns.Add("InvoiceStatus", typeof(string));
            dt.Columns.Add("TotalAmount", typeof(decimal));

            DateTime d = DateTime.Today;
            dt.Rows.Add(1042, "ENQ-1042", "Belia Global Kosmedika -1", d.AddDays(-21), d.AddDays(-20), d.AddDays(-18), d.AddDays(-15), d.AddDays(-13), d.AddDays(-12), 6, false, "RPT-2045", "Accepted", "Pending", 45000m);
            dt.Rows.Add(1045, "ENQ-1045", "XYZ Testing Pvt Ltd", d.AddDays(-22), d.AddDays(-21), d.AddDays(-19), d.AddDays(-16), d.AddDays(-13), DBNull.Value, 5, false, "RPT-2046", "Reviewed", "Pending", 32500m);
            dt.Rows.Add(1048, "ENQ-1048", "Belia Global Kosmedika -1", d.AddDays(-20), d.AddDays(-19), d.AddDays(-17), DBNull.Value, DBNull.Value, DBNull.Value, 4, false, "", "In Testing", "Not Applicable", 18000m);
            dt.Rows.Add(1050, "ENQ-1050", "LMN Chemical", d.AddDays(-19), d.AddDays(-18), DBNull.Value, DBNull.Value, DBNull.Value, DBNull.Value, 2, false, "", "Awaiting Samples", "Not Applicable", 27000m);
            dt.Rows.Add(1052, "ENQ-1052", "RST Industries", d.AddDays(-22), d.AddDays(-21), d.AddDays(-18), d.AddDays(-15), DBNull.Value, DBNull.Value, 5, true, "RPT-2050", "Rejected", "Pending", 22000m);
            dt.Rows.Add(1053, "ENQ-1053", "DEF Manufacturing", d.AddDays(-24), d.AddDays(-23), d.AddDays(-21), d.AddDays(-18), d.AddDays(-15), d.AddDays(-14), 6, false, "RPT-2051", "Accepted", "Invoiced", 60000m);
            dt.Rows.Add(1055, "ENQ-1055", "GHI Traders", d.AddDays(-20), d.AddDays(-18), d.AddDays(-18), DBNull.Value, DBNull.Value, DBNull.Value, 3, false, "", "Samples Received", "Not Applicable", 16500m);
            dt.Rows.Add(1056, "ENQ-1056", "JKL Enterprises", d.AddDays(-22), d.AddDays(-20), d.AddDays(-18), DBNull.Value, DBNull.Value, DBNull.Value, 4, false, "", "In Testing", "Not Applicable", 28000m);
            return dt;
        }
        //private void BindGrid()
        //{
        //    DataTable source = AllEnquiries;

        //    System.Diagnostics.Debug.WriteLine(
        //        "Source rows: " + source.Rows.Count);

        //    gvEnquiries.DataSource = source;
        //    gvEnquiries.DataBind();
        //}

        private void BindGrid()
        {
            DataTable source = AllEnquiries;

            if (source == null)
            {
                gvEnquiries.DataSource = null;
                gvEnquiries.DataBind();
                return;
            }

            var rows = source.AsEnumerable();
            // Customer filter
            string selectedCustomer = ddlCustomer.SelectedValue.Trim();

            if (!string.IsNullOrEmpty(selectedCustomer) &&
                !selectedCustomer.Equals(
                    "All Customers", StringComparison.OrdinalIgnoreCase))
            {
                rows = rows.Where(r =>
                    !r.IsNull("CustomerMasterID") &&
                    Convert.ToString(r["CustomerMasterID"]).Trim()
                        == selectedCustomer);
            }

            
            // Enquiry number filter
            if (!string.IsNullOrWhiteSpace(txtEnquiryNo.Text))
            {
                string enquiryNo = txtEnquiryNo.Text.Trim();

                rows = rows.Where(r =>
                    !r.IsNull("EnquiryNo") &&
                    Convert.ToString(r["EnquiryNo"])
                        .IndexOf(enquiryNo, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            
            // Report status filter
            string reportStatus = ddlReportStatus.SelectedValue.Trim();

            if (!string.IsNullOrWhiteSpace(reportStatus))
            {
                rows = rows.Where(r =>
                    !r.IsNull("ReportStatus") &&
                    Convert.ToString(r["ReportStatus"]).Trim()
                        .Equals(reportStatus, StringComparison.OrdinalIgnoreCase));
            }

            
            // Invoice status filter
            string invoiceStatus = ddlInvoiceStatus.SelectedValue.Trim();

            if (!string.IsNullOrWhiteSpace(invoiceStatus))
            {
                rows = rows.Where(r =>
                    !r.IsNull("InvoiceStatus") &&
                    Convert.ToString(r["InvoiceStatus"]).Trim()
                        .Equals(invoiceStatus, StringComparison.OrdinalIgnoreCase));
            }

            // Date filter
            DateTime fromDate, toDate;

            bool hasFrom = DateTime.TryParseExact(
                txtFromDate.Text.Trim(),
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out fromDate);

            bool hasTo = DateTime.TryParseExact(
                txtToDate.Text.Trim(),
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out toDate);

            if (hasFrom || hasTo)
            {
                rows = rows.Where(r =>
                {
                    if (r.IsNull("EnquiryDate"))
                        return false;

                    DateTime enquiryDate =
                        Convert.ToDateTime(r["EnquiryDate"]).Date;

                    return (!hasFrom || enquiryDate >= fromDate.Date) &&
                           (!hasTo || enquiryDate <= toDate.Date);
                });
            }

            // Build the filtered DataTable
            DataTable filtered = source.Clone();

            foreach (DataRow row in rows)
                filtered.ImportRow(row);

            
            // IMPORTANT: Bind the filtered result to the GridView
            gvEnquiries.DataSource = filtered;
            gvEnquiries.DataBind();

            // Summary counts based on the filtered enquiries
            int totalEnquiries = filtered.Rows.Count;
            lblTotal.Text = totalEnquiries.ToString();

            int reportsAccepted = filtered.AsEnumerable()
                .Count(r => !r.IsNull("ReportStatus") &&
                    r["ReportStatus"].ToString().Equals(
                        "Accepted", StringComparison.OrdinalIgnoreCase));
            lblAccepted.Text = reportsAccepted.ToString();

            int reportsReviewed = filtered.AsEnumerable()
                .Count(r => !r.IsNull("ReportStatus") &&
                    r["ReportStatus"].ToString().Equals(
                        "Reviewed", StringComparison.OrdinalIgnoreCase));
            lblReviewed.Text = reportsReviewed.ToString();

            int inTesting = filtered.AsEnumerable()
                .Count(r => !r.IsNull("ReportStatus") &&
                    r["ReportStatus"].ToString().Equals(
                        "In Testing", StringComparison.OrdinalIgnoreCase));
            lblTesting.Text = inTesting.ToString();

            int awaitingSamples = filtered.AsEnumerable()
                .Count(r => !r.IsNull("ReportStatus") &&
                    r["ReportStatus"].ToString().Equals(
                        "Awaiting Samples", StringComparison.OrdinalIgnoreCase));
            lblSamples.Text = awaitingSamples.ToString();

            int noQuotation = filtered.AsEnumerable()
                .Count(r => !r.IsNull("ReportStatus") &&
                    r["ReportStatus"].ToString().Equals(
                        "Awaiting Quotation", StringComparison.OrdinalIgnoreCase));
            lblNoQuotation.Text = noQuotation.ToString();
        }


        protected void btnSearch_Click(object sender, EventArgs e)
        {
            CurrentPage = 0;
            BindGrid();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtFromDate.Text = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).ToString("yyyy-MM-dd");
            txtToDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            txtEnquiryNo.Text = "";
            ddlCustomer.SelectedIndex = 0;
            ddlReportStatus.SelectedIndex = 0;
            ddlInvoiceStatus.SelectedIndex = 0;
            CurrentPage = 0;
            BindGrid();
        }

        protected void btnPrevious_Click(object sender, EventArgs e)
        {
            if (CurrentPage > 0) CurrentPage--;
            BindGrid();
        }

        protected void btnNext_Click(object sender, EventArgs e)
        {
            CurrentPage++;
            BindGrid();
        }

        protected void gvEnquiries_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewEnquiry")
            {
                int enquiryId;
                if (int.TryParse(Convert.ToString(e.CommandArgument), out enquiryId))
                {
                    // Replace with your enquiry detail page / route.
                    // Example: Response.Redirect("~/EnquiryDetails.aspx?EnquiryID=" + enquiryId);
                }
            }
        }

        protected void gvEnquiries_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            // Optional: add row-level formatting or access control here.
        }

        protected string DateLabel(object value)
        {
            if (value == null || value == DBNull.Value) return "—";
            DateTime date;
            return DateTime.TryParse(Convert.ToString(value), out date) ? date.ToString("dd MMM") : "—";
        }

        protected string StageClass(object dateValue, int stage, object currentStageValue, object rejectedValue)
        {
            bool rejected = rejectedValue != null && rejectedValue != DBNull.Value && Convert.ToBoolean(rejectedValue);
            int currentStage = currentStageValue == null || currentStageValue == DBNull.Value ? 1 : Convert.ToInt32(currentStageValue);
            bool completed = dateValue != null && dateValue != DBNull.Value;
            if (rejected && stage == currentStage) return "rejected";
            if (completed) return "done";
            if (stage == currentStage) return "current";
            if (stage == currentStage + 1 && currentStage == 4) return "progress";
            return "";
        }

        protected string StageSymbol(object dateValue, int stage, object currentStageValue, object rejectedValue)
        {
            bool rejected = rejectedValue != null && rejectedValue != DBNull.Value && Convert.ToBoolean(rejectedValue);
            int currentStage = currentStageValue == null || currentStageValue == DBNull.Value ? 1 : Convert.ToInt32(currentStageValue);
            if (rejected && stage == currentStage) return "<i class=\'bi bi-x-lg\' aria-hidden=\'true\'></i>";
            if (dateValue != null && dateValue != DBNull.Value) return "<i class=\'bi bi-check-lg\' aria-hidden=\'true\'></i>";
            if (stage == currentStage) return "<i class=\'bi bi-circle-fill\' aria-hidden=\'true\'></i>";
            return "";
        }

        protected string StatusCss(object statusValue)
        {
            string status = Convert.ToString(statusValue);
            switch (status)
            {
                case "Accepted":
                case "Invoiced": return "status-pill s-green";
                case "Reviewed":
                case "Samples Received": return "status-pill s-blue";
                case "In Testing":
                case "Pending": return "status-pill s-amber";
                case "Awaiting Samples": return "status-pill s-purple";
                case "Rejected": return "status-pill s-red";
                default: return "status-pill s-gray";
            }
        }
    }
}
