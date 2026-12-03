using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace LIMS.DAL
{
    public class LSPro_CorrectiveActionDAL
    {
            private readonly string connectionString =
                ConfigurationManager.ConnectionStrings["CM"].ConnectionString;

            // ---------------------------------------------------------
            // 1. GET AUDIT FINDING DETAILS
            // ---------------------------------------------------------
            public DataTable GetAuditFindingDetails(
                int auditFindingID, int organizationID)
            {
                const string sql = @"
                SELECT
                    f.AuditFindingID,
                    f.FindingNumber,
                    f.FindingDescription,
                    f.ResponseDueDate,
                    f.FindingStatus,
                    f.AuditPlanID
                FROM dbo.LSPro_AuditFinding f
                WHERE f.AuditFindingID = @AuditFindingID
                  AND f.OrganizationID = @OrganizationID
                  AND f.IsDeleted = 0;";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@AuditFindingID", SqlDbType.Int)
                        .Value = auditFindingID;
                    cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                        .Value = organizationID;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }

            // ---------------------------------------------------------
            // 2. GET CORRECTIVE ACTION DETAILS
            // ---------------------------------------------------------
            public DataTable GetCorrectiveActionDetails(
                int correctiveActionID,
                int auditFindingID,
                int organizationID)
            {
                const string sql = @"
                SELECT
                    CorrectiveActionID,
                    AuditFindingID,
                    CARNumber,
                    RevisionNumber,
                    DueDate,
                    RootCause,
                    ImmediateCorrection,
                    CorrectiveActionDescription,
                    PreventiveActionDescription,
                    ManufacturerRemarks,
                    ActionStatus,
                    SubmittedDate,
                    SubmittedBy,
                    IsLatestRevision
                FROM dbo.LSPro_CorrectiveAction
                WHERE CorrectiveActionID = @CorrectiveActionID
                  AND AuditFindingID = @AuditFindingID
                  AND OrganizationID = @OrganizationID
                  AND IsDeleted = 0;";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@CorrectiveActionID", SqlDbType.Int)
                        .Value = correctiveActionID;
                    cmd.Parameters.Add("@AuditFindingID", SqlDbType.Int)
                        .Value = auditFindingID;
                    cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                        .Value = organizationID;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }

            // ---------------------------------------------------------
            // 3. SAVE / UPDATE CORRECTIVE ACTION
            // Draft records are updated.
            // Submitted records are never overwritten.
            // A new revision is created when saving after submission.
            // ---------------------------------------------------------
            public int SaveCorrectiveAction(
                int correctiveActionID,
                int auditFindingID,
                int organizationID,
                int userID,
                DateTime? dueDate,
                string rootCause,
                string immediateCorrection,
                string correctiveAction,
                string preventiveAction,
                string manufacturerRemarks,
                string actionStatus)
            {
                if (actionStatus != "Draft" && actionStatus != "Submitted")
                    throw new ArgumentException("Invalid corrective action status.");

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlTransaction tran =
                        con.BeginTransaction(IsolationLevel.Serializable))
                    {
                        try
                        {
                            string carNumber = "";
                            int revisionNumber = 1;
                            bool updateDraft = false;

                            // Verify the finding belongs to this organization.
                            const string findingSql = @"
                            SELECT COUNT(1)
                            FROM dbo.LSPro_AuditFinding
                            WHERE AuditFindingID = @FindingID
                              AND OrganizationID = @OrganizationID
                              AND IsDeleted = 0;";

                            using (SqlCommand cmd =
                                new SqlCommand(findingSql, con, tran))
                            {
                                cmd.Parameters.Add("@FindingID", SqlDbType.Int)
                                    .Value = auditFindingID;
                                cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                                    .Value = organizationID;

                                if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                                    throw new Exception("Audit Finding not found.");
                            }

                            // Check the selected corrective action.
                            if (correctiveActionID > 0)
                            {
                                const string currentSql = @"
                                SELECT
                                    CARNumber,
                                    RevisionNumber,
                                    ActionStatus
                                FROM dbo.LSPro_CorrectiveAction
                                    WITH (UPDLOCK, HOLDLOCK)
                                WHERE CorrectiveActionID = @ID
                                  AND AuditFindingID = @FindingID
                                  AND OrganizationID = @OrganizationID
                                  AND IsDeleted = 0;";

                                using (SqlCommand cmd =
                                    new SqlCommand(currentSql, con, tran))
                                {
                                    cmd.Parameters.Add("@ID", SqlDbType.Int)
                                        .Value = correctiveActionID;
                                    cmd.Parameters.Add("@FindingID", SqlDbType.Int)
                                        .Value = auditFindingID;
                                    cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                                        .Value = organizationID;

                                    using (SqlDataReader dr = cmd.ExecuteReader())
                                    {
                                        if (!dr.Read())
                                            throw new Exception(
                                                "Corrective Action record not found.");

                                        carNumber = Convert.ToString(dr["CARNumber"]);
                                        revisionNumber =
                                            Convert.ToInt32(dr["RevisionNumber"]);

                                        updateDraft =
                                            Convert.ToString(dr["ActionStatus"]) == "Draft";
                                    }
                                }
                            }

                            // If the selected record is not a draft, create a
                            // new revision using the latest CAR for this finding.
                            if (!updateDraft)
                            {
                                const string latestSql = @"
                                SELECT TOP 1
                                    CARNumber,
                                    ISNULL(RevisionNumber, 0) AS RevisionNumber
                                FROM dbo.LSPro_CorrectiveAction
                                    WITH (UPDLOCK, HOLDLOCK)
                                WHERE AuditFindingID = @FindingID
                                  AND OrganizationID = @OrganizationID
                                  AND IsDeleted = 0
                                ORDER BY RevisionNumber DESC,
                                         CorrectiveActionID DESC;";

                                using (SqlCommand cmd =
                                    new SqlCommand(latestSql, con, tran))
                                {
                                    cmd.Parameters.Add("@FindingID", SqlDbType.Int)
                                        .Value = auditFindingID;
                                    cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                                        .Value = organizationID;

                                    using (SqlDataReader dr = cmd.ExecuteReader())
                                    {
                                        if (dr.Read())
                                        {
                                            carNumber = Convert.ToString(dr["CARNumber"]);
                                            revisionNumber =
                                                Convert.ToInt32(dr["RevisionNumber"]) + 1;
                                        }
                                    }
                                }

                                if (string.IsNullOrWhiteSpace(carNumber))
                                    carNumber = GenerateCARNumber(
                                        con, tran, organizationID);

                                // Mark previous revisions as not latest.
                                const string markOldSql = @"
                                UPDATE dbo.LSPro_CorrectiveAction
                                SET IsLatestRevision = 0
                                WHERE AuditFindingID = @FindingID
                                  AND OrganizationID = @OrganizationID
                                  AND IsDeleted = 0;";

                                using (SqlCommand cmd =
                                    new SqlCommand(markOldSql, con, tran))
                                {
                                    cmd.Parameters.Add("@FindingID", SqlDbType.Int)
                                        .Value = auditFindingID;
                                    cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                                        .Value = organizationID;
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            if (updateDraft)
                            {
                                const string updateSql = @"
                                UPDATE dbo.LSPro_CorrectiveAction
                                SET
                                    DueDate = @DueDate,
                                    RootCause = @RootCause,
                                    ImmediateCorrection = @ImmediateCorrection,
                                    CorrectiveActionDescription = @CorrectiveAction,
                                    PreventiveActionDescription = @PreventiveAction,
                                    ManufacturerRemarks = @Remarks,
                                    ActionStatus = @ActionStatus,
                                    SubmittedDate =
                                        CASE WHEN @ActionStatus = 'Submitted'
                                             THEN GETDATE()
                                             ELSE SubmittedDate END,
                                    SubmittedBy =
                                        CASE WHEN @ActionStatus = 'Submitted'
                                             THEN @UserID
                                             ELSE SubmittedBy END,
                                    ModifiedBy = @UserID,
                                    ModifiedDate = GETDATE()
                                WHERE CorrectiveActionID = @ID
                                  AND AuditFindingID = @FindingID
                                  AND OrganizationID = @OrganizationID
                                  AND ActionStatus = 'Draft'
                                  AND IsDeleted = 0;";

                                using (SqlCommand cmd =
                                    new SqlCommand(updateSql, con, tran))
                                {
                                    AddActionParameters(
                                        cmd, dueDate, rootCause,
                                        immediateCorrection, correctiveAction,
                                        preventiveAction, manufacturerRemarks,
                                        actionStatus, organizationID, userID);

                                    cmd.Parameters.Add("@ID", SqlDbType.Int)
                                        .Value = correctiveActionID;
                                    cmd.Parameters.Add("@FindingID", SqlDbType.Int)
                                        .Value = auditFindingID;

                                    int rows = cmd.ExecuteNonQuery();

                                    if (rows != 1)
                                        throw new Exception(
                                            "The draft could not be updated.");
                                }

                                tran.Commit();
                                return correctiveActionID;
                            }
                            else
                            {
                                const string insertSql = @"
                                INSERT INTO dbo.LSPro_CorrectiveAction
                                (
                                    AuditFindingID,
                                    CARNumber,
                                    RevisionNumber,
                                    IssuedDate,
                                    DueDate,
                                    RootCause,
                                    ImmediateCorrection,
                                    CorrectiveActionDescription,
                                    PreventiveActionDescription,
                                    ManufacturerRemarks,
                                    SubmittedDate,
                                    SubmittedBy,
                                    ActionStatus,
                                    IsLatestRevision,
                                    OrganizationID,
                                    CreatedBy,
                                    CreatedDate,
                                    IsDeleted
                                )
                                VALUES
                                (
                                    @FindingID,
                                    @CARNumber,
                                    @RevisionNumber,
                                    GETDATE(),
                                    @DueDate,
                                    @RootCause,
                                    @ImmediateCorrection,
                                    @CorrectiveAction,
                                    @PreventiveAction,
                                    @Remarks,
                                    CASE WHEN @ActionStatus = 'Submitted'
                                         THEN GETDATE() ELSE NULL END,
                                    CASE WHEN @ActionStatus = 'Submitted'
                                         THEN @UserID ELSE NULL END,
                                    @ActionStatus,
                                    1,
                                    @OrganizationID,
                                    @UserID,
                                    GETDATE(),
                                    0
                                );

                                SELECT CAST(SCOPE_IDENTITY() AS INT);";

                                using (SqlCommand cmd =
                                    new SqlCommand(insertSql, con, tran))
                                {
                                    AddActionParameters(
                                        cmd, dueDate, rootCause,
                                        immediateCorrection, correctiveAction,
                                        preventiveAction, manufacturerRemarks,
                                        actionStatus, organizationID, userID);

                                    cmd.Parameters.Add("@FindingID", SqlDbType.Int)
                                        .Value = auditFindingID;
                                    cmd.Parameters.Add("@CARNumber", SqlDbType.VarChar, 50)
                                        .Value = carNumber;
                                    cmd.Parameters.Add("@RevisionNumber", SqlDbType.Int)
                                        .Value = revisionNumber;

                                    int savedID = Convert.ToInt32(
                                        cmd.ExecuteScalar());

                                    tran.Commit();
                                    return savedID;
                                }
                            }
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }
            }

            private void AddActionParameters(
                SqlCommand cmd,
                DateTime? dueDate,
                string rootCause,
                string immediateCorrection,
                string correctiveAction,
                string preventiveAction,
                string manufacturerRemarks,
                string actionStatus,
                int organizationID,
                int userID)
            {
                cmd.Parameters.Add("@DueDate", SqlDbType.Date)
                    .Value = dueDate.HasValue
                        ? (object)dueDate.Value.Date : DBNull.Value;

                cmd.Parameters.Add("@RootCause", SqlDbType.NVarChar, -1)
                    .Value = DbValue(rootCause);

                cmd.Parameters.Add("@ImmediateCorrection", SqlDbType.NVarChar, -1)
                    .Value = DbValue(immediateCorrection);

                cmd.Parameters.Add("@CorrectiveAction", SqlDbType.NVarChar, -1)
                    .Value = DbValue(correctiveAction);

                cmd.Parameters.Add("@PreventiveAction", SqlDbType.NVarChar, -1)
                    .Value = DbValue(preventiveAction);

                cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar, -1)
                    .Value = DbValue(manufacturerRemarks);

                cmd.Parameters.Add("@ActionStatus", SqlDbType.VarChar, 30)
                    .Value = actionStatus;

                cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                    .Value = organizationID;

                cmd.Parameters.Add("@UserID", SqlDbType.Int)
                    .Value = userID;
            }

            // ---------------------------------------------------------
            // 4. GENERATE CAR NUMBER
            // ---------------------------------------------------------
            private string GenerateCARNumber(
                SqlConnection con,
                SqlTransaction tran,
                int organizationID)
            {
                string prefix = "CAR-" + DateTime.Now.ToString("yyyyMMdd") + "-";

                const string sql = @"
                SELECT ISNULL(MAX(
                    TRY_CONVERT(INT, RIGHT(CARNumber, 5))
                ), 0) + 1
                FROM dbo.LSPro_CorrectiveAction WITH (UPDLOCK, HOLDLOCK)
                WHERE OrganizationID = @OrganizationID
                  AND CARNumber LIKE @Prefix + '%';";

                using (SqlCommand cmd = new SqlCommand(sql, con, tran))
                {
                    cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                        .Value = organizationID;
                    cmd.Parameters.Add("@Prefix", SqlDbType.VarChar, 50)
                        .Value = prefix;

                    int nextNumber = Convert.ToInt32(cmd.ExecuteScalar());

                    return prefix + nextNumber.ToString("D5");
                }
            }

            // ---------------------------------------------------------
            // 5. SAVE CORRECTIVE ACTION EVIDENCE
            // ---------------------------------------------------------
            public int SaveCorrectiveActionEvidence(
                int correctiveActionID,
                string description,
                string fileName,
                string originalFileName,
                string filePath,
                string extension,
                long fileSize,
                int organizationID,
                int userID)
            {
                const string sql = @"
                INSERT INTO dbo.LSPro_CorrectiveActionEvidence
                (
                    CorrectiveActionID,
                    DocumentDescription,
                    FileName,
                    OriginalFileName,
                    FilePath,
                    FileExtension,
                    FileSize,
                    UploadedBy,
                    UploadedDate,
                    OrganizationID,
                    CreatedBy,
                    CreatedDate,
                    IsDeleted
                )
                SELECT
                    @CorrectiveActionID,
                    @Description,
                    @FileName,
                    @OriginalFileName,
                    @FilePath,
                    @Extension,
                    @FileSize,
                    @UserID,
                    GETDATE(),
                    @OrganizationID,
                    @UserID,
                    GETDATE(),
                    0
                WHERE EXISTS
                (
                    SELECT 1
                    FROM dbo.LSPro_CorrectiveAction
                    WHERE CorrectiveActionID = @CorrectiveActionID
                      AND OrganizationID = @OrganizationID
                      AND IsDeleted = 0
                );

                SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@CorrectiveActionID", SqlDbType.Int)
                        .Value = correctiveActionID;
                    cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 500)
                        .Value = DbValue(description);
                    cmd.Parameters.Add("@FileName", SqlDbType.NVarChar, 260)
                        .Value = fileName;
                    cmd.Parameters.Add("@OriginalFileName", SqlDbType.NVarChar, 260)
                        .Value = originalFileName;
                    cmd.Parameters.Add("@FilePath", SqlDbType.NVarChar, 500)
                        .Value = filePath;
                    cmd.Parameters.Add("@Extension", SqlDbType.NVarChar, 20)
                        .Value = extension;
                    cmd.Parameters.Add("@FileSize", SqlDbType.BigInt)
                        .Value = fileSize;
                    cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                        .Value = organizationID;
                    cmd.Parameters.Add("@UserID", SqlDbType.Int)
                        .Value = userID;

                    con.Open();

                    object result = cmd.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                        throw new Exception("Corrective Action not found.");

                    return Convert.ToInt32(result);
                }
            }

            // ---------------------------------------------------------
            // 6. GET CORRECTIVE ACTION EVIDENCE
            // ---------------------------------------------------------
            public DataTable GetCorrectiveActionEvidence(
                int correctiveActionID, int organizationID)
            {
                const string sql = @"
                SELECT
                    CorrectiveActionEvidenceID,
                    DocumentDescription,
                    OriginalFileName,
                    FilePath,
                    FileExtension,
                    FileSize,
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
                        .Value = correctiveActionID;
                    cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                        .Value = organizationID;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }

            // ---------------------------------------------------------
            // 7. SOFT DELETE CORRECTIVE ACTION EVIDENCE
            // ---------------------------------------------------------
            public bool DeleteCorrectiveActionEvidence(
                int evidenceID,
                int correctiveActionID,
                int organizationID,
                int userID)
            {
                const string sql = @"
                UPDATE dbo.LSPro_CorrectiveActionEvidence
                SET IsDeleted = 1,
                    ModifiedBy = @UserID,
                    ModifiedDate = GETDATE()
                WHERE CorrectiveActionEvidenceID = @EvidenceID
                  AND CorrectiveActionID = @CorrectiveActionID
                  AND OrganizationID = @OrganizationID
                  AND IsDeleted = 0;";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@EvidenceID", SqlDbType.Int)
                        .Value = evidenceID;
                    cmd.Parameters.Add("@CorrectiveActionID", SqlDbType.Int)
                        .Value = correctiveActionID;
                    cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                        .Value = organizationID;
                    cmd.Parameters.Add("@UserID", SqlDbType.Int)
                        .Value = userID;

                    con.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }

            // ---------------------------------------------------------
            // 8. GET CORRECTIVE ACTION REVISION HISTORY
            // ---------------------------------------------------------
            public DataTable GetCorrectiveActionHistory(
                int auditFindingID, int organizationID)
            {
                const string sql = @"
                SELECT
                    CorrectiveActionID,
                    CARNumber,
                    RevisionNumber,
                    SubmittedDate,
                    ActionStatus,
                    IsLatestRevision
                FROM dbo.LSPro_CorrectiveAction
                WHERE AuditFindingID = @AuditFindingID
                  AND OrganizationID = @OrganizationID
                  AND IsDeleted = 0
                ORDER BY RevisionNumber DESC, CorrectiveActionID DESC;";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@AuditFindingID", SqlDbType.Int)
                        .Value = auditFindingID;
                    cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                        .Value = organizationID;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }

            // ---------------------------------------------------------
            // 9. GET VERIFICATION HISTORY
            // ---------------------------------------------------------
            public DataTable GetVerificationHistory(
                int auditFindingID, int organizationID)
            {
                const string sql = @"
                SELECT
                    v.CorrectiveActionVerificationID,
                    v.CorrectiveActionID,
                    v.VerificationNumber,
                    v.VerificationDate,
                    v.VerificationMethod,
                    v.VerificationResult,
                    v.VerificationRemarks,
                    v.IsEffective,
                    v.NextReviewDate,
                    v.ClosureDate,
                    v.VerifiedBy,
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
                        .Value = auditFindingID;
                    cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                        .Value = organizationID;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }

            private object DbValue(string value)
            {
                return string.IsNullOrWhiteSpace(value)
                    ? (object)DBNull.Value
                    : value.Trim();
            }
        }
    }


