using LIMS.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace LIMS.Models
{
    public class AuditReportBLL
    {
        AuditReportDAL objDAL = new AuditReportDAL();

        public int Save(AuditReport obj)
        {
            return objDAL.Save(obj);
        }

        public DataSet LoadReport(int ReportID)
        {
            return objDAL.LoadReport(ReportID);
        }
        public void SaveFinding(LSSM_S1_AuditFinding obj)
        {
            objDAL.SaveFinding(obj);
        }
        public void SaveClause(ClauseAssessment obj)
        {
            objDAL.SaveClause(obj);
        }
        public DataTable GetApplications()
        {
            return objDAL.GetApplications();
        }

        public DataTable GetApplicationDetails(int ApplicationID)
        {
            return objDAL.GetApplicationDetails(ApplicationID);
        }
        public string GenerateStage1Report(int reportID)
        {
            return objDAL.GenerateStage1Report(reportID);
        }
        public DataTable GetStage1Reports()
        {
            return objDAL.GetStage1Reports();
        }

        public DataTable GetAuditors()
        {
            return objDAL.GetAuditors();
        }

        public DataTable GetStage1Findings(int reportID)
        {
            return objDAL.GetStage1Findings(reportID);
        }

        public void Save(LSSM_S1_FindingVerification obj)
        {
            objDAL.Save(obj);
        }

        public void UpdateOverallDecision(int reportID,
                                          string decision,
                                          string remarks,
                                          bool stage2Eligible)
        {
            objDAL.UpdateOverallDecision(reportID,
                                         decision,
                                         remarks,
                                         stage2Eligible);
        }

        public string GenerateVerificationReport(int reportID)
        {
            return objDAL.GenerateVerificationReport(reportID);
        }
    }

}