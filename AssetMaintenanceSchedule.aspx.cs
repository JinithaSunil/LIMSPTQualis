
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class AssetMaintenanceSchedule : Page
    {
        private readonly string conStr =
            ConfigurationManager.ConnectionStrings["CM"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindAssets();
                BindSchedules();
                ClearForm();
            }
        }

        private void BindAssets()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT AssetID,
                       AssetCode + ' - ' + AssetName AS AssetDisplay
                FROM AssetMaster
                WHERE IsActive = 1
                ORDER BY AssetCode", con))
            {
                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);

                ddlAsset.DataSource = dt;
                ddlAsset.DataTextField = "AssetDisplay";
                ddlAsset.DataValueField = "AssetID";
                ddlAsset.DataBind();
            }

            ddlAsset.Items.Insert(0,
                new ListItem("-- Select Asset --", ""));
        }

        private void BindSchedules(string search = "")
        {
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT
                    S.ScheduleID,
                    S.AssetID,
                    A.AssetCode,
                    A.AssetName,
                    S.MaintenanceType,
                    S.FrequencyDays,
                    S.LastMaintenanceDate,
                    S.NextDueDate,
                    S.EstimatedCost,
                    S.IsActive,
                    CASE
                        WHEN S.NextDueDate < CAST(GETDATE() AS DATE)
                            THEN 'Overdue'
                        WHEN S.NextDueDate <= DATEADD(DAY, 30, CAST(GETDATE() AS DATE))
                            THEN 'Due Soon'
                        ELSE 'Upcoming'
                    END AS DueStatus
                FROM AssetMaintenanceSchedule S
                INNER JOIN AssetMaster A ON S.AssetID = A.AssetID
                WHERE
                    (@Search = ''
                     OR A.AssetCode LIKE '%' + @Search + '%'
                     OR A.AssetName LIKE '%' + @Search + '%'
                     OR S.MaintenanceType LIKE '%' + @Search + '%')
                ORDER BY S.NextDueDate", con))
            {
                cmd.Parameters.Add("@Search", SqlDbType.VarChar, 150).Value =
                    search.Trim();

                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);

                gvSchedules.DataSource = dt;
                gvSchedules.DataBind();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlAsset.SelectedValue == "")
                {
                    ShowMessage("Please select an asset.", false);
                    return;
                }

                if (ddlMaintenanceType.SelectedValue == "")
                {
                    ShowMessage("Please select maintenance type.", false);
                    return;
                }

                int frequency;
                if (!int.TryParse(txtFrequencyDays.Text, out frequency) ||
                    frequency <= 0)
                {
                    ShowMessage("Enter a valid frequency in days.", false);
                    return;
                }

                DateTime nextDueDate;
                if (!DateTime.TryParseExact(
                    txtNextDueDate.Text,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out nextDueDate))
                {
                    ShowMessage("Please enter a valid next due date.", false);
                    return;
                }

                DateTime? lastDate = null;

                if (!string.IsNullOrWhiteSpace(txtLastMaintenanceDate.Text))
                {
                    DateTime parsedDate;

                    if (!DateTime.TryParseExact(
                        txtLastMaintenanceDate.Text,
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out parsedDate))
                    {
                        ShowMessage("Invalid last maintenance date.", false);
                        return;
                    }

                    lastDate = parsedDate;
                }

                int? vendorID = null;
                if (!string.IsNullOrWhiteSpace(txtVendorID.Text))
                {
                    int parsedVendor;
                    if (!int.TryParse(txtVendorID.Text, out parsedVendor))
                    {
                        ShowMessage("Invalid Vendor ID.", false);
                        return;
                    }

                    vendorID = parsedVendor;
                }

                decimal estimatedCost = 0;
                if (!string.IsNullOrWhiteSpace(txtEstimatedCost.Text) &&
                    !decimal.TryParse(txtEstimatedCost.Text, out estimatedCost))
                {
                    ShowMessage("Invalid estimated cost.", false);
                    return;
                }

                int scheduleID = 0;
                int.TryParse(hdnScheduleID.Value, out scheduleID);

                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();

                    string sql;

                    if (scheduleID == 0)
                    {
                        sql = @"
                            INSERT INTO AssetMaintenanceSchedule
                            (
                                AssetID, MaintenanceType, FrequencyDays,
                                LastMaintenanceDate, NextDueDate, VendorID,
                                EstimatedCost, Description, IsActive,
                                CreatedBy, CreatedDate
                            )
                            VALUES
                            (
                                @AssetID, @MaintenanceType, @FrequencyDays,
                                @LastMaintenanceDate, @NextDueDate, @VendorID,
                                @EstimatedCost, @Description, @IsActive,
                                @CreatedBy, GETDATE()
                            )";
                    }
                    else
                    {
                        sql = @"
                            UPDATE AssetMaintenanceSchedule
                            SET
                                AssetID = @AssetID,
                                MaintenanceType = @MaintenanceType,
                                FrequencyDays = @FrequencyDays,
                                LastMaintenanceDate = @LastMaintenanceDate,
                                NextDueDate = @NextDueDate,
                                VendorID = @VendorID,
                                EstimatedCost = @EstimatedCost,
                                Description = @Description,
                                IsActive = @IsActive
                            WHERE ScheduleID = @ScheduleID";
                    }

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add("@AssetID", SqlDbType.Int).Value =
                            Convert.ToInt32(ddlAsset.SelectedValue);

                        cmd.Parameters.Add("@MaintenanceType", SqlDbType.VarChar, 100).Value =
                            ddlMaintenanceType.SelectedValue;

                        cmd.Parameters.Add("@FrequencyDays", SqlDbType.Int).Value =
                            frequency;

                        cmd.Parameters.Add("@LastMaintenanceDate", SqlDbType.Date).Value =
                            (object)lastDate ?? DBNull.Value;

                        cmd.Parameters.Add("@NextDueDate", SqlDbType.Date).Value =
                            nextDueDate;

                        cmd.Parameters.Add("@VendorID", SqlDbType.Int).Value =
                            (object)vendorID ?? DBNull.Value;

                        cmd.Parameters.Add("@EstimatedCost", SqlDbType.Decimal).Value =
                            estimatedCost;

                        cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value =
                            string.IsNullOrWhiteSpace(txtDescription.Text)
                                ? (object)DBNull.Value
                                : txtDescription.Text.Trim();

                        cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value =
                            ddlStatus.SelectedValue == "1";

                        if (scheduleID == 0)
                        {
                            object userID = Session["UserID"];
                            cmd.Parameters.Add("@CreatedBy", SqlDbType.Int).Value =
                                userID == null ? (object)DBNull.Value : Convert.ToInt32(userID);
                        }
                        else
                        {
                            cmd.Parameters.Add("@ScheduleID", SqlDbType.Int).Value =
                                scheduleID;
                        }

                        cmd.ExecuteNonQuery();
                    }
                }

                ShowMessage("Maintenance schedule saved successfully.", true);
                ClearForm();
                BindSchedules(txtSearch.Text);
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, false);
            }
        }

        protected void gvSchedules_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditSchedule")
            {
                int scheduleID = Convert.ToInt32(e.CommandArgument);
                LoadSchedule(scheduleID);
            }
        }

        private void LoadSchedule(int scheduleID)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT *
                FROM AssetMaintenanceSchedule
                WHERE ScheduleID = @ScheduleID", con))
            {
                cmd.Parameters.Add("@ScheduleID", SqlDbType.Int).Value = scheduleID;

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        hdnScheduleID.Value = scheduleID.ToString();

                        ddlAsset.SelectedValue = dr["AssetID"].ToString();

                        if (ddlMaintenanceType.Items.FindByValue(
                            dr["MaintenanceType"].ToString()) != null)
                        {
                            ddlMaintenanceType.SelectedValue =
                                dr["MaintenanceType"].ToString();
                        }

                        txtFrequencyDays.Text = dr["FrequencyDays"].ToString();

                        txtLastMaintenanceDate.Text =
                            dr["LastMaintenanceDate"] == DBNull.Value
                                ? ""
                                : Convert.ToDateTime(dr["LastMaintenanceDate"])
                                    .ToString("yyyy-MM-dd");

                        txtNextDueDate.Text =
                            Convert.ToDateTime(dr["NextDueDate"])
                                .ToString("yyyy-MM-dd");

                        txtVendorID.Text =
                            dr["VendorID"] == DBNull.Value
                                ? ""
                                : dr["VendorID"].ToString();

                        txtEstimatedCost.Text = dr["EstimatedCost"].ToString();
                        txtDescription.Text =
                            dr["Description"] == DBNull.Value
                                ? ""
                                : dr["Description"].ToString();

                        ddlStatus.SelectedValue =
                            Convert.ToBoolean(dr["IsActive"]) ? "1" : "0";

                        ShowMessage("Schedule loaded for editing.", true);
                    }
                }
            }
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindSchedules(txtSearch.Text);
        }

        private void ClearForm()
        {
            hdnScheduleID.Value = "";
            ddlAsset.SelectedIndex = 0;
            ddlMaintenanceType.SelectedIndex = 0;
            txtFrequencyDays.Text = "";
            txtLastMaintenanceDate.Text = "";
            txtNextDueDate.Text = "";
            txtVendorID.Text = "";
            txtEstimatedCost.Text = "0.00";
            txtDescription.Text = "";
            ddlStatus.SelectedValue = "1";
        }

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = success
                ? "ms-3 text-success"
                : "ms-3 text-danger";
        }
    }
}
