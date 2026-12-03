using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LIMS.Models
{

    public class LSSM_S1_AuditAssignment_class
    {
        public int? AssignmentID { get; set; }

        public int ApplicationID { get; set; }

        public string AssignmentNo { get; set; }

        public string AuditStage { get; set; }

        public int Stage1ReportID { get; set; }

        public DateTime? AssignmentDate { get; set; }

        public DateTime? AuditStartDate { get; set; }

        public DateTime? AuditEndDate { get; set; }

        public string AuditLocation { get; set; }

        public string CompanyName { get; set; }

        public string CompanyAddress { get; set; }

        public string Telephone { get; set; }

        public string ContactPerson { get; set; }

        public string CertificationScope { get; set; }

        public string StandardCode { get; set; }

        public string CertificationType { get; set; }

        public string Instructions { get; set; }

        public string Status { get; set; }
        public int AuditStatusId { get; set; }

        public int CreatedBy { get; set; }

    }

    public class PanelTeamAssignmentMember
    {
        public int PanelTeamAssignmentMemberID { get; set; }   // IDENTITY — do NOT insert
        public int AssignmentID { get; set; }                  // supplied by caller
        public string EmployeeID { get; set; }
        public string EmployeeName { get; set; }
        public string TeamRole { get; set; }
        public int SequenceNo { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class PanelTeamAssignment
    {
        // -------- Primary key --------
        public int PanelTeamAssignmentID { get; set; }

        // -------- Links --------

        public int? AssignmentID { get; set; }
        public string PanelTeamAssignmentNo { get; set; }
        public string CreatedByEmployeeName { get; set; }
        public string ApprovedByEmployeeName { get; set; }
        public string PanelTeamLetterNo { get; set; }
        public string PanelTeamLetterSubject { get; set; }
        public int? PanelTeamApplicationID { get; set; }
        public int? PanelTeamStage1ReportID { get; set; }

        // -------- Assignment info --------//
        public string PanelTeamAuditStage { get; set; }           // TINYINT
        public DateTime? PanelTeamAssignmentDate { get; set; }   // DATE (required)
        public DateTime? PanelTeamAuditStartDate { get; set; }
        public DateTime? PanelTeamAuditEndDate { get; set; }
        public string PanelTeamAuditLocation { get; set; }

        // -------- Company / client --------
        public string PanelTeamCompanyName { get; set; }
        public string PanelTeamCompanyAddress { get; set; }
        public string PanelTeamTelephone { get; set; }
        public string PanelTeamContactPerson { get; set; }
        public string PanelTeamCertificationScope { get; set; }
        public string PanelTeamStandardCode { get; set; }
        public string PanelTeamCertificationType { get; set; }

        // -------- Team members (denormalized single-role columns) --------
        public int? PanelTeamLeadAuditorID { get; set; }
        public int? PanelTeamAuditorID { get; set; }
        public int? PanelTeamTechnicalExpertID { get; set; }
        public int? PanelTeamObserverID { get; set; }
        public int? PanelTeamTranslatorID { get; set; }

        // -------- Notes / status --------
        public string PanelTeamTeamLeaderRemarks { get; set; }
        public string PanelTeamStatus { get; set; }

        public int? PanelTeamStatusId { get; set; }

        // -------- Files --------
        public string PanelTeamLetterFile { get; set; }
        public string PanelTeamPdfFile { get; set; }

        // -------- Audit --------
        public int? PanelTeamCreatedBy { get; set; }
        public DateTime? PanelTeamCreatedOn { get; set; }
        public int? PanelTeamModifiedBy { get; set; }
        public DateTime? PanelTeamModifiedOn { get; set; }
        public int? PanelTeamApprovedBy { get; set; }
        public DateTime? PanelTeamApprovedOn { get; set; }
        public int PanelTeamIsDeleted { get; set; }




        public string PanelTeamMeetingNumber { get; set; }
        public DateTime? PanelTeamMeetingDate { get; set; }
        public string PanelTeamDocumentsReview { get; set; }
        public string PanelTeamManagementSystemEvaluation { get; set; }
        public string PanelTeamAuditVerificationEvaluation { get; set; }
        public string PanelTeamCertificateVerification { get; set; }
        public string PanelTeamDecisionRemarks { get; set; }
        public string PanelTeamLeadAuditorNames { get; set; }
        public string PanelTeamAuditorNames { get; set; }
        public string PanelTeamTechnicalExpertNames { get; set; }
        public string PanelTeamMeetingMinutesDate { get; set; }

        public int EmployeeID { get; set; }
        public string EmployeeName { get; set; }
        public string TeamRole { get; set; }
        public string SequenceNo { get; set; }
        public string CreatedDate { get; set; }



    }

    public class ApplicationModel
    {
        // Primary Key
        public int ApplicationID { get; set; }

        // Core fields
        public string ApplicationNo { get; set; }
        public DateTime ApplicationDate { get; set; }
        public int CustomerID { get; set; }
        public int? ContactPersonID { get; set; }
        public string CertificationType { get; set; }
        public string CertificationCategory { get; set; }
        public string Scope { get; set; }
        public bool? IMS { get; set; }
        public int? EffectiveEmployees { get; set; }
        public string ShiftOperation { get; set; }
        public string AuditLanguage { get; set; }
        public string MainSiteAddress { get; set; }
        public bool? MultiSite { get; set; }
        public string Status { get; set; }
        public string WorkflowStage { get; set; }
        public int? QuotationID { get; set; }
        public int? AgreementID { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public bool? Stage1Completed { get; set; }
        public bool? Stage2Completed { get; set; }
        public bool? CertificateIssued { get; set; }
        public string CertificateNo { get; set; }
        public string Remarks { get; set; }

        // Audit
        public int? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? Deleted { get; set; }

        // Extended fields
        public string StandardCode { get; set; }
        public string Designation { get; set; }
        public string Department { get; set; }
        public string Phone { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Website { get; set; }
        public string AddressLine1 { get; set; }
        public string ProductionLocation { get; set; }
        public double? OrganizationArea { get; set; }
        public int? TotalEmployees { get; set; }
        public string BusinessProcess { get; set; }
        public string CertificationStandard { get; set; }
        public string IntegratedManagementSystem { get; set; }
        public string Applicationtype { get; set; }
        public string RequestedScope { get; set; }
        public string PreviousScope { get; set; }
        public int? EnquiryID { get; set; }
        public int? SiteCount { get; set; }
        public string CentralFunctions { get; set; }
        public string SamplingMethod { get; set; }
        public string MultiSiteRemarks { get; set; }
        public string SelectedSites { get; set; }
        public string TafWordPath { get; set; }
        public string TafPdfPath { get; set; }
        public int? ApplicationstatusID { get; set; }
        public int? customermasterid { get; set; }
        public string CertificationStandardIDs { get; set; }

        // ── Transfer fields (from LSSM_ApplicationTransfer) ──
        public int? TransferID { get; set; }
        public string PreviousCertificationBody { get; set; }
        public string TransferCertificateNo { get; set; }
        public DateTime? LastAuditDate { get; set; }
        public string ReasonForTransfer { get; set; }
        public DateTime? TransferCreatedOn { get; set; }


        

        // Party details
        public string SecondPartyName { get; set; }
        public string SecondPartyPosition { get; set; }
        public string CompanyName { get; set; }

        // Standard flags (bit)
        public bool? Std9001 { get; set; }
        public bool? Std14001 { get; set; }
        public bool? Std45001 { get; set; }

        // Status & documents
        //public string Status { get; set; }
        public string WordPath { get; set; }
        public string PdfPath { get; set; }

        // Audit fields
        //public int? CreatedBy { get; set; }
        //public DateTime? CreatedOn { get; set; }
        //public int? ModifiedBy { get; set; }
        //public DateTime? ModifiedOn { get; set; }

        // Department & standards
        public int? DepartmentID { get; set; }
        public string SelectedStandards { get; set; }

        // Agreement date
        public DateTime? AgreementDate { get; set; }

        // Locations
        public string Office { get; set; }
        public string Factory { get; set; }

    }

    public class CertificateIssuance
    {
        public int CertificateIssuanceID { get; set; }
        public int ApplicationId { get; set; }
        public string ApplicationNumber { get; set; }
        public string CertificateNumber { get; set; }
        public DateTime? CertificateIssueDate { get; set; }
        public DateTime? CertificateValidFrom { get; set; }
        public DateTime? CertificateValidTo { get; set; }
        public string ComapanyName { get; set; }
        public string OfficeAddress { get; set; }
        public string FactoryAddress { get; set; }
        public string IntegratedStandards { get; set; }
        public string ScopeOfActivities { get; set; }
        public string SectorCode { get; set; }
        public DateTime? CertificateCertificateSince { get; set; }
        public string CertificateStatus { get; set; }
        public string CertificationStandard { get; set; }
        public string CertificationManager { get; set; }
        public string DigitalSignatureImage { get; set; }
        public string QRCode1 { get; set; }
        public string QRCode2 { get; set; }
        public string CertificateNotes { get; set; }
        public string CreatedDateTime { get; set; }
        public string UpdatedDateTime { get; set; }
        public int? CreatedEmployeeId { get; set; }
        public int? ApprovedEmployeeId { get; set; }
        public int? StatusId { get; set; }
        public int? IsEmailSend { get; set; }



        public int ID { get; set; }
        public int? EmployeeID { get; set; }
        public int? DepartmentID { get; set; }
        public int? DesignationID { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string EmployeeName { get; set; }
        public DateTime? created { get; set; }
        public int? AllocatedEmployeeID { get; set; }
        public int? OrganizationID { get; set; }
        public int? DivisionID { get; set; }
        public string DigiSign { get; set; }
        public string Qualification { get; set; }
        public string Signatory { get; set; }

    }



}