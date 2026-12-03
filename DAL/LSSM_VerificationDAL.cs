using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using LIMS.Models;

namespace LIMS.DAL
{
    public class LSSM_VerificationDAL
    {
        private readonly string cs =
            ConfigurationManager.ConnectionStrings["CM"].ConnectionString;

        private static object DbVal(object v) { return v ?? DBNull.Value; }

        private DataTable Fill(string sp)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(sp, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }

        public DataTable GetPlans() { return Fill("sp_LSSM_Verification_GetPlans"); }

        public DataTable GetAuditors() { return Fill("sp_LSSM_GetAuditors"); }

        /// <summary>Table[0] plan + summary, [1] team, [2] saved header, [3] saved items</summary>
        public DataSet Load(int planID)
        {
            DataSet ds = new DataSet();
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_LSSM_Verification_Load", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PlanID", planID);
                new SqlDataAdapter(cmd).Fill(ds);
            }
            return ds;
        }

        public int Save(LSSM_Verification_Class v)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        int planID;

                        using (SqlCommand cmd = new SqlCommand("sp_LSSM_Verification_Save", con, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@PlanID", v.PlanID);
                            cmd.Parameters.AddWithValue("@VerificationDate", v.VerificationDate.Date);
                            cmd.Parameters.AddWithValue("@VerifiedBy", v.VerifiedBy);
                            cmd.Parameters.AddWithValue("@Decision", DbVal(v.Decision));
                            cmd.Parameters.AddWithValue("@OverallRemarks", DbVal(v.OverallRemarks));
                            cmd.Parameters.AddWithValue("@Stage2Eligible", v.Stage2Eligible);
                            cmd.Parameters.AddWithValue("@Status", DbVal(v.Status));
                            cmd.Parameters.AddWithValue("@CreatedBy", v.CreatedBy);
                            planID = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        using (SqlCommand cmd = new SqlCommand("sp_LSSM_Verification_ClearItems", con, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@PlanID", planID);
                            cmd.ExecuteNonQuery();
                        }

                        foreach (LSSM_VerificationItem_Class i in v.Items)
                        {
                            using (SqlCommand cmd = new SqlCommand("sp_LSSM_Verification_SaveItem", con, tx))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@PlanID", planID);
                                cmd.Parameters.AddWithValue("@ItemNo", i.ItemNo);
                                cmd.Parameters.AddWithValue("@NCText", DbVal(i.NCText));
                                cmd.Parameters.AddWithValue("@CorrectiveAction", DbVal(i.CorrectiveAction));
                                cmd.Parameters.AddWithValue("@VerificationStatus", DbVal(i.VerificationStatus));
                                cmd.Parameters.Add("@VerificationDate", SqlDbType.Date).Value =
                                    i.VerificationDate.HasValue ? (object)i.VerificationDate.Value.Date : DBNull.Value;
                                cmd.Parameters.AddWithValue("@VerificationRemarks", DbVal(i.VerificationRemarks));
                                cmd.Parameters.AddWithValue("@EvidenceFile", DbVal(i.EvidenceFile));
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
