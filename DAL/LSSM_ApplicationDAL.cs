//using SixLabors.ImageSharp.PixelFormats;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using DocumentFormat.OpenXml.Drawing;

namespace LIMS.DAL
{
    public class LSSM_ApplicationDAL
    {
        public int SaveApplication(
         string ApplicationNo,
         DateTime ApplicationDate,
         int CustomerID,
         int AgreementID,
         int QuotationID,
         int PersonID,
         string designation,
         string department,
         string phone,
         string mobile,
         string email,
         string website,
         string addressLine1,
         string ProductionLocation,
         decimal OrganizationArea,
         int TotalEmployees,
         string BusinessProcess,
         int CreatedBy,
         int EnquiryID, int customerMasterID)
        {
            int ApplicationID = 0;
            SqlParameter[] param =
            {
        new SqlParameter("@ApplicationID", SqlDbType.Int)
        {
            Direction = ParameterDirection.InputOutput,
            Value = ApplicationID
        },
        new SqlParameter("@ApplicationNo", ApplicationNo),
        new SqlParameter("@ApplicationDate", ApplicationDate),
        new SqlParameter("@CustomerID", CustomerID),
        new SqlParameter("@AgreementID", AgreementID),
        new SqlParameter("@QuotationID", QuotationID),
        new SqlParameter("@ContactPersonID", PersonID),
        new SqlParameter("@designation", designation),
        new SqlParameter("@department", department),
        new SqlParameter("@phone", phone),
        new SqlParameter("@mobile", mobile),
        new SqlParameter("@email", email),
        new SqlParameter("@website", website),
        new SqlParameter("@addressLine1", addressLine1),
        new SqlParameter("@ProductionLocation", ProductionLocation),
        new SqlParameter("@OrganizationArea", OrganizationArea),
        new SqlParameter("@TotalEmployees", TotalEmployees),
        new SqlParameter("@BusinessProcess", BusinessProcess),
        new SqlParameter("@CreatedBy", CreatedBy),
        new SqlParameter("@EnquiryID", EnquiryID),
        new SqlParameter("@CustomerMasterID", customerMasterID)
    };

            DbHelper.ExecuteStoredProc("sp_LSSM_SaveApplication", param);
            ApplicationID = Convert.ToInt32(param[0].Value);
            return ApplicationID;
        }
    

        public void SaveApplicationCertification(
    int applicationID,
    string applicationType,
    string requestedScope,
    string previousScope,
    string certificationStandard,
    string integratedManagementSystem)
        {
            SqlParameter[] parameters =
            {
        new SqlParameter("@ApplicationID", applicationID),
        new SqlParameter("@ApplicationType", (object)applicationType ?? DBNull.Value),
        new SqlParameter("@RequestedScope", (object)requestedScope ?? DBNull.Value),
        new SqlParameter("@PreviousScope", (object)previousScope ?? DBNull.Value),
        new SqlParameter("@CertificationStandard", (object)certificationStandard ?? DBNull.Value),
        new SqlParameter("@IntegratedManagementSystem", (object)integratedManagementSystem ?? DBNull.Value)
    };

            DbHelper.ExecuteStoredProc("sp_LSSM_SaveApplicationCertification", parameters);
        }
       
