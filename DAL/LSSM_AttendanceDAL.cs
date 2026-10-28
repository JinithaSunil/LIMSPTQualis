using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using LIMS.Models;

namespace LIMS.DAL
{
    public class LSSM_AttendanceDAL
    {
        private readonly string cs =
            ConfigurationManager.ConnectionStrings["CM"].ConnectionString;

        private static object DbVal(object v) { return v ?? DBNull.Value; }

        public DataTable GetPlans(int stage)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_LSSM_Attendance_GetPlans", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AuditStage", stage);
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }

        /// <summary>Table[0] plan, [1] team, [2] saved header, [3] saved attendees, [4] Stage I attendees</summary>
        public DataSet Load(int planID)
        {
            DataSet ds = new DataSet();
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_LSSM_Attendance_Load", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PlanID", planID);
                new SqlDataAdapter(cmd).Fill(ds);
            }
            return ds;
        }

        public int Save(LSSM_Attendance_Class a)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        int planID;

                        using (SqlCommand cmd = new SqlCommand("sp_LSSM_Attendance_Save", con, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@PlanID", a.PlanID);
                            cmd.Parameters.AddWithValue("@AttendanceDate", a.AttendanceDate.Date);
                            cmd.Parameters.AddWithValue("@AuditTime", DbVal(a.AuditTime));
                            cmd.Parameters.AddWithValue("@Status", DbVal(a.Status));
                            cmd.Parameters.AddWithValue("@CreatedBy", a.CreatedBy);
                            planID = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        using (SqlCommand cmd = new SqlCommand("sp_LSSM_Attendance_ClearRows", con, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@PlanID", planID);
                            cmd.ExecuteNonQuery();
                        }

                        foreach (LSSM_AttendanceRow_Class r in a.Rows)
                        {
                            using (SqlCommand cmd = new SqlCommand("sp_LSSM_Attendance_SaveRow", con, tx))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@PlanID", planID);
                                cmd.Parameters.AddWithValue("@AttendanceDate", a.AttendanceDate.Date);
                                cmd.Parameters.AddWithValue("@EmployeeName", DbVal(r.EmployeeName));
                                cmd.Parameters.AddWithValue("@Department", DbVal(r.Department));
                                cmd.Parameters.AddWithValue("@CreatedBy", a.CreatedBy);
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