using LIMS.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace LIMS.DAL
{
    public class LSSM_S2_AuditReportDAL
    {        
        public DataTable GetAuditPlan(int planID)
        {
            return DbHelper.ExecuteDataTable(
                CommandType.StoredProcedure,
                "sp_LSSM_S2_GetAuditPlan",
                new SqlParameter("@PlanID", planID));
        }
        public DataTable GetAuditReport(int planID)
        {
            return DbHelper.ExecuteDataTable(
                CommandType.StoredProcedure,
                "sp_LSSM_S2_LoadAuditReport",
                new SqlParameter("@PlanID", planID));
        }
        public int Save(LSSM_S2_AuditReport_class obj)
        {
            object id = DbHelper.ExecuteScalar(
                CommandType.StoredProcedure,
                "sp_LSSM_S2_SaveAuditReport",

                new SqlParameter("@ReportID", obj.ReportID),
                new SqlParameter("@PlanID", obj.PlanID),
                new SqlParameter("@AuditObjective", obj.AuditObjective),
                new SqlParameter("@AuditCriteria", obj.AuditCriteria),
                new SqlParameter("@AuditMethod", obj.AuditMethod),
                new SqlParameter("@AuditSummary", obj.AuditSummary),
                new SqlParameter("@AuditDuration", obj.AuditDuration),
                new SqlParameter("@OpeningMeeting", obj.OpeningMeeting),
                new SqlParameter("@ClosingMeeting", obj.ClosingMeeting),
                new SqlParameter("@ObjectiveMet", obj.ObjectiveMet),

                new SqlParameter("@CertificationScope", obj.CertificationScope),
                new SqlParameter("@VerifiedScope", obj.VerifiedScope),
                new SqlParameter("@ScopeChanges", obj.ScopeChanges),
                new SqlParameter("@ScopeExclusions", obj.ScopeExclusions),
                new SqlParameter("@ScopeRecommended", obj.ScopeRecommended),
                new SqlParameter("@ScopeReduction", obj.ScopeReduction),
                new SqlParameter("@ExpansionAudit", obj.ExpansionAudit),
                new SqlParameter("@ScopeRemarks", obj.ScopeRemarks),

                new SqlParameter("@AuditConclusion", obj.AuditConclusion),

                new SqlParameter("@Recommendation", obj.Recommendation),
                new SqlParameter("@RecommendationRemarks", obj.RecommendationRemarks),
                new SqlParameter("@CorrectiveActionDueDate", obj.CorrectiveActionDueDate),
                new SqlParameter("@FollowUpAudit", obj.FollowUpAudit),

                new SqlParameter("@Remarks", obj.Remarks),
                new SqlParameter("@CreatedBy", obj.CreatedBy));

            return Convert.ToInt32(id);
        }
        public string GenerateAuditReport(int planID)
        {
            DataSet ds = DbHelper.ExecuteDataSet(
                CommandType.StoredProcedure,
                "sp_LSSM_S2_LoadAuditReportWord",
                new SqlParameter("@PlanID", planID));

            LSSM_S2_AuditReportGenerator gen =
                new LSSM_S2_AuditReportGenerator();

            return gen.Generate(ds);
        }
        public string GetAuditReportFile(int planID)
        {
            object obj = DbHelper.ExecuteScalar(
                CommandType.StoredProcedure,
                "sp_LSSM_S2_GetAuditReportFile",
                new SqlParameter("@PlanID", planID));

            if (obj == null || obj == DBNull.Value)
                return "";

            return obj.ToString();
        }
        public DataTable GetFindings(int reportID)
        {
            return DbHelper.ExecuteDataTable(
                CommandType.StoredProcedure,
                "sp_LSSM_S2_LoadAuditFindings",
                new SqlParameter("@ReportID", reportID));
        }
        public void SaveFinding(LSSM_S2_AuditFinding obj)
        {
            DbHelper.ExecuteNonQuery(
                CommandType.StoredProcedure,
                "sp_LSSM_S2_SaveAuditFinding",

                new SqlParameter("@ReportID", obj.ReportID),
                new SqlParameter("@ClauseNo", obj.ClauseNo),
                new SqlParameter("@Requirement", obj.Requirement),
                new SqlParameter("@Finding", obj.Finding),
                new SqlParameter("@Category", obj.Category),
                new SqlParameter("@Evidence", obj.Evidence),
                new SqlParameter("@CreatedBy", obj.CreatedBy));
        }
        public void DeleteFindings(int reportID)
        {
            DbHelper.ExecuteNonQuery(
                CommandType.StoredProcedure,
                "sp_LSSM_S2_DeleteAuditFindings",
                new SqlParameter("@ReportID", reportID));
        }
        public DataTable GetClauseAssessment(int reportID)
        {
            return DbHelper.ExecuteDataTable(
                CommandType.StoredProcedure,
                "sp_LSSM_S2_LoadClauseAssessment",
                new SqlParameter("@ReportID", reportID));
        }
        public void SaveClauseAssessment(ClauseAssessment obj)
        {
            DbHelper.ExecuteNonQuery(
                CommandType.StoredProcedure,
                "sp_LSSM_S2_SaveClauseAssessment",

                new SqlParameter("@ReportID", obj.ReportID),
                new SqlParameter("@ClauseNo", obj.ClauseNo),
                new SqlParameter("@ClauseTitle", obj.ClauseTitle),
                new SqlParameter("@Status", obj.Status),
                new SqlParameter("@Evidence", obj.Evidence),
                new SqlParameter("@Remarks", obj.Remarks),
                new SqlParameter("@CreatedBy", obj.CreatedBy));
        }
        public void DeleteClauseAssessment(int reportID)
        {
            DbHelper.ExecuteNonQuery(
                CommandType.StoredProcedure,
                "sp_LSSM_S2_DeleteClauseAssessment",
                new SqlParameter("@ReportID", reportID));
        }
    }
}