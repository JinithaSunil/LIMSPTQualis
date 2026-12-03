using LIMS.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace LIMS.BLL
{
    public class LSPro_AuditFindingBLL
    {
        LSPro_AuditFindingDAL objDAL = new LSPro_AuditFindingDAL();
        public DataTable GetAuditReference(int auditPlanID, int organizationID)
        {
            return objDAL.GetAuditReference(auditPlanID, organizationID);
        }
        public DataTable GetFactoryAssessmentReference(
            int factoryAssessmentID,
            int auditPlanID,
            int organizationID)
        {
            return objDAL.GetFactoryAssessmentReference(
                factoryAssessmentID,
                auditPlanID,
                organizationID);
        }
        public DataTable GetAssessmentChecklistItems(
                int factoryAssessmentID,
                int organizationID)
        {
            
            return objDAL.GetAssessmentChecklistItems(
                factoryAssessmentID,
                organizationID);
        }
        public DataTable GetAuditFindingDetails(int findingID, int organizationID)
        {
            return objDAL.GetAuditFindingDetails(findingID, organizationID);
        }
        public int SaveAuditFinding(
                    int findingID,
                    int auditPlanID,
                    int? factoryAssessmentID,
                    int? factoryAssessmentDetailID,
                    string findingType,
                    string findingCategory,
                    string severity,
                    DateTime findingDate,
                    string requirementReference,
                    string findingDescription,
                    string objectiveEvidence,
                    DateTime? responseDueDate,
                    string remarks,
                    int organizationID,
                    int userID)
        {
           
            return objDAL.SaveAuditFinding(
                findingID,
                auditPlanID,
                factoryAssessmentID,
                factoryAssessmentDetailID,
                findingType,
                findingCategory,
                severity,
                findingDate,
                requirementReference,
                findingDescription,
                objectiveEvidence,
                responseDueDate,
                remarks,
                organizationID,
                userID);
        }
        public int SaveAuditFindingEvidence(
    int auditFindingID,
    string evidenceType,
    string evidenceDescription,
    string fileName,
    string originalFileName,
    string filePath,
    string fileExtension,
    long fileSize,
    string referenceNumber,
    int userID,
    int organizationID)
        {
            
            return objDAL.SaveAuditFindingEvidence(
                auditFindingID,
                evidenceType,
                evidenceDescription,
                fileName,
                originalFileName,
                filePath,
                fileExtension,
                fileSize,
                referenceNumber,
                userID,
                organizationID);
        }
        public DataTable GetAuditFindingEvidence(
    int auditFindingID,
    int organizationID)
        {
           return objDAL.GetAuditFindingEvidence(
                auditFindingID,
                organizationID);
        }
        public int DeleteAuditFindingEvidence(
    int evidenceID,
    int auditFindingID,
    int organizationID)
        {           
            return objDAL.DeleteAuditFindingEvidence(
                evidenceID,
                auditFindingID,
                organizationID);
        }
        public DataTable GetAuditFindings(int auditPlanID, int organizationID)
        {
            return objDAL.GetAuditFindings(auditPlanID, organizationID);
        }
    }
}