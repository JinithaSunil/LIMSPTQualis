using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LIMS.Models
{
    public class AuditReport
    {
        public int ReportID { get; set; }
        public int ApplicationID { get; set; }

        public DateTime ReportDate { get; set; }

        public string Organization { get; set; }

        public string Representative { get; set; }

        public string Address { get; set; }

        public string Scope { get; set; }

        public string AuditLocation { get; set; }

        public string Personnel { get; set; }

        public string Conclusion { get; set; }

        public string Remarks { get; set; }

        public string Status { get; set; }

        public int CreatedBy { get; set; }
    }
}