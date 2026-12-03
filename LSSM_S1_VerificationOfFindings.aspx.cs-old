using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using LIMS.BLL;
using LIMS.DAL;
using LIMS.Models;

namespace LIMS
{
    public partial class LSSM_S1_VerificationOfFindings : System.Web.UI.Page
    {
        private const string UploadFolder = "~/Uploads/Verification/";
        private const int MaxUploadBytes = 5 * 1024 * 1024;
        private static readonly string[] AllowedExt = { ".jpg", ".jpeg", ".png", ".gif", ".pdf", ".doc", ".docx", ".xls", ".xlsx" };

        LSSM_VerificationBLL objBLL = new LSSM_VerificationBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            ViewState["Employees"] = objBLL.GetAuditors();
            ddlVerifier.DataSource = (DataTable)ViewState["Employees"];
            ddlVerifier.DataTextField = "EmployeeName";
            ddlVerifier.DataValueField = "EmployeeID";
            ddlVerifier.DataBind();
            ddlVerifier.Items.Insert(0, new ListItem("--Select--", "0"));

            int applicationId, planID;

            if (int.TryParse(Request.QueryString["id"], out applicationId))
            {
                if (!IsAtStep(applicationId))
                {
                    HidePanels();
                    Alert("This application is not ready for the verification of findings.");
                    return;
                }

                int found = new CM().GetPlanIdByApplication(applicationId, 1);
                if (found <= 0)
                {
                    HidePanels();
                    Alert("Please save the Stage 1 audit plan first.");
                    return;
                }

                LoadVerification(found);
            }
            else if (int.TryParse(Request.QueryString["PlanID"], out planID))
                LoadVerification(planID);
            else
            {
                pnlMain.Visible = false;
                pnlPick.Visible = true;
                ddlPlan.DataSource = objBLL.GetPlans();
                ddlPlan.DataTextField = "PlanText";
                ddlPlan.DataValueField = "PlanID";
                ddlPlan.DataBind();
                ddlPlan.Items.Insert(0, new ListItem("-- Select Stage I Plan --", "0"));
            }
        }

