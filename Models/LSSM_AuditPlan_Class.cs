using System;
using System.Collections.Generic;

namespace LIMS.Models
{
    /// <summary>Used by BOTH Stage I and Stage II audit plan pages.</summary>
    public class LSSM_AuditPlan_Class
    {
        public int PlanID { get; set; }
        public int AssignmentID { get; set; }
        public int AuditStage { get; set; }
        public string PlanNo { get; set; }
        public string ClientRepresentative { get; set; }
        public string LanguageUsed { get; set; }
        public string AuditCriteria { get; set; }
        public string CertificationScope { get; set; }
        public string AuditObjective { get; set; }
        public decimal AuditDuration { get; set; }
        public string Remarks { get; set; }
        public int PreparedBy { get; set; }
        public DateTime PreparedDate { get; set; }
        public string Status { get; set; }
        public int CreatedBy { get; set; }

        public List<LSSM_AuditPlanSchedule_Class> Schedule { get; set; }
            = new List<LSSM_AuditPlanSchedule_Class>();
    }

    public class LSSM_AuditPlanSchedule_Class
    {
        public DateTime AuditDate { get; set; }
        public TimeSpan FromTime { get; set; }
        public TimeSpan? ToTime { get; set; }
        public string ProcessName { get; set; }
        public int AuditorID { get; set; }
        public bool IsAllAuditors { get; set; }
        public string Auditee { get; set; }
        public string ClauseReference { get; set; }
    }
}