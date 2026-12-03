using System;
using System.Collections.Generic;

namespace LIMS.Models
{
    /// <summary>Surveillance (Stage 6) questionnaire - header + answers.</summary>
    public class LSSM_Questionnaire_Class
    {
        public int QuestionnaireID { get; set; }
        public int PlanID { get; set; }

        /// <summary>Always 6 (Surveillance)</summary>
        public int AuditStage { get; set; }

        public string RespondentName { get; set; }
        public string CompanyName { get; set; }
        public DateTime QuestionnaireDate { get; set; }
        public string Suggestions { get; set; }
        public string Status { get; set; }
        public int CreatedBy { get; set; }

        public List<LSSM_QuestionnaireAnswer_Class> Answers { get; set; }
            = new List<LSSM_QuestionnaireAnswer_Class>();
    }

    public class LSSM_QuestionnaireAnswer_Class
    {
        public int QuestionID { get; set; }

        /// <summary>"A" = UMUM, "B" = TIM AUDIT</summary>
        public string Section { get; set; }
        public int SequenceNo { get; set; }
        public string QuestionText { get; set; }

        /// <summary>1 Kurang Baik, 2 Cukup, 3 Baik, 4 Sangat Baik</summary>
        public int Score { get; set; }
        public string Remarks { get; set; }
    }
}
