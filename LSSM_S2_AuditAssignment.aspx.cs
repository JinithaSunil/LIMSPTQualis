//using System;
//using System.Data;
//using System.Web.UI;
//using System.Web.UI.WebControls;
//using LIMS.BLL;
//using LIMS.Models;

//namespace LIMS
//{
//    public partial class LSSM_S2_AuditAssignment : System.Web.UI.Page
//    {
//        // For the Stage I page copy this file and change this to 1.
//        private const int AuditStage = 2;

//        LSSM_AuditAssignmentBLL objBLL = new LSSM_AuditAssignmentBLL();

//        protected void Page_Load(object sender, EventArgs e)
//        {
//            if (!IsPostBack)
//            {
//                txtAssignmentDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
//                LoadStage1Reports();
//                ViewState["Employees"] = objBLL.GetAuditors();
//                txtAssignmentNo.Text = objBLL.GenerateAssignmentNo(DateTime.Today);
//                CreateAuditTeamTable();
//            }
//        }

//        private void LoadStage1Reports()
//        {
//            ddlStage1Report.DataSource = objBLL.GetStage1Reports();
//            ddlStage1Report.DataTextField = "ReportNo";
//            ddlStage1Report.DataValueField = "ReportID";
//            ddlStage1Report.DataBind();
//            ddlStage1Report.Items.Insert(0, new ListItem("-- Select Report --", "0"));
//        }

//        protected void ddlStage1Report_SelectedIndexChanged(object sender, EventArgs e)
//        {
//            if (ddlStage1Report.SelectedIndex == 0) return;

//            DataTable dt = objBLL.GetStage1ReportDetails(Convert.ToInt32(ddlStage1Report.SelectedValue));
//            if (dt.Rows.Count == 0) return;

//            DataRow r = dt.Rows[0];
//            txtCompany.Text = r["CustomerName"].ToString();
//            txtAddress.Text = r["CompanyAddress"].ToString();
//            txtTelephone.Text = r["Telephone"].ToString();
//            txtContactPerson.Text = r["ContactPerson"].ToString();
//            txtScope.Text = r["CertificationScope"].ToString();
//            txtAuditLocation.Text = r["AuditLocation"].ToString();

//            SetIfExists(ddlStandard, r["StandardCode"].ToString());
//            SetIfExists(ddlCertificationType, r["CertificationType"].ToString());
//        }

//        private void SetIfExists(DropDownList ddl, string value)
//        {
//            ListItem item = ddl.Items.FindByValue(value);
//            if (item != null) ddl.SelectedValue = value;
//        }

//        #region Audit Team

//        private void CreateAuditTeamTable()
//        {
//            DataTable dt = new DataTable();
//            dt.Columns.Add("Role");
//            dt.Columns.Add("EmployeeID");

//            DataRow dr = dt.NewRow();
//            dr["Role"] = "Lead Auditor";
//            dr["EmployeeID"] = "0";
//            dt.Rows.Add(dr);

//            ViewState["AuditTeam"] = dt;
//            BindAuditTeam();
//        }

//        private void BindAuditTeam()
//        {
//            gvAuditTeam.DataSource = (DataTable)ViewState["AuditTeam"];
//            gvAuditTeam.DataBind();
//        }

//        // FIX: this must be wired in the aspx:  OnRowDataBound="gvAuditTeam_RowDataBound"
//        protected void gvAuditTeam_RowDataBound(object sender, GridViewRowEventArgs e)
//        {
//            if (e.Row.RowType != DataControlRowType.DataRow) return;

//            DataRowView drv = (DataRowView)e.Row.DataItem;

//            DropDownList ddlEmp = (DropDownList)e.Row.FindControl("ddlEmployee");
//            ddlEmp.DataSource = (DataTable)ViewState["Employees"];
//            ddlEmp.DataTextField = "EmployeeName";
//            ddlEmp.DataValueField = "EmployeeID";
//            ddlEmp.DataBind();
//            ddlEmp.Items.Insert(0, new ListItem("--Select--", "0"));