        public void SaveApplicationOrganization(
    int ApplicationID,
    int EffectivePersonnel,
    int ManagementEmployees,
    int AdministrationEmployees,
    int PartTimeEmployees,
    int TemporaryEmployees,
    int NonPermanentEmployees,
    int ContractEmployees,
    int SubcontractorEmployees,
    string Operational,
    int Shift1,
    int Shift2,
    int Shift3,
    string ShiftType,
    string ShiftDescription,
    int DepartmentCount,
    int ProductionLineCount,
    int NoOfSites,
    string OrganizationStructureRemarks,
    string WorkingDays,
    string WorkingHours,
    string MajorActivities,
    int CreatedBy)
        {
            SqlParameter[] param =
            {
        new SqlParameter("@ApplicationID", ApplicationID),
        new SqlParameter("@EffectivePersonnel", EffectivePersonnel),
        new SqlParameter("@ManagementEmployees", ManagementEmployees),
        new SqlParameter("@AdministrationEmployees", AdministrationEmployees),
        new SqlParameter("@PartTimeEmployees", PartTimeEmployees),
        new SqlParameter("@TemporaryEmployees", TemporaryEmployees),
        new SqlParameter("@NonPermanentEmployees", NonPermanentEmployees),
        new SqlParameter("@ContractEmployees", ContractEmployees),
        new SqlParameter("@SubcontractorEmployees", SubcontractorEmployees),
        new SqlParameter("@Operational", (object)Operational ?? DBNull.Value),
        new SqlParameter("@Shift1", Shift1),
        new SqlParameter("@Shift2", Shift2),
        new SqlParameter("@Shift3", Shift3),
        new SqlParameter("@ShiftType", (object)ShiftType ?? DBNull.Value),
        new SqlParameter("@ShiftDescription", (object)ShiftDescription ?? DBNull.Value),
        new SqlParameter("@DepartmentCount", DepartmentCount),
        new SqlParameter("@ProductionLineCount", ProductionLineCount),
        new SqlParameter("@NoOfSites", NoOfSites),
        new SqlParameter("@OrganizationStructureRemarks", (object)OrganizationStructureRemarks ?? DBNull.Value),
        new SqlParameter("@WorkingDays", (object)WorkingDays ?? DBNull.Value),
        new SqlParameter("@WorkingHours", (object)WorkingHours ?? DBNull.Value),
        new SqlParameter("@MajorActivities", (object)MajorActivities ?? DBNull.Value),
        new SqlParameter("@CreatedBy", CreatedBy)
    };

            DbHelper.ExecuteStoredProc("sp_LSSM_SaveApplicationOrganization", param);
        }
        public void SaveApplicationLocation(
                    int locationID,
                    int applicationID,
                    string locationType,
                    string locationAddress,
                    int employees,
                    string processes,
                    int createdBy)
        {
            SqlParameter[] param =
            {
        new SqlParameter("@LocationID", locationID)
        {
            Direction = ParameterDirection.InputOutput
        },

        new SqlParameter("@ApplicationID", applicationID),
        new SqlParameter("@LocationType", locationType),
        new SqlParameter("@locationAddress", locationAddress),
        new SqlParameter("@Employees", employees),
        new SqlParameter("@Processes", processes),
        new SqlParameter("@CreatedBy", createdBy)
    };

           DbHelper.ExecuteStoredProc("sp_LSSM_SaveApplicationLocation", param);
        }
        public void SaveApplicationISO45001(
    int applicationID,
    string hazardDescription,
    string riskAssessment,
    string emergencyPreparedness,
    string legalCompliance)
        {
            SqlParameter[] param =
            {
        new SqlParameter("@ApplicationID", applicationID),
        new SqlParameter("@HazardDescription", (object)hazardDescription ?? DBNull.Value),
        new SqlParameter("@RiskAssessment", (object)riskAssessment ?? DBNull.Value),
        new SqlParameter("@EmergencyPreparedness", (object)emergencyPreparedness ?? DBNull.Value),
        new SqlParameter("@LegalCompliance", (object)legalCompliance ?? DBNull.Value)
    };

            DbHelper.ExecuteStoredProc("sp_LSSM_SaveApplicationISO45001", param);
        }

        public void SaveApplicationISO14001(
    int applicationID,
    string environmentalAspect,
    string environmentalImpact,
    string wasteManagement,
    string legalRequirement)
        {
            SqlParameter[] param =
            {
        new SqlParameter("@ApplicationID", applicationID),
        new SqlParameter("@EnvironmentalAspect", (object)environmentalAspect ?? DBNull.Value),
        new SqlParameter("@EnvironmentalImpact", (object)environmentalImpact ?? DBNull.Value),
        new SqlParameter("@WasteManagement", (object)wasteManagement ?? DBNull.Value),
        new SqlParameter("@LegalRequirement", (object)legalRequirement ?? DBNull.Value)
    };

            DbHelper.ExecuteStoredProc("sp_LSSM_SaveApplicationISO14001", param);
        }

