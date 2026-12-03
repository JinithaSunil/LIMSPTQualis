using System;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using LIMS.BLL;
using LIMS.DAL;
using LIMS.Models;

namespace LIMS
{
    public partial class LSSM_S2_CorrectiveActionReport : System.Web.UI.Page
    {
        LSSM_CARBLL objBLL = new LSSM_CARBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            int applicationId, planID;

            if (int.TryParse(Request.QueryString["id"], out applicationId))
            {
                if (!IsAtStep(applicationId))
                {
                    HidePanels();
                    Alert("This application is not ready for the corrective action request.");
                    return;
                }

                int found = new CM().GetPlanIdByApplication(applicationId, 2);
                if (found <= 0)
                {
                    HidePanels();
                    Alert("Please save the Stage 2 audit plan first.");
                    return;
                }

                LoadCAR(found);
            }
            else if (int.TryParse(Request.QueryString["PlanID"], out planID))
                LoadCAR(planID);
            else
            {
                pnlMain.Visible = false;
                pnlPick.Visible = true;
                ddlPlan.DataSource = objBLL.GetPlans();
                ddlPlan.DataTextField = "PlanText";
                ddlPlan.DataValueField = "PlanID";
                ddlPlan.DataBind();
                ddlPlan.Items.Insert(0, new ListItem("-- Select Stage II Plan --", "0"));
            }
        }

