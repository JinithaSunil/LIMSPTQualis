using LIMS.DAL;
using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class ImpartialityStatement : System.Web.UI.Page
    {
        private const string DocumentNo = "TSQ-QMS-FM-027";
        private const string RevisionNo = "02";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtStatementDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            if (Session["EmployeeID"] == null)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Employee ID not found in session. Please log in again.";
                return;
            }
            int employeeId = Convert.ToInt32(Session["EmployeeID"]);

            if (Session["OrganizationID"] == null)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Organization ID not found in session. Please log in again.";
                return;
            }
            int organizationId = Convert.ToInt32(Session["OrganizationID"]);

            List<string> selectedRoles = new List<string>();
            foreach (ListItem item in cblRoles.Items)
            {
                if (item.Selected) selectedRoles.Add(item.Value);
            }

            if (selectedRoles.Count == 0)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Please select at least one position.";
                return;
            }

            if (!chkAgree.Checked)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Please confirm the statement.";
                return;
            }

            IAT objCM = new IAT();

            try
            {
                objCM.InsertImpartialityStatement(
                    ddlDeptCode.SelectedValue,
                    txtFullName.Text.Trim(),
                    txtDepartmentName.Text.Trim(),
                    txtAssignmentNo.Text.Trim(),
                    DateTime.Parse(txtStatementDate.Text.Trim()),
                    string.Join(", ", selectedRoles),
                    txtOtherRole.Text.Trim(),
                    txtSignName.Text.Trim(),
                    DocumentNo,
                    RevisionNo,
                    organizationId,
                    employeeId);

                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Saved successfully.";
                ClearForm();
            }
            catch (Exception ex)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Error saving: " + ex.Message;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            ddlDeptCode.SelectedIndex = 0;
            txtFullName.Text = "";
            txtDepartmentName.Text = "";
            txtAssignmentNo.Text = "";
            txtStatementDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            txtOtherRole.Text = "";
            txtSignName.Text = "";
            cblRoles.ClearSelection();
            chkAgree.Checked = false;
        }
    }
}