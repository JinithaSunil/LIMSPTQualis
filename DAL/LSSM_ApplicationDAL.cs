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
                    int CreatedBy)
        {
            int ApplicationID = 0;
            SqlParameter[] param =
            {
                    new SqlParameter("@ApplicationID", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.InputOutput,
                            Value = ApplicationID
                        },
                    new SqlParameter("@ApplicationNo",ApplicationNo),
                    new SqlParameter("@ApplicationDate",ApplicationDate),
                    new SqlParameter("@CustomerID",CustomerID),
                    new SqlParameter("@AgreementID",AgreementID),
                    new SqlParameter("@QuotationID",QuotationID),
                    new SqlParameter("@ContactPersonID",PersonID),                    
                    new SqlParameter("@designation",designation),
                    new SqlParameter("@department",department),
                    new SqlParameter("@phone",phone),
                    new SqlParameter("@mobile",mobile),
                    new SqlParameter("@email",email),
                    new SqlParameter("@website",website),
                    new SqlParameter("@addressLine1",addressLine1),
                    new SqlParameter("@ProductionLocation",ProductionLocation),
                    new SqlParameter("@OrganizationArea",OrganizationArea),
                    new SqlParameter("@TotalEmployees",TotalEmployees),
                    new SqlParameter("@BusinessProcess",BusinessProcess),
                    new SqlParameter("@CreatedBy",CreatedBy)
            };

            DbHelper.ExecuteStoredProc("sp_LSSM_SaveApplication", param);
            ApplicationID = Convert.ToInt32(param[0].Value);
            return ApplicationID;
        }
        //public void SaveApplicationCertification(
        //            int applicationID,
        //            string certificationType,
        //            string scope,
        //            bool iso9001,
        //            bool iso14001,
        //            bool iso45001,
        //            bool ims)
        //        {
        //            SqlParameter[] param =
        //            {
        //        new SqlParameter("@ApplicationID", applicationID),
        //        new SqlParameter("@CertificationType", certificationType),
        //        new SqlParameter("@Scope", scope),
        //        new SqlParameter("@ISO9001", iso9001),
        //        new SqlParameter("@ISO14001", iso14001),
        //        new SqlParameter("@ISO45001", iso45001),
        //        new SqlParameter("@IMS", ims)
        //    };

        //    DbHelper.ExecuteStoredProc("sp_LSSM_SaveApplicationCertification", param);
        //}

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
        //public void SaveApplicationOrganization(
        //            int ApplicationID,
        //            int EffectivePersonnel,
        //            int ManagementEmployees,
        //            int AdministrationEmployees,
        //            int PartTimeEmployees,
        //            int TemporaryEmployees,
        //            int NonPermanentEmployees,
        //            int SubcontractorEmployees,
        //            int OperationalShift1,
        //            int OperationalShift2,
        //            int OperationalShift3,
        //            int ShiftSameWork,
        //            int ContinuousProcess,
        //            int CreatedBy)
        //{
        //    SqlParameter[] param =
        //         {
        //            new SqlParameter("@ApplicationID", ApplicationID),
        //            new SqlParameter("@EffectivePersonnel", EffectivePersonnel),
        //            new SqlParameter("@ManagementEmployees", ManagementEmployees),
        //            new SqlParameter("@AdministrationEmployees", AdministrationEmployees),
        //            new SqlParameter("@PartTimeEmployees", PartTimeEmployees),
        //            new SqlParameter("@TemporaryEmployees", TemporaryEmployees),
        //            new SqlParameter("@NonPermanentEmployees", NonPermanentEmployees),
        //            new SqlParameter("@SubcontractorEmployees", SubcontractorEmployees),
        //            new SqlParameter("@OperationalShift1", OperationalShift1),
        //            new SqlParameter("@OperationalShift2", OperationalShift2),
        //            new SqlParameter("@OperationalShift3", OperationalShift3),
        //            new SqlParameter("@ShiftSameWork", ShiftSameWork),
        //            new SqlParameter("@ContinuousProcess", ContinuousProcess),
        //            new SqlParameter("@CreatedBy", CreatedBy)
        //        };

        //    DbHelper.ExecuteStoredProc("sp_LSSM_SaveApplicationOrganization", param);
        //}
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
    }
}