        public void SaveApplicationTransfer(
            int applicationID,
            string previousCertificationBody,
            string certificateNo,
            DateTime? lastAuditDate,
            string reasonForTransfer)
        {
            SqlParameter[] param =
            {
        new SqlParameter("@ApplicationID", applicationID),
        new SqlParameter("@PreviousCertificationBody", (object)previousCertificationBody ?? DBNull.Value),
        new SqlParameter("@CertificateNo", (object)certificateNo ?? DBNull.Value),
        new SqlParameter("@LastAuditDate", lastAuditDate.HasValue ? (object)lastAuditDate.Value : DBNull.Value),
        new SqlParameter("@ReasonForTransfer", (object)reasonForTransfer ?? DBNull.Value)
    };

            DbHelper.ExecuteStoredProc("sp_LSSM_SaveApplicationTransfer", param);
        }

        public void SaveApplicationDeclaration(
            int applicationID,
            string applicantName,
            string designation,
            DateTime? declarationDate,
            bool accepted,
            string signatureFile)
        {
            SqlParameter[] param =
            {
        new SqlParameter("@ApplicationID", applicationID),
        new SqlParameter("@ApplicantName", (object)applicantName ?? DBNull.Value),
        new SqlParameter("@Designation", (object)designation ?? DBNull.Value),
        new SqlParameter("@DeclarationDate", declarationDate.HasValue ? (object)declarationDate.Value : DBNull.Value),
        new SqlParameter("@Accepted", accepted),
        new SqlParameter("@SignatureFile", (object)signatureFile ?? DBNull.Value)
    };

            DbHelper.ExecuteStoredProc("sp_LSSM_SaveApplicationDeclaration", param);
        }

