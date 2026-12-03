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
//    /// Stage 6 = Surveillance Audit Attendance Register. Same BLL / DAL / model as Stage I and II.
//    /// Open as: LSSM_SV_AttendanceRegister.aspx?PlanID={PlanID}
//    /// </summary>
//    public partial class LSSM_SV_AttendanceRegister : System.Web.UI.Page
//    {
//        private const string QualisName = "PT Qualis Indonesia";
//        private const int AuditStage = 6;

//        // page that comes after the attendance register (Declaration) - change when the Surveillance one exists
//        private const string NextPage = "LSSM_SV_Declaration.aspx";

//        LSSM_AttendanceBLL objBLL = new LSSM_AttendanceBLL();

//        protected void Page_Load(object sender, EventArgs e)
//        {
//            if (IsPostBack) return;

//            int planID;
//            if (int.TryParse(Request.QueryString["PlanID"], out planID))
//                LoadRegister(planID);
//            else
//            {
//                pnlMain.Visible = false;
//                pnlPick.Visible = true;
//                LoadPlans();
//            }
//        }

//        #region Plan

//        private void LoadPlans()
//        {
//            ddlPlan.DataSource = objBLL.GetPlans(AuditStage);
//            ddlPlan.DataTextField = "PlanText";
//            ddlPlan.DataValueField = "PlanID";
//            ddlPlan.DataBind();
//            ddlPlan.Items.Insert(0, new ListItem("-- Select Audit Plan --", "0"));
//        }

//        protected void ddlPlan_SelectedIndexChanged(object sender, EventArgs e)
//        {
//            if (ddlPlan.SelectedIndex == 0) return;
//            LoadRegister(Convert.ToInt32(ddlPlan.SelectedValue));
//        }

//        private static string Time(object o)
//        {
//            return Convert.IsDBNull(o) ? "" : ((TimeSpan)o).ToString(@"hh\.mm");
//        }

//        // form is in English: "Surveillance and Scope Extension"
//        private static string AuditTypeText(string certificationType)
//        {
//            return certificationType == "Surveillance + Scope Extension"
//                ? "Surveillance and Scope Extension"
//                : "Surveillance";
//        }

//        // "June 16-17, 2025"
//        private static string EnglishRange(DateTime s, DateTime e)
//        {
//            CultureInfo en = new CultureInfo("en-US");
//            if (s.Date == e.Date) return s.ToString("MMMM d, yyyy", en);
//            if (s.Month == e.Month && s.Year == e.Year)
//                return s.ToString("MMMM d", en) + "-" + e.Day + ", " + e.Year;
//            return s.ToString("MMMM d, yyyy", en) + " - " + e.ToString("MMMM d, yyyy", en);
//        }

//        private void LoadRegister(int planID)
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
//                Response.Redirect("LSSM_AttendanceRegister.aspx?PlanID=" + planID);
//                return;
//            }

//            hfPlanID.Value = planID.ToString();
//            pnlMain.Visible = true;
//            pnlPick.Visible = false;

//            txtPlanNo.Text = p["PlanNo"].ToString();
//            txtAssignmentNo.Text = p["AssignmentNo"].ToString();
//            txtClient.Text = p["CompanyName"].ToString();
//            txtAuditType.Text = AuditTypeText(p["CertificationType"].ToString());
//            txtStandard.Text = LSSM_LetterFormat.StandarAcuan(p["StandardCode"].ToString());

//            DateTime start = Convert.ToDateTime(p["AuditStartDate"]);
//            DateTime end = p.Table.Columns.Contains("AuditEndDate") && !Convert.IsDBNull(p["AuditEndDate"])
//                ? Convert.ToDateTime(p["AuditEndDate"]) : start;
//            txtAuditPeriod.Text = EnglishRange(start, end);

//            DataTable rows = NewRowsTable();

//            if (ds.Tables[2].Rows.Count > 0)
//            {
//                // already saved
//                DataRow h = ds.Tables[2].Rows[0];
//                hfSaved.Value = "1";
//                txtAuditDate.Text = Convert.ToDateTime(h["AttendanceDate"]).ToString("yyyy-MM-dd");
//                txtAuditTime.Text = h["AuditTime"].ToString();

//                foreach (DataRow r in ds.Tables[3].Rows)
//                    rows.Rows.Add(r["EmployeeName"].ToString(), r["Department"].ToString());
//            }
//            else
//            {
//                // new: date/time from the plan, auditors from the team, client people from the earlier register
//                txtAuditDate.Text = start.ToString("yyyy-MM-dd");

