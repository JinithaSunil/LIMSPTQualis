using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using LIMS.BLL;
using LIMS.Models;

namespace LIMS
{
    public partial class LSSM_AttendanceRegister : System.Web.UI.Page
    {
        private const string QualisName = "PT Qualis Indonesia";

        LSSM_AttendanceBLL objBLL = new LSSM_AttendanceBLL();

        // only used by the plan picker (page opened without ?PlanID=)
        private int PickerStage
        {
            get { return Request.QueryString["stage"] == "1" ? 1 : 2; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            int planID;
            if (int.TryParse(Request.QueryString["PlanID"], out planID))
                LoadRegister(planID);
            else
            {
                pnlMain.Visible = false;
                pnlPick.Visible = true;
                LoadPlans();
            }
        }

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
                pnlMain.Visible = false;
                pnlPick.Visible = false;
                Alert("Audit plan not found.");
                return;
            }

            DataRow p = ds.Tables[0].Rows[0];
            int stage = Convert.ToInt32(p["AuditStage"]);   // stage comes from the assignment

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
                // already saved
                DataRow h = ds.Tables[2].Rows[0];
                hfSaved.Value = "1";
                txtAuditDate.Text = Convert.ToDateTime(h["AttendanceDate"]).ToString("yyyy-MM-dd");
                txtAuditTime.Text = h["AuditTime"].ToString();

                foreach (DataRow r in ds.Tables[3].Rows)
                    rows.Rows.Add(r["EmployeeName"].ToString(), r["Department"].ToString());
            }
            else
            {
                // new: date/time from the plan, auditors from the team, client people from Stage I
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

        private bool SaveRegister(string status)
        {
            try
            {
                ReadRows();

                LSSM_Attendance_Class obj = new LSSM_Attendance_Class();
                int planID;
                int.TryParse(hfPlanID.Value, out planID);

                obj.PlanID = planID;
                obj.AttendanceDate = Convert.ToDateTime(txtAuditDate.Text);
                obj.AuditTime = txtAuditTime.Text.Trim();
                obj.Status = status;
                obj.CreatedBy = Convert.ToInt32(Session["UserID"]);

                foreach (DataRow dr in ((DataTable)ViewState["Rows"]).Rows)
                    obj.Rows.Add(new LSSM_AttendanceRow_Class
                    {
                        EmployeeName = dr["Name"].ToString().Trim(),
                        Department = dr["Department"].ToString().Trim()
                    });

                objBLL.Save(obj);
                hfSaved.Value = "1";
                Alert("Attendance register saved successfully");
                return true;
            }
            catch (ApplicationException ex)
            {
                Alert(ex.Message);
            }
            catch (FormatException)
            {
                Alert("Please enter the date.");
            }
            return false;
        }

        protected void btnSave_Click(object sender, EventArgs e) { SaveRegister("Draft"); }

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