        public void SaveApplicationDocument(
            int applicationDocumentID,
            int applicationID,
            int certificationStandardID,
            string documentFile,
            string documentName,
            string fileExtension,
            long fileSize,
            int userID)
        {
            SqlParameter[] param =
            {
        new SqlParameter("@ApplicationDocumentID", applicationDocumentID),
        new SqlParameter("@ApplicationID", applicationID),
        new SqlParameter("@CertificationStandardID", certificationStandardID),
        new SqlParameter("@DocumentFile", (object)documentFile ?? DBNull.Value),
        new SqlParameter("@DocumentName", (object)documentName ?? DBNull.Value),
        new SqlParameter("@FileExtension", (object)fileExtension ?? DBNull.Value),
        new SqlParameter("@FileSize", fileSize),
        new SqlParameter("@UserID", userID)
    };

            DbHelper.ExecuteStoredProc("sp_LSSM_SaveApplicationDocument", param);
        }
        public DataTable GetApplicationReview(int applicationID)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(
                ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand("sp_LSSM_GetApplicationReview", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ApplicationID", applicationID);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            return dt;
        }
        public void SaveApplicationTaf(int applicationID, string wordPath, string pdfPath, int userID)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand("sp_LSSM_SaveApplicationTaf", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ApplicationID", applicationID);
                cmd.Parameters.AddWithValue("@TafWordPath", wordPath);
                cmd.Parameters.AddWithValue("@TafPdfPath", pdfPath);
                cmd.Parameters.AddWithValue("@ModifiedBy", userID);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable getAllCelebrationcertificate()
        {
            string sQuery = @"select * from CertificationStandard";
           
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(sQuery, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            return dt;
        }
        public string GenerateApplicationNo(string inquiryId)
        {
            string[] roman = { "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X", "XI", "XII" };
            DateTime today = DateTime.Today;

            int id;
            int.TryParse(inquiryId, out id);

            return id.ToString("000") + "/LSSM-Qualis/" + roman[today.Month - 1] + "/" + today.Year;
        }
        public void SaveApplicationVerification(int applicationID,
       string nace, string language, string certStatus, string certType, string standards, string scope,
       string auditLocation, int? employees, string workLocation, string mainProcess,
       decimal? mandays, decimal? stage1, decimal? stage2, decimal? additional,
       string justification, string competence, string decision, string decisionRemarks,
       string status, int userID,
       string auditShifts, string complexity9001, string risk9001, string risk45001,
       string consultancy, string consultancyRemarks, string relationship, string relationshipRemarks,
       string ngoBias, string ngoPersonnel)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand("sp_LSSM_SaveApplicationVerification", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ApplicationID", applicationID);
                cmd.Parameters.AddWithValue("@NACECode", nace);
                cmd.Parameters.AddWithValue("@AuditLanguage", language);
                cmd.Parameters.AddWithValue("@CertificationStatus", certStatus);
                cmd.Parameters.AddWithValue("@CertificationType", certType);
                cmd.Parameters.AddWithValue("@CertificationStandard", standards);
                cmd.Parameters.AddWithValue("@Scope", scope);
                cmd.Parameters.AddWithValue("@AuditLocation", auditLocation);
                cmd.Parameters.AddWithValue("@Employees", (object)employees ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@WorkLocation", workLocation);
                cmd.Parameters.AddWithValue("@MainProcess", mainProcess);
                cmd.Parameters.AddWithValue("@TotalMandays", (object)mandays ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Stage1", (object)stage1 ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Stage2", (object)stage2 ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@AdditionalDays", (object)additional ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Justification", justification);
                cmd.Parameters.AddWithValue("@CompetenceAvailable", competence);
                cmd.Parameters.AddWithValue("@Decision", decision);
                cmd.Parameters.AddWithValue("@DecisionRemarks", decisionRemarks);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Parameters.AddWithValue("@AuditShifts", auditShifts);
                cmd.Parameters.AddWithValue("@ComplexityISO9001", complexity9001);
                cmd.Parameters.AddWithValue("@RiskISO9001", risk9001);
                cmd.Parameters.AddWithValue("@RiskISO45001", risk45001);
                cmd.Parameters.AddWithValue("@ConsultancyConflict", consultancy);
                cmd.Parameters.AddWithValue("@ConsultancyRemarks", consultancyRemarks);
                cmd.Parameters.AddWithValue("@RelationshipConflict", relationship);
                cmd.Parameters.AddWithValue("@RelationshipRemarks", relationshipRemarks);
                cmd.Parameters.AddWithValue("@NGOBias", ngoBias);
                cmd.Parameters.AddWithValue("@NGOPersonnel", ngoPersonnel);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public DataTable GetApplicationVerification(int applicationID)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand("sp_LSSM_GetApplicationVerification", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ApplicationID", applicationID);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        // Finds the application that belongs to this enquiry (latest one if there are several)
        public int GetApplicationIdByEnquiry(int EnquiryID)
        {
            string cs = ConfigurationManager.ConnectionStrings["CM"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT TOP 1 ApplicationID FROM dbo.LSSM_Application WHERE EnquiryID = @EnquiryID ORDER BY ApplicationID DESC", con))
            {
                cmd.Parameters.AddWithValue("@EnquiryID", EnquiryID);
                con.Open();
                object result = cmd.ExecuteScalar();
                return (result == null || result == DBNull.Value) ? 0 : Convert.ToInt32(result);
            }
        }
        // returns the number of rows updated (0 = verification not saved yet)
        public int SaveVerificationFiles(int ApplicationID, string WordPath, string PdfPath, int UserID)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand("sp_LSSM_SaveVerificationFiles", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                cmd.Parameters.AddWithValue("@WordPath", WordPath);
                cmd.Parameters.AddWithValue("@PdfPath", PdfPath);
                cmd.Parameters.AddWithValue("@UserID", UserID);

                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }
        public string GetApplicationNoByEnquiry(int EnquiryID)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT  ApplicationNo FROM LSSM_Application WHERE EnquiryID = @EnquiryID ORDER BY ApplicationID DESC", con))
            {
                cmd.Parameters.AddWithValue("@EnquiryID", EnquiryID);
                con.Open();
                object result = cmd.ExecuteScalar();
                return (result == null || result == DBNull.Value) ? "" : result.ToString();
            }
        }
        public void UpdateApplicationStatus(int applicationID, int statusID)
        {
            string sql = "UPDATE [LSSM_Application] SET ApplicationstatusID = " + statusID +
                         " WHERE ApplicationID = " + applicationID;

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void SaveCooperationAgreement(int ApplicationID, string SecondPartyName, string SecondPartyPosition,
        string CompanyName, string SelectedStandards, int DepartmentID,
        DateTime? AgreementDate, string Office, string Factory, int UserID)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand("sp_LSSM_SaveCooperationAgreement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                cmd.Parameters.AddWithValue("@SecondPartyName", SecondPartyName);
                cmd.Parameters.AddWithValue("@SecondPartyPosition", SecondPartyPosition);
                cmd.Parameters.AddWithValue("@CompanyName", CompanyName);
                cmd.Parameters.AddWithValue("@SelectedStandards", SelectedStandards);
                cmd.Parameters.AddWithValue("@DepartmentID", DepartmentID);
                cmd.Parameters.AddWithValue("@AgreementDate", (object)AgreementDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Office", Office);
                cmd.Parameters.AddWithValue("@Factory", Factory);
                cmd.Parameters.AddWithValue("@UserID", UserID);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public DataTable GetCooperationAgreement(int ApplicationID)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand("sp_LSSM_GetCooperationAgreement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    da.Fill(dt);
            }
            return dt;
        }

        public void SaveCooperationAgreementFiles(int ApplicationID, string WordPath, string PdfPath, int UserID)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand("sp_LSSM_SaveCooperationAgreementFiles", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                cmd.Parameters.AddWithValue("@WordPath", WordPath);
                cmd.Parameters.AddWithValue("@PdfPath", PdfPath);
                cmd.Parameters.AddWithValue("@UserID", UserID);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public DataTable GetApplicationStandards()
        {
            string sql = "SELECT cs.ID, cs.CertificationStandard FROM CertificationStandard cs " +
                         " ORDER BY cs.position";

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public void SaveApplicationCustomerMaster(int applicationID, int customerMasterID)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand("sp_LSSM_SaveApplicationCustomerMaster", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ApplicationID", applicationID);
                cmd.Parameters.AddWithValue("@CustomerMasterID", customerMasterID);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateApplicationStatus_Forapplication(int applicationID, int statusID)
        {
            string sql = "UPDATE [LSSM_Application] SET ApplicationstatusID = " + statusID +
                         " WHERE ApplicationID = " + applicationID;

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void SaveRequestFiles(int requestID, string wordPath, string pdfPath, int userID)
        {
            string sql = "UPDATE LSPRO_ApplicationRequest SET WordPath = '" + wordPath + "', PdfPath = '" + pdfPath +
                         "', ModifiedBy = " + userID + ", ModifiedOn = GETDATE() WHERE RequestID = " + requestID;

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public DataTable GetApplicationLocations(int applicationID)
        {
            string sql = "SELECT LocationID, LocationType, LocationAddress, Processes, Employees " +
                         "FROM dbo.LSSM_ApplicationLocation WHERE ApplicationID = " + applicationID +
                         " ORDER BY CASE LocationType WHEN 'Headquarters' THEN 1 " +
                         "WHEN 'Main Activity Location' THEN 2 ELSE 3 END, LocationID";
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                da.Fill(dt);
            }
            return dt;
        }

        public void DeleteApplicationLocation(int locationID)
        {
            string sql = "DELETE FROM LSSM_ApplicationLocation WHERE LocationID = " + locationID;
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}