using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace LIMS.Models
{
    public class LSSM_AuditAssignmentMemberAuditPlan
    {
        public int AssignmentID { get; set; }

        public string AssignmentNo { get; set; }

        public int Stage1ReportID { get; set; }

        public DateTime? AssignmentDate { get; set; }

        public DateTime AuditStartDate { get; set; }

        public DateTime AuditEndDate { get; set; }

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

        public int CreatedBy { get; set; }



        //plan //
        public int PlanID { get; set; }
        
        public string PlanNo { get; set; }
        
        public string ClientRepresentative { get; set; }
        
        public string AuditCriteria { get; set; }
        public string AuditObjective { get; set; }
        public string LanguageUsed { get; set; }
        public decimal AuditDuration { get; set; }
        
        public DateTime AuditDate { get; set; }
        public string FromTime { get; set; }
        public string ToTime { get; set; }
        public string Department { get; set; }
        public string ProcessName { get; set; }
        public string AuditorID { get; set; }
        public string Auditee { get; set; }
        public string ClauseReference { get; set; }
        public string Remarks { get; set; }



        public int AssignmentMemberID { get; set; }
        public int EmployeeID { get; set; }
        public string TeamRole { get; set; }        
        public int? SequenceNo { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int AuditStage { get; set; }
        public string EmployeeName { get; set; }

               
        public string MeetingNumber { get; set; }              
        public DateTime? MeetingDate { get; set; }       
        public string DocumentsReview { get; set; }        
        public string ManagementSystemEvaluation { get; set; }        
        public string AuditVerificationEvaluation { get; set; }       
        public string CertificateVerification { get; set; }        
        public string DecisionRemarks { get; set; }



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


    }


}