using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using LIMS.Models;

namespace LIMS.DAL
{
    public class LSSM_QuestionnaireDAL
    {
        private readonly string cs =
            ConfigurationManager.ConnectionStrings["CM"].ConnectionString;

        private static object DbVal(object v)
        {
            return v ?? DBNull.Value;
        }

        // plan picker
        public DataTable GetPlans(int stage)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_LSSM_Questionnaire_GetPlans", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AuditStage", stage);
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }

        /// <summary>Table[0] = plan, Table[1] = saved header (0/1 row), Table[2] = questions/answers</summary>
        public DataSet Load(int planID)
        {
            DataSet ds = new DataSet();
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_LSSM_Questionnaire_Load", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PlanID", planID);
                new SqlDataAdapter(cmd).Fill(ds);
            }
            return ds;
        }

        /// <summary>Table[0] = header, Table[1] = answers</summary>
        public DataSet LoadById(int questionnaireID)
        {
            DataSet ds = new DataSet();
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_LSSM_Questionnaire_LoadById", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@QuestionnaireID", questionnaireID);
                new SqlDataAdapter(cmd).Fill(ds);
            }
            return ds;
        }

        // header + answers in ONE transaction
        public int Save(LSSM_Questionnaire_Class q)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        int id;

                        using (SqlCommand cmd = new SqlCommand("sp_LSSM_Questionnaire_Save", con, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@QuestionnaireID", q.QuestionnaireID);
                            cmd.Parameters.AddWithValue("@PlanID", q.PlanID);
                            cmd.Parameters.AddWithValue("@AuditStage", q.AuditStage);
                            cmd.Parameters.AddWithValue("@RespondentName", DbVal(q.RespondentName));
                            cmd.Parameters.AddWithValue("@CompanyName", DbVal(q.CompanyName));
                            cmd.Parameters.AddWithValue("@QuestionnaireDate", q.QuestionnaireDate.Date);
                            cmd.Parameters.AddWithValue("@Suggestions", DbVal(q.Suggestions));
                            cmd.Parameters.AddWithValue("@Status", DbVal(q.Status));
                            cmd.Parameters.AddWithValue("@CreatedBy", q.CreatedBy);
                            id = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // remove old answers, then insert the current ones
                        using (SqlCommand cmd = new SqlCommand("sp_LSSM_Questionnaire_ClearAnswers", con, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@QuestionnaireID", id);
                            cmd.ExecuteNonQuery();
                        }

                        foreach (LSSM_QuestionnaireAnswer_Class a in q.Answers)
                        {
                            using (SqlCommand cmd = new SqlCommand("sp_LSSM_Questionnaire_SaveAnswer", con, tx))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@QuestionnaireID", id);
                                cmd.Parameters.AddWithValue("@QuestionID", a.QuestionID);
                                cmd.Parameters.AddWithValue("@Section", a.Section);
                                cmd.Parameters.AddWithValue("@SequenceNo", a.SequenceNo);
                                cmd.Parameters.AddWithValue("@QuestionText", a.QuestionText);
                                cmd.Parameters.AddWithValue("@Score", a.Score);
                                cmd.Parameters.AddWithValue("@Remarks", DbVal(a.Remarks));
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                        return id;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public void UpdateFile(int questionnaireID, string htmlFile)
        {
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_LSSM_Questionnaire_UpdateFile", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@QuestionnaireID", questionnaireID);
                cmd.Parameters.AddWithValue("@HtmlFile", DbVal(htmlFile));
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
