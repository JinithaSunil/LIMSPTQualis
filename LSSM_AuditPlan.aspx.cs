//using LIMS.BLL;
//using LIMS.DAL;
//using LIMS.Models;
//using Syncfusion.Pdf.Barcode;
//using System;
//using System.Data;
//using System.Globalization;
//using System.Web.UI;
//using System.Web.UI.WebControls;

//namespace LIMS
//{
//    public partial class LSSM_AuditPlan : System.Web.UI.Page
//    {
//        LSSM_AuditPlanBLL objBLL = new LSSM_AuditPlanBLL();
//        private DataTable _assignments;
//        private int? _stage;
//        private int AuditStage
//        {
//            get
//            {
//                if (_stage.HasValue) return _stage.Value;

//                int appId;
//                if (int.TryParse(Request.QueryString["id"], out appId))
//                {
//                    CM cm = new CM();
//                    if (cm.GetStepStatus(appId, 25, 26) > 0) { _stage = 2; return 2; }
//                    if (cm.GetStepStatus(appId, 19, 20) > 0) { _stage = 1; return 1; }

//                    int status = cm.GetApplicationStatus(appId);
//                    if (status == 25 || status == 26) { _stage = 2; return 2; }
//                    if (status == 19 || status == 20) { _stage = 1; return 1; }
//                }

//                _stage = Request.QueryString["stage"] == "1" ? 1 : 2;
//                return _stage.Value;
//            }
//        }
//        protected void Page_Load(object sender, EventArgs e)
//        {
//            lblTitle.Text = "Stage " + AuditStage + " Audit Plan";

//            if (IsPostBack) return;

//            txtPreparedDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
//            ViewState["Employees"] = objBLL.GetAuditors();

//            LoadAssignments();
//            LoadPreparedBy();

//            int id;
//            if (int.TryParse(Request.QueryString["id"], out id))
//                LoadByApplication(id);
//            else
//                NewBlankPlan();
//        }

//        #region Helpers
//        private void NewBlankPlan()
//        {
//            txtPlanNo.Text = objBLL.GenerateNo(DateTime.Today);
//            ViewState["Schedule"] = NewScheduleTable(true);
//            BindTeam();
//            BindSchedule();
//        }

//        private void LoadByApplication(int applicationId)
//        {
//            int planId = new CM().GetPlanIdByApplication(applicationId, AuditStage);
//            if (planId > 0)
//            {
//                LoadExisting(planId);
//                return;
//            }

//            NewBlankPlan();

//            int assignmentId = 0;
//            if (_assignments != null)
//            {
//                foreach (DataRow r in _assignments.Rows)
//                {
//                    if (Convert.ToInt32(r["ApplicationID"]) == applicationId)
//                    {
//                        assignmentId = Convert.ToInt32(r["AssignmentID"]);
//                        break;
//                    }
//                }
//            }

//            if (assignmentId <= 0 || ddlAssignment.Items.FindByValue(assignmentId.ToString()) == null)
//            {
//                Alert("No Stage " + AuditStage + " assignment is ready for an audit plan for this application.");
//                return;
//            }

//            ddlAssignment.SelectedValue = assignmentId.ToString();
//            ddlAssignment_SelectedIndexChanged(ddlAssignment, EventArgs.Empty);
//        }
//        private static int ToInt(string s) { int i; int.TryParse(s, out i); return i; }

//        private static decimal ToDecimal(string s)
//        {
//            decimal d;
//            decimal.TryParse((s ?? "").Trim().Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out d);
//            return d;
//        }

//        private static string Date(object o) { return Convert.ToDateTime(o).ToString("yyyy-MM-dd"); }

//        private static string Time(object o)
//        {
//            return Convert.IsDBNull(o) ? "" : ((TimeSpan)o).ToString(@"hh\:mm");
//        }

//        private void SetIfExists(DropDownList ddl, string value)
//        {
//            ListItem item = ddl.Items.FindByValue(value);
//            if (item != null) ddl.SelectedValue = value;
//        }

//        private string DefaultObjectives(string criteria)
//        {
//            if (AuditStage == 2)
//                return "Mengevaluasi penerapan sistem manajemen termasuk keefektifan penilaian kesesuaian dengan persyaratan sistem manajemen yang berlaku " + criteria;

//            return string.Join(Environment.NewLine, new[]
//            {
//                "1. Meninjau informasi terdokumentasi sistem manajemen",
//                "2. Mengevaluasi kondisi khusus lokasi dan berdiskusi untuk menentukan persiapan tahap audit 2",
//                "3. Meninjau pemahaman yang berkenaan dengan persyaratan standar, terutama yang berkaitan dengan aspek yang signifikan, proses, sasaran dan operasi sistem manajemen",
//                "4. Memperoleh informasi yang diperlukan terkait lingkup sistem manajemen, lokasi, proses dan peralatan yang digunakan, persyaratan regulasi",
//                "5. Meninjau alokasi sumber daya dan menyepakati rincian audit tahap 2",
//                "6. Memfokuskan perencanaan audit tahap 2",
//                "7. Mengevaluasi perencanaan dan pelaksanaan audit internal dan tinjauan manajemen, serta tingkat penerapan dari sistem manajemen terhadap kesiapan audit tahap 2"
//            });
//        }

//        #endregion

//        #region Assignment

//        private void LoadAssignments()
//        {
//            _assignments = objBLL.GetAssignments(AuditStage);
//            ddlAssignment.DataSource = _assignments;
//            ddlAssignment.DataTextField = "AssignmentText";
//            ddlAssignment.DataValueField = "AssignmentID";
//            ddlAssignment.DataBind();
//            ddlAssignment.Items.Insert(0, new ListItem("-- Select Assignment --", "0"));
//        }

//        private void LoadPreparedBy()
//        {
//            ddlPreparedBy.DataSource = (DataTable)ViewState["Employees"];
//            ddlPreparedBy.DataTextField = "EmployeeName";
//            ddlPreparedBy.DataValueField = "EmployeeID";
//            ddlPreparedBy.DataBind();
//            ddlPreparedBy.Items.Insert(0, new ListItem("--Select--", "0"));
//        }

