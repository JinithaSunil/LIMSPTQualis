
using Irony;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class AssetTransfer : System.Web.UI.Page
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings[
                "CM"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadLocations();
                LoadAssets();
                GenerateTransferNo();
                LoadTransferHistory();

                txtTransferDate.Text =
                    DateTime.Today.ToString("yyyy-MM-dd");

                txtStatus.Text = "Draft";

                ddlFromLocation.Items.Insert(0,
                    new ListItem("-- Current Location --", ""));

                ddlToLocation.Items.Insert(0,
                    new ListItem("-- Select Location --", ""));
            }
        }

        // ---------------------------------
        // LOAD LOCATIONS
        // ---------------------------------

        private void LoadLocations()
        {
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT LocationID, LocationName
                    FROM AssetLocation
                    WHERE IsActive = 1
                    ORDER BY LocationName";

                using (SqlDataAdapter da =
                    new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlFromLocation.DataSource = dt;
                    ddlFromLocation.DataTextField = "LocationName";
                    ddlFromLocation.DataValueField = "LocationID";
                    ddlFromLocation.DataBind();

                    ddlToLocation.DataSource = dt;
                    ddlToLocation.DataTextField = "LocationName";
                    ddlToLocation.DataValueField = "LocationID";
                    ddlToLocation.DataBind();
                }
            }
        }

        // ---------------------------------
        // LOAD ASSETS
        // ---------------------------------

        private void LoadAssets()
        {
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT AssetID,
                           AssetCode,
                           AssetName
                    FROM AssetMaster
                    WHERE IsActive = 1
                      AND AssetStatus = 'Active'
                    ORDER BY AssetCode";

                using (SqlDataAdapter da =
                    new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlAsset.DataSource = dt;
                    ddlAsset.DataTextField = "AssetCode";
                    ddlAsset.DataValueField = "AssetID";
                    ddlAsset.DataBind();

                    ddlAsset.Items.Insert(0,
                        new ListItem("-- Select Asset --", ""));
                }
            }
        }

        // ---------------------------------
        // GENERATE TRANSFER NUMBER
        // ---------------------------------

        private void GenerateTransferNo()
        {
            // Temporary numbering.
            // Replace with ERP document numbering.

            txtTransferNo.Text =
                "ATR-" +
                DateTime.Now.ToString("yyyyMMddHHmmssfff");
        }

        // ---------------------------------
        // LOAD CURRENT ASSET DETAILS
        // ---------------------------------

        protected void ddlAsset_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            ClearCurrentAllocation();

            int assetID;

            if (!int.TryParse(ddlAsset.SelectedValue, out assetID))
                return;

            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT AssetID,
                           AssetCode,
                           AssetName,
                           DepartmentID,
                           LocationID,
                           Custodian,
                           AssetStatus
                    FROM AssetMaster
                    WHERE AssetID = @AssetID
                      AND IsActive = 1";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@AssetID",
                        SqlDbType.Int).Value = assetID;

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            if (dr["AssetStatus"].ToString() != "Active")
                            {
                                ShowMessage(
                                    "Only active assets can be transferred.");
                                ddlAsset.SelectedIndex = 0;
                                return;
                            }

                            txtFromDepartment.Text =
                                dr["DepartmentID"] == DBNull.Value
                                    ? ""
                                    : dr["DepartmentID"].ToString();

                            txtFromCustodian.Text =
                                dr["Custodian"] == DBNull.Value
                                    ? ""
                                    : dr["Custodian"].ToString();

                            if (dr["LocationID"] != DBNull.Value)
                            {
                                string locationID =
                                    dr["LocationID"].ToString();

                                if (ddlFromLocation.Items.FindByValue(
                                    locationID) != null)
                                {
                                    ddlFromLocation.SelectedValue =
                                        locationID;
                                }
                            }
                        }
                    }
                }
            }
        }

        private void ClearCurrentAllocation()
        {
            txtFromDepartment.Text = "";
            txtFromCustodian.Text = "";
            ddlFromLocation.SelectedIndex = 0;
        }

        // ---------------------------------
        // VALIDATE TRANSFER
        // ---------------------------------

        private bool ValidateTransfer()
        {
            int assetID;
            int departmentID;
            int locationID;
            DateTime transferDate;

            if (!int.TryParse(ddlAsset.SelectedValue, out assetID))
            {
                ShowMessage("Please select an asset.");
                return false;
            }

            if (!int.TryParse(txtToDepartment.Text, out departmentID)
                || departmentID <= 0)
            {
                ShowMessage("Enter a valid destination department ID.");
                return false;
            }

            if (!int.TryParse(ddlToLocation.SelectedValue, out locationID)
                || locationID <= 0)
            {
                ShowMessage("Please select destination location.");
                return false;
            }

            if (!DateTime.TryParse(
                txtTransferDate.Text, out transferDate))
            {
                ShowMessage("Enter a valid transfer date.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtReason.Text))
            {
                ShowMessage("Transfer reason is required.");
                return false;
            }

            int currentDepartment;

            if (int.TryParse(txtFromDepartment.Text,
                out currentDepartment) &&
                currentDepartment == departmentID &&
                ddlFromLocation.SelectedValue == locationID.ToString() &&
                txtFromCustodian.Text.Trim().Equals(
                    txtToCustodian.Text.Trim(),
                    StringComparison.OrdinalIgnoreCase))
            {
                ShowMessage("New allocation is identical to current allocation.");
                return false;
            }

            return true;
        }

        // ---------------------------------
        // SAVE DRAFT
        // ---------------------------------

        protected void btnSave_Click(object sender, EventArgs e)
        {
            SaveTransfer("Draft");
        }

        // ---------------------------------
        // SUBMIT FOR APPROVAL
        // ---------------------------------

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            SaveTransfer("Pending");
        }

        private void SaveTransfer(string status)
        {
            if (!ValidateTransfer())
                return;

            int assetID = Convert.ToInt32(ddlAsset.SelectedValue);

            int toDepartmentID =
                Convert.ToInt32(txtToDepartment.Text);

            int toLocationID =
                Convert.ToInt32(ddlToLocation.SelectedValue);

            int fromDepartmentID = 0;

            int.TryParse(txtFromDepartment.Text,
                out fromDepartmentID);

            int fromLocationID = 0;

            int.TryParse(ddlFromLocation.SelectedValue,
                out fromLocationID);

            DateTime transferDate =
                Convert.ToDateTime(txtTransferDate.Text);

            int userID = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                con.Open();

                using (SqlTransaction tran =
                    con.BeginTransaction())
                {
                    try
                    {
                        // Lock asset and check pending transfers.
                        string checkQuery = @"
                            SELECT A.AssetID
                            FROM AssetMaster A WITH (UPDLOCK, HOLDLOCK)
                            WHERE A.AssetID = @AssetID
                              AND A.IsActive = 1
                              AND A.AssetStatus = 'Active'
                              AND NOT EXISTS
                              (
                                  SELECT 1
                                  FROM AssetTransfer T WITH (UPDLOCK, HOLDLOCK)
                                  WHERE T.AssetID = A.AssetID
                                    AND T.Status = 'Pending'
                              )";

                        using (SqlCommand cmd =
                            new SqlCommand(checkQuery, con, tran))
                        {
                            cmd.Parameters.Add("@AssetID",
                                SqlDbType.Int).Value = assetID;

                            object result = cmd.ExecuteScalar();

                            if (result == null)
                            {
                                throw new Exception(
                                    "Asset is inactive or already has a pending transfer.");
                            }
                        }

                        string insertQuery = @"
                            INSERT INTO AssetTransfer
                            (
                                TransferNo,
                                AssetID,
                                FromLocationID,
                                ToLocationID,
                                FromDepartmentID,
                                ToDepartmentID,
                                FromCustodian,
                                ToCustodian,
                                TransferDate,
                                Reason,
                                Status,
                                CreatedBy,
                                CreatedDate
                            )
                            VALUES
                            (
                                @TransferNo,
                                @AssetID,
                                @FromLocationID,
                                @ToLocationID,
                                @FromDepartmentID,
                                @ToDepartmentID,
                                @FromCustodian,
                                @ToCustodian,
                                @TransferDate,
                                @Reason,
                                @Status,
                                @CreatedBy,
                                GETDATE()
                            );

                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        int transferID;

                        using (SqlCommand cmd =
                            new SqlCommand(insertQuery, con, tran))
                        {
                            cmd.Parameters.AddWithValue(
                                "@TransferNo", txtTransferNo.Text);

                            cmd.Parameters.AddWithValue(
                                "@AssetID", assetID);

                            cmd.Parameters.AddWithValue(
                                "@FromLocationID",
                                fromLocationID > 0
                                    ? (object)fromLocationID : DBNull.Value);

                            cmd.Parameters.AddWithValue(
                                "@ToLocationID", toLocationID);

                            cmd.Parameters.AddWithValue(
                                "@FromDepartmentID",
                                fromDepartmentID > 0
                                    ? (object)fromDepartmentID : DBNull.Value);

                            cmd.Parameters.AddWithValue(
                                "@ToDepartmentID", toDepartmentID);

                            cmd.Parameters.AddWithValue(
                                "@FromCustodian", txtFromCustodian.Text);

                            cmd.Parameters.AddWithValue(
                                "@ToCustodian", txtToCustodian.Text.Trim());

                            cmd.Parameters.AddWithValue(
                                "@TransferDate", transferDate);

                            cmd.Parameters.AddWithValue(
                                "@Reason", txtReason.Text.Trim());

                            cmd.Parameters.AddWithValue(
                                "@Status", status);

                            cmd.Parameters.AddWithValue(
                                "@CreatedBy", userID);

                            transferID =
                                Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        tran.Commit();

                        hdnTransferID.Value = transferID.ToString();

                        txtStatus.Text = status;

                        btnSave.Enabled = false;
                        btnSubmit.Enabled = false;

                        ShowMessage(
                            "Transfer " + txtTransferNo.Text +
                            " saved successfully. Status: " + status);

                        LoadTransferHistory();
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        ShowMessage(ex.Message);
                    }
                }
            }
        }

        // ---------------------------------
        // APPROVE TRANSFER
        // ---------------------------------

        protected void btnApprove_Click(object sender, EventArgs e)
        {
            int transferID;

            if (!int.TryParse(hdnTransferID.Value, out transferID))
            {
                ShowMessage("Select a pending transfer.");
                return;
            }

            int approvedBy = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                con.Open();

                using (SqlTransaction tran =
                    con.BeginTransaction())
                {
                    try
                    {
                        string query = @"
                            DECLARE @AssetID INT;
                            DECLARE @ToLocationID INT;
                            DECLARE @ToDepartmentID INT;
                            DECLARE @ToCustodian VARCHAR(150);

                            SELECT
                                @AssetID = AssetID,
                                @ToLocationID = ToLocationID,
                                @ToDepartmentID = ToDepartmentID,
                                @ToCustodian = ToCustodian
                            FROM AssetTransfer WITH (UPDLOCK, HOLDLOCK)
                            WHERE TransferID = @TransferID
                              AND Status = 'Pending';

                            IF @AssetID IS NULL
                                THROW 50001, 'Transfer is not pending.', 1;

                            UPDATE AssetMaster
                            SET LocationID = @ToLocationID,
                                DepartmentID = @ToDepartmentID,
                                Custodian = @ToCustodian,
                                ModifiedDate = GETDATE(),
                                ModifiedBy = @ApprovedBy
                            WHERE AssetID = @AssetID
                              AND AssetStatus = 'Active';

                            IF @@ROWCOUNT <> 1
                                THROW 50002, 'Asset could not be updated.', 1;

                            UPDATE AssetTransfer
                            SET Status = 'Approved',
                                ApprovedBy = @ApprovedBy,
                                ApprovedDate = GETDATE()
                            WHERE TransferID = @TransferID
                              AND Status = 'Pending';

                            IF @@ROWCOUNT <> 1
                                THROW 50003, 'Transfer approval failed.', 1;";

                        using (SqlCommand cmd =
                            new SqlCommand(query, con, tran))
                        {
                            cmd.Parameters.AddWithValue(
                                "@TransferID", transferID);

                            cmd.Parameters.AddWithValue(
                                "@ApprovedBy", approvedBy);

                            cmd.ExecuteNonQuery();
                        }

                        tran.Commit();

                        txtStatus.Text = "Approved";

                        ShowMessage(
                            "Asset transfer approved successfully.");

                        LoadTransferHistory();

                        btnApprove.Visible = false;
                        btnReject.Visible = false;
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        ShowMessage(ex.Message);
                    }
                }
            }
        }

        // ---------------------------------
        // REJECT TRANSFER
        // ---------------------------------

        protected void btnReject_Click(object sender, EventArgs e)
        {
            int transferID;

            if (!int.TryParse(hdnTransferID.Value, out transferID))
            {
                ShowMessage("Select a pending transfer.");
                return;
            }

            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                string query = @"
                    UPDATE AssetTransfer
                    SET Status = 'Rejected'
                    WHERE TransferID = @TransferID
                      AND Status = 'Pending'";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@TransferID", transferID);

                    con.Open();

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        txtStatus.Text = "Rejected";

                        ShowMessage(
                            "Asset transfer rejected successfully.");

                        LoadTransferHistory();

                        btnApprove.Visible = false;
                        btnReject.Visible = false;
                    }
                    else
                    {
                        ShowMessage(
                            "Transfer is not pending approval.");
                    }
                }
            }
        }

        // ---------------------------------
        // LOAD TRANSFER HISTORY
        // ---------------------------------

        private void LoadTransferHistory()
        {
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT
                        T.TransferID,
                        T.TransferNo,
                        A.AssetCode,
                        A.AssetName,
                        T.TransferDate,
                        FL.LocationName AS FromLocation,
                        TL.LocationName AS ToLocation,
                        T.Status
                    FROM AssetTransfer T
                    INNER JOIN AssetMaster A
                        ON T.AssetID = A.AssetID
                    LEFT JOIN AssetLocation FL
                        ON T.FromLocationID = FL.LocationID
                    LEFT JOIN AssetLocation TL
                        ON T.ToLocationID = TL.LocationID
                    ORDER BY T.TransferID DESC";

                using (SqlDataAdapter da =
                    new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvTransferHistory.DataSource = dt;
                    gvTransferHistory.DataBind();
                }
            }
        }

        // ---------------------------------
        // VIEW TRANSFER
        // ---------------------------------

        protected void gvTransferHistory_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewTransfer")
            {
                int index = Convert.ToInt32(e.CommandArgument);

                int transferID = Convert.ToInt32(
                    gvTransferHistory.DataKeys[index].Value);

                LoadTransferDetails(transferID);
            }
        }

        private void LoadTransferDetails(int transferID)
        {
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT T.*, A.AssetCode
                    FROM AssetTransfer T
                    INNER JOIN AssetMaster A
                        ON T.AssetID = A.AssetID
                    WHERE T.TransferID = @TransferID";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@TransferID", transferID);

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            hdnTransferID.Value =
                                transferID.ToString();

                            txtTransferNo.Text =
                                dr["TransferNo"].ToString();

                            txtTransferDate.Text =
                                Convert.ToDateTime(
                                    dr["TransferDate"])
                                .ToString("yyyy-MM-dd");

                            txtStatus.Text =
                                dr["Status"].ToString();

                            string assetID =
                                dr["AssetID"].ToString();

                            if (ddlAsset.Items.FindByValue(assetID) != null)
                                ddlAsset.SelectedValue = assetID;

                            txtFromDepartment.Text =
                                dr["FromDepartmentID"].ToString();

                            txtToDepartment.Text =
                                dr["ToDepartmentID"].ToString();

                            txtFromCustodian.Text =
                                dr["FromCustodian"].ToString();

                            txtToCustodian.Text =
                                dr["ToCustodian"].ToString();

                            txtReason.Text =
                                dr["Reason"].ToString();

                            string fromLocation =
                                dr["FromLocationID"] == DBNull.Value
                                ? ""
                                : dr["FromLocationID"].ToString();

                            string toLocation =
                                dr["ToLocationID"].ToString();

                            ddlFromLocation.SelectedValue =
                                ddlFromLocation.Items.FindByValue(
                                    fromLocation) != null
                                    ? fromLocation : "";

                            ddlToLocation.SelectedValue =
                                ddlToLocation.Items.FindByValue(
                                    toLocation) != null
                                    ? toLocation : "";
                        }
                    }
                }
            }

            bool pending = txtStatus.Text == "Pending";

            btnApprove.Visible = pending;
            btnReject.Visible = pending;

            btnSave.Enabled = false;
            btnSubmit.Enabled = false;

            ddlAsset.Enabled = false;
        }

        // ---------------------------------
        // CLEAR
        // ---------------------------------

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
            hdnTransferID.Value = "";

            txtTransferNo.Text = "";
            txtTransferDate.Text =
                DateTime.Today.ToString("yyyy-MM-dd");

            txtFromDepartment.Text = "";
            txtToDepartment.Text = "";

            txtFromCustodian.Text = "";
            txtToCustodian.Text = "";

            txtReason.Text = "";
            txtStatus.Text = "Draft";

            ddlAsset.SelectedIndex = 0;
            ddlFromLocation.SelectedIndex = 0;
            ddlToLocation.SelectedIndex = 0;

            ddlAsset.Enabled = true;

            btnSave.Enabled = true;
            btnSubmit.Enabled = true;

            btnApprove.Visible = false;
            btnReject.Visible = false;

            GenerateTransferNo();

            lblMessage.Text = "";
        }

        private void ShowMessage(string message)
        {
            lblMessage.Text = message;
        }
    }
}