//            // restore previous selections after rebind
//            SetIfExists(ddlEmp, Convert.ToString(drv["EmployeeID"]));
//            SetIfExists((DropDownList)e.Row.FindControl("ddlRole"), Convert.ToString(drv["Role"]));
//        }

//        protected void btnAddMember_Click(object sender, EventArgs e)
//        {
//            SaveAuditTeam();
//            DataTable dt = (DataTable)ViewState["AuditTeam"];
//            DataRow dr = dt.NewRow();
//            dr["Role"] = "Auditor";
//            dr["EmployeeID"] = "0";
//            dt.Rows.Add(dr);
//            ViewState["AuditTeam"] = dt;
//            BindAuditTeam();
//        }

//        private void SaveAuditTeam()
//        {
//            DataTable dt = (DataTable)ViewState["AuditTeam"];
//            dt.Rows.Clear();

//            foreach (GridViewRow row in gvAuditTeam.Rows)
//            {
//                DataRow dr = dt.NewRow();
//                dr["Role"] = ((DropDownList)row.FindControl("ddlRole")).SelectedValue;
//                dr["EmployeeID"] = ((DropDownList)row.FindControl("ddlEmployee")).SelectedValue;
//                dt.Rows.Add(dr);
//            }
//            ViewState["AuditTeam"] = dt;
//        }

//        #endregion

//        protected void btnSave_Click(object sender, EventArgs e) { SaveAssignment("Draft"); }

//        protected void btnSubmit_Click(object sender, EventArgs e) { SaveAssignment("Assigned"); }

//        private void SaveAssignment(string status)
//        {
//            try
//            {
//                SaveAuditTeam();

//                LSSM_AuditAssignment_Class obj = new LSSM_AuditAssignment_Class();

//                obj.AssignmentID = hfAssignmentID.Value == "" ? 0 : Convert.ToInt32(hfAssignmentID.Value);
//                obj.AssignmentNo = txtAssignmentNo.Text;
//                obj.AuditStage = AuditStage;
//                obj.Stage1ReportID = Convert.ToInt32(ddlStage1Report.SelectedValue);
//                obj.AssignmentDate = Convert.ToDateTime(txtAssignmentDate.Text);
//                obj.CompanyName = txtCompany.Text;
//                obj.CompanyAddress = txtAddress.Text;
//                obj.Telephone = txtTelephone.Text;
//                obj.ContactPerson = txtContactPerson.Text;
//                obj.CertificationScope = txtScope.Text;
//                obj.StandardCode = ddlStandard.SelectedValue;
//                obj.CertificationType = ddlCertificationType.SelectedValue;
//                obj.AuditStartDate = Convert.ToDateTime(txtAuditStart.Text);
//                obj.AuditEndDate = Convert.ToDateTime(txtAuditEnd.Text);
//                obj.AuditLocation = txtAuditLocation.Text;
//                obj.Instructions = txtInstructions.Text;
//                obj.Status = status;
//                obj.CreatedBy = Convert.ToInt32(Session["UserID"]);

//                foreach (DataRow dr in ((DataTable)ViewState["AuditTeam"]).Rows)
//                {
//                    obj.Members.Add(new LSSM_AuditAssignmentMember_Class
//                    {
//                        Role = dr["Role"].ToString(),
//                        EmployeeID = Convert.ToInt32(dr["EmployeeID"])
//                    });
//                }

//                hfAssignmentID.Value = objBLL.Save(obj).ToString();
//                Alert("Assignment saved successfully");
//            }
//            catch (ApplicationException ex)
//            {
//                Alert(ex.Message);
//            }
//            catch (FormatException)
//            {
//                Alert("Please fill the dates and select a Stage I report.");
//            }
//        }

//        protected void btnGenerate_Click(object sender, EventArgs e)
//        {
//            if (string.IsNullOrEmpty(hfAssignmentID.Value))
//            {
//                Alert("Please save the assignment before generating the letter.");
//                return;
//            }
//            Response.Redirect(objBLL.GenerateAssignmentLetter(Convert.ToInt32(hfAssignmentID.Value)));
//        }

