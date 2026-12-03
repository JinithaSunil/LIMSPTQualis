using LIMS.DAL;
using LIMS.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace LIMS.BLL
{
    public class LSPro_ApplicationBLL
    {
        LSPro_ApplicationDAL objDAL = new LSPro_ApplicationDAL();
        public string GenerateApplicationNo(string ID)
        {
            string s = objDAL.GenerateApplicationNo(ID);
            return s;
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
            LSPro_ApplicationDAL objDAL = new LSPro_ApplicationDAL();

            return objDAL.SaveLSProApplication(
                 applicationID,
                    applicationNo,
                    companyID,
                    applicationDate,
                    applicationTypeID,
                    certificationSchemeID,
                    certificationStatusID,
                    contactPerson,
                    contactEmail,
                    contactPhone,
                    applicantAddress,
                    manufacturerName,
                    manufacturerAddress,
                    factoryName,
                    factoryAddress,
                    remarks,
                    applicantDeclaration,
                    organizationID,
                    userID,
                    productsJSON
            );
        }

        public int SaveApplicationRequest(
    int requestID, string appCompany, string appAddress, string appPIC, string appPosition, string appTelephone, string appFax,
    string prodCompany, string prodAddress, string prodPIC, string prodTelephone, string prodEmail,
    string factCompany, string factAddress, string factPIC, string factTelephone, string factEmail,
    string productName, string productType, string brand, string sniNumber, string size,
    bool agreedTerms, string signPlace, DateTime? signDate, string signName, int userID, int inquiryID,
    int customerMasterID, string requestnumber, string statusId) // Added customerMasterID
        {
            return objDAL.SaveApplicationRequest(
                requestID, appCompany, appAddress, appPIC, appPosition, appTelephone, appFax,
                prodCompany, prodAddress, prodPIC, prodTelephone, prodEmail,
                factCompany, factAddress, factPIC, factTelephone, factEmail,
                productName, productType, brand, sniNumber, size,
                agreedTerms, signPlace, signDate, signName, userID, inquiryID,
                customerMasterID, requestnumber, statusId); // Passed it
        }

        public DataTable GetApplicationRequest(int requestID)
        {
            return objDAL.GetApplicationRequest(requestID);
        }
        public void SaveRequestFiles(int requestID, string wordPath, string pdfPath, int userID,string RequestStatusId)
        {
            objDAL.SaveRequestFiles(requestID, wordPath, pdfPath, userID, RequestStatusId);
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
            LSPro_ApplicationDAL objDAL = new LSPro_ApplicationDAL();

            return objDAL.SaveLSProApplicationVerification(verificationID,
                        applicationID,
                        verificationDate,
                        verificationStatus,
                        verificationRemarks,
                        missingDocuments,
                        verifiedBy,
                        isFinalVerification,
                        organizationID,
                        userID);
        }

        public DataTable GetDocuments()
        {
            return objDAL.GetDocuments();
        }

        public DataTable GetRequestDocuments(int requestID)
        {
            return objDAL.GetRequestDocuments(requestID);
        }

        public void SaveRequestDocument(int requestID, int documentID, string documentName, string documentFile, long fileSize, int userID)
        {
            objDAL.SaveRequestDocument(requestID, documentID, documentName, documentFile, fileSize, userID);
        }

        public void DeleteRequestDocument(int requestDocumentID)
        {
            objDAL.DeleteRequestDocument(requestDocumentID);
        }

        public DataTable GetDocInfo(int requestID)
        {
            return objDAL.GetDocInfo(requestID);
        }

        //public void SaveDocInfo(int requestID, string manufacturer, string representative, string sniStandards, string certScheme,
        //    string product1, string brand1, string owner1, string status1,
        //    string product2, string brand2, string owner2, string status2,
        //    string brandRep, string companyRep, int userID)
        //{
        //    objDAL.SaveDocInfo(requestID, manufacturer, representative, sniStandards, certScheme,
        //        product1, brand1, owner1, status1, product2, brand2, owner2, status2, brandRep, companyRep, userID);
        //}
        public void SaveDocInfo(int requestID, string manufacturer, string representative, string sniStandards, string certScheme,
    string products, string brands, string owners, string statuses,
    string brandRep, string companyRep, int userID)
        {
            objDAL.SaveDocInfo(requestID, manufacturer, representative, sniStandards, certScheme,
                products, brands, owners, statuses, brandRep, companyRep, userID);
        }
        public void SaveDocFiles(int requestID, string wordPath, string pdfPath, int userID)
        {
            objDAL.SaveDocFiles(requestID, wordPath, pdfPath, userID);
       }

        public int SaveSample(int verificationID, string applicantName, string verifiedBy, int userID)
        {
            return objDAL.SaveSample(verificationID, applicantName, verifiedBy, userID);
        }

        public DataTable GetSample(int verificationID)
        {
            return objDAL.GetSample(verificationID);
        }

        public void SaveSampleFiles(int verificationID, string wordPath, string pdfPath, int userID)
        {
            objDAL.SaveSampleFiles(verificationID, wordPath, pdfPath, userID);
        }

        public void UpdateRequestNumber(int requestID, string requestNumber)
        {
            objDAL.UpdateRequestNumber(requestID, requestNumber);
        }
        public void UpdateRequestStatus(int requestID, string statusId)
        {
            objDAL.UpdateRequestStatus(requestID, statusId);
        }
        public void SavePanelLetter(int requestID, string letterNo, string attachment, DateTime? meetingDate, string meetingTime,
    string companyName, string brand, string companyAddress, string products, string standards,
    string member1, string member2, int userID)
        {
            objDAL.SavePanelLetter(requestID, letterNo, attachment, meetingDate, meetingTime,
                companyName, brand, companyAddress, products, standards, member1, member2, userID);
        }

        public DataTable GetPanelLetter(int requestID)
        {
            return objDAL.GetPanelLetter(requestID);
        }

        public void SavePanelLetterFiles(int requestID, string wordPath, string pdfPath, int userID)
        {
            objDAL.SavePanelLetterFiles(requestID, wordPath, pdfPath, userID);
        }
        public DataTable GetRoles()
        {
            return objDAL.GetRoles();
        }

        public DataTable GetEmployeesByRole(int roleID)
        {
            return objDAL.GetEmployeesByRole(roleID);
        }
        public void SaveLuminaire(int requestID, string applicantName, string typeSize, string standardRef, string testNo,
    string applicantAddress, DateTime? signDate, string engineerName,
    string activities, string results, string informations, int userID)
        {
            objDAL.SaveLuminaire(requestID, applicantName, typeSize, standardRef, testNo,
                applicantAddress, signDate, engineerName, activities, results, informations, userID);
        }

        public DataTable GetLuminaire(int requestID)
        {
            return objDAL.GetLuminaire(requestID);
        }

        public void SaveLuminaireFiles(int requestID, string wordPath, string pdfPath, int userID)
        {
            objDAL.SaveLuminaireFiles(requestID, wordPath, pdfPath, userID);
        }


        public void SavePanelInvitation(int requestID, string letterNo, DateTime? letterDate, string attachment,
            string panelTeam, DateTime? meetingDate, string meetingTime, string place, string commodity,
            string applicant, int userID)
        {
            objDAL.SavePanelInvitation(requestID, letterNo, letterDate, attachment, panelTeam,
                meetingDate, meetingTime, place, commodity, applicant, userID);
        }

        public DataTable GetPanelInvitation(int requestID)
        {
            return objDAL.GetPanelInvitation(requestID);
        }

        public void SavePanelInvitationFiles(int requestID, string wordPath, string pdfPath, int userID)
        {
            objDAL.SavePanelInvitationFiles(requestID, wordPath, pdfPath, userID);
        }
        public void SaveMeetingAttendance(int requestID, string topic, DateTime? meetingDate, string meetingTime, string place, string names, string informations, int userID)
        {
            objDAL.SaveMeetingAttendance(requestID, topic, meetingDate, meetingTime, place, names, informations, userID);
        }
        public DataTable GetMeetingAttendance(int requestID)
        {
            return objDAL.GetMeetingAttendance(requestID);
        }
        public void SaveMeetingAttendanceFiles(int requestID, string wordPath, string pdfPath, int userID)
        {
            objDAL.SaveMeetingAttendanceFiles(requestID, wordPath, pdfPath, userID);
        }
        public void SavePanelTeamMinutes(int requestID, string minutesNo, string day, string date, string month, string year,
            string prodName, string prodTypes, string certStandards, DateTime? samplingDate, string samplingOfficer, string brand,
            string lab, string appName, string appAddress, string decStandardMet, string decSNINo, string decApplication,
            string decAppName, string decAddress, string decProdType, int userID)
        {
            objDAL.SavePanelTeamMinutes(requestID, minutesNo, day, date, month, year, prodName, prodTypes, certStandards,
                samplingDate, samplingOfficer, brand, lab, appName, appAddress, decStandardMet, decSNINo, decApplication,
                decAppName, decAddress, decProdType, userID);
        }

        public DataTable GetPanelTeamMinutes(int requestID)
        {
            return objDAL.GetPanelTeamMinutes(requestID);
        }

        public void SavePanelTeamMinutesFiles(int requestID, string wordPath, string pdfPath, int userID)
        {
            objDAL.SavePanelTeamMinutesFiles(requestID, wordPath, pdfPath, userID);
        }
        // 1. Save Evaluation Data
        public void SavePanelTeamEvaluation(int requestID, string companyName, string prodTypes, string standardSpec, string noLHU,
            DateTime? signDate, string evaluations, string yesValues, string noValues, string informations,
            string team1, string team2, string team3, int userID)
        {
            objDAL.SavePanelTeamEvaluation(requestID, companyName, prodTypes, standardSpec, noLHU,
                signDate, evaluations, yesValues, noValues, informations,
                team1, team2, team3, userID);
        }

        // 2. Get Evaluation Data
        public DataTable GetPanelTeamEvaluation(int requestID)
        {
            return objDAL.GetPanelTeamEvaluation(requestID);
        }

        // 3. Save File Paths
        public void SavePanelTeamEvaluationFiles(int requestID, string wordPath, string pdfPath, int userID)
        {
            objDAL.SavePanelTeamEvaluationFiles(requestID, wordPath, pdfPath, userID);
        }
        public DataTable GetApplicationDataForPanelteamMinutes(int requestID)
        {
            return objDAL.GetApplicationDataForPanelteamMinutes(requestID);
        }
        public List<RoleNameData> AllRoleNameDisplay()
        {
            return objDAL.AllRoleNameDisplay() ?? new List<RoleNameData>();
        }

        public List<EmployeeUserDetail_Class> GetEmployeeDetailsListShow(int? employeeDepartmentId, int? roleId)
        {
            return objDAL.GetEmployeeDetailsListShow(employeeDepartmentId, roleId);
        }

        public List<LsproApplicationRequest> GetAssignmentsPanelForDropdown()
        {
            return objDAL.GetApplicationNumberForDropdown() ?? new List<LsproApplicationRequest>();
        }

        public List<AuditPlanMaster> GetAuditApplicationNumberForDropdown()
        {
            return objDAL.GetApplicationNumberForAuditPlan() ?? new List<AuditPlanMaster>();
        }

        public LsproApplicationRequest GetAssignmentById(int requestId)
        {
            if (requestId <= 0) return null;
            var list = objDAL.GetApplicationDataByRequestId(requestId);
            return (list != null && list.Count > 0) ? list[0] : null;
        }

        public LsproApplicationRequest GetApplicationById(int requestId)
        {
            if (requestId <= 0) return null;
            var list = objDAL.GetApplicationDataByRequestIdNew(requestId);
            return (list != null && list.Count > 0) ? list[0] : null;
        }


        /* -------------|25/11/2026|------------- */

        // 1st Table
        public int UpsertAuditPlanMaster(AuditPlanMaster m) => objDAL.UpsertAuditPlanMaster(m);
        public int GetAuditPlanMasterIdByApplication(int appId) => objDAL.GetAuditPlanMasterIdByApplication(appId);

        // 2nd Table
        public int InsertAuditorTeamMember(AuditorTeamMember m) => objDAL.InsertAuditorTeamMember(m);
        public List<AuditorTeamMember> GetAuditorTeam(int planMasterId) => objDAL.GetAuditorTeam(planMasterId);
        public void DeleteAuditorTeamMember(int id) => objDAL.DeleteAuditorTeamMember(id);

        // 3rd Table
        public int InsertAuditSchedule(AuditScheduleRow r) => objDAL.InsertAuditSchedule(r);
        public void UpdateAuditSchedule(AuditScheduleRow r) => objDAL.UpdateAuditSchedule(r);
        public List<AuditScheduleRow> GetAuditSchedule(int planMasterId) => objDAL.GetAuditSchedule(planMasterId);
        public void DeleteAuditSchedule(int id) => objDAL.DeleteAuditSchedule(id);

        public AuditPlanMaster GetAuditPlanMasterById(int auditPlanMasterId)
        {
            return objDAL.GetAuditPlanMasterById(auditPlanMasterId);
        }

        public bool UpdateApplicationStatus(int applicationID, int statusID)
        {
            return objDAL.UpdateLSProApplicationStatus(applicationID, statusID);
        }

        public List<LSPro_NonConformityReport_Model> GetNonConformityReportByAppId(int appId)
        {
            return objDAL.GetNonConformityReportByAppId(appId);
        }

        // 2. Add this method
        public void SaveNonConformityReport(int appId, List<LSPro_NonConformityReport_Model> items, int employeeId)
        {
            objDAL.SaveNonConformityReport(appId, items, employeeId);
        }




        public LSPro_AttendanceHeader_Model GetAttendanceHeader(int appId)
        {
            return objDAL.GetHeaderByAppId(appId);
        }

        public void SaveAttendanceHeader(int appId, LSPro_AttendanceHeader_Model header)
        {
            header.ApplicationId = appId;
            objDAL.SaveHeader(header);
        }

        public List<LSPro_AttendanceDetail_Model> GetAttendanceDetails(int appId)
        {
            return objDAL.GetDetailsByAppId(appId);
        }

        public void SaveAttendanceDetails(int appId, List<LSPro_AttendanceDetail_Model> details)
        {
            objDAL.SaveDetails(appId, details);
        }

        public LSPro_SummaryReport_Model GetReportData(int appId)
        {
            return objDAL.GetReportDataByAppId(appId);
        }

        public void SaveReport(LSPro_SummaryReport_Model model)
        {
            objDAL.SaveReport(model);
        }

        public LSPro_SamplingPlanHeader_Model GetHeader(int appId) => objDAL.GetHeader(appId);

        public void SaveHeader(LSPro_SamplingPlanHeader_Model model) => objDAL.SaveHeader(model);

        public List<LSPro_SamplingPlanDetail_Model> GetDetails(int appId) => objDAL.GetDetails(appId);

        public void SaveDetails(int appId, List<LSPro_SamplingPlanDetail_Model> details) => objDAL.SaveDetails(appId, details);











        public int SaveSamplingReport(SamplingReportModel model)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));
            return objDAL.Save(model);
        }

        public SamplingReportModel GetSamplingReportByApplication(int applicationId)
        {
            return objDAL.GetByApplicationId(applicationId);
        }

        public SamplingReportModel GetSamplingReportById(int samplingReportId)
        {
            return objDAL.GetById(samplingReportId);
        }


        public int SaveCertificate(LSPRO_CertificateModel model)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));
            return objDAL.Save(model);
        }

        public LSPRO_CertificateModel GetCertificateByApplication(int applicationId)
        {
            if (applicationId <= 0) return null;
            return objDAL.GetByApplicationIdForCertificate(applicationId);
        }

        public LSPRO_CertificateModel GetCertificateById(int certificateId)
        {
            if (certificateId <= 0) return null;
            return objDAL.GetByIdforCertificate(certificateId);
        }


    }
}