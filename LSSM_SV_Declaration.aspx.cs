//using System;
//using System.Data;
//using System.Globalization;
//using System.Web.UI;
//using System.Web.UI.WebControls;
//using LIMS.BLL;
//using LIMS.Models;

//namespace LIMS
//{
//    /// <summary>
//    /// Stage 6 = Surveillance Impartiality and Confidentiality Declarations (TSQ-QMS-FM-027).
//    /// Same BLL / DAL / model as Stage I and II.
//    /// Open as: LSSM_SV_Declaration.aspx?PlanID={PlanID}
//    /// </summary>
//    public partial class LSSM_SV_Declaration : System.Web.UI.Page
//    {
//        private const int AuditStage = 6;

//        LSSM_DeclarationBLL objBLL = new LSSM_DeclarationBLL();

//        protected void Page_Load(object sender, EventArgs e)
//        {
//            if (IsPostBack) return;

//            int planID;
//            if (int.TryParse(Request.QueryString["PlanID"], out planID))
//                LoadDeclaration(planID);
//            else
//            {
//                pnlMain.Visible = false;
//                pnlPick.Visible = true;
//                ddlPlan.DataSource = objBLL.GetPlans(AuditStage);
//                ddlPlan.DataTextField = "PlanText";
//                ddlPlan.DataValueField = "PlanID";
//                ddlPlan.DataBind();
//                ddlPlan.Items.Insert(0, new ListItem("-- Select Audit Plan --", "0"));
//            }
//        }

//        protected void ddlPlan_SelectedIndexChanged(object sender, EventArgs e)
//        {
//            if (ddlPlan.SelectedIndex == 0) return;
//            LoadDeclaration(Convert.ToInt32(ddlPlan.SelectedValue));
//        }

//        private static string Date(object o) { return Convert.ToDateTime(o).ToString("yyyy-MM-dd"); }

//        private void LoadDeclaration(int planID)
//        {
//            DataSet ds = objBLL.Load(planID);
//            if (ds.Tables[0].Rows.Count == 0)
//            {
//                pnlMain.Visible = false;
//                pnlPick.Visible = false;
//                Alert("Audit plan not found.");
//                return;
//            }

//            DataRow p = ds.Tables[0].Rows[0];
//            int stage = Convert.ToInt32(p["AuditStage"]);   // stage comes from the assignment

//            // Stage I / II plans belong to the other page
//            if (stage != AuditStage)
//            {
//                Response.Redirect("LSSM_Declaration.aspx?PlanID=" + planID);
//                return;
//            }

//            string start = Date(p["AuditStartDate"]);

//            hfPlanID.Value = planID.ToString();
//            pnlMain.Visible = true;
//            pnlPick.Visible = false;

//            txtPlanNo.Text = p["PlanNo"].ToString();
//            txtAssignmentNo.Text = p["AssignmentNo"].ToString();
//            txtClient.Text = p["CompanyName"].ToString();
//            txtAllDate.Text = start;

//            DataTable rows = new DataTable();
//            rows.Columns.Add("EmployeeID");
//            rows.Columns.Add("Name");
//            rows.Columns.Add("Role");
//            rows.Columns.Add("Seq");
//            rows.Columns.Add("Date");

//            foreach (DataRow m in ds.Tables[1].Rows)
//            {
//                bool saved = !Convert.IsDBNull(m["DeclarationDate"]);
//                if (saved) hfSaved.Value = "1";
//                rows.Rows.Add(m["EmployeeID"].ToString(), m["EmployeeName"].ToString(), m["TeamRole"].ToString(),
//                              m["SequenceNo"].ToString(), saved ? Date(m["DeclarationDate"]) : start);
//            }

//            ViewState["Rows"] = rows;
//            BindRows();
//        }

//        private void BindRows()
//        {
//            gvMembers.DataSource = (DataTable)ViewState["Rows"];
//            gvMembers.DataBind();
//        }

//        private void ReadDates()
//        {
//            DataTable dt = (DataTable)ViewState["Rows"];
//            for (int i = 0; i < gvMembers.Rows.Count && i < dt.Rows.Count; i++)
//                dt.Rows[i]["Date"] = ((TextBox)gvMembers.Rows[i].FindControl("txtDate")).Text;
//        }

//        protected void btnApplyAll_Click(object sender, EventArgs e)
//        {
//            ReadDates();
//            foreach (DataRow r in ((DataTable)ViewState["Rows"]).Rows)
//                r["Date"] = txtAllDate.Text;
//            BindRows();
//        }

//        protected void btnSave_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                ReadDates();

//                LSSM_Declaration_Class obj = new LSSM_Declaration_Class();
//                obj.PlanID = Convert.ToInt32(hfPlanID.Value);
//                obj.CreatedBy = Convert.ToInt32(Session["UserID"]);

