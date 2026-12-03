using LIMS.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace LIMS.BLL
{
    public class LSPro_FactoryAssessmentBLL
    {
        LSPro_FactoryAssessmentDAL objDAL = new LSPro_FactoryAssessmentDAL();
        public DataTable GetAuditReference(int auditPlanID, int organizationID)
        {
            return objDAL.GetAuditReference(auditPlanID, organizationID);
        }
        public DataTable GetFactoryDetailsByAuditPlan(
                int auditPlanID,
                int organizationID)
        {
           
            return objDAL.GetFactoryDetailsByAuditPlan(
                auditPlanID,
                organizationID);
        }
        public DataTable GetFactoryAssessment(
                int factoryAssessmentID,
                int auditPlanID,
                int organizationID)
        {

            return objDAL.GetFactoryAssessment(
                factoryAssessmentID,
                auditPlanID,
                organizationID);
        }
        public DataTable GetFactoryAssessmentChecklist(
    int auditPlanID,
    int factoryAssessmentID,
    int organizationID)
        {
            
            return objDAL.GetFactoryAssessmentChecklist(
                auditPlanID,
                factoryAssessmentID,
                organizationID);
        }
        public void SaveFactoryAssessmentDetails(
    int factoryAssessmentID,
    DataTable details,
    int organizationID,
    int userID)
        {
            objDAL.SaveFactoryAssessmentDetails(
                factoryAssessmentID,
                details,
                organizationID,
                userID);
        }
        public int SaveFactoryAssessment(
    int factoryAssessmentID,
    int auditPlanID,
    string assessmentNumber,
    string assessmentType,
    DateTime? assessmentStartDate,
    DateTime? assessmentEndDate,
    string factoryRepresentative,
    string assessmentSummary,
    string strengths,
    string generalObservations,
    string auditorConclusion,
    string assessmentRecommendation,
    string assessmentStatus,
    int organizationID,
    int userID)
        {
            return objDAL.SaveFactoryAssessment(
                factoryAssessmentID,
                auditPlanID,
                assessmentNumber,
                assessmentType,
                assessmentStartDate,
                assessmentEndDate,
                factoryRepresentative,
                assessmentSummary,
                strengths,
                generalObservations,
                auditorConclusion,
                assessmentRecommendation,
                assessmentStatus,
                organizationID,
                userID);
        }
        public DataTable GetFactoryAssessmentHistory(
    int auditPlanID,
    int organizationID)
        {
            return objDAL.GetFactoryAssessmentHistory(
                auditPlanID,
                organizationID);
        }
    }
}