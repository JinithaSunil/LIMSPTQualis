using LIMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace LIMS.DAL
{
    public class AuditReportDAL
    {
        string cs = ConfigurationManager.ConnectionStrings["CM"].ConnectionString;
        public int Save(AuditReport obj)
        {
            int ReportID = 0;

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_LSSM_AuditReport_Save", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ReportID", obj.ReportID);

                cmd.Parameters.AddWithValue("@ApplicationID", obj.ApplicationID);

                cmd.Parameters.AddWithValue("@ReportDate", obj.ReportDate);

                cmd.Parameters.AddWithValue("@Organization", obj.Organization);

                cmd.Parameters.AddWithValue("@Representative", obj.Representative);

                cmd.Parameters.AddWithValue("@Address", obj.Address);

                cmd.Parameters.AddWithValue("@Scope", obj.Scope);

                cmd.Parameters.AddWithValue("@AuditLocation", obj.AuditLocation);

                cmd.Parameters.AddWithValue("@Personnel", obj.Personnel);

                cmd.Parameters.AddWithValue("@Conclusion", obj.Conclusion);

                cmd.Parameters.AddWithValue("@Remarks", obj.Remarks);

                cmd.Parameters.AddWithValue("@Status", obj.Status);

                cmd.Parameters.AddWithValue("@CreatedBy", obj.CreatedBy);

                con.Open();

                ReportID = Convert.ToInt32(cmd.ExecuteScalar());
            }

            return ReportID;
        }
        public void SaveFinding(LSSM_S1_AuditFinding obj)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd =
                    new SqlCommand("sp_LSSM_AuditFinding_Save", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FindingID", obj.FindingID);

                cmd.Parameters.AddWithValue("@ReportID", obj.ReportID);

                cmd.Parameters.AddWithValue("@ClauseNo", obj.Clause);

                cmd.Parameters.AddWithValue("@ProcessName", obj.Process);

                cmd.Parameters.AddWithValue("@Finding", obj.Finding);

                cmd.Parameters.AddWithValue("@Classification", obj.Classification);

                cmd.Parameters.AddWithValue("@ObjectiveEvidence", obj.ObjectiveEvidence);

                cmd.Parameters.AddWithValue("@Remarks", obj.Remarks);

                cmd.Parameters.AddWithValue("@CreatedBy", obj.CreatedBy);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }
        public void SaveClause(ClauseAssessment obj)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd =
                    new SqlCommand("sp_LSSM_ClauseAssessment_Save", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AssessmentID", obj.AssessmentID);

                cmd.Parameters.AddWithValue("@ReportID", obj.ReportID);

                cmd.Parameters.AddWithValue("@ClauseID", obj.ClauseID);

                cmd.Parameters.AddWithValue("@Status", obj.Status);

                cmd.Parameters.AddWithValue("@ObjectiveEvidence", obj.Evidence);

                cmd.Parameters.AddWithValue("@Remarks", obj.Remarks);

                cmd.Parameters.AddWithValue("@CreatedBy", obj.CreatedBy);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }
        public DataSet LoadReport(int reportID)
        {
            DataSet ds = new DataSet();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_LSSM_AuditReport_Load", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ReportID", reportID);

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                da.Fill(ds);
            }

            return ds;
        }
        public string GenerateStage1Report(int reportID)
        {
            DataSet ds = LoadReport(reportID);

            LSSM_S1_ReportGenerator_class report = new LSSM_S1_ReportGenerator_class();

            return report.Generate(ds);
        }
        public DataTable GetApplications()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand("sp_LSSM_GetApplications", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    da.Fill(dt);
                }
            }

            return dt;
        }
        public DataTable GetApplicationDetails(int applicationID)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_LSSM_GetApplicationDetails", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ApplicationID", applicationID);

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                da.Fill(dt);
            }

            return dt;
        }
        public DataTable GetStage1Reports()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd =
                    new SqlCommand("sp_LSSM_GetStage1Reports", con);

                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                da.Fill(dt);
            }

            return dt;
        }
        public DataTable GetAuditors()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd =
                    new SqlCommand("sp_LSSM_GetAuditors", con);

                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                da.Fill(dt);
            }

            return dt;
        }
        public DataTable GetStage1Findings(int reportID)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd =
                    new SqlCommand("sp_LSSM_GetStage1Findings", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ReportID", reportID);

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                da.Fill(dt);
            }

            return dt;
        }

        public void Save(LSSM_S1_FindingVerification obj)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd =
                    new SqlCommand("sp_LSSM_SaveStage1Verification", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FindingID", obj.FindingID);

                cmd.Parameters.AddWithValue("@RootCause", obj.RootCause);

                cmd.Parameters.AddWithValue("@CorrectiveAction", obj.CorrectiveAction);

                cmd.Parameters.AddWithValue("@Evidence", obj.Evidence);

                cmd.Parameters.AddWithValue("@EvidenceFile", obj.EvidenceFile);

                cmd.Parameters.AddWithValue("@VerifiedBy", obj.VerifiedBy);

                cmd.Parameters.AddWithValue("@VerifiedDate", obj.VerifiedDate);

                cmd.Parameters.AddWithValue("@VerificationStatus",
                                            obj.VerificationStatus);

                cmd.Parameters.AddWithValue("@VerificationRemarks",
                                            obj.VerificationRemarks);

                cmd.Parameters.AddWithValue("@Stage2Eligible",
                                            obj.Stage2Eligible);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateOverallDecision(int reportID,
                                  string decision,
                                  string remarks,
                                  bool stage2Eligible)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd =
                    new SqlCommand("sp_LSSM_UpdateStage1Decision", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ReportID", reportID);

                cmd.Parameters.AddWithValue("@Decision", decision);

                cmd.Parameters.AddWithValue("@Remarks", remarks);

                cmd.Parameters.AddWithValue("@Stage2Eligible",
                                            stage2Eligible);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }
        public string GenerateVerificationReport(int reportID)
        {
            DataSet ds = LoadVerificationReport(reportID);

            LSSM_S1_VerificationReportGenerator gen =
                new LSSM_S1_VerificationReportGenerator();

            return gen.Generate(ds);
        }
        public DataSet LoadVerificationReport(int reportID)
        {
            DataSet ds = new DataSet();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd =
                    new SqlCommand("sp_LSSM_LoadVerificationReport", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ReportID", reportID);

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                da.Fill(ds);
            }

            return ds;
        }
    }
}