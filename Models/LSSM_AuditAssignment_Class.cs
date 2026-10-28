using System;
using System.Collections.Generic;

namespace LIMS.Models
{
    /// <summary>Common model used by BOTH Stage I and Stage II assignment pages.</summary>
    public class LSSM_AuditAssignment_Class
    {
        public int AssignmentID { get; set; }
        public string AssignmentNo { get; set; }

        /// <summary>1 = Stage I, 2 = Stage II</summary>
        public int AuditStage { get; set; }

        /// <summary>Used by Stage I (source = application)</summary>
        public int ApplicationID { get; set; }

        /// <summary>Used by Stage II (source = Stage I report)</summary>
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

        /// <summary>Saved into TeamLeaderRemarks</summary>
        public string Instructions { get; set; }
        public string Status { get; set; }
        public int CreatedBy { get; set; }

        public List<LSSM_AuditAssignmentMember_Class> Members { get; set; }
            = new List<LSSM_AuditAssignmentMember_Class>();
    }

    public class LSSM_AuditAssignmentMember_Class
    {
        public string Role { get; set; }
        public int EmployeeID { get; set; }
    }
}