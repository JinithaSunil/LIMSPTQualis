using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LIMS.Models
{
    public class ClauseAssessment
    {
        public int AssessmentID { get; set; }

        public int ReportID { get; set; }

        public int ClauseID { get; set; }

        public string ClauseNo { get; set; }
        public string ClauseTitle { get; set; }

        public string Requirement { get; set; }

        public string Status { get; set; }

        public string Evidence { get; set; }

        public string Remarks { get; set; }

        public int CreatedBy { get; set; }
    }
}