
using Irony;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Script.Serialization;

namespace LIMS
{
    public partial class AssetDashboard : System.Web.UI.Page
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["CM"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblAsOnDate.Text = "As on " + DateTime.Today.ToString("dd-MMM-yyyy");

                try
                {
                    LoadAssetSummary();
                    LoadMaintenanceSummary();
                    LoadDisposalSummary();
                    LoadCategoryChart();
                    LoadDepreciationChart();
                    LoadRecentMaintenance();
                    LoadRecentDisposals();
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Unable to load dashboard: " + ex.Message;
                    lblMessage.CssClass = "alert alert-danger d-block";
                }
            }
        }

        private void LoadAssetSummary()
        {
            string sql = @"
                SELECT
                    COUNT(*) AS TotalAssets,

                    SUM(CASE
                        WHEN ISNULL(IsActive, 0) = 1
                         AND ISNULL(AssetStatus, '') <> 'Disposed'
                        THEN 1 ELSE 0 END) AS ActiveAssets,

                    SUM(CASE
                        WHEN ISNULL(AssetStatus, '') = 'Disposed'
                        THEN 1 ELSE 0 END) AS DisposedAssets,

                    SUM(CASE
                        WHEN ISNULL(IsActive, 0) = 1
                         AND ISNULL(AssetStatus, '') <> 'Disposed'
                        THEN ISNULL(CapitalizedCost, ISNULL(PurchaseCost, 0)
                             + ISNULL(AdditionalCost, 0))
                        ELSE 0 END) AS CapitalizedValue,

                    SUM(CASE
                        WHEN ISNULL(IsActive, 0) = 1
                         AND ISNULL(AssetStatus, '') <> 'Disposed'
                        THEN ISNULL(AccumulatedDepreciation, 0)
                        ELSE 0 END) AS AccumulatedDepreciation,

                    SUM(CASE
                        WHEN ISNULL(IsActive, 0) = 1
                         AND ISNULL(AssetStatus, '') <> 'Disposed'
                        THEN ISNULL(BookValue, 0)
                        ELSE 0 END) AS NetBookValue

                FROM AssetMaster;";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        lblTotalAssets.Text =
                            GetInt(dr["TotalAssets"]).ToString("N0");

                        lblActiveAssets.Text =
                            GetInt(dr["ActiveAssets"]).ToString("N0");

                        lblDisposedAssets.Text =
                            GetInt(dr["DisposedAssets"]).ToString("N0");

                        lblCapitalizedValue.Text =
                            GetDecimal(dr["CapitalizedValue"]).ToString("N2");

                        lblAccumulatedDepreciation.Text =
                            GetDecimal(dr["AccumulatedDepreciation"]).ToString("N2");

                        lblNetBookValue.Text =
                            GetDecimal(dr["NetBookValue"]).ToString("N2");
                    }
                }
            }
        }

        private void LoadMaintenanceSummary()
        {
            string sql = @"
                SELECT
                    SUM(CASE
                        WHEN Status = 'Scheduled'
                         AND StartDate  >= CAST(GETDATE() AS DATE)
                        THEN 1 ELSE 0 END) AS ScheduledCount,

                    SUM(CASE
                        WHEN Status IN ('Scheduled', 'In Progress')
                         AND StartDate  < CAST(GETDATE() AS DATE)
                        THEN 1 ELSE 0 END) AS OverdueCount,

                    SUM(CASE
                        WHEN Status = 'In Progress'
                        THEN 1 ELSE 0 END) AS InProgressCount

                FROM AssetMaintenance
                WHERE Status NOT IN ('Completed', 'Cancelled');";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        lblScheduledMaintenance.Text =
                            GetInt(dr["ScheduledCount"]).ToString("N0");

                        lblOverdueMaintenance.Text =
                            GetInt(dr["OverdueCount"]).ToString("N0");

                        lblMaintenanceInProgress.Text =
                            GetInt(dr["InProgressCount"]).ToString("N0");
                    }
                }
            }
        }

        private void LoadDisposalSummary()
        {
            string sql = @"
                SELECT COUNT(*)
                FROM AssetDisposal";

            lblPendingDisposals.Text =
                ExecuteCount(sql).ToString("N0");
        }

        private int ExecuteCount(string sql)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                con.Open();

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private void LoadCategoryChart()
        {
            string sql = @"
                SELECT
                    C.CategoryName,
                    SUM(ISNULL(A.BookValue, 0)) AS CategoryValue
                FROM AssetMaster A
                INNER JOIN AssetCategory C
                    ON A.AssetCategoryID = C.AssetCategoryID
                WHERE A.IsActive = 1
                  AND ISNULL(A.AssetStatus, '') <> 'Disposed'
                GROUP BY C.CategoryName
                ORDER BY CategoryValue DESC;";

            DataTable dt = GetDataTable(sql);

            List<string> labels = new List<string>();
            List<decimal> values = new List<decimal>();

            foreach (DataRow row in dt.Rows)
            {
                labels.Add(Convert.ToString(row["CategoryName"]));
                values.Add(GetDecimal(row["CategoryValue"]));
            }

            JavaScriptSerializer serializer = new JavaScriptSerializer();

            hfCategoryLabels.Value = serializer.Serialize(labels);
            hfCategoryValues.Value = serializer.Serialize(values);
        }

        private void LoadDepreciationChart()
        {
            string sql = @"
                SELECT
                    DATEFROMPARTS(
                        YEAR(DepreciationPeriod),
                        MONTH(DepreciationPeriod), 1
                    ) AS PeriodDate,
                    SUM(DepreciationAmount) AS TotalDepreciation
                FROM AssetDepreciation
                WHERE DepreciationPeriod >=
                    DATEADD(MONTH, -5,
                        DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
                  AND DepreciationPeriod <
                    DATEADD(MONTH, 1,
                        DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
                  AND Status IN ('Approved', 'Posted')
                GROUP BY
                    YEAR(DepreciationPeriod),
                    MONTH(DepreciationPeriod)
                ORDER BY PeriodDate;";

            DataTable dt = GetDataTable(sql);

            Dictionary<string, decimal> monthlyValues =
                new Dictionary<string, decimal>();

            foreach (DataRow row in dt.Rows)
            {
                string key = Convert.ToDateTime(row["PeriodDate"])
                    .ToString("yyyy-MM");

                monthlyValues[key] =
                    GetDecimal(row["TotalDepreciation"]);
            }

            List<string> labels = new List<string>();
            List<decimal> values = new List<decimal>();

            DateTime firstMonth = new DateTime(
                DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-5);

            for (int i = 0; i < 6; i++)
            {
                DateTime month = firstMonth.AddMonths(i);
                string key = month.ToString("yyyy-MM");

                labels.Add(month.ToString("MMM yyyy"));

                values.Add(monthlyValues.ContainsKey(key)
                    ? monthlyValues[key] : 0);
            }

            JavaScriptSerializer serializer = new JavaScriptSerializer();

            hfDepreciationLabels.Value = serializer.Serialize(labels);
            hfDepreciationValues.Value = serializer.Serialize(values);

            // Current month depreciation
            string currentMonthSql = @"
                SELECT ISNULL(SUM(DepreciationAmount), 0)
                FROM AssetDepreciation
                WHERE DepreciationPeriod >=
                    DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)
                  AND DepreciationPeriod <
                    DATEADD(MONTH, 1,
                        DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
                  AND Status IN ('Approved', 'Posted');";

            decimal currentMonth = ExecuteDecimal(currentMonthSql);

            lblCurrentDepreciation.Text = currentMonth.ToString("N2");
        }

        private void LoadRecentMaintenance()
        {
            string sql = @"
                SELECT TOP 10
                    M.MaintenanceNo,
                    A.AssetCode,
                    M.MaintenanceType,
                    M.StartDate,
                    M.Status
                FROM AssetMaintenance M
                INNER JOIN AssetMaster A
                    ON M.AssetID = A.AssetID
                ORDER BY M.CreatedDate DESC;";

            gvRecentMaintenance.DataSource = GetDataTable(sql);
            gvRecentMaintenance.DataBind();
        }

        private void LoadRecentDisposals()
        {
            string sql = @"
                SELECT TOP 10
    D.DisposalId,
    D.DisposalId AS DisposalNo,
    A.AssetCode,
    A.AssetName,
    D.DisposalDate,
    D.DisposalAmount,
    D.CurrencyCode,
    D.LossOrGain AS GainLoss,
    D.Notes
FROM AssetDisposal D
INNER JOIN AssetMaster A
    ON D.AssetId = A.AssetID
ORDER BY D.DisposalDate DESC;";

            gvRecentDisposals.DataSource = GetDataTable(sql);
            gvRecentDisposals.DataBind();
        }

        private DataTable GetDataTable(string sql)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }

            return dt;
        }

        private decimal ExecuteDecimal(string sql)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                con.Open();

                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        private int GetInt(object value)
        {
            return value == DBNull.Value || value == null
                ? 0 : Convert.ToInt32(value);
        }

        private decimal GetDecimal(object value)
        {
            return value == DBNull.Value || value == null
                ? 0 : Convert.ToDecimal(value);
        }
    }
}
