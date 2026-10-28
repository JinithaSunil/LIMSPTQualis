using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using LIMS.DAL;

namespace LIMS.BLL
{   
    public class LSSM_ApplicationBLL
    {
        LSSM_ApplicationDAL objDAL = new LSSM_ApplicationDAL();
        int _CustomerID; public int CustomerID { get { return _CustomerID; } set { _CustomerID = value; } }
        int _ApplicationID; public int ApplicationID { get { return _ApplicationID; } set { _ApplicationID = value; } }
        string _ApplicationNo; public string ApplicationNo { get { return _ApplicationNo; } set { _ApplicationNo = value; } }
        DateTime _ApplicationDate; public DateTime ApplicationDate { get { return _ApplicationDate; } set { _ApplicationDate = value; } }
        int _AgreementID; public int AgreementID { get { return _AgreementID; } set { _AgreementID = value; } }
        int _QuotationID; public int QuotationID { get { return _QuotationID; } set { _QuotationID = value; } }
        int _ContactPersonID; public int ContactPersonID { get { return _ContactPersonID; } set { _ContactPersonID = value; } }
        string _Designation; public string Designation { get { return _Designation; } set { _Designation = value; } }
        string _Department; public string Department { get { return _Department; } set { _Department = value; } }
        string _Phone; public string Phone { get { return _Phone; } set { _Phone = value; } }
        string _Mobile; public string Mobile { get { return _Mobile; } set { _Mobile = value; } }
        string _Email; public string Email { get { return _Email; } set { _Email = value; } }
        string _Website; public string Website { get { return _Website; } set { _Website = value; } }
        string _AddressLine1; public string AddressLine1 { get { return _AddressLine1; } set { _AddressLine1 = value; } }
        string _ProductionLocation; public string ProductionLocation { get { return _ProductionLocation; } set { _ProductionLocation = value; } }
        float _OrganizationArea; public float OrganizationArea { get { return _OrganizationArea; } set { _OrganizationArea = value; } }
        int _TotalEmployees; public int TotalEmployees { get { return _TotalEmployees; } set { _TotalEmployees = value; } }
        string _BusinessProcess; public string BusinessProcess { get { return _BusinessProcess; } set { _BusinessProcess = value; } }
        DateTime _SubmittedDate; public DateTime SubmittedDate { get { return _SubmittedDate; } set { _SubmittedDate = value; } }
        DateTime _ApprovedDate; public DateTime ApprovedDate { get { return _ApprovedDate; } set { _ApprovedDate = value; } }
        string _Remarks; public string Remarks { get { return _Remarks; } set { _Remarks = value; } }
        int _CreatedBy; public int CreatedBy { get { return _CreatedBy; } set { _CreatedBy = value; } }
        DateTime _CreatedOn; public DateTime CreatedOn { get { return _CreatedOn; } set { _CreatedOn = value; } }
        DateTime _Deleted; public DateTime Deleted { get { return _Deleted; } set { _Deleted = value; } }

        public int SaveApplication(
                    string ApplicationNo,
                    DateTime ApplicationDate,
                    int CustomerID,
                    int AgreementID,
                    int QuotationID,
                    int ContactPersonID,                    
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
                    int CreatedBy
                    )
        {
            int ApplicationID = objDAL.SaveApplication(
                ApplicationNo,
                ApplicationDate,
                CustomerID,
                AgreementID,
                QuotationID,
                ContactPersonID,
                designation,
                department,
                phone,
                mobile,
                email,
                website,
                addressLine1,
                ProductionLocation,
                OrganizationArea,
                TotalEmployees,
                BusinessProcess,
                CreatedBy);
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
            objDAL.SaveApplicationCertification(
                applicationID,
                applicationType,
                requestedScope,
                previousScope,
                certificationStandard,
                integratedManagementSystem);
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
            objDAL.SaveApplicationOrganization(
                ApplicationID,
                EffectivePersonnel,
                ManagementEmployees,
                AdministrationEmployees,
                PartTimeEmployees,
                TemporaryEmployees,
                NonPermanentEmployees,
                ContractEmployees,
                SubcontractorEmployees,
                Operational,
                Shift1,
                Shift2,
                Shift3,
                ShiftType,
                ShiftDescription,
                DepartmentCount,
                ProductionLineCount,
                NoOfSites,
                OrganizationStructureRemarks,
                WorkingDays,
                WorkingHours,
                MajorActivities,
                CreatedBy);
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
            objDAL.SaveApplicationLocation(
                locationID,
                applicationID,
                locationType,
                locationAddress,
                employees,
                processes,
                createdBy);
        }
        public void SaveApplicationISO45001(
    int applicationID,
    string hazardDescription,
    string riskAssessment,
    string emergencyPreparedness,
    string legalCompliance)
        {
            objDAL.SaveApplicationISO45001(
                applicationID,
                hazardDescription,
                riskAssessment,
                emergencyPreparedness,
                legalCompliance);
        }


        public void SaveApplicationISO14001(
    int applicationID,
    string environmentalAspect,
    string environmentalImpact,
    string wasteManagement,
    string legalRequirement)
        {
            objDAL.SaveApplicationISO14001(
                applicationID, environmentalAspect, environmentalImpact,
                wasteManagement, legalRequirement);
        }

        public void SaveApplicationTransfer(
            int applicationID,
            string previousCertificationBody,
            string certificateNo,
            DateTime? lastAuditDate,
            string reasonForTransfer)
        {
            objDAL.SaveApplicationTransfer(
                applicationID, previousCertificationBody, certificateNo,
                lastAuditDate, reasonForTransfer);
        }

        public void SaveApplicationDeclaration(
            int applicationID,
            string applicantName,
            string designation,
            DateTime? declarationDate,
            bool accepted,
            string signatureFile)
        {
            objDAL.SaveApplicationDeclaration(
                applicationID, applicantName, designation,
                declarationDate, accepted, signatureFile);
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
            objDAL.SaveApplicationDocument(
                applicationDocumentID, applicationID, certificationStandardID,
                documentFile, documentName, fileExtension, fileSize, userID);
        }
        public DataTable GetApplicationReview(int applicationID)
        {
            return objDAL.GetApplicationReview(applicationID);
        }
    }
}