        protected void ddlPlan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlPlan.SelectedIndex == 0) return;
            LoadCAR(Convert.ToInt32(ddlPlan.SelectedValue));
        }

        #region Status

        private bool IsAtStep(int applicationId)
        {
            CM cm = new CM();
            int appStatus = cm.GetApplicationStatus(applicationId);
            if (appStatus != 29 && appStatus != 30) return false;
            return cm.GetStepStatus(applicationId, 29, 30) > 0;
        }

        private DataRow LoadContext(int planID)
        {
            LSSM_AuditPlanBLL planBll = new LSSM_AuditPlanBLL();
            DataSet plan = planBll.LoadPlan(planID);
            if (plan.Tables.Count == 0 || plan.Tables[0].Rows.Count == 0) return null;

            int assignmentId = Convert.ToInt32(plan.Tables[0].Rows[0]["AssignmentID"]);

            DataSet asg = planBll.LoadAssignment(assignmentId);
            if (asg.Tables.Count == 0 || asg.Tables[0].Rows.Count == 0) return null;

            ViewState["AssignmentID"] = assignmentId;
            return asg.Tables[0].Rows[0];
        }

        private void HidePanels()
        {
            pnlMain.Visible = false;
            pnlPick.Visible = false;
        }

        private void UpdateStatuses(int assignmentId, int applicationId)
        {
            CM cm = new CM();

            if (cm.GetStepStatus(applicationId, 30) != 30)
                cm.UpdateAuditAssignmentStatus(assignmentId, 30);

            if (cm.GetApplicationStatus(applicationId) < 30)
                cm.UpdateApplicationStatus(applicationId, 30);
        }

        #endregion

        #region Helpers

        private static int ToInt(string s) { int i; int.TryParse(s, out i); return i; }

        private static string Date(object o) { return Convert.ToDateTime(o).ToString("yyyy-MM-dd"); }

        private static string Str(DataRow r, string column)
        {
            return r.Table.Columns.Contains(column) && !Convert.IsDBNull(r[column]) ? Convert.ToString(r[column]) : "";
        }

        private DataTable NewNCTable()
        {
            DataTable dt = new DataTable();
            foreach (string c in new[] { "Category", "ClauseNo", "Finding", "RootCause", "Correction", "Action", "VResult", "VDate" })
                dt.Columns.Add(c);
            return dt;
        }

        private DataTable NewObsTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Observation");
            dt.Columns.Add("Plan");
            return dt;
        }

        private static System.Collections.Generic.List<string> ParseLines(string text)
        {
            System.Collections.Generic.List<string> items = new System.Collections.Generic.List<string>();
            foreach (string raw in (text ?? "").Replace("\r\n", "\n").Split('\n'))
            {
                string line = raw.Trim();
                if (line == "") continue;

                Match m = Regex.Match(line, @"^(\d+\.|[a-zA-Z]\.|-)\s*(.*)$");
                if (m.Success) items.Add(m.Groups[2].Value);
                else if (items.Count > 0) items[items.Count - 1] += " " + line;
                else items.Add(line);
            }
            return items;
        }

        private void RefreshCounts()
        {
            int major = 0, minor = 0, obs = 0;

            DataTable nc = ViewState["NC"] as DataTable;
            if (nc != null)
                foreach (DataRow r in nc.Rows)
                {
                    if (r["Category"].ToString() == "Major") major++;
                    else if (r["Category"].ToString() == "Minor") minor++;
                }

            DataTable ob = ViewState["Obs"] as DataTable;
            if (ob != null) obs = ob.Rows.Count;

            txtMajor.Text = major.ToString();
            txtMinor.Text = minor.ToString();
            txtObservation.Text = obs.ToString();
            hfExpMajor.Value = major.ToString();
            hfExpMinor.Value = minor.ToString();
            hfExpObs.Value = obs.ToString();
        }

        #endregion

        #region Load

        private void LoadCAR(int planID)
        {
            DataSet ds = objBLL.Load(planID);
            if (ds.Tables[0].Rows.Count == 0)
            {
                HidePanels();
                Alert("Audit plan not found.");
                return;
            }

            DataRow p = ds.Tables[0].Rows[0];

            if (Convert.ToInt32(p["AuditStage"]) != 2)
            {
                HidePanels();
                Alert("The CAR is only for Stage II audits.");
                return;
            }

            DataRow a = LoadContext(planID);
            if (a == null)
            {
                HidePanels();
                Alert("The assignment of this plan was not found.");
                return;
            }

            int applicationId = Convert.ToInt32(a["ApplicationID"]);
            if (!IsAtStep(applicationId))
            {
                HidePanels();
                Alert("This application is not at the corrective action request step.");
                return;
            }

            DateTime start = Convert.ToDateTime(a["AuditStartDate"]);
            DateTime end = Convert.ToDateTime(a["AuditEndDate"]);

            ViewState["ApplicationID"] = applicationId;
            ViewState["AuditStart"] = start.Date;

            hfPlanID.Value = planID.ToString();
            pnlMain.Visible = true;
            pnlPick.Visible = false;

            txtCustomer.Text = p["CompanyName"].ToString();
            txtAuditCriteria.Text = p["AuditCriteria"].ToString();
            txtAuditType.Text = LSSM_PlanFormat.TipeAudit(2, p["CertificationType"].ToString());
            txtAuditDate.Text = Str(p, "AuditDateText").Trim() != "" ? Str(p, "AuditDateText")
                : LSSM_LetterFormat.TanggalPenugasan(start, end);
            txtScope.Text = p["CertificationScope"].ToString();
            txtLocation.Text = Str(p, "AuditLocation") != "" ? Str(p, "AuditLocation") : Str(a, "AuditLocation");

            gvAuditTeam.DataSource = ds.Tables[1];
            gvAuditTeam.DataBind();

            DataTable nc = NewNCTable();
            DataTable ob = NewObsTable();

            if (ds.Tables[2].Rows.Count > 0)
            {
                DataRow h = ds.Tables[2].Rows[0];
                hfSaved.Value = "1";
                txtCARNo.Text = h["CARNo"].ToString();
                txtCARDate.Text = Date(h["CARDate"]);

                foreach (DataRow r in ds.Tables[3].Rows)
                    nc.Rows.Add(r["Category"].ToString(), r["ClauseNo"].ToString(), r["Finding"].ToString(),
                                r["RootCause"].ToString(), r["Correction"].ToString(), r["CorrectiveAction"].ToString(),
                                r["VerificationResult"].ToString(),
                                Convert.IsDBNull(r["VerificationDate"]) ? "" : Date(r["VerificationDate"]));

                foreach (DataRow r in ds.Tables[4].Rows)
                    ob.Rows.Add(r["Observation"].ToString(), r["ImprovementPlan"].ToString());
            }
            else
            {
                txtCARNo.Text = objBLL.GenerateNo(DateTime.Today);
                txtCARDate.Text = DateTime.Today.ToString("yyyy-MM-dd");

                foreach (string o in ParseLines(Str(p, "Observations")))
                    ob.Rows.Add(o, "");

                nc.Rows.Add("Minor", "", "", "", "", "", "", "");
            }

            ViewState["NC"] = nc;
            ViewState["Obs"] = ob;
            BindNC();
            BindObs();
        }

        #endregion

        #region Grids

        private void BindNC()
        {
            gvCAR.DataSource = (DataTable)ViewState["NC"];
            gvCAR.DataBind();
            RefreshCounts();
        }

        private void BindObs()
        {
            gvObservation.DataSource = (DataTable)ViewState["Obs"];
            gvObservation.DataBind();
            RefreshCounts();
        }

        protected void gvCAR_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;
            DataRowView drv = (DataRowView)e.Row.DataItem;
            DropDownList ddl = (DropDownList)e.Row.FindControl("ddlCategory");
            ListItem item = ddl.Items.FindByValue(Convert.ToString(drv["Category"]));
            if (item != null) ddl.SelectedValue = item.Value;
        }

        private void ReadNC()
        {
            DataTable dt = NewNCTable();
            foreach (GridViewRow row in gvCAR.Rows)
                dt.Rows.Add(((DropDownList)row.FindControl("ddlCategory")).SelectedValue,
                            ((TextBox)row.FindControl("txtClause")).Text,
                            ((TextBox)row.FindControl("txtFinding")).Text,
                            ((TextBox)row.FindControl("txtRootCause")).Text,
                            ((TextBox)row.FindControl("txtCorrection")).Text,
                            ((TextBox)row.FindControl("txtAction")).Text,
                            ((TextBox)row.FindControl("txtVResult")).Text,
                            ((TextBox)row.FindControl("txtVDate")).Text);
            ViewState["NC"] = dt;
        }

        private void ReadObs()
        {
            DataTable dt = NewObsTable();
            foreach (GridViewRow row in gvObservation.Rows)
                dt.Rows.Add(((TextBox)row.FindControl("txtObservation")).Text,
                            ((TextBox)row.FindControl("txtPlan")).Text);
            ViewState["Obs"] = dt;
        }

        protected void btnAddNC_Click(object sender, EventArgs e)
        {
            ReadNC();
            ((DataTable)ViewState["NC"]).Rows.Add("Minor", "", "", "", "", "", "", "");
            BindNC();
        }

        protected void btnAddObs_Click(object sender, EventArgs e)
        {
            ReadObs();
            ((DataTable)ViewState["Obs"]).Rows.Add("", "");
            BindObs();
        }

        protected void gvCAR_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "DeleteRow") return;
            ReadNC();
            DataTable dt = (DataTable)ViewState["NC"];
            int index = Convert.ToInt32(e.CommandArgument);
            if (index >= 0 && index < dt.Rows.Count) dt.Rows.RemoveAt(index);
            BindNC();
        }

        protected void gvObservation_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "DeleteRow") return;
            ReadObs();
            DataTable dt = (DataTable)ViewState["Obs"];
            int index = Convert.ToInt32(e.CommandArgument);
            if (index >= 0 && index < dt.Rows.Count) dt.Rows.RemoveAt(index);
            BindObs();
        }

        #endregion

        #region Save / Generate

        private string ValidateCAR()
        {
            if (ViewState["ApplicationID"] == null || ViewState["AssignmentID"] == null ||
                ViewState["AuditStart"] == null || ViewState["NC"] == null || ViewState["Obs"] == null)
                return "Please open this page from the application list.";

            if (!IsAtStep((int)ViewState["ApplicationID"]))
                return "This application is not at the corrective action request step.";

            DateTime auditStart = (DateTime)ViewState["AuditStart"];
            CultureInfo ci = CultureInfo.InvariantCulture;

            if (txtCARNo.Text.Trim() == "")
                return "CAR number is missing.";

            DateTime carDate;
            if (!DateTime.TryParseExact(txtCARDate.Text.Trim(), "yyyy-MM-dd", ci, DateTimeStyles.None, out carDate))
                return "Please enter a valid CAR date.";

            if (carDate.Date < auditStart)
                return "CAR date cannot be before the audit start date (" + auditStart.ToString("dd-MMM-yyyy") + ").";

            DataTable nc = (DataTable)ViewState["NC"];
            DataTable ob = (DataTable)ViewState["Obs"];

            if (nc.Rows.Count == 0 && ob.Rows.Count == 0)
                return "Please add at least one non-conformity or observation.";

            int n = 0;
            foreach (DataRow r in nc.Rows)
            {
                n++;
                string prefix = "Non-conformity " + n + ": ";

                if (r["Category"].ToString() != "Major" && r["Category"].ToString() != "Minor")
                    return prefix + "please select the category.";
                if (r["ClauseNo"].ToString().Trim() == "")
                    return prefix + "please enter the clause.";
                if (r["Finding"].ToString().Trim() == "")
                    return prefix + "please enter the non-conformity.";
                if (r["RootCause"].ToString().Trim() == "")
                    return prefix + "please enter the root cause.";
                if (r["Correction"].ToString().Trim() == "")
                    return prefix + "please enter the correction.";
                if (r["Action"].ToString().Trim() == "")
                    return prefix + "please enter the corrective action.";

                if (r["VDate"].ToString().Trim() != "")
                {
                    DateTime d;
                    if (!DateTime.TryParseExact(r["VDate"].ToString().Trim(), "yyyy-MM-dd", ci, DateTimeStyles.None, out d))
                        return prefix + "please enter a valid verification date.";
                    if (d.Date < auditStart)
                        return prefix + "verification date cannot be before the audit start date.";
                }
            }

            n = 0;
            foreach (DataRow r in ob.Rows)
            {
                n++;
                string prefix = "Observation " + n + ": ";

                if (r["Observation"].ToString().Trim() == "")
                    return prefix + "please enter the finding.";
                if (r["Plan"].ToString().Trim() == "")
                    return prefix + "please enter the improvement plan.";
            }

            return "";
        }

        private bool SaveCAR(string status)
        {
            try
            {
                ReadNC();
                ReadObs();

                string error = ValidateCAR();
                if (error != "")
                {
                    BindNC();
                    BindObs();
                    Alert(error);
                    return false;
                }

                DataTable nc = (DataTable)ViewState["NC"];
                DataTable ob = (DataTable)ViewState["Obs"];

                LSSM_CAR_Class obj = new LSSM_CAR_Class();
                obj.PlanID = ToInt(hfPlanID.Value);
                obj.CARNo = txtCARNo.Text.Trim();
                obj.CARDate = DateTime.ParseExact(txtCARDate.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture);
                obj.Status = status;
                obj.CreatedBy = Convert.ToInt32(Session["UserID"]);

                int major = 0, minor = 0;
                int n = 1;
                foreach (DataRow r in nc.Rows)
                {
                    DateTime d;
                    bool hasDate = DateTime.TryParseExact(r["VDate"].ToString().Trim(), "yyyy-MM-dd",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out d);

                    if (r["Category"].ToString() == "Major") major++; else minor++;

                    obj.Items.Add(new LSSM_CARItem_Class
                    {
                        ItemNo = n++,
                        Category = r["Category"].ToString(),
                        ClauseNo = r["ClauseNo"].ToString().Trim(),
                        Finding = r["Finding"].ToString().Trim(),
                        RootCause = r["RootCause"].ToString().Trim(),
                        Correction = r["Correction"].ToString().Trim(),
                        CorrectiveAction = r["Action"].ToString().Trim(),
                        VerificationResult = r["VResult"].ToString().Trim(),
                        VerificationDate = hasDate ? (DateTime?)d : null
                    });
                }

                n = 1;
                foreach (DataRow r in ob.Rows)
                    obj.Observations.Add(new LSSM_CARObservation_Class
                    {
                        ObsNo = n++,
                        Observation = r["Observation"].ToString().Trim(),
                        ImprovementPlan = r["Plan"].ToString().Trim()
                    });

                obj.ExpectedMajor = major;
                obj.ExpectedMinor = minor;
                obj.ExpectedObservation = ob.Rows.Count;

                objBLL.Save(obj);
                hfSaved.Value = "1";

                UpdateStatuses((int)ViewState["AssignmentID"], (int)ViewState["ApplicationID"]);

                BindNC();
                BindObs();
                return true;
            }
            catch (ApplicationException ex)
            {
                if (hfSaved.Value != "1") txtCARNo.Text = objBLL.GenerateNo(DateTime.Today);
                BindNC();
                BindObs();
                Alert(ex.Message);
            }
            catch (FormatException)
            {
                Alert("Please enter valid dates.");
            }
            return false;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!SaveCAR("Draft")) return;

            ScriptManager.RegisterStartupScript(this, GetType(), "saved",
                "alert('CAR saved successfully');window.open('LSSM_GenerateCAR.aspx?PlanID="
                + hfPlanID.Value + "', '_blank');", true);
        }

        protected void btnComplete_Click(object sender, EventArgs e)
        {
            if (!SaveCAR("Completed")) return;

            ScriptManager.RegisterStartupScript(this, GetType(), "saved",
                "alert('CAR completed successfully');window.open('LSSM_GenerateCAR.aspx?PlanID="
                + hfPlanID.Value + "', '_blank');", true);
        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            if (hfSaved.Value != "1")
            {
                Alert("Please save the CAR before generating it.");
                return;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "car",
                "window.open('LSSM_GenerateCAR.aspx?PlanID=" + hfPlanID.Value + "', '_blank');", true);
        }

        private void Alert(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                "alert('" + message.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ") + "');", true);
        }

        #endregion
    }
}