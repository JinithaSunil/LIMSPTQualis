using Microsoft.AspNet.SignalR.Infrastructure;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Data.SqlClient;

namespace LIMS.DAL
{
    public class LSPro_AuditPlanDAL
    {
        private readonly string cs = ConfigurationManager.ConnectionStrings["CM"].ConnectionString;
        public DataTable GetAuditors()
        {
            return Fill("sp_LSPro_GetAuditors");
        }
        private DataTable Fill(string sp, Action<SqlCommand> addParams = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(sp, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (addParams != null) addParams(cmd);
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }
        public int SaveLSProAuditTeam(
    int auditPlanningID,
    string teamJSON,
    int organizationID,
    int userID)
        {
            int result = 0;

            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(
                "dbo.usp_LSPro_AuditTeam_Save", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@AuditPlanningID", SqlDbType.Int)
                    .Value = auditPlanningID;

                cmd.Parameters.Add("@TeamJSON", SqlDbType.NVarChar, -1)
                    .Value = teamJSON;

                cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                    .Value = organizationID;

                cmd.Parameters.Add("@UserID", SqlDbType.Int)
                    .Value = userID;

                con.Open();

                result = Convert.ToInt32(cmd.ExecuteScalar());
            }

            return result;
        }
        public bool SaveLSProSPK(
                    int auditPlanningID,
                    string spkNumber,
                    DateTime spkDate,
                    DateTime issueDate,
                    DateTime validFrom,
                    DateTime validTo,
                    string remarks,
                    int organizationID,
                    int userID)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(
                    ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "dbo.usp_LSPro_SPK_Save", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@AuditPlanningID", SqlDbType.Int).Value =
                            auditPlanningID;

                        cmd.Parameters.Add("@SPKNumber", SqlDbType.VarChar, 50).Value =
                            spkNumber;

                        cmd.Parameters.Add("@SPKDate", SqlDbType.Date).Value =
                            spkDate.Date;

                        cmd.Parameters.Add("@IssueDate", SqlDbType.Date).Value =
                            issueDate.Date;

                        cmd.Parameters.Add("@ValidFrom", SqlDbType.Date).Value =
                            validFrom.Date;

                        cmd.Parameters.Add("@ValidTo", SqlDbType.Date).Value =
                            validTo.Date;

                        cmd.Parameters.Add("@Remarks", SqlDbType.VarChar, -1).Value =
                            string.IsNullOrWhiteSpace(remarks)
                                ? (object)DBNull.Value
                                : remarks;

                        cmd.Parameters.Add("@OrganizationID", SqlDbType.Int).Value =
                            organizationID;

                        cmd.Parameters.Add("@UserID", SqlDbType.Int).Value =
                            userID;

                        con.Open();

                        int rowsAffected = cmd.ExecuteNonQuery();

                        return rowsAffected > 0;
                    }
                }
            }
            catch
            {
                throw;
            }
        }


        public int SaveLSProAuditPlanning(
            int auditPlanningID,
            int applicationID,
            string auditLocation,
            DateTime? proposedStartDate,
            DateTime? proposedEndDate,
            string auditScope,
            string auditObjectives,
            string planningRemarks,
            string planningStatus,
            int organizationID,
            int userID)
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(
                "dbo.usp_LSPro_AuditPlanning_Save", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@AuditPlanningID", SqlDbType.Int).Value =
                    auditPlanningID;

                cmd.Parameters.Add("@ApplicationID", SqlDbType.Int).Value =
                    applicationID;

                cmd.Parameters.Add("@AuditLocation", SqlDbType.VarChar, 500).Value =
                    string.IsNullOrWhiteSpace(auditLocation)
                        ? (object)DBNull.Value : auditLocation;

                cmd.Parameters.Add("@ProposedAuditStartDate", SqlDbType.Date).Value =
                    proposedStartDate.HasValue
                        ? (object)proposedStartDate.Value.Date : DBNull.Value;

                cmd.Parameters.Add("@ProposedAuditEndDate", SqlDbType.Date).Value =
                    proposedEndDate.HasValue
                        ? (object)proposedEndDate.Value.Date : DBNull.Value;

                cmd.Parameters.Add("@AuditScope", SqlDbType.VarChar, -1).Value =
                    string.IsNullOrWhiteSpace(auditScope)
                        ? (object)DBNull.Value : auditScope;

                cmd.Parameters.Add("@AuditObjectives", SqlDbType.VarChar, -1).Value =
                    string.IsNullOrWhiteSpace(auditObjectives)
                        ? (object)DBNull.Value : auditObjectives;

                cmd.Parameters.Add("@PlanningRemarks", SqlDbType.VarChar, -1).Value =
                    string.IsNullOrWhiteSpace(planningRemarks)
                        ? (object)DBNull.Value : planningRemarks;

                cmd.Parameters.Add("@PlanningStatus", SqlDbType.VarChar, 30).Value =
                    string.IsNullOrWhiteSpace(planningStatus)
                        ? "Draft" : planningStatus;

                cmd.Parameters.Add("@OrganizationID", SqlDbType.Int).Value =
                    organizationID;

                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;

                con.Open();

                object result = cmd.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                    return 0;

                return Convert.ToInt32(result);
            }
        }

        public int SaveLSProAuditPlan(
            int auditPlanningID,
            string auditPlanNumber,
            DateTime planDate,
            DateTime auditStartDate,
            DateTime auditEndDate,
            string auditCriteria,
            string remarks,
            string scheduleJSON,
            int organizationID,
            int userID)
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(
                    "dbo.usp_LSPro_AuditPlan_Save", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@AuditPlanningID", SqlDbType.Int).Value =
                        auditPlanningID;

                    cmd.Parameters.Add("@AuditPlanNumber", SqlDbType.VarChar, 50).Value =
                        auditPlanNumber;

                    cmd.Parameters.Add("@PlanDate", SqlDbType.Date).Value =
                        planDate.Date;

                    cmd.Parameters.Add("@AuditStartDate", SqlDbType.Date).Value =
                        auditStartDate.Date;

                    cmd.Parameters.Add("@AuditEndDate", SqlDbType.Date).Value =
                        auditEndDate.Date;

                    cmd.Parameters.Add("@AuditCriteria", SqlDbType.VarChar, -1).Value =
                        string.IsNullOrWhiteSpace(auditCriteria)
                            ? (object)DBNull.Value
                            : auditCriteria;

                    cmd.Parameters.Add("@Remarks", SqlDbType.VarChar, -1).Value =
                        string.IsNullOrWhiteSpace(remarks)
                            ? (object)DBNull.Value
                            : remarks;

                    cmd.Parameters.Add("@ScheduleJSON", SqlDbType.NVarChar, -1).Value =
                        string.IsNullOrWhiteSpace(scheduleJSON)
                            ? "[]"
                            : scheduleJSON;

                    cmd.Parameters.Add("@OrganizationID", SqlDbType.Int).Value =
                        organizationID;

                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value =
                        userID;

                    SqlParameter outputParameter =
                        new SqlParameter("@SavedAuditPlanID", SqlDbType.Int);

                    outputParameter.Direction = ParameterDirection.Output;

                    cmd.Parameters.Add(outputParameter);

                    con.Open();

                    cmd.ExecuteNonQuery();

                    if (outputParameter.Value == DBNull.Value)
                        return 0;

                    return Convert.ToInt32(outputParameter.Value);
                }
            }
        }

    }
}