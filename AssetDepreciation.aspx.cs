
using Irony;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class AssetDepreciation : System.Web.UI.Page
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings[
                "CM"].ConnectionString;

        private DataTable DepreciationTable
        {
            get { return ViewState["DepreciationTable"] as DataTable; }
            set { ViewState["DepreciationTable"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadFinancialYears();
                LoadCategories();

                GenerateRunNumber();

                txtPeriod.Text =
                    new DateTime(DateTime.Today.Year,
                        DateTime.Today.Month, 1)
                    .ToString("yyyy-MM-dd");

                txtCalculationDate.Text =
                    DateTime.Today.ToString("yyyy-MM-dd");

                DepreciationTable = CreateDepreciationTable();

                BindDepreciation();
                LoadRunHistory();
            }
        }

        // ----------------------------------
        // CREATE DEPRECIATION TABLE
        // ----------------------------------

        private DataTable CreateDepreciationTable()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("AssetID", typeof(int));
            dt.Columns.Add("AssetCode", typeof(string));
            dt.Columns.Add("AssetName", typeof(string));
            dt.Columns.Add("DepreciationMethod", typeof(string));
            dt.Columns.Add("DepreciationRate", typeof(decimal));
            dt.Columns.Add("OpeningBookValue", typeof(decimal));
            dt.Columns.Add("DepreciationAmount", typeof(decimal));
            dt.Columns.Add("ClosingBookValue", typeof(decimal));
            dt.Columns.Add("AccumulatedDepreciation", typeof(decimal));
            dt.Columns.Add("ResidualValue", typeof(decimal));

            return dt;
        }

        // ----------------------------------
        // LOAD FINANCIAL YEARS
        // ----------------------------------

        private void LoadFinancialYears()
        {
            ddlFinancialYear.Items.Clear();

            int year = DateTime.Today.Year;

            // Example financial year: April to March
            int startYear =
                DateTime.Today.Month >= 4 ? year : year - 1;

            for (int i = -2; i <= 2; i++)
            {
                int y = startYear + i;

                string fy = y + "-" + (y + 1);

                ddlFinancialYear.Items.Add(
                    new ListItem(fy, fy));
            }

            string currentFY =
                startYear + "-" + (startYear + 1);

            if (ddlFinancialYear.Items.FindByValue(
                currentFY) != null)
            {
                ddlFinancialYear.SelectedValue = currentFY;
            }
        }

        // ----------------------------------
        // LOAD CATEGORIES
        // ----------------------------------

        private void LoadCategories()
        {
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT AssetCategoryID, CategoryName
                    FROM AssetCategory
                    WHERE IsActive = 1
                    ORDER BY CategoryName";

                using (SqlDataAdapter da =
                    new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlCategory.DataSource = dt;
                    ddlCategory.DataTextField = "CategoryName";
                    ddlCategory.DataValueField = "AssetCategoryID";
                    ddlCategory.DataBind();

                    ddlCategory.Items.Insert(0,
                        new ListItem("-- All Categories --", ""));
                }
            }
        }

        // ----------------------------------
        // GENERATE RUN NUMBER
        // ----------------------------------

        private void GenerateRunNumber()
        {
            // Temporary number generation.
            // Replace with ERP document numbering.

            txtRunNumber.Text =
                "DEP-" +
                DateTime.Now.ToString("yyyyMMddHHmmssfff");
        }

        // ----------------------------------
        // CALCULATE DEPRECIATION
        // ----------------------------------

        protected void btnCalculate_Click(object sender, EventArgs e)
        {
            DateTime period;
            DateTime calculationDate;

            if (!DateTime.TryParse(txtPeriod.Text, out period) ||
                !DateTime.TryParse(txtCalculationDate.Text,
                    out calculationDate))
            {
                ShowMessage("Enter a valid depreciation period and calculation date.");
                return;
            }

            period = new DateTime(period.Year, period.Month, 1);

            DateTime periodEnd = period.AddMonths(1).AddDays(-1);

            if (periodEnd > calculationDate.Date)
            {
                ShowMessage("Calculation date cannot be earlier than the depreciation period end.");
                return;
            }

            if (string.IsNullOrWhiteSpace(ddlFinancialYear.SelectedValue))
            {
                ShowMessage("Select financial year.");
                return;
            }

            DataTable dt = CreateDepreciationTable();

            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT
                        A.AssetID,
                        A.AssetCode,
                        A.AssetName,
                        A.DepreciationMethod,
                        ISNULL(A.DepreciationRate, 0) AS DepreciationRate,
                        A.UsefulLifeMonths,
                        A.CapitalizationDate,
                        A.ResidualValue,
                        A.PurchaseCost + ISNULL(A.AdditionalCost, 0)
                            AS CapitalizedCost,
                        ISNULL(A.AccumulatedDepreciation, 0)
                            AS AccumulatedDepreciation,
                        A.BookValue,
                        A.AssetCategoryID
                    FROM AssetMaster A
                    WHERE A.IsActive = 1
                      AND A.AssetStatus = 'Active'
                      AND A.CapitalizationDate <= @PeriodEnd
                      AND A.DepreciationMethod IN ('SLM','WDV')
                      AND ISNULL(A.BookValue, 0) >
                          ISNULL(A.ResidualValue, 0)";

                if (!string.IsNullOrEmpty(ddlCategory.SelectedValue))
                {
                    query += " AND A.AssetCategoryID = @CategoryID";
                }

                if (!string.IsNullOrEmpty(ddlDepMethod.SelectedValue))
                {
                    query += " AND A.DepreciationMethod = @DepMethod";
                }

                query += @"
                    AND NOT EXISTS
                    (
                        SELECT 1
                        FROM AssetDepreciation D
                        WHERE D.AssetID = A.AssetID
                          AND D.DepreciationPeriod = @Period
                          AND D.Status = 'Posted'
                    )
                    ORDER BY A.AssetCode";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@PeriodEnd",
                        SqlDbType.Date).Value = periodEnd;

                    cmd.Parameters.Add("@Period",
                        SqlDbType.Date).Value = period;

                    if (!string.IsNullOrEmpty(ddlCategory.SelectedValue))
                    {
                        cmd.Parameters.Add("@CategoryID",
                            SqlDbType.Int).Value =
                            Convert.ToInt32(ddlCategory.SelectedValue);
                    }

                    if (!string.IsNullOrEmpty(ddlDepMethod.SelectedValue))
                    {
                        cmd.Parameters.Add("@DepMethod",
                            SqlDbType.VarChar, 20).Value =
                            ddlDepMethod.SelectedValue;
                    }

                    using (SqlDataAdapter da =
                        new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            DataTable result = CreateDepreciationTable();

            foreach (DataRow asset in dt.Rows)
            {
                int assetID = Convert.ToInt32(asset["AssetID"]);

                string method =
                    asset["DepreciationMethod"].ToString();

                decimal cost =
                    Convert.ToDecimal(asset["CapitalizedCost"]);

                decimal residual =
                    Convert.ToDecimal(asset["ResidualValue"]);

                decimal opening =
                    Convert.ToDecimal(asset["BookValue"]);

                decimal accumulated =
                    Convert.ToDecimal(
                        asset["AccumulatedDepreciation"]);

                decimal annualRate =
                    Convert.ToDecimal(asset["DepreciationRate"]);

                int usefulLife =
                    Convert.ToInt32(asset["UsefulLifeMonths"]);

                DateTime capitalizationDate =
                    Convert.ToDateTime(asset["CapitalizationDate"]);

                if (opening <= residual || opening <= 0)
                    continue;

                if (capitalizationDate > periodEnd)
                    continue;

                // Check whether this is the first eligible
                // depreciation period for this asset.

                if (capitalizationDate >= period.AddMonths(1))
                    continue;

                // Calculate monthly depreciation.

                decimal depreciation = 0;

                if (method == "SLM")
                {
                    if (usefulLife <= 0)
                        continue;

                    depreciation =
                        (cost - residual) / usefulLife;
                }
                else if (method == "WDV")
                {
                    if (annualRate <= 0 || annualRate >= 100)
                        continue;

                    // Effective monthly equivalent of annual WDV rate.
                    double monthlyRate =
                        1 - Math.Pow(
                            1 - ((double)annualRate / 100), 1.0 / 12.0);

                    depreciation =
                        opening * (decimal)monthlyRate;
                }

                depreciation = Math.Round(
                    depreciation, 2, MidpointRounding.AwayFromZero);

                // Never depreciate below residual value.

                decimal maximumDepreciation =
                    opening - residual;

                if (depreciation > maximumDepreciation)
                    depreciation = maximumDepreciation;

                if (depreciation <= 0)
                    continue;

                decimal closing = opening - depreciation;

                DataRow dr = result.NewRow();

                dr["AssetID"] = assetID;
                dr["AssetCode"] = asset["AssetCode"];
                dr["AssetName"] = asset["AssetName"];
                dr["DepreciationMethod"] = method;
                dr["DepreciationRate"] = annualRate;
                dr["OpeningBookValue"] = opening;
                dr["DepreciationAmount"] = depreciation;
                dr["ClosingBookValue"] = closing;
                dr["AccumulatedDepreciation"] =
                    accumulated + depreciation;
                dr["ResidualValue"] = residual;

                result.Rows.Add(dr);
            }

            DepreciationTable = result;

            BindDepreciation();

            if (result.Rows.Count == 0)
            {
                ShowMessage(
                    "No eligible assets found for depreciation.");
            }
            else
            {
                ShowMessage(
                    result.Rows.Count +
                    " asset(s) calculated successfully.");
            }

            btnSaveDraft.Enabled = result.Rows.Count > 0;
            btnPost.Enabled = false;
        }

        // ----------------------------------
        // BIND DEPRECIATION GRID
        // ----------------------------------

        private void BindDepreciation()
        {
            DataTable dt = DepreciationTable;

            gvDepreciation.DataSource = dt;
            gvDepreciation.DataBind();

            decimal opening = 0;
            decimal depreciation = 0;
            decimal closing = 0;

            if (dt != null)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    opening += Convert.ToDecimal(
                        dr["OpeningBookValue"]);

                    depreciation += Convert.ToDecimal(
                        dr["DepreciationAmount"]);

                    closing += Convert.ToDecimal(
                        dr["ClosingBookValue"]);
                }
            }

            lblOpeningValue.Text = opening.ToString("N2");
            lblDepreciation.Text = depreciation.ToString("N2");
            lblClosingValue.Text = closing.ToString("N2");
        }

        // ----------------------------------
        // SAVE DEPRECIATION DRAFT
        // ----------------------------------

        protected void btnSaveDraft_Click(object sender, EventArgs e)
        {
            SaveDepreciationRun("Draft");
        }

        private void SaveDepreciationRun(string status)
        {
            DataTable dt = DepreciationTable;

            if (dt == null || dt.Rows.Count == 0)
            {
                ShowMessage("Calculate depreciation before saving.");
                return;
            }

            int userID = Convert.ToInt32(Session["UserID"]);

            DateTime period =
                Convert.ToDateTime(txtPeriod.Text);

            period = new DateTime(period.Year, period.Month, 1);

            DateTime calculationDate =
                Convert.ToDateTime(txtCalculationDate.Text);

            decimal totalOpening =
                Convert.ToDecimal(lblOpeningValue.Text);

            decimal totalDepreciation =
                Convert.ToDecimal(lblDepreciation.Text);

            decimal totalClosing =
                Convert.ToDecimal(lblClosingValue.Text);

            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                con.Open();

                using (SqlTransaction tran =
                    con.BeginTransaction())
                {
                    try
                    {
                        int runID = 0;

                        string runQuery = @"
                            INSERT INTO AssetDepreciationRun
                            (
                                RunNumber,
                                FinancialYear,
                                DepreciationPeriod,
                                CalculationDate,
                                TotalOpeningValue,
                                TotalDepreciation,
                                TotalClosingValue,
                                Status,
                                CreatedBy,
                                CreatedDate
                            )
                            VALUES
                            (
                                @RunNumber,
                                @FinancialYear,
                                @Period,
                                @CalculationDate,
                                @Opening,
                                @Depreciation,
                                @Closing,
                                @Status,
                                @CreatedBy,
                                GETDATE()
                            );

                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        using (SqlCommand cmd =
                            new SqlCommand(runQuery, con, tran))
                        {
                            cmd.Parameters.AddWithValue(
                                "@RunNumber", txtRunNumber.Text);

                            cmd.Parameters.AddWithValue(
                                "@FinancialYear",
                                ddlFinancialYear.SelectedValue);

                            cmd.Parameters.AddWithValue(
                                "@Period", period);

                            cmd.Parameters.AddWithValue(
                                "@CalculationDate", calculationDate);

                            cmd.Parameters.AddWithValue(
                                "@Opening", totalOpening);

                            cmd.Parameters.AddWithValue(
                                "@Depreciation", totalDepreciation);

                            cmd.Parameters.AddWithValue(
                                "@Closing", totalClosing);

                            cmd.Parameters.AddWithValue(
                                "@Status", status);

                            cmd.Parameters.AddWithValue(
                                "@CreatedBy", userID);

                            runID =
                                Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        foreach (DataRow dr in dt.Rows)
                        {
                            string detailQuery = @"
                                INSERT INTO AssetDepreciation
                                (
                                    RunID,
                                    AssetID,
                                    FinancialYear,
                                    DepreciationPeriod,
                                    OpeningBookValue,
                                    DepreciationAmount,
                                    ClosingBookValue,
                                    DepreciationMethod,
                                    DepreciationRate,
                                    Status,
                                    CreatedBy,
                                    CreatedDate
                                )
                                VALUES
                                (
                                    @RunID,
                                    @AssetID,
                                    @FinancialYear,
                                    @Period,
                                    @Opening,
                                    @Depreciation,
                                    @Closing,
                                    @Method,
                                    @Rate,
                                    @Status,
                                    @CreatedBy,
                                    GETDATE()
                                )";

                            using (SqlCommand cmd =
                                new SqlCommand(detailQuery, con, tran))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@RunID", runID);

                                cmd.Parameters.AddWithValue(
                                    "@AssetID", dr["AssetID"]);

                                cmd.Parameters.AddWithValue(
                                    "@FinancialYear",
                                    ddlFinancialYear.SelectedValue);

                                cmd.Parameters.AddWithValue(
                                    "@Period", period);

                                cmd.Parameters.AddWithValue(
                                    "@Opening", dr["OpeningBookValue"]);

                                cmd.Parameters.AddWithValue(
                                    "@Depreciation",
                                    dr["DepreciationAmount"]);

                                cmd.Parameters.AddWithValue(
                                    "@Closing", dr["ClosingBookValue"]);

                                cmd.Parameters.AddWithValue(
                                    "@Method",
                                    dr["DepreciationMethod"]);

                                cmd.Parameters.AddWithValue(
                                    "@Rate", dr["DepreciationRate"]);

                                cmd.Parameters.AddWithValue(
                                    "@Status", status);

                                cmd.Parameters.AddWithValue(
                                    "@CreatedBy", userID);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();

                        hdnRunID.Value = runID.ToString();
                        txtRunNumber.Text =
                            txtRunNumber.Text;

                        ShowMessage(
                            "Depreciation run saved successfully.");

                        btnSaveDraft.Enabled = false;
                        btnPost.Enabled = false;

                        LoadRunHistory();
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        ShowMessage("Error: " + ex.Message);
                    }
                }
            }
        }

        // ----------------------------------
        // POST DEPRECIATION
        // ----------------------------------

        protected void btnPost_Click(object sender, EventArgs e)
        {
            // This action must be implemented with the
            // existing General Ledger posting engine.
            // Do not mark depreciation as Posted until
            // its journal has been successfully created.

            ShowMessage(
                "Connect this action to the General Ledger posting engine before production posting.");
        }

        // ----------------------------------
        // LOAD RUN HISTORY
        // ----------------------------------

        private void LoadRunHistory()
        {
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT
                        RunID,
                        RunNumber,
                        FinancialYear,
                        DepreciationPeriod,
                        TotalDepreciation,
                        Status
                    FROM AssetDepreciationRun
                    ORDER BY RunID DESC";

                using (SqlDataAdapter da =
                    new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvRuns.DataSource = dt;
                    gvRuns.DataBind();
                }
            }
        }

        // ----------------------------------
        // VIEW PREVIOUS RUN
        // ----------------------------------

        protected void gvRuns_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewRun")
            {
                int index = Convert.ToInt32(e.CommandArgument);

                int runID = Convert.ToInt32(
                    gvRuns.DataKeys[index].Value);

                LoadRunDetails(runID);
            }
        }

        private void LoadRunDetails(int runID)
        {
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT
                        D.AssetID,
                        A.AssetCode,
                        A.AssetName,
                        D.DepreciationMethod,
                        D.DepreciationRate,
                        D.OpeningBookValue,
                        D.DepreciationAmount,
                        D.ClosingBookValue,
                        D.AccumulatedDepreciation,
                        A.ResidualValue
                    FROM AssetDepreciation D
                    INNER JOIN AssetMaster A
                        ON D.AssetID = A.AssetID
                    WHERE D.RunID = @RunID";

                using (SqlDataAdapter da =
                    new SqlDataAdapter(query, con))
                {
                    da.SelectCommand.Parameters.AddWithValue(
                        "@RunID", runID);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    DepreciationTable = dt;

                    BindDepreciation();

                    hdnRunID.Value = runID.ToString();
                }

                string headerQuery = @"
                    SELECT *
                    FROM AssetDepreciationRun
                    WHERE RunID = @RunID";

                using (SqlCommand cmd =
                    new SqlCommand(headerQuery, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@RunID", runID);

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            txtRunNumber.Text =
                                dr["RunNumber"].ToString();

                            ddlFinancialYear.SelectedValue =
                                dr["FinancialYear"].ToString();

                            txtPeriod.Text =
                                Convert.ToDateTime(
                                    dr["DepreciationPeriod"])
                                .ToString("yyyy-MM-dd");

                            txtCalculationDate.Text =
                                Convert.ToDateTime(
                                    dr["CalculationDate"])
                                .ToString("yyyy-MM-dd");

                            txtStatus.Text =
                                dr["Status"].ToString();
                        }
                    }
                }
            }

            bool isDraft = txtStatus.Text == "Draft";

            btnSaveDraft.Enabled = false;
            btnPost.Enabled = isDraft;

            btnCalculate.Enabled = false;
            ddlFinancialYear.Enabled = false;
            txtPeriod.Enabled = false;
        }

        // ----------------------------------
        // CLEAR
        // ----------------------------------

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            hdnRunID.Value = "";

            txtStatus.Text = "Draft";

            GenerateRunNumber();

            txtPeriod.Text =
                new DateTime(DateTime.Today.Year,
                    DateTime.Today.Month, 1)
                .ToString("yyyy-MM-dd");

            txtCalculationDate.Text =
                DateTime.Today.ToString("yyyy-MM-dd");

            ddlCategory.SelectedIndex = 0;
            ddlDepMethod.SelectedIndex = 0;

            ddlFinancialYear.Enabled = true;
            txtPeriod.Enabled = true;
            btnCalculate.Enabled = true;

            btnSaveDraft.Enabled = false;
            btnPost.Enabled = false;

            DepreciationTable = CreateDepreciationTable();

            BindDepreciation();

            lblMessage.Text = "";
        }

        private void ShowMessage(string message)
        {
            lblMessage.Text = message;
        }
    }
}
