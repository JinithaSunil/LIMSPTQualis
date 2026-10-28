using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LIMS.Models
{
    public class LSSM_S1_AuditFinding
    {
        public int ReportID { get; set; }
        public int ApplicationID { get; set; }

        public DateTime ReportDate { get; set; }

        public string FindingID { get; set; }

        public string Clause { get; set; }

        public string ClauseNo { get; set; }
        public string Process { get; set; }
        public string Requirement { get; set; }
        public string Category { get; set; }
        public string Evidence { get; set; }

        public string Finding { get; set; }
        public string Classification { get; set; }
        public string ObjectiveEvidence { get; set; }
        public string Remarks { get; set; }
        public int CreatedBy { get; set; }
    }
}