//                string from = Time(p["DefaultFromTime"]);
//                string to = Time(p["DefaultToTime"]);
//                if (from != "")
//                    txtAuditTime.Text = from + " - " + (to == "" ? "selesai" : to + " WIB");

//                foreach (DataRow t in ds.Tables[1].Rows)
//                {
//                    string role = t["TeamRole"].ToString();
//                    if (role == "Lead Auditor" || role == "Auditor" || role == "Auditor in Trainee" || role == "Technical Expert")
//                        AddUnique(rows, t["EmployeeName"].ToString(), QualisName);
//                }

//                foreach (DataRow c in ds.Tables[4].Rows)
//                    AddUnique(rows, c["EmployeeName"].ToString(), c["Department"].ToString());
//            }

//            if (rows.Rows.Count == 0) rows.Rows.Add("", "");

//            ViewState["Rows"] = rows;
//            BindRows();
//        }

//        private static void AddUnique(DataTable dt, string name, string department)
//        {
//            foreach (DataRow r in dt.Rows)
//                if (string.Equals(r["Name"].ToString(), name, StringComparison.OrdinalIgnoreCase)) return;
//            dt.Rows.Add(name, department);
//        }

//        #endregion

//        #region Attendees grid

//        private DataTable NewRowsTable()
//        {
//            DataTable dt = new DataTable();
//            dt.Columns.Add("Name");
//            dt.Columns.Add("Department");
//            return dt;
//        }

//        private void BindRows()
//        {
//            gvAttendance.DataSource = (DataTable)ViewState["Rows"];
//            gvAttendance.DataBind();
//        }

//        private void ReadRows()
//        {
//            DataTable dt = NewRowsTable();
//            foreach (GridViewRow row in gvAttendance.Rows)
//                dt.Rows.Add(((TextBox)row.FindControl("txtName")).Text,
//                            ((TextBox)row.FindControl("txtDepartment")).Text);
//            ViewState["Rows"] = dt;
//        }

//        protected void btnAddRow_Click(object sender, EventArgs e)
//        {
//            ReadRows();
//            ((DataTable)ViewState["Rows"]).Rows.Add("", "");
//            BindRows();
//        }

//        protected void gvAttendance_RowCommand(object sender, GridViewCommandEventArgs e)
//        {
//            if (e.CommandName != "DeleteRow") return;

//            ReadRows();
//            DataTable dt = (DataTable)ViewState["Rows"];
//            int index = Convert.ToInt32(e.CommandArgument);
//            if (index >= 0 && index < dt.Rows.Count) dt.Rows.RemoveAt(index);
//            if (dt.Rows.Count == 0) dt.Rows.Add("", "");
//            BindRows();
//        }

//        #endregion

//        #region Save / Generate

//        private bool SaveRegister(string status)
//        {
//            try
//            {
//                ReadRows();

//                LSSM_Attendance_Class obj = new LSSM_Attendance_Class();
//                int planID;
//                int.TryParse(hfPlanID.Value, out planID);

//                obj.PlanID = planID;
//                obj.AttendanceDate = Convert.ToDateTime(txtAuditDate.Text);
//                obj.AuditTime = txtAuditTime.Text.Trim();
//                obj.Status = status;
//                obj.CreatedBy = Convert.ToInt32(Session["UserID"]);

//                foreach (DataRow dr in ((DataTable)ViewState["Rows"]).Rows)
//                    obj.Rows.Add(new LSSM_AttendanceRow_Class
//                    {
//                        EmployeeName = dr["Name"].ToString().Trim(),
//                        Department = dr["Department"].ToString().Trim()
//                    });

//                objBLL.Save(obj);
//                hfSaved.Value = "1";
//                Alert("Attendance register saved successfully");
//                return true;
//            }
//            catch (ApplicationException ex)
//            {
//                Alert(ex.Message);
//            }
//            catch (FormatException)
//            {
//                Alert("Please enter the date.");
//            }
//            return false;
//        }

//        protected void btnSave_Click(object sender, EventArgs e) { SaveRegister("Draft"); }

//        protected void btnGenerate_Click(object sender, EventArgs e)
//        {
//            if (hfSaved.Value != "1")
//            {
//                Alert("Please save the attendance register before generating it.");
//                return;
//            }
//            ScriptManager.RegisterStartupScript(this, GetType(), "att",
//                "window.open('LSSM_GenerateAttendance.aspx?PlanID=" + hfPlanID.Value + "');", true);
//        }