//        protected void ddlAssignment_SelectedIndexChanged(object sender, EventArgs e)
//        {
//            if (ddlAssignment.SelectedIndex == 0) return;

//            int assignmentId = Convert.ToInt32(ddlAssignment.SelectedValue);

//            DataSet ds = objBLL.LoadAssignment(assignmentId);
//            if (ds.Tables[0].Rows.Count == 0) return;

//            DataRow r = ds.Tables[0].Rows[0];
//            DateTime start = Convert.ToDateTime(r["AuditStartDate"]);
//            DateTime end = Convert.ToDateTime(r["AuditEndDate"]);
//            string criteria = LSSM_LetterFormat.StandarAcuan(r["StandardCode"].ToString());

//            int assignmentStage = Convert.ToInt32(r["AuditStage"]);
//            if (assignmentStage != AuditStage)
//            {
//                ddlAssignment.SelectedIndex = 0;
//                Alert("This assignment belongs to Stage " + assignmentStage + ".");
//                return;
//            }

//            int open = AuditStage == 1 ? 19 : 25;
//            int appId = Convert.ToInt32(r["ApplicationID"]);
//            if (new CM().GetStepStatus(appId, open, open + 1) == 0)
//            {
//                ddlAssignment.SelectedIndex = 0;
//                Alert("This assignment is not ready for the Stage " + AuditStage + " audit plan.");
//                return;
//            }

//            hfAssignmentID.Value = ddlAssignment.SelectedValue;
//            hfStage.Value = assignmentStage.ToString();
//            txtClient.Text = r["CompanyName"].ToString();
//            txtAddress.Text = r["CompanyAddress"].ToString();
//            txtLocation.Text = r["AuditLocation"].ToString();
//            txtRepresentative.Text = r["ContactPerson"].ToString();
//            txtScope.Text = r["CertificationScope"].ToString();
//            txtCriteria.Text = criteria;
//            txtCertType.Text = LSSM_PlanFormat.TipeAudit(AuditStage, r["CertificationType"].ToString());
//            txtAuditPeriod.Text = LSSM_LetterFormat.TanggalPenugasan(start, end);
//            txtAuditObjectives.Text = DefaultObjectives(criteria);

//            DataTable team = ds.Tables[1].Copy();
//            ViewState["Team"] = team;
//            BindTeam();

//            foreach (DataRow t in team.Rows)
//                if (t["TeamRole"].ToString() == "Lead Auditor")
//                    SetIfExists(ddlPreparedBy, t["EmployeeID"].ToString());

//            SaveSchedule();
//            foreach (DataRow s in ((DataTable)ViewState["Schedule"]).Rows)
//                if (s["AuditDate"].ToString() == "") s["AuditDate"] = Date(start);
//            BindSchedule();
//        }

//        #endregion

//        #region Load existing

//        private void LoadExisting(int id)
//        {
//            DataSet ds = objBLL.LoadPlan(id);
//            if (ds.Tables.Count < 3 || ds.Tables[0].Rows.Count == 0)
//            {
//                txtPlanNo.Text = objBLL.GenerateNo(DateTime.Today);
//                ViewState["Schedule"] = NewScheduleTable(true);
//                BindTeam();
//                BindSchedule();
//                return;
//            }

//            DataRow r = ds.Tables[0].Rows[0];

//            //int stage = Convert.ToInt32(r["AuditStage"]);
//            //if (stage != AuditStage)
//            //    Response.Redirect(Request.Path + "?stage=" + stage + "&id=" + id);

//            int stage = Convert.ToInt32(r["AuditStage"]);

//            string aid = r["AssignmentID"].ToString();
//            if (ddlAssignment.Items.FindByValue(aid) == null)
//                ddlAssignment.Items.Add(new ListItem(r["AssignmentNo"] + " - " + r["CompanyName"], aid));
//            ddlAssignment.SelectedValue = aid;
//            ddlAssignment.Enabled = false;

//            hfPlanID.Value = id.ToString();
//            hfAssignmentID.Value = aid;
//            hfStage.Value = stage.ToString();
//            txtPlanNo.Text = r["PlanNo"].ToString();
//            txtPreparedDate.Text = Convert.IsDBNull(r["PreparedDate"]) ? "" : Date(r["PreparedDate"]);
//            txtClient.Text = r["CompanyName"].ToString();
//            txtAddress.Text = r["CompanyAddress"].ToString();
//            txtLocation.Text = r["AuditLocation"].ToString();
//            txtRepresentative.Text = r["ClientRepresentative"].ToString();
//            txtScope.Text = r["CertificationScope"].ToString();
//            txtCriteria.Text = r["AuditCriteria"].ToString();
//            txtCertType.Text = LSSM_PlanFormat.TipeAudit(stage, r["CertificationType"].ToString());
//            txtAuditPeriod.Text = LSSM_LetterFormat.TanggalPenugasan(
//                Convert.ToDateTime(r["AuditStartDate"]), Convert.ToDateTime(r["AuditEndDate"]));
//            txtMandays.Text = Convert.ToDecimal(r["AuditDuration"]).ToString("0.##", CultureInfo.InvariantCulture);
//            txtAuditObjectives.Text = r["AuditObjective"].ToString();
//            txtRemarks.Text = r["Remarks"].ToString();
//            SetIfExists(ddlLanguage, r["LanguageUsed"].ToString());
//            SetIfExists(ddlPreparedBy, r["PreparedBy"].ToString());

//            ViewState["Team"] = ds.Tables[1].Copy();
//            BindTeam();

//            DataTable s = NewScheduleTable(false);
//            foreach (DataRow x in ds.Tables[2].Rows)
//            {
//                string auditor = Convert.ToBoolean(x["IsAllAuditors"]) ? "ALL"
//                               : (Convert.IsDBNull(x["AuditorID"]) ? "" : x["AuditorID"].ToString());
//                s.Rows.Add(Date(x["AuditDate"]), Time(x["FromTime"]), Time(x["ToTime"]),
//                           x["ProcessName"].ToString(), auditor,
//                           x["Auditee"].ToString(), x["ClauseReference"].ToString());
//            }
//            if (s.Rows.Count == 0) s.Rows.Add("", "", "", "", "", "", "");

