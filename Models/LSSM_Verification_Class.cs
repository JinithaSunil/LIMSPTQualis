using System;
using System.Collections.Generic;

namespace LIMS.Models
{
    /// <summary>Verification of Stage I findings of ONE plan.</summary>
    public class LSSM_Verification_Class
    {
        public int PlanID { get; set; }
        public DateTime VerificationDate { get; set; }
        public int VerifiedBy { get; set; }
        public string Decision { get; set; }
        public string OverallRemarks { get; set; }
        public bool Stage2Eligible { get; set; }
        public string Status { get; set; }
        public int CreatedBy { get; set; }

        public List<LSSM_VerificationItem_Class> Items { get; set; }
            = new List<LSSM_VerificationItem_Class>();
    }

    public class LSSM_VerificationItem_Class
    {
        public int ItemNo { get; set; }
        public string NCText { get; set; }
        public string CorrectiveAction { get; set; }
        public string VerificationStatus { get; set; }
        public DateTime? VerificationDate { get; set; }
        public string VerificationRemarks { get; set; }
        public string EvidenceFile { get; set; }
    }
}
