////using LIMS.BLL;
////using LIMS.Models;
////using System;
////using System.Data;
////using System.Globalization;
////using System.Web.UI;
////using System.Web.UI.WebControls;

////namespace LIMS
////{
////    /// <summary>
////    /// Stage 6 = Surveillance Audit Plan. Same BLL / DAL / model as Stage I and II (AuditStage = 6).
////    /// Open as: LSSM_SV_AuditPlan.aspx  or  LSSM_SV_AuditPlan.aspx?id={PlanID}
////    /// </summary>
////    public partial class LSSM_SV_AuditPlan : System.Web.UI.Page
////    {
////        LSSM_AuditPlanBLL objBLL = new LSSM_AuditPlanBLL();

////        private const int AuditStage = 6;

////        // page that comes after the plan (attendance register) - change if Surveillance gets its own page
////        private const string NextPage = "LSSM_SV_AttendanceRegister.aspx";

////        // scope headings: assignment letter uses "Perluasan", the audit plan PDF uses "Penambahan"
////        private const string CertHeading = "Ruang lingkup tersertifikasi:";
////        private const string AssignExtHeading = "Perluasan ruang lingkup:";
////        private const string PlanExtHeading = "Penambahan Ruang Lingkup:";

////        protected void Page_Load(object sender, EventArgs e)
////        {
////            lblTitle.Text = "Surveillance Audit Plan";

////            if (IsPostBack) return;

////            txtPreparedDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
////            ViewState["Employees"] = objBLL.GetAuditors();

////            LoadAssignments();
////            LoadPreparedBy();

////            int id;
////            if (int.TryParse(Request.QueryString["id"], out id))
////                LoadExisting(id);
////            else
////                StartNew();
////        }

////        private void StartNew()
////        {
////            txtPlanNo.Text = objBLL.GenerateNo(DateTime.Today);
////            ViewState["Schedule"] = NewScheduleTable(true);
////            BindTeam();
////            BindSchedule();
////        }

////        #region Helpers

////        private static int ToInt(string s) { int i; int.TryParse(s, out i); return i; }

////        private static decimal ToDecimal(string s)
////        {
////            decimal d;
////            decimal.TryParse((s ?? "").Trim().Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out d);
////            return d;
////        }

////        private static string Date(object o) { return Convert.ToDateTime(o).ToString("yyyy-MM-dd"); }

////        private static string Time(object o)
////        {
////            return Convert.IsDBNull(o) ? "" : ((TimeSpan)o).ToString(@"hh\:mm");
////        }

////        private void SetIfExists(DropDownList ddl, string value)
////        {
////            ListItem item = ddl.Items.FindByValue(value);
////            if (item != null) ddl.SelectedValue = value;
////        }

////        // same objective as the Surveillance plan PDF
////        private string DefaultObjectives(string criteria)
////        {
////            return "Mengevaluasi penerapan sistem manajemen termasuk keefektifan penilaian kesesuaian dengan persyaratan sistem manajemen yang berlaku " + criteria;
////        }

////        /// <summary>Certified scope + optional extension -> one CertificationScope string (plan wording).</summary>
////        private string BuildScope()
////        {
////            string cert = txtScope.Text.Replace("\r\n", "\n").Trim();
////            string ext = txtScopeExt.Text.Replace("\r\n", "\n").Trim();

////            if (ext == "") return cert;
////            return CertHeading + "\n" + cert + "\n" + PlanExtHeading + "\n" + ext;
////        }

////        /// <summary>Accepts the assignment wording ("Perluasan...") and the plan wording ("Penambahan...").</summary>
////        private void SplitScope(string stored)
////        {
////            stored = (stored ?? "").Replace("\r\n", "\n");

////            int a = stored.IndexOf(AssignExtHeading, StringComparison.OrdinalIgnoreCase);
////            int p = stored.IndexOf(PlanExtHeading, StringComparison.OrdinalIgnoreCase);