//            ViewState["Schedule"] = s;
//            BindSchedule();
//        }

//        #endregion

//        #region Team (read only) and Schedule

//        private void BindTeam()
//        {
//            gvTeam.DataSource = ViewState["Team"];
//            gvTeam.DataBind();
//        }

//        private DataTable NewScheduleTable(bool withBlankRow)
//        {
//            DataTable dt = new DataTable();
//            dt.Columns.Add("AuditDate");
//            dt.Columns.Add("FromTime");
//            dt.Columns.Add("ToTime");
//            dt.Columns.Add("ProcessName");
//            dt.Columns.Add("Auditor");
//            dt.Columns.Add("Auditee");
//            dt.Columns.Add("ClauseReference");
//            if (withBlankRow) dt.Rows.Add("", "", "", "", "", "", "");
//            return dt;
//        }

//        private void BindSchedule()
//        {
//            gvSchedule.DataSource = (DataTable)ViewState["Schedule"];
//            gvSchedule.DataBind();
//        }

//        protected void gvSchedule_RowDataBound(object sender, GridViewRowEventArgs e)
//        {
//            if (e.Row.RowType != DataControlRowType.DataRow) return;

//            DataRowView drv = (DataRowView)e.Row.DataItem;
//            DropDownList ddl = (DropDownList)e.Row.FindControl("ddlAuditor");

//            ddl.Items.Add(new ListItem("", ""));
//            ddl.Items.Add(new ListItem("All", "ALL"));

//            DataTable team = ViewState["Team"] as DataTable;
//            if (team != null)
//                foreach (DataRow t in team.Rows)
//                {
//                    string role = t["TeamRole"].ToString();
//                    if (role == "Observer" || role == "Translator") continue;
//                    ddl.Items.Add(new ListItem(t["EmployeeName"].ToString(), t["EmployeeID"].ToString()));
//                }

//            SetIfExists(ddl, Convert.ToString(drv["Auditor"]));
//        }

//        private void SaveSchedule()
//        {
//            DataTable dt = NewScheduleTable(false);

//            foreach (GridViewRow row in gvSchedule.Rows)
//            {
//                dt.Rows.Add(
//                    ((TextBox)row.FindControl("txtDate")).Text,
//                    ((TextBox)row.FindControl("txtFrom")).Text,
//                    ((TextBox)row.FindControl("txtTo")).Text,
//                    ((TextBox)row.FindControl("txtProcess")).Text,
//                    ((DropDownList)row.FindControl("ddlAuditor")).SelectedValue,
//                    ((TextBox)row.FindControl("txtAuditee")).Text,
//                    ((TextBox)row.FindControl("txtClause")).Text);
//            }
//            ViewState["Schedule"] = dt;
//        }

//        protected void btnAddRow_Click(object sender, EventArgs e)
//        {
//            SaveSchedule();
//            DataTable dt = (DataTable)ViewState["Schedule"];
//            string lastDate = dt.Rows.Count > 0 ? dt.Rows[dt.Rows.Count - 1]["AuditDate"].ToString() : "";
//            dt.Rows.Add(lastDate, "", "", "", "", "", "");
//            BindSchedule();
//        }

//        protected void gvSchedule_RowCommand(object sender, GridViewCommandEventArgs e)
//        {
//            if (e.CommandName != "DeleteRow") return;

//            SaveSchedule();
//            DataTable dt = (DataTable)ViewState["Schedule"];
//            int index = Convert.ToInt32(e.CommandArgument);
//            if (index >= 0 && index < dt.Rows.Count) dt.Rows.RemoveAt(index);
//            if (dt.Rows.Count == 0) dt.Rows.Add("", "", "", "", "", "", "");
//            BindSchedule();
//        }

//        #endregion

//        #region Save / Generate

//        private bool SavePlan(string status)
//        {
//            try
//            {
//                SaveSchedule();

//                string error = ValidatePlan();
//                if (error != "")
//                {
//                    Alert(error);
//                    return false;
//                }

//                LSSM_AuditPlan_Class obj = new LSSM_AuditPlan_Class();
//                obj.PlanID = ToInt(hfPlanID.Value);
//                obj.AssignmentID = ToInt(hfAssignmentID.Value);
//                obj.AuditStage = AuditStage;
//                obj.PlanNo = txtPlanNo.Text;
//                obj.ClientRepresentative = txtRepresentative.Text.Trim();
//                obj.LanguageUsed = ddlLanguage.SelectedValue;
//                obj.AuditCriteria = txtCriteria.Text.Trim();
//                obj.CertificationScope = txtScope.Text.Trim();
//                obj.AuditObjective = txtAuditObjectives.Text.Trim();
//                obj.AuditDuration = ToDecimal(txtMandays.Text);
//                obj.Remarks = txtRemarks.Text.Trim();
//                obj.PreparedBy = ToInt(ddlPreparedBy.SelectedValue);
//                obj.PreparedDate = DateTime.ParseExact(txtPreparedDate.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture);
//                obj.Status = status;
//                obj.CreatedBy = Convert.ToInt32(Session["UserID"]);

//                foreach (DataRow dr in ((DataTable)ViewState["Schedule"]).Rows)
//                {
//                    if (dr["AuditDate"].ToString() == "" && dr["FromTime"].ToString() == "" &&
//                        dr["ToTime"].ToString() == "" && dr["ProcessName"].ToString().Trim() == "") continue;

//                    DateTime d = DateTime.ParseExact(dr["AuditDate"].ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture);
//                    TimeSpan from = TimeSpan.Parse(dr["FromTime"].ToString());
//                    TimeSpan to = TimeSpan.Parse(dr["ToTime"].ToString());
//                    string auditor = dr["Auditor"].ToString();

//                    obj.Schedule.Add(new LSSM_AuditPlanSchedule_Class
//                    {
//                        AuditDate = d,
//                        FromTime = from,
//                        ToTime = to,
//                        ProcessName = dr["ProcessName"].ToString().Trim(),
//                        IsAllAuditors = auditor == "ALL",
//                        AuditorID = auditor == "ALL" ? 0 : ToInt(auditor),
//                        Auditee = dr["Auditee"].ToString().Trim(),
//                        ClauseReference = dr["ClauseReference"].ToString().Trim()
//                    });
//                }

