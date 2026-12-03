using System;
using System.Collections.Generic;

namespace LIMS.Models
{
    /// <summary>Corrective Action Request of ONE Stage II plan.</summary>
    public class LSSM_CAR_Class
    {
        public int PlanID { get; set; }
        public string CARNo { get; set; }
        public DateTime CARDate { get; set; }
        public string Status { get; set; }
        public int CreatedBy { get; set; }

        // counts reported in the Stage II Summary Audit (-1 = do not check)
        public int ExpectedMajor { get; set; } = -1;
        public int ExpectedMinor { get; set; } = -1;
        public int ExpectedObservation { get; set; } = -1;

        public List<LSSM_CARItem_Class> Items { get; set; } = new List<LSSM_CARItem_Class>();
        public List<LSSM_CARObservation_Class> Observations { get; set; } = new List<LSSM_CARObservation_Class>();
    }

    public class LSSM_CARItem_Class
    {
        public int ItemNo { get; set; }
        public string Category { get; set; }
        public string ClauseNo { get; set; }
        public string Finding { get; set; }
        public string RootCause { get; set; }
        public string Correction { get; set; }
        public string CorrectiveAction { get; set; }
        public string VerificationResult { get; set; }
        public DateTime? VerificationDate { get; set; }
    }

    public class LSSM_CARObservation_Class
    {
        public int ObsNo { get; set; }
        public string Observation { get; set; }
        public string ImprovementPlan { get; set; }
    }
}
