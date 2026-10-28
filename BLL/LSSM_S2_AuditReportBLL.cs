using LIMS.DAL;
using LIMS.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace LIMS.BLL
{
    public class LSSM_S2_AuditReportBLL
    {
        private LSSM_S2_AuditReportDAL objDAL = new LSSM_S2_AuditReportDAL();

        #region Audit Plan

        public DataTable GetAuditPlan(int planID)
        {
            return objDAL.GetAuditPlan(planID);
        }

        #endregion

        #region Audit Report

        public DataTable GetAuditReport(int planID)
        {
            return objDAL.GetAuditReport(planID);
        }

        public int Save(LSSM_S2_AuditReport_class obj)
        {
            return objDAL.Save(obj);
        }

        public string GenerateAuditReport(int planID)
        {
            return objDAL.GenerateAuditReport(planID);
        }

        public string GetAuditReportFile(int planID)
        {
            return objDAL.GetAuditReportFile(planID);
        }

        #endregion

        #region Audit Findings

        public DataTable GetFindings(int reportID)
        {
            return objDAL.GetFindings(reportID);
        }

        public void SaveFinding(LSSM_S2_AuditFinding obj)
        {
            objDAL.SaveFinding(obj);
        }

        public void DeleteFindings(int reportID)
        {
            objDAL.DeleteFindings(reportID);
        }

        #endregion

        #region Clause Assessment

        public DataTable GetClauseAssessment(int reportID)
        {
            return objDAL.GetClauseAssessment(reportID);
        }

        public void SaveClauseAssessment(ClauseAssessment obj)
        {
            objDAL.SaveClauseAssessment(obj);
        }

        public void DeleteClauseAssessment(int reportID)
        {
            objDAL.DeleteClauseAssessment(reportID);
        }

        #endregion
    }
}