////            int i; int len;
////            if (a >= 0 && (p < 0 || a < p)) { i = a; len = AssignExtHeading.Length; }
////            else if (p >= 0) { i = p; len = PlanExtHeading.Length; }
////            else
////            {
////                txtScope.Text = stored.Replace(CertHeading, "").Trim();
////                txtScopeExt.Text = "";
////                return;
////            }

////            txtScopeExt.Text = stored.Substring(i + len).Trim();
////            txtScope.Text = stored.Substring(0, i).Replace(CertHeading, "").Trim();
////        }

////        #endregion

////        #region Assignment

////        private void LoadAssignments()
////        {
////            ddlAssignment.DataSource = objBLL.GetAssignments(AuditStage);
////            ddlAssignment.DataTextField = "AssignmentText";
////            ddlAssignment.DataValueField = "AssignmentID";
////            ddlAssignment.DataBind();
////            ddlAssignment.Items.Insert(0, new ListItem("-- Select Assignment --", "0"));
////        }

////        private void LoadPreparedBy()
////        {
////            ddlPreparedBy.DataSource = (DataTable)ViewState["Employees"];
////            ddlPreparedBy.DataTextField = "EmployeeName";
////            ddlPreparedBy.DataValueField = "EmployeeID";
////            ddlPreparedBy.DataBind();
////            ddlPreparedBy.Items.Insert(0, new ListItem("--Select--", "0"));
////        }

////        protected void ddlAssignment_SelectedIndexChanged(object sender, EventArgs e)
////        {
////            if (ddlAssignment.SelectedIndex == 0) return;

////            DataSet ds = objBLL.LoadAssignment(Convert.ToInt32(ddlAssignment.SelectedValue));
////            if (ds.Tables[0].Rows.Count == 0) return;

////            DataRow r = ds.Tables[0].Rows[0];

////            int assignmentStage = Convert.ToInt32(r["AuditStage"]);
////            if (assignmentStage != AuditStage)
////            {
////                Alert("This assignment belongs to Stage " + assignmentStage + ".");
////                return;
////            }

////            DateTime start = Convert.ToDateTime(r["AuditStartDate"]);
////            DateTime end = Convert.ToDateTime(r["AuditEndDate"]);
////            string criteria = LSSM_LetterFormat.StandarAcuan(r["StandardCode"].ToString());

////            hfAssignmentID.Value = ddlAssignment.SelectedValue;
////            hfStage.Value = assignmentStage.ToString();
////            txtClient.Text = r["CompanyName"].ToString();
////            txtAddress.Text = r["CompanyAddress"].ToString();
////            txtLocation.Text = r["AuditLocation"].ToString();
////            txtRepresentative.Text = r["ContactPerson"].ToString();
////            SplitScope(r["CertificationScope"].ToString());
////            txtCriteria.Text = criteria;
////            txtCertType.Text = LSSM_PlanFormat.TipeAudit(AuditStage, r["CertificationType"].ToString());
////            txtAuditPeriod.Text = LSSM_LetterFormat.TanggalPenugasan(start, end);
////            txtAuditObjectives.Text = DefaultObjectives(criteria);

////            DataTable team = ds.Tables[1].Copy();
////            ViewState["Team"] = team;
////            BindTeam();

////            foreach (DataRow t in team.Rows)
////                if (t["TeamRole"].ToString() == "Lead Auditor")
////                    SetIfExists(ddlPreparedBy, t["EmployeeID"].ToString());

////            // refresh auditor dropdowns and give empty rows the first audit date
////            SaveSchedule();
////            foreach (DataRow s in ((DataTable)ViewState["Schedule"]).Rows)
////                if (s["AuditDate"].ToString() == "") s["AuditDate"] = Date(start);
////            BindSchedule();
////        }

////        #endregion

////        #region Load existing

////        private void LoadExisting(int id)
////        {
////            DataSet ds = objBLL.LoadPlan(id);
////            if (ds.Tables.Count < 3 || ds.Tables[0].Rows.Count == 0)
////            {
////                StartNew();
////                return;
////            }

////            DataRow r = ds.Tables[0].Rows[0];

