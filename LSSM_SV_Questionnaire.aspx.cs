using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using LIMS.BLL;
using LIMS.DAL;
using LIMS.Models;

namespace LIMS
{
    public partial class LSSM_SV_Questionnaire : System.Web.UI.Page
    {
        private const int AuditStage = 6;
        private const string KeyGeneral = "QA";
        private const string KeyAudit = "QB";

        private static readonly int[] ReadyStatuses = { 38, 39 };

        LSSM_QuestionnaireBLL objBLL = new LSSM_QuestionnaireBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            int applicationId, planID;

            if (int.TryParse(Request.QueryString["id"], out applicationId))
            {
                if (!IsReady(applicationId))
                {
                    HidePanels();
                    Alert("This application is not ready for the questionnaire.");
                    return;
                }

                int found = new CM().GetPlanIdByApplication(applicationId, AuditStage);
                if (found <= 0)
                {
                    HidePanels();
                    Alert("Please save the Surveillance audit plan first.");
                    return;
                }

                LoadQuestionnaire(found);
            }
            else if (int.TryParse(Request.QueryString["PlanID"], out planID))
                LoadQuestionnaire(planID);
            else
            {
                pnlMain.Visible = false;
                pnlPick.Visible = true;
                ddlPlan.DataSource = objBLL.GetPlans(AuditStage);
                ddlPlan.DataTextField = "PlanText";
                ddlPlan.DataValueField = "PlanID";
                ddlPlan.DataBind();
                ddlPlan.Items.Insert(0, new ListItem("-- Select Audit Plan --", "0"));
            }
        }

        #region Status

        private bool IsReady(int applicationId)
        {
            int status = new CM().GetApplicationStatus(applicationId);
            return Array.IndexOf(ReadyStatuses, status) >= 0;
        }

        private bool LoadContext(int planID, out int assignmentId, out int applicationId)
        {
            assignmentId = 0;
            applicationId = 0;

            LSSM_AuditPlanBLL planBll = new LSSM_AuditPlanBLL();
            DataSet plan = planBll.LoadPlan(planID);
            if (plan.Tables.Count == 0 || plan.Tables[0].Rows.Count == 0) return false;

            assignmentId = Convert.ToInt32(plan.Tables[0].Rows[0]["AssignmentID"]);

            DataSet asg = planBll.LoadAssignment(assignmentId);
            if (asg.Tables.Count == 0 || asg.Tables[0].Rows.Count == 0) return false;

            applicationId = Convert.ToInt32(asg.Tables[0].Rows[0]["ApplicationID"]);
            return true;
        }

        private void HidePanels()
        {
            pnlMain.Visible = false;
            pnlPick.Visible = false;
        }

        #endregion

