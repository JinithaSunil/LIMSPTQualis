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
    public partial class LSSM_AttendanceRegister : System.Web.UI.Page
    {
        private const string QualisName = "PT Qualis Indonesia";

        LSSM_AttendanceBLL objBLL = new LSSM_AttendanceBLL();

        private int PickerStage
        {
            get { return Request.QueryString["stage"] == "1" ? 1 : 2; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            int applicationId, planID;

            if (int.TryParse(Request.QueryString["id"], out applicationId))
            {
                int stage = ResolveStage(applicationId);
                if (stage == 0)
                {
                    HidePanels();
                    Alert("This application is not ready for the attendance register.");
                    return;
                }

                int found = new CM().GetPlanIdByApplication(applicationId, stage);
                if (found <= 0)
                {
                    HidePanels();
                    Alert("Please save the Stage " + stage + " audit plan first.");
                    return;
                }

                LoadRegister(found);
            }
            else if (int.TryParse(Request.QueryString["PlanID"], out planID))
                LoadRegister(planID);
            else
            {
                pnlMain.Visible = false;
                pnlPick.Visible = true;
                LoadPlans();
            }
        }

        #region Stage and status

        private int ResolveStage(int applicationId)
        {
            CM cm = new CM();
            if (cm.GetStepStatus(applicationId, 26, 27) > 0) return 2;
            if (cm.GetStepStatus(applicationId, 20, 21) > 0) return 1;
            return 0;
        }

        private int CurrentStatus(int applicationId, int stage)
        {
            CM cm = new CM();
            return stage == 1
                ? cm.GetStepStatus(applicationId, 20, 21)
                : cm.GetStepStatus(applicationId, 26, 27);
        }

        private bool LoadContext(int planID, out int assignmentId, out int applicationId)
        {
            assignmentId = 0;
            applicationId = 0;

            DataSet plan = new LSSM_AuditPlanBLL().LoadPlan(planID);
            if (plan.Tables.Count == 0 || plan.Tables[0].Rows.Count == 0) return false;

            assignmentId = Convert.ToInt32(plan.Tables[0].Rows[0]["AssignmentID"]);

            DataSet asg = new LSSM_AuditPlanBLL().LoadAssignment(assignmentId);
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

        #region Plan

        private void LoadPlans()
        {
            ddlPlan.DataSource = objBLL.GetPlans(PickerStage);
            ddlPlan.DataTextField = "PlanText";
            ddlPlan.DataValueField = "PlanID";
            ddlPlan.DataBind();
            ddlPlan.Items.Insert(0, new ListItem("-- Select Audit Plan --", "0"));
        }

        protected void ddlPlan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlPlan.SelectedIndex == 0) return;
            LoadRegister(Convert.ToInt32(ddlPlan.SelectedValue));
        }

        private static string Time(object o)
        {
            return Convert.IsDBNull(o) ? "" : ((TimeSpan)o).ToString(@"hh\.mm");
        }

        private void LoadRegister(int planID)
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

            int planStatus = stage == 1 ? 20 : 26;
            int current = CurrentStatus(applicationId, stage);

            if (current != planStatus && current != planStatus + 1)
            {
                HidePanels();
                Alert("This application is not at the Stage " + stage + " attendance register step.");
                return;
            }

            ViewState["PlanID"] = planID;
            ViewState["Stage"] = stage;
            ViewState["AssignmentID"] = assignmentId;
            ViewState["ApplicationID"] = applicationId;

            hfPlanID.Value = planID.ToString();
            pnlMain.Visible = true;
            pnlPick.Visible = false;
            lblTitle.Text = "Stage " + stage + " Audit Attendance Register";

            txtPlanNo.Text = p["PlanNo"].ToString();
            txtAssignmentNo.Text = p["AssignmentNo"].ToString();
            txtClient.Text = p["CompanyName"].ToString();
            txtAuditType.Text = LSSM_LetterFormat.TipeSertifikasi(stage, p["CertificationType"].ToString());
            txtStandard.Text = LSSM_LetterFormat.StandarAcuan(p["StandardCode"].ToString());

            DataTable rows = NewRowsTable();

            if (ds.Tables[2].Rows.Count > 0)
            {
                DataRow h = ds.Tables[2].Rows[0];
                hfSaved.Value = "1";
                txtAuditDate.Text = Convert.ToDateTime(h["AttendanceDate"]).ToString("yyyy-MM-dd");
                txtAuditTime.Text = h["AuditTime"].ToString();

                foreach (DataRow r in ds.Tables[3].Rows)
                    rows.Rows.Add(r["EmployeeName"].ToString(), r["Department"].ToString());
            }
            else
            {
                txtAuditDate.Text = Convert.ToDateTime(p["AuditStartDate"]).ToString("yyyy-MM-dd");

                string from = Time(p["DefaultFromTime"]);
                string to = Time(p["DefaultToTime"]);
                if (from != "")
                    txtAuditTime.Text = from + " - " + (to == "" ? "selesai" : to + " WIB");

                foreach (DataRow t in ds.Tables[1].Rows)
                {
                    string role = t["TeamRole"].ToString();
                    if (role == "Lead Auditor" || role == "Auditor" || role == "Auditor in Trainee" || role == "Technical Expert")
                        AddUnique(rows, t["EmployeeName"].ToString(), QualisName);
                }

                foreach (DataRow c in ds.Tables[4].Rows)
                    AddUnique(rows, c["EmployeeName"].ToString(), c["Department"].ToString());
            }

            if (rows.Rows.Count == 0) rows.Rows.Add("", "");

            ViewState["Rows"] = rows;
            BindRows();
        }

        private static void AddUnique(DataTable dt, string name, string department)
        {
            foreach (DataRow r in dt.Rows)
                if (string.Equals(r["Name"].ToString(), name, StringComparison.OrdinalIgnoreCase)) return;
            dt.Rows.Add(name, department);
        }

        #endregion

        #region Attendees grid

        private DataTable NewRowsTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Name");
            dt.Columns.Add("Department");
            return dt;
        }

        private void BindRows()
        {
            gvAttendance.DataSource = (DataTable)ViewState["Rows"];
            gvAttendance.DataBind();
        }

        private void ReadRows()
        {
            DataTable dt = NewRowsTable();
            foreach (GridViewRow row in gvAttendance.Rows)
                dt.Rows.Add(((TextBox)row.FindControl("txtName")).Text,
                            ((TextBox)row.FindControl("txtDepartment")).Text);
            ViewState["Rows"] = dt;
        }

        protected void btnAddRow_Click(object sender, EventArgs e)
        {
            ReadRows();
            ((DataTable)ViewState["Rows"]).Rows.Add("", "");
            BindRows();
        }

        protected void gvAttendance_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "DeleteRow") return;

            ReadRows();
            DataTable dt = (DataTable)ViewState["Rows"];
            int index = Convert.ToInt32(e.CommandArgument);
            if (index >= 0 && index < dt.Rows.Count) dt.Rows.RemoveAt(index);
            if (dt.Rows.Count == 0) dt.Rows.Add("", "");
            BindRows();
        }

        #endregion

        #region Save / Generate

        private string ValidateRegister()
        {
            if (ViewState["PlanID"] == null || ViewState["Stage"] == null ||
                ViewState["AssignmentID"] == null || ViewState["ApplicationID"] == null)
                return "Please open this page from the application list.";

            int stage = (int)ViewState["Stage"];
            int assignmentId = (int)ViewState["AssignmentID"];
            int applicationId = (int)ViewState["ApplicationID"];

            int planStatus = stage == 1 ? 20 : 26;
            int current = CurrentStatus(applicationId, stage);
            if (current != planStatus && current != planStatus + 1)
                return "This assignment is not at the Stage " + stage + " attendance register step.";

            DataSet asg = new LSSM_AuditPlanBLL().LoadAssignment(assignmentId);
            if (asg.Tables.Count == 0 || asg.Tables[0].Rows.Count == 0)
                return "The assignment was not found.";

            DateTime auditStart = Convert.ToDateTime(asg.Tables[0].Rows[0]["AuditStartDate"]).Date;
            DateTime auditEnd = Convert.ToDateTime(asg.Tables[0].Rows[0]["AuditEndDate"]).Date;

            DateTime date;
            if (!DateTime.TryParseExact(txtAuditDate.Text.Trim(), "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                return "Please enter a valid audit date.";

            if (date.Date < auditStart || date.Date > auditEnd)
                return "Audit date must be within the audit period (" +
                       auditStart.ToString("dd-MMM-yyyy") + " to " + auditEnd.ToString("dd-MMM-yyyy") + ").";

            if (txtAuditTime.Text.Trim() == "")
                return "Please enter the audit time.";

            int count = 0;
            int rowNo = 0;
            System.Collections.Generic.HashSet<string> seen = new System.Collections.Generic.HashSet<string>();

            foreach (DataRow dr in ((DataTable)ViewState["Rows"]).Rows)
            {
                rowNo++;
                string name = dr["Name"].ToString().Trim();
                string dept = dr["Department"].ToString().Trim();

                if (name == "" && dept == "") continue;

                if (name == "")
                    return "Row " + rowNo + ": please enter the name.";

                if (dept == "")
                    return "Row " + rowNo + ": please enter the department / position.";

                if (!seen.Add(name.ToLowerInvariant()))
                    return "Row " + rowNo + ": " + name + " is already added.";

                count++;
            }

            if (count == 0)
                return "Please add at least one attendee.";

            return "";
        }

        private bool SaveRegister(string status)
        {
            try
            {
                ReadRows();

                string error = ValidateRegister();
                if (error != "")
                {
                    Alert(error);
                    return false;
                }

                LSSM_Attendance_Class obj = new LSSM_Attendance_Class();
                int planID;
                int.TryParse(hfPlanID.Value, out planID);

                obj.PlanID = planID;
                obj.AttendanceDate = DateTime.ParseExact(txtAuditDate.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture);
                obj.AuditTime = txtAuditTime.Text.Trim();
                obj.Status = status;
                obj.CreatedBy = Convert.ToInt32(Session["UserID"]);

                foreach (DataRow dr in ((DataTable)ViewState["Rows"]).Rows)
                {
                    string name = dr["Name"].ToString().Trim();
                    string dept = dr["Department"].ToString().Trim();
                    if (name == "" && dept == "") continue;

                    obj.Rows.Add(new LSSM_AttendanceRow_Class
                    {
                        EmployeeName = name,
                        Department = dept
                    });
                }

                objBLL.Save(obj);
                hfSaved.Value = "1";

                UpdateStatuses((int)ViewState["AssignmentID"], (int)ViewState["ApplicationID"], (int)ViewState["Stage"]);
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

        private void UpdateStatuses(int assignmentId, int applicationId, int stage)
        {
            int target = stage == 1 ? 21 : 27;
            int open = target - 1;
            CM cm = new CM();

            if (cm.GetStepStatus(applicationId, open) == open)
                cm.UpdateAuditAssignmentStatus(assignmentId, target);

            if (cm.GetApplicationStatus(applicationId) < target)
                cm.UpdateApplicationStatus(applicationId, target);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!SaveRegister("Completed")) return;

            ScriptManager.RegisterStartupScript(this, GetType(), "saved",
                "alert('Attendance register saved successfully');window.open('LSSM_GenerateAttendance.aspx?PlanID="
                + hfPlanID.Value + "');", true);
        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            if (hfSaved.Value != "1")
            {
                Alert("Please save the attendance register before generating it.");
                return;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "att",
                "window.open('LSSM_GenerateAttendance.aspx?PlanID=" + hfPlanID.Value + "');", true);
        }

        protected void btnNext_Click(object sender, EventArgs e)
        {
            if (SaveRegister("Completed"))
                Response.Redirect("LSSM_S2_Declaration.aspx?PlanID=" + hfPlanID.Value);
        }

        private void Alert(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                "alert('" + message.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ") + "');", true);
        }

        #endregion
    }
}