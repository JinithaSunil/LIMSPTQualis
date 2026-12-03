using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace LIMS.DAL
{
    public class LSPro_FactoryAssessmentDAL
    {
        public DataTable GetAuditReference(int auditPlanID, int organizationID)
        {
            const string sql = @"
                    SELECT
                        ap.AuditPlanID,
                        ap.AuditPlanNumber,
                        ap.ApplicationID,
                        ah.ApplicationNo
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
                cmd.Parameters.Add("@AuditPlanID", SqlDbType.Int)
                    .Value = auditPlanID;

                cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                    .Value = organizationID;

                da.Fill(dt);
            }

            return dt;
        }
        public DataTable GetFactoryDetailsByAuditPlan(
    int auditPlanID,
    int organizationID)
        {
            const string sql = @"
        SELECT
            ah.ManufacturerName,
            ah.FactoryName,
            ah.FactoryAddress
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
                cmd.Parameters.Add("@AuditPlanID", SqlDbType.Int)
                    .Value = auditPlanID;

                cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                    .Value = organizationID;

                da.Fill(dt);
            }

            return dt;
        }
        public DataTable GetFactoryAssessment(
    int factoryAssessmentID,
    int auditPlanID,
    int organizationID)
        {
            const string sql = @"
        SELECT
            FactoryAssessmentID,
            AuditPlanID,
            AssessmentNumber,
            AssessmentType,
            AssessmentStartDate,
            AssessmentEndDate,
            FactoryRepresentative,
            AssessmentSummary,
            Strengths,
            GeneralObservations,
            AssessmentRecommendation,
            AuditorConclusion,
            AssessmentStatus,
            OrganizationID,
            CreatedBy,
            CreatedDate,
            ModifiedBy,
            ModifiedDate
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
        public DataTable GetFactoryAssessmentChecklist(
    int auditPlanID,
    int factoryAssessmentID,
    int organizationID)
        {
            const string sql = @"
        SELECT
            d.FactoryAssessmentDetailID,
            d.ChecklistItemID,
            d.RequirementReference,
            d.AssessmentRequirement,
            ISNULL(d.ComplianceStatus, '') AS ComplianceStatus,
            ISNULL(d.AuditorObservation, '') AS AuditorObservation,
            ISNULL(d.EvidenceReference, '') AS EvidenceReference
        FROM dbo.LSPro_FactoryAssessmentDetails d
        INNER JOIN dbo.LSPro_FactoryAssessment fa
            ON fa.FactoryAssessmentID = d.FactoryAssessmentID
           AND fa.OrganizationID = d.OrganizationID
        WHERE fa.AuditPlanID = @AuditPlanID
          AND d.FactoryAssessmentID = @FactoryAssessmentID
          AND d.OrganizationID = @OrganizationID
          AND d.IsDeleted = 0
          AND fa.IsDeleted = 0
        ORDER BY d.FactoryAssessmentDetailID;";

            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@AuditPlanID", SqlDbType.Int)
                    .Value = auditPlanID;

                cmd.Parameters.Add("@FactoryAssessmentID", SqlDbType.Int)
                    .Value = factoryAssessmentID;

                cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                    .Value = organizationID;

                da.Fill(dt);
            }

            return dt;
        }
        public void SaveFactoryAssessmentDetails(
    int factoryAssessmentID,
    DataTable details,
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
                        // Verify that the assessment belongs to this organization.
                        const string checkSql = @"
                    SELECT COUNT(1)
                    FROM dbo.LSPro_FactoryAssessment
                    WHERE FactoryAssessmentID = @FactoryAssessmentID
                      AND OrganizationID = @OrganizationID
                      AND IsDeleted = 0;";

                        using (SqlCommand checkCmd =
                            new SqlCommand(checkSql, con, tran))
                        {
                            checkCmd.Parameters.Add("@FactoryAssessmentID", SqlDbType.Int)
                                .Value = factoryAssessmentID;

                            checkCmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                                .Value = organizationID;

                            if (Convert.ToInt32(checkCmd.ExecuteScalar()) == 0)
                                throw new Exception("Factory Assessment not found.");
                        }

                        foreach (DataRow row in details.Rows)
                        {
                            int checklistItemID =
                                Convert.ToInt32(row["ChecklistItemID"]);

                            string requirementReference =
                                Convert.ToString(row["RequirementReference"]);

                            string assessmentRequirement =
                                Convert.ToString(row["AssessmentRequirement"]);

                            string complianceStatus =
                                Convert.ToString(row["ComplianceStatus"]);

                            string auditorObservation =
                                Convert.ToString(row["AuditorObservation"]);

                            string evidenceReference =
                                Convert.ToString(row["EvidenceReference"]);

                            const string updateSql = @"
                        UPDATE dbo.LSPro_FactoryAssessmentDetails
                        SET
                            RequirementReference = @RequirementReference,
                            AssessmentRequirement = @AssessmentRequirement,
                            ComplianceStatus = @ComplianceStatus,
                            AuditorObservation = @AuditorObservation,
                            EvidenceReference = @EvidenceReference,
                            ModifiedBy = @UserID,
                            ModifiedDate = GETDATE()
                        WHERE FactoryAssessmentID = @FactoryAssessmentID
                          AND ChecklistItemID = @ChecklistItemID
                          AND OrganizationID = @OrganizationID
                          AND IsDeleted = 0;";

                            using (SqlCommand cmd =
                                new SqlCommand(updateSql, con, tran))
                            {
                                AddFactoryAssessmentDetailParameters(
                                    cmd,
                                    factoryAssessmentID,
                                    checklistItemID,
                                    requirementReference,
                                    assessmentRequirement,
                                    complianceStatus,
                                    auditorObservation,
                                    evidenceReference,
                                    organizationID,
                                    userID);

                                int rows = cmd.ExecuteNonQuery();

                                if (rows == 0)
                                {
                                    const string insertSql = @"
                                INSERT INTO dbo.LSPro_FactoryAssessmentDetails
                                (
                                    FactoryAssessmentID,
                                    ChecklistItemID,
                                    RequirementReference,
                                    AssessmentRequirement,
                                    ComplianceStatus,
                                    AuditorObservation,
                                    EvidenceReference,
                                    OrganizationID,
                                    CreatedBy,
                                    CreatedDate,
                                    IsDeleted
                                )
                                VALUES
                                (
                                    @FactoryAssessmentID,
                                    @ChecklistItemID,
                                    @RequirementReference,
                                    @AssessmentRequirement,
                                    @ComplianceStatus,
                                    @AuditorObservation,
                                    @EvidenceReference,
                                    @OrganizationID,
                                    @UserID,
                                    GETDATE(),
                                    0
                                );";

                                    using (SqlCommand insertCmd =
                                        new SqlCommand(insertSql, con, tran))
                                    {
                                        AddFactoryAssessmentDetailParameters(
                                            insertCmd,
                                            factoryAssessmentID,
                                            checklistItemID,
                                            requirementReference,
                                            assessmentRequirement,
                                            complianceStatus,
                                            auditorObservation,
                                            evidenceReference,
                                            organizationID,
                                            userID);

                                        insertCmd.ExecuteNonQuery();
                                    }
                                }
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
        }
        private void AddFactoryAssessmentDetailParameters(
    SqlCommand cmd,
    int factoryAssessmentID,
    int checklistItemID,
    string requirementReference,
    string assessmentRequirement,
    string complianceStatus,
    string auditorObservation,
    string evidenceReference,
    int organizationID,
    int userID)
        {
            cmd.Parameters.Add("@FactoryAssessmentID", SqlDbType.Int)
                .Value = factoryAssessmentID;

            cmd.Parameters.Add("@ChecklistItemID", SqlDbType.Int)
                .Value = checklistItemID;

            cmd.Parameters.Add("@RequirementReference", SqlDbType.NVarChar, 100)
                .Value = (object)requirementReference ?? DBNull.Value;

            cmd.Parameters.Add("@AssessmentRequirement", SqlDbType.NVarChar, 1000)
                .Value = (object)assessmentRequirement ?? DBNull.Value;

            cmd.Parameters.Add("@ComplianceStatus", SqlDbType.VarChar, 30)
                .Value = string.IsNullOrWhiteSpace(complianceStatus)
                    ? (object)DBNull.Value
                    : complianceStatus;

            cmd.Parameters.Add("@AuditorObservation", SqlDbType.NVarChar, -1)
                .Value = string.IsNullOrWhiteSpace(auditorObservation)
                    ? (object)DBNull.Value
                    : auditorObservation;

            cmd.Parameters.Add("@EvidenceReference", SqlDbType.NVarChar, 500)
                .Value = string.IsNullOrWhiteSpace(evidenceReference)
                    ? (object)DBNull.Value
                    : evidenceReference;

            cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                .Value = organizationID;

            cmd.Parameters.Add("@UserID", SqlDbType.Int)
                .Value = userID;
        }
        public int SaveFactoryAssessment(
    int factoryAssessmentID,
    int auditPlanID,
    string assessmentNumber,
    string assessmentType,
    DateTime? assessmentStartDate,
    DateTime? assessmentEndDate,
    string factoryRepresentative,
    string assessmentSummary,
    string strengths,
    string generalObservations,
    string auditorConclusion,
    string assessmentRecommendation,
    string assessmentStatus,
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
                        // Verify Audit Plan belongs to the organization.
                        const string checkSql = @"
                    SELECT COUNT(1)
                    FROM dbo.LSPro_AuditPlan
                    WHERE AuditPlanID = @AuditPlanID
                      AND OrganizationID = @OrganizationID
                      AND IsDeleted = 0;";

                        using (SqlCommand checkCmd =
                            new SqlCommand(checkSql, con, tran))
                        {
                            checkCmd.Parameters.Add("@AuditPlanID", SqlDbType.Int)
                                .Value = auditPlanID;

                            checkCmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                                .Value = organizationID;

                            if (Convert.ToInt32(checkCmd.ExecuteScalar()) == 0)
                                throw new Exception("Audit Plan not found.");
                        }

                        int savedAssessmentID = factoryAssessmentID;

                        if (factoryAssessmentID > 0)
                        {
                            const string updateSql = @"
                        UPDATE dbo.LSPro_FactoryAssessment
                        SET
                            AssessmentType = @AssessmentType,
                            AssessmentStartDate = @AssessmentStartDate,
                            AssessmentEndDate = @AssessmentEndDate,
                            FactoryRepresentative = @FactoryRepresentative,
                            AssessmentSummary = @AssessmentSummary,
                            Strengths = @Strengths,
                            GeneralObservations = @GeneralObservations,
                            AssessmentRecommendation = @AssessmentRecommendation,
                            AuditorConclusion = @AuditorConclusion,
                            AssessmentStatus = @AssessmentStatus,
                            ModifiedBy = @UserID,
                            ModifiedDate = GETDATE()
                        WHERE FactoryAssessmentID = @FactoryAssessmentID
                          AND AuditPlanID = @AuditPlanID
                          AND OrganizationID = @OrganizationID
                          AND IsDeleted = 0;";

                            using (SqlCommand cmd =
                                new SqlCommand(updateSql, con, tran))
                            {
                                AddFactoryAssessmentParameters(
                                    cmd,
                                    auditPlanID,
                                    assessmentNumber,
                                    assessmentType,
                                    assessmentStartDate,
                                    assessmentEndDate,
                                    factoryRepresentative,
                                    assessmentSummary,
                                    strengths,
                                    generalObservations,
                                    auditorConclusion,
                                    assessmentRecommendation,
                                    assessmentStatus,
                                    organizationID,
                                    userID);

                                cmd.Parameters.Add("@FactoryAssessmentID", SqlDbType.Int)
                                    .Value = factoryAssessmentID;

                                int rows = cmd.ExecuteNonQuery();

                                if (rows == 0)
                                    throw new Exception(
                                        "Factory Assessment could not be updated.");

                                savedAssessmentID = factoryAssessmentID;
                            }
                        }
                        else
                        {
                            const string insertSql = @"
                        INSERT INTO dbo.LSPro_FactoryAssessment
                        (
                            AuditPlanID,
                            AssessmentNumber,
                            AssessmentType,
                            AssessmentStartDate,
                            AssessmentEndDate,
                            FactoryRepresentative,
                            AssessmentSummary,
                            Strengths,
                            GeneralObservations,
                            AssessmentRecommendation,
                            AuditorConclusion,
                            AssessmentStatus,
                            OrganizationID,
                            CreatedBy,
                            CreatedDate,
                            IsDeleted
                        )
                        VALUES
                        (
                            @AuditPlanID,
                            @AssessmentNumber,
                            @AssessmentType,
                            @AssessmentStartDate,
                            @AssessmentEndDate,
                            @FactoryRepresentative,
                            @AssessmentSummary,
                            @Strengths,
                            @GeneralObservations,
                            @AssessmentRecommendation,
                            @AuditorConclusion,
                            @AssessmentStatus,
                            @OrganizationID,
                            @UserID,
                            GETDATE(),
                            0
                        );

                        SELECT CAST(SCOPE_IDENTITY() AS INT);";

                            using (SqlCommand cmd =
                                new SqlCommand(insertSql, con, tran))
                            {
                                AddFactoryAssessmentParameters(
                                    cmd,
                                    auditPlanID,
                                    assessmentNumber,
                                    assessmentType,
                                    assessmentStartDate,
                                    assessmentEndDate,
                                    factoryRepresentative,
                                    assessmentSummary,
                                    strengths,
                                    generalObservations,
                                    auditorConclusion,
                                    assessmentRecommendation,
                                    assessmentStatus,
                                    organizationID,
                                    userID);

                                savedAssessmentID = Convert.ToInt32(
                                    cmd.ExecuteScalar());
                            }
                        }

                        tran.Commit();

                        return savedAssessmentID;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }
        private void AddFactoryAssessmentParameters(
    SqlCommand cmd,
    int auditPlanID,
    string assessmentNumber,
    string assessmentType,
    DateTime? assessmentStartDate,
    DateTime? assessmentEndDate,
    string factoryRepresentative,
    string assessmentSummary,
    string strengths,
    string generalObservations,
    string auditorConclusion,
    string assessmentRecommendation,
    string assessmentStatus,
    int organizationID,
    int userID)
        {
            cmd.Parameters.Add("@AuditPlanID", SqlDbType.Int)
                .Value = auditPlanID;

            cmd.Parameters.Add("@AssessmentNumber", SqlDbType.VarChar, 50)
                .Value = assessmentNumber;

            cmd.Parameters.Add("@AssessmentType", SqlDbType.VarChar, 50)
                .Value = string.IsNullOrWhiteSpace(assessmentType)
                    ? (object)DBNull.Value : assessmentType;

            cmd.Parameters.Add("@AssessmentStartDate", SqlDbType.Date)
                .Value = (object)assessmentStartDate ?? DBNull.Value;

            cmd.Parameters.Add("@AssessmentEndDate", SqlDbType.Date)
                .Value = (object)assessmentEndDate ?? DBNull.Value;

            cmd.Parameters.Add("@FactoryRepresentative", SqlDbType.NVarChar, 150)
                .Value = string.IsNullOrWhiteSpace(factoryRepresentative)
                    ? (object)DBNull.Value : factoryRepresentative;

            cmd.Parameters.Add("@AssessmentSummary", SqlDbType.NVarChar, -1)
                .Value = string.IsNullOrWhiteSpace(assessmentSummary)
                    ? (object)DBNull.Value : assessmentSummary;

            cmd.Parameters.Add("@Strengths", SqlDbType.NVarChar, -1)
                .Value = string.IsNullOrWhiteSpace(strengths)
                    ? (object)DBNull.Value : strengths;

            cmd.Parameters.Add("@GeneralObservations", SqlDbType.NVarChar, -1)
                .Value = string.IsNullOrWhiteSpace(generalObservations)
                    ? (object)DBNull.Value : generalObservations;

            cmd.Parameters.Add("@AuditorConclusion", SqlDbType.NVarChar, -1)
                .Value = string.IsNullOrWhiteSpace(auditorConclusion)
                    ? (object)DBNull.Value : auditorConclusion;

            cmd.Parameters.Add("@AssessmentRecommendation", SqlDbType.VarChar, 50)
                .Value = string.IsNullOrWhiteSpace(assessmentRecommendation)
                    ? (object)DBNull.Value : assessmentRecommendation;

            cmd.Parameters.Add("@AssessmentStatus", SqlDbType.VarChar, 30)
                .Value = assessmentStatus;

            cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                .Value = organizationID;

            cmd.Parameters.Add("@UserID", SqlDbType.Int)
                .Value = userID;
        }
        public DataTable GetFactoryAssessmentHistory(
    int auditPlanID,
    int organizationID)
        {
            const string sql = @"
        SELECT
            FactoryAssessmentID,
            AssessmentNumber,
            AssessmentType,
            AssessmentStartDate,
            AssessmentEndDate,
            AssessmentStatus,
            CreatedDate
        FROM dbo.LSPro_FactoryAssessment
        WHERE AuditPlanID = @AuditPlanID
          AND OrganizationID = @OrganizationID
          AND IsDeleted = 0
        ORDER BY CreatedDate DESC, FactoryAssessmentID DESC;";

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