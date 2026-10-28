using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LIMS.Models
{
    public class LSSM_S2_AuditFinding
    {
        public int FindingID { get; set; }

        public int ReportID { get; set; }

        public string FindingNo { get; set; }

        public string ClauseNo { get; set; }

        public string Requirement { get; set; }

        public string Finding { get; set; }

        public string Category { get; set; }

        public string Evidence { get; set; }

        public string RootCause { get; set; }

        public string CorrectiveAction { get; set; }

        public string AuditorRemarks { get; set; }

        public string Status { get; set; }

        public DateTime? TargetClosureDate { get; set; }

        public DateTime? ActualClosureDate { get; set; }

        public bool IsClosed { get; set; }

        public int CreatedBy { get; set; }

        public DateTime CreatedOn { get; set; }

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }
    }
}