////            // a Stage I / II plan belongs to the other page
////            int stage = Convert.ToInt32(r["AuditStage"]);
////            if (stage != AuditStage)
////            {
////                Response.Redirect("LSSM_AuditPlan.aspx?stage=" + stage + "&id=" + id);
////                return;
////            }

////            string aid = r["AssignmentID"].ToString();
////            if (ddlAssignment.Items.FindByValue(aid) == null)
////                ddlAssignment.Items.Add(new ListItem(r["AssignmentNo"] + " - " + r["CompanyName"], aid));
////            ddlAssignment.SelectedValue = aid;
////            ddlAssignment.Enabled = false;

////            hfPlanID.Value = id.ToString();
////            hfAssignmentID.Value = aid;
////            hfStage.Value = stage.ToString();
////            txtPlanNo.Text = r["PlanNo"].ToString();
////            txtPreparedDate.Text = Convert.IsDBNull(r["PreparedDate"]) ? "" : Date(r["PreparedDate"]);
////            txtClient.Text = r["CompanyName"].ToString();
////            txtAddress.Text = r["CompanyAddress"].ToString();
////            txtLocation.Text = r["AuditLocation"].ToString();
////            txtRepresentative.Text = r["ClientRepresentative"].ToString();
////            SplitScope(r["CertificationScope"].ToString());
////            txtCriteria.Text = r["AuditCriteria"].ToString();
////            txtCertType.Text = LSSM_PlanFormat.TipeAudit(stage, r["CertificationType"].ToString());
////            txtAuditPeriod.Text = LSSM_LetterFormat.TanggalPenugasan(
////                Convert.ToDateTime(r["AuditStartDate"]), Convert.ToDateTime(r["AuditEndDate"]));
////            txtMandays.Text = Convert.ToDecimal(r["AuditDuration"]).ToString("0.##", CultureInfo.InvariantCulture);
////            txtAuditObjectives.Text = r["AuditObjective"].ToString();
////            txtRemarks.Text = r["Remarks"].ToString();
////            SetIfExists(ddlLanguage, r["LanguageUsed"].ToString());
////            SetIfExists(ddlPreparedBy, r["PreparedBy"].ToString());

////            ViewState["Team"] = ds.Tables[1].Copy();
////            BindTeam();

////            DataTable s = NewScheduleTable(false);
////            foreach (DataRow x in ds.Tables[2].Rows)
////            {
////                string auditor = Convert.ToBoolean(x["IsAllAuditors"]) ? "ALL"
////                               : (Convert.IsDBNull(x["AuditorID"]) ? "" : x["AuditorID"].ToString());
////                s.Rows.Add(Date(x["AuditDate"]), Time(x["FromTime"]), Time(x["ToTime"]),
////                           x["ProcessName"].ToString(), auditor,
////                           x["Auditee"].ToString(), x["ClauseReference"].ToString());
////            }
////            if (s.Rows.Count == 0) s.Rows.Add("", "", "", "", "", "", "");

////            ViewState["Schedule"] = s;
////            BindSchedule();
////        }

////        #endregion

////        #region Team (read only) and Schedule

////        private void BindTeam()
////        {
////            gvTeam.DataSource = ViewState["Team"];
////            gvTeam.DataBind();
////        }

////        private DataTable NewScheduleTable(bool withBlankRow)
////        {
////            DataTable dt = new DataTable();
////            dt.Columns.Add("AuditDate");
////            dt.Columns.Add("FromTime");
////            dt.Columns.Add("ToTime");
////            dt.Columns.Add("ProcessName");
////            dt.Columns.Add("Auditor");
////            dt.Columns.Add("Auditee");
////            dt.Columns.Add("ClauseReference");
////            if (withBlankRow) dt.Rows.Add("", "", "", "", "", "", "");
////            return dt;
////        }

////        private void BindSchedule()
////        {
////            gvSchedule.DataSource = (DataTable)ViewState["Schedule"];
////            gvSchedule.DataBind();
////        }