        protected void ddlPlan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlPlan.SelectedIndex == 0) return;
            LoadQuestionnaire(Convert.ToInt32(ddlPlan.SelectedValue));
        }

        #region Helpers

        private static int ToInt(string s) { int i; int.TryParse(s, out i); return i; }

        private static string Date(object o) { return Convert.ToDateTime(o).ToString("yyyy-MM-dd"); }

        private static DataTable NewQuestionTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("QuestionID");
            dt.Columns.Add("Section");
            dt.Columns.Add("SequenceNo");
            dt.Columns.Add("Question");
            dt.Columns.Add("Score");
            dt.Columns.Add("Remarks");
            return dt;
        }

        #endregion

        #region Load

        private void LoadQuestionnaire(int planID)
        {
            DataSet ds = objBLL.Load(planID);
            if (ds.Tables[0].Rows.Count == 0)
            {
                HidePanels();
                Alert("Audit plan not found.");
                return;
            }

            DataRow p = ds.Tables[0].Rows[0];
            int stage = Convert.ToInt32(p["AuditStage"]);

            int assignmentId, applicationId;
            if (!LoadContext(planID, out assignmentId, out applicationId))
            {
                HidePanels();
                Alert("The assignment of this plan was not found.");
                return;
            }

            if (stage != AuditStage)
            {
                HidePanels();
                Alert("The questionnaire is only available for Surveillance audits.");
                return;
            }

            if (!IsReady(applicationId))
            {
                HidePanels();
                Alert("This application is not at the Surveillance questionnaire step.");
                return;
            }

            ViewState["AssignmentID"] = assignmentId;
            ViewState["ApplicationID"] = applicationId;

            hfPlanID.Value = planID.ToString();
            pnlMain.Visible = true;
            pnlPick.Visible = false;

            txtPlanNo.Text = p["PlanNo"].ToString();
            txtAssignmentNo.Text = p["AssignmentNo"].ToString();
            txtClient.Text = p["CompanyName"].ToString();

            if (ds.Tables[1].Rows.Count > 0)
            {
                DataRow h = ds.Tables[1].Rows[0];
                hfQuestionnaireID.Value = h["QuestionnaireID"].ToString();
                hfSaved.Value = "1";
                txtRespondent.Text = h["RespondentName"].ToString();
                txtDate.Text = Date(h["QuestionnaireDate"]);
                txtSuggestions.Text = h["Suggestions"].ToString();
            }
            else
            {
                txtRespondent.Text = p["ClientRepresentative"].ToString();
                txtDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            }

            DataTable a = NewQuestionTable();
            DataTable b = NewQuestionTable();

            foreach (DataRow q in ds.Tables[2].Rows)
            {
                DataTable target = q["Section"].ToString() == "A" ? a : b;
                target.Rows.Add(q["QuestionID"].ToString(), q["Section"].ToString(), q["SequenceNo"].ToString(),
                                q["QuestionText"].ToString(),
                                Convert.IsDBNull(q["Score"]) ? "" : q["Score"].ToString(),
                                q["Remarks"].ToString());
            }

            ViewState[KeyGeneral] = a;
            ViewState[KeyAudit] = b;
            BindGrids();
        }

        #endregion

        #region Grids

        private void BindGrids()
        {
            gvGeneral.DataSource = (DataTable)ViewState[KeyGeneral];
            gvGeneral.DataBind();
            gvAudit.DataSource = (DataTable)ViewState[KeyAudit];
            gvAudit.DataBind();
        }

        protected void gvQuestions_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;

            DataRowView drv = (DataRowView)e.Row.DataItem;
            RadioButtonList rbl = (RadioButtonList)e.Row.FindControl("rblScore");

            ListItem item = rbl.Items.FindByValue(Convert.ToString(drv["Score"]));
            if (item != null) item.Selected = true;
        }

        private void ReadGrid(GridView gv, string key)
        {
            DataTable dt = (DataTable)ViewState[key];
            for (int i = 0; i < gv.Rows.Count && i < dt.Rows.Count; i++)
            {
                dt.Rows[i]["Score"] = ((RadioButtonList)gv.Rows[i].FindControl("rblScore")).SelectedValue;
                dt.Rows[i]["Remarks"] = ((TextBox)gv.Rows[i].FindControl("txtRemarks")).Text;
            }
        }

        #endregion

        #region Save / Generate

        private string ValidateQuestionnaire()
        {
            if (ViewState["AssignmentID"] == null || ViewState["ApplicationID"] == null)
                return "Please open this page from the application list.";

            int applicationId = (int)ViewState["ApplicationID"];

            if (!IsReady(applicationId))
                return "This application is not at the Surveillance questionnaire step.";

            if (txtRespondent.Text.Trim() == "")
                return "Please enter the respondent name.";

            DateTime date;
            if (!DateTime.TryParseExact(txtDate.Text.Trim(), "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                return "Please enter a valid questionnaire date.";

            DataTable a = (DataTable)ViewState[KeyGeneral];
            DataTable b = (DataTable)ViewState[KeyAudit];

            if (a == null || b == null)
                return "The questions were not loaded.";

            foreach (DataRow r in a.Rows)
                if (r["Score"].ToString().Trim() == "")
                    return "Please score question A" + r["SequenceNo"] + ".";

            foreach (DataRow r in b.Rows)
                if (r["Score"].ToString().Trim() == "")
                    return "Please score question B" + r["SequenceNo"] + ".";

            return "";
        }

        private bool SaveQuestionnaire()
        {
            try
            {
                ReadGrid(gvGeneral, KeyGeneral);
                ReadGrid(gvAudit, KeyAudit);

                string error = ValidateQuestionnaire();
                if (error != "")
                {
                    Alert(error);
                    return false;
                }

                DateTime date = DateTime.ParseExact(txtDate.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture);

                LSSM_Questionnaire_Class obj = new LSSM_Questionnaire_Class();
                obj.QuestionnaireID = ToInt(hfQuestionnaireID.Value);
                obj.PlanID = ToInt(hfPlanID.Value);
                obj.AuditStage = AuditStage;
                obj.RespondentName = txtRespondent.Text.Trim();
                obj.CompanyName = txtClient.Text;
                obj.QuestionnaireDate = date;
                obj.Suggestions = txtSuggestions.Text.Trim();
                obj.Status = "Completed";
                obj.CreatedBy = Convert.ToInt32(Session["UserID"]);

                foreach (string key in new[] { KeyGeneral, KeyAudit })
                    foreach (DataRow r in ((DataTable)ViewState[key]).Rows)
                        obj.Answers.Add(new LSSM_QuestionnaireAnswer_Class
                        {
                            QuestionID = ToInt(r["QuestionID"].ToString()),
                            Section = r["Section"].ToString(),
                            SequenceNo = ToInt(r["SequenceNo"].ToString()),
                            QuestionText = r["Question"].ToString(),
                            Score = ToInt(r["Score"].ToString()),
                            Remarks = r["Remarks"].ToString().Trim()
                        });

                hfQuestionnaireID.Value = objBLL.Save(obj).ToString();
                hfSaved.Value = "1";

                UpdateStatuses((int)ViewState["AssignmentID"], (int)ViewState["ApplicationID"]);
                return true;
            }
            catch (ApplicationException ex)
            {
                Alert(ex.Message);
            }
            catch (FormatException)
            {
                Alert("Please enter a valid date.");
            }
            return false;
        }

        private void UpdateStatuses(int assignmentId, int applicationId)
        {
            int target = 39;
            int open = 38;
            CM cm = new CM();

            if (cm.GetApplicationStatus(applicationId) >= open)
                cm.UpdateAuditAssignmentStatus(assignmentId, target);

            if (cm.GetApplicationStatus(applicationId) < target)
                cm.UpdateApplicationStatus(applicationId, target);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!SaveQuestionnaire()) return;

            ScriptManager.RegisterStartupScript(this, GetType(), "saved",
                "alert('Questionnaire saved successfully');window.open('LSSM_GenerateQuestionnaire.aspx?id="
                + hfQuestionnaireID.Value + "');", true);
        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            if (hfSaved.Value != "1")
            {
                Alert("Please save the questionnaire before generating it.");
                return;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "qs",
                "window.open('LSSM_GenerateQuestionnaire.aspx?id=" + hfQuestionnaireID.Value + "');", true);
        }

        private void Alert(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                "alert('" + message.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ") + "');", true);
        }

        #endregion
    }
}