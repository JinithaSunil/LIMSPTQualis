using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using LIMS.Models;

namespace LIMS.DAL
{
    public class LSSM_DeclarationDAL
    {
        private readonly string cs =
            ConfigurationManager.ConnectionStrings["CM"].ConnectionString;

        public DataTable GetPlans(int stage)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_LSSM_Declaration_GetPlans", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AuditStage", stage);
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }

        /// <summary>Table[0] plan, Table[1] current members with saved date</summary>
        public DataSet Load(int planID)
        {
            DataSet ds = new DataSet();
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_LSSM_Declaration_Load", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PlanID", planID);
                new SqlDataAdapter(cmd).Fill(ds);
            }
            return ds;
        }

        public void Save(LSSM_Declaration_Class d)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand("sp_LSSM_Declaration_Clear", con, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@PlanID", d.PlanID);
                            cmd.ExecuteNonQuery();
                        }

                        foreach (LSSM_DeclarationRow_Class r in d.Rows)
                        {
                            using (SqlCommand cmd = new SqlCommand("sp_LSSM_Declaration_SaveRow", con, tx))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@PlanID", d.PlanID);
                                cmd.Parameters.AddWithValue("@EmployeeID", r.EmployeeID);
                                cmd.Parameters.AddWithValue("@TeamRole", r.TeamRole);
                                cmd.Parameters.AddWithValue("@SequenceNo", r.SequenceNo);
                                cmd.Parameters.AddWithValue("@DeclarationDate", r.DeclarationDate.Date);
                                cmd.Parameters.AddWithValue("@CreatedBy", d.CreatedBy);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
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
