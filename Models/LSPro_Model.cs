using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LIMS.Models
{
    public class LSPro_Model
    {

    }

    public class LsproApplicationRequest
    {
        public int RequestID { get; set; }

        public string RequestNumber { get; set; }
        public int? RequestStatusId { get; set; }

        public string AppCompanyName { get; set; }
        public string AppAddress { get; set; }
        public string AppPIC { get; set; }
        public string AppPosition { get; set; }
        public string AppTelephone { get; set; }
        public string AppFax { get; set; }

        public string ProdCompanyName { get; set; }
        public string ProdAddress { get; set; }
        public string ProdPIC { get; set; }
        public string ProdTelephone { get; set; }
        public string ProdEmail { get; set; }

        public string FactCompanyName { get; set; }
        public string FactAddress { get; set; }
        public string FactPIC { get; set; }
        public string FactTelephone { get; set; }
        public string FactEmail { get; set; }

        public string ProductName { get; set; }
        public string ProductType { get; set; }
        public string Brand { get; set; }
        public string SNINumber { get; set; }
        public string Size { get; set; }

        public bool AgreedTerms { get; set; }

        public string SignPlace { get; set; }
        public DateTime? SignDate { get; set; }
        public string SignName { get; set; }

        public string Status { get; set; }

        public int? CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }

        public bool Deleted { get; set; }

        public string WordPath { get; set; }
        public string PdfPath { get; set; }

        public string ManufacturerName { get; set; }
        public string RepresentativeName { get; set; }
        public string SNIStandards { get; set; }
        public string CertScheme { get; set; }

        public string Product1 { get; set; }
        public string Brand1 { get; set; }
        public string BrandOwner1 { get; set; }
        public string BrandOwnerStatus1 { get; set; }

        public string Product2 { get; set; }
        public string Brand2 { get; set; }
        public string BrandOwner2 { get; set; }
        public string BrandOwnerStatus2 { get; set; }

        public string BrandRepName { get; set; }
        public string CompanyRepName { get; set; }

        public string EvalWordPath { get; set; }
        public string EvalPdfPath { get; set; }
    }


    public class AuditPlanMaster
    {
        public int AuditPlanMasterId { get; set; }
        public string AuditPlanNumber { get; set; }
        public int? AuditPlanMasterStatusId { get; set; }
        public int ApplicationId { get; set; }
        public string ApplicationNumber { get; set; }
        public string AuditType { get; set; }
        public string CompanyNameAndAddress { get; set; }
        public string FactoryNameAndAddress { get; set; }
        public DateTime? AuditStartDate { get; set; }
        public DateTime? AuditEndDate { get; set; }
        public string ObserverRegulator { get; set; }
        public string ReferenceStandard { get; set; }
        public string ProductName { get; set; }
        public string BrandName { get; set; }
        public string LeadAuditorName { get; set; }
        public int? LeadAuditorId { get; set; }
        public string CreatedDateTime { get; set; }
        public string UpdatedDateTime { get; set; }
        public int? CreatedEmployeeId { get; set; }
    }

    // 2nd Table
    public class AuditorTeamMember
    {
        public int AuditorTeamMasterId { get; set; }
        public int AuditPlanMasterId { get; set; }
        public int? AuditorTeamStatusId { get; set; }
        public int? AuditorTeamApplicationId { get; set; }
        public string AuditorTeamApplicationNumber { get; set; }
        public int? AuditorTeamEmaployeeId { get; set; }
        public string AuditorTeamEmaployeeName { get; set; }
        public int? AuditorTeamEmaployeeRoleId { get; set; }
        public bool IsLeadAuditor { get; set; }
        public string RoleName { get; set; }

        // FOR EMPLOYEE TABLE//
        public int ID { get; set; }

        public int? EmployeeID { get; set; }

        public int? DepartmentID { get; set; }

        public int? DesignationID { get; set; }

        public string ContactNumber { get; set; }

        public string Email { get; set; }

        public string Mobile { get; set; }

        public string EmployeeName { get; set; }

        public DateTime? Created { get; set; }

        public string AllocatedEmployeeID { get; set; }

        public int? OrganizationID { get; set; }

        public int? DivisionID { get; set; }

        public string DigiSign { get; set; }

        public string Qualification { get; set; }

        public int? Signatory { get; set; }

    }

    // 3rd Table
    public class AuditScheduleRow
    {
        public int AuditScheduleMasterId { get; set; }
        public int AuditPlanMasterId { get; set; }
        public int? AuditScheduleStatusId { get; set; }
        public int? AuditScheduleDayNumber { get; set; }
        public DateTime? AuditScheduleDate { get; set; }
        public string AuditScheduleTime { get; set; }
        public int? AuditScheduleAuditorId { get; set; }
        public string AuditScheduleAuditorName { get; set; }
        public string AuditScheduleAuditorDepartment { get; set; }
        public string AuditScheduleClausalstandard { get; set; }
    }


    public class LSPro_NonConformityReport_Model
    {
        public int Id { get; set; }
        public int ApplicationId { get; set; }
        public string ApplicationNumber { get; set; }
        public int No { get; set; }
        public string Clause { get; set; }
        public string Nonconformance { get; set; }
        public string Category { get; set; }
        public string CauseAnalysis { get; set; }
        public string Correction { get; set; }
        public string CorrectiveAction { get; set; }
        public string VerificationDate { get; set; }
        public string Checked { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
    }

    public class LSPro_AttendanceHeader_Model
    {
        public int Id { get; set; }
        public int ApplicationId { get; set; }
        public string Topic { get; set; }
        public string AuditDate { get; set; }
        public string OpeningMeeting { get; set; }
        public string ClosingMeeting { get; set; }
        public string Location { get; set; }
        public int CreatedBy { get; set; }
    }

    public class LSPro_AttendanceDetail_Model
    {
        public int Id { get; set; }
        public int ApplicationId { get; set; }
        public int No { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public string SigOpen { get; set; }
        public string SigClose { get; set; }
    }

    public class LSPro_SummaryReport_Model
    {
        public int Id { get; set; }
        public int ApplicationId { get; set; }

        // Fields mapped from AuditPlanMaster & AuditorTeamMaster
        public string AuditPurpose { get; set; }
        public string Company { get; set; }
        public string FactoryAddress { get; set; }
        public string AuditDate { get; set; }
        public string AuditTeam { get; set; }
        public string GuidanceStandard { get; set; }
        public string ProductName { get; set; }
        public string Brand { get; set; }

        // Summary Specific Fields
        public int MajorCount { get; set; }
        public int MinorCount { get; set; }
        public int ObsCount { get; set; }
        public string MinorDetails { get; set; }
        public string ObservationDetails { get; set; }
        public string PositiveFinding { get; set; }
        public string Conclusion { get; set; }
        public string ReportBy { get; set; }
        public string Confirm { get; set; }
        public string LeadAuditor { get; set; }

        public int CreatedBy { get; set; }
    }


    public class LSPro_SamplingPlanHeader_Model
    {
        public int ApplicationId { get; set; }

        public string ID_Ref { get; set; }
        public string CompanyName { get; set; }
        public string OfficeAddress { get; set; }
        public string FactoryAddress { get; set; }

        public string RespCompanyName { get; set; }
        public string RespCompanyAddress { get; set; }
        public string AssignmentLetterNo { get; set; }
        public string SamplingReportNo { get; set; }

        public string LocSampling { get; set; }
        public string LocSamplingOthers { get; set; }

        public string CertProcess { get; set; }
        public string CertProcessOthers { get; set; }

        public string CertSystem { get; set; }
        public string CertSystemOthers { get; set; }

        public string Commodity { get; set; }
        public string StandardNumber { get; set; }
        public string SamplingMethod { get; set; }
        public string SamplingDate { get; set; }
        public string SamplingLocations { get; set; }

        public int CreatedBy { get; set; }
    }

    public class LSPro_SamplingPlanDetail_Model
    {
        public int Id { get; set; }
        public int ApplicationId { get; set; }
        public int No { get; set; }

        public string RepBrands { get; set; }
        public string RepTypes { get; set; }
        public string RepRemarks { get; set; }

        public string ProdBrands { get; set; }
        public string ProdTypes { get; set; }
        public string ProdRemarks { get; set; }

        public string TotalSample { get; set; }
        public string TestSample { get; set; }
        public string ArchiveSample { get; set; }

        public string Remarks { get; set; }
    }

    public class SamplingReportModel
    {
        public int SamplingReportId { get; set; }
        public int ApplicationId { get; set; }
        public string AuditPlanNumber { get; set; }
        public string ReportNumber { get; set; }
        public string Day { get; set; }
        public DateTime? Date { get; set; }
        public string Month { get; set; }
        public string Year { get; set; }
        public string CertificationBody { get; set; }
        public string CommodityStandardNumber { get; set; }
        public string StandardTitle { get; set; }
        public string ProductTypes { get; set; }
        public string ProductBrands { get; set; }
        public string CompanyName { get; set; }
        public string CompanyAddress { get; set; }
        public string FactoryAddress { get; set; }
        public string LabelOrCodeNumber { get; set; }
        public string Amount { get; set; }
        public string RepresentingTheQuantity { get; set; }
        public string ProductionDateOrCodeOrSerialNumber { get; set; }
        public string SamplingMethod { get; set; }
        public string NameOfSamplingLocation { get; set; }
        public string AddressOfSamplingLocation { get; set; }
        public string Witness1 { get; set; }
        public string Witness2 { get; set; }
        public string SamplingOfficer { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
    }

    public class LSPRO_CertificateModel
    {
        public int CertificateId { get; set; }
        public int ApplicationId { get; set; }
        public string AuditPlanNumber { get; set; }

        public string CertificateNumber { get; set; }
        public DateTime? DateOfIssuance { get; set; }
        public DateTime? DateOfExpiry { get; set; }
        public string CompanyOrClientName { get; set; }
        public string OfficeAddress { get; set; }
        public string FactoryAddress { get; set; }
        public string Director { get; set; }
        public string ProductName { get; set; }
        public string ProductBrand { get; set; }
        public string AggrementOrMOUNO { get; set; }
        public string MinisterOfIndustryNumber { get; set; }
        public string ProductCable { get; set; }
        public string StandardName { get; set; }
        public string ProductDescription { get; set; }
        public string ElectronicallySignedBy { get; set; }
        public string ElectronicallyPersonsRole { get; set; }
        public string DigitallySignedBy { get; set; }
        public string DigitallyPersonsRole { get; set; }

        // Appendix 1
        public string CPGTableNo { get; set; }
        public string ComapnyOrClientName { get; set; }
        public string CompanyAddress { get; set; }
        public string ProductStandard { get; set; }
        public string CableTypeRatedVoltage { get; set; }
        public string SizeNumberCores { get; set; }
        public string TestResultReportNo { get; set; }

        public int UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
    }








}