////        protected void gvSchedule_RowDataBound(object sender, GridViewRowEventArgs e)
////        {
////            if (e.Row.RowType != DataControlRowType.DataRow) return;

////            DataRowView drv = (DataRowView)e.Row.DataItem;
////            DropDownList ddl = (DropDownList)e.Row.FindControl("ddlAuditor");

////            ddl.Items.Add(new ListItem("", ""));
////            ddl.Items.Add(new ListItem("All", "ALL"));

////            DataTable team = ViewState["Team"] as DataTable;
////            if (team != null)
////                foreach (DataRow t in team.Rows)
////                {
////                    string role = t["TeamRole"].ToString();
////                    if (role == "Observer" || role == "Translator") continue;
////                    ddl.Items.Add(new ListItem(t["EmployeeName"].ToString(), t["EmployeeID"].ToString()));
////                }

////            SetIfExists(ddl, Convert.ToString(drv["Auditor"]));
////        }

////        private void SaveSchedule()
////        {
////            DataTable dt = NewScheduleTable(false);

////            foreach (GridViewRow row in gvSchedule.Rows)
////            {
////                dt.Rows.Add(
////                    ((TextBox)row.FindControl("txtDate")).Text,
////                    ((TextBox)row.FindControl("txtFrom")).Text,
////                    ((TextBox)row.FindControl("txtTo")).Text,
////                    ((TextBox)row.FindControl("txtProcess")).Text,
////                    ((DropDownList)row.FindControl("ddlAuditor")).SelectedValue,
////                    ((TextBox)row.FindControl("txtAuditee")).Text,
////                    ((TextBox)row.FindControl("txtClause")).Text);
////            }
////            ViewState["Schedule"] = dt;
////        }

////        protected void btnAddRow_Click(object sender, EventArgs e)
////        {
////            SaveSchedule();
////            DataTable dt = (DataTable)ViewState["Schedule"];
////            string lastDate = dt.Rows.Count > 0 ? dt.Rows[dt.Rows.Count - 1]["AuditDate"].ToString() : "";
////            dt.Rows.Add(lastDate, "", "", "", "", "", "");
////            BindSchedule();
////        }

////        protected void gvSchedule_RowCommand(object sender, GridViewCommandEventArgs e)
////        {
////            if (e.CommandName != "DeleteRow") return;

////            SaveSchedule();
////            DataTable dt = (DataTable)ViewState["Schedule"];
////            int index = Convert.ToInt32(e.CommandArgument);
////            if (index >= 0 && index < dt.Rows.Count) dt.Rows.RemoveAt(index);
////            if (dt.Rows.Count == 0) dt.Rows.Add("", "", "", "", "", "", "");
////            BindSchedule();
////        }

////        #endregion

////        #region Save / Generate

////        private bool SavePlan(string status)
////        {
////            try
////            {
////                SaveSchedule();

////                LSSM_AuditPlan_Class obj = new LSSM_AuditPlan_Class();
////                obj.PlanID = ToInt(hfPlanID.Value);
////                obj.AssignmentID = ToInt(hfAssignmentID.Value);
////                obj.AuditStage = AuditStage;                        // 6
////                obj.PlanNo = txtPlanNo.Text;
////                obj.ClientRepresentative = txtRepresentative.Text;
////                obj.LanguageUsed = ddlLanguage.SelectedValue;
////                obj.AuditCriteria = txtCriteria.Text;
////                obj.CertificationScope = BuildScope();
////                obj.AuditObjective = txtAuditObjectives.Text;
////                obj.AuditDuration = ToDecimal(txtMandays.Text);
////                obj.Remarks = txtRemarks.Text;
////                obj.PreparedBy = ToInt(ddlPreparedBy.SelectedValue);
////                obj.PreparedDate = Convert.ToDateTime(txtPreparedDate.Text);
////                obj.Status = status;
////                obj.CreatedBy = Convert.ToInt32(Session["UserID"]);