        protected void ddlPlan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlPlan.SelectedIndex == 0) return;
            LoadVerification(Convert.ToInt32(ddlPlan.SelectedValue));
        }

        #region Status

        private bool IsAtStep(int applicationId)
        {
            CM cm = new CM();
            int appStatus = cm.GetApplicationStatus(applicationId);
            if (appStatus != 23 && appStatus != 24) return false;
            return cm.GetStepStatus(applicationId, 23, 24) > 0;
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

        private void UpdateStatuses(int assignmentId, int applicationId)
        {
            CM cm = new CM();

            if (cm.GetStepStatus(applicationId, 24) != 24)
                cm.UpdateAuditAssignmentStatus(assignmentId, 24);

            if (cm.GetApplicationStatus(applicationId) < 24)
                cm.UpdateApplicationStatus(applicationId, 24);
        }

        #endregion

        #region Helpers

        private static string Date(object o) { return Convert.ToDateTime(o).ToString("yyyy-MM-dd"); }

        private void SetIfExists(DropDownList ddl, string value)
        {
            ListItem item = ddl.Items.FindByValue(value);
            if (item != null) ddl.SelectedValue = value;
        }

        private static string Names(DataTable team, params string[] roles)
        {
            List<string> l = new List<string>();
            foreach (DataRow r in team.Rows)
                if (Array.IndexOf(roles, r["TeamRole"].ToString()) >= 0) l.Add(r["EmployeeName"].ToString());
            return string.Join(" & ", l.ToArray());
        }

        private static List<string> ParseItems(string text)
        {
            List<string> items = new List<string>();
            foreach (string raw in (text ?? "").Replace("\r\n", "\n").Split('\n'))
            {
                string line = raw.Trim();
                if (line == "") continue;

                Match m = Regex.Match(line, @"^\d+[\.\)]\s*(.*)$");
                if (m.Success) items.Add(m.Groups[1].Value);
                else if (items.Count > 0) items[items.Count - 1] += " " + line;
                else items.Add(line);
            }
            return items;
        }

        private DataTable NewItemsTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ItemNo");
            dt.Columns.Add("NCText");
            dt.Columns.Add("Corrective");
            dt.Columns.Add("Status");
            dt.Columns.Add("Date");
            dt.Columns.Add("Remarks");
            dt.Columns.Add("File");
            return dt;
        }

        #endregion

        #region Load

        private void LoadVerification(int planID)
        {
            DataSet ds = objBLL.Load(planID);
            if (ds.Tables[0].Rows.Count == 0)
            {
                HidePanels();
                Alert("Audit plan not found.");
                return;
            }

            DataRow p = ds.Tables[0].Rows[0];

            if (Convert.ToInt32(p["AuditStage"]) != 1)
            {
                HidePanels();
                Alert("Verification of findings is only for Stage I audits.");
                return;
            }

            int assignmentId, applicationId;
            if (!LoadContext(planID, out assignmentId, out applicationId))
            {
                HidePanels();
                Alert("The assignment of this plan was not found.");
                return;
            }

            if (!IsAtStep(applicationId))
            {
                HidePanels();
                Alert("This application is not at the verification of findings step.");
                return;
            }

            ViewState["AssignmentID"] = assignmentId;
            ViewState["ApplicationID"] = applicationId;

            DataTable team = ds.Tables[1];
            string certType = p["CertificationType"].ToString();

            hfPlanID.Value = planID.ToString();
            pnlMain.Visible = true;
            pnlPick.Visible = false;

            txtPlanNo.Text = p["PlanNo"].ToString();
            txtClient.Text = p["CompanyName"].ToString();
            txtCriteria.Text = p["AuditCriteria"].ToString();
            txtAuditType.Text = (certType == "Initial" ? "Sertifikasi Awal" : certType) + " – Audit Stage 1";
            txtAuditDate.Text = Convert.IsDBNull(p["AuditDateText"]) || p["AuditDateText"].ToString().Trim() == ""
            ? LSSM_LetterFormat.TanggalPenugasan(Convert.ToDateTime(p["AuditStartDate"]), Convert.ToDateTime(p["AuditEndDate"]))
            : p["AuditDateText"].ToString();
            txtScope.Text = p["CertificationScope"].ToString();
            txtTeam.Text = string.Join(" & ", new[] {
                Names(team, "Lead Auditor"), Names(team, "Auditor", "Auditor in Trainee") }).Trim(' ', '&');

            DataTable items = NewItemsTable();

            if (ds.Tables[2].Rows.Count > 0)
            {
                DataRow h = ds.Tables[2].Rows[0];
                hfSaved.Value = "1";
                txtVerificationDate.Text = Date(h["VerificationDate"]);
                SetIfExists(ddlVerifier, h["VerifiedBy"].ToString());
                txtStatus.Text = h["Status"].ToString();
                txtOverallRemarks.Text = h["OverallRemarks"].ToString();
                ListItem d = rblDecision.Items.FindByValue(h["Decision"].ToString());
                if (d != null) rblDecision.SelectedValue = d.Value;

                foreach (DataRow r in ds.Tables[3].Rows)
                    items.Rows.Add(r["ItemNo"].ToString(), r["NCText"].ToString(), r["CorrectiveAction"].ToString(),
                                   r["VerificationStatus"].ToString(),
                                   Convert.IsDBNull(r["VerificationDate"]) ? "" : Date(r["VerificationDate"]),
                                   r["VerificationRemarks"].ToString(), r["EvidenceFile"].ToString());
            }
            else
            {
                string today = DateTime.Today.ToString("yyyy-MM-dd");
                txtVerificationDate.Text = today;

                foreach (DataRow t in team.Rows)
                    if (t["TeamRole"].ToString() == "Lead Auditor")
                        SetIfExists(ddlVerifier, t["EmployeeID"].ToString());

                if (!Convert.IsDBNull(p["PotentialNC"]) && p["PotentialNC"].ToString().Trim() != "")
                {
                    List<string> list = ParseItems(p["PotentialNC"].ToString());
                    for (int i = 0; i < list.Count; i++)
                        items.Rows.Add((i + 1).ToString(), list[i], "", "Accepted", today, "", "");
                }

                if (items.Rows.Count == 0)
                    items.Rows.Add("1", "", "", "Accepted", today, "", "");
            }

            ViewState["Items"] = items;
            BindItems();
        }

        private void BindItems()
        {
            gvVerification.DataSource = (DataTable)ViewState["Items"];
            gvVerification.DataBind();
        }

        protected void gvVerification_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;

            DataRowView drv = (DataRowView)e.Row.DataItem;
            SetIfExists((DropDownList)e.Row.FindControl("ddlVerification"), Convert.ToString(drv["Status"]));

            string file = Convert.ToString(drv["File"]);
            if (file != "")
            {
                HyperLink lnk = (HyperLink)e.Row.FindControl("lnkFile");
                lnk.NavigateUrl = ResolveUrl(file);
                lnk.Text = "View attachment";
                lnk.Visible = true;
            }
        }
        protected void btnAddFinding_Click(object sender, EventArgs e)
        {
            try
            {
                ReadItems(Convert.ToInt32(hfPlanID.Value));

                DataTable dt = (DataTable)ViewState["Items"];
                string today = DateTime.Today.ToString("yyyy-MM-dd");
                dt.Rows.Add((dt.Rows.Count + 1).ToString(), "", "", "Accepted", today, "", "");
                BindItems();
            }
            catch (ApplicationException ex)
            {
                BindItems();
                Alert(ex.Message);
            }
        }

        protected void gvVerification_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "DeleteRow") return;

            try
            {
                ReadItems(Convert.ToInt32(hfPlanID.Value));

                DataTable dt = (DataTable)ViewState["Items"];
                int index = Convert.ToInt32(e.CommandArgument);
                if (index >= 0 && index < dt.Rows.Count) dt.Rows.RemoveAt(index);

                for (int i = 0; i < dt.Rows.Count; i++)
                    dt.Rows[i]["ItemNo"] = (i + 1).ToString();

                BindItems();
            }
            catch (ApplicationException ex)
            {
                BindItems();
                Alert(ex.Message);
            }
        }
        #endregion

        #region Save / Generate

        private void ReadItems(int planID)
        {
            DataTable dt = (DataTable)ViewState["Items"];

            for (int i = 0; i < gvVerification.Rows.Count && i < dt.Rows.Count; i++)
            {
                GridViewRow row = gvVerification.Rows[i];
                dt.Rows[i]["Corrective"] = ((TextBox)row.FindControl("txtCorrective")).Text;
                dt.Rows[i]["Status"] = ((DropDownList)row.FindControl("ddlVerification")).SelectedValue;
                dt.Rows[i]["Date"] = ((TextBox)row.FindControl("txtDate")).Text;
                dt.Rows[i]["Remarks"] = ((TextBox)row.FindControl("txtRemarks")).Text;
                dt.Rows[i]["NCText"] = ((TextBox)row.FindControl("txtNC")).Text;

                FileUpload fu = (FileUpload)row.FindControl("fuEvidence");
                if (!fu.HasFile) continue;

                string ext = Path.GetExtension(fu.FileName).ToLowerInvariant();
                if (Array.IndexOf(AllowedExt, ext) < 0)
                    throw new ApplicationException("Finding " + dt.Rows[i]["ItemNo"] + ": file type not allowed.");
                if (fu.PostedFile.ContentLength > MaxUploadBytes)
                    throw new ApplicationException("Finding " + dt.Rows[i]["ItemNo"] + ": file is larger than 5 MB.");

                string folder = Server.MapPath(UploadFolder + planID + "/");
                Directory.CreateDirectory(folder);
                string name = Guid.NewGuid().ToString("N") + ext;
                fu.SaveAs(Path.Combine(folder, name));
                dt.Rows[i]["File"] = UploadFolder + planID + "/" + name;
            }
        }

        private string ValidateVerification()
        {
            if (ViewState["AssignmentID"] == null || ViewState["ApplicationID"] == null || ViewState["Items"] == null)
                return "Please open this page from the application list.";

            int applicationId = (int)ViewState["ApplicationID"];
            int assignmentId = (int)ViewState["AssignmentID"];

            if (!IsAtStep(applicationId))
                return "This application is not at the verification of findings step.";

            DataSet asg = new LSSM_AuditPlanBLL().LoadAssignment(assignmentId);
            if (asg.Tables.Count == 0 || asg.Tables[0].Rows.Count == 0)
                return "The assignment was not found.";

            DateTime auditStart = Convert.ToDateTime(asg.Tables[0].Rows[0]["AuditStartDate"]).Date;

            DateTime vDate;
            if (!DateTime.TryParseExact(txtVerificationDate.Text.Trim(), "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out vDate))
                return "Please enter a valid verification date.";

            if (vDate.Date < auditStart)
                return "Verification date cannot be before the audit start date (" + auditStart.ToString("dd-MMM-yyyy") + ").";

            if (ddlVerifier.SelectedValue == "0" || ddlVerifier.SelectedValue == "")
                return "Please select who verified the findings.";

            if (string.IsNullOrEmpty(rblDecision.SelectedValue))
                return "Please select the decision.";

            DataTable items = (DataTable)ViewState["Items"];
           

            foreach (DataRow r in items.Rows)
            {
                string prefix = "Finding " + r["ItemNo"] + ": ";

                if (r["NCText"].ToString().Trim() == "")
                    return prefix + "please enter the non-conformity.";
                if (r["Corrective"].ToString().Trim() == "")
                    return prefix + "please enter the corrective action.";

                if (r["Status"].ToString() == "")
                    return prefix + "please select the verification status.";

                DateTime d;
                if (!DateTime.TryParseExact(r["Date"].ToString(), "yyyy-MM-dd",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
                    return prefix + "please enter a valid verification date.";

                if (d.Date < auditStart)
                    return prefix + "date cannot be before the audit start date.";
            }

            return "";
        }

        private bool SaveVerification(string status)
        {
            try
            {
                int planID = Convert.ToInt32(hfPlanID.Value);
                ReadItems(planID);

                string error = ValidateVerification();
                if (error != "")
                {
                    BindItems();
                    Alert(error);
                    return false;
                }

                LSSM_Verification_Class obj = new LSSM_Verification_Class();
                obj.PlanID = planID;
                obj.VerificationDate = DateTime.ParseExact(txtVerificationDate.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture);
                int verifier;
                int.TryParse(ddlVerifier.SelectedValue, out verifier);
                obj.VerifiedBy = verifier;
                obj.Decision = rblDecision.SelectedValue;
                obj.OverallRemarks = txtOverallRemarks.Text.Trim();
                obj.Status = status;
                obj.Stage2Eligible = status == "Approved" && obj.Decision != "NotApproved";
                obj.CreatedBy = Convert.ToInt32(Session["UserID"]);

                foreach (DataRow r in ((DataTable)ViewState["Items"]).Rows)
                {
                    DateTime d = DateTime.ParseExact(r["Date"].ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture);

                    obj.Items.Add(new LSSM_VerificationItem_Class
                    {
                        ItemNo = Convert.ToInt32(r["ItemNo"]),
                        NCText = r["NCText"].ToString(),
                        CorrectiveAction = r["Corrective"].ToString().Trim(),
                        VerificationStatus = r["Status"].ToString(),
                        VerificationDate = d,
                        VerificationRemarks = r["Remarks"].ToString().Trim(),
                        EvidenceFile = r["File"].ToString() == "" ? null : r["File"].ToString()
                    });
                }

                objBLL.Save(obj);
                hfSaved.Value = "1";
                txtStatus.Text = status;
                BindItems();

                //if (obj.Stage2Eligible)
                //    UpdateStatuses((int)ViewState["AssignmentID"], (int)ViewState["ApplicationID"]);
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

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!SaveVerification("Draft")) return;

            ScriptManager.RegisterStartupScript(this, GetType(), "saved",
                "alert('Verification saved successfully');window.open('LSSM_GenerateVerification.aspx?PlanID="
                + hfPlanID.Value + "', '_blank');", true);
        }

        protected void btnApprove_Click(object sender, EventArgs e)
        {
            if (!SaveVerification("Approved")) return;

            ScriptManager.RegisterStartupScript(this, GetType(), "saved",
                "alert('Verification approved successfully');window.open('LSSM_GenerateVerification.aspx?PlanID="
                + hfPlanID.Value + "', '_blank');", true);
        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            if (hfSaved.Value != "1")
            {
                Alert("Please save the verification before generating the report.");
                return;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "ver",
                "window.open('LSSM_GenerateVerification.aspx?PlanID=" + hfPlanID.Value + "');", true);
        }

        private void Alert(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                "alert('" + message.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ") + "');", true);
        }

        #endregion
    }
}