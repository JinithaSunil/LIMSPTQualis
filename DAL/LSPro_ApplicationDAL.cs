using Dapper;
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
    public class LSPro_ApplicationDAL
    {
        public string GenerateApplicationNo(string ID)
        {
            string[] roman = { "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X", "XI", "XII" };
            DateTime today = DateTime.Today;

            int id;
            int.TryParse(ID, out id);

            return id.ToString("000") + "/LSPro-Qualis/" + roman[today.Month - 1] + "/" + today.Year;
        }
        public int SaveApplicationRequest(
       int requestID,
       string appCompany, string appAddress, string appPIC, string appPosition, string appTelephone, string appFax,
       string prodCompany, string prodAddress, string prodPIC, string prodTelephone, string prodEmail,
       string factCompany, string factAddress, string factPIC, string factTelephone, string factEmail,
       string productName, string productType, string brand, string sniNumber, string size,
       bool agreedTerms, string signPlace, DateTime? signDate, string signName, int userID, int inquiryID,
       int customerMasterID, string requestnumber, string statusId) // <-- Added customerMasterID here
        {
            SqlParameter[] param =
            {
        new SqlParameter("@RequestID", SqlDbType.Int) { Direction = ParameterDirection.InputOutput, Value = requestID },
        new SqlParameter("@AppCompanyName", (object)appCompany ?? DBNull.Value),
        new SqlParameter("@AppAddress", (object)appAddress ?? DBNull.Value),
        new SqlParameter("@AppPIC", (object)appPIC ?? DBNull.Value),
        new SqlParameter("@AppPosition", (object)appPosition ?? DBNull.Value),
        new SqlParameter("@AppTelephone", (object)appTelephone ?? DBNull.Value),
        new SqlParameter("@AppFax", (object)appFax ?? DBNull.Value),
        new SqlParameter("@ProdCompanyName", (object)prodCompany ?? DBNull.Value),
        new SqlParameter("@ProdAddress", (object)prodAddress ?? DBNull.Value),
        new SqlParameter("@ProdPIC", (object)prodPIC ?? DBNull.Value),
        new SqlParameter("@ProdTelephone", (object)prodTelephone ?? DBNull.Value),
        new SqlParameter("@ProdEmail", (object)prodEmail ?? DBNull.Value),
        new SqlParameter("@FactCompanyName", (object)factCompany ?? DBNull.Value),
        new SqlParameter("@FactAddress", (object)factAddress ?? DBNull.Value),
        new SqlParameter("@FactPIC", (object)factPIC ?? DBNull.Value),
        new SqlParameter("@FactTelephone", (object)factTelephone ?? DBNull.Value),
        new SqlParameter("@FactEmail", (object)factEmail ?? DBNull.Value),
        new SqlParameter("@ProductName", (object)productName ?? DBNull.Value),
        new SqlParameter("@ProductType", (object)productType ?? DBNull.Value),
        new SqlParameter("@Brand", (object)brand ?? DBNull.Value),
        new SqlParameter("@SNINumber", (object)sniNumber ?? DBNull.Value),
        new SqlParameter("@Size", (object)size ?? DBNull.Value),
        new SqlParameter("@RequestNumber", (object)requestnumber ?? DBNull.Value),
        new SqlParameter("@AgreedTerms", agreedTerms),
        new SqlParameter("@SignPlace", (object)signPlace ?? DBNull.Value),
        new SqlParameter("@SignDate", signDate.HasValue ? (object)signDate.Value : DBNull.Value),
        new SqlParameter("@SignName", (object)signName ?? DBNull.Value),
        new SqlParameter("@UserID", userID),
        new SqlParameter("@InquiryID", inquiryID == 0 ? (object)DBNull.Value : inquiryID),
        new SqlParameter("@CustomerMasterID", customerMasterID == 0 ? (object)DBNull.Value : customerMasterID), // <-- Added this line
        new SqlParameter("@RequestStatusId", (object)statusId ?? DBNull.Value)
    };

            DbHelper.ExecuteStoredProc("sp_LSPRO_SaveApplicationRequest", param);
            return Convert.ToInt32(param[0].Value);
        }



        public DataTable GetApplicationRequest(int requestID)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand("sp_LSPRO_GetApplicationRequest", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RequestID", requestID);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public void SaveRequestFiles(int requestID, string wordPath, string pdfPath, int userID,string RequestStatusId)
        {
            string sql = "UPDATE LSPRO_ApplicationRequest SET WordPath = '" + wordPath + "', PdfPath = '" + pdfPath +
                         "',RequestStatusId = '" + RequestStatusId + "', ModifiedBy = " + userID + ", ModifiedOn = GETDATE() WHERE RequestID = " + requestID;

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public int SaveLSProApplication(
           int applicationID,
           string applicationNo,
           int companyID,
           DateTime applicationDate,
           int applicationTypeID,
           int certificationSchemeID,
           int certificationStatusID,
           string contactPerson,
           string contactEmail,
           string contactPhone,
           string applicantAddress,
           string manufacturerName,
           string manufacturerAddress,
           string factoryName,
           string factoryAddress,
           string remarks,
           bool applicantDeclaration,
           int organizationID,
           int userID,
           string productsJSON)
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(
                "dbo.usp_LSPro_Application_Save", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@ApplicationID", SqlDbType.Int).Value = applicationID;

                cmd.Parameters.Add("@ApplicationNo", SqlDbType.VarChar, 30).Value =
                    string.IsNullOrWhiteSpace(applicationNo)
                        ? (object)DBNull.Value : applicationNo.Trim();

                cmd.Parameters.Add("@CompanyID", SqlDbType.Int).Value = companyID;
                cmd.Parameters.Add("@ApplicationDate", SqlDbType.Date).Value = applicationDate;
                cmd.Parameters.Add("@ApplicationTypeID", SqlDbType.Int).Value = applicationTypeID;
                cmd.Parameters.Add("@CertificationSchemeID", SqlDbType.Int).Value = certificationSchemeID;
                cmd.Parameters.Add("@CertificationStatusID", SqlDbType.Int).Value = certificationStatusID;

                cmd.Parameters.Add("@ContactPerson", SqlDbType.VarChar, 150).Value =
                    (object)contactPerson ?? DBNull.Value;

                cmd.Parameters.Add("@ContactEmail", SqlDbType.VarChar, 150).Value =
                    (object)contactEmail ?? DBNull.Value;

                cmd.Parameters.Add("@ContactPhone", SqlDbType.VarChar, 50).Value =
                    (object)contactPhone ?? DBNull.Value;

                cmd.Parameters.Add("@ApplicantAddress", SqlDbType.VarChar, 500).Value =
                    (object)applicantAddress ?? DBNull.Value;

                cmd.Parameters.Add("@ManufacturerName", SqlDbType.VarChar, 200).Value =
                    (object)manufacturerName ?? DBNull.Value;

                cmd.Parameters.Add("@ManufacturerAddress", SqlDbType.VarChar, 500).Value =
                    (object)manufacturerAddress ?? DBNull.Value;

                cmd.Parameters.Add("@FactoryName", SqlDbType.VarChar, 200).Value =
                    (object)factoryName ?? DBNull.Value;

                cmd.Parameters.Add("@FactoryAddress", SqlDbType.VarChar, 500).Value =
                    (object)factoryAddress ?? DBNull.Value;

                cmd.Parameters.Add("@Remarks", SqlDbType.VarChar, -1).Value =
                    (object)remarks ?? DBNull.Value;

                cmd.Parameters.Add("@ApplicantDeclaration", SqlDbType.Bit).Value =
                    applicantDeclaration;

                cmd.Parameters.Add("@OrganizationID", SqlDbType.Int).Value = organizationID;
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;

                cmd.Parameters.Add("@ProductsJSON", SqlDbType.NVarChar, -1).Value =
                    (object)productsJSON ?? DBNull.Value;

                con.Open();

                object result = cmd.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                    throw new Exception("Application save failed. No ApplicationID returned.");

                return Convert.ToInt32(result);
            }
        }

        public int SaveLSProApplicationVerification(
            int verificationID,
            int applicationID,
            DateTime? verificationDate,
            string verificationStatus,
            string verificationRemarks,
            string missingDocuments,
            int? verifiedBy,
            bool isFinalVerification,
            int organizationID,
            int userID)
        {
            int savedVerificationID = 0;

            string connectionString =
                ConfigurationManager.ConnectionStrings["CM"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(
                "dbo.usp_LSPro_ApplicationVerification_Save", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@VerificationID", SqlDbType.Int).Value =
                    verificationID;

                cmd.Parameters.Add("@ApplicationID", SqlDbType.Int).Value =
                    applicationID;

                cmd.Parameters.Add("@VerificationDate", SqlDbType.DateTime).Value =
                    (object)verificationDate ?? DBNull.Value;

                cmd.Parameters.Add("@VerificationStatus", SqlDbType.VarChar, 30).Value =
                    verificationStatus;

                cmd.Parameters.Add("@VerificationRemarks", SqlDbType.VarChar, -1).Value =
                    (object)verificationRemarks ?? DBNull.Value;

                cmd.Parameters.Add("@MissingDocuments", SqlDbType.VarChar, -1).Value =
                    (object)missingDocuments ?? DBNull.Value;

                cmd.Parameters.Add("@VerifiedBy", SqlDbType.Int).Value =
                    (object)verifiedBy ?? DBNull.Value;

                cmd.Parameters.Add("@IsFinalVerification", SqlDbType.Bit).Value =
                    isFinalVerification;

                cmd.Parameters.Add("@OrganizationID", SqlDbType.Int).Value =
                    organizationID;

                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value =
                    userID;

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        savedVerificationID =
                            Convert.ToInt32(dr["VerificationID"]);
                    }
                }
            }

            return savedVerificationID;
        }


        private DataTable GetData(string procName, params SqlParameter[] param)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(procName, con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddRange(param);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable GetDocuments()
        {
            return GetData("sp_LSPRO_GetDocuments");
        }

        public DataTable GetRequestDocuments(int requestID)
        {
            return GetData("sp_LSPRO_GetRequestDocuments", new SqlParameter("@RequestID", requestID));
        }

        public void SaveRequestDocument(int requestID, int documentID, string documentName, string documentFile, long fileSize, int userID)
        {
            SqlParameter[] param =
            {
        new SqlParameter("@RequestID", requestID),
        new SqlParameter("@DocumentID", documentID),
        new SqlParameter("@DocumentName", (object)documentName ?? DBNull.Value),
        new SqlParameter("@DocumentFile", (object)documentFile ?? DBNull.Value),
        new SqlParameter("@FileSize", fileSize),
        new SqlParameter("@UserID", userID)
    };

            DbHelper.ExecuteStoredProc("sp_LSPRO_SaveRequestDocument", param);
        }

        public void DeleteRequestDocument(int requestDocumentID)
        {
            SqlParameter[] param = { new SqlParameter("@RequestDocumentID", requestDocumentID) };
            DbHelper.ExecuteStoredProc("sp_LSPRO_DeleteRequestDocument", param);
        }

        public DataTable GetDocInfo(int requestID)
        {
            return GetData("sp_LSPRO_GetDocInfo", new SqlParameter("@RequestID", requestID));
        }

        //    public void SaveDocInfo(int requestID, string manufacturer, string representative, string sniStandards, string certScheme,
        //        string product1, string brand1, string owner1, string status1,
        //        string product2, string brand2, string owner2, string status2,
        //        string brandRep, string companyRep, int userID)
        //    {
        //        SqlParameter[] param =
        //        {
        //    new SqlParameter("@RequestID", requestID),
        //    new SqlParameter("@ManufacturerName", (object)manufacturer ?? DBNull.Value),
        //    new SqlParameter("@RepresentativeName", (object)representative ?? DBNull.Value),
        //    new SqlParameter("@SNIStandards", (object)sniStandards ?? DBNull.Value),
        //    new SqlParameter("@CertScheme", (object)certScheme ?? DBNull.Value),
        //    new SqlParameter("@Product1", (object)product1 ?? DBNull.Value),
        //    new SqlParameter("@Brand1", (object)brand1 ?? DBNull.Value),
        //    new SqlParameter("@BrandOwner1", (object)owner1 ?? DBNull.Value),
        //    new SqlParameter("@BrandOwnerStatus1", (object)status1 ?? DBNull.Value),
        //    new SqlParameter("@Product2", (object)product2 ?? DBNull.Value),
        //    new SqlParameter("@Brand2", (object)brand2 ?? DBNull.Value),
        //    new SqlParameter("@BrandOwner2", (object)owner2 ?? DBNull.Value),
        //    new SqlParameter("@BrandOwnerStatus2", (object)status2 ?? DBNull.Value),
        //    new SqlParameter("@BrandRepName", (object)brandRep ?? DBNull.Value),
        //    new SqlParameter("@CompanyRepName", (object)companyRep ?? DBNull.Value),
        //    new SqlParameter("@UserID", userID)
        //};

        //        DbHelper.ExecuteStoredProc("sp_LSPRO_SaveDocumentEvaluation", param);
        //    } 
        public void SaveDocInfo(int requestID, string manufacturer, string representative, string sniStandards, string certScheme,
        string products, string brands, string owners, string statuses,
        string brandRep, string companyRep, int userID)
        {
            SqlParameter[] param =
            {
        new SqlParameter("@RequestID", requestID),
        new SqlParameter("@ManufacturerName", (object)manufacturer ?? DBNull.Value),
        new SqlParameter("@RepresentativeName", (object)representative ?? DBNull.Value),
        new SqlParameter("@SNIStandards", (object)sniStandards ?? DBNull.Value),
        new SqlParameter("@CertScheme", (object)certScheme ?? DBNull.Value),
        new SqlParameter("@Products", (object)products ?? DBNull.Value),
        new SqlParameter("@Brands", (object)brands ?? DBNull.Value),
        new SqlParameter("@BrandOwners", (object)owners ?? DBNull.Value),
        new SqlParameter("@BrandOwnerStatuses", (object)statuses ?? DBNull.Value),
        new SqlParameter("@BrandRepName", (object)brandRep ?? DBNull.Value),
        new SqlParameter("@CompanyRepName", (object)companyRep ?? DBNull.Value),
        new SqlParameter("@UserID", userID)
    };

            DbHelper.ExecuteStoredProc("sp_LSPRO_SaveDocumentEvaluation", param);
        }
        public void SaveDocFiles(int requestID, string wordPath, string pdfPath, int userID)
        {
            SqlParameter[] param =
            {
        new SqlParameter("@RequestID", requestID),
        new SqlParameter("@WordPath", (object)wordPath ?? DBNull.Value),
        new SqlParameter("@PdfPath", (object)pdfPath ?? DBNull.Value),
        new SqlParameter("@UserID", userID)
    };

            DbHelper.ExecuteStoredProc("sp_LSPRO_SaveDocumentEvaluationFiles", param);
        }

        /**************************************Sample Verificaiton*******************************************************/
        public int SaveSample(int verificationID, string applicantName, string verifiedBy, int userID)
        {
            SqlParameter[] param =
            {
        new SqlParameter("@VerificationID", SqlDbType.Int) { Direction = ParameterDirection.InputOutput, Value = verificationID },
        new SqlParameter("@ApplicantName", (object)applicantName ?? DBNull.Value),
        new SqlParameter("@VerifiedBy", (object)verifiedBy ?? DBNull.Value),
        new SqlParameter("@UserID", userID)
    };

            DbHelper.ExecuteStoredProc("sp_LSPRO_Sample_Save", param);
            return Convert.ToInt32(param[0].Value);
        }

        public DataTable GetSample(int verificationID)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand("sp_LSPRO_Sample_Get", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@VerificationID", verificationID);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void SaveSampleFiles(int verificationID, string wordPath, string pdfPath, int userID)
        {
            SqlParameter[] param =
            {
        new SqlParameter("@VerificationID", verificationID),
        new SqlParameter("@WordPath", (object)wordPath ?? DBNull.Value),
        new SqlParameter("@PdfPath", (object)pdfPath ?? DBNull.Value),
        new SqlParameter("@UserID", userID)
    };

            DbHelper.ExecuteStoredProc("sp_LSPRO_Sample_SaveFiles", param);
        }
        public void UpdateRequestNumber(int requestID, string requestNumber)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand("UPDATE LSPRO_ApplicationRequest SET RequestNumber = @RequestNumber WHERE RequestID = @RequestID", con))
            {
                cmd.Parameters.AddWithValue("@RequestNumber", requestNumber);
                cmd.Parameters.AddWithValue("@RequestID", requestID);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateRequestStatus(int requestID, string statusId)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand("UPDATE LSPRO_ApplicationRequest SET RequestStatusId = @StatusId WHERE RequestID = @RequestID", con))
            {
                cmd.Parameters.AddWithValue("@StatusId", statusId);
                cmd.Parameters.AddWithValue("@RequestID", requestID);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void SavePanelLetter(int requestID, string letterNo, string attachment, DateTime? meetingDate, string meetingTime,
    string companyName, string brand, string companyAddress, string products, string standards,
    string member1, string member2, int userID)
        {
            SqlParameter[] param =
            {
        new SqlParameter("@RequestID", requestID),
        new SqlParameter("@LetterNo", (object)letterNo ?? DBNull.Value),
        new SqlParameter("@Attachment", (object)attachment ?? DBNull.Value),
        new SqlParameter("@MeetingDate", meetingDate.HasValue ? (object)meetingDate.Value : DBNull.Value),
        new SqlParameter("@MeetingTime", (object)meetingTime ?? DBNull.Value),
        new SqlParameter("@CompanyName", (object)companyName ?? DBNull.Value),
        new SqlParameter("@Brand", (object)brand ?? DBNull.Value),
        new SqlParameter("@CompanyAddress", (object)companyAddress ?? DBNull.Value),
        new SqlParameter("@Products", (object)products ?? DBNull.Value),
        new SqlParameter("@Standards", (object)standards ?? DBNull.Value),
        new SqlParameter("@Member1", (object)member1 ?? DBNull.Value),
        new SqlParameter("@Member2", (object)member2 ?? DBNull.Value),
        new SqlParameter("@UserID", userID)
    };

            DbHelper.ExecuteStoredProc("sp_LSPRO_SavePanelLetter", param);
        }

        public DataTable GetPanelLetter(int requestID)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand("sp_LSPRO_GetPanelLetter", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RequestID", requestID);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void SavePanelLetterFiles(int requestID, string wordPath, string pdfPath, int userID)
        {
            SqlParameter[] param =
            {
        new SqlParameter("@RequestID", requestID),
        new SqlParameter("@WordPath", (object)wordPath ?? DBNull.Value),
        new SqlParameter("@PdfPath", (object)pdfPath ?? DBNull.Value),
        new SqlParameter("@UserID", userID)
    };

            DbHelper.ExecuteStoredProc("sp_LSPRO_SavePanelLetterFiles", param);
        }
        public DataTable GetRoles()
        {
            return GetData("sp_LSPRO_GetRoles");
        }

        public DataTable GetEmployeesByRole(int roleID)
        {
            return GetData("sp_LSPRO_GetEmployeesByRole", new SqlParameter("@RoleID", roleID));
        }
        public void SaveLuminaire(int requestID, string applicantName, string typeSize, string standardRef, string testNo,
    string applicantAddress, DateTime? signDate, string engineerName,
    string activities, string results, string informations, int userID)
        {
            SqlParameter[] param =
            {
        new SqlParameter("@RequestID", requestID),
        new SqlParameter("@ApplicantName", (object)applicantName ?? DBNull.Value),
        new SqlParameter("@TypeSize", (object)typeSize ?? DBNull.Value),
        new SqlParameter("@StandardRef", (object)standardRef ?? DBNull.Value),
        new SqlParameter("@TestNo", (object)testNo ?? DBNull.Value),
        new SqlParameter("@ApplicantAddress", (object)applicantAddress ?? DBNull.Value),
        new SqlParameter("@SignDate", signDate.HasValue ? (object)signDate.Value : DBNull.Value),
        new SqlParameter("@EngineerName", (object)engineerName ?? DBNull.Value),
        new SqlParameter("@Activities", (object)activities ?? DBNull.Value),
        new SqlParameter("@Results", (object)results ?? DBNull.Value),
        new SqlParameter("@Informations", (object)informations ?? DBNull.Value),
        new SqlParameter("@UserID", userID)
    };

            DbHelper.ExecuteStoredProc("sp_LSPRO_SaveLuminaire", param);
        }

        public DataTable GetLuminaire(int requestID)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand("sp_LSPRO_GetLuminaire", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RequestID", requestID);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void SaveLuminaireFiles(int requestID, string wordPath, string pdfPath, int userID)
        {
            SqlParameter[] param =
            {
        new SqlParameter("@RequestID", requestID),
        new SqlParameter("@WordPath", (object)wordPath ?? DBNull.Value),
        new SqlParameter("@PdfPath", (object)pdfPath ?? DBNull.Value),
        new SqlParameter("@UserID", userID)
    };

            DbHelper.ExecuteStoredProc("sp_LSPRO_SaveLuminaireFiles", param);
        }

        public void SavePanelInvitation(int requestID, string letterNo, DateTime? letterDate, string attachment,
            string panelTeam, DateTime? meetingDate, string meetingTime, string place, string commodity,
            string applicant, int userID)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand("sp_LSPro_SavePanelInvitation", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RequestID", requestID);
                cmd.Parameters.AddWithValue("@LetterNo", letterNo);
                cmd.Parameters.AddWithValue("@LetterDate", (object)letterDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Attachment", attachment);
                cmd.Parameters.AddWithValue("@PanelTeam", panelTeam);
                cmd.Parameters.AddWithValue("@MeetingDate", (object)meetingDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MeetingTime", meetingTime);
                cmd.Parameters.AddWithValue("@Place", place);
                cmd.Parameters.AddWithValue("@Commodity", commodity);
                cmd.Parameters.AddWithValue("@Applicant", applicant);
                cmd.Parameters.AddWithValue("@UserID", userID);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetPanelInvitation(int requestID)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand("sp_LSPro_GetPanelInvitation", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RequestID", requestID);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public void SavePanelInvitationFiles(int requestID, string wordPath, string pdfPath, int userID)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand("sp_LSPro_SavePanelInvitationFiles", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RequestID", requestID);
                cmd.Parameters.AddWithValue("@WordPath", wordPath);
                cmd.Parameters.AddWithValue("@PdfPath", pdfPath);
                cmd.Parameters.AddWithValue("@UserID", userID);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void SaveMeetingAttendance(int requestID, string topic, DateTime? meetingDate, string meetingTime, string place, string names, string informations, int userID)
        {
            SqlParameter[] param = {
        new SqlParameter("@RequestID", requestID),
        new SqlParameter("@Topic", (object)topic ?? DBNull.Value),
        new SqlParameter("@MeetingDate", meetingDate.HasValue ? (object)meetingDate.Value : DBNull.Value),
        new SqlParameter("@MeetingTime", (object)meetingTime ?? DBNull.Value),
        new SqlParameter("@Place", (object)place ?? DBNull.Value),
        new SqlParameter("@Names", (object)names ?? DBNull.Value),
        new SqlParameter("@Informations", (object)informations ?? DBNull.Value),
        new SqlParameter("@UserID", userID)
    };
            DbHelper.ExecuteStoredProc("sp_LSPRO_SaveMeetingAttendance", param);
        }

        public DataTable GetMeetingAttendance(int requestID)
        {
            return GetData("sp_LSPRO_GetMeetingAttendance", new SqlParameter("@RequestID", requestID));
        }

        public void SaveMeetingAttendanceFiles(int requestID, string wordPath, string pdfPath, int userID)
        {
            SqlParameter[] param = {
        new SqlParameter("@RequestID", requestID),
        new SqlParameter("@WordPath", (object)wordPath ?? DBNull.Value),
        new SqlParameter("@PdfPath", (object)pdfPath ?? DBNull.Value),
        new SqlParameter("@UserID", userID)
    };
            DbHelper.ExecuteStoredProc("sp_LSPRO_SaveMeetingAttendanceFiles", param);
        }
        public void SavePanelTeamMinutes(int requestID, string minutesNo, string day, string date, string month, string year,
    string prodName, string prodTypes, string certStandards, DateTime? samplingDate, string samplingOfficer, string brand,
    string lab, string appName, string appAddress, string decStandardMet, string decSNINo, string decApplication,
    string decAppName, string decAddress, string decProdType, int userID)
        {
            SqlParameter[] param = {
        new SqlParameter("@RequestID", requestID),
        new SqlParameter("@MinutesNo", (object)minutesNo ?? DBNull.Value),
        new SqlParameter("@MeetingDay", (object)day ?? DBNull.Value),
        new SqlParameter("@MeetingDate", (object)date ?? DBNull.Value),
        new SqlParameter("@MeetingMonth", (object)month ?? DBNull.Value),
        new SqlParameter("@MeetingYear", (object)year ?? DBNull.Value),
        new SqlParameter("@ProductName", (object)prodName ?? DBNull.Value),
        new SqlParameter("@ProductTypes", (object)prodTypes ?? DBNull.Value),
        new SqlParameter("@CertifiedStandards", (object)certStandards ?? DBNull.Value),
        new SqlParameter("@SamplingDate", samplingDate.HasValue ? (object)samplingDate.Value : DBNull.Value),
        new SqlParameter("@SamplingOfficer", (object)samplingOfficer ?? DBNull.Value),
        new SqlParameter("@Brand", (object)brand ?? DBNull.Value),
        new SqlParameter("@TestingLaboratory", (object)lab ?? DBNull.Value),
        new SqlParameter("@ApplicantName", (object)appName ?? DBNull.Value),
        new SqlParameter("@ApplicantAddress", (object)appAddress ?? DBNull.Value),
        new SqlParameter("@DecisionStandardMet", (object)decStandardMet ?? DBNull.Value),
        new SqlParameter("@DecisionSNINo", (object)decSNINo ?? DBNull.Value),
        new SqlParameter("@DecisionApplication", (object)decApplication ?? DBNull.Value),
        new SqlParameter("@DecisionApplicantName", (object)decAppName ?? DBNull.Value),
        new SqlParameter("@DecisionAddress", (object)decAddress ?? DBNull.Value),
        new SqlParameter("@DecisionProductType", (object)decProdType ?? DBNull.Value),
        new SqlParameter("@UserID", userID)
    };
            DbHelper.ExecuteStoredProc("sp_LSPRO_SavePanelTeamMinutes", param);
        }

        public DataTable GetPanelTeamMinutes(int requestID)
        {
            return GetData("sp_LSPRO_GetPanelTeamMinutes", new SqlParameter("@RequestID", requestID));
        }

        public void SavePanelTeamMinutesFiles(int requestID, string wordPath, string pdfPath, int userID)
        {
            SqlParameter[] param = {
        new SqlParameter("@RequestID", requestID),
        new SqlParameter("@WordPath", (object)wordPath ?? DBNull.Value),
        new SqlParameter("@PdfPath", (object)pdfPath ?? DBNull.Value),
        new SqlParameter("@UserID", userID)
    };
            DbHelper.ExecuteStoredProc("sp_LSPRO_SavePanelTeamMinutesFiles", param);
        }        // 1. Save Evaluation Data
        public void SavePanelTeamEvaluation(int requestID, string companyName, string prodTypes, string standardSpec, string noLHU,
            DateTime? signDate, string evaluations, string yesValues, string noValues, string informations,
            string team1, string team2, string team3, int userID)
        {
            SqlParameter[] param = {
                new SqlParameter("@RequestID", requestID),
                new SqlParameter("@CompanyName", (object)companyName ?? DBNull.Value),
                new SqlParameter("@ProductTypes", (object)prodTypes ?? DBNull.Value),
                new SqlParameter("@StandardSpec", (object)standardSpec ?? DBNull.Value),
                new SqlParameter("@NoLHU", (object)noLHU ?? DBNull.Value),
                new SqlParameter("@SignDate", signDate.HasValue ? (object)signDate.Value : DBNull.Value),
                new SqlParameter("@Evaluations", (object)evaluations ?? DBNull.Value),
                new SqlParameter("@YesValues", (object)yesValues ?? DBNull.Value),
                new SqlParameter("@NoValues", (object)noValues ?? DBNull.Value),
                new SqlParameter("@Informations", (object)informations ?? DBNull.Value),
                new SqlParameter("@TeamName1", (object)team1 ?? DBNull.Value),
                new SqlParameter("@TeamName2", (object)team2 ?? DBNull.Value),
                new SqlParameter("@TeamName3", (object)team3 ?? DBNull.Value),
                new SqlParameter("@UserID", userID)
            };
            DbHelper.ExecuteStoredProc("sp_LSPRO_SavePanelTeamEvaluation", param);
        }

        // 2. Get Evaluation Data
        public DataTable GetPanelTeamEvaluation(int requestID)
        {
            return GetData("sp_LSPRO_GetPanelTeamEvaluation", new SqlParameter("@RequestID", requestID));
        }

        // 3. Save File Paths
        public void SavePanelTeamEvaluationFiles(int requestID, string wordPath, string pdfPath, int userID)
        {
            SqlParameter[] param = {
                new SqlParameter("@RequestID", requestID),
                new SqlParameter("@WordPath", (object)wordPath ?? DBNull.Value),
                new SqlParameter("@PdfPath", (object)pdfPath ?? DBNull.Value),
                new SqlParameter("@UserID", userID)
            };
            DbHelper.ExecuteStoredProc("sp_LSPRO_SavePanelTeamEvaluationFiles", param);
        }
        public DataTable GetApplicationDataForPanelteamMinutes(int requestID)
        {
            return GetData("sp_LSPRO_GetDataForPanelteamMinutes", new SqlParameter("@RequestID", requestID));
        }
        public List<RoleNameData> AllRoleNameDisplay()
        {
            List<RoleNameData> items = new List<RoleNameData>();

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                string query = "SELECT * FROM Roles";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    /* cmd.Parameters.AddWithValue("@IsActive", 1); */
                    con.Open();
                    using (SqlDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            items.Add(new RoleNameData
                            {
                                RoleId = Convert.ToInt32(sdr["RoleID"]),
                                RoleName = sdr["RoleName"].ToString(),
                            });
                        }
                    }
                }
            }
            return items;
        }

        public List<EmployeeUserDetail_Class> GetEmployeeDetailsListShow(int? employeeDepartmentId, int? roleId)
        {
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                string query = @"SELECT e.ID, e.EmployeeID, e.EmployeeName, e.Email, ed.EmployeeDepartmentName, u.UserName, u.RoleID, r.RoleName, 
                                        e.DesignationID, d.DesignationName, dep.DepartmentID, dep.DepartmentName 
                                 FROM Employees e
                                 INNER JOIN Users u ON u.employeeID = e.ID
                                 INNER JOIN EmployeeDepartment ed ON ed.EmployeeDepartmentID = e.DepartmentID
                                 INNER JOIN Roles r ON r.RoleID = u.RoleID
                                 INNER JOIN designation d ON d.DesignationID = e.DesignationID
                                 INNER JOIN Department dep ON dep.DepartmentID = ed.DepartmentID
                                 WHERE (@RoleID IS NULL OR u.RoleID = @RoleID)
                                   AND (@EmployeeDepartmentID IS NULL OR ed.EmployeeDepartmentID = @EmployeeDepartmentID)";

                return con.Query<EmployeeUserDetail_Class>(query, new
                {
                    EmployeeDepartmentID = employeeDepartmentId,
                    RoleID = roleId
                }).ToList();
            }
        }

        public List<LsproApplicationRequest> GetApplicationNumberForDropdown()
        {
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                return con.Query<LsproApplicationRequest>("dbo.LSPro_GetApplicationData",
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }

        public List<AuditPlanMaster> GetApplicationNumberForAuditPlan()
        {
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                return con.Query<AuditPlanMaster>("dbo.LSPro_GetAuditPlanMasterData",
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }

        public List<LsproApplicationRequest> GetApplicationDataByRequestId(int requestId)
        {
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                return con.Query<LsproApplicationRequest>("dbo.LSPro_GetApplicationData",
                    new { RequestID = requestId },
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }

        public List<LsproApplicationRequest> GetApplicationDataByRequestIdNew(int requestId)
        {
            const string sql = @"SELECT * FROM LSPRO_ApplicationRequest WHERE RequestID = @RequestID ORDER BY RequestID";
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                return con.Query<LsproApplicationRequest>(sql, new { RequestID = requestId == 0 ? (int?)null : requestId }).ToList();
            }
        }

        public int UpsertAuditPlanMaster(AuditPlanMaster m)
        {
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                var p = new DynamicParameters();
                p.Add("@ApplicationId", m.ApplicationId);
                p.Add("@ApplicationNumber", m.ApplicationNumber);
                p.Add("@AuditType", m.AuditType);
                p.Add("@CompanyNameAndAddress", m.CompanyNameAndAddress);
                p.Add("@FactoryNameAndAddress", m.FactoryNameAndAddress);
                p.Add("@AuditStartDate", m.AuditStartDate);
                p.Add("@AuditEndDate", m.AuditEndDate);
                p.Add("@ObserverRegulator", m.ObserverRegulator);
                p.Add("@ReferenceStandard", m.ReferenceStandard);
                p.Add("@ProductName", m.ProductName);
                p.Add("@BrandName", m.BrandName);
                p.Add("@LeadAuditorName", m.LeadAuditorName);
                p.Add("@LeadAuditorId", m.LeadAuditorId);
                p.Add("@CreatedEmployeeId", m.CreatedEmployeeId);
                p.Add("@AuditPlanMasterStatusId", m.AuditPlanMasterStatusId);
                p.Add("@AuditPlanMasterId", dbType: DbType.Int32, direction: ParameterDirection.InputOutput, value: m.AuditPlanMasterId);

                con.Execute("usp_LSPRO_AuditPlanMaster_Upsert", p, commandType: CommandType.StoredProcedure);
                return p.Get<int>("@AuditPlanMasterId");
            }
        }

        public int GetAuditPlanMasterIdByApplication(int applicationId)
        {
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                return con.QuerySingleOrDefault<int?>(
                    "SELECT AuditPlanMasterId FROM LSPRO_AuditPlanMaster WHERE ApplicationId = @appId",
                    new { appId = applicationId }) ?? 0;
            }
        }

        public int InsertAuditorTeamMember(AuditorTeamMember m)
        {
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                var p = new DynamicParameters();
                p.Add("@AuditPlanMasterId", m.AuditPlanMasterId);
                p.Add("@AuditorTeamStatusId", m.AuditorTeamStatusId);
                p.Add("@AuditorTeamApplicationId", m.AuditorTeamApplicationId);
                p.Add("@AuditorTeamApplicationNumber", m.AuditorTeamApplicationNumber);
                p.Add("@AuditorTeamEmaployeeId", m.AuditorTeamEmaployeeId);
                p.Add("@AuditorTeamEmaployeeName", m.AuditorTeamEmaployeeName);
                p.Add("@AuditorTeamEmaployeeRoleId", m.AuditorTeamEmaployeeRoleId);
                p.Add("@IsLeadAuditor", m.IsLeadAuditor);
                p.Add("@NewId", dbType: DbType.Int32, direction: ParameterDirection.Output);

                con.Execute("usp_LSPRO_AuditorTeamMaster_Insert", p, commandType: CommandType.StoredProcedure);
                return p.Get<int>("@NewId");
            }
        }

        public List<AuditorTeamMember> GetAuditorTeam(int planMasterId)
        {
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                return con.Query<AuditorTeamMember>(
                    @"SELECT * FROM LSPRO_AuditorTeamMaster a
                      INNER JOIN Roles r ON r.RoleID = a.AuditorTeamEmaployeeRoleId 
                      INNER JOIN Employees e ON e.EmployeeID = A.AuditorTeamEmaployeeId
                      WHERE AuditPlanMasterId = @id 
                      ORDER BY AuditorTeamMasterId",
                    new { id = planMasterId }).ToList();
            }
        }

        public void DeleteAuditorTeamMember(int auditorTeamMasterId)
        {
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                con.Execute("usp_LSPRO_AuditorTeamMaster_Delete", new { AuditorTeamMasterId = auditorTeamMasterId }, commandType: CommandType.StoredProcedure);
            }
        }

        public int InsertAuditSchedule(AuditScheduleRow r)
        {
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                var p = new DynamicParameters();
                p.Add("@AuditPlanMasterId", r.AuditPlanMasterId);
                p.Add("@AuditScheduleStatusId", r.AuditScheduleStatusId);
                p.Add("@AuditScheduleDayNumber", r.AuditScheduleDayNumber);
                p.Add("@AuditScheduleDate", r.AuditScheduleDate);
                p.Add("@AuditScheduleTime", r.AuditScheduleTime);
                p.Add("@AuditScheduleAuditorName", r.AuditScheduleAuditorName);
                p.Add("@AuditScheduleAuditorDepartment", r.AuditScheduleAuditorDepartment);
                p.Add("@AuditScheduleClausalstandard", r.AuditScheduleClausalstandard);
                p.Add("@NewId", dbType: DbType.Int32, direction: ParameterDirection.Output);

                con.Execute("usp_AuditScheduleMaster_Insert", p, commandType: CommandType.StoredProcedure);
                return p.Get<int>("@NewId");
            }
        }

        public void UpdateAuditSchedule(AuditScheduleRow r)
        {
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                var p = new DynamicParameters();
                p.Add("@AuditScheduleMasterId", r.AuditScheduleMasterId);
                p.Add("@AuditScheduleDayNumber", r.AuditScheduleDayNumber);
                p.Add("@AuditScheduleDate", r.AuditScheduleDate);
                p.Add("@AuditScheduleTime", r.AuditScheduleTime);
                p.Add("@AuditScheduleAuditorName", r.AuditScheduleAuditorName);
                p.Add("@AuditScheduleAuditorDepartment", r.AuditScheduleAuditorDepartment);
                p.Add("@AuditScheduleClausalstandard", r.AuditScheduleClausalstandard);

                con.Execute("usp_AuditScheduleMaster_Update", p, commandType: CommandType.StoredProcedure);
            }
        }

        public List<AuditScheduleRow> GetAuditSchedule(int planMasterId)
        {
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                return con.Query<AuditScheduleRow>(
                    "SELECT * FROM AuditScheduleMaster WHERE AuditPlanMasterId = @id ORDER BY AuditScheduleDayNumber, AuditScheduleMasterId",
                    new { id = planMasterId }).ToList();
            }
        }

        public void DeleteAuditSchedule(int auditScheduleMasterId)
        {
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                con.Execute("usp_AuditScheduleMaster_Delete", new { AuditScheduleMasterId = auditScheduleMasterId }, commandType: CommandType.StoredProcedure);
            }
        }

        public AuditPlanMaster GetAuditPlanMasterById(int auditPlanMasterId)
        {
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                return con.QuerySingleOrDefault<AuditPlanMaster>("SELECT * FROM LSPRO_AuditPlanMaster WHERE AuditPlanMasterId = @id",
                    new { id = auditPlanMasterId });
            }
        }

        public bool UpdateLSProApplicationStatus(int applicationID, int statusID)
        {
            string sql = @"UPDATE LSPRO_ApplicationRequest SET RequestStatusId = @RequestStatusId WHERE RequestID = @RequestID";

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@RequestID", applicationID);
                cmd.Parameters.AddWithValue("@RequestStatusId", statusID);

                con.Open();
                int rowsAffected = cmd.ExecuteNonQuery();

                return rowsAffected > 0;
            }
        }

        public List<LSPro_NonConformityReport_Model> GetNonConformityReportByAppId(int appId)
        {
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                string sql = "SELECT * FROM LSPRO_NonConformity_Report WHERE ApplicationId = @ApplicationId ORDER BY [No]";
                return con.Query<LSPro_NonConformityReport_Model>(sql, new { ApplicationId = appId }).ToList();
            }
        }

        public void SaveNonConformityReport(int appId, List<LSPro_NonConformityReport_Model> items, int employeeId)
        {
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                con.Open();
                using (var trans = con.BeginTransaction())
                {
                    try
                    {
                        // Delete previous data for this application
                        con.Execute("DELETE FROM LSPRO_NonConformity_Report WHERE ApplicationId = @ApplicationId",
                            new { ApplicationId = appId }, trans);

                        // Insert new rows
                        string insertSql = @"INSERT INTO LSPRO_NonConformity_Report 
                                              (ApplicationId, [No], Clause, Nonconformance, Category, CauseAnalysis, Correction, 
                                               CorrectiveAction, VerificationDate, Checked, CreatedBy)
                                             VALUES 
                                              (@ApplicationId, @No, @Clause, @Nonconformance, @Category, @CauseAnalysis, @Correction,
                                               @CorrectiveAction, @VerificationDate, @Checked, @CreatedBy)";

                        foreach (var item in items)
                        {
                            con.Execute(insertSql, new
                            {
                                ApplicationId = appId,
                                No = item.No,
                                Clause = item.Clause,
                                Nonconformance = item.Nonconformance,
                                Category = item.Category,
                                CauseAnalysis = item.CauseAnalysis,
                                Correction = item.Correction,
                                CorrectiveAction = item.CorrectiveAction,
                                VerificationDate = item.VerificationDate,
                                Checked = item.Checked,
                                CreatedBy = employeeId
                            }, trans);
                        }

                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        public LSPro_AttendanceHeader_Model GetHeaderByAppId(int appId)
        {
            LSPro_AttendanceHeader_Model header = null;
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                string query = "SELECT TOP 1 * FROM LSPro_AttendanceHeader WHERE ApplicationId = @AppId";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@AppId", appId);
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            header = new LSPro_AttendanceHeader_Model
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                ApplicationId = Convert.ToInt32(reader["ApplicationId"]),
                                Topic = reader["Topic"].ToString(),
                                AuditDate = reader["AuditDate"].ToString(),
                                OpeningMeeting = reader["OpeningMeeting"].ToString(),
                                ClosingMeeting = reader["ClosingMeeting"].ToString(),
                                Location = reader["Location"].ToString()
                            };
                        }
                    }
                }
            }
            return header;
        }

        public void SaveHeader(LSPro_AttendanceHeader_Model header)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                // Check if exists
                string checkQuery = "SELECT COUNT(1) FROM LSPro_AttendanceHeader WHERE ApplicationId = @AppId";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                {
                    checkCmd.Parameters.AddWithValue("@AppId", header.ApplicationId);
                    con.Open();
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                    con.Close();

                    if (count > 0)
                    {
                        // UPDATE
                        string updateQuery = @"UPDATE LSPro_AttendanceHeader 
                                               SET Topic = @Topic, AuditDate = @AuditDate, OpeningMeeting = @OpeningMeeting, 
                                                   ClosingMeeting = @ClosingMeeting, Location = @Location 
                                               WHERE ApplicationId = @AppId";
                        using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@AppId", header.ApplicationId);
                            cmd.Parameters.AddWithValue("@Topic", header.Topic ?? "");
                            cmd.Parameters.AddWithValue("@AuditDate", header.AuditDate ?? "");
                            cmd.Parameters.AddWithValue("@OpeningMeeting", header.OpeningMeeting ?? "");
                            cmd.Parameters.AddWithValue("@ClosingMeeting", header.ClosingMeeting ?? "");
                            cmd.Parameters.AddWithValue("@Location", header.Location ?? "");
                            con.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        // INSERT
                        string insertQuery = @"INSERT INTO LSPro_AttendanceHeader (ApplicationId, Topic, AuditDate, OpeningMeeting, ClosingMeeting, Location, CreatedBy) 
                                               VALUES (@AppId, @Topic, @AuditDate, @OpeningMeeting, @ClosingMeeting, @Location, @CreatedBy)";
                        using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@AppId", header.ApplicationId);
                            cmd.Parameters.AddWithValue("@Topic", header.Topic ?? "");
                            cmd.Parameters.AddWithValue("@AuditDate", header.AuditDate ?? "");
                            cmd.Parameters.AddWithValue("@OpeningMeeting", header.OpeningMeeting ?? "");
                            cmd.Parameters.AddWithValue("@ClosingMeeting", header.ClosingMeeting ?? "");
                            cmd.Parameters.AddWithValue("@Location", header.Location ?? "");
                            cmd.Parameters.AddWithValue("@CreatedBy", header.CreatedBy);
                            con.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        public List<LSPro_AttendanceDetail_Model> GetDetailsByAppId(int appId)
        {
            List<LSPro_AttendanceDetail_Model> list = new List<LSPro_AttendanceDetail_Model>();
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                string query = "SELECT * FROM LSPro_AttendanceDetail WHERE ApplicationId = @AppId ORDER BY No ASC";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@AppId", appId);
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new LSPro_AttendanceDetail_Model
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                ApplicationId = Convert.ToInt32(reader["ApplicationId"]),
                                No = Convert.ToInt32(reader["No"]),
                                Name = reader["Name"].ToString(),
                                Department = reader["Department"].ToString(),
                                SigOpen = reader["SigOpen"].ToString(),
                                SigClose = reader["SigClose"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        public void SaveDetails(int appId, List<LSPro_AttendanceDetail_Model> details)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                con.Open();
                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        // 1. Delete existing rows for this ApplicationId
                        string deleteQuery = "DELETE FROM LSPro_AttendanceDetail WHERE ApplicationId = @AppId";
                        using (SqlCommand delCmd = new SqlCommand(deleteQuery, con, transaction))
                        {
                            delCmd.Parameters.AddWithValue("@AppId", appId);
                            delCmd.ExecuteNonQuery();
                        }

                        // 2. Insert the new list
                        if (details != null && details.Count > 0)
                        {
                            string insertQuery = @"INSERT INTO LSPro_AttendanceDetail (ApplicationId, No, Name, Department, SigOpen, SigClose) 
                                                   VALUES (@AppId, @No, @Name, @Dept, @SigOpen, @SigClose)";

                            foreach (var item in details)
                            {
                                using (SqlCommand insCmd = new SqlCommand(insertQuery, con, transaction))
                                {
                                    insCmd.Parameters.AddWithValue("@AppId", appId);
                                    insCmd.Parameters.AddWithValue("@No", item.No);
                                    insCmd.Parameters.AddWithValue("@Name", item.Name ?? "");
                                    insCmd.Parameters.AddWithValue("@Dept", item.Department ?? "");
                                    insCmd.Parameters.AddWithValue("@SigOpen", item.SigOpen ?? "");
                                    insCmd.Parameters.AddWithValue("@SigClose", item.SigClose ?? "");
                                    insCmd.ExecuteNonQuery();
                                }
                            }
                        }
                        transaction.Commit();
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // Fetch and map data from the two tables //
        public LSPro_SummaryReport_Model GetReportDataByAppId(int appId)
        {
            LSPro_SummaryReport_Model model = new LSPro_SummaryReport_Model();
            model.ApplicationId = appId;

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                con.Open();

                // 1. Fetch AuditPlanMaster Data
                string planQuery = @"SELECT TOP 1 AuditPlanMasterId, AuditType, CompanyNameAndAddress, FactoryNameAndAddress, AuditStartDate, AuditEndDate, ReferenceStandard, ProductName, BrandName 
                                      FROM LSPRO_AuditPlanMaster 
                                      WHERE ApplicationId = @AppId ORDER BY AuditPlanMasterId DESC";

                int planId = 0;
                using (SqlCommand cmd = new SqlCommand(planQuery, con))
                {
                    cmd.Parameters.AddWithValue("@AppId", appId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            planId = Convert.ToInt32(reader["AuditPlanMasterId"]);

                            // Map Audit Purpose (Default or from AuditType)
                            model.AuditPurpose = reader["AuditType"] != DBNull.Value ? reader["AuditType"].ToString() : "Certification, Verification of Initial/Surveillance of Indonesian Standard (SNI) Audit";

                            // Company Name (Taking the first line of CompanyNameAndAddress)
                            string compAddress = reader["CompanyNameAndAddress"]?.ToString() ?? "";
                            model.Company = compAddress.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None)[0].Trim();

                            model.FactoryAddress = reader["FactoryNameAndAddress"]?.ToString() ?? "";

                            // Date Mapping
                            DateTime? start = reader["AuditStartDate"] as DateTime?;
                            DateTime? end = reader["AuditEndDate"] as DateTime?;
                            if (start.HasValue && end.HasValue && start != end)
                                model.AuditDate = $"{start.Value:dd MMMM yyyy} - {end.Value:dd MMMM yyyy}";
                            else if (start.HasValue)
                                model.AuditDate = $"{start.Value:dd MMMM yyyy}";

                            model.GuidanceStandard = reader["ReferenceStandard"]?.ToString() ?? "";
                            model.ProductName = reader["ProductName"]?.ToString() ?? "";
                            model.Brand = reader["BrandName"]?.ToString() ?? "";
                        }
                    }
                }

                // 2. Fetch Auditor Team
                if (planId > 0)
                {
                    string teamQuery = "SELECT AuditorTeamEmaployeeName FROM LSPRO_AuditorTeamMaster WHERE AuditPlanMasterId = @PlanId";
                    List<string> teamNames = new List<string>();
                    using (SqlCommand cmd = new SqlCommand(teamQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@PlanId", planId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                teamNames.Add(reader["AuditorTeamEmaployeeName"]?.ToString().Trim());
                            }
                        }
                    }
                    model.AuditTeam = string.Join(", ", teamNames.Where(x => !string.IsNullOrEmpty(x)).Distinct());
                }

                // 3. Check if Summary Report exists in DB (Assuming you create a table for it)
                string summaryQuery = "SELECT TOP 1 * FROM LSPro_SummaryReport WHERE ApplicationId = @AppId";
                using (SqlCommand cmd = new SqlCommand(summaryQuery, con))
                {
                    cmd.Parameters.AddWithValue("@AppId", appId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            model.Id = Convert.ToInt32(reader["Id"]);
                            model.MajorCount = reader["MajorCount"] != DBNull.Value ? Convert.ToInt32(reader["MajorCount"]) : 0;
                            model.MinorCount = reader["MinorCount"] != DBNull.Value ? Convert.ToInt32(reader["MinorCount"]) : 0;
                            model.ObsCount = reader["ObsCount"] != DBNull.Value ? Convert.ToInt32(reader["ObsCount"]) : 0;
                            model.MinorDetails = reader["MinorDetails"]?.ToString();
                            model.ObservationDetails = reader["ObservationDetails"]?.ToString();
                            model.PositiveFinding = reader["PositiveFinding"]?.ToString();
                            model.Conclusion = reader["Conclusion"]?.ToString();
                            model.ReportBy = reader["ReportBy"]?.ToString();
                            model.Confirm = reader["Confirm"]?.ToString();
                            model.LeadAuditor = reader["LeadAuditor"]?.ToString();
                        }
                    }
                }
            }
            return model;
        }

        public void SaveReport(LSPro_SummaryReport_Model model)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                con.Open();

                // Check if exists
                string checkQuery = "SELECT COUNT(1) FROM LSPro_SummaryReport WHERE ApplicationId = @AppId";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                {
                    checkCmd.Parameters.AddWithValue("@AppId", model.ApplicationId);
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (count > 0)
                    {
                        // UPDATE
                        string updateQuery = @"
                            UPDATE LSPro_SummaryReport SET 
                                MajorCount = @MajorCount, MinorCount = @MinorCount, ObsCount = @ObsCount,
                                MinorDetails = @MinorDetails, ObservationDetails = @ObservationDetails,
                                PositiveFinding = @PositiveFinding, Conclusion = @Conclusion,
                                ReportBy = @ReportBy, Confirm = @Confirm, LeadAuditor = @LeadAuditor
                            WHERE ApplicationId = @AppId";
                        using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                        {
                            AddParameters(cmd, model);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        // INSERT
                        string insertQuery = @"
                            INSERT INTO LSPro_SummaryReport (
                                ApplicationId, MajorCount, MinorCount, ObsCount, MinorDetails, ObservationDetails, 
                                PositiveFinding, Conclusion, ReportBy, Confirm, LeadAuditor, CreatedBy
                            ) VALUES (
                                @AppId, @MajorCount, @MinorCount, @ObsCount, @MinorDetails, @ObservationDetails, 
                                @PositiveFinding, @Conclusion, @ReportBy, @Confirm, @LeadAuditor, @CreatedBy
                            )";
                        using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                        {
                            AddParameters(cmd, model);
                            cmd.Parameters.AddWithValue("@CreatedBy", model.CreatedBy);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        private void AddParameters(SqlCommand cmd, LSPro_SummaryReport_Model model)
        {
            cmd.Parameters.AddWithValue("@AppId", model.ApplicationId);
            cmd.Parameters.AddWithValue("@MajorCount", model.MajorCount);
            cmd.Parameters.AddWithValue("@MinorCount", model.MinorCount);
            cmd.Parameters.AddWithValue("@ObsCount", model.ObsCount);
            cmd.Parameters.AddWithValue("@MinorDetails", model.MinorDetails ?? "");
            cmd.Parameters.AddWithValue("@ObservationDetails", model.ObservationDetails ?? "");
            cmd.Parameters.AddWithValue("@PositiveFinding", model.PositiveFinding ?? "");
            cmd.Parameters.AddWithValue("@Conclusion", model.Conclusion ?? "");
            cmd.Parameters.AddWithValue("@ReportBy", model.ReportBy ?? "");
            cmd.Parameters.AddWithValue("@Confirm", model.Confirm ?? "");
            cmd.Parameters.AddWithValue("@LeadAuditor", model.LeadAuditor ?? "");
        }

        public LSPro_SamplingPlanHeader_Model GetHeader(int appId)
        {
            LSPro_SamplingPlanHeader_Model header = null;
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                string query = "SELECT * FROM LSPro_SamplingPlanHeader WHERE ApplicationId = @AppId";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@AppId", appId);
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            header = new LSPro_SamplingPlanHeader_Model
                            {
                                ApplicationId = appId,
                                ID_Ref = reader["ID_Ref"]?.ToString(),
                                CompanyName = reader["CompanyName"]?.ToString(),
                                OfficeAddress = reader["OfficeAddress"]?.ToString(),
                                FactoryAddress = reader["FactoryAddress"]?.ToString(),
                                RespCompanyName = reader["RespCompanyName"]?.ToString(),
                                RespCompanyAddress = reader["RespCompanyAddress"]?.ToString(),
                                AssignmentLetterNo = reader["AssignmentLetterNo"]?.ToString(),
                                SamplingReportNo = reader["SamplingReportNo"]?.ToString(),
                                LocSampling = reader["LocSampling"]?.ToString(),
                                LocSamplingOthers = reader["LocSamplingOthers"]?.ToString(),
                                CertProcess = reader["CertProcess"]?.ToString(),
                                CertProcessOthers = reader["CertProcessOthers"]?.ToString(),
                                CertSystem = reader["CertSystem"]?.ToString(),
                                CertSystemOthers = reader["CertSystemOthers"]?.ToString(),
                                Commodity = reader["Commodity"]?.ToString(),
                                StandardNumber = reader["StandardNumber"]?.ToString(),
                                SamplingMethod = reader["SamplingMethod"]?.ToString(),
                                SamplingDate = reader["SamplingDate"]?.ToString(),
                                SamplingLocations = reader["SamplingLocations"]?.ToString()
                            };
                        }
                    }
                }
            }
            return header;
        }

        public void SaveHeader(LSPro_SamplingPlanHeader_Model model)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                con.Open();
                string checkQuery = "SELECT COUNT(1) FROM LSPro_SamplingPlanHeader WHERE ApplicationId = @AppId";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                {
                    checkCmd.Parameters.AddWithValue("@AppId", model.ApplicationId);
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (count > 0)
                    {
                        string updateQuery = @"
                            UPDATE LSPro_SamplingPlanHeader SET 
                                ID_Ref = @ID_Ref, CompanyName = @CompanyName, OfficeAddress = @OfficeAddress, 
                                FactoryAddress = @FactoryAddress, RespCompanyName = @RespCompanyName, 
                                RespCompanyAddress = @RespCompanyAddress, AssignmentLetterNo = @AssignmentLetterNo, 
                                SamplingReportNo = @SamplingReportNo, LocSampling = @LocSampling, 
                                LocSamplingOthers = @LocSamplingOthers, CertProcess = @CertProcess, 
                                CertProcessOthers = @CertProcessOthers, CertSystem = @CertSystem, 
                                CertSystemOthers = @CertSystemOthers, Commodity = @Commodity, 
                                StandardNumber = @StandardNumber, SamplingMethod = @SamplingMethod, 
                                SamplingDate = @SamplingDate, SamplingLocations = @SamplingLocations
                            WHERE ApplicationId = @AppId";
                        using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                        {
                            AddHeaderParams(cmd, model);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        string insertQuery = @"
                            INSERT INTO LSPro_SamplingPlanHeader (
                                ApplicationId, ID_Ref, CompanyName, OfficeAddress, FactoryAddress, 
                                RespCompanyName, RespCompanyAddress, AssignmentLetterNo, SamplingReportNo, 
                                LocSampling, LocSamplingOthers, CertProcess, CertProcessOthers, 
                                CertSystem, CertSystemOthers, Commodity, StandardNumber, 
                                SamplingMethod, SamplingDate, SamplingLocations, CreatedBy
                            ) VALUES (
                                @AppId, @ID_Ref, @CompanyName, @OfficeAddress, @FactoryAddress, 
                                @RespCompanyName, @RespCompanyAddress, @AssignmentLetterNo, @SamplingReportNo, 
                                @LocSampling, @LocSamplingOthers, @CertProcess, @CertProcessOthers, 
                                @CertSystem, @CertSystemOthers, @Commodity, @StandardNumber, 
                                @SamplingMethod, @SamplingDate, @SamplingLocations, @CreatedBy
                            )";
                        using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                        {
                            AddHeaderParams(cmd, model);
                            cmd.Parameters.AddWithValue("@CreatedBy", model.CreatedBy);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        private void AddHeaderParams(SqlCommand cmd, LSPro_SamplingPlanHeader_Model m)
        {
            cmd.Parameters.AddWithValue("@AppId", m.ApplicationId);
            cmd.Parameters.AddWithValue("@ID_Ref", m.ID_Ref ?? "");
            cmd.Parameters.AddWithValue("@CompanyName", m.CompanyName ?? "");
            cmd.Parameters.AddWithValue("@OfficeAddress", m.OfficeAddress ?? "");
            cmd.Parameters.AddWithValue("@FactoryAddress", m.FactoryAddress ?? "");
            cmd.Parameters.AddWithValue("@RespCompanyName", m.RespCompanyName ?? "");
            cmd.Parameters.AddWithValue("@RespCompanyAddress", m.RespCompanyAddress ?? "");
            cmd.Parameters.AddWithValue("@AssignmentLetterNo", m.AssignmentLetterNo ?? "");
            cmd.Parameters.AddWithValue("@SamplingReportNo", m.SamplingReportNo ?? "");
            cmd.Parameters.AddWithValue("@LocSampling", m.LocSampling ?? "");
            cmd.Parameters.AddWithValue("@LocSamplingOthers", m.LocSamplingOthers ?? "");
            cmd.Parameters.AddWithValue("@CertProcess", m.CertProcess ?? "");
            cmd.Parameters.AddWithValue("@CertProcessOthers", m.CertProcessOthers ?? "");
            cmd.Parameters.AddWithValue("@CertSystem", m.CertSystem ?? "");
            cmd.Parameters.AddWithValue("@CertSystemOthers", m.CertSystemOthers ?? "");
            cmd.Parameters.AddWithValue("@Commodity", m.Commodity ?? "");
            cmd.Parameters.AddWithValue("@StandardNumber", m.StandardNumber ?? "");
            cmd.Parameters.AddWithValue("@SamplingMethod", m.SamplingMethod ?? "");
            cmd.Parameters.AddWithValue("@SamplingDate", m.SamplingDate ?? "");
            cmd.Parameters.AddWithValue("@SamplingLocations", m.SamplingLocations ?? "");
        }

        public List<LSPro_SamplingPlanDetail_Model> GetDetails(int appId)
        {
            List<LSPro_SamplingPlanDetail_Model> list = new List<LSPro_SamplingPlanDetail_Model>();
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                string query = "SELECT * FROM LSPro_SamplingPlanDetailScheme WHERE ApplicationId = @AppId ORDER BY No ASC";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@AppId", appId);
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new LSPro_SamplingPlanDetail_Model
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                ApplicationId = appId,
                                No = Convert.ToInt32(reader["No"]),
                                RepBrands = reader["RepBrands"]?.ToString(),
                                RepTypes = reader["RepTypes"]?.ToString(),
                                RepRemarks = reader["RepRemarks"]?.ToString(),
                                ProdBrands = reader["ProdBrands"]?.ToString(),
                                ProdTypes = reader["ProdTypes"]?.ToString(),
                                ProdRemarks = reader["ProdRemarks"]?.ToString(),
                                TotalSample = reader["TotalSample"]?.ToString(),
                                TestSample = reader["TestSample"]?.ToString(),
                                ArchiveSample = reader["ArchiveSample"]?.ToString(),
                                Remarks = reader["Remarks"]?.ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        public void SaveDetails(int appId, List<LSPro_SamplingPlanDetail_Model> details)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                con.Open();
                using (SqlTransaction trans = con.BeginTransaction())
                {
                    try
                    {
                        string delQuery = "DELETE FROM LSPro_SamplingPlanDetailScheme WHERE ApplicationId = @AppId";
                        using (SqlCommand cmd = new SqlCommand(delQuery, con, trans))
                        {
                            cmd.Parameters.AddWithValue("@AppId", appId);
                            cmd.ExecuteNonQuery();
                        }

                        if (details != null && details.Count > 0)
                        {
                            string insQuery = @"
                                INSERT INTO LSPro_SamplingPlanDetailScheme (
                                    ApplicationId, No, RepBrands, RepTypes, RepRemarks, 
                                    ProdBrands, ProdTypes, ProdRemarks, TotalSample, 
                                    TestSample, ArchiveSample, Remarks
                                ) VALUES (
                                    @AppId, @No, @RepBrands, @RepTypes, @RepRemarks, 
                                    @ProdBrands, @ProdTypes, @ProdRemarks, @TotalSample, 
                                    @TestSample, @ArchiveSample, @Remarks
                                )";

                            foreach (var item in details)
                            {
                                using (SqlCommand cmd = new SqlCommand(insQuery, con, trans))
                                {
                                    cmd.Parameters.AddWithValue("@AppId", appId);
                                    cmd.Parameters.AddWithValue("@No", item.No);
                                    cmd.Parameters.AddWithValue("@RepBrands", item.RepBrands ?? "");
                                    cmd.Parameters.AddWithValue("@RepTypes", item.RepTypes ?? "");
                                    cmd.Parameters.AddWithValue("@RepRemarks", item.RepRemarks ?? "");
                                    cmd.Parameters.AddWithValue("@ProdBrands", item.ProdBrands ?? "");
                                    cmd.Parameters.AddWithValue("@ProdTypes", item.ProdTypes ?? "");
                                    cmd.Parameters.AddWithValue("@ProdRemarks", item.ProdRemarks ?? "");
                                    cmd.Parameters.AddWithValue("@TotalSample", item.TotalSample ?? "");
                                    cmd.Parameters.AddWithValue("@TestSample", item.TestSample ?? "");
                                    cmd.Parameters.AddWithValue("@ArchiveSample", item.ArchiveSample ?? "");
                                    cmd.Parameters.AddWithValue("@Remarks", item.Remarks ?? "");
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }
                        trans.Commit();
                    }
                    catch (Exception)
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        public int Save(SamplingReportModel m)
        {
            if (m == null) throw new ArgumentNullException(nameof(m));
            if (m.ApplicationId <= 0) throw new ArgumentException("ApplicationId is required.");

            const string sql = @"MERGE dbo.LSPRO_SamplingReport AS tgt
                                 USING (SELECT @ApplicationId AS ApplicationId) AS src
                                   ON tgt.ApplicationId = src.ApplicationId
                                 WHEN MATCHED THEN
                                    UPDATE SET
                                        AuditPlanNumber                    = @AuditPlanNumber,
                                        ReportNumber                       = @ReportNumber,
                                        [Day]                              = @Day,
                                        [Date]                             = @Date,
                                        [Month]                            = @Month,
                                        [Year]                             = @Year,
                                        CertificationBody                  = @CertificationBody,
                                        CommodityStandardNumber            = @CommodityStandardNumber,
                                        StandardTitle                      = @StandardTitle,
                                        ProductTypes                       = @ProductTypes,
                                        ProductBrands                      = @ProductBrands,
                                        CompanyName                        = @CompanyName,
                                        CompanyAddress                     = @CompanyAddress,
                                        FactoryAddress                     = @FactoryAddress,
                                        LabelOrCodeNumber                  = @LabelOrCodeNumber,
                                        Amount                             = @Amount,
                                        RepresentingTheQuantity            = @RepresentingTheQuantity,
                                        ProductionDateOrCodeOrSerialNumber = @ProductionDateOrCodeOrSerialNumber,
                                        SamplingMethod                     = @SamplingMethod,
                                        NameOfSamplingLocation             = @NameOfSamplingLocation,
                                        AddressOfSamplingLocation          = @AddressOfSamplingLocation,
                                        Witness1                           = @Witness1,
                                        Witness2                           = @Witness2,
                                        SamplingOfficer                    = @SamplingOfficer,
                                        UpdatedBy                          = @UpdatedBy,
                                        UpdatedDate                        = @UpdatedDate
                                WHEN NOT MATCHED THEN
                                    INSERT
                                    (
                                        ApplicationId, AuditPlanNumber, ReportNumber, [Day], [Date], [Month], [Year],
                                        CertificationBody, CommodityStandardNumber, StandardTitle, ProductTypes, ProductBrands,
                                        CompanyName, CompanyAddress, FactoryAddress, LabelOrCodeNumber, Amount,
                                        RepresentingTheQuantity, ProductionDateOrCodeOrSerialNumber, SamplingMethod,
                                        NameOfSamplingLocation, AddressOfSamplingLocation, Witness1, Witness2, SamplingOfficer,
                                        UpdatedBy, UpdatedDate, CreatedBy, CreatedDate
                                    )
                                    VALUES
                                    (
                                        @ApplicationId, @AuditPlanNumber, @ReportNumber, @Day, @Date, @Month, @Year,
                                        @CertificationBody, @CommodityStandardNumber, @StandardTitle, @ProductTypes, @ProductBrands,
                                        @CompanyName, @CompanyAddress, @FactoryAddress, @LabelOrCodeNumber, @Amount,
                                        @RepresentingTheQuantity, @ProductionDateOrCodeOrSerialNumber, @SamplingMethod,
                                        @NameOfSamplingLocation, @AddressOfSamplingLocation, @Witness1, @Witness2, @SamplingOfficer,
                                        @UpdatedBy, @UpdatedDate, @UpdatedBy, @UpdatedDate
                                    )
                                OUTPUT inserted.SamplingReportId;";

            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@ApplicationId", SqlDbType.Int).Value = m.ApplicationId;
                cmd.Parameters.Add("@AuditPlanNumber", SqlDbType.NVarChar, 100).Value = (object)m.AuditPlanNumber ?? DBNull.Value;
                cmd.Parameters.Add("@ReportNumber", SqlDbType.NVarChar, 100).Value = (object)m.ReportNumber ?? DBNull.Value;
                cmd.Parameters.Add("@Day", SqlDbType.NVarChar, 20).Value = (object)m.Day ?? DBNull.Value;
                cmd.Parameters.Add("@Date", SqlDbType.Date).Value = m.Date.HasValue ? (object)m.Date.Value : DBNull.Value;
                cmd.Parameters.Add("@Month", SqlDbType.NVarChar, 20).Value = (object)m.Month ?? DBNull.Value;
                cmd.Parameters.Add("@Year", SqlDbType.NVarChar, 4).Value = (object)m.Year ?? DBNull.Value;
                cmd.Parameters.Add("@CertificationBody", SqlDbType.NVarChar, 200).Value = (object)m.CertificationBody ?? DBNull.Value;
                cmd.Parameters.Add("@CommodityStandardNumber", SqlDbType.NVarChar, 200).Value = (object)m.CommodityStandardNumber ?? DBNull.Value;
                cmd.Parameters.Add("@StandardTitle", SqlDbType.NVarChar, 500).Value = (object)m.StandardTitle ?? DBNull.Value;
                cmd.Parameters.Add("@ProductTypes", SqlDbType.NVarChar, 500).Value = (object)m.ProductTypes ?? DBNull.Value;
                cmd.Parameters.Add("@ProductBrands", SqlDbType.NVarChar, 300).Value = (object)m.ProductBrands ?? DBNull.Value;
                cmd.Parameters.Add("@CompanyName", SqlDbType.NVarChar, 300).Value = (object)m.CompanyName ?? DBNull.Value;
                cmd.Parameters.Add("@CompanyAddress", SqlDbType.NVarChar, 500).Value = (object)m.CompanyAddress ?? DBNull.Value;
                cmd.Parameters.Add("@FactoryAddress", SqlDbType.NVarChar, 500).Value = (object)m.FactoryAddress ?? DBNull.Value;
                cmd.Parameters.Add("@LabelOrCodeNumber", SqlDbType.NVarChar, 200).Value = (object)m.LabelOrCodeNumber ?? DBNull.Value;
                cmd.Parameters.Add("@Amount", SqlDbType.NVarChar, 100).Value = (object)m.Amount ?? DBNull.Value;
                cmd.Parameters.Add("@RepresentingTheQuantity", SqlDbType.NVarChar, 200).Value = (object)m.RepresentingTheQuantity ?? DBNull.Value;
                cmd.Parameters.Add("@ProductionDateOrCodeOrSerialNumber", SqlDbType.NVarChar, 200).Value = (object)m.ProductionDateOrCodeOrSerialNumber ?? DBNull.Value;
                cmd.Parameters.Add("@SamplingMethod", SqlDbType.NVarChar, 500).Value = (object)m.SamplingMethod ?? DBNull.Value;
                cmd.Parameters.Add("@NameOfSamplingLocation", SqlDbType.NVarChar, 300).Value = (object)m.NameOfSamplingLocation ?? DBNull.Value;
                cmd.Parameters.Add("@AddressOfSamplingLocation", SqlDbType.NVarChar, 500).Value = (object)m.AddressOfSamplingLocation ?? DBNull.Value;
                cmd.Parameters.Add("@Witness1", SqlDbType.NVarChar, 200).Value = (object)m.Witness1 ?? DBNull.Value;
                cmd.Parameters.Add("@Witness2", SqlDbType.NVarChar, 200).Value = (object)m.Witness2 ?? DBNull.Value;
                cmd.Parameters.Add("@SamplingOfficer", SqlDbType.NVarChar, 200).Value = (object)m.SamplingOfficer ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = m.UpdatedBy;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = m.UpdatedDate == default(DateTime) ? DateTime.Now : m.UpdatedDate;

                con.Open();
                object result = cmd.ExecuteScalar();
                int id = result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                m.SamplingReportId = id;
                return id;
            }
        }

        // ---------------------------------------------------------
        // GET BY ApplicationId (returns null if not saved yet)
        // ---------------------------------------------------------
        public SamplingReportModel GetByApplicationId(int applicationId)
        {
            const string sql = @"SELECT TOP 1 * FROM dbo.LSPRO_SamplingReport WHERE ApplicationId = @ApplicationId;";
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@ApplicationId", SqlDbType.Int).Value = applicationId;
                con.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) return null;
                    return Map(rd);
                }
            }
        }

        // ---------------------------------------------------------
        // GET BY SamplingReportId
        // ---------------------------------------------------------
        public SamplingReportModel GetById(int samplingReportId)
        {
            const string sql = @"SELECT TOP 1 * FROM dbo.LSPRO_SamplingReport WHERE SamplingReportId = @SamplingReportId;";
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@SamplingReportId", SqlDbType.Int).Value = samplingReportId;
                con.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) return null;
                    return Map(rd);
                }
            }
        }

        // ---------------------------------------------------------
        // Row mapper
        // ---------------------------------------------------------
        private static SamplingReportModel Map(SqlDataReader rd)
        {
            return new SamplingReportModel
            {
                SamplingReportId = GetInt(rd, "SamplingReportId"),
                ApplicationId = GetInt(rd, "ApplicationId"),
                AuditPlanNumber = GetString(rd, "AuditPlanNumber"),
                ReportNumber = GetString(rd, "ReportNumber"),
                Day = GetString(rd, "Day"),
                Date = GetNullableDate(rd, "Date"),
                Month = GetString(rd, "Month"),
                Year = GetString(rd, "Year"),
                CertificationBody = GetString(rd, "CertificationBody"),
                CommodityStandardNumber = GetString(rd, "CommodityStandardNumber"),
                StandardTitle = GetString(rd, "StandardTitle"),
                ProductTypes = GetString(rd, "ProductTypes"),
                ProductBrands = GetString(rd, "ProductBrands"),
                CompanyName = GetString(rd, "CompanyName"),
                CompanyAddress = GetString(rd, "CompanyAddress"),
                FactoryAddress = GetString(rd, "FactoryAddress"),
                LabelOrCodeNumber = GetString(rd, "LabelOrCodeNumber"),
                Amount = GetString(rd, "Amount"),
                RepresentingTheQuantity = GetString(rd, "RepresentingTheQuantity"),
                ProductionDateOrCodeOrSerialNumber = GetString(rd, "ProductionDateOrCodeOrSerialNumber"),
                SamplingMethod = GetString(rd, "SamplingMethod"),
                NameOfSamplingLocation = GetString(rd, "NameOfSamplingLocation"),
                AddressOfSamplingLocation = GetString(rd, "AddressOfSamplingLocation"),
                Witness1 = GetString(rd, "Witness1"),
                Witness2 = GetString(rd, "Witness2"),
                SamplingOfficer = GetString(rd, "SamplingOfficer"),
                UpdatedBy = GetInt(rd, "UpdatedBy"),
                UpdatedDate = GetDate(rd, "UpdatedDate")
            };
        }

        private static string GetString(SqlDataReader rd, string col)
        {
            int i = rd.GetOrdinal(col);
            return rd.IsDBNull(i) ? null : rd.GetString(i);
        }
        private static int GetInt(SqlDataReader rd, string col)
        {
            int i = rd.GetOrdinal(col);
            return rd.IsDBNull(i) ? 0 : rd.GetInt32(i);
        }
        private static DateTime GetDate(SqlDataReader rd, string col)
        {
            int i = rd.GetOrdinal(col);
            return rd.IsDBNull(i) ? DateTime.MinValue : rd.GetDateTime(i);
        }
        private static DateTime? GetNullableDate(SqlDataReader rd, string col)
        {
            int i = rd.GetOrdinal(col);
            return rd.IsDBNull(i) ? (DateTime?)null : rd.GetDateTime(i);
        }








        // ---------------------------------------------------------
        // SAVE (INSERT or UPDATE by ApplicationId)
        // ---------------------------------------------------------
        public int Save(LSPRO_CertificateModel m)
        {
            if (m == null) throw new ArgumentNullException(nameof(m));
            if (m.ApplicationId <= 0) throw new ArgumentException("ApplicationId is required.");

            const string sql = @"MERGE dbo.LSPRO_Certificate AS tgt
                                  USING (SELECT @ApplicationId AS ApplicationId) AS src
                                   ON tgt.ApplicationId = src.ApplicationId
                                  WHEN MATCHED THEN
                                    UPDATE SET
                                        AuditPlanNumber             = @AuditPlanNumber,
                                        CertificateNumber           = @CertificateNumber,
                                        DateOfIssuance              = @DateOfIssuance,
                                        DateOfExpiry                = @DateOfExpiry,
                                        CompanyOrClientName         = @CompanyOrClientName,
                                        OfficeAddress               = @OfficeAddress,
                                        FactoryAddress              = @FactoryAddress,
                                        Director                    = @Director,
                                        ProductName                 = @ProductName,
                                        ProductBrand                = @ProductBrand,
                                        AggrementOrMOUNO            = @AggrementOrMOUNO,
                                        MinisterOfIndustryNumber    = @MinisterOfIndustryNumber,
                                        ProductCable                = @ProductCable,
                                        StandardName                = @StandardName,
                                        ProductDescription          = @ProductDescription,
                                        ElectronicallySignedBy      = @ElectronicallySignedBy,
                                        ElectronicallyPersonsRole   = @ElectronicallyPersonsRole,
                                        DigitallySignedBy           = @DigitallySignedBy,
                                        DigitallyPersonsRole        = @DigitallyPersonsRole,
                                        CPGTableNo                  = @CPGTableNo,
                                        ComapnyOrClientName         = @ComapnyOrClientName,
                                        CompanyAddress              = @CompanyAddress,
                                        ProductStandard             = @ProductStandard,
                                        CableTypeRatedVoltage       = @CableTypeRatedVoltage,
                                        SizeNumberCores             = @SizeNumberCores,
                                        TestResultReportNo          = @TestResultReportNo,
                                        UpdatedBy                   = @UpdatedBy,
                                        UpdatedDate                 = @UpdatedDate
                                WHEN NOT MATCHED THEN
                                    INSERT
                                    (
                                        ApplicationId, AuditPlanNumber, CertificateNumber, DateOfIssuance, DateOfExpiry,
                                        CompanyOrClientName, OfficeAddress, FactoryAddress, Director, ProductName, ProductBrand,
                                        AggrementOrMOUNO, MinisterOfIndustryNumber, ProductCable, StandardName, ProductDescription,
                                        ElectronicallySignedBy, ElectronicallyPersonsRole, DigitallySignedBy, DigitallyPersonsRole,
                                        CPGTableNo, ComapnyOrClientName, CompanyAddress, ProductStandard, CableTypeRatedVoltage,
                                        SizeNumberCores, TestResultReportNo, UpdatedBy, UpdatedDate, CreatedBy, CreatedDate
                                    )
                                    VALUES
                                    (
                                        @ApplicationId, @AuditPlanNumber, @CertificateNumber, @DateOfIssuance, @DateOfExpiry,
                                        @CompanyOrClientName, @OfficeAddress, @FactoryAddress, @Director, @ProductName, @ProductBrand,
                                        @AggrementOrMOUNO, @MinisterOfIndustryNumber, @ProductCable, @StandardName, @ProductDescription,
                                        @ElectronicallySignedBy, @ElectronicallyPersonsRole, @DigitallySignedBy, @DigitallyPersonsRole,
                                        @CPGTableNo, @ComapnyOrClientName, @CompanyAddress, @ProductStandard, @CableTypeRatedVoltage,
                                        @SizeNumberCores, @TestResultReportNo, @UpdatedBy, @UpdatedDate, @UpdatedBy, @UpdatedDate
                                    )
                                OUTPUT inserted.CertificateId;";

            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@ApplicationId", SqlDbType.Int).Value = m.ApplicationId;

                cmd.Parameters.Add("@AuditPlanNumber", SqlDbType.NVarChar, 100).Value = (object)m.AuditPlanNumber ?? DBNull.Value;
                cmd.Parameters.Add("@CertificateNumber", SqlDbType.NVarChar, 100).Value = (object)m.CertificateNumber ?? DBNull.Value;
                cmd.Parameters.Add("@DateOfIssuance", SqlDbType.Date).Value = m.DateOfIssuance.HasValue ? (object)m.DateOfIssuance.Value : DBNull.Value;
                cmd.Parameters.Add("@DateOfExpiry", SqlDbType.Date).Value = m.DateOfExpiry.HasValue ? (object)m.DateOfExpiry.Value : DBNull.Value;
                cmd.Parameters.Add("@CompanyOrClientName", SqlDbType.NVarChar, 300).Value = (object)m.CompanyOrClientName ?? DBNull.Value;
                cmd.Parameters.Add("@OfficeAddress", SqlDbType.NVarChar, 500).Value = (object)m.OfficeAddress ?? DBNull.Value;
                cmd.Parameters.Add("@FactoryAddress", SqlDbType.NVarChar, 500).Value = (object)m.FactoryAddress ?? DBNull.Value;
                cmd.Parameters.Add("@Director", SqlDbType.NVarChar, 200).Value = (object)m.Director ?? DBNull.Value;
                cmd.Parameters.Add("@ProductName", SqlDbType.NVarChar, 300).Value = (object)m.ProductName ?? DBNull.Value;
                cmd.Parameters.Add("@ProductBrand", SqlDbType.NVarChar, 300).Value = (object)m.ProductBrand ?? DBNull.Value;
                cmd.Parameters.Add("@AggrementOrMOUNO", SqlDbType.NVarChar, 100).Value = (object)m.AggrementOrMOUNO ?? DBNull.Value;
                cmd.Parameters.Add("@MinisterOfIndustryNumber", SqlDbType.NVarChar, 200).Value = (object)m.MinisterOfIndustryNumber ?? DBNull.Value;
                cmd.Parameters.Add("@ProductCable", SqlDbType.NVarChar, 300).Value = (object)m.ProductCable ?? DBNull.Value;
                cmd.Parameters.Add("@StandardName", SqlDbType.NVarChar, 200).Value = (object)m.StandardName ?? DBNull.Value;
                cmd.Parameters.Add("@ProductDescription", SqlDbType.NVarChar, 500).Value = (object)m.ProductDescription ?? DBNull.Value;
                cmd.Parameters.Add("@ElectronicallySignedBy", SqlDbType.NVarChar, 200).Value = (object)m.ElectronicallySignedBy ?? DBNull.Value;
                cmd.Parameters.Add("@ElectronicallyPersonsRole", SqlDbType.NVarChar, 200).Value = (object)m.ElectronicallyPersonsRole ?? DBNull.Value;
                cmd.Parameters.Add("@DigitallySignedBy", SqlDbType.NVarChar, 200).Value = (object)m.DigitallySignedBy ?? DBNull.Value;
                cmd.Parameters.Add("@DigitallyPersonsRole", SqlDbType.NVarChar, 200).Value = (object)m.DigitallyPersonsRole ?? DBNull.Value;

                cmd.Parameters.Add("@CPGTableNo", SqlDbType.NVarChar, 100).Value = (object)m.CPGTableNo ?? DBNull.Value;
                cmd.Parameters.Add("@ComapnyOrClientName", SqlDbType.NVarChar, 300).Value = (object)m.ComapnyOrClientName ?? DBNull.Value;
                cmd.Parameters.Add("@CompanyAddress", SqlDbType.NVarChar, 500).Value = (object)m.CompanyAddress ?? DBNull.Value;
                cmd.Parameters.Add("@ProductStandard", SqlDbType.NVarChar, 200).Value = (object)m.ProductStandard ?? DBNull.Value;
                cmd.Parameters.Add("@CableTypeRatedVoltage", SqlDbType.NVarChar, 300).Value = (object)m.CableTypeRatedVoltage ?? DBNull.Value;
                cmd.Parameters.Add("@SizeNumberCores", SqlDbType.NVarChar, 300).Value = (object)m.SizeNumberCores ?? DBNull.Value;
                cmd.Parameters.Add("@TestResultReportNo", SqlDbType.NVarChar, 100).Value = (object)m.TestResultReportNo ?? DBNull.Value;

                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = m.UpdatedBy;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = m.UpdatedDate == default(DateTime) ? DateTime.Now : m.UpdatedDate;

                con.Open();
                object result = cmd.ExecuteScalar();
                int id = result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                m.CertificateId = id;
                return id;
            }
        }

        // ---------------------------------------------------------
        // GET BY ApplicationId
        // ---------------------------------------------------------
        public LSPRO_CertificateModel GetByApplicationIdForCertificate(int applicationId)
        {
            const string sql = @"SELECT TOP 1 * FROM dbo.LSPRO_Certificate WHERE ApplicationId = @ApplicationId;";

            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@ApplicationId", SqlDbType.Int).Value = applicationId;
                con.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) return null;
                    return MapForCertificate(rd);
                }
            }
        }

        // ---------------------------------------------------------
        // GET BY CertificateId
        // ---------------------------------------------------------
        public LSPRO_CertificateModel GetByIdforCertificate(int certificateId)
        {
            const string sql = @"SELECT TOP 1 * FROM dbo.LSPRO_Certificate WHERE CertificateId = @CertificateId;";
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@CertificateId", SqlDbType.Int).Value = certificateId;
                con.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) return null;
                    return MapForCertificate(rd);
                }
            }
        }

        // ---------------------------------------------------------
        // Row Mapper
        // ---------------------------------------------------------
        private static LSPRO_CertificateModel MapForCertificate(SqlDataReader rd)
        {
            return new LSPRO_CertificateModel
            {
                CertificateId = GetInt1(rd, "CertificateId"),
                ApplicationId = GetInt1(rd, "ApplicationId"),
                AuditPlanNumber = GetString1(rd, "AuditPlanNumber"),
                CertificateNumber = GetString1(rd, "CertificateNumber"),
                DateOfIssuance = GetNullableDate1(rd, "DateOfIssuance"),
                DateOfExpiry = GetNullableDate1(rd, "DateOfExpiry"),
                CompanyOrClientName = GetString1(rd, "CompanyOrClientName"),
                OfficeAddress = GetString1(rd, "OfficeAddress"),
                FactoryAddress = GetString1(rd, "FactoryAddress"),
                Director = GetString1(rd, "Director"),
                ProductName = GetString1(rd, "ProductName"),
                ProductBrand = GetString1(rd, "ProductBrand"),
                AggrementOrMOUNO = GetString1(rd, "AggrementOrMOUNO"),
                MinisterOfIndustryNumber = GetString1(rd, "MinisterOfIndustryNumber"),
                ProductCable = GetString1(rd, "ProductCable"),
                StandardName = GetString1(rd, "StandardName"),
                ProductDescription = GetString1(rd, "ProductDescription"),
                ElectronicallySignedBy = GetString1(rd, "ElectronicallySignedBy"),
                ElectronicallyPersonsRole = GetString1(rd, "ElectronicallyPersonsRole"),
                DigitallySignedBy = GetString1(rd, "DigitallySignedBy"),
                DigitallyPersonsRole = GetString1(rd, "DigitallyPersonsRole"),
                CPGTableNo = GetString1(rd, "CPGTableNo"),
                ComapnyOrClientName = GetString1(rd, "ComapnyOrClientName"),
                CompanyAddress = GetString1(rd, "CompanyAddress"),
                ProductStandard = GetString1(rd, "ProductStandard"),
                CableTypeRatedVoltage = GetString1(rd, "CableTypeRatedVoltage"),
                SizeNumberCores = GetString1(rd, "SizeNumberCores"),
                TestResultReportNo = GetString1(rd, "TestResultReportNo"),
                UpdatedBy = GetInt1(rd, "UpdatedBy"),
                UpdatedDate = GetDate1(rd, "UpdatedDate")
            };
        }

        // Helpers for safe null handling
        private static string GetString1(SqlDataReader rd, string col)
        {
            int i = rd.GetOrdinal(col);
            return rd.IsDBNull(i) ? null : rd.GetString(i);
        }
        private static int GetInt1(SqlDataReader rd, string col)
        {
            int i = rd.GetOrdinal(col);
            return rd.IsDBNull(i) ? 0 : rd.GetInt32(i);
        }
        private static DateTime GetDate1(SqlDataReader rd, string col)
        {
            int i = rd.GetOrdinal(col);
            return rd.IsDBNull(i) ? DateTime.MinValue : rd.GetDateTime(i);
        }
        private static DateTime? GetNullableDate1(SqlDataReader rd, string col)
        {
            int i = rd.GetOrdinal(col);
            return rd.IsDBNull(i) ? (DateTime?)null : rd.GetDateTime(i);
        }

    }
}