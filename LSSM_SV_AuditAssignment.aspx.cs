using LIMS.BLL;
using LIMS.DAL;
using LIMS.Models;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class LSSM_SV_AuditAssignment : System.Web.UI.Page
    {
        LSSM_AuditAssignmentBLL objBLL = new LSSM_AuditAssignmentBLL();

        private const int AuditStage = 6;
        private static readonly int[] ReadyStatuses = { 33, 34 };

        private const string TypeSurveillance = "Surveillance";
        private const string TypeSurveillanceExt = "Surveillance + Scope Extension";

        private const string CertScopeHeading = "Ruang lingkup tersertifikasi:";
        private const string ExtScopeHeading = "Perluasan ruang lingkup:";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            lblTitle.Text = "Surveillance Audit Team Assignment";
            txtAssignmentDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            ViewState["Employees"] = objBLL.GetAuditors();

            int applicationId;
            if (!int.TryParse(Request.QueryString["id"], out applicationId))
            {
                NewAssignment();
                return;
            }

            if (!IsReady(applicationId))
            {
                btnSave.Enabled = false;
                btnAddMember.Enabled = false;
                Alert("This application is not ready for surveillance audit assignment.");
                return;
            }

            LoadByApplication(applicationId);
        }

        private bool IsReady(int applicationId)
        {
            int status = new CM().GetApplicationStatus(applicationId);
            return Array.IndexOf(ReadyStatuses, status) >= 0;
        }

        #region Helpers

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

        private string BuildScope()
        {
            string cert = txtScope.Text.Replace("\r\n", "\n").Trim();
            string ext = txtScopeExt.Text.Replace("\r\n", "\n").Trim();

            if (ext == "") return cert;
            return CertScopeHeading + "\n" + cert + "\n" + ExtScopeHeading + "\n" + ext;
        }

        private void SplitScope(string stored)
        {
            stored = (stored ?? "").Replace("\r\n", "\n");
            int i = stored.IndexOf(ExtScopeHeading, StringComparison.Ordinal);

            if (i < 0)
            {
                txtScope.Text = stored.Trim();
                txtScopeExt.Text = "";
                return;
            }

            txtScopeExt.Text = stored.Substring(i + ExtScopeHeading.Length).Trim();
            txtScope.Text = stored.Substring(0, i).Replace(CertScopeHeading, "").Trim();
        }

        #endregion

        #region Load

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
            if (app.Rows.Count == 0) return;

            DataRow a = app.Rows[0];
            txtScope.Text = Convert.ToString(a["Scope"]);
            SetIfExists(ddlStandard, Convert.ToString(a["StandardCode"]));

            DataTable cust = objBLL.GetCustomerByEnquiry(ToInt(Convert.ToString(a["EnquiryID"])));
            if (cust.Rows.Count > 0) FillCustomer(cust.Rows[0], a);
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
            SplitScope(r["CertificationScope"].ToString());
            txtAuditStart.Text = Convert.ToDateTime(r["AuditStartDate"]).ToString("yyyy-MM-dd");
            txtAuditEnd.Text = Convert.ToDateTime(r["AuditEndDate"]).ToString("yyyy-MM-dd");
            txtAuditLocation.Text = r["AuditLocation"].ToString();
            txtInstructions.Text = r["TeamLeaderRemarks"].ToString();

            SetIfExists(ddlStandard, r["StandardCode"].ToString());
            SetIfExists(ddlStatus, r["Status"].ToString());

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

                LSSM_AuditAssignment_Class obj = new LSSM_AuditAssignment_Class();

                obj.AssignmentID = ToInt(hfAssignmentID.Value);
                obj.AssignmentNo = txtAssignmentNo.Text;
                obj.AuditStage = AuditStage;
                obj.ApplicationID = ToInt(hfApplicationID.Value);

                obj.AssignmentDate = Convert.ToDateTime(txtAssignmentDate.Text);
                obj.CompanyName = txtCompany.Text;
                obj.CompanyAddress = txtAddress.Text;
                obj.Telephone = txtTelephone.Text;
                obj.ContactPerson = txtContactPerson.Text;
                obj.CertificationScope = BuildScope();
                obj.StandardCode = ddlStandard.SelectedValue;
                obj.CertificationType = txtScopeExt.Text.Trim() != "" ? TypeSurveillanceExt : TypeSurveillance;
                obj.AuditStartDate = Convert.ToDateTime(txtAuditStart.Text);
                obj.AuditEndDate = Convert.ToDateTime(txtAuditEnd.Text);
                obj.AuditLocation = txtAuditLocation.Text;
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
                Alert("Please fill the assignment, audit start and audit end dates.");
            }
            return false;
        }

        private void UpdateStatuses(int assignmentId, int applicationId)
        {
            int target = 34; // SV-Audit Assignment
            CM cm = new CM();

            if (assignmentId > 0)
                cm.UpdateAuditAssignmentStatus(assignmentId, target);

            if (applicationId > 0 && cm.GetApplicationStatus(applicationId) < target)
                cm.UpdateApplicationStatus(applicationId, target);
        }

        private void Alert(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                "alert('" + message.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ") + "');", true);
        }

        #endregion
    }
}