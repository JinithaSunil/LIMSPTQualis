using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using LIMS.Models;

namespace LIMS.DAL
{
    public class LSSM_AuditAssignmentDAL
    {
        private readonly string cs =
            ConfigurationManager.ConnectionStrings["CM"].ConnectionString;

        // ---------- helpers ----------
        private static object DbVal(object v)
        {
            return v ?? DBNull.Value;
        }

        private static object IdOrNull(int id)
        {
            return id > 0 ? (object)id : DBNull.Value;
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

        // ---------- lookups ----------
        public DataTable GetStage1Reports()
        {
            return Fill("sp_LSSM_S2_GetStage1Reports");
        }

        public DataTable GetStage1ReportDetails(int reportID)
        {
            return Fill("sp_LSSM_S2_GetStage1ReportDetails",
                c => c.Parameters.AddWithValue("@ReportID", reportID));
        }

        public DataTable GetAuditors()
        {
            return Fill("sp_LSSM_GetAuditors");
        }

        public string GenerateAssignmentNo(DateTime assignmentDate)
        {
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_LSSM_Assignment_GenerateNo", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AssignmentDate", assignmentDate.Date);
                con.Open();
                return Convert.ToString(cmd.ExecuteScalar());
            }
        }

        // ---------- save header + members in ONE transaction ----------
        public int Save(LSSM_AuditAssignment_Class obj)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        int assignmentID;

                        using (SqlCommand cmd = new SqlCommand("sp_LSSM_Assignment_Save", con, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.AddWithValue("@AssignmentID", obj.AssignmentID);
                            cmd.Parameters.AddWithValue("@AssignmentNo", DbVal(obj.AssignmentNo));
                            cmd.Parameters.AddWithValue("@AuditStage", obj.AuditStage);
                            cmd.Parameters.AddWithValue("@ApplicationID", IdOrNull(obj.ApplicationID));
                            cmd.Parameters.AddWithValue("@Stage1ReportID", IdOrNull(obj.Stage1ReportID));
                            cmd.Parameters.AddWithValue("@AssignmentDate", obj.AssignmentDate.Date);
                            cmd.Parameters.AddWithValue("@AuditStartDate", obj.AuditStartDate.Date);
                            cmd.Parameters.AddWithValue("@AuditEndDate", obj.AuditEndDate.Date);
                            cmd.Parameters.AddWithValue("@AuditLocation", DbVal(obj.AuditLocation));
                            cmd.Parameters.AddWithValue("@CompanyName", DbVal(obj.CompanyName));
                            cmd.Parameters.AddWithValue("@CompanyAddress", DbVal(obj.CompanyAddress));
                            cmd.Parameters.AddWithValue("@Telephone", DbVal(obj.Telephone));
                            cmd.Parameters.AddWithValue("@ContactPerson", DbVal(obj.ContactPerson));
                            cmd.Parameters.AddWithValue("@CertificationScope", DbVal(obj.CertificationScope));
                            cmd.Parameters.AddWithValue("@StandardCode", DbVal(obj.StandardCode));
                            cmd.Parameters.AddWithValue("@CertificationType", DbVal(obj.CertificationType));
                            cmd.Parameters.AddWithValue("@TeamLeaderRemarks", DbVal(obj.Instructions));
                            cmd.Parameters.AddWithValue("@Status", DbVal(obj.Status));
                            cmd.Parameters.AddWithValue("@CreatedBy", obj.CreatedBy);

                            assignmentID = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // remove old members, then insert current list
                        using (SqlCommand cmd = new SqlCommand("sp_LSSM_Assignment_ClearMembers", con, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@AssignmentID", assignmentID);
                            cmd.ExecuteNonQuery();
                        }

                        int seq = 1;
                        foreach (LSSM_AuditAssignmentMember_Class m in obj.Members)
                        {
                            using (SqlCommand cmd = new SqlCommand("sp_LSSM_Assignment_SaveMember", con, tx))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@AssignmentID", assignmentID);
                                cmd.Parameters.AddWithValue("@AuditStage", obj.AuditStage);
                                cmd.Parameters.AddWithValue("@EmployeeID", m.EmployeeID);
                                cmd.Parameters.AddWithValue("@TeamRole", m.Role);
                                cmd.Parameters.AddWithValue("@SequenceNo", seq++);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                        return assignmentID;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        // ---------- letter ----------
        /// <summary>Table[0] = header, Table[1] = members</summary>
        public DataSet LoadAssignment(int assignmentID)
        {
            DataSet ds = new DataSet();
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_LSSM_Assignment_Load", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AssignmentID", assignmentID);
                new SqlDataAdapter(cmd).Fill(ds);
            }
            return ds;
        }

        public void UpdateLetterFile(int assignmentID, string letterFile, string pdfFile)
        {
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_LSSM_Assignment_UpdateLetterFile", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AssignmentID", assignmentID);
                cmd.Parameters.AddWithValue("@LetterFile", DbVal(letterFile));
                cmd.Parameters.AddWithValue("@PdfFile", DbVal(pdfFile));
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public string GenerateAssignmentLetter(int assignmentID)
        {
            DataSet ds = LoadAssignment(assignmentID);

            // Your existing generator. It should now read the letter data from
            // ds.Tables[0] (header) and ds.Tables[1] (members).
            LSSM_S2_AuditAssignmentGenerator gen = new LSSM_S2_AuditAssignmentGenerator();
            string file = gen.Generate(ds);

            UpdateLetterFile(assignmentID, file, null);
            return file;
        }
        public DataTable ExecuteTable(string sp, params SqlParameter[] parameters)
        {
            return Fill(sp, c => c.Parameters.AddRange(parameters));
        }
        public DataTable GetApplication(int applicationId)
        {
            return Fill("usp_LSSM_GetApplicationById",
                c => c.Parameters.AddWithValue("@ApplicationID", applicationId));
        }

        public DataTable GetCustomerByEnquiry(int enquiryId)
        {
            return Fill("usp_LSSM_GetCustomerByEnquiry",
                c => c.Parameters.AddWithValue("@InquiryId", enquiryId));
        }

        public DataTable GetAssignmentIdByApplication(int applicationId, int stage)
        {
            return Fill("usp_LSSM_GetAssignmentIdByApplication", c =>
            {
                c.Parameters.AddWithValue("@ApplicationID", applicationId);
                c.Parameters.AddWithValue("@AuditStage", stage);
            });
        }
    }
}