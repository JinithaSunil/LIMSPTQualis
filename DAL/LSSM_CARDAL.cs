using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using LIMS.Models;

namespace LIMS.DAL
{
    public class LSSM_CARDAL
    {
        private readonly string cs =
            ConfigurationManager.ConnectionStrings["CM"].ConnectionString;

        private static object DbVal(object v) { return v ?? DBNull.Value; }

        public DataTable GetPlans()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_LSSM_CAR_GetPlans", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }

        public string GenerateNo(DateTime d)
        {
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_LSSM_CAR_GenerateNo", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CARDate", d.Date);
                con.Open();
                return Convert.ToString(cmd.ExecuteScalar());
            }
        }

        /// <summary>Table[0] plan + summary, [1] team, [2] header, [3] non-conformities, [4] observations</summary>
        public DataSet Load(int planID)
        {
            DataSet ds = new DataSet();
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_LSSM_CAR_Load", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PlanID", planID);
                new SqlDataAdapter(cmd).Fill(ds);
            }
            return ds;
        }

        public int Save(LSSM_CAR_Class c)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        int planID;

                        using (SqlCommand cmd = new SqlCommand("sp_LSSM_CAR_Save", con, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@PlanID", c.PlanID);
                            cmd.Parameters.AddWithValue("@CARNo", DbVal(c.CARNo));
                            cmd.Parameters.AddWithValue("@CARDate", c.CARDate.Date);
                            cmd.Parameters.AddWithValue("@Status", DbVal(c.Status));
                            cmd.Parameters.AddWithValue("@CreatedBy", c.CreatedBy);
                            planID = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        using (SqlCommand cmd = new SqlCommand("sp_LSSM_CAR_ClearRows", con, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@PlanID", planID);
                            cmd.ExecuteNonQuery();
                        }

                        foreach (LSSM_CARItem_Class i in c.Items)
                        {
                            using (SqlCommand cmd = new SqlCommand("sp_LSSM_CAR_SaveItem", con, tx))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@PlanID", planID);
                                cmd.Parameters.AddWithValue("@ItemNo", i.ItemNo);
                                cmd.Parameters.AddWithValue("@Category", DbVal(i.Category));
                                cmd.Parameters.AddWithValue("@ClauseNo", DbVal(i.ClauseNo));
                                cmd.Parameters.AddWithValue("@Finding", DbVal(i.Finding));
                                cmd.Parameters.AddWithValue("@RootCause", DbVal(i.RootCause));
                                cmd.Parameters.AddWithValue("@Correction", DbVal(i.Correction));
                                cmd.Parameters.AddWithValue("@CorrectiveAction", DbVal(i.CorrectiveAction));
                                cmd.Parameters.AddWithValue("@VerificationResult", DbVal(i.VerificationResult));
                                cmd.Parameters.Add("@VerificationDate", SqlDbType.Date).Value =
                                    i.VerificationDate.HasValue ? (object)i.VerificationDate.Value.Date : DBNull.Value;
                                cmd.ExecuteNonQuery();
                            }
                        }

                        foreach (LSSM_CARObservation_Class o in c.Observations)
                        {
                            using (SqlCommand cmd = new SqlCommand("sp_LSSM_CAR_SaveObservation", con, tx))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@PlanID", planID);
                                cmd.Parameters.AddWithValue("@ObsNo", o.ObsNo);
                                cmd.Parameters.AddWithValue("@Observation", DbVal(o.Observation));
                                cmd.Parameters.AddWithValue("@ImprovementPlan", DbVal(o.ImprovementPlan));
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
