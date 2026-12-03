
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace LIMS
{
    public partial class LSPro_CorrectiveActionVerification : Page
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["CM"].ConnectionString;

        private int OrganizationID
        {
            get { return Convert.ToInt32(Session["OrganizationID"]); }
        }

        private int UserID
        {
            get { return Convert.ToInt32(Session["UserID"]); }
        }

        private int AuditFindingID
        {
            get
            {
                int id;
                return int.TryParse(hfAuditFindingID.Value, out id) ? id : 0;
            }
        }

        private int CorrectiveActionID
        {
            get
            {
                int id;
                return int.TryParse(hfCorrectiveActionID.Value, out id) ? id : 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null ||
                Session["OrganizationID"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                int findingID;
                int actionID;

                if (int.TryParse(Request.QueryString["FindingID"], out findingID))
                    hfAuditFindingID.Value = findingID.ToString();

                if (int.TryParse(Request.QueryString["CorrectiveActionID"], out actionID))
                    hfCorrectiveActionID.Value = actionID.ToString();

                if (AuditFindingID <= 0 || CorrectiveActionID <= 0)
                {
                    ShowMessage(
                        "Audit Finding or Corrective Action reference is missing.",
                        false);
                    SetDecisionButtons(false);
                    return;
                }

                LoadVerificationData();
                LoadSubmittedEvidence();
                LoadVerificationHistory();
            }
        }

        // ---------------------------------------------------------
        // 1. LOAD FINDING AND CORRECTIVE ACTION
        // ---------------------------------------------------------

        private void LoadVerificationData()
        {
            const string sql = @"
                SELECT
                    f.AuditFindingID,
                    f.FindingNumber,
                    f.FindingDescription,
                    f.FindingStatus,
                    ap.AuditPlanNumber,

                    ca.CorrectiveActionID,
                    ca.CARNumber,
                    ca.RevisionNumber,
                    ca.RootCause,
                    ca.ImmediateCorrection,
                    ca.CorrectiveActionDescription,
                    ca.PreventiveActionDescription,
                    ca.ManufacturerRemarks,
                    ca.DueDate,
                    ca.ActionStatus,
                    ca.SubmittedDate

                FROM dbo.LSPro_AuditFinding f

                INNER JOIN dbo.LSPro_CorrectiveAction ca
                    ON ca.AuditFindingID = f.AuditFindingID

                LEFT JOIN dbo.LSPro_AuditPlan ap
                    ON ap.AuditPlanID = f.AuditPlanID

                WHERE f.AuditFindingID = @AuditFindingID
                  AND ca.CorrectiveActionID = @CorrectiveActionID
                  AND f.OrganizationID = @OrganizationID
                  AND ca.OrganizationID = @OrganizationID
                  AND f.IsDeleted = 0
                  AND ca.IsDeleted = 0;";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@AuditFindingID", SqlDbType.Int)
                    .Value = AuditFindingID;

                cmd.Parameters.Add("@CorrectiveActionID", SqlDbType.Int)
                    .Value = CorrectiveActionID;

                cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                    .Value = OrganizationID;

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.Read())
                    {
                        ShowMessage(
                            "The selected corrective action was not found.",
                            false);
                        SetDecisionButtons(false);
                        return;
                    }

                    txtAuditPlanNumber.Text =
                        Convert.ToString(dr["AuditPlanNumber"]);

                    txtFindingNumber.Text =
                        Convert.ToString(dr["FindingNumber"]);

                    txtCARNumber.Text =
                        Convert.ToString(dr["CARNumber"]);

                    txtRevisionNumber.Text =
                        Convert.ToString(dr["RevisionNumber"]);

                    txtFindingDescription.Text =
                        Convert.ToString(dr["FindingDescription"]);

                    txtRootCause.Text =
                        Convert.ToString(dr["RootCause"]);

                    txtImmediateCorrection.Text =
                        Convert.ToString(dr["ImmediateCorrection"]);

                    txtCorrectiveAction.Text =
                        Convert.ToString(dr["CorrectiveActionDescription"]);

                    txtPreventiveAction.Text =
                        Convert.ToString(dr["PreventiveActionDescription"]);

                    txtManufacturerRemarks.Text =
                        Convert.ToString(dr["ManufacturerRemarks"]);

                    if (dr["DueDate"] != DBNull.Value)
                    {
                        txtTargetCompletionDate.Text =
                            Convert.ToDateTime(dr["DueDate"])
                                .ToString("dd-MMM-yyyy");
                    }

                    string actionStatus =
                        Convert.ToString(dr["ActionStatus"]);

                    lblVerificationStatus.Text = actionStatus;

                    // Only submitted responses should be verified.
                    bool canVerify =
                        actionStatus == "Submitted" ||
                        actionStatus == "UnderVerification";

                    SetDecisionButtons(canVerify);

                    if (!canVerify)
                    {
                        ShowMessage(
                            "This corrective action is not currently available for verification. " +
                            "Current status: " + actionStatus,
                            false);
                    }
                }
            }
        }

        // ---------------------------------------------------------
        // 2. LOAD MANUFACTURER EVIDENCE
        // ---------------------------------------------------------

        private void LoadSubmittedEvidence()
        {
            const string sql = @"
                SELECT
                    CorrectiveActionEvidenceID,
                    DocumentDescription,
                    OriginalFileName,
                    FilePath,
                    UploadedDate
                FROM dbo.LSPro_CorrectiveActionEvidence
                WHERE CorrectiveActionID = @CorrectiveActionID
                  AND OrganizationID = @OrganizationID
                  AND IsDeleted = 0
                ORDER BY UploadedDate DESC;";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@CorrectiveActionID", SqlDbType.Int)
                    .Value = CorrectiveActionID;

                cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                    .Value = OrganizationID;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvSubmittedEvidence.DataSource = dt;
                    gvSubmittedEvidence.DataBind();
                }
            }
        }

        // ---------------------------------------------------------
        // 3. SAVE VERIFICATION
        // ---------------------------------------------------------

        protected void btnSaveVerification_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateVerification())
                    return;

                SaveVerification("UnderVerification");

                LoadVerificationHistory();

                ShowMessage("Verification saved successfully.", true);
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Error saving verification: " + ex.Message,
                    false);
            }
        }

        // ---------------------------------------------------------
        // 4. RETURN FOR CORRECTION
        // ---------------------------------------------------------

        protected void btnReturnForCorrection_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateVerification())
                    return;

                if (ddlVerificationResult.SelectedValue == "Effective" ||
                    ddlIsEffective.SelectedValue == "1")
                {
                    ShowMessage(
                        "An effective corrective action cannot be returned for correction.",
                        false);
                    return;
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlTransaction tran = con.BeginTransaction())
                    {
                        try
                        {
                            InsertVerification(con, tran);

                            const string updateAction = @"
                                UPDATE dbo.LSPro_CorrectiveAction
                                SET
                                    ActionStatus = 'ReturnedForCorrection',
                                    ModifiedBy = @UserID,
                                    ModifiedDate = GETDATE()
                                WHERE CorrectiveActionID = @CorrectiveActionID
                                  AND AuditFindingID = @AuditFindingID
                                  AND OrganizationID = @OrganizationID
                                  AND IsDeleted = 0;";

                            using (SqlCommand cmd =
                                new SqlCommand(updateAction, con, tran))
                            {
                                AddReferenceParameters(cmd);
                                cmd.Parameters.Add("@UserID", SqlDbType.Int)
                                    .Value = UserID;

                                cmd.ExecuteNonQuery();
                            }

                            // The finding remains open until effective verification.
                            const string updateFinding = @"
                                UPDATE dbo.LSPro_AuditFinding
                                SET
                                    FindingStatus = 'Open',
                                    ModifiedBy = @UserID,
                                    ModifiedDate = GETDATE()
                                WHERE AuditFindingID = @AuditFindingID
                                  AND OrganizationID = @OrganizationID
                                  AND IsDeleted = 0;";

                            using (SqlCommand cmd =
                                new SqlCommand(updateFinding, con, tran))
                            {
                                cmd.Parameters.Add("@AuditFindingID", SqlDbType.Int)
                                    .Value = AuditFindingID;

                                cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                                    .Value = OrganizationID;

                                cmd.Parameters.Add("@UserID", SqlDbType.Int)
                                    .Value = UserID;

                                cmd.ExecuteNonQuery();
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

                LoadVerificationData();
                LoadVerificationHistory();

                ShowMessage(
                    "Corrective action returned to the manufacturer for correction.",
                    true);
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Error returning corrective action: " + ex.Message,
                    false);
            }
        }

        // ---------------------------------------------------------
        // 5. ACCEPT AND CLOSE FINDING
        // ---------------------------------------------------------

        protected void btnAcceptAndClose_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateVerification())
                    return;

                if (ddlVerificationResult.SelectedValue != "Effective" ||
                    ddlIsEffective.SelectedValue != "1")
                {
                    ShowMessage(
                        "To close the finding, Verification Result must be Effective " +
                        "and Corrective Action Effective must be Yes.",
                        false);
                    return;
                }

                DateTime closureDate;

                if (!DateTime.TryParse(txtClosureDate.Text, out closureDate))
                {
                    ShowMessage(
                        "Please enter the finding closure date.",
                        false);
                    return;
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlTransaction tran = con.BeginTransaction())
                    {
                        try
                        {
                            InsertVerification(con, tran);

                            const string updateAction = @"
                                UPDATE dbo.LSPro_CorrectiveAction
                                SET
                                    ActionStatus = 'Verified',
                                    ModifiedBy = @UserID,
                                    ModifiedDate = GETDATE()
                                WHERE CorrectiveActionID = @CorrectiveActionID
                                  AND AuditFindingID = @AuditFindingID
                                  AND OrganizationID = @OrganizationID
                                  AND IsDeleted = 0;";

                            using (SqlCommand cmd =
                                new SqlCommand(updateAction, con, tran))
                            {
                                AddReferenceParameters(cmd);

                                cmd.Parameters.Add("@UserID", SqlDbType.Int)
                                    .Value = UserID;

                                cmd.ExecuteNonQuery();
                            }

                            const string updateFinding = @"
                                UPDATE dbo.LSPro_AuditFinding
                                SET
                                    FindingStatus = 'Closed',
                                    ClosureDate = @ClosureDate,
                                    ModifiedBy = @UserID,
                                    ModifiedDate = GETDATE()
                                WHERE AuditFindingID = @AuditFindingID
                                  AND OrganizationID = @OrganizationID
                                  AND IsDeleted = 0;";

                            using (SqlCommand cmd =
                                new SqlCommand(updateFinding, con, tran))
                            {
                                cmd.Parameters.Add("@ClosureDate", SqlDbType.Date)
                                    .Value = closureDate.Date;

                                cmd.Parameters.Add("@AuditFindingID", SqlDbType.Int)
                                    .Value = AuditFindingID;

                                cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                                    .Value = OrganizationID;

                                cmd.Parameters.Add("@UserID", SqlDbType.Int)
                                    .Value = UserID;

                                cmd.ExecuteNonQuery();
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

                LoadVerificationData();
                LoadVerificationHistory();

                SetDecisionButtons(false);

                ShowMessage(
                    "Corrective action verified successfully. Audit finding closed.",
                    true);
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Error closing finding: " + ex.Message,
                    false);
            }
        }

        // ---------------------------------------------------------
        // 6. INSERT VERIFICATION RECORD
        // ---------------------------------------------------------

        private void SaveVerification(string actionStatus)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                using (SqlTransaction tran = con.BeginTransaction())
                {
                    try
                    {
                        InsertVerification(con, tran);

                        const string updateAction = @"
                            UPDATE dbo.LSPro_CorrectiveAction
                            SET
                                ActionStatus = @ActionStatus,
                                ModifiedBy = @UserID,
                                ModifiedDate = GETDATE()
                            WHERE CorrectiveActionID = @CorrectiveActionID
                              AND AuditFindingID = @AuditFindingID
                              AND OrganizationID = @OrganizationID
                              AND IsDeleted = 0;";

                        using (SqlCommand cmd =
                            new SqlCommand(updateAction, con, tran))
                        {
                            AddReferenceParameters(cmd);

                            cmd.Parameters.Add("@ActionStatus", SqlDbType.VarChar, 30)
                                .Value = actionStatus;

                            cmd.Parameters.Add("@UserID", SqlDbType.Int)
                                .Value = UserID;

                            cmd.ExecuteNonQuery();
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

            LoadVerificationData();
        }

        private void InsertVerification(
            SqlConnection con,
            SqlTransaction tran)
        {
            DateTime verificationDate;
            DateTime? nextReviewDate = null;
            DateTime? closureDate = null;

            if (!DateTime.TryParse(
                txtVerificationDate.Text, out verificationDate))
            {
                throw new Exception("Invalid verification date.");
            }

            if (!string.IsNullOrWhiteSpace(txtNextReviewDate.Text))
            {
                DateTime parsedDate;
                if (!DateTime.TryParse(txtNextReviewDate.Text, out parsedDate))
                    throw new Exception("Invalid next review date.");

                nextReviewDate = parsedDate.Date;
            }

            if (!string.IsNullOrWhiteSpace(txtClosureDate.Text))
            {
                DateTime parsedDate;
                if (!DateTime.TryParse(txtClosureDate.Text, out parsedDate))
                    throw new Exception("Invalid closure date.");

                closureDate = parsedDate.Date;
            }

            bool isEffective = ddlIsEffective.SelectedValue == "1";

            string verificationNumber =
                "VER-" + DateTime.Now.ToString("yyyyMMddHHmmss") +
                "-" + Guid.NewGuid().ToString("N").Substring(0, 6).ToUpperInvariant();

            const string sql = @"
                INSERT INTO dbo.LSPro_CorrectiveActionVerification
                (
                    AuditFindingID,
                    CorrectiveActionID,
                    VerificationNumber,
                    VerificationDate,
                    VerificationMethod,
                    VerificationRemarks,
                    VerificationResult,
                    IsEffective,
                    VerifiedBy,
                    NextReviewDate,
                    ClosureDate,
                    OrganizationID,
                    CreatedBy,
                    CreatedDate,
                    IsDeleted
                )
                VALUES
                (
                    @AuditFindingID,
                    @CorrectiveActionID,
                    @VerificationNumber,
                    @VerificationDate,
                    @VerificationMethod,
                    @VerificationRemarks,
                    @VerificationResult,
                    @IsEffective,
                    @VerifiedBy,
                    @NextReviewDate,
                    @ClosureDate,
                    @OrganizationID,
                    @UserID,
                    GETDATE(),
                    0
                );

                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlCommand cmd = new SqlCommand(sql, con, tran))
            {
                AddReferenceParameters(cmd);

                cmd.Parameters.Add("@VerificationNumber", SqlDbType.VarChar, 50)
                    .Value = verificationNumber;

                cmd.Parameters.Add("@VerificationDate", SqlDbType.Date)
                    .Value = verificationDate.Date;

                cmd.Parameters.Add("@VerificationMethod", SqlDbType.VarChar, 50)
                    .Value = ddlVerificationMethod.SelectedValue;

                cmd.Parameters.Add("@VerificationRemarks", SqlDbType.NVarChar, -1)
                    .Value = txtVerificationRemarks.Text.Trim();

                cmd.Parameters.Add("@VerificationResult", SqlDbType.VarChar, 50)
                    .Value = ddlVerificationResult.SelectedValue;

                cmd.Parameters.Add("@IsEffective", SqlDbType.Bit)
                    .Value = isEffective;

                cmd.Parameters.Add("@VerifiedBy", SqlDbType.Int)
                    .Value = UserID;

                cmd.Parameters.Add("@NextReviewDate", SqlDbType.Date)
                    .Value = nextReviewDate.HasValue
                        ? (object)nextReviewDate.Value
                        : DBNull.Value;

                cmd.Parameters.Add("@ClosureDate", SqlDbType.Date)
                    .Value = closureDate.HasValue
                        ? (object)closureDate.Value
                        : DBNull.Value;

                cmd.Parameters.Add("@UserID", SqlDbType.Int)
                    .Value = UserID;

                object result = cmd.ExecuteScalar();

                hfCorrectiveActionVerificationID.Value =
                    Convert.ToString(result);
            }
        }

        // ---------------------------------------------------------
        // 7. LOAD VERIFICATION HISTORY
        // ---------------------------------------------------------

        private void LoadVerificationHistory()
        {
            const string sql = @"
                SELECT
                    v.VerificationNumber,
                    v.VerificationDate,
                    v.VerificationMethod,
                    v.VerificationResult,
                    v.VerificationRemarks,
                    ISNULL(e.EmployeeName, '') AS VerifiedByName
                FROM dbo.LSPro_CorrectiveActionVerification v
                LEFT JOIN dbo.Employees e
                    ON e.EmployeeID = v.VerifiedBy
                WHERE v.AuditFindingID = @AuditFindingID
                  AND v.OrganizationID = @OrganizationID
                  AND v.IsDeleted = 0
                ORDER BY v.VerificationDate DESC,
                         v.CorrectiveActionVerificationID DESC;";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@AuditFindingID", SqlDbType.Int)
                    .Value = AuditFindingID;

                cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                    .Value = OrganizationID;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvVerificationHistory.DataSource = dt;
                    gvVerificationHistory.DataBind();
                }
            }
        }

        // ---------------------------------------------------------
        // 8. VALIDATION
        // ---------------------------------------------------------

        private bool ValidateVerification()
        {
            if (AuditFindingID <= 0 || CorrectiveActionID <= 0)
            {
                ShowMessage("Invalid finding or corrective action reference.", false);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtVerificationDate.Text))
            {
                ShowMessage("Please select the verification date.", false);
                return false;
            }

            if (string.IsNullOrWhiteSpace(ddlVerificationMethod.SelectedValue))
            {
                ShowMessage("Please select the verification method.", false);
                return false;
            }

            if (string.IsNullOrWhiteSpace(ddlVerificationResult.SelectedValue))
            {
                ShowMessage("Please select the verification result.", false);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtVerificationRemarks.Text))
            {
                ShowMessage("Please enter verification remarks.", false);
                return false;
            }

            if (string.IsNullOrWhiteSpace(ddlIsEffective.SelectedValue))
            {
                ShowMessage(
                    "Please select whether the corrective action is effective.",
                    false);
                return false;
            }

            return true;
        }

        // ---------------------------------------------------------
        // 9. SQL PARAMETERS
        // ---------------------------------------------------------

        private void AddReferenceParameters(SqlCommand cmd)
        {
            cmd.Parameters.Add("@AuditFindingID", SqlDbType.Int)
                .Value = AuditFindingID;

            cmd.Parameters.Add("@CorrectiveActionID", SqlDbType.Int)
                .Value = CorrectiveActionID;

            cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                .Value = OrganizationID;
        }

        // ---------------------------------------------------------
        // 10. BUTTON ACCESS
        // ---------------------------------------------------------

        private void SetDecisionButtons(bool enabled)
        {
            btnSaveVerification.Visible = enabled;
            btnReturnForCorrection.Visible = enabled;
            btnAcceptAndClose.Visible = enabled;
        }

        // ---------------------------------------------------------
        // 11. MESSAGE
        // ---------------------------------------------------------

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = message;

            lblMessage.CssClass = success
                ? "alert alert-success d-block"
                : "alert alert-danger d-block";
        }
    }
}