////                foreach (DataRow dr in ((DataTable)ViewState["Schedule"]).Rows)
////                {
////                    // ignore completely empty rows
////                    if (dr["AuditDate"].ToString() == "" && dr["FromTime"].ToString() == "" &&
////                        dr["ProcessName"].ToString().Trim() == "") continue;

////                    DateTime d;
////                    if (!DateTime.TryParseExact(dr["AuditDate"].ToString(), "yyyy-MM-dd",
////                            CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
////                        throw new ApplicationException("Please enter a valid date for every schedule row.");

////                    TimeSpan from;
////                    if (!TimeSpan.TryParse(dr["FromTime"].ToString(), out from))
////                        throw new ApplicationException("Please enter the start time for every schedule row.");

////                    TimeSpan to;
////                    string auditor = dr["Auditor"].ToString();

////                    obj.Schedule.Add(new LSSM_AuditPlanSchedule_Class
////                    {
////                        AuditDate = d,
////                        FromTime = from,
////                        ToTime = TimeSpan.TryParse(dr["ToTime"].ToString(), out to) ? (TimeSpan?)to : null,
////                        ProcessName = dr["ProcessName"].ToString().Trim(),
////                        IsAllAuditors = auditor == "ALL",
////                        AuditorID = auditor == "ALL" ? 0 : ToInt(auditor),
////                        Auditee = dr["Auditee"].ToString().Trim(),
////                        ClauseReference = dr["ClauseReference"].ToString().Trim()
////                    });
////                }

////                hfPlanID.Value = objBLL.Save(obj).ToString();
////                Alert("Audit plan saved successfully");
////                return true;
////            }
////            catch (ApplicationException ex)
////            {
////                if (hfPlanID.Value == "")
////                    txtPlanNo.Text = objBLL.GenerateNo(DateTime.Today);
////                Alert(ex.Message);
////            }
////            catch (FormatException)
////            {
////                Alert("Please enter the plan date.");
////            }
////            return false;
////        }

////        protected void btnSave_Click(object sender, EventArgs e) { SavePlan("Draft"); }

////        protected void btnApprove_Click(object sender, EventArgs e) { SavePlan("Approved"); }

////        protected void btnGenerate_Click(object sender, EventArgs e)
////        {
////            if (string.IsNullOrEmpty(hfPlanID.Value))
////            {
////                Alert("Please save the audit plan before generating it.");
////                return;
////            }
////            ScriptManager.RegisterStartupScript(this, GetType(), "plan",
////                "window.open('LSSM_GenerateAuditPlan.aspx?id=" + hfPlanID.Value + "');", true);
////        }

////        protected void btnNext_Click(object sender, EventArgs e)
////        {
////            if (SavePlan("Draft"))
////                Response.Redirect(NextPage + "?PlanID=" + hfPlanID.Value + "&stage=" + AuditStage);
////        }

////        private void Alert(string message)
////        {
////            ScriptManager.RegisterStartupScript(this, GetType(), "msg",
////                "alert('" + message.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ") + "');", true);
////        }

////        #endregion
////    }
////}

//using LIMS.BLL;
//using LIMS.DAL;
//using LIMS.Models;
//using System;
//using System.Data;
//using System.Globalization;
//using System.Web.UI;
//using System.Web.UI.WebControls;

//namespace LIMS
//{
//    public partial class LSSM_SV_AuditPlan : System.Web.UI.Page
//    {
//        LSSM_AuditPlanBLL objBLL = new LSSM_AuditPlanBLL();

//        private const int AuditStage = 6;
//        private const string NextPage = "LSSM_SV_AttendanceRegister.aspx";
//        private const string CertHeading = "Ruang lingkup tersertifikasi:";
//        private const string AssignExtHeading = "Perluasan ruang lingkup:";
//        private const string PlanExtHeading = "Penambahan Ruang Lingkup:";

//        protected void Page_Load(object sender, EventArgs e)
//        {
//            lblTitle.Text = "Surveillance Audit Plan";

//            if (IsPostBack) return;

//            txtPreparedDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
//            ViewState["Employees"] = objBLL.GetAuditors();

