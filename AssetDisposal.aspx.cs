
using Irony;
using Microsoft.Office.Interop.Excel;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace LIMS
{
    public partial class AssetDisposal : System.Web.UI.Page
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["CM"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindAssets();
                GenerateDisposalNo();
                txtDisposalDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                BindDisposals();
            }
        }

        private void BindAssets()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT AssetID,
                       AssetCode + ' - ' + AssetName AS AssetDisplay
                FROM AssetMaster
                WHERE IsActive = 1
                  AND ISNULL(AssetStatus, '') <> 'Disposed'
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

        private void GenerateDisposalNo()
        {
            txtDisposalNo.Text = "AD-" + DateTime.Now.ToString("yyyyMMddHHmmss");
        }

        protected void ddlAsset_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAssetInformation();
            CalculateGainLoss();
        }

        private void LoadAssetInformation()
        {
            lblAssetCode.Text = "-";
            lblAssetName.Text = "-";
            lblBookValue.Text = "0.00";
            lblAccumulatedDepreciation.Text = "0.00";

            int assetID;
            if (!int.TryParse(ddlAsset.SelectedValue, out assetID))
                return;

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT AssetCode, AssetName,
                       ISNULL(BookValue, 0) AS BookValue,
                       ISNULL(AccumulatedDepreciation, 0) AS AccumulatedDepreciation
                FROM AssetMaster
                WHERE AssetID = @AssetID
                  AND IsActive = 1
                  AND ISNULL(AssetStatus, '') <> 'Disposed'", con))
            {
                cmd.Parameters.Add("@AssetID", SqlDbType.Int).Value = assetID;
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        lblAssetCode.Text = Convert.ToString(dr["AssetCode"]);
                        lblAssetName.Text = Convert.ToString(dr["AssetName"]);

                        lblBookValue.Text =
                            Convert.ToDecimal(dr["BookValue"]).ToString("N2");

                        lblAccumulatedDepreciation.Text =
                            Convert.ToDecimal(dr["AccumulatedDepreciation"]).ToString("N2");
                    }
                }
            }
        }

        protected void Amount_TextChanged(object sender, EventArgs e)
        {
            CalculateGainLoss();
        }

        private void CalculateGainLoss()
        {
            decimal bookValue = ParseDecimal(lblBookValue.Text);
            decimal saleProceeds = ParseDecimal(txtSaleProceeds.Text);
            decimal expenses = ParseDecimal(txtDisposalExpenses.Text);

            txtGainLoss.Text =
                (saleProceeds - expenses - bookValue).ToString("N2");
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            SaveDisposal("Draft");
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            SaveDisposal("Pending Approval");
        }

        private void SaveDisposal(string status)
        {
            int assetID;
            decimal saleProceeds = ParseDecimal(txtSaleProceeds.Text);
            decimal expenses = ParseDecimal(txtDisposalExpenses.Text);

            if (!int.TryParse(ddlAsset.SelectedValue, out assetID))
            {
                ShowMessage("Please select an asset.", false);
                return;
            }

            if (string.IsNullOrWhiteSpace(ddlDisposalMethod.SelectedValue))
            {
                ShowMessage("Please select a disposal method.", false);
                return;
            }

            DateTime disposalDate;
            if (!DateTime.TryParse(txtDisposalDate.Text, out disposalDate))
            {
                ShowMessage("Please enter a valid disposal date.", false);
                return;
            }

            if (saleProceeds < 0 || expenses < 0)
            {
                ShowMessage("Sale proceeds and disposal expenses cannot be negative.", false);
                return;
            }

            int disposalID;
            bool isEdit = int.TryParse(hfDisposalID.Value, out disposalID);

            int userID = GetUserID();

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlTransaction tran = con.BeginTransaction())
                    {
                        try
                        {
                            decimal bookValue;
                            decimal accumulatedDepreciation;

                            // Read current asset values under lock.
                            using (SqlCommand assetCmd = new SqlCommand(@"
                                SELECT BookValue, AccumulatedDepreciation
                                FROM AssetMaster WITH (UPDLOCK, HOLDLOCK)
                                WHERE AssetID = @AssetID
                                  AND IsActive = 1
                                  AND ISNULL(AssetStatus, '') <> 'Disposed'", con, tran))
                            {
                                assetCmd.Parameters.Add("@AssetID", SqlDbType.Int).Value = assetID;

                                using (SqlDataReader dr = assetCmd.ExecuteReader())
                                {
                                    if (!dr.Read())
                                        throw new Exception("Asset is inactive, disposed or does not exist.");

                                    bookValue = dr["BookValue"] == DBNull.Value
                                        ? 0 : Convert.ToDecimal(dr["BookValue"]);

                                    accumulatedDepreciation =
                                        dr["AccumulatedDepreciation"] == DBNull.Value
                                        ? 0 : Convert.ToDecimal(dr["AccumulatedDepreciation"]);
                                }
                            }

                            decimal gainLoss = saleProceeds - expenses - bookValue;

                            string sql;

                            if (isEdit)
                            {
                                sql = @"
                                    UPDATE AssetDisposal
                                    SET AssetID = @AssetID,
                                        DisposalDate = @DisposalDate,
                                        DisposalMethod = @DisposalMethod,
                                        DisposalReason = @DisposalReason,
                                        BookValue = @BookValue,
                                        AccumulatedDepreciation = @AccumulatedDepreciation,
                                        SaleProceeds = @SaleProceeds,
                                        DisposalExpenses = @DisposalExpenses,
                                        GainLoss = @GainLoss,
                                        BuyerName = @BuyerName,
                                        ReferenceNumber = @ReferenceNumber,
                                        Remarks = @Remarks,
                                        Status = @Status,
                                        SubmittedBy = CASE WHEN @Status = 'Pending Approval'
                                                           THEN @UserID ELSE NULL END,
                                        SubmittedDate = CASE WHEN @Status = 'Pending Approval'
                                                             THEN GETDATE() ELSE NULL END
                                    WHERE DisposalID = @DisposalID
                                      AND Status IN ('Draft', 'Rejected')";
                            }
                            else
                            {
                                sql = @"
                                    INSERT INTO AssetDisposal
                                    (
                                        DisposalNo, AssetID, DisposalDate,
                                        DisposalMethod, DisposalReason,
                                        BookValue, AccumulatedDepreciation,
                                        SaleProceeds, DisposalExpenses, GainLoss,
                                        BuyerName, ReferenceNumber, Remarks,
                                        Status, CreatedBy, CreatedDate,
                                        SubmittedBy, SubmittedDate
                                    )
                                    VALUES
                                    (
                                        @DisposalNo, @AssetID, @DisposalDate,
                                        @DisposalMethod, @DisposalReason,
                                        @BookValue, @AccumulatedDepreciation,
                                        @SaleProceeds, @DisposalExpenses, @GainLoss,
                                        @BuyerName, @ReferenceNumber, @Remarks,
                                        @Status, @UserID, GETDATE(),
                                        CASE WHEN @Status = 'Pending Approval'
                                             THEN @UserID ELSE NULL END,
                                        CASE WHEN @Status = 'Pending Approval'
                                             THEN GETDATE() ELSE NULL END
                                    )";
                            }

                            using (SqlCommand cmd = new SqlCommand(sql, con, tran))
                            {
                                if (!isEdit)
                                    cmd.Parameters.Add("@DisposalNo", SqlDbType.VarChar, 30)
                                        .Value = txtDisposalNo.Text;

                                cmd.Parameters.Add("@AssetID", SqlDbType.Int).Value = assetID;
                                cmd.Parameters.Add("@DisposalDate", SqlDbType.Date).Value =
                                    disposalDate.Date;

                                cmd.Parameters.Add("@DisposalMethod", SqlDbType.VarChar, 30)
                                    .Value = ddlDisposalMethod.SelectedValue;

                                cmd.Parameters.Add("@DisposalReason", SqlDbType.NVarChar, 1000)
                                    .Value = DbValue(txtDisposalReason.Text);

                                cmd.Parameters.Add("@BookValue", SqlDbType.Decimal).Value = bookValue;
                                cmd.Parameters["@BookValue"].Precision = 18;
                                cmd.Parameters["@BookValue"].Scale = 2;

                                cmd.Parameters.Add("@AccumulatedDepreciation", SqlDbType.Decimal).Value =
                                    accumulatedDepreciation;
                                cmd.Parameters["@AccumulatedDepreciation"].Precision = 18;
                                cmd.Parameters["@AccumulatedDepreciation"].Scale = 2;

                                AddDecimalParameter(cmd, "@SaleProceeds", saleProceeds);
                                AddDecimalParameter(cmd, "@DisposalExpenses", expenses);
                                AddDecimalParameter(cmd, "@GainLoss", gainLoss);

                                cmd.Parameters.Add("@BuyerName", SqlDbType.NVarChar, 200)
                                    .Value = DbValue(txtBuyerName.Text);

                                cmd.Parameters.Add("@ReferenceNumber", SqlDbType.NVarChar, 100)
                                    .Value = DbValue(txtReferenceNumber.Text);

                                cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar, 1000)
                                    .Value = DbValue(txtRemarks.Text);

                                cmd.Parameters.Add("@Status", SqlDbType.VarChar, 30).Value = status;
                                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;

                                if (isEdit)
                                    cmd.Parameters.Add("@DisposalID", SqlDbType.Int).Value = disposalID;

                                int rows = cmd.ExecuteNonQuery();

                                if (rows == 0)
                                    throw new Exception("Record could not be saved. It may no longer be editable.");
                            }

                            tran.Commit();

                            ShowMessage(
                                status == "Draft"
                                    ? "Disposal draft saved successfully."
                                    : "Disposal submitted for approval.",
                                true);

                            ClearForm();
                            BindAssets();
                            BindDisposals();
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, false);
            }
        }

        private void AddDecimalParameter(SqlCommand cmd, string name, decimal value)
        {
            SqlParameter p = cmd.Parameters.Add(name, SqlDbType.Decimal);
            p.Precision = 18;
            p.Scale = 2;
            p.Value = value;
        }

        protected void gvDisposal_RowCommand(object sender,
            System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            int disposalID;

            if (!int.TryParse(Convert.ToString(e.CommandArgument), out disposalID))
                return;

            if (e.CommandName == "EditRecord")
                LoadDisposal(disposalID);
            else if (e.CommandName == "ApproveRecord")
                ApproveDisposal(disposalID);
            else if (e.CommandName == "RejectRecord")
                RejectDisposal(disposalID);
        }

        private void LoadDisposal(int disposalID)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT *
                FROM AssetDisposal
                WHERE DisposalID = @DisposalID
                  AND Status IN ('Draft', 'Rejected')", con))
            {
                cmd.Parameters.Add("@DisposalID", SqlDbType.Int).Value = disposalID;
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.Read())
                    {
                        ShowMessage("Only draft or rejected disposals can be edited.", false);
                        return;
                    }

                    hfDisposalID.Value = disposalID.ToString();
                    txtDisposalNo.Text = Convert.ToString(dr["DisposalNo"]);

                    ddlAsset.SelectedValue = Convert.ToString(dr["AssetID"]);
                    ddlDisposalMethod.SelectedValue = Convert.ToString(dr["DisposalMethod"]);

                    txtDisposalDate.Text =
                        Convert.ToDateTime(dr["DisposalDate"]).ToString("yyyy-MM-dd");

                    txtSaleProceeds.Text = Convert.ToDecimal(dr["SaleProceeds"]).ToString("0.00");
                    txtDisposalExpenses.Text = Convert.ToDecimal(dr["DisposalExpenses"]).ToString("0.00");

                    txtBuyerName.Text = Convert.ToString(dr["BuyerName"]);
                    txtReferenceNumber.Text = Convert.ToString(dr["ReferenceNumber"]);
                    txtDisposalReason.Text = Convert.ToString(dr["DisposalReason"]);
                    txtRemarks.Text = Convert.ToString(dr["Remarks"]);
                }
            }

            LoadAssetInformation();
            CalculateGainLoss();

            ShowMessage("Disposal record loaded for editing.", true);
        }

        private void ApproveDisposal(int disposalID)
        {
            int userID = GetUserID();

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlTransaction tran = con.BeginTransaction())
                    {
                        try
                        {
                            int assetID;

                            using (SqlCommand cmd = new SqlCommand(@"
                                SELECT AssetID
                                FROM AssetDisposal WITH (UPDLOCK, HOLDLOCK)
                                WHERE DisposalID = @DisposalID
                                  AND Status = 'Pending Approval'", con, tran))
                            {
                                cmd.Parameters.Add("@DisposalID", SqlDbType.Int).Value = disposalID;

                                object result = cmd.ExecuteScalar();

                                if (result == null)
                                    throw new Exception("Disposal is not pending approval.");

                                assetID = Convert.ToInt32(result);
                            }

                            // Ensure the asset has not already been disposed.
                            using (SqlCommand cmd = new SqlCommand(@"
                                UPDATE AssetMaster
                                SET AssetStatus = 'Disposed',
                                    IsActive = 0,
                                    DisposalDate = @DisposalDate,
                                    ModifiedBy = @UserID,
                                    ModifiedDate = GETDATE()
                                WHERE AssetID = @AssetID
                                  AND IsActive = 1
                                  AND ISNULL(AssetStatus, '') <> 'Disposed'
                                  AND EXISTS
                                  (
                                      SELECT 1
                                      FROM AssetDisposal
                                      WHERE DisposalID = @DisposalID
                                        AND Status = 'Pending Approval'
                                  )", con, tran))
                            {
                                cmd.Parameters.Add("@AssetID", SqlDbType.Int).Value = assetID;
                                cmd.Parameters.Add("@DisposalID", SqlDbType.Int).Value = disposalID;
                                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;

                                cmd.Parameters.Add("@DisposalDate", SqlDbType.Date).Value =
                                    GetDisposalDate(con, tran, disposalID);

                                if (cmd.ExecuteNonQuery() != 1)
                                    throw new Exception("Asset could not be updated. Check its current status.");
                            }

                            using (SqlCommand cmd = new SqlCommand(@"
                                UPDATE AssetDisposal
                                SET Status = 'Approved',
                                    ApprovedBy = @UserID,
                                    ApprovedDate = GETDATE()
                                WHERE DisposalID = @DisposalID
                                  AND Status = 'Pending Approval'", con, tran))
                            {
                                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
                                cmd.Parameters.Add("@DisposalID", SqlDbType.Int).Value = disposalID;

                                if (cmd.ExecuteNonQuery() != 1)
                                    throw new Exception("Disposal approval could not be completed.");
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

                ShowMessage("Asset disposal approved. Asset marked as disposed.", true);
                BindAssets();
                BindDisposals();
            }
            catch (Exception ex)
            {
                ShowMessage("Approval error: " + ex.Message, false);
            }
        }

        private DateTime GetDisposalDate(SqlConnection con,
            SqlTransaction tran, int disposalID)
        {
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT DisposalDate
                FROM AssetDisposal
                WHERE DisposalID = @DisposalID", con, tran))
            {
                cmd.Parameters.Add("@DisposalID", SqlDbType.Int).Value = disposalID;
                return Convert.ToDateTime(cmd.ExecuteScalar());
            }
        }

        private void RejectDisposal(int disposalID)
        {
            if (string.IsNullOrWhiteSpace(txtRejectionReason.Text))
            {
                ShowMessage("Enter a rejection reason before rejecting.", false);
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(@"
                UPDATE AssetDisposal
                SET Status = 'Rejected',
                    RejectedBy = @UserID,
                    RejectedDate = GETDATE(),
                    RejectionReason = @Reason
                WHERE DisposalID = @DisposalID
                  AND Status = 'Pending Approval'", con))
            {
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = GetUserID();
                cmd.Parameters.Add("@Reason", SqlDbType.NVarChar, 1000).Value =
                    txtRejectionReason.Text.Trim();
                cmd.Parameters.Add("@DisposalID", SqlDbType.Int).Value = disposalID;

                con.Open();

                if (cmd.ExecuteNonQuery() == 1)
                    ShowMessage("Disposal rejected.", true);
                else
                    ShowMessage("Disposal is not pending approval.", false);
            }

            txtRejectionReason.Text = "";
            BindDisposals();
        }

        private void BindDisposals()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT
    D.DisposalId AS DisposalID,
    D.DisposalId AS DisposalNo,
    A.AssetCode,
    A.AssetName,
    D.DisposalDate,
    CAST(0 AS DECIMAL(18,2)) AS BookValue,
    D.DisposalAmount AS SaleProceeds,
    D.LossOrGain AS GainLoss,
    CAST('Completed' AS VARCHAR(20)) AS Status
FROM AssetDisposal D
INNER JOIN AssetMaster A
    ON D.AssetId = A.AssetID
WHERE
    (@Status = '' OR @Status = 'Completed')
ORDER BY D.DisposalDate DESC;", con))
            {
                cmd.Parameters.Add("@Status", SqlDbType.VarChar, 30).Value =
                    ddlFilterStatus.SelectedValue;

                System.Data.DataTable dt = new System.Data.DataTable();

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    da.Fill(dt);

                gvDisposal.DataSource = dt;
                gvDisposal.DataBind();
            }
        }

        protected void ddlFilterStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindDisposals();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            hfDisposalID.Value = "";
            txtDisposalNo.Text = "";
            txtDisposalDate.Text = DateTime.Today.ToString("yyyy-MM-dd");

            if (ddlAsset.Items.Count > 0)
                ddlAsset.SelectedIndex = 0;

            ddlDisposalMethod.SelectedIndex = 0;

            txtSaleProceeds.Text = "0";
            txtDisposalExpenses.Text = "0";
            txtGainLoss.Text = "0.00";
            txtBuyerName.Text = "";
            txtReferenceNumber.Text = "";
            txtDisposalReason.Text = "";
            txtRemarks.Text = "";

            txtRejectionReason.Text = "";

            lblAssetCode.Text = "-";
            lblAssetName.Text = "-";
            lblBookValue.Text = "0.00";
            lblAccumulatedDepreciation.Text = "0.00";

            GenerateDisposalNo();
        }

        private decimal ParseDecimal(string value)
        {
            decimal result;

            if (decimal.TryParse(value, NumberStyles.Number,
                CultureInfo.CurrentCulture, out result))
                return result;

            if (decimal.TryParse(value, NumberStyles.Number,
                CultureInfo.InvariantCulture, out result))
                return result;

            return 0;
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

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = success
                ? "alert alert-success d-block"
                : "alert alert-danger d-block";
        }
    }
}
