using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LIMS.Models
{
    public class LSSM_S1_FindingVerification
    {
        public int VerificationID { get; set; }

        public int FindingID { get; set; }

        public string RootCause { get; set; }

        public string CorrectiveAction { get; set; }

        public string Evidence { get; set; }

        public string EvidenceFile { get; set; }

        public int VerifiedBy { get; set; }

        public DateTime VerifiedDate { get; set; }

        public string VerificationStatus { get; set; }

        public string VerificationRemarks { get; set; }

        public bool Stage2Eligible { get; set; }

        public string ObjectiveEvidence { get; set; }

        public string Remarks { get; set; }

        public int CreatedBy { get; set; }
    }
}