//        protected void btnNext_Click(object sender, EventArgs e)
//        {
//            if (SaveRegister("Completed"))
//                Response.Redirect(NextPage + "?PlanID=" + hfPlanID.Value);
//        }

//        private void Alert(string message)
//        {
//            ScriptManager.RegisterStartupScript(this, GetType(), "msg",
//                "alert('" + message.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ") + "');", true);
//        }

//        #endregion
//    }
//}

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
    public partial class LSSM_SV_AttendanceRegister : System.Web.UI.Page
    {
        private const string QualisName = "PT Qualis Indonesia";
        private const int AuditStage = 6;

        LSSM_AttendanceBLL objBLL = new LSSM_AttendanceBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            int applicationId, planID;

            if (int.TryParse(Request.QueryString["id"], out applicationId))
            {
                if (!IsReady(applicationId))
                {
                    HidePanels();
                    Alert("This application is not ready for the surveillance attendance register.");
                    return;
                }

                int found = new CM().GetPlanIdByApplication(applicationId, AuditStage);
                if (found <= 0)
                {
                    HidePanels();
                    Alert("Please save the Surveillance audit plan first.");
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

        #region Status

        private bool IsReady(int applicationId)
        {
            int status = new CM().GetApplicationStatus(applicationId);
            return status >= 35 && status <= 36;
        }

        private int CurrentStatus(int applicationId)
        {
            return new CM().GetApplicationStatus(applicationId);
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
            ddlPlan.DataSource = objBLL.GetPlans(AuditStage);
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

        private static string AuditTypeText(string certificationType)
        {
            return certificationType == "Surveillance + Scope Extension"
                ? "Surveillance and Scope Extension"
                : "Surveillance";
        }

        private static string EnglishRange(DateTime s, DateTime e)
        {
            CultureInfo en = new CultureInfo("en-US");
            if (s.Date == e.Date) return s.ToString("MMMM d, yyyy", en);
            if (s.Month == e.Month && s.Year == e.Year)
                return s.ToString("MMMM d", en) + "-" + e.Day + ", " + e.Year;
            return s.ToString("MMMM d, yyyy", en) + " - " + e.ToString("MMMM d, yyyy", en);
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

            if (stage != AuditStage)
            {
                HidePanels();
                Alert("This plan does not belong to the Surveillance audit stage.");
                return;
            }

            int current = CurrentStatus(applicationId);
            if (current != 35 && current != 36)
            {
                HidePanels();
                Alert("This application is not at the Surveillance attendance register step.");
                return;
            }

            ViewState["PlanID"] = planID;
            ViewState["AssignmentID"] = assignmentId;
            ViewState["ApplicationID"] = applicationId;

            hfPlanID.Value = planID.ToString();
            pnlMain.Visible = true;
            pnlPick.Visible = false;
            lblTitle.Text = "Surveillance Audit Attendance Register";

            txtPlanNo.Text = p["PlanNo"].ToString();
            txtAssignmentNo.Text = p["AssignmentNo"].ToString();
            txtClient.Text = p["CompanyName"].ToString();
            txtAuditType.Text = AuditTypeText(p["CertificationType"].ToString());
            txtStandard.Text = LSSM_LetterFormat.StandarAcuan(p["StandardCode"].ToString());

            DateTime start = Convert.ToDateTime(p["AuditStartDate"]);
            DateTime end = p.Table.Columns.Contains("AuditEndDate") && !Convert.IsDBNull(p["AuditEndDate"])
                ? Convert.ToDateTime(p["AuditEndDate"]) : start;
            txtAuditPeriod.Text = EnglishRange(start, end);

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
                txtAuditDate.Text = start.ToString("yyyy-MM-dd");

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
            if (ViewState["PlanID"] == null || ViewState["AssignmentID"] == null ||
                ViewState["ApplicationID"] == null)
                return "Please open this page from the application list.";

            int assignmentId = (int)ViewState["AssignmentID"];
            int applicationId = (int)ViewState["ApplicationID"];

            int current = CurrentStatus(applicationId);
            if (current != 35 && current != 36)
                return "This assignment is not at the Surveillance attendance register step.";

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
            int target = 36;
            int open = 35;
            CM cm = new CM();

            if (cm.GetApplicationStatus(applicationId) >= open)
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
                Response.Redirect("LSSM_SV_Declaration.aspx?PlanID=" + hfPlanID.Value);
        }

        private void Alert(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                "alert('" + message.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ") + "');", true);
        }

        #endregion
    }
}