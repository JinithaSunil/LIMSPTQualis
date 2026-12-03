using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace LIMS.DAL
{
    public class LSPro_AuditFindingDAL
    {
        public DataTable GetAuditReference(int auditPlanID, int organizationID)
        {
            const string sql = @"
                            SELECT
                                ap.AuditPlanID,
                                ap.AuditPlanNumber,
                                ap.ApplicationID,
                                ah.ApplicationNumber
                            FROM dbo.LSPro_AuditPlan ap
                            INNER JOIN dbo.LSPro_AuditPlanning planning
                                ON planning.AuditPlanningID = ap.AuditPlanningID
                            INNER JOIN dbo.LSPro_ApplicationHeader ah
                                ON ah.ApplicationID = planning.ApplicationID
                               AND ah.OrganizationID = planning.OrganizationID
                            WHERE ap.AuditPlanID = @AuditPlanID
                              AND ap.OrganizationID = @OrganizationID
                              AND ap.IsDeleted = 0
                              AND planning.IsDeleted = 0
                              AND ah.IsDeleted = 0;";

            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@AuditPlanID", SqlDbType.Int).Value = auditPlanID;
                cmd.Parameters.Add("@OrganizationID", SqlDbType.Int).Value = organizationID;

                da.Fill(dt);
            }

            return dt;
        }
        public DataTable GetFactoryAssessmentReference(
                            int factoryAssessmentID,
                            int auditPlanID,
                            int organizationID)
        {
            const string sql = @"
        SELECT
            AssessmentNumber,
            FactoryAssessmentID
        FROM dbo.LSPro_FactoryAssessment
        WHERE FactoryAssessmentID = @FactoryAssessmentID
          AND AuditPlanID = @AuditPlanID
          AND OrganizationID = @OrganizationID
          AND IsDeleted = 0;";

            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@FactoryAssessmentID", SqlDbType.Int)
                    .Value = factoryAssessmentID;

                cmd.Parameters.Add("@AuditPlanID", SqlDbType.Int)
                    .Value = auditPlanID;

                cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                    .Value = organizationID;

                da.Fill(dt);
            }

            return dt;
        }
        public DataTable GetAssessmentChecklistItems(
                            int factoryAssessmentID,
                            int organizationID)
        {
            const string sql = @"
                                SELECT
                                    FactoryAssessmentDetailID,
                                    RequirementReference,
                                    AssessmentRequirement
                                FROM dbo.LSPro_FactoryAssessmentDetails
                                WHERE FactoryAssessmentID = @FactoryAssessmentID
                                  AND OrganizationID = @OrganizationID
                                  AND IsDeleted = 0
                                ORDER BY FactoryAssessmentDetailID;";

            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@FactoryAssessmentID", SqlDbType.Int)
                    .Value = factoryAssessmentID;

                cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                    .Value = organizationID;

                da.Fill(dt);
            }

            return dt;
        }

        public DataTable GetAuditFindingDetails(int findingID, int organizationID)
        {
            const string sql = @"
                            SELECT
                                AuditFindingID,
                                AuditPlanID,
                                FactoryAssessmentID,
                                FactoryAssessmentDetailID,
                                FindingNumber,
                                FindingDate,
                                FindingType,
                                FindingCategory,
                                Severity,
                                RequirementReference,
                                FindingDescription,
                                ObjectiveEvidence,
                                ResponseDueDate,
                                Remarks,
                                FindingStatus
                            FROM dbo.LSPro_AuditFinding
                            WHERE AuditFindingID = @AuditFindingID
                              AND OrganizationID = @OrganizationID
                              AND IsDeleted = 0;";

            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@AuditFindingID", SqlDbType.Int)
                    .Value = findingID;

                cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                    .Value = organizationID;

                da.Fill(dt);
            }

            return dt;
        }

        public int SaveAuditFinding(
                        int findingID,
                        int auditPlanID,
                        int? factoryAssessmentID,
                        int? factoryAssessmentDetailID,
                        string findingType,
                        string findingCategory,
                        string severity,
                        DateTime findingDate,
                        string requirementReference,
                        string findingDescription,
                        string objectiveEvidence,
                        DateTime? responseDueDate,
                        string remarks,
                        int organizationID,
                        int userID)
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                con.Open();

                using (SqlTransaction tran = con.BeginTransaction())
                {
                    try
                    {
                        int savedFindingID = findingID;

                        if (findingID > 0)
                        {
                            const string updateSql = @"
                        UPDATE dbo.LSPro_AuditFinding
                        SET
                            FactoryAssessmentID = @FactoryAssessmentID,
                            FactoryAssessmentDetailID = @FactoryAssessmentDetailID,
                            FindingDate = @FindingDate,
                            FindingType = @FindingType,
                            FindingCategory = @FindingCategory,
                            Severity = @Severity,
                            RequirementReference = @RequirementReference,
                            FindingDescription = @FindingDescription,
                            ObjectiveEvidence = @ObjectiveEvidence,
                            ResponseDueDate = @ResponseDueDate,
                            Remarks = @Remarks,
                            ModifiedBy = @UserID,
                            ModifiedDate = GETDATE()
                        WHERE AuditFindingID = @AuditFindingID
                          AND AuditPlanID = @AuditPlanID
                          AND OrganizationID = @OrganizationID
                          AND IsDeleted = 0;";

                            using (SqlCommand cmd = new SqlCommand(updateSql, con, tran))
                            {
                                AddAuditFindingParameters(
                                    cmd,
                                    auditPlanID,
                                    factoryAssessmentID,
                                    factoryAssessmentDetailID,
                                    findingDate,
                                    findingType,
                                    findingCategory,
                                    severity,
                                    requirementReference,
                                    findingDescription,
                                    objectiveEvidence,
                                    responseDueDate,
                                    remarks,
                                    organizationID,
                                    userID);

                                cmd.Parameters.Add("@AuditFindingID", SqlDbType.Int)
                                    .Value = findingID;

                                int rows = cmd.ExecuteNonQuery();

                                if (rows == 0)
                                    throw new Exception("Finding could not be updated.");
                            }
                        }
                        else
                        {
                            string findingNumber =
                                "AF-" + DateTime.Now.ToString("yyyyMMdd") + "-" +
                                Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper();

                            const string insertSql = @"
                        INSERT INTO dbo.LSPro_AuditFinding
                        (
                            AuditPlanID,
                            FactoryAssessmentID,
                            FactoryAssessmentDetailID,
                            FindingNumber,
                            FindingDate,
                            FindingType,
                            FindingCategory,
                            Severity,
                            RequirementReference,
                            FindingDescription,
                            ObjectiveEvidence,
                            AuditorEmployeeID,
                            FindingStatus,
                            ResponseDueDate,
                            Remarks,
                            OrganizationID,
                            CreatedBy,
                            CreatedDate,
                            IsDeleted
                        )
                        VALUES
                        (
                            @AuditPlanID,
                            @FactoryAssessmentID,
                            @FactoryAssessmentDetailID,
                            @FindingNumber,
                            @FindingDate,
                            @FindingType,
                            @FindingCategory,
                            @Severity,
                            @RequirementReference,
                            @FindingDescription,
                            @ObjectiveEvidence,
                            @UserID,
                            'Open',
                            @ResponseDueDate,
                            @Remarks,
                            @OrganizationID,
                            @UserID,
                            GETDATE(),
                            0
                        );

                        SELECT CAST(SCOPE_IDENTITY() AS INT);";

                            using (SqlCommand cmd = new SqlCommand(insertSql, con, tran))
                            {
                                AddAuditFindingParameters(
                                    cmd,
                                    auditPlanID,
                                    factoryAssessmentID,
                                    factoryAssessmentDetailID,
                                    findingDate,
                                    findingType,
                                    findingCategory,
                                    severity,
                                    requirementReference,
                                    findingDescription,
                                    objectiveEvidence,
                                    responseDueDate,
                                    remarks,
                                    organizationID,
                                    userID);

                                cmd.Parameters.Add("@FindingNumber", SqlDbType.VarChar, 50)
                                    .Value = findingNumber;

                                savedFindingID = Convert.ToInt32(cmd.ExecuteScalar());
                            }
                        }

                        tran.Commit();
                        return savedFindingID;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        private void AddAuditFindingParameters(
                        SqlCommand cmd,
                        int auditPlanID,
                        int? factoryAssessmentID,
                        int? factoryAssessmentDetailID,
                        DateTime findingDate,
                        string findingType,
                        string findingCategory,
                        string severity,
                        string requirementReference,
                        string findingDescription,
                        string objectiveEvidence,
                        DateTime? responseDueDate,
                        string remarks,
                        int organizationID,
                        int userID)
        {
            cmd.Parameters.Add("@AuditPlanID", SqlDbType.Int)
                .Value = auditPlanID;

            cmd.Parameters.Add("@FactoryAssessmentID", SqlDbType.Int)
                .Value = (object)factoryAssessmentID ?? DBNull.Value;

            cmd.Parameters.Add("@FactoryAssessmentDetailID", SqlDbType.Int)
                .Value = (object)factoryAssessmentDetailID ?? DBNull.Value;

            cmd.Parameters.Add("@FindingDate", SqlDbType.Date)
                .Value = findingDate.Date;

            cmd.Parameters.Add("@FindingType", SqlDbType.VarChar, 50)
                .Value = (object)findingType ?? DBNull.Value;

            cmd.Parameters.Add("@FindingCategory", SqlDbType.VarChar, 100)
                .Value = (object)findingCategory ?? DBNull.Value;

            cmd.Parameters.Add("@Severity", SqlDbType.VarChar, 50)
                .Value = (object)severity ?? DBNull.Value;

            cmd.Parameters.Add("@RequirementReference", SqlDbType.NVarChar, 500)
                .Value = (object)requirementReference ?? DBNull.Value;

            cmd.Parameters.Add("@FindingDescription", SqlDbType.NVarChar, -1)
                .Value = (object)findingDescription ?? DBNull.Value;

            cmd.Parameters.Add("@ObjectiveEvidence", SqlDbType.NVarChar, -1)
                .Value = (object)objectiveEvidence ?? DBNull.Value;

            cmd.Parameters.Add("@ResponseDueDate", SqlDbType.Date)
                .Value = (object)responseDueDate?.Date ?? DBNull.Value;

            cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar, -1)
                .Value = (object)remarks ?? DBNull.Value;

            cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                .Value = organizationID;

            cmd.Parameters.Add("@UserID", SqlDbType.Int)
                .Value = userID;
        }
        public int SaveAuditFindingEvidence(
                    int auditFindingID,
                    string evidenceType,
                    string evidenceDescription,
                    string fileName,
                    string originalFileName,
                    string filePath,
                    string fileExtension,
                    long fileSize,
                    string referenceNumber,
                    int userID,
                    int organizationID)
        {
            const string sql = @"
        INSERT INTO dbo.LSPro_AuditFindingEvidence
        (
            AuditFindingID,
            EvidenceType,
            EvidenceDescription,
            FileName,
            OriginalFileName,
            FilePath,
            FileExtension,
            FileSize,
            ReferenceNumber,
            UploadedBy,
            UploadedDate,
            OrganizationID,
            CreatedBy,
            CreatedDate,
            IsDeleted
        )
        VALUES
        (
            @AuditFindingID,
            @EvidenceType,
            @EvidenceDescription,
            @FileName,
            @OriginalFileName,
            @FilePath,
            @FileExtension,
            @FileSize,
            @ReferenceNumber,
            @UserID,
            GETDATE(),
            @OrganizationID,
            @UserID,
            GETDATE(),
            0
        );

        SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@AuditFindingID", SqlDbType.Int)
                    .Value = auditFindingID;

                cmd.Parameters.Add("@EvidenceType", SqlDbType.VarChar, 50)
                    .Value = (object)evidenceType ?? DBNull.Value;

                cmd.Parameters.Add("@EvidenceDescription", SqlDbType.NVarChar, 500)
                    .Value = string.IsNullOrWhiteSpace(evidenceDescription)
                        ? (object)DBNull.Value
                        : evidenceDescription.Trim();

                cmd.Parameters.Add("@FileName", SqlDbType.NVarChar, 260)
                    .Value = fileName;

                cmd.Parameters.Add("@OriginalFileName", SqlDbType.NVarChar, 260)
                    .Value = originalFileName;

                cmd.Parameters.Add("@FilePath", SqlDbType.NVarChar, 500)
                    .Value = filePath;

                cmd.Parameters.Add("@FileExtension", SqlDbType.NVarChar, 20)
                    .Value = fileExtension;

                cmd.Parameters.Add("@FileSize", SqlDbType.BigInt)
                    .Value = fileSize;

                cmd.Parameters.Add("@ReferenceNumber", SqlDbType.NVarChar, 500)
                    .Value = string.IsNullOrWhiteSpace(referenceNumber)
                        ? (object)DBNull.Value
                        : referenceNumber.Trim();

                cmd.Parameters.Add("@UserID", SqlDbType.Int)
                    .Value = userID;

                cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                    .Value = organizationID;

                con.Open();

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
        public DataTable GetAuditFindingEvidence(
                    int auditFindingID,
                    int organizationID)
        {
            const string sql = @"
        SELECT
            AuditFindingEvidenceID,
            EvidenceType,
            EvidenceDescription,
            OriginalFileName,
            ReferenceNumber,
            FilePath,
            UploadedDate
        FROM dbo.LSPro_AuditFindingEvidence
        WHERE AuditFindingID = @AuditFindingID
          AND OrganizationID = @OrganizationID
          AND IsDeleted = 0
        ORDER BY UploadedDate DESC;";

            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@AuditFindingID", SqlDbType.Int)
                    .Value = auditFindingID;

                cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                    .Value = organizationID;

                da.Fill(dt);
            }

            return dt;
        }
        public int DeleteAuditFindingEvidence(
    int evidenceID,
    int auditFindingID,
    int organizationID)
        {
            const string sql = @"
        UPDATE dbo.LSPro_AuditFindingEvidence
        SET IsDeleted = 1
        WHERE AuditFindingEvidenceID = @EvidenceID
          AND AuditFindingID = @AuditFindingID
          AND OrganizationID = @OrganizationID
          AND IsDeleted = 0;";

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@EvidenceID", SqlDbType.Int)
                    .Value = evidenceID;

                cmd.Parameters.Add("@AuditFindingID", SqlDbType.Int)
                    .Value = auditFindingID;

                cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                    .Value = organizationID;

                con.Open();

                return cmd.ExecuteNonQuery();
            }
        }
        public DataTable GetAuditFindings(int auditPlanID, int organizationID)
        {
            const string sql = @"
        SELECT
            AuditFindingID,
            FindingNumber,
            FindingDate,
            FindingType,
            Severity,
            FindingDescription,
            FindingStatus,
            ResponseDueDate
        FROM dbo.LSPro_AuditFinding
        WHERE AuditPlanID = @AuditPlanID
          AND OrganizationID = @OrganizationID
          AND IsDeleted = 0
        ORDER BY FindingDate DESC, AuditFindingID DESC;";

            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@AuditPlanID", SqlDbType.Int)
                    .Value = auditPlanID;

                cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                    .Value = organizationID;

                da.Fill(dt);
            }

            return dt;
        }
    }
}