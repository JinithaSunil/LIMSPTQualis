using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using LIMS.Models;

namespace LIMS.DAL
{
    public class LSSM_AuditPlanDAL
    {
        private readonly string cs =ConfigurationManager.ConnectionStrings["CM"].ConnectionString;

        private static object DbVal(object v) { return v ?? DBNull.Value; }

        private static object IdOrNull(int id) { return id > 0 ? (object)id : DBNull.Value; }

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

        private DataSet FillSet(string sp, Action<SqlCommand> addParams)
        {
            DataSet ds = new DataSet();
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(sp, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                addParams(cmd);
                new SqlDataAdapter(cmd).Fill(ds);
            }
            return ds;
        }

        public DataTable GetAuditors() { return Fill("sp_LSSM_GetAuditors"); }

        public DataTable GetAssignments(int stage)
        {
            return Fill("sp_LSSM_Plan_GetAssignments", c => c.Parameters.AddWithValue("@AuditStage", stage));
        }

        public DataSet LoadAssignment(int assignmentID)
        {
            return FillSet("sp_LSSM_Plan_LoadAssignment", c => c.Parameters.AddWithValue("@AssignmentID", assignmentID));
        }

        public DataSet LoadPlan(int planID)
        {
            return FillSet("sp_LSSM_Plan_Load", c => c.Parameters.AddWithValue("@PlanID", planID));
        }

        public string GenerateNo(DateTime planDate)
        {
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_LSSM_Plan_GenerateNo", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PlanDate", planDate.Date);
                con.Open();
                return Convert.ToString(cmd.ExecuteScalar());
            }
        }

        // header + schedule in ONE transaction
        public int Save(LSSM_AuditPlan_Class p)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        int planID;

                        using (SqlCommand cmd = new SqlCommand("sp_LSSM_Plan_Save", con, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@PlanID", p.PlanID);
                            cmd.Parameters.AddWithValue("@AssignmentID", p.AssignmentID);
                            cmd.Parameters.AddWithValue("@PlanNo", DbVal(p.PlanNo));
                            cmd.Parameters.AddWithValue("@ClientRepresentative", DbVal(p.ClientRepresentative));
                            cmd.Parameters.AddWithValue("@LanguageUsed", DbVal(p.LanguageUsed));
                            cmd.Parameters.AddWithValue("@AuditCriteria", DbVal(p.AuditCriteria));
                            cmd.Parameters.AddWithValue("@CertificationScope", DbVal(p.CertificationScope));
                            cmd.Parameters.AddWithValue("@AuditObjective", DbVal(p.AuditObjective));
                            cmd.Parameters.AddWithValue("@AuditDuration", p.AuditDuration);
                            cmd.Parameters.AddWithValue("@Remarks", DbVal(p.Remarks));
                            cmd.Parameters.AddWithValue("@PreparedBy", IdOrNull(p.PreparedBy));
                            cmd.Parameters.AddWithValue("@PreparedDate", p.PreparedDate.Date);
                            cmd.Parameters.AddWithValue("@Status", DbVal(p.Status));
                            cmd.Parameters.AddWithValue("@CreatedBy", p.CreatedBy);
                            planID = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        using (SqlCommand cmd = new SqlCommand("sp_LSSM_Plan_ClearSchedule", con, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@PlanID", planID);
                            cmd.ExecuteNonQuery();
                        }

                        int seq = 1;
                        foreach (LSSM_AuditPlanSchedule_Class r in p.Schedule)
                        {
                            using (SqlCommand cmd = new SqlCommand("sp_LSSM_Plan_SaveSchedule", con, tx))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@PlanID", planID);
                                cmd.Parameters.AddWithValue("@AuditDate", r.AuditDate.Date);
                                cmd.Parameters.Add("@FromTime", SqlDbType.Time).Value = r.FromTime;
                                cmd.Parameters.Add("@ToTime", SqlDbType.Time).Value =
                                    r.ToTime.HasValue ? (object)r.ToTime.Value : DBNull.Value;
                                cmd.Parameters.AddWithValue("@Department", string.Empty);
                                cmd.Parameters.AddWithValue("@ProcessName", DbVal(r.ProcessName));
                                cmd.Parameters.AddWithValue("@AuditorID", IdOrNull(r.AuditorID));
                                cmd.Parameters.AddWithValue("@IsAllAuditors", r.IsAllAuditors);
                                cmd.Parameters.AddWithValue("@Auditee", DbVal(r.Auditee));
                                cmd.Parameters.AddWithValue("@ClauseReference", DbVal(r.ClauseReference));
                                cmd.Parameters.AddWithValue("@Remarks", string.Empty);
                                cmd.Parameters.AddWithValue("@SequenceNo", seq++);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                        return planID;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}