
using LIMS.DAL;
using System;
using System.Data;

namespace LIMS
{
    public class LSPro_CorrectiveActionBLL
    {
        private readonly LSPro_CorrectiveActionDAL dal =
            new LSPro_CorrectiveActionDAL();

        public DataTable GetAuditFindingDetails(
            int auditFindingID, int organizationID)
        {
            return dal.GetAuditFindingDetails(
                auditFindingID, organizationID);
        }

        public DataTable GetCorrectiveActionDetails(
            int correctiveActionID,
            int auditFindingID,
            int organizationID)
        {
            return dal.GetCorrectiveActionDetails(
                correctiveActionID, auditFindingID, organizationID);
        }

        public int SaveCorrectiveAction(
            int correctiveActionID,
            int auditFindingID,
            int organizationID,
            int userID,
            DateTime? dueDate,
            string rootCause,
            string immediateCorrection,
            string correctiveAction,
            string preventiveAction,
            string manufacturerRemarks,
            string actionStatus)
        {
            return dal.SaveCorrectiveAction(
                correctiveActionID,
                auditFindingID,
                organizationID,
                userID,
                dueDate,
                rootCause,
                immediateCorrection,
                correctiveAction,
                preventiveAction,
                manufacturerRemarks,
                actionStatus);
        }

        public int SaveCorrectiveActionEvidence(
            int correctiveActionID,
            string description,
            string fileName,
            string originalFileName,
            string filePath,
            string extension,
            long fileSize,
            int organizationID,
            int userID)
        {
            return dal.SaveCorrectiveActionEvidence(
                correctiveActionID,
                description,
                fileName,
                originalFileName,
                filePath,
                extension,
                fileSize,
                organizationID,
                userID);
        }

        public DataTable GetCorrectiveActionEvidence(
            int correctiveActionID, int organizationID)
        {
            return dal.GetCorrectiveActionEvidence(
                correctiveActionID, organizationID);
        }

        public bool DeleteCorrectiveActionEvidence(
            int evidenceID,
            int correctiveActionID,
            int organizationID,
            int userID)
        {
            return dal.DeleteCorrectiveActionEvidence(
                evidenceID, correctiveActionID,
                organizationID, userID);
        }

        public DataTable GetCorrectiveActionHistory(
            int auditFindingID, int organizationID)
        {
            return dal.GetCorrectiveActionHistory(
                auditFindingID, organizationID);
        }

        public DataTable GetVerificationHistory(
            int auditFindingID, int organizationID)
        {
            return dal.GetVerificationHistory(
                auditFindingID, organizationID);
        }
    }
}
