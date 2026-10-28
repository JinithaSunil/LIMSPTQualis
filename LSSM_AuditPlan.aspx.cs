using LIMS.BLL;
using LIMS.Models;
using Syncfusion.Pdf.Barcode;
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

        // ?stage=1 -> Stage I, anything else -> Stage II
        private int AuditStage
        {
            get { return Request.QueryString["stage"] == "1" ? 1 : 2; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            lblTitle.Text = "Stage " + AuditStage + " Audit Plan";

            if (IsPostBack) return;

            txtPreparedDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            ViewState["Employees"] = objBLL.GetAuditors();

            LoadAssignments();
            LoadPreparedBy();

            int id;
            if (int.TryParse(Request.QueryString["id"], out id))
                LoadExisting(id);
            else
            {
                txtPlanNo.Text = objBLL.GenerateNo(DateTime.Today);
                ViewState["Schedule"] = NewScheduleTable(true);
                BindTeam();
                BindSchedule();
            }
        }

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

        #endregion

        #region Assignment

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

            DataSet ds = objBLL.LoadAssignment(Convert.ToInt32(ddlAssignment.SelectedValue));
            if (ds.Tables[0].Rows.Count == 0) return;

            DataRow r = ds.Tables[0].Rows[0];
            DateTime start = Convert.ToDateTime(r["AuditStartDate"]);
            DateTime end = Convert.ToDateTime(r["AuditEndDate"]);
            string criteria = LSSM_LetterFormat.StandarAcuan(r["StandardCode"].ToString());

            int assignmentStage = Convert.ToInt32(r["AuditStage"]);
            if (assignmentStage != AuditStage)
            {
                Alert("This assignment belongs to Stage " + assignmentStage + ".");
                return;
            }

            hfAssignmentID.Value = ddlAssignment.SelectedValue;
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

            // refresh auditor dropdowns and give empty rows the first audit date
            SaveSchedule();
            foreach (DataRow s in ((DataTable)ViewState["Schedule"]).Rows)
                if (s["AuditDate"].ToString() == "") s["AuditDate"] = Date(start);
            BindSchedule();
        }

        #endregion

        #region Load existing

        private void LoadExisting(int id)
        {
            DataSet ds = objBLL.LoadPlan(id);
            if (ds.Tables.Count < 3 || ds.Tables[0].Rows.Count == 0)
            {
                txtPlanNo.Text = objBLL.GenerateNo(DateTime.Today);
                ViewState["Schedule"] = NewScheduleTable(true);
                BindTeam();
                BindSchedule();
                return;
            }

            DataRow r = ds.Tables[0].Rows[0];

            int stage = Convert.ToInt32(r["AuditStage"]);
            if (stage != AuditStage)
                Response.Redirect(Request.Path + "?stage=" + stage + "&id=" + id);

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

        private bool SavePlan(string status)
        {
            try
            {
                SaveSchedule();

                LSSM_AuditPlan_Class obj = new LSSM_AuditPlan_Class();
                obj.PlanID = ToInt(hfPlanID.Value);
                obj.AssignmentID = ToInt(hfAssignmentID.Value);
                obj.AuditStage = ToInt(hfStage.Value) > 0 ? ToInt(hfStage.Value) : AuditStage;
                obj.PlanNo = txtPlanNo.Text;
                obj.ClientRepresentative = txtRepresentative.Text;
                obj.LanguageUsed = ddlLanguage.SelectedValue;
                obj.AuditCriteria = txtCriteria.Text;
                obj.CertificationScope = txtScope.Text;
                obj.AuditObjective = txtAuditObjectives.Text;
                obj.AuditDuration = ToDecimal(txtMandays.Text);
                obj.Remarks = txtRemarks.Text;
                obj.PreparedBy = ToInt(ddlPreparedBy.SelectedValue);
                obj.PreparedDate = Convert.ToDateTime(txtPreparedDate.Text);
                obj.Status = status;
                obj.CreatedBy = Convert.ToInt32(Session["UserID"]);

                foreach (DataRow dr in ((DataTable)ViewState["Schedule"]).Rows)
                {
                    // ignore completely empty rows
                    if (dr["AuditDate"].ToString() == "" && dr["FromTime"].ToString() == "" &&
                        dr["ProcessName"].ToString().Trim() == "") continue;

                    DateTime d;
                    if (!DateTime.TryParseExact(dr["AuditDate"].ToString(), "yyyy-MM-dd",
                            CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
                        throw new ApplicationException("Please enter a valid date for every schedule row.");

                    TimeSpan from;
                    if (!TimeSpan.TryParse(dr["FromTime"].ToString(), out from))
                        throw new ApplicationException("Please enter the start time for every schedule row.");

                    TimeSpan to;
                    string auditor = dr["Auditor"].ToString();

                    obj.Schedule.Add(new LSSM_AuditPlanSchedule_Class
                    {
                        AuditDate = d,
                        FromTime = from,
                        ToTime = TimeSpan.TryParse(dr["ToTime"].ToString(), out to) ? (TimeSpan?)to : null,
                        ProcessName = dr["ProcessName"].ToString().Trim(),
                        IsAllAuditors = auditor == "ALL",
                        AuditorID = auditor == "ALL" ? 0 : ToInt(auditor),
                        Auditee = dr["Auditee"].ToString().Trim(),
                        ClauseReference = dr["ClauseReference"].ToString().Trim()
                    });
                }

                hfPlanID.Value = objBLL.Save(obj).ToString();
                Alert("Audit plan saved successfully");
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
                Alert("Please enter the plan date.");
            }
            return false;
        }

        protected void btnSave_Click(object sender, EventArgs e) { SavePlan("Draft"); }

        protected void btnApprove_Click(object sender, EventArgs e) { SavePlan("Approved"); }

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
            if (SavePlan("Draft"))
                Response.Redirect("LSSM_S2_Attendance.aspx?PlanID=" + hfPlanID.Value + "&stage=" + AuditStage);
        }

        private void Alert(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                "alert('" + message.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ") + "');", true);
        }

        #endregion
    }
}