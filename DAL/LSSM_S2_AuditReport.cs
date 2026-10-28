using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LIMS.DAL
{
    public class LSSM_S2_AuditReport_class
    {
        public int ReportID { get; set; }

        public int PlanID { get; set; }

        public string ReportNo { get; set; }

        #region General Information

        public string AuditObjective { get; set; }

        public string AuditCriteria { get; set; }

        public string AuditMethod { get; set; }

        public string AuditSummary { get; set; }

        public decimal AuditDuration { get; set; }

        public bool OpeningMeeting { get; set; }

        public bool ClosingMeeting { get; set; }

        public bool ObjectiveMet { get; set; }

        public int TotalNC { get; set; }

        public int TotalOFI { get; set; }

        #endregion

        #region Certification Scope

        public string CertificationScope { get; set; }

        public string VerifiedScope { get; set; }

        public string ScopeChanges { get; set; }

        public string ScopeExclusions { get; set; }

        public string ScopeRecommended { get; set; }

        public string ScopeReduction { get; set; }

        public string ExpansionAudit { get; set; }

        public string ScopeRemarks { get; set; }

        #endregion

        #region Findings Summary

        public string AuditConclusion { get; set; }

        public int MajorNC { get; set; }

        public int MinorNC { get; set; }

        public int Observation { get; set; }

        public int OFI { get; set; }

        #endregion

        #region Recommendation

        public string Recommendation { get; set; }

        public DateTime? CorrectiveActionDueDate { get; set; }

        public string FollowUpAudit { get; set; }

        public string RecommendationRemarks { get; set; }

        #endregion

        #region Remarks

        public string Remarks { get; set; }

        public string Status { get; set; }

        #endregion

        #region Generated Report

        public string AuditReportFile { get; set; }

        #endregion

        #region Audit Trail

        public int CreatedBy { get; set; }

        public DateTime CreatedOn { get; set; }

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }

        #endregion
    }
}