//            LoadAssignments();
//            LoadPreparedBy();

//            int id;
//            if (int.TryParse(Request.QueryString["id"], out id))
//                LoadExisting(id);
//            else
//                StartNew();
//        }

//        private void StartNew()
//        {
//            txtPlanNo.Text = objBLL.GenerateNo(DateTime.Today);
//            ViewState["Schedule"] = NewScheduleTable(true);
//            BindTeam();
//            BindSchedule();
//        }

//        #region Helpers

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
//            return "Mengevaluasi penerapan sistem manajemen termasuk keefektifan penilaian kesesuaian dengan persyaratan sistem manajemen yang berlaku " + criteria;
//        }

//        private string BuildScope()
//        {
//            string cert = txtScope.Text.Replace("\r\n", "\n").Trim();
//            string ext = txtScopeExt.Text.Replace("\r\n", "\n").Trim();

//            if (ext == "") return cert;
//            return CertHeading + "\n" + cert + "\n" + PlanExtHeading + "\n" + ext;
//        }

//        private void SplitScope(string stored)
//        {
//            stored = (stored ?? "").Replace("\r\n", "\n");

//            int a = stored.IndexOf(AssignExtHeading, StringComparison.OrdinalIgnoreCase);
//            int p = stored.IndexOf(PlanExtHeading, StringComparison.OrdinalIgnoreCase);

//            int i; int len;
//            if (a >= 0 && (p < 0 || a < p)) { i = a; len = AssignExtHeading.Length; }
//            else if (p >= 0) { i = p; len = PlanExtHeading.Length; }
//            else
//            {
//                txtScope.Text = stored.Replace(CertHeading, "").Trim();
//                txtScopeExt.Text = "";
//                return;
//            }

//            txtScopeExt.Text = stored.Substring(i + len).Trim();
//            txtScope.Text = stored.Substring(0, i).Replace(CertHeading, "").Trim();
//        }

//        #endregion

//        #region Assignment

//        private void LoadAssignments()
//        {
//            ddlAssignment.DataSource = objBLL.GetAssignments(AuditStage);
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

//            DataSet ds = objBLL.LoadAssignment(Convert.ToInt32(ddlAssignment.SelectedValue));
//            if (ds.Tables[0].Rows.Count == 0) return;

//            DataRow r = ds.Tables[0].Rows[0];

//            int assignmentStage = Convert.ToInt32(r["AuditStage"]);
//            if (assignmentStage != AuditStage)
//            {
//                Alert("This assignment belongs to Stage " + assignmentStage + ".");
//                return;
//            }

//            DateTime start = Convert.ToDateTime(r["AuditStartDate"]);
//            DateTime end = Convert.ToDateTime(r["AuditEndDate"]);
//            string criteria = LSSM_LetterFormat.StandarAcuan(r["StandardCode"].ToString());

//            hfAssignmentID.Value = ddlAssignment.SelectedValue;
//            hfStage.Value = assignmentStage.ToString();
//            txtClient.Text = r["CompanyName"].ToString();
//            txtAddress.Text = r["CompanyAddress"].ToString();
//            txtLocation.Text = r["AuditLocation"].ToString();
//            txtRepresentative.Text = r["ContactPerson"].ToString();
//            SplitScope(r["CertificationScope"].ToString());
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
//                StartNew();
//                return;
//            }

//            DataRow r = ds.Tables[0].Rows[0];

//            int stage = Convert.ToInt32(r["AuditStage"]);
//            if (stage != AuditStage)
//            {
//                Response.Redirect("LSSM_AuditPlan.aspx?stage=" + stage + "&id=" + id);
//                return;
//            }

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
//            SplitScope(r["CertificationScope"].ToString());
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

