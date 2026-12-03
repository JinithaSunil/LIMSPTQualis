
using Irony;
using Microsoft.Office.Interop.Excel;
using Org.BouncyCastle.Asn1.Cmp;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace LIMS
{
    public partial class AssetMaintenance : System.Web.UI.Page
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["CM"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindAssets();
                BindFilterAssets();
                GenerateMaintenanceNo();
                BindMaintenance();

                txtMaintenanceDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                txtMaintenanceCost.Text = "0";
            }
        }

        private void BindAssets()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT AssetID, AssetCode + ' - ' + AssetName AS AssetDisplay
                FROM AssetMaster
                WHERE IsActive = 1
                ORDER BY AssetCode", con))
            {
                con.Open();

                ddlAsset.DataSource = cmd.ExecuteReader();
                ddlAsset.DataTextField = "AssetDisplay";
                ddlAsset.DataValueField = "AssetID";
                ddlAsset.DataBind();
            }

            ddlAsset.Items.Insert(0,
                new System.Web.UI.WebControls.ListItem("-- Select Asset --", ""));
        }

        private void BindFilterAssets()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT AssetID, AssetCode + ' - ' + AssetName AS AssetDisplay
                FROM AssetMaster
                WHERE IsActive = 1
                ORDER BY AssetCode", con))
            {
                con.Open();

                ddlFilterAsset.DataSource = cmd.ExecuteReader();
                ddlFilterAsset.DataTextField = "AssetDisplay";
                ddlFilterAsset.DataValueField = "AssetID";
                ddlFilterAsset.DataBind();
            }

            ddlFilterAsset.Items.Insert(0,
                new System.Web.UI.WebControls.ListItem("All Assets", ""));
        }

        private void GenerateMaintenanceNo()
        {
            txtMaintenanceNo.Text =
                "AM-" + DateTime.Now.ToString("yyyyMMddHHmmss");
        }

        protected void ddlAsset_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAssetInformation();
        }

        private void LoadAssetInformation()
        {
            lblAssetCode.Text = "-";
            lblAssetName.Text = "-";
            lblAssetLocation.Text = "-";

            int assetID;

            if (!int.TryParse(ddlAsset.SelectedValue, out assetID))
                return;

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT A.AssetCode, A.AssetName,
                       ISNULL(L.LocationName, '') AS LocationName
                FROM AssetMaster A
                LEFT JOIN AssetLocation L ON A.LocationID = L.LocationID
                WHERE A.AssetID = @AssetID", con))
            {
                cmd.Parameters.AddWithValue("@AssetID", assetID);
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        lblAssetCode.Text = Convert.ToString(dr["AssetCode"]);
                        lblAssetName.Text = Convert.ToString(dr["AssetName"]);
                        lblAssetLocation.Text = Convert.ToString(dr["LocationName"]);
                    }
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int assetID;
            decimal cost;

            if (!int.TryParse(ddlAsset.SelectedValue, out assetID))
            {
                ShowMessage("Please select an asset.", false);
                return;
            }

            if (string.IsNullOrWhiteSpace(ddlMaintenanceType.SelectedValue))
            {
                ShowMessage("Please select maintenance type.", false);
                return;
            }

            if (!decimal.TryParse(txtMaintenanceCost.Text,
                NumberStyles.Number, CultureInfo.InvariantCulture, out cost)
                || cost < 0)
            {
                ShowMessage("Enter a valid maintenance cost.", false);
                return;
            }

            DateTime maintenanceDate;
            if (!DateTime.TryParse(txtMaintenanceDate.Text, out maintenanceDate))
            {
                ShowMessage("Please enter a valid maintenance date.", false);
                return;
            }

            DateTime? scheduledDate = ParseDate(txtScheduledDate.Text);
            DateTime? completedDate = ParseDate(txtCompletedDate.Text);
            DateTime? nextDate = ParseDate(txtNextMaintenanceDate.Text);

            if (ddlStatus.SelectedValue == "Completed" && !completedDate.HasValue)
            {
                ShowMessage("Please enter the completed date for completed maintenance.", false);
                return;
            }

            if (completedDate.HasValue && completedDate.Value.Date < maintenanceDate.Date)
            {
                ShowMessage("Completed date cannot be earlier than maintenance date.", false);
                return;
            }

            int userID = GetUserID();
            int maintenanceID;
            bool isEdit = int.TryParse(hfMaintenanceID.Value, out maintenanceID);

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string sql;

                    if (isEdit)
                    {
                        sql = @"
                            UPDATE AssetMaintenance
                            SET AssetID = @AssetID,
                                MaintenanceType = @MaintenanceType,
                                MaintenanceDate = @MaintenanceDate,
                                ScheduledDate = @ScheduledDate,
                                CompletedDate = @CompletedDate,
                                ServiceProvider = @ServiceProvider,
                                Technician = @Technician,
                                Description = @Description,
                                WorkPerformed = @WorkPerformed,
                                MaintenanceCost = @MaintenanceCost,
                                NextMaintenanceDate = @NextMaintenanceDate,
                                Status = @Status,
                                Remarks = @Remarks,
                                ModifiedBy = @UserID,
                                ModifiedDate = GETDATE()
                            WHERE MaintenanceID = @MaintenanceID";
                    }
                    else
                    {
                        sql = @"
                            INSERT INTO AssetMaintenance
                            (
                                MaintenanceNo, AssetID, MaintenanceType,
                                MaintenanceDate, ScheduledDate, CompletedDate,
                                ServiceProvider, Technician, Description,
                                WorkPerformed, MaintenanceCost,
                                NextMaintenanceDate, Status, Remarks,
                                CreatedBy, CreatedDate
                            )
                            VALUES
                            (
                                @MaintenanceNo, @AssetID, @MaintenanceType,
                                @MaintenanceDate, @ScheduledDate, @CompletedDate,
                                @ServiceProvider, @Technician, @Description,
                                @WorkPerformed, @MaintenanceCost,
                                @NextMaintenanceDate, @Status, @Remarks,
                                @UserID, GETDATE()
                            )";
                    }

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        if (!isEdit)
                            cmd.Parameters.AddWithValue("@MaintenanceNo",
                                txtMaintenanceNo.Text);

                        cmd.Parameters.AddWithValue("@AssetID", assetID);
                        cmd.Parameters.AddWithValue("@MaintenanceType",
                            ddlMaintenanceType.SelectedValue);
                        cmd.Parameters.AddWithValue("@MaintenanceDate",
                            maintenanceDate.Date);

                        AddNullableDate(cmd, "@ScheduledDate", scheduledDate);
                        AddNullableDate(cmd, "@CompletedDate", completedDate);
                        AddNullableDate(cmd, "@NextMaintenanceDate", nextDate);

                        cmd.Parameters.AddWithValue("@ServiceProvider",
                            DbValue(txtServiceProvider.Text));
                        cmd.Parameters.AddWithValue("@Technician",
                            DbValue(txtTechnician.Text));
                        cmd.Parameters.AddWithValue("@Description",
                            DbValue(txtDescription.Text));
                        cmd.Parameters.AddWithValue("@WorkPerformed",
                            DbValue(txtWorkPerformed.Text));
                        cmd.Parameters.AddWithValue("@MaintenanceCost", cost);
                        cmd.Parameters.AddWithValue("@Status",
                            ddlStatus.SelectedValue);
                        cmd.Parameters.AddWithValue("@Remarks",
                            DbValue(txtRemarks.Text));
                        cmd.Parameters.AddWithValue("@UserID", userID);

                        if (isEdit)
                            cmd.Parameters.AddWithValue("@MaintenanceID",
                                maintenanceID);

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            ShowMessage("Maintenance record saved successfully.", true);
                            ClearForm();
                            BindMaintenance();
                        }
                        else
                        {
                            ShowMessage("No record was saved.", false);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                ShowMessage("Database error: " + ex.Message, false);
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, false);
            }
        }

        private DateTime? ParseDate(string value)
        {
            DateTime date;
            if (DateTime.TryParse(value, out date))
                return date.Date;

            return null;
        }

        private void AddNullableDate(SqlCommand cmd, string parameter, DateTime? value)
        {
            cmd.Parameters.Add(parameter, SqlDbType.Date).Value =
                value.HasValue ? (object)value.Value.Date : DBNull.Value;
        }

        private object DbValue(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? (object)DBNull.Value
                : value.Trim();
        }

        private int GetUserID()
        {
            int userID;
            return int.TryParse(Convert.ToString(Session["UserID"]), out userID)
                ? userID : 0;
        }

        private void BindMaintenance()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(@"
              SELECT
                        M.MaintenanceID,
                        M.MaintenanceNo,
                        A.AssetCode,
                        A.AssetName,
                        M.MaintenanceType,
                        M.StartDate AS ScheduledDate,
                        M.CompletionDate AS CompletedDate,
                        M.Cost AS MaintenanceCost,
                        M.Status
                    FROM AssetMaintenance M
                    INNER JOIN AssetMaster A
                        ON M.AssetID = A.AssetID
                    WHERE (@AssetID IS NULL OR M.AssetID = @AssetID)
                      AND (@Status = '' OR M.Status = @Status)
                    ORDER BY M.CreatedDate DESC", con))
            {
                int filterAssetID;
                object assetValue = int.TryParse(
                    ddlFilterAsset.SelectedValue, out filterAssetID)
                    ? (object)filterAssetID : DBNull.Value;

                cmd.Parameters.Add("@AssetID", SqlDbType.Int).Value = assetValue;
                cmd.Parameters.Add("@Status", SqlDbType.VarChar, 30).Value =
                    ddlFilterStatus.SelectedValue;

                System.Data.DataTable dt = new System.Data.DataTable();

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    da.Fill(dt);

                gvMaintenance.DataSource = dt;
                gvMaintenance.DataBind();
            }
        }

        protected void ddlFilterAsset_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindMaintenance();
        }

        protected void ddlFilterStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindMaintenance();
        }

        protected void gvMaintenance_RowCommand(object sender,
            System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditRecord")
            {
                int maintenanceID;
                if (int.TryParse(Convert.ToString(e.CommandArgument), out maintenanceID))
                    LoadMaintenance(maintenanceID);
            }
        }

        private void LoadMaintenance(int maintenanceID)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT *
                FROM AssetMaintenance
                WHERE MaintenanceID = @MaintenanceID", con))
            {
                cmd.Parameters.AddWithValue("@MaintenanceID", maintenanceID);
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.Read())
                        return;

                    hfMaintenanceID.Value = maintenanceID.ToString();
                    txtMaintenanceNo.Text = Convert.ToString(dr["MaintenanceNo"]);

                    ddlAsset.SelectedValue = Convert.ToString(dr["AssetID"]);
                    ddlMaintenanceType.SelectedValue =
                        Convert.ToString(dr["MaintenanceType"]);
                    ddlStatus.SelectedValue = Convert.ToString(dr["Status"]);

                    txtMaintenanceDate.Text =
                        Convert.ToDateTime(dr["MaintenanceDate"]).ToString("yyyy-MM-dd");

                    txtScheduledDate.Text = DateText(dr["ScheduledDate"]);
                    txtCompletedDate.Text = DateText(dr["CompletedDate"]);
                    txtNextMaintenanceDate.Text = DateText(dr["NextMaintenanceDate"]);

                    txtServiceProvider.Text = Convert.ToString(dr["ServiceProvider"]);
                    txtTechnician.Text = Convert.ToString(dr["Technician"]);
                    txtDescription.Text = Convert.ToString(dr["Description"]);
                    txtWorkPerformed.Text = Convert.ToString(dr["WorkPerformed"]);
                    txtMaintenanceCost.Text =
                        Convert.ToDecimal(dr["MaintenanceCost"]).ToString("0.00");
                    txtRemarks.Text = Convert.ToString(dr["Remarks"]);
                }
            }

            LoadAssetInformation();
            btnSave.Text = "Update Maintenance";
        }

        private string DateText(object value)
        {
            return value == DBNull.Value || value == null
                ? ""
                : Convert.ToDateTime(value).ToString("yyyy-MM-dd");
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            hfMaintenanceID.Value = "";
            txtMaintenanceNo.Text = "";
            ddlAsset.SelectedIndex = 0;
            ddlMaintenanceType.SelectedIndex = 0;
            ddlStatus.SelectedValue = "Scheduled";

            txtMaintenanceDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            txtScheduledDate.Text = "";
            txtCompletedDate.Text = "";
            txtNextMaintenanceDate.Text = "";
            txtServiceProvider.Text = "";
            txtTechnician.Text = "";
            txtDescription.Text = "";
            txtWorkPerformed.Text = "";
            txtMaintenanceCost.Text = "0";
            txtRemarks.Text = "";

            lblAssetCode.Text = "-";
            lblAssetName.Text = "-";
            lblAssetLocation.Text = "-";

            btnSave.Text = "Save Maintenance";
            GenerateMaintenanceNo();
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
