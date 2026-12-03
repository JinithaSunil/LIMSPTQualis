using System;
using System.Data;
using System.Data.SqlClient;
using LIMS.DAL;
using LIMS.Models;

namespace LIMS.BLL
{
    public class LSSM_QuestionnaireBLL
    {
        private const int SurveillanceStage = 6;

        private readonly LSSM_QuestionnaireDAL dal = new LSSM_QuestionnaireDAL();

        public DataTable GetPlans(int stage) { return dal.GetPlans(stage); }
        public DataSet Load(int planID) { return dal.Load(planID); }
        public DataSet LoadById(int questionnaireID) { return dal.LoadById(questionnaireID); }
        public void UpdateFile(int questionnaireID, string htmlFile) { dal.UpdateFile(questionnaireID, htmlFile); }

        /// <summary>Validates and saves. Throws ApplicationException with a user-friendly message.</summary>
        public int Save(LSSM_Questionnaire_Class q)
        {
            if (q.PlanID <= 0)
                throw new ApplicationException("Please select an audit plan.");
            if (q.AuditStage != SurveillanceStage)
                throw new ApplicationException("The questionnaire is only available for Stage 6 (Surveillance) audits.");
            if (string.IsNullOrWhiteSpace(q.RespondentName))
                throw new ApplicationException("Please enter the respondent name.");
            if (q.Answers.Count == 0)
                throw new ApplicationException("There are no questions to save.");

            foreach (LSSM_QuestionnaireAnswer_Class a in q.Answers)
                if (a.Score < 1 || a.Score > 4)
                    throw new ApplicationException("Please give a score (1 - 4) for question " + a.Section + a.SequenceNo + ".");

            try { return dal.Save(q); }
            catch (SqlException ex)
            {
                if (ex.Number == 50000) throw new ApplicationException(ex.Message);
                throw;
            }
        }
    }
}
