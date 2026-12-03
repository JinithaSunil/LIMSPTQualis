using LIMS.BLL;
using LIMS.DAL;
using LIMS.Models;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class LSSM_S2_AuditAssignment : System.Web.UI.Page
    {
        LSSM_AuditAssignmentBLL objBLL = new LSSM_AuditAssignmentBLL();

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

            if (!IsPostBack && hasId && ResolveStage(applicationId) == 0)
            {
                btnSave.Enabled = false;
                btnAddMember.Enabled = false;
                Alert("This application is not ready for audit assignment.");
                return;
            }

            pnlS2Source.Visible = AuditStage == 2;
            txtCompany.ReadOnly = AuditStage == 2;
            lblTitle.Text = "Stage " + AuditStage + " Audit Team Assignment";

            if (IsPostBack) return;

            txtAssignmentDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            ViewState["Employees"] = objBLL.GetAuditors();

            if (AuditStage == 2) LoadStage1Reports();

            if (hasId)
                LoadByApplication(applicationId);
            else
                NewAssignment();
        }

        #region Stage resolution (ApplicationstatusID)

        // Stage I -> 1, Stage II -> 2, not ready -> 0
        private int? _resolvedStage;
        private int ResolveStage(int applicationId)
        {
            if (_resolvedStage.HasValue) return _resolvedStage.Value;

            CM cm = new CM();
            int saved = cm.GetStepStatus(applicationId, 19, 25);   // from assignment table (AuditStatusId)
            int appStatus = cm.GetApplicationStatus(applicationId); // used for a NEW assignment

            if (saved == 25) _resolvedStage = 2;   // Stage II row already saved
            else if (appStatus == 24) _resolvedStage = 2;   // Stage I verified, new Stage II assignment
            else if (saved == 19) _resolvedStage = 1;   // Stage I row already saved
            else if (appStatus == 18) _resolvedStage = 1;   // Service agreement done, new Stage I assignment
            else _resolvedStage = 0;   // not ready

            return _resolvedStage.Value;
        }

        #endregion

        #region Source (Stage I report - Stage II only)

        private void LoadStage1Reports()
        {
            ddlStage1Report.DataSource = objBLL.GetStage1Reports();
            ddlStage1Report.DataTextField = "ReportNo";
            ddlStage1Report.DataValueField = "ReportID";
            ddlStage1Report.DataBind();
            ddlStage1Report.Items.Insert(0, new ListItem("-- Select Report --", "0"));
        }

        protected void ddlStage1Report_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlStage1Report.SelectedIndex == 0) return;

            DataTable dt = objBLL.GetStage1ReportDetails(Convert.ToInt32(ddlStage1Report.SelectedValue));
            if (dt.Rows.Count == 0) return;

            FillOrganization(dt.Rows[0]);
            hfApplicationID.Value = dt.Columns.Contains("ApplicationID")
                ? Convert.ToString(dt.Rows[0]["ApplicationID"]) : hfApplicationID.Value;
        }

        private void FillOrganization(DataRow r)
        {
            txtCompany.Text = r["CustomerName"].ToString();
            txtAddress.Text = r["CompanyAddress"].ToString();
            txtTelephone.Text = r["Telephone"].ToString();
            txtContactPerson.Text = r["ContactPerson"].ToString();
            txtScope.Text = r["CertificationScope"].ToString();
            txtAuditLocation.Text = r["AuditLocation"].ToString();

            SetIfExists(ddlStandard, r["StandardCode"].ToString());
            SetIfExists(ddlCertificationType, r["CertificationType"].ToString());
        }

        private void SetIfExists(DropDownList ddl, string value)
        {
            ListItem item = ddl.Items.FindByValue(value);
            if (item != null) ddl.SelectedValue = value;
        }

        private static int ToInt(string s)
        {
            int i;
            int.TryParse(s, out i);
            return i;
        }

        private static string Val(DataRow r, string column)
        {
            return r.Table.Columns.Contains(column) ? Convert.ToString(r[column]) : "";
        }

        #endregion

        #region Load (by ApplicationID / existing assignment)

        private void NewAssignment()
        {
            txtAssignmentNo.Text = objBLL.GenerateAssignmentNo(DateTime.Today);
            CreateAuditTeamTable();
        }

        private void LoadByApplication(int applicationId)
        {
            hfApplicationID.Value = applicationId.ToString();

            int assignmentId = objBLL.GetAssignmentIdByApplication(applicationId, AuditStage);
            if (assignmentId > 0)
            {
                LoadExisting(assignmentId);
                return;
            }

            NewAssignment();

            DataTable app = objBLL.GetApplication(applicationId);
            if (app.Rows.Count > 0)
            {
                DataRow a = app.Rows[0];
                txtScope.Text = Convert.ToString(a["Scope"]);
                SetIfExists(ddlStandard, Convert.ToString(a["StandardCode"]));
                SetIfExists(ddlCertificationType, Convert.ToString(a["CertificationType"]));

                DataTable cust = objBLL.GetCustomerByEnquiry(ToInt(Convert.ToString(a["EnquiryID"])));
                if (cust.Rows.Count > 0) FillCustomer(cust.Rows[0], a);
            }

            if (AuditStage == 2) FillFromStage1(applicationId);
        }
        private void FillFromStage1(int applicationId)
        {
            int stage1Id = objBLL.GetAssignmentIdByApplication(applicationId, 1);
            if (stage1Id > 0)
            {
                DataSet ds = objBLL.LoadAssignment(stage1Id);
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataRow r = ds.Tables[0].Rows[0];
                    txtCompany.Text = r["CompanyName"].ToString();
                    txtAddress.Text = r["CompanyAddress"].ToString();
                    txtTelephone.Text = r["Telephone"].ToString();
                    txtContactPerson.Text = r["ContactPerson"].ToString();
                    txtScope.Text = r["CertificationScope"].ToString();
                    txtAuditLocation.Text = r["AuditLocation"].ToString();
                    SetIfExists(ddlStandard, r["StandardCode"].ToString());
                    SetIfExists(ddlCertificationType, r["CertificationType"].ToString());
                }
            }

            foreach (ListItem item in ddlStage1Report.Items)
            {
                int reportId = ToInt(item.Value);
                if (reportId <= 0) continue;

                DataTable dt = objBLL.GetStage1ReportDetails(reportId);
                if (dt.Rows.Count == 0 || !dt.Columns.Contains("ApplicationID")) continue;
                if (ToInt(Convert.ToString(dt.Rows[0]["ApplicationID"])) != applicationId) continue;

                ddlStage1Report.SelectedValue = item.Value;
                FillOrganization(dt.Rows[0]);
                break;
            }

            hfApplicationID.Value = applicationId.ToString();
        }
        private void FillCustomer(DataRow c, DataRow a)
        {
            txtCompany.Text = Val(c, "CompanyName");
            txtContactPerson.Text = Val(c, "ContactPerson");
            txtTelephone.Text = Val(c, "Mobile") != "" ? Val(c, "Mobile") : Val(c, "Telephone");
            txtAddress.Text = Val(c, "Address");
            txtAuditLocation.Text = Convert.ToString(a["MainSiteAddress"]);
        }

        private void LoadExisting(int id)
        {
            DataSet ds = objBLL.LoadAssignment(id);
            if (ds.Tables[0].Rows.Count == 0)
            {
                NewAssignment();
                return;
            }

            DataRow r = ds.Tables[0].Rows[0];

            hfAssignmentID.Value = id.ToString();
            hfApplicationID.Value = Convert.ToString(r["ApplicationID"]);
            txtAssignmentNo.Text = r["AssignmentNo"].ToString();
            txtAssignmentDate.Text = Convert.ToDateTime(r["AssignmentDate"]).ToString("yyyy-MM-dd");
            txtCompany.Text = r["CompanyName"].ToString();
            txtAddress.Text = r["CompanyAddress"].ToString();
            txtTelephone.Text = r["Telephone"].ToString();
            txtContactPerson.Text = r["ContactPerson"].ToString();
            txtScope.Text = r["CertificationScope"].ToString();
            txtAuditStart.Text = Convert.ToDateTime(r["AuditStartDate"]).ToString("yyyy-MM-dd");
            txtAuditEnd.Text = Convert.ToDateTime(r["AuditEndDate"]).ToString("yyyy-MM-dd");
            txtAuditLocation.Text = r["AuditLocation"].ToString();
            txtInstructions.Text = r["TeamLeaderRemarks"].ToString();

            SetIfExists(ddlStandard, r["StandardCode"].ToString());
            SetIfExists(ddlCertificationType, r["CertificationType"].ToString());
            SetIfExists(ddlStatus, r["Status"].ToString());
            SetIfExists(ddlStage1Report, Convert.ToString(r["Stage1ReportID"]));

            DataTable team = new DataTable();
            team.Columns.Add("Role");
            team.Columns.Add("EmployeeID");
            foreach (DataRow m in ds.Tables[1].Rows)
                team.Rows.Add(m["TeamRole"].ToString(), m["EmployeeID"].ToString());

            if (team.Rows.Count == 0) team.Rows.Add("Lead Auditor", "0");

            ViewState["AuditTeam"] = team;
            BindAuditTeam();
        }

        #endregion

        #region Audit Team

        private void CreateAuditTeamTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Role");
            dt.Columns.Add("EmployeeID");
            dt.Rows.Add("Lead Auditor", "0");

            ViewState["AuditTeam"] = dt;
            BindAuditTeam();
        }

        private void BindAuditTeam()
        {
            gvAuditTeam.DataSource = (DataTable)ViewState["AuditTeam"];
            gvAuditTeam.DataBind();
        }

        protected void gvAuditTeam_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;

            DataRowView drv = (DataRowView)e.Row.DataItem;

            DropDownList ddlEmp = (DropDownList)e.Row.FindControl("ddlEmployee");
            ddlEmp.DataSource = (DataTable)ViewState["Employees"];
            ddlEmp.DataTextField = "EmployeeName";
            ddlEmp.DataValueField = "EmployeeID";
            ddlEmp.DataBind();
            ddlEmp.Items.Insert(0, new ListItem("--Select--", "0"));

            SetIfExists(ddlEmp, Convert.ToString(drv["EmployeeID"]));
            SetIfExists((DropDownList)e.Row.FindControl("ddlRole"), Convert.ToString(drv["Role"]));
        }

        protected void btnAddMember_Click(object sender, EventArgs e)
        {
            SaveAuditTeam();

            DataTable dt = (DataTable)ViewState["AuditTeam"];
            dt.Rows.Add("Auditor", "0");
            ViewState["AuditTeam"] = dt;
            BindAuditTeam();
        }

        private void SaveAuditTeam()
        {
            DataTable dt = (DataTable)ViewState["AuditTeam"];
            dt.Rows.Clear();

            foreach (GridViewRow row in gvAuditTeam.Rows)
            {
                dt.Rows.Add(
                    ((DropDownList)row.FindControl("ddlRole")).SelectedValue,
                    ((DropDownList)row.FindControl("ddlEmployee")).SelectedValue);
            }
            ViewState["AuditTeam"] = dt;
        }

        #endregion

        #region Save / Cancel

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!SaveAssignment("Assigned")) return;

            ScriptManager.RegisterStartupScript(this, GetType(), "saved",
                "alert('Assignment saved successfully');window.open('LSSM_GenerateAssignment.aspx?id="
                + hfAssignmentID.Value + "');", true);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("LSSM_ApplicationList.aspx");
        }

        private bool SaveAssignment(string status)
        {
            try
            {
                SaveAuditTeam();

                string error = ValidateAssignment();
                if (error != "")
                {
                    Alert(error);
                    return false;
                }

                LSSM_AuditAssignment_Class obj = new LSSM_AuditAssignment_Class();

                obj.AssignmentID = ToInt(hfAssignmentID.Value);
                obj.AssignmentNo = txtAssignmentNo.Text;
                obj.AuditStage = AuditStage;
                obj.ApplicationID = ToInt(hfApplicationID.Value);

                if (AuditStage == 2)
                    obj.Stage1ReportID = ToInt(ddlStage1Report.SelectedValue);

                obj.AssignmentDate = Convert.ToDateTime(txtAssignmentDate.Text);
                obj.CompanyName = txtCompany.Text.Trim();
                obj.CompanyAddress = txtAddress.Text.Trim();
                obj.Telephone = txtTelephone.Text.Trim();
                obj.ContactPerson = txtContactPerson.Text.Trim();
                obj.CertificationScope = txtScope.Text.Trim();
                obj.StandardCode = ddlStandard.SelectedValue;
                obj.CertificationType = ddlCertificationType.SelectedValue;
                obj.AuditStartDate = Convert.ToDateTime(txtAuditStart.Text);
                obj.AuditEndDate = Convert.ToDateTime(txtAuditEnd.Text);
                obj.AuditLocation = txtAuditLocation.Text.Trim();
                obj.Instructions = txtInstructions.Text;
                obj.Status = status;
                obj.CreatedBy = Convert.ToInt32(Session["UserID"]);

                foreach (DataRow dr in ((DataTable)ViewState["AuditTeam"]).Rows)
                {
                    obj.Members.Add(new LSSM_AuditAssignmentMember_Class
                    {
                        Role = dr["Role"].ToString(),
                        EmployeeID = Convert.ToInt32(dr["EmployeeID"])
                    });
                }

                hfAssignmentID.Value = objBLL.Save(obj).ToString();
                SetIfExists(ddlStatus, status);

                UpdateStatuses(ToInt(hfAssignmentID.Value), obj.ApplicationID);
                return true;
            }
            catch (ApplicationException ex)
            {
                if (hfAssignmentID.Value == "")
                    txtAssignmentNo.Text = objBLL.GenerateAssignmentNo(DateTime.Today);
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
            int target = AuditStage == 1 ? 19 : 25;
            CM cm = new CM();

            if (assignmentId > 0)
                cm.UpdateAuditAssignmentStatus(assignmentId, target);

            if (applicationId > 0 && cm.GetApplicationStatus(applicationId) < target)
                cm.UpdateApplicationStatus(applicationId, target);
        }

        private string ValidateAssignment()
        {
            DateTime assignDate, start, end;
            string fmt = "yyyy-MM-dd";
            System.Globalization.CultureInfo ci = System.Globalization.CultureInfo.InvariantCulture;
            System.Globalization.DateTimeStyles ds = System.Globalization.DateTimeStyles.None;

            if (ToInt(hfApplicationID.Value) <= 0)
                return "Application is not identified. Please open this page from the application list.";

            //if (AuditStage == 2 && ToInt(ddlStage1Report.SelectedValue) <= 0)
            //    return "Please select the Stage I report.";

            if (txtCompany.Text.Trim() == "")
                return "Company name is required.";

            if (txtScope.Text.Trim() == "")
                return "Certification scope is required.";

            if (!DateTime.TryParseExact(txtAssignmentDate.Text.Trim(), fmt, ci, ds, out assignDate))
                return "Please enter a valid assignment date.";

            if (!DateTime.TryParseExact(txtAuditStart.Text.Trim(), fmt, ci, ds, out start))
                return "Please enter a valid audit start date.";

            if (!DateTime.TryParseExact(txtAuditEnd.Text.Trim(), fmt, ci, ds, out end))
                return "Please enter a valid audit end date.";

            if (end < start)
                return "Audit end date cannot be before the audit start date.";

            if (start < assignDate)
                return "Audit start date cannot be before the assignment date.";

            if (txtAuditLocation.Text.Trim() == "")
                return "Audit location is required.";

            DataTable team = (DataTable)ViewState["AuditTeam"];
            if (team == null || team.Rows.Count == 0)
                return "Please add at least one team member.";

            int leads = 0;
            System.Collections.Generic.HashSet<string> seen = new System.Collections.Generic.HashSet<string>();

            foreach (DataRow dr in team.Rows)
            {
                string emp = dr["EmployeeID"].ToString();
                if (emp == "0" || emp == "")
                    return "Please select an employee for every team member.";

                if (!seen.Add(emp))
                    return "The same employee cannot be added more than once.";

                if (dr["Role"].ToString() == "Lead Auditor") leads++;
            }

            if (leads != 1)
                return "Exactly one Lead Auditor is required.";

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