using DocumentFormat.OpenXml.Bibliography;
using LIMS.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using static LIMS.BLL.LSPro_AuditPlanBLL;

namespace LIMS.BLL
{
    public class LSPro_AuditPlanBLL
    {
        private readonly LSPro_AuditPlanDAL dal = new LSPro_AuditPlanDAL();
        public DataTable GetAuditors() { return dal.GetAuditors(); }

        public int SaveLSProAuditTeam(
                     int auditPlanningID,
                     string teamJSON,
                     int organizationID,
                     int userID)
        {
            LSPro_AuditPlanDAL objDAL = new LSPro_AuditPlanDAL();

            return objDAL.SaveLSProAuditTeam(
                auditPlanningID,
                teamJSON,
                organizationID,
                userID
            );
        }
        public bool SaveLSProSPK(
                    int auditPlanningID,
                    string spkNumber,
                    DateTime spkDate,
                    DateTime issueDate,
                    DateTime validFrom,
                    DateTime validTo,
                    string remarks,
                    int organizationID,
                    int userID)
        {
            LSPro_AuditPlanDAL objDAL = new LSPro_AuditPlanDAL();

            return objDAL.SaveLSProSPK(
                auditPlanningID,
                spkNumber,
                spkDate,
                issueDate,
                validFrom,
                validTo,
                remarks,
                organizationID,
                userID
            );
        }


        public int SaveLSProAuditPlanning(
            int auditPlanningID,
            int applicationID,
            string auditLocation,
            DateTime? proposedStartDate,
            DateTime? proposedEndDate,
            string auditScope,
            string auditObjectives,
            string planningRemarks,
            string planningStatus,
            int organizationID,
            int userID)
        {
            LSPro_AuditPlanDAL objDAL = new LSPro_AuditPlanDAL();

            return objDAL.SaveLSProAuditPlanning(
                auditPlanningID,
                applicationID,
                auditLocation,
                proposedStartDate,
                proposedEndDate,
                auditScope,
                auditObjectives,
                planningRemarks,
                planningStatus,
                organizationID,
                userID);
        }

        public int SaveLSProAuditPlan(
                    int auditPlanningID,
                    string auditPlanNumber,
                    DateTime planDate,
                    DateTime auditStartDate,
                    DateTime auditEndDate,
                    string auditCriteria,
                    string remarks,
                    string scheduleJSON,
                    int organizationID,
                    int userID)
        {
            LSPro_AuditPlanDAL objDAL = new LSPro_AuditPlanDAL();

            return objDAL.SaveLSProAuditPlan(
                auditPlanningID,
                auditPlanNumber,
                planDate,
                auditStartDate,
                auditEndDate,
                auditCriteria,
                remarks,
                scheduleJSON,
                organizationID,
                userID
            );
        }
    }

}