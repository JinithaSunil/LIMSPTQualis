using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LIMS.Models
{
    public class LSSM_S2_AuditAssignment_Class
    {
        public int AssignmentID { get; set; }

        public string AssignmentNo { get; set; }

        public int Stage1ReportID { get; set; }

        public DateTime AssignmentDate { get; set; }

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
    }
}