//                hfPlanID.Value = objBLL.Save(obj).ToString();
//                UpdateStatuses(obj.AssignmentID);
//                Alert("Audit plan saved successfully");
//                return true;
//            }
//            catch (ApplicationException ex)
//            {
//                if (hfPlanID.Value == "")
//                    txtPlanNo.Text = objBLL.GenerateNo(DateTime.Today);
//                Alert(ex.Message);
//            }
//            catch (FormatException)
//            {
//                Alert("Please enter valid dates and times.");
//            }
//            return false;
//        }
//        private void UpdateStatuses(int assignmentId)
//        {
//            int target = AuditStage == 1 ? 20 : 26;
//            int open = target - 1;
//            CM cm = new CM();

//            DataSet asg = objBLL.LoadAssignment(assignmentId);
//            if (asg.Tables.Count == 0 || asg.Tables[0].Rows.Count == 0) return;

//            int applicationId = Convert.ToInt32(asg.Tables[0].Rows[0]["ApplicationID"]);

//            if (cm.GetStepStatus(applicationId, open) == open)
//                cm.UpdateAuditAssignmentStatus(assignmentId, target);

//            if (cm.GetApplicationStatus(applicationId) < target)
//                cm.UpdateApplicationStatus(applicationId, target);
//        }
//        protected void btnSave_Click(object sender, EventArgs e) { SavePlan("Draft"); }

//        protected void btnApprove_Click(object sender, EventArgs e) { SavePlan("Approved"); }

//        protected void btnGenerate_Click(object sender, EventArgs e)
//        {
//            if (string.IsNullOrEmpty(hfPlanID.Value))
//            {
//                Alert("Please save the audit plan before generating it.");
//                return;
//            }
//            ScriptManager.RegisterStartupScript(this, GetType(), "plan",
//                "window.open('LSSM_GenerateAuditPlan.aspx?id=" + hfPlanID.Value + "');", true);
//        }

//        protected void btnNext_Click(object sender, EventArgs e)
//        {
//            if (SavePlan("Draft"))
//                Response.Redirect("LSSM_S2_Attendance.aspx?PlanID=" + hfPlanID.Value + "&stage=" + AuditStage);
//        }

//        private void Alert(string message)
//        {
//            ScriptManager.RegisterStartupScript(this, GetType(), "msg",
//                "alert('" + message.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ") + "');", true);
//        }
//        private string ValidatePlan()
//        {
//            CultureInfo ci = CultureInfo.InvariantCulture;
//            DateTimeStyles ds = DateTimeStyles.None;
//            string fmt = "yyyy-MM-dd";

//            int assignmentId = ToInt(hfAssignmentID.Value);
//            if (assignmentId <= 0)
//                return "Please select an audit assignment.";

//            DataSet asg = objBLL.LoadAssignment(assignmentId);
//            if (asg.Tables.Count == 0 || asg.Tables[0].Rows.Count == 0)
//                return "The selected assignment was not found.";

//            DataRow a = asg.Tables[0].Rows[0];

//            int assignmentStage = Convert.ToInt32(a["AuditStage"]);
//            if (assignmentStage != AuditStage)
//                return "This assignment belongs to Stage " + assignmentStage + ".";

//            int open = AuditStage == 1 ? 19 : 25;
//            int appId = Convert.ToInt32(a["ApplicationID"]);
//            if (new CM().GetStepStatus(appId, open, open + 1) == 0)
//                return "This assignment is not at the Stage " + AuditStage + " audit plan step.";

//            DateTime auditStart = Convert.ToDateTime(a["AuditStartDate"]).Date;
//            DateTime auditEnd = Convert.ToDateTime(a["AuditEndDate"]).Date;

//            if (txtPlanNo.Text.Trim() == "")
//                return "Plan number is missing.";

//            DateTime prepared;
//            if (!DateTime.TryParseExact(txtPreparedDate.Text.Trim(), fmt, ci, ds, out prepared))
//                return "Please enter a valid prepared date.";

//            if (ToInt(ddlPreparedBy.SelectedValue) <= 0)
//                return "Please select who prepared the plan.";

//            if (txtRepresentative.Text.Trim() == "")
//                return "Client representative is required.";

//            if (txtCriteria.Text.Trim() == "")
//                return "Audit criteria is required.";

//            if (txtScope.Text.Trim() == "")
//                return "Certification scope is required.";

//            if (txtAuditObjectives.Text.Trim() == "")
//                return "Audit objectives are required.";

//            if (ToDecimal(txtMandays.Text) <= 0)
//                return "Audit duration (man-days) must be greater than zero.";

//            int rowNo = 0;
//            int validRows = 0;
//            System.Collections.Generic.HashSet<string> seen = new System.Collections.Generic.HashSet<string>();

//            foreach (DataRow dr in ((DataTable)ViewState["Schedule"]).Rows)
//            {
//                rowNo++;

//                if (dr["AuditDate"].ToString() == "" && dr["FromTime"].ToString() == "" &&
//                    dr["ToTime"].ToString() == "" && dr["ProcessName"].ToString().Trim() == "") continue;

//                string prefix = "Schedule row " + rowNo + ": ";

//                DateTime d;
//                if (!DateTime.TryParseExact(dr["AuditDate"].ToString(), fmt, ci, ds, out d))
//                    return prefix + "please enter a valid date.";

//                if (d.Date < auditStart || d.Date > auditEnd)
//                    return prefix + "date must be within the audit period (" +
//                           auditStart.ToString("dd-MMM-yyyy") + " to " + auditEnd.ToString("dd-MMM-yyyy") + ").";

//                TimeSpan from, to;
//                if (!TimeSpan.TryParse(dr["FromTime"].ToString(), out from))
//                    return prefix + "please enter the start time.";

//                if (!TimeSpan.TryParse(dr["ToTime"].ToString(), out to))
//                    return prefix + "please enter the end time.";

//                if (to <= from)
//                    return prefix + "end time must be after the start time.";