//        private void Alert(string message)
//        {
//            ScriptManager.RegisterStartupScript(this, GetType(), "msg",
//                "alert('" + message.Replace("'", "\\'") + "');", true);
//        }
//    }
//}

using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using LIMS.BLL;
using LIMS.Models;

namespace LIMS
{
    public partial class LSSM_S2_AuditAssignment : System.Web.UI.Page
    {
        LSSM_AuditAssignmentBLL objBLL = new LSSM_AuditAssignmentBLL();

        // ?stage=1 -> Stage I, anything else -> Stage II
        private int AuditStage
        {
            get { return Request.QueryString["stage"] == "1" ? 1 : 2; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            pnlS2Source.Visible = AuditStage == 2;
            txtCompany.ReadOnly = AuditStage == 2;   // Stage I: typed manually
            lblTitle.Text = "Stage " + AuditStage + " Audit Team Assignment";

            if (IsPostBack) return;

            txtAssignmentDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            ViewState["Employees"] = objBLL.GetAuditors();

            if (AuditStage == 2) LoadStage1Reports();

            int id;
            if (int.TryParse(Request.QueryString["id"], out id))
                LoadExisting(id);
            else
            {
                txtAssignmentNo.Text = objBLL.GenerateAssignmentNo(DateTime.Today);
                CreateAuditTeamTable();
            }
        }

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
                ? Convert.ToString(dt.Rows[0]["ApplicationID"]) : "";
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

        #endregion

        #region Load existing

        private void LoadExisting(int id)
        {
            DataSet ds = objBLL.LoadAssignment(id);
            if (ds.Tables[0].Rows.Count == 0)
            {
                txtAssignmentNo.Text = objBLL.GenerateAssignmentNo(DateTime.Today);
                CreateAuditTeamTable();
                return;
            }

            DataRow r = ds.Tables[0].Rows[0];

            int stage = Convert.ToInt32(r["AuditStage"]);
            if (stage != AuditStage)
                Response.Redirect(Request.Path + "?stage=" + stage + "&id=" + id);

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

        #region Save / Generate

        protected void btnSave_Click(object sender, EventArgs e) { SaveAssignment("Draft"); }

        protected void btnSubmit_Click(object sender, EventArgs e) { SaveAssignment("Assigned"); }

        private void SaveAssignment(string status)
        {
            try
            {
                SaveAuditTeam();

                LSSM_AuditAssignment_Class obj = new LSSM_AuditAssignment_Class();

                obj.AssignmentID = ToInt(hfAssignmentID.Value);
                obj.AssignmentNo = txtAssignmentNo.Text;
                obj.AuditStage = AuditStage;

                if (AuditStage == 2)
                {
                    obj.Stage1ReportID = ToInt(ddlStage1Report.SelectedValue);
                    obj.ApplicationID = ToInt(hfApplicationID.Value);
                }

                obj.AssignmentDate = Convert.ToDateTime(txtAssignmentDate.Text);
                obj.CompanyName = txtCompany.Text;
                obj.CompanyAddress = txtAddress.Text;
                obj.Telephone = txtTelephone.Text;
                obj.ContactPerson = txtContactPerson.Text;
                obj.CertificationScope = txtScope.Text;
                obj.StandardCode = ddlStandard.SelectedValue;
                obj.CertificationType = ddlCertificationType.SelectedValue;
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
                Alert("Assignment saved successfully");
            }
            catch (ApplicationException ex)
            {
                // the number may have been taken by someone else
                if (hfAssignmentID.Value == "")
                    txtAssignmentNo.Text = objBLL.GenerateAssignmentNo(DateTime.Today);
                Alert(ex.Message);
            }
            catch (FormatException)
            {
                Alert("Please fill the dates (and select the Stage I report for Stage II).");
            }
        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(hfAssignmentID.Value))
            {
                Alert("Please save the assignment before generating the letter.");
                return;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "letter",
                "window.open('LSSM_GenerateAssignment.aspx?id=" + hfAssignmentID.Value + "');", true);
        }

        private void Alert(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                "alert('" + message.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ") + "');", true);
        }

        #endregion
    }
}