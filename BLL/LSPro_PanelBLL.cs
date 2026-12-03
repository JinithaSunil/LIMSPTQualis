
using System;
using System.Data;

namespace LIMS
{
    public class LSPro_PanelBLL
    {
        private readonly LSPro_PanelDAL dal = new LSPro_PanelDAL();

        public int SavePanelReview(
            int id, int applicationID, string number, DateTime? date,
            string summary, string status, int organizationID, int userID)
        {
            return dal.SavePanelReview(id, applicationID, number, date,
                summary, status, organizationID, userID);
        }

        public DataTable GetPanelReview(int id, int organizationID)
        {
            return dal.GetPanelReview(id, organizationID);
        }

        public DataTable GetPanelReviewList(int applicationID, int organizationID)
        {
            return dal.GetPanelReviewList(applicationID, organizationID);
        }

        public int SavePanelMember(
            int memberID, int reviewID, int employeeID, string role,
            bool chairperson, bool conflict, string conflictRemarks,
            string status, int organizationID, int userID)
        {
            return dal.SavePanelMember(memberID, reviewID, employeeID, role,
                chairperson, conflict, conflictRemarks, status,
                organizationID, userID);
        }

        public DataTable GetPanelMembers(int reviewID, int organizationID)
        {
            return dal.GetPanelMembers(reviewID, organizationID);
        }

        public int SavePanelMemberReview(
            int id, int reviewID, int memberID, DateTime? date,
            string technical, string audit, string laboratory,
            string additional, string recommendation, string status,
            int organizationID, int userID)
        {
            return dal.SavePanelMemberReview(id, reviewID, memberID, date,
                technical, audit, laboratory, additional, recommendation,
                status, organizationID, userID);
        }

        public DataTable GetPanelMemberReview(
            int reviewID, int memberID, int organizationID)
        {
            return dal.GetPanelMemberReview(reviewID, memberID, organizationID);
        }

        public DataTable GetPanelMemberReviewList(int reviewID, int organizationID)
        {
            return dal.GetPanelMemberReviewList(reviewID, organizationID);
        }

        public int SavePanelMeeting(
            int id, int reviewID, string number, DateTime? date,
            string mode, string location, string link, string agenda,
            string minutes, string status, int organizationID, int userID)
        {
            return dal.SavePanelMeeting(id, reviewID, number, date, mode,
                location, link, agenda, minutes, status, organizationID, userID);
        }

        public DataTable GetPanelMeetings(int reviewID, int organizationID)
        {
            return dal.GetPanelMeetings(reviewID, organizationID);
        }

        public int SavePanelDecision(
            int id, int reviewID, string number, DateTime date,
            string decision, string remarks, string conditions,
            DateTime? validFrom, DateTime? validTo, string status,
            int organizationID, int userID)
        {
            return dal.SavePanelDecision(id, reviewID, number, date,
                decision, remarks, conditions, validFrom, validTo,
                status, organizationID, userID);
        }

        public DataTable GetPanelDecisions(int reviewID, int organizationID)
        {
            return dal.GetPanelDecisions(reviewID, organizationID);
        }

        public int SaveDecisionCondition(
            int id, int decisionID, string description,
            int? responsiblePerson, DateTime? targetDate,
            string status, DateTime? completionDate,
            string verificationRemarks, int organizationID, int userID)
        {
            return dal.SaveDecisionCondition(id, decisionID, description,
                responsiblePerson, targetDate, status, completionDate,
                verificationRemarks, organizationID, userID);
        }

        public DataTable GetDecisionConditions(int decisionID, int organizationID)
        {
            return dal.GetDecisionConditions(decisionID, organizationID);
        }
    }
}