//                foreach (DataRow r in ((DataTable)ViewState["Rows"]).Rows)
//                {
//                    DateTime d;
//                    if (!DateTime.TryParseExact(r["Date"].ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
//                        throw new ApplicationException("Please enter the date for " + r["Name"] + ".");

//                    obj.Rows.Add(new LSSM_DeclarationRow_Class
//                    {
//                        EmployeeID = Convert.ToInt32(r["EmployeeID"]),
//                        TeamRole = r["Role"].ToString(),
//                        SequenceNo = Convert.ToInt32(r["Seq"]),
//                        DeclarationDate = d
//                    });
//                }

//                objBLL.Save(obj);
//                hfSaved.Value = "1";
//                Alert("Declarations saved successfully");
//            }
//            catch (ApplicationException ex)
//            {
//                Alert(ex.Message);
//            }
//        }

//        protected void btnGenerate_Click(object sender, EventArgs e)
//        {
//            if (hfSaved.Value != "1")
//            {
//                Alert("Please save the declarations before generating them.");
//                return;
//            }
//            ScriptManager.RegisterStartupScript(this, GetType(), "dec",
//                "window.open('LSSM_GenerateDeclaration.aspx?PlanID=" + hfPlanID.Value + "');", true);
//        }

//        private void Alert(string message)
//        {
//            ScriptManager.RegisterStartupScript(this, GetType(), "msg",
//                "alert('" + message.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ") + "');", true);
//        }
//    }
//}

using System;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using LIMS.BLL;
using LIMS.DAL;
using LIMS.Models;

namespace LIMS
{
    public partial class LSSM_SV_Declaration : System.Web.UI.Page
    {
        private const int AuditStage = 6;

        LSSM_DeclarationBLL objBLL = new LSSM_DeclarationBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            int applicationId, planID;

            if (int.TryParse(Request.QueryString["id"], out applicationId))
            {
                if (!IsReady(applicationId))
                {
                    HidePanels();
                    Alert("This application is not ready for the declarations.");
                    return;
                }

                int found = new CM().GetPlanIdByApplication(applicationId, AuditStage);
                if (found <= 0)
                {
                    HidePanels();
                    Alert("Please save the Surveillance audit plan first.");
                    return;
                }

                LoadDeclaration(found);
            }
            else if (int.TryParse(Request.QueryString["PlanID"], out planID))
                LoadDeclaration(planID);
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
            return status >= 36 && status <= 37;
        }

        private int CurrentStatus(int applicationId)
        {
            return new CM().GetApplicationStatus(applicationId);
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
            LoadDeclaration(Convert.ToInt32(ddlPlan.SelectedValue));
        }

        private static string Date(object o) { return Convert.ToDateTime(o).ToString("yyyy-MM-dd"); }