//                LSSM_AuditPlan_Class obj = new LSSM_AuditPlan_Class();
//                obj.PlanID = ToInt(hfPlanID.Value);
//                obj.AssignmentID = ToInt(hfAssignmentID.Value);
//                obj.AuditStage = AuditStage;
//                obj.PlanNo = txtPlanNo.Text;
//                obj.ClientRepresentative = txtRepresentative.Text;
//                obj.LanguageUsed = ddlLanguage.SelectedValue;
//                obj.AuditCriteria = txtCriteria.Text;
//                obj.CertificationScope = BuildScope();
//                obj.AuditObjective = txtAuditObjectives.Text;
//                obj.AuditDuration = ToDecimal(txtMandays.Text);
//                obj.Remarks = txtRemarks.Text;
//                obj.PreparedBy = ToInt(ddlPreparedBy.SelectedValue);
//                obj.PreparedDate = Convert.ToDateTime(txtPreparedDate.Text);
//                obj.Status = status;
//                obj.CreatedBy = Convert.ToInt32(Session["UserID"]);

//                foreach (DataRow dr in ((DataTable)ViewState["Schedule"]).Rows)
//                {
//                    if (dr["AuditDate"].ToString() == "" && dr["FromTime"].ToString() == "" &&
//                        dr["ProcessName"].ToString().Trim() == "") continue;

//                    DateTime d;
//                    if (!DateTime.TryParseExact(dr["AuditDate"].ToString(), "yyyy-MM-dd",
//                            CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
//                        throw new ApplicationException("Please enter a valid date for every schedule row.");

//                    TimeSpan from;
//                    if (!TimeSpan.TryParse(dr["FromTime"].ToString(), out from))
//                        throw new ApplicationException("Please enter the start time for every schedule row.");

//                    TimeSpan to;
//                    string auditor = dr["Auditor"].ToString();

//                    obj.Schedule.Add(new LSSM_AuditPlanSchedule_Class
//                    {
//                        AuditDate = d,
//                        FromTime = from,
//                        ToTime = TimeSpan.TryParse(dr["ToTime"].ToString(), out to) ? (TimeSpan?)to : null,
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
//                Alert("Please enter the plan date.");
//            }
//            return false;
//        }

//        private void UpdateStatuses(int assignmentId)
//        {
//            int target = 35;
//            CM cm = new CM();

//            if (assignmentId > 0)
//                cm.UpdateAuditAssignmentStatus(assignmentId, target);

//            DataSet ds = objBLL.LoadAssignment(assignmentId);
//            if (ds.Tables[0].Rows.Count > 0)
//            {
//                int applicationId = Convert.ToInt32(ds.Tables[0].Rows[0]["ApplicationID"]);
//                if (applicationId > 0 && cm.GetApplicationStatus(applicationId) < target)
//                    cm.UpdateApplicationStatus(applicationId, target);
//            }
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
//                Response.Redirect(NextPage + "?PlanID=" + hfPlanID.Value + "&stage=" + AuditStage);
//        }