//                if (dr["ProcessName"].ToString().Trim() == "")
//                    return prefix + "process / activity is required.";

//                if (dr["Auditor"].ToString() == "")
//                    return prefix + "please select an auditor.";

//                if (!seen.Add(d.ToString(fmt) + "|" + from + "|" + to + "|" + dr["Auditor"]))
//                    return prefix + "duplicate of another row.";

//                validRows++;
//            }

//            if (validRows == 0)
//                return "Please add at least one schedule row.";

//            return "";
//        }
//        #endregion
//    }
//}

using LIMS.BLL;
using LIMS.DAL;
using LIMS.Models;
using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class LSSM_AuditPlan : System.Web.UI.Page
    {
        LSSM_AuditPlanBLL objBLL = new LSSM_AuditPlanBLL();

        private int? _stage;
        private int AuditStage
        {
            get
            {
                if (_stage.HasValue) return _stage.Value;

                int appId;
                if (int.TryParse(Request.QueryString["id"], out appId))
                {
                    int s = ResolveStage(appId);
                    if (s != 0) { _stage = s; return s; }
                }

                _stage = Request.QueryString["stage"] == "1" ? 1 : 2;
                return _stage.Value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            int applicationId;
            bool hasId = int.TryParse(Request.QueryString["id"], out applicationId);

            lblTitle.Text = "Stage " + AuditStage + " Audit Plan";

            if (!IsPostBack && hasId && ResolveStage(applicationId) == 0)
            {
                SetLocked(true);
                //btnNext.Enabled = false;
                btnGenerate.Enabled = false;
                Alert("This application is not ready for an audit plan.");
                return;
            }

            if (IsPostBack) return;

            txtPreparedDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            ViewState["Employees"] = objBLL.GetAuditors();
            LoadPreparedBy();

            if (hasId)
                LoadByApplication(applicationId);
            else
            {
                LoadAssignments();
                NewBlankPlan();
            }
        }

        #region Stage resolution (AuditStatusId)

        private int? _resolvedStage;
        private int ResolveStage(int applicationId)
        {
            if (_resolvedStage.HasValue) return _resolvedStage.Value;

            CM cm = new CM();

            if (cm.GetStepStatus(applicationId, 25, 26) > 0) _resolvedStage = 2;
            else if (cm.GetStepStatus(applicationId, 19, 20) > 0) _resolvedStage = 1;
            else _resolvedStage = 0;

            return _resolvedStage.Value;
        }
        private int CurrentStatus(int applicationId)
        {
            CM cm = new CM();
            return AuditStage == 1
                ? cm.GetStepStatus(applicationId, 19, 20)
                : cm.GetStepStatus(applicationId, 25, 26);
        }

        private void SetLocked(bool locked)
        {
            btnSave.Enabled = !locked;
           // btnApprove.Enabled = !locked;
            btnAddRow.Enabled = !locked;
        }

        #endregion

        #region Helpers

        private static int ToInt(string s) { int i; int.TryParse(s, out i); return i; }

        private static decimal ToDecimal(string s)
        {
            decimal d;
            decimal.TryParse((s ?? "").Trim().Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out d);
            return d;
        }

        private static string Date(object o) { return Convert.ToDateTime(o).ToString("yyyy-MM-dd"); }

        private static string Time(object o)
        {
            return Convert.IsDBNull(o) ? "" : ((TimeSpan)o).ToString(@"hh\:mm");
        }

        private void SetIfExists(DropDownList ddl, string value)
        {
            ListItem item = ddl.Items.FindByValue(value);
            if (item != null) ddl.SelectedValue = value;
        }

        private string DefaultObjectives(string criteria)
        {
            if (AuditStage == 2)
                return "Mengevaluasi penerapan sistem manajemen termasuk keefektifan penilaian kesesuaian dengan persyaratan sistem manajemen yang berlaku " + criteria;

            return string.Join(Environment.NewLine, new[]
            {
                "1. Meninjau informasi terdokumentasi sistem manajemen",
                "2. Mengevaluasi kondisi khusus lokasi dan berdiskusi untuk menentukan persiapan tahap audit 2",
                "3. Meninjau pemahaman yang berkenaan dengan persyaratan standar, terutama yang berkaitan dengan aspek yang signifikan, proses, sasaran dan operasi sistem manajemen",
                "4. Memperoleh informasi yang diperlukan terkait lingkup sistem manajemen, lokasi, proses dan peralatan yang digunakan, persyaratan regulasi",
                "5. Meninjau alokasi sumber daya dan menyepakati rincian audit tahap 2",
                "6. Memfokuskan perencanaan audit tahap 2",
                "7. Mengevaluasi perencanaan dan pelaksanaan audit internal dan tinjauan manajemen, serta tingkat penerapan dari sistem manajemen terhadap kesiapan audit tahap 2"
            });
        }

        private void NewBlankPlan()
        {
            txtPlanNo.Text = objBLL.GenerateNo(DateTime.Today);
            ViewState["Schedule"] = NewScheduleTable(true);
            BindTeam();
            BindSchedule();
        }

        #endregion

        #region Load (by ApplicationID / assignment)

        private void LoadByApplication(int applicationId)
        {
            int stage = AuditStage;

            int assignmentId = new LSSM_AuditAssignmentBLL().GetAssignmentIdByApplication(applicationId, stage);
            if (assignmentId <= 0)
            {
                NewBlankPlan();
                SetLocked(true);
                Alert("No Stage " + stage + " assignment found for this application.");
                return;
            }

            DataSet asg = objBLL.LoadAssignment(assignmentId);
            if (asg.Tables.Count == 0 || asg.Tables[0].Rows.Count == 0)
            {
                NewBlankPlan();
                SetLocked(true);
                Alert("The assignment was not found.");
                return;
            }

            DataRow a = asg.Tables[0].Rows[0];
            ddlAssignment.Items.Clear();
            ddlAssignment.Items.Add(new ListItem(a["AssignmentNo"] + " - " + a["CompanyName"], assignmentId.ToString()));
            ddlAssignment.SelectedValue = assignmentId.ToString();
            ddlAssignment.Enabled = false;

            int planId = new CM().GetPlanIdByApplication(applicationId, stage);
            if (planId > 0)
            {
                LoadExisting(planId);
                return;
            }

            NewBlankPlan();
            FillFromAssignment(assignmentId);
        }

        private void LoadAssignments()
        {
            ddlAssignment.DataSource = objBLL.GetAssignments(AuditStage);
            ddlAssignment.DataTextField = "AssignmentText";
            ddlAssignment.DataValueField = "AssignmentID";
            ddlAssignment.DataBind();
            ddlAssignment.Items.Insert(0, new ListItem("-- Select Assignment --", "0"));
        }

        private void LoadPreparedBy()
        {
            ddlPreparedBy.DataSource = (DataTable)ViewState["Employees"];
            ddlPreparedBy.DataTextField = "EmployeeName";
            ddlPreparedBy.DataValueField = "EmployeeID";
            ddlPreparedBy.DataBind();
            ddlPreparedBy.Items.Insert(0, new ListItem("--Select--", "0"));
        }

        protected void ddlAssignment_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlAssignment.SelectedIndex == 0) return;

            if (!FillFromAssignment(Convert.ToInt32(ddlAssignment.SelectedValue)))
                ddlAssignment.SelectedIndex = 0;
        }

        private bool FillFromAssignment(int assignmentId)
        {
            DataSet ds = objBLL.LoadAssignment(assignmentId);
            if (ds.Tables.Count < 2 || ds.Tables[0].Rows.Count == 0) return false;

            DataRow r = ds.Tables[0].Rows[0];

            int assignmentStage = Convert.ToInt32(r["AuditStage"]);
            if (assignmentStage != AuditStage)
            {
                Alert("This assignment belongs to Stage " + assignmentStage + ".");
                return false;
            }

            int open = AuditStage == 1 ? 19 : 25;
            int appId = Convert.ToInt32(r["ApplicationID"]);
            if (new CM().GetStepStatus(appId, open, open + 1) == 0)
            {
                Alert("This assignment is not ready for the Stage " + AuditStage + " audit plan.");
                return false;
            }

            DateTime start = Convert.ToDateTime(r["AuditStartDate"]);
            DateTime end = Convert.ToDateTime(r["AuditEndDate"]);
            string criteria = LSSM_LetterFormat.StandarAcuan(r["StandardCode"].ToString());

            hfAssignmentID.Value = assignmentId.ToString();
            hfStage.Value = assignmentStage.ToString();
            txtClient.Text = r["CompanyName"].ToString();
            txtAddress.Text = r["CompanyAddress"].ToString();
            txtLocation.Text = r["AuditLocation"].ToString();
            txtRepresentative.Text = r["ContactPerson"].ToString();
            txtScope.Text = r["CertificationScope"].ToString();
            txtCriteria.Text = criteria;
            txtCertType.Text = LSSM_PlanFormat.TipeAudit(AuditStage, r["CertificationType"].ToString());
            txtAuditPeriod.Text = LSSM_LetterFormat.TanggalPenugasan(start, end);
            txtAuditObjectives.Text = DefaultObjectives(criteria);

            DataTable team = ds.Tables[1].Copy();
            ViewState["Team"] = team;
            BindTeam();

            foreach (DataRow t in team.Rows)
                if (t["TeamRole"].ToString() == "Lead Auditor")
                    SetIfExists(ddlPreparedBy, t["EmployeeID"].ToString());

            if (ViewState["Schedule"] == null) ViewState["Schedule"] = NewScheduleTable(true);
            DataTable sched = (DataTable)ViewState["Schedule"];
            foreach (DataRow s in sched.Rows)
                if (s["AuditDate"].ToString() == "") s["AuditDate"] = Date(start);
            BindSchedule();

            return true;
        }

        private void LoadExisting(int id)
        {
            DataSet ds = objBLL.LoadPlan(id);
            if (ds.Tables.Count < 3 || ds.Tables[0].Rows.Count == 0)
            {
                NewBlankPlan();
                return;
            }

            DataRow r = ds.Tables[0].Rows[0];
            int stage = Convert.ToInt32(r["AuditStage"]);

            string aid = r["AssignmentID"].ToString();
            if (ddlAssignment.Items.FindByValue(aid) == null)
                ddlAssignment.Items.Add(new ListItem(r["AssignmentNo"] + " - " + r["CompanyName"], aid));
            ddlAssignment.SelectedValue = aid;
            ddlAssignment.Enabled = false;

            hfPlanID.Value = id.ToString();
            hfAssignmentID.Value = aid;
            hfStage.Value = stage.ToString();
            txtPlanNo.Text = r["PlanNo"].ToString();
            txtPreparedDate.Text = Convert.IsDBNull(r["PreparedDate"]) ? "" : Date(r["PreparedDate"]);
            txtClient.Text = r["CompanyName"].ToString();
            txtAddress.Text = r["CompanyAddress"].ToString();
            txtLocation.Text = r["AuditLocation"].ToString();
            txtRepresentative.Text = r["ClientRepresentative"].ToString();
            txtScope.Text = r["CertificationScope"].ToString();
            txtCriteria.Text = r["AuditCriteria"].ToString();
            txtCertType.Text = LSSM_PlanFormat.TipeAudit(stage, r["CertificationType"].ToString());
            txtAuditPeriod.Text = LSSM_LetterFormat.TanggalPenugasan(
                Convert.ToDateTime(r["AuditStartDate"]), Convert.ToDateTime(r["AuditEndDate"]));
            txtMandays.Text = Convert.ToDecimal(r["AuditDuration"]).ToString("0.##", CultureInfo.InvariantCulture);
            txtAuditObjectives.Text = r["AuditObjective"].ToString();
            txtRemarks.Text = r["Remarks"].ToString();
            SetIfExists(ddlLanguage, r["LanguageUsed"].ToString());
            SetIfExists(ddlPreparedBy, r["PreparedBy"].ToString());

            ViewState["Team"] = ds.Tables[1].Copy();
            BindTeam();

            DataTable s = NewScheduleTable(false);
            foreach (DataRow x in ds.Tables[2].Rows)
            {
                string auditor = Convert.ToBoolean(x["IsAllAuditors"]) ? "ALL"
                               : (Convert.IsDBNull(x["AuditorID"]) ? "" : x["AuditorID"].ToString());
                s.Rows.Add(Date(x["AuditDate"]), Time(x["FromTime"]), Time(x["ToTime"]),
                           x["ProcessName"].ToString(), auditor,
                           x["Auditee"].ToString(), x["ClauseReference"].ToString());
            }
            if (s.Rows.Count == 0) s.Rows.Add("", "", "", "", "", "", "");

            ViewState["Schedule"] = s;
            BindSchedule();
        }

        #endregion

        #region Team (read only) and Schedule

        private void BindTeam()
        {
            gvTeam.DataSource = ViewState["Team"];
            gvTeam.DataBind();
        }

        private DataTable NewScheduleTable(bool withBlankRow)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("AuditDate");
            dt.Columns.Add("FromTime");
            dt.Columns.Add("ToTime");
            dt.Columns.Add("ProcessName");
            dt.Columns.Add("Auditor");
            dt.Columns.Add("Auditee");
            dt.Columns.Add("ClauseReference");
            if (withBlankRow) dt.Rows.Add("", "", "", "", "", "", "");
            return dt;
        }

        private void BindSchedule()
        {
            gvSchedule.DataSource = (DataTable)ViewState["Schedule"];
            gvSchedule.DataBind();
        }

        protected void gvSchedule_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;

            DataRowView drv = (DataRowView)e.Row.DataItem;
            DropDownList ddl = (DropDownList)e.Row.FindControl("ddlAuditor");

            ddl.Items.Add(new ListItem("", ""));
            ddl.Items.Add(new ListItem("All", "ALL"));

            DataTable team = ViewState["Team"] as DataTable;
            if (team != null)
                foreach (DataRow t in team.Rows)
                {
                    string role = t["TeamRole"].ToString();
                    if (role == "Observer" || role == "Translator") continue;
                    ddl.Items.Add(new ListItem(t["EmployeeName"].ToString(), t["EmployeeID"].ToString()));
                }

            SetIfExists(ddl, Convert.ToString(drv["Auditor"]));
        }

        private void SaveSchedule()
        {
            DataTable dt = NewScheduleTable(false);

            foreach (GridViewRow row in gvSchedule.Rows)
            {
                dt.Rows.Add(
                    ((TextBox)row.FindControl("txtDate")).Text,
                    ((TextBox)row.FindControl("txtFrom")).Text,
                    ((TextBox)row.FindControl("txtTo")).Text,
                    ((TextBox)row.FindControl("txtProcess")).Text,
                    ((DropDownList)row.FindControl("ddlAuditor")).SelectedValue,
                    ((TextBox)row.FindControl("txtAuditee")).Text,
                    ((TextBox)row.FindControl("txtClause")).Text);
            }
            ViewState["Schedule"] = dt;
        }

        protected void btnAddRow_Click(object sender, EventArgs e)
        {
            SaveSchedule();
            DataTable dt = (DataTable)ViewState["Schedule"];
            string lastDate = dt.Rows.Count > 0 ? dt.Rows[dt.Rows.Count - 1]["AuditDate"].ToString() : "";
            dt.Rows.Add(lastDate, "", "", "", "", "", "");
            BindSchedule();
        }

        protected void gvSchedule_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "DeleteRow") return;

            SaveSchedule();
            DataTable dt = (DataTable)ViewState["Schedule"];
            int index = Convert.ToInt32(e.CommandArgument);
            if (index >= 0 && index < dt.Rows.Count) dt.Rows.RemoveAt(index);
            if (dt.Rows.Count == 0) dt.Rows.Add("", "", "", "", "", "", "");
            BindSchedule();
        }

        #endregion

        #region Save / Generate

        protected void btnSave_Click(object sender, EventArgs e) { SaveAndGenerate(); }

        protected void btnApprove_Click(object sender, EventArgs e) { SaveAndGenerate(); }

        private void SaveAndGenerate()
        {
            if (!SavePlan("Approved")) return;

            ScriptManager.RegisterStartupScript(this, GetType(), "saved",
                "alert('Audit plan saved successfully');window.open('LSSM_GenerateAuditPlan.aspx?id="
                + hfPlanID.Value + "');", true);
        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(hfPlanID.Value))
            {
                Alert("Please save the audit plan before generating it.");
                return;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "plan",
                "window.open('LSSM_GenerateAuditPlan.aspx?id=" + hfPlanID.Value + "');", true);
        }

        protected void btnNext_Click(object sender, EventArgs e)
        {
            if (SavePlan("Approved"))
                Response.Redirect("LSSM_S2_Attendance.aspx?PlanID=" + hfPlanID.Value + "&stage=" + AuditStage);
        }

        private bool SavePlan(string status)
        {
            try
            {
                SaveSchedule();

                string error = ValidatePlan();
                if (error != "")
                {
                    Alert(error);
                    return false;
                }

                LSSM_AuditPlan_Class obj = new LSSM_AuditPlan_Class();
                obj.PlanID = ToInt(hfPlanID.Value);
                obj.AssignmentID = ToInt(hfAssignmentID.Value);
                obj.AuditStage = AuditStage;
                obj.PlanNo = txtPlanNo.Text;
                obj.ClientRepresentative = txtRepresentative.Text.Trim();
                obj.LanguageUsed = ddlLanguage.SelectedValue;
                obj.AuditCriteria = txtCriteria.Text.Trim();
                obj.CertificationScope = txtScope.Text.Trim();
                obj.AuditObjective = txtAuditObjectives.Text.Trim();
                obj.AuditDuration = ToDecimal(txtMandays.Text);
                obj.Remarks = txtRemarks.Text.Trim();
                obj.PreparedBy = ToInt(ddlPreparedBy.SelectedValue);
                obj.PreparedDate = DateTime.ParseExact(txtPreparedDate.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture);
                obj.Status = status;
                obj.CreatedBy = Convert.ToInt32(Session["UserID"]);

                foreach (DataRow dr in ((DataTable)ViewState["Schedule"]).Rows)
                {
                    if (dr["AuditDate"].ToString() == "" && dr["FromTime"].ToString() == "" &&
                        dr["ToTime"].ToString() == "" && dr["ProcessName"].ToString().Trim() == "") continue;

                    DateTime d = DateTime.ParseExact(dr["AuditDate"].ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture);
                    TimeSpan from = TimeSpan.Parse(dr["FromTime"].ToString());
                    TimeSpan to = TimeSpan.Parse(dr["ToTime"].ToString());
                    string auditor = dr["Auditor"].ToString();

                    obj.Schedule.Add(new LSSM_AuditPlanSchedule_Class
                    {
                        AuditDate = d,
                        FromTime = from,
                        ToTime = to,
                        ProcessName = dr["ProcessName"].ToString().Trim(),
                        IsAllAuditors = auditor == "ALL",
                        AuditorID = auditor == "ALL" ? 0 : ToInt(auditor),
                        Auditee = dr["Auditee"].ToString().Trim(),
                        ClauseReference = dr["ClauseReference"].ToString().Trim()
                    });
                }

                hfPlanID.Value = objBLL.Save(obj).ToString();
                UpdateStatuses(obj.AssignmentID);
                return true;
            }
            catch (ApplicationException ex)
            {
                if (hfPlanID.Value == "")
                    txtPlanNo.Text = objBLL.GenerateNo(DateTime.Today);
                Alert(ex.Message);
            }
            catch (FormatException)
            {
                Alert("Please enter valid dates and times.");
            }
            return false;
        }

        private void UpdateStatuses(int assignmentId)
        {
            int target = AuditStage == 1 ? 20 : 26;
            int open = target - 1;
            CM cm = new CM();

            DataSet asg = objBLL.LoadAssignment(assignmentId);
            if (asg.Tables.Count == 0 || asg.Tables[0].Rows.Count == 0) return;

            int applicationId = Convert.ToInt32(asg.Tables[0].Rows[0]["ApplicationID"]);

            if (cm.GetStepStatus(applicationId, open) == open)
                cm.UpdateAuditAssignmentStatus(assignmentId, target);

            if (cm.GetApplicationStatus(applicationId) < target)
                cm.UpdateApplicationStatus(applicationId, target);
        }

        private string ValidatePlan()
        {
            CultureInfo ci = CultureInfo.InvariantCulture;
            DateTimeStyles ds = DateTimeStyles.None;
            string fmt = "yyyy-MM-dd";

            int assignmentId = ToInt(hfAssignmentID.Value);
            if (assignmentId <= 0)
                return "Please select an audit assignment.";

            DataSet asg = objBLL.LoadAssignment(assignmentId);
            if (asg.Tables.Count == 0 || asg.Tables[0].Rows.Count == 0)
                return "The selected assignment was not found.";

            DataRow a = asg.Tables[0].Rows[0];

            int assignmentStage = Convert.ToInt32(a["AuditStage"]);
            if (assignmentStage != AuditStage)
                return "This assignment belongs to Stage " + assignmentStage + ".";

            int open = AuditStage == 1 ? 19 : 25;
            int appId = Convert.ToInt32(a["ApplicationID"]);
            if (new CM().GetStepStatus(appId, open, open + 1) == 0)
                return "This assignment is not at the Stage " + AuditStage + " audit plan step.";

            DateTime auditStart = Convert.ToDateTime(a["AuditStartDate"]).Date;
            DateTime auditEnd = Convert.ToDateTime(a["AuditEndDate"]).Date;

            if (txtPlanNo.Text.Trim() == "")
                return "Plan number is missing.";

            DateTime prepared;
            if (!DateTime.TryParseExact(txtPreparedDate.Text.Trim(), fmt, ci, ds, out prepared))
                return "Please enter a valid prepared date.";

            if (ToInt(ddlPreparedBy.SelectedValue) <= 0)
                return "Please select who prepared the plan.";

            if (txtRepresentative.Text.Trim() == "")
                return "Client representative is required.";

            if (txtCriteria.Text.Trim() == "")
                return "Audit criteria is required.";

            if (txtScope.Text.Trim() == "")
                return "Certification scope is required.";

            if (txtAuditObjectives.Text.Trim() == "")
                return "Audit objectives are required.";

            if (ToDecimal(txtMandays.Text) <= 0)
                return "Audit duration (man-days) must be greater than zero.";

            int rowNo = 0;
            int validRows = 0;
            System.Collections.Generic.HashSet<string> seen = new System.Collections.Generic.HashSet<string>();

            foreach (DataRow dr in ((DataTable)ViewState["Schedule"]).Rows)
            {
                rowNo++;

                if (dr["AuditDate"].ToString() == "" && dr["FromTime"].ToString() == "" &&
                    dr["ToTime"].ToString() == "" && dr["ProcessName"].ToString().Trim() == "") continue;

                string prefix = "Schedule row " + rowNo + ": ";

                DateTime d;
                if (!DateTime.TryParseExact(dr["AuditDate"].ToString(), fmt, ci, ds, out d))
                    return prefix + "please enter a valid date.";

                if (d.Date < auditStart || d.Date > auditEnd)
                    return prefix + "date must be within the audit period (" +
                           auditStart.ToString("dd-MMM-yyyy") + " to " + auditEnd.ToString("dd-MMM-yyyy") + ").";

                TimeSpan from, to;
                if (!TimeSpan.TryParse(dr["FromTime"].ToString(), out from))
                    return prefix + "please enter the start time.";

                if (!TimeSpan.TryParse(dr["ToTime"].ToString(), out to))
                    return prefix + "please enter the end time.";

                if (to <= from)
                    return prefix + "end time must be after the start time.";

                if (dr["ProcessName"].ToString().Trim() == "")
                    return prefix + "process / activity is required.";

                if (dr["Auditor"].ToString() == "")
                    return prefix + "please select an auditor.";

                if (!seen.Add(d.ToString(fmt) + "|" + from + "|" + to + "|" + dr["Auditor"]))
                    return prefix + "duplicate of another row.";

                validRows++;
            }

            if (validRows == 0)
                return "Please add at least one schedule row.";

            return "";
        }

        private void Alert(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                "alert('" + message.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ") + "');", true);
        }

        #endregion
    }
}