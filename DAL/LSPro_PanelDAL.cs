
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace LIMS
{
    public class LSPro_PanelDAL
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["CM"].ConnectionString;

        private DataTable ExecuteTable(string procedure, Action<SqlCommand> parameters)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(procedure, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                parameters?.Invoke(cmd);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        private int ExecuteSave(string procedure, Action<SqlCommand> parameters,
            string outputColumn)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(procedure, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                parameters?.Invoke(cmd);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        if (dr[outputColumn] != DBNull.Value)
                            return Convert.ToInt32(dr[outputColumn]);
                    }
                }
            }

            return 0;
        }

        private void AddInt(SqlCommand cmd, string name, int value)
        {
            cmd.Parameters.Add(name, SqlDbType.Int).Value = value;
        }

        private void AddDate(SqlCommand cmd, string name, DateTime? value)
        {
            cmd.Parameters.Add(name, SqlDbType.Date).Value =
                value.HasValue ? (object)value.Value.Date : DBNull.Value;
        }

        private void AddText(SqlCommand cmd, string name, string value,
            SqlDbType type = SqlDbType.NVarChar, int size = -1)
        {
            SqlParameter p = cmd.Parameters.Add(name, type, size);
            p.Value = string.IsNullOrWhiteSpace(value)
                ? (object)DBNull.Value : value.Trim();
        }

        // ---------------------------------------------------------
        // PANEL REVIEW
        // ---------------------------------------------------------
        public int SavePanelReview(
            int panelReviewID, int applicationID, string reviewNumber,
            DateTime? reviewDate, string summary, string status,
            int organizationID, int userID)
        {
            return ExecuteSave("dbo.usp_LSPro_PanelReview_Save", cmd =>
            {
                AddInt(cmd, "@PanelReviewID", panelReviewID);
                AddInt(cmd, "@ApplicationID", applicationID);
                AddText(cmd, "@PanelReviewNumber", reviewNumber,
                    SqlDbType.VarChar, 50);
                AddDate(cmd, "@ReviewDate", reviewDate);
                AddText(cmd, "@ReviewSummary", summary);
                AddText(cmd, "@ReviewStatus", status,
                    SqlDbType.VarChar, 30);
                AddInt(cmd, "@OrganizationID", organizationID);
                AddInt(cmd, "@UserID", userID);
            }, "PanelReviewID");
        }

        public DataTable GetPanelReview(int id, int organizationID)
        {
            return ExecuteTable("dbo.usp_LSPro_PanelReview_Get", cmd =>
            {
                AddInt(cmd, "@PanelReviewID", id);
                AddInt(cmd, "@OrganizationID", organizationID);
            });
        }

        public DataTable GetPanelReviewList(int applicationID, int organizationID)
        {
            return ExecuteTable("dbo.usp_LSPro_PanelReview_List", cmd =>
            {
                AddInt(cmd, "@ApplicationID", applicationID);
                AddInt(cmd, "@OrganizationID", organizationID);
            });
        }

        // ---------------------------------------------------------
        // PANEL MEMBERS
        // ---------------------------------------------------------
        public int SavePanelMember(
            int memberID, int reviewID, int employeeID, string role,
            bool chairperson, bool conflict, string conflictRemarks,
            string status, int organizationID, int userID)
        {
            return ExecuteSave("dbo.usp_LSPro_PanelMembers_Save", cmd =>
            {
                AddInt(cmd, "@PanelMemberID", memberID);
                AddInt(cmd, "@PanelReviewID", reviewID);
                AddInt(cmd, "@EmployeeID", employeeID);
                AddText(cmd, "@PanelRole", role, SqlDbType.VarChar, 50);
                cmd.Parameters.Add("@IsChairperson", SqlDbType.Bit).Value = chairperson;
                cmd.Parameters.Add("@ConflictOfInterest", SqlDbType.Bit).Value = conflict;
                AddText(cmd, "@ConflictRemarks", conflictRemarks);
                AddText(cmd, "@AssignmentStatus", status, SqlDbType.VarChar, 30);
                AddInt(cmd, "@OrganizationID", organizationID);
                AddInt(cmd, "@UserID", userID);
            }, "PanelMemberID");
        }

        public DataTable GetPanelMembers(int reviewID, int organizationID)
        {
            return ExecuteTable("dbo.usp_LSPro_PanelMembers_List", cmd =>
            {
                AddInt(cmd, "@PanelReviewID", reviewID);
                AddInt(cmd, "@OrganizationID", organizationID);
            });
        }

        // ---------------------------------------------------------
        // PANEL MEMBER REVIEW
        // ---------------------------------------------------------
        public int SavePanelMemberReview(
            int memberReviewID, int reviewID, int memberID,
            DateTime? reviewDate, string technical, string audit,
            string laboratory, string additional, string recommendation,
            string status, int organizationID, int userID)
        {
            return ExecuteSave("dbo.usp_LSPro_PanelMemberReview_Save", cmd =>
            {
                AddInt(cmd, "@PanelMemberReviewID", memberReviewID);
                AddInt(cmd, "@PanelReviewID", reviewID);
                AddInt(cmd, "@PanelMemberID", memberID);
                AddDate(cmd, "@ReviewDate", reviewDate);
                AddText(cmd, "@TechnicalComments", technical);
                AddText(cmd, "@AuditComments", audit);
                AddText(cmd, "@LaboratoryComments", laboratory);
                AddText(cmd, "@AdditionalInformationRequired", additional);
                AddText(cmd, "@MemberRecommendation", recommendation,
                    SqlDbType.VarChar, 50);
                AddText(cmd, "@ReviewStatus", status, SqlDbType.VarChar, 30);
                AddInt(cmd, "@OrganizationID", organizationID);
                AddInt(cmd, "@UserID", userID);
            }, "PanelMemberReviewID");
        }

        public DataTable GetPanelMemberReview(
            int reviewID, int memberID, int organizationID)
        {
            return ExecuteTable("dbo.usp_LSPro_PanelMemberReview_Get", cmd =>
            {
                AddInt(cmd, "@PanelReviewID", reviewID);
                AddInt(cmd, "@PanelMemberID", memberID);
                AddInt(cmd, "@OrganizationID", organizationID);
            });
        }

        public DataTable GetPanelMemberReviewList(int reviewID, int organizationID)
        {
            return ExecuteTable("dbo.usp_LSPro_PanelMemberReview_List", cmd =>
            {
                AddInt(cmd, "@PanelReviewID", reviewID);
                AddInt(cmd, "@OrganizationID", organizationID);
            });
        }

        // ---------------------------------------------------------
        // PANEL MEETING
        // ---------------------------------------------------------
        public int SavePanelMeeting(
            int meetingID, int reviewID, string meetingNumber,
            DateTime? meetingDate, string mode, string location,
            string link, string agenda, string minutes, string status,
            int organizationID, int userID)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(
                "dbo.usp_LSPro_PanelMeeting_Save", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                AddInt(cmd, "@PanelMeetingID", meetingID);
                AddInt(cmd, "@PanelReviewID", reviewID);
                AddText(cmd, "@MeetingNumber", meetingNumber,
                    SqlDbType.VarChar, 50);

                cmd.Parameters.Add("@MeetingDate", SqlDbType.DateTime).Value =
                    meetingDate.HasValue ? (object)meetingDate.Value : DBNull.Value;

                AddText(cmd, "@MeetingMode", mode, SqlDbType.VarChar, 30);
                AddText(cmd, "@MeetingLocation", location, SqlDbType.NVarChar, 300);
                AddText(cmd, "@MeetingLink", link, SqlDbType.NVarChar, 1000);
                AddText(cmd, "@Agenda", agenda);
                AddText(cmd, "@MeetingMinutes", minutes);
                AddText(cmd, "@MeetingStatus", status, SqlDbType.VarChar, 30);
                AddInt(cmd, "@OrganizationID", organizationID);
                AddInt(cmd, "@UserID", userID);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                        return Convert.ToInt32(dr["PanelMeetingID"]);
                }
            }

            return 0;
        }

        public DataTable GetPanelMeetings(int reviewID, int organizationID)
        {
            return ExecuteTable("dbo.usp_LSPro_PanelMeeting_List", cmd =>
            {
                AddInt(cmd, "@PanelReviewID", reviewID);
                AddInt(cmd, "@OrganizationID", organizationID);
            });
        }

        // ---------------------------------------------------------
        // PANEL DECISION
        // ---------------------------------------------------------
        public int SavePanelDecision(
            int decisionID, int reviewID, string decisionNumber,
            DateTime decisionDate, string decision, string remarks,
            string conditions, DateTime? validFrom, DateTime? validTo,
            string status, int organizationID, int userID)
        {
            return ExecuteSave("dbo.usp_LSPro_PanelDecision_Save", cmd =>
            {
                AddInt(cmd, "@PanelDecisionID", decisionID);
                AddInt(cmd, "@PanelReviewID", reviewID);
                AddText(cmd, "@DecisionNumber", decisionNumber,
                    SqlDbType.VarChar, 50);
                AddDate(cmd, "@DecisionDate", decisionDate);
                AddText(cmd, "@Decision", decision, SqlDbType.VarChar, 30);
                AddText(cmd, "@DecisionRemarks", remarks);
                AddText(cmd, "@Conditions", conditions);
                AddDate(cmd, "@ValidFrom", validFrom);
                AddDate(cmd, "@ValidTo", validTo);
                AddText(cmd, "@DecisionStatus", status, SqlDbType.VarChar, 30);
                AddInt(cmd, "@OrganizationID", organizationID);
                AddInt(cmd, "@UserID", userID);
            }, "PanelDecisionID");
        }

        public DataTable GetPanelDecisions(int reviewID, int organizationID)
        {
            return ExecuteTable("dbo.usp_LSPro_PanelDecision_List", cmd =>
            {
                AddInt(cmd, "@PanelReviewID", reviewID);
                AddInt(cmd, "@OrganizationID", organizationID);
            });
        }

        public int SaveDecisionCondition(
            int conditionID, int decisionID, string description,
            int? responsiblePerson, DateTime? targetDate,
            string status, DateTime? completionDate,
            string verificationRemarks, int organizationID, int userID)
        {
            return ExecuteSave("dbo.usp_LSPro_PanelDecisionCondition_Save", cmd =>
            {
                AddInt(cmd, "@DecisionConditionID", conditionID);
                AddInt(cmd, "@PanelDecisionID", decisionID);
                AddText(cmd, "@ConditionDescription", description);

                cmd.Parameters.Add("@ResponsiblePerson", SqlDbType.Int).Value =
                    responsiblePerson.HasValue
                        ? (object)responsiblePerson.Value : DBNull.Value;

                AddDate(cmd, "@TargetDate", targetDate);
                AddText(cmd, "@ConditionStatus", status, SqlDbType.VarChar, 30);
                AddDate(cmd, "@CompletionDate", completionDate);
                AddText(cmd, "@VerificationRemarks", verificationRemarks);
                AddInt(cmd, "@OrganizationID", organizationID);
                AddInt(cmd, "@UserID", userID);
            }, "DecisionConditionID");
        }

        public DataTable GetDecisionConditions(int decisionID, int organizationID)
        {
            return ExecuteTable("dbo.usp_LSPro_PanelDecisionCondition_List", cmd =>
            {
                AddInt(cmd, "@PanelDecisionID", decisionID);
                AddInt(cmd, "@OrganizationID", organizationID);
            });
        }
    }
}