//        private void Alert(string message)
//        {
//            ScriptManager.RegisterStartupScript(this, GetType(), "msg",
//                "alert('" + message.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ") + "');", true);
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
    public partial class LSSM_SV_AuditPlan : System.Web.UI.Page
    {
        LSSM_AuditPlanBLL objBLL = new LSSM_AuditPlanBLL();

        private const int AuditStage = 6;

        private const string NextPage = "LSSM_SV_AttendanceRegister.aspx";

        private const string CertHeading = "Ruang lingkup tersertifikasi:";
        private const string AssignExtHeading = "Perluasan ruang lingkup:";
        private const string PlanExtHeading = "Penambahan Ruang Lingkup:";

        private static readonly int[] ReadyStatuses = { 34, 35 };

        protected void Page_Load(object sender, EventArgs e)
        {
            int applicationId;
            bool hasId = int.TryParse(Request.QueryString["id"], out applicationId);

            lblTitle.Text = "Surveillance Audit Plan";

            if (!IsPostBack && hasId && !IsReady(applicationId))
            {
                SetLocked(true);
                btnGenerate.Enabled = false;
                Alert("This application is not ready for a surveillance audit plan.");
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

        #region Status

        private bool IsReady(int applicationId)
        {
            int status = new CM().GetApplicationStatus(applicationId);
            return Array.IndexOf(ReadyStatuses, status) >= 0;
        }

        private void SetLocked(bool locked)
        {
            btnSave.Enabled = !locked;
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
            return "Mengevaluasi penerapan sistem manajemen termasuk keefektifan penilaian kesesuaian dengan persyaratan sistem manajemen yang berlaku " + criteria;
        }

        private string BuildScope()
        {
            string cert = txtScope.Text.Replace("\r\n", "\n").Trim();
            string ext = txtScopeExt.Text.Replace("\r\n", "\n").Trim();

            if (ext == "") return cert;
            return CertHeading + "\n" + cert + "\n" + PlanExtHeading + "\n" + ext;
        }

        private void SplitScope(string stored)
        {
            stored = (stored ?? "").Replace("\r\n", "\n");

            int a = stored.IndexOf(AssignExtHeading, StringComparison.OrdinalIgnoreCase);
            int p = stored.IndexOf(PlanExtHeading, StringComparison.OrdinalIgnoreCase);

            int i; int len;
            if (a >= 0 && (p < 0 || a < p)) { i = a; len = AssignExtHeading.Length; }
            else if (p >= 0) { i = p; len = PlanExtHeading.Length; }
            else
            {
                txtScope.Text = stored.Replace(CertHeading, "").Trim();
                txtScopeExt.Text = "";
                return;
            }

            txtScopeExt.Text = stored.Substring(i + len).Trim();
            txtScope.Text = stored.Substring(0, i).Replace(CertHeading, "").Trim();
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
            int assignmentId = new LSSM_AuditAssignmentBLL().GetAssignmentIdByApplication(applicationId, AuditStage);
            if (assignmentId <= 0)
            {
                NewBlankPlan();
                SetLocked(true);
                Alert("No surveillance assignment found for this application.");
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

            int planId = new CM().GetPlanIdByApplication(applicationId, AuditStage);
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

            int appId = Convert.ToInt32(r["ApplicationID"]);
            if (!IsReady(appId))
            {
                Alert("This assignment is not ready for the surveillance audit plan.");
                return false;
            }

            DateTime start = Convert.ToDateTime(r["AuditStartDate"]);
            DateTime end = Convert.ToDateTime(r["AuditEndDate"]);
            string criteria = LSSM_LetterFormat.StandarAcuan(r["StandardCode"].ToString());

            hfAssignmentID.Value = assignmentId.ToString();
            txtClient.Text = r["CompanyName"].ToString();
            txtAddress.Text = r["CompanyAddress"].ToString();
            txtLocation.Text = r["AuditLocation"].ToString();
            txtRepresentative.Text = r["ContactPerson"].ToString();
            SplitScope(r["CertificationScope"].ToString());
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
            txtPlanNo.Text = r["PlanNo"].ToString();
            txtPreparedDate.Text = Convert.IsDBNull(r["PreparedDate"]) ? "" : Date(r["PreparedDate"]);
            txtClient.Text = r["CompanyName"].ToString();
            txtAddress.Text = r["CompanyAddress"].ToString();
            txtLocation.Text = r["AuditLocation"].ToString();
            txtRepresentative.Text = r["ClientRepresentative"].ToString();
            SplitScope(r["CertificationScope"].ToString());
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
                Response.Redirect(NextPage + "?PlanID=" + hfPlanID.Value + "&stage=" + AuditStage);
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
                obj.CertificationScope = BuildScope();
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
            int target = 35;
            int open = 34;
            CM cm = new CM();

            DataSet asg = objBLL.LoadAssignment(assignmentId);
            if (asg.Tables.Count == 0 || asg.Tables[0].Rows.Count == 0) return;

            int applicationId = Convert.ToInt32(asg.Tables[0].Rows[0]["ApplicationID"]);

            if (cm.GetApplicationStatus(applicationId) >= open)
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

            int appId = Convert.ToInt32(a["ApplicationID"]);
            if (!IsReady(appId))
                return "This assignment is not at the surveillance audit plan step.";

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