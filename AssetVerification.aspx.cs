
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class AssetVerification : Page
    {
        private readonly string conStr =
            ConfigurationManager.ConnectionStrings["CM"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindLocations();
                ClearForm();
            }
        }

        private void BindLocations()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT LocationID, LocationCode + ' - ' + LocationName AS LocationName
                FROM AssetLocation
                WHERE IsActive = 1
                ORDER BY LocationName", con))
            {
                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);

                ddlLocation.DataSource = dt;
                ddlLocation.DataTextField = "LocationName";
                ddlLocation.DataValueField = "LocationID";
                ddlLocation.DataBind();
            }

            ddlLocation.Items.Insert(0,
                new ListItem("-- All Locations --", ""));
        }

        private void ClearForm()
        {
            hdnVerificationID.Value = "";
            txtVerificationNo.Text =
                "AV-" + DateTime.Now.ToString("yyyyMMddHHmmss");

            txtVerificationDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            txtVerifiedBy.Text = Session["UserID"] == null
                ? ""
                : Session["UserID"].ToString();

            txtRemarks.Text = "";
            ddlLocation.SelectedIndex = 0;

            gvVerification.DataSource = null;
            gvVerification.DataBind();

            lblAssetCount.Text = "";
            lblMessage.Text = "";
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        protected void btnLoadAssets_Click(object sender, EventArgs e)
        {
            try
            {
                BindAssets();
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading assets: " + ex.Message, false);
            }
        }

        private void BindAssets()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT
                    A.AssetID,
                    A.AssetCode,
                    A.AssetName,
                    A.LocationID AS ExpectedLocationID,
                    ISNULL(L.LocationName, '') AS ExpectedLocation,
                    CAST('' AS NVARCHAR(500)) AS Remarks
                FROM AssetMaster A
                LEFT JOIN AssetLocation L
                    ON A.LocationID = L.LocationID
                WHERE A.IsActive = 1
                  AND (@LocationID IS NULL OR A.LocationID = @LocationID)
                ORDER BY A.AssetCode", con))
            {
                cmd.Parameters.Add("@LocationID", SqlDbType.Int).Value =
                    string.IsNullOrEmpty(ddlLocation.SelectedValue)
                        ? (object)DBNull.Value
                        : Convert.ToInt32(ddlLocation.SelectedValue);

                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);

                gvVerification.DataSource = dt;
                gvVerification.DataBind();

                lblAssetCount.Text = "Assets loaded: " + dt.Rows.Count;
            }
        }

        protected void btnSaveDraft_Click(object sender, EventArgs e)
        {
            SaveVerification("Draft");
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            SaveVerification("Submitted");
        }

        private void SaveVerification(string status)
        {
            try
            {
                if (gvVerification.Rows.Count == 0)
                {
                    ShowMessage("Please load assets before saving.", false);
                    return;
                }

                DateTime verificationDate;

                if (!DateTime.TryParseExact(
                    txtVerificationDate.Text,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out verificationDate))
                {
                    ShowMessage("Please enter a valid verification date.", false);
                    return;
                }

                int? verifiedBy = null;

                if (!string.IsNullOrWhiteSpace(txtVerifiedBy.Text))
                {
                    int userID;

                    if (!int.TryParse(txtVerifiedBy.Text, out userID))
                    {
                        ShowMessage("Invalid Verified By User ID.", false);
                        return;
                    }

                    verifiedBy = userID;
                }

                // Validate all detail rows before saving.
                foreach (GridViewRow row in gvVerification.Rows)
                {
                    DropDownList ddlPhysicalStatus =
                        row.FindControl("ddlPhysicalStatus") as DropDownList;

                    TextBox txtActualLocationID =
                        row.FindControl("txtActualLocationID") as TextBox;

                    int actualLocationID;

                    if (txtActualLocationID != null &&
                        !string.IsNullOrWhiteSpace(txtActualLocationID.Text) &&
                        !int.TryParse(txtActualLocationID.Text, out actualLocationID))
                    {
                        ShowMessage("Invalid Actual Location ID in row " +
                            (row.RowIndex + 1) + ".", false);
                        return;
                    }

                    if (status == "Submitted" &&
                        ddlPhysicalStatus != null &&
                        ddlPhysicalStatus.SelectedValue == "Pending")
                    {
                        ShowMessage("Complete physical verification for every asset before submitting.", false);
                        return;
                    }
                }

                int verificationID = 0;
                int.TryParse(hdnVerificationID.Value, out verificationID);

                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();

                    using (SqlTransaction tran = con.BeginTransaction())
                    {
                        try
                        {
                            if (verificationID == 0)
                            {
                                string headerSql = @"
                                    INSERT INTO AssetVerification
                                    (
                                        VerificationNo,
                                        VerificationDate,
                                        LocationID,
                                        VerifiedBy,
                                        Status,
                                        Remarks,
                                        CreatedBy,
                                        CreatedDate,
                                        SubmittedDate
                                    )
                                    VALUES
                                    (
                                        @VerificationNo,
                                        @VerificationDate,
                                        @LocationID,
                                        @VerifiedBy,
                                        @Status,
                                        @Remarks,
                                        @CreatedBy,
                                        GETDATE(),
                                        CASE WHEN @Status = 'Submitted'
                                             THEN GETDATE() ELSE NULL END
                                    );

                                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                                using (SqlCommand cmd = new SqlCommand(
                                    headerSql, con, tran))
                                {
                                    AddHeaderParameters(cmd, status, verificationDate, verifiedBy);

                                    verificationID = Convert.ToInt32(
                                        cmd.ExecuteScalar());
                                }
                            }
                            else
                            {
                                string headerSql = @"
                                    UPDATE AssetVerification
                                    SET
                                        VerificationDate = @VerificationDate,
                                        LocationID = @LocationID,
                                        VerifiedBy = @VerifiedBy,
                                        Status = @Status,
                                        Remarks = @Remarks,
                                        SubmittedDate =
                                            CASE WHEN @Status = 'Submitted'
                                                 THEN GETDATE()
                                                 ELSE SubmittedDate END
                                    WHERE VerificationID = @VerificationID
                                      AND Status = 'Draft'";

                                using (SqlCommand cmd = new SqlCommand(
                                    headerSql, con, tran))
                                {
                                    AddHeaderParameters(cmd, status, verificationDate, verifiedBy);

                                    cmd.Parameters.Add("@VerificationID",
                                        SqlDbType.Int).Value = verificationID;

                                    if (cmd.ExecuteNonQuery() == 0)
                                    {
                                        throw new Exception(
                                            "Only Draft verification records can be modified.");
                                    }
                                }

                                using (SqlCommand cmd = new SqlCommand(
                                    "DELETE FROM AssetVerificationDetails WHERE VerificationID = @ID",
                                    con, tran))
                                {
                                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value =
                                        verificationID;

                                    cmd.ExecuteNonQuery();
                                }
                            }

                            // Insert verification details
                            foreach (GridViewRow row in gvVerification.Rows)
                            {
                                int assetID = Convert.ToInt32(
                                    gvVerification.DataKeys[row.RowIndex].Value);

                                TextBox txtActualLocationID =
                                    row.FindControl("txtActualLocationID") as TextBox;

                                DropDownList ddlPhysicalStatus =
                                    row.FindControl("ddlPhysicalStatus") as DropDownList;

                                DropDownList ddlCondition =
                                    row.FindControl("ddlCondition") as DropDownList;

                                TextBox txtDetailRemarks =
                                    row.FindControl("txtDetailRemarks") as TextBox;

                                int expectedLocationID = 0;
                                int? actualLocationID = null;

                                int.TryParse(
                                    ((DataRowView)row.DataItem)?["ExpectedLocationID"]?.ToString(),
                                    out expectedLocationID);

                                if (txtActualLocationID != null &&
                                    !string.IsNullOrWhiteSpace(txtActualLocationID.Text))
                                {
                                    actualLocationID =
                                        Convert.ToInt32(txtActualLocationID.Text);
                                }

                                // Expected location is read from AssetMaster.
                                using (SqlCommand cmd = new SqlCommand(@"
                                    INSERT INTO AssetVerificationDetails
                                    (
                                        VerificationID,
                                        AssetID,
                                        ExpectedLocationID,
                                        ActualLocationID,
                                        PhysicalStatus,
                                        AssetCondition,
                                        Remarks
                                    )
                                    SELECT
                                        @VerificationID,
                                        A.AssetID,
                                        A.LocationID,
                                        @ActualLocationID,
                                        @PhysicalStatus,
                                        @AssetCondition,
                                        @Remarks
                                    FROM AssetMaster A
                                    WHERE A.AssetID = @AssetID", con, tran))
                                {
                                    cmd.Parameters.Add("@VerificationID",
                                        SqlDbType.Int).Value = verificationID;

                                    cmd.Parameters.Add("@AssetID",
                                        SqlDbType.Int).Value = assetID;

                                    cmd.Parameters.Add("@ActualLocationID",
                                        SqlDbType.Int).Value =
                                        (object)actualLocationID ?? DBNull.Value;

                                    cmd.Parameters.Add("@PhysicalStatus",
                                        SqlDbType.VarChar, 30).Value =
                                        ddlPhysicalStatus.SelectedValue;

                                    cmd.Parameters.Add("@AssetCondition",
                                        SqlDbType.VarChar, 30).Value =
                                        string.IsNullOrEmpty(ddlCondition.SelectedValue)
                                            ? (object)DBNull.Value
                                            : ddlCondition.SelectedValue;

                                    cmd.Parameters.Add("@Remarks",
                                        SqlDbType.NVarChar, 500).Value =
                                        string.IsNullOrWhiteSpace(txtDetailRemarks.Text)
                                            ? (object)DBNull.Value
                                            : txtDetailRemarks.Text.Trim();

                                    cmd.ExecuteNonQuery();
                                }
                            }

                            tran.Commit();
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }

                hdnVerificationID.Value = verificationID.ToString();

                ShowMessage(
                    status == "Submitted"
                        ? "Verification submitted successfully."
                        : "Verification draft saved successfully.",
                    true);
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, false);
            }
        }

        private void AddHeaderParameters(
            SqlCommand cmd,
            string status,
            DateTime verificationDate,
            int? verifiedBy)
        {
            cmd.Parameters.Add("@VerificationNo",
                SqlDbType.VarChar, 30).Value = txtVerificationNo.Text.Trim();

            cmd.Parameters.Add("@VerificationDate",
                SqlDbType.Date).Value = verificationDate;

            cmd.Parameters.Add("@LocationID",
                SqlDbType.Int).Value =
                string.IsNullOrEmpty(ddlLocation.SelectedValue)
                    ? (object)DBNull.Value
                    : Convert.ToInt32(ddlLocation.SelectedValue);

            cmd.Parameters.Add("@VerifiedBy",
                SqlDbType.Int).Value =
                (object)verifiedBy ?? DBNull.Value;

            cmd.Parameters.Add("@Status",
                SqlDbType.VarChar, 30).Value = status;

            cmd.Parameters.Add("@Remarks",
                SqlDbType.NVarChar, 500).Value =
                string.IsNullOrWhiteSpace(txtRemarks.Text)
                    ? (object)DBNull.Value
                    : txtRemarks.Text.Trim();

            if (status == "Draft")
            {
                object userID = Session["UserID"];

                cmd.Parameters.Add("@CreatedBy", SqlDbType.Int).Value =
                    userID == null
                        ? (object)DBNull.Value
                        : Convert.ToInt32(userID);
            }
            else
            {
                object userID = Session["UserID"];

                cmd.Parameters.Add("@CreatedBy", SqlDbType.Int).Value =
                    userID == null
                        ? (object)DBNull.Value
                        : Convert.ToInt32(userID);
            }
        }

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = success
                ? "d-block mt-3 text-success"
                : "d-block mt-3 text-danger";
        }
    }
}
