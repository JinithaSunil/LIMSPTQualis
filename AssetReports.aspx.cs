
using Irony;
using Org.BouncyCastle.Asn1.Cmp;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class AssetReports : System.Web.UI.Page
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["CM"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCategories();

                txtFromDate.Text = new DateTime(DateTime.Today.Year, 1, 1)
                    .ToString("yyyy-MM-dd");

                txtToDate.Text = DateTime.Today.ToString("yyyy-MM-dd");

                GenerateReport();
            }
        }

        private void BindCategories()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT AssetCategoryID, CategoryName
                FROM AssetCategory
                WHERE IsActive = 1
                ORDER BY CategoryName", con))
            {
                con.Open();

                ddlCategory.DataSource = cmd.ExecuteReader();
                ddlCategory.DataTextField = "CategoryName";
                ddlCategory.DataValueField = "AssetCategoryID";
                ddlCategory.DataBind();
            }

            ddlCategory.Items.Insert(0,
                new ListItem("All Categories", ""));
        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            GenerateReport();
        }

        private void GenerateReport()
        {
            DateTime? fromDate;
            DateTime? toDate;

            if (!ValidateDates(out fromDate, out toDate))
                return;

            try
            {
                DataTable dt = GetReportData(fromDate, toDate);

                gvAssetReport.DataSource = dt;
                gvAssetReport.DataBind();

                ViewState["AssetReportData"] = dt;

                UpdateSummary(dt);
                UpdateReportHeading();

                lblMessage.Text = dt.Rows.Count + " record(s) found.";
                lblMessage.CssClass = "text-success d-block mb-3";
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error generating report: " + ex.Message;
                lblMessage.CssClass = "alert alert-danger d-block";
            }
        }

        private bool ValidateDates(out DateTime? fromDate, out DateTime? toDate)
        {
            fromDate = null;
            toDate = null;

            DateTime from, to;

            if (!string.IsNullOrWhiteSpace(txtFromDate.Text))
            {
                if (!DateTime.TryParseExact(
                    txtFromDate.Text, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out from))
                {
                    ShowMessage("Invalid From Date.", false);
                    return false;
                }

                fromDate = from.Date;
            }

            if (!string.IsNullOrWhiteSpace(txtToDate.Text))
            {
                if (!DateTime.TryParseExact(
                    txtToDate.Text, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out to))
                {
                    ShowMessage("Invalid To Date.", false);
                    return false;
                }

                toDate = to.Date;
            }

            if (fromDate.HasValue && toDate.HasValue &&
                fromDate.Value > toDate.Value)
            {
                ShowMessage("From Date cannot be greater than To Date.", false);
                return false;
            }

            return true;
        }

        private DataTable GetReportData(DateTime? fromDate, DateTime? toDate)
        {
            string reportType = ddlReportType.SelectedValue;
            string sql = "";

            switch (reportType)
            {
                case "AssetRegister":

                    sql = @"
                        SELECT
                            A.AssetCode,
                            A.AssetName,
                            C.CategoryName,
                            A.SerialNumber,
                            A.Manufacturer,
                            A.ModelNumber,
                            A.PurchaseDate,
                            A.CapitalizationDate,
                            A.UsefulLifeMonths,
                            A.DepreciationMethod,
                            A.PurchaseCost,
                            A.AdditionalCost,
                            A.CapitalizedCost,
                            A.AccumulatedDepreciation,
                            A.BookValue,
                            L.LocationName,
                            A.DepartmentID,
                            A.Custodian,
                            A.AssetStatus
                        FROM AssetMaster A
                        LEFT JOIN AssetCategory C
                            ON A.AssetCategoryID = C.AssetCategoryID
                        LEFT JOIN AssetLocation L
                            ON A.LocationID = L.LocationID
                        WHERE
                            (@FromDate IS NULL OR A.PurchaseDate >= @FromDate)
                            AND (@ToDate IS NULL OR A.PurchaseDate < DATEADD(DAY, 1, @ToDate))
                            AND (@CategoryID IS NULL OR A.AssetCategoryID = @CategoryID)
                            AND (@Status = '' OR A.AssetStatus = @Status)
                        ORDER BY A.AssetCode";

                    break;

                case "Depreciation":

                    sql = @"
                        SELECT
                            A.AssetCode,
                            A.AssetName,
                            C.CategoryName,
                            D.FinancialYear,
                            D.DepreciationPeriod,
                            D.DepreciationMethod,
                            D.DepreciationRate,
                            D.OpeningBookValue,
                            D.DepreciationAmount,
                            D.ClosingBookValue,
                            D.Status
                        FROM AssetDepreciation D
                        INNER JOIN AssetMaster A
                            ON D.AssetID = A.AssetID
                        LEFT JOIN AssetCategory C
                            ON A.AssetCategoryID = C.AssetCategoryID
                        WHERE
                            (@FromDate IS NULL OR D.DepreciationPeriod >= @FromDate)
                            AND (@ToDate IS NULL OR D.DepreciationPeriod < DATEADD(DAY, 1, @ToDate))
                            AND (@CategoryID IS NULL OR A.AssetCategoryID = @CategoryID)
                            AND (@Status = '' OR D.Status = @Status)
                        ORDER BY D.DepreciationPeriod DESC, A.AssetCode";

                    break;

                case "Maintenance":

                    sql = @"
        SELECT
            M.MaintenanceNo,
            A.AssetCode,
            A.AssetName,
            C.CategoryName,
            M.MaintenanceType,
            M.StartDate AS ScheduledDate,
            M.CompletionDate AS CompletedDate,
            M.VendorID,
            M.Description,
            M.Cost AS MaintenanceCost,
            M.Status,
            M.CreatedDate
        FROM AssetMaintenance M
        INNER JOIN AssetMaster A
            ON M.AssetID = A.AssetID
        LEFT JOIN AssetCategory C
            ON A.AssetCategoryID = C.AssetCategoryID
        WHERE
            (@FromDate IS NULL OR M.StartDate >= @FromDate)
            AND (@ToDate IS NULL OR M.StartDate < DATEADD(DAY, 1, @ToDate))
            AND (@CategoryID IS NULL OR A.AssetCategoryID = @CategoryID)
            AND (@Status = '' OR M.Status = @Status)
        ORDER BY M.StartDate DESC";

                    break;

                    break;

                case "Disposal":

                    sql = @"
        SELECT
            D.DisposalId,
            D.DisposalId AS DisposalNo,
            A.AssetCode,
            A.AssetName,
            C.CategoryName,
            D.DisposalDate,
            D.DisposalAmount,
            D.CurrencyCode,
            D.LossOrGain,
            D.Notes
        FROM AssetDisposal D
        INNER JOIN AssetMaster A
            ON D.AssetId = A.AssetID
        LEFT JOIN AssetCategory C
            ON A.AssetCategoryID = C.AssetCategoryID
        WHERE
            (@FromDate IS NULL OR D.DisposalDate >= @FromDate)
            AND (@ToDate IS NULL OR D.DisposalDate < DATEADD(DAY, 1, @ToDate))
            AND (@CategoryID IS NULL OR A.AssetCategoryID = @CategoryID)
        ORDER BY D.DisposalDate DESC";

                    break;

                default:
                    throw new Exception("Invalid report type.");
            }

            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@FromDate", SqlDbType.Date).Value =
                    fromDate.HasValue ? (object)fromDate.Value : DBNull.Value;

                cmd.Parameters.Add("@ToDate", SqlDbType.Date).Value =
                    toDate.HasValue ? (object)toDate.Value : DBNull.Value;

                int categoryID;
                object categoryValue = int.TryParse(
                    ddlCategory.SelectedValue, out categoryID)
                    ? (object)categoryID : DBNull.Value;

                cmd.Parameters.Add("@CategoryID", SqlDbType.Int).Value =
                    categoryValue;

                cmd.Parameters.Add("@Status", SqlDbType.VarChar, 30).Value =
                    ddlStatus.SelectedValue;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            return dt;
        }

        private void UpdateReportHeading()
        {
            switch (ddlReportType.SelectedValue)
            {
                case "AssetRegister":
                    lblReportHeading.Text = "Asset Register";
                    break;

                case "Depreciation":
                    lblReportHeading.Text = "Asset Depreciation Report";
                    break;

                case "Maintenance":
                    lblReportHeading.Text = "Asset Maintenance Report";
                    break;

                case "Disposal":
                    lblReportHeading.Text = "Asset Disposal Report";
                    break;
            }
        }

        private void UpdateSummary(DataTable dt)
        {
            lblTotalRecords.Text = dt.Rows.Count.ToString("N0");

            decimal totalCost = 0;
            decimal totalDepreciation = 0;
            decimal totalBookValue = 0;

            switch (ddlReportType.SelectedValue)
            {
                case "AssetRegister":

                    totalCost = GetColumnTotal(dt, "CapitalizedCost");
                    totalDepreciation = GetColumnTotal(dt, "AccumulatedDepreciation");
                    totalBookValue = GetColumnTotal(dt, "BookValue");

                    lblTotalDepreciation.Text = totalDepreciation.ToString("N2");
                    lblTotalBookValue.Text = totalBookValue.ToString("N2");
                    break;

                case "Depreciation":

                    totalCost = GetColumnTotal(dt, "OpeningBookValue");
                    totalDepreciation = GetColumnTotal(dt, "DepreciationAmount");
                    totalBookValue = GetColumnTotal(dt, "ClosingBookValue");

                    lblTotalDepreciation.Text = totalDepreciation.ToString("N2");
                    lblTotalBookValue.Text = totalBookValue.ToString("N2");
                    break;

                case "Maintenance":

                    totalCost = GetColumnTotal(dt, "MaintenanceCost");
                    totalDepreciation = totalCost;
                    totalBookValue = 0;

                    lblTotalDepreciation.Text = totalDepreciation.ToString("N2");
                    lblTotalBookValue.Text = "-";
                    break;

                case "Disposal":

                    totalCost = GetColumnTotal(dt, "BookValue");
                    totalDepreciation = GetColumnTotal(dt, "DisposalExpenses");
                    totalBookValue = GetColumnTotal(dt, "SaleProceeds");

                    lblTotalDepreciation.Text = totalDepreciation.ToString("N2");
                    lblTotalBookValue.Text = totalBookValue.ToString("N2");
                    break;
            }

            lblTotalCost.Text = totalCost.ToString("N2");
        }

        private decimal GetColumnTotal(DataTable dt, string columnName)
        {
            if (!dt.Columns.Contains(columnName))
                return 0;

            decimal total = 0;

            foreach (DataRow row in dt.Rows)
            {
                if (row[columnName] != DBNull.Value)
                    total += Convert.ToDecimal(row[columnName]);
            }

            return total;
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            DateTime? fromDate;
            DateTime? toDate;

            if (!ValidateDates(out fromDate, out toDate))
                return;

            try
            {
                DataTable dt = GetReportData(fromDate, toDate);

                if (dt.Rows.Count == 0)
                {
                    ShowMessage("There are no records to export.", false);
                    return;
                }

                string fileName = "AssetReport_" +
                    ddlReportType.SelectedValue + "_" +
                    DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";

                Response.Clear();
                Response.Buffer = true;
                Response.Charset = "";
                Response.ContentType = "application/vnd.ms-excel";
                Response.AddHeader("Content-Disposition",
                    "attachment;filename=" + fileName);

                using (System.IO.StringWriter sw = new System.IO.StringWriter())
                using (HtmlTextWriter hw = new HtmlTextWriter(sw))
                {
                    GridView exportGrid = new GridView();
                    exportGrid.AutoGenerateColumns = true;
                    exportGrid.DataSource = dt;
                    exportGrid.DataBind();

                    exportGrid.RenderControl(hw);

                    Response.Write("<html><head><meta charset='utf-8'></head><body>");
                    Response.Write(sw.ToString());
                    Response.Write("</body></html>");
                    Response.Flush();
                    Response.End();
                }
            }
            catch (System.Threading.ThreadAbortException)
            {
                // Response.End raises this exception after sending the file.
            }
            catch (Exception ex)
            {
                ShowMessage("Export error: " + ex.Message, false);
            }
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            // Required for rendering GridView outside the normal page form.
        }

        protected void gvAssetReport_RowDataBound(object sender,
            GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.ToolTip = "Asset report detail";
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ddlReportType.SelectedValue = "AssetRegister";
            ddlCategory.SelectedIndex = 0;
            ddlStatus.SelectedIndex = 0;

            txtFromDate.Text = new DateTime(DateTime.Today.Year, 1, 1)
                .ToString("yyyy-MM-dd");

            txtToDate.Text = DateTime.Today.ToString("yyyy-MM-dd");

            GenerateReport();
        }

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = success
                ? "alert alert-success d-block"
                : "alert alert-danger d-block";
        }
    }
}