        private void LoadDeclaration(int planID)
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
                Alert("This plan does not belong to the Surveillance audit stage.");
                return;
            }

            int current = CurrentStatus(applicationId);
            if (current != 36 && current != 37)
            {
                HidePanels();
                Alert("This application is not at the Surveillance declaration step.");
                return;
            }

            ViewState["AssignmentID"] = assignmentId;
            ViewState["ApplicationID"] = applicationId;

            string start = Date(p["AuditStartDate"]);

            hfPlanID.Value = planID.ToString();
            pnlMain.Visible = true;
            pnlPick.Visible = false;
            lblTitle.Text = "Surveillance Impartiality and Confidentiality Declarations";

            txtPlanNo.Text = p["PlanNo"].ToString();
            txtAssignmentNo.Text = p["AssignmentNo"].ToString();
            txtClient.Text = p["CompanyName"].ToString();
            txtAllDate.Text = start;

            DataTable rows = new DataTable();
            rows.Columns.Add("EmployeeID");
            rows.Columns.Add("Name");
            rows.Columns.Add("Role");
            rows.Columns.Add("Seq");
            rows.Columns.Add("Date");

            foreach (DataRow m in ds.Tables[1].Rows)
            {
                bool saved = !Convert.IsDBNull(m["DeclarationDate"]);
                if (saved) hfSaved.Value = "1";
                rows.Rows.Add(m["EmployeeID"].ToString(), m["EmployeeName"].ToString(), m["TeamRole"].ToString(),
                              m["SequenceNo"].ToString(), saved ? Date(m["DeclarationDate"]) : start);
            }

            ViewState["Rows"] = rows;
            BindRows();
        }

        private void BindRows()
        {
            gvMembers.DataSource = (DataTable)ViewState["Rows"];
            gvMembers.DataBind();
        }

        private void ReadDates()
        {
            DataTable dt = (DataTable)ViewState["Rows"];
            for (int i = 0; i < gvMembers.Rows.Count && i < dt.Rows.Count; i++)
                dt.Rows[i]["Date"] = ((TextBox)gvMembers.Rows[i].FindControl("txtDate")).Text;
        }

        protected void btnApplyAll_Click(object sender, EventArgs e)
        {
            ReadDates();
            foreach (DataRow r in ((DataTable)ViewState["Rows"]).Rows)
                r["Date"] = txtAllDate.Text;
            BindRows();
        }

        private string ValidateDeclaration()
        {
            if (ViewState["AssignmentID"] == null || ViewState["ApplicationID"] == null ||
                ViewState["Rows"] == null)
                return "Please open this page from the application list.";

            int applicationId = (int)ViewState["ApplicationID"];
            int assignmentId = (int)ViewState["AssignmentID"];

            int current = CurrentStatus(applicationId);
            if (current != 36 && current != 37)
                return "This assignment is not at the Surveillance declaration step.";

            DataSet asg = new LSSM_AuditPlanBLL().LoadAssignment(assignmentId);
            if (asg.Tables.Count == 0 || asg.Tables[0].Rows.Count == 0)
                return "The assignment was not found.";

            DateTime auditStart = Convert.ToDateTime(asg.Tables[0].Rows[0]["AuditStartDate"]).Date;
            DateTime auditEnd = Convert.ToDateTime(asg.Tables[0].Rows[0]["AuditEndDate"]).Date;

            DataTable rows = (DataTable)ViewState["Rows"];
            if (rows.Rows.Count == 0)
                return "There are no team members to declare.";

            foreach (DataRow r in rows.Rows)
            {
                DateTime d;
                if (!DateTime.TryParseExact(r["Date"].ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out d))
                    return "Please enter a valid date for " + r["Name"] + ".";

                if (d.Date < auditStart || d.Date > auditEnd)
                    return "Date for " + r["Name"] + " must be within the audit period (" +
                           auditStart.ToString("dd-MMM-yyyy") + " to " + auditEnd.ToString("dd-MMM-yyyy") + ").";
            }

            return "";
        }

        private bool SaveDeclarations()
        {
            try
            {
                ReadDates();

                string error = ValidateDeclaration();
                if (error != "")
                {
                    Alert(error);
                    return false;
                }

                LSSM_Declaration_Class obj = new LSSM_Declaration_Class();
                obj.PlanID = Convert.ToInt32(hfPlanID.Value);
                obj.CreatedBy = Convert.ToInt32(Session["UserID"]);

                foreach (DataRow r in ((DataTable)ViewState["Rows"]).Rows)
                {
                    obj.Rows.Add(new LSSM_DeclarationRow_Class
                    {
                        EmployeeID = Convert.ToInt32(r["EmployeeID"]),
                        TeamRole = r["Role"].ToString(),
                        SequenceNo = Convert.ToInt32(r["Seq"]),
                        DeclarationDate = DateTime.ParseExact(r["Date"].ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture)
                    });
                }

                objBLL.Save(obj);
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
                Alert("Please enter valid dates.");
            }
            return false;
        }

        private void UpdateStatuses(int assignmentId, int applicationId)
        {
            int target = 37;
            int open = 36;
            CM cm = new CM();

            if (cm.GetApplicationStatus(applicationId) >= open)
                cm.UpdateAuditAssignmentStatus(assignmentId, target);

            if (cm.GetApplicationStatus(applicationId) < target)
                cm.UpdateApplicationStatus(applicationId, target);
        }

        private string OpenAllScript()
        {
            StringBuilder sb = new StringBuilder();
            foreach (DataRow r in ((DataTable)ViewState["Rows"]).Rows)
                sb.Append("window.open('LSSM_GenerateDeclaration.aspx?PlanID=" + hfPlanID.Value +
                          "&EmployeeID=" + r["EmployeeID"] + "');");
            return sb.ToString();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!SaveDeclarations()) return;

            ScriptManager.RegisterStartupScript(this, GetType(), "saved",
                "alert('Declarations saved successfully');" + OpenAllScript(), true);
        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            if (hfSaved.Value != "1")
            {
                Alert("Please save the declarations before generating them.");
                return;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "dec", OpenAllScript(), true);
        }

        protected void gvMembers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "GenerateOne") return;

            if (hfSaved.Value != "1")
            {
                Alert("Please save the declarations before generating them.");
                return;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "one",
                "window.open('LSSM_GenerateDeclaration.aspx?PlanID=" + hfPlanID.Value +
                "&EmployeeID=" + e.CommandArgument + "');", true);
        }

        private void Alert(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                "alert('" + message.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ") + "');", true);
        }
    }
}