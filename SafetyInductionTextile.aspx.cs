using LIMS.DAL;
using System;
using System.Web.UI;

namespace LIMS
{
    public partial class SafetyInductionTextile : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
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

            IAT objCM = new IAT();

            try
            {
                string[] answers = new string[]
                {
                    chkQ1.Checked ? "Ya" : "Tidak",
                    chkQ2.Checked ? "Ya" : "Tidak",
                    chkQ3.Checked ? "Ya" : "Tidak",
                    chkQ4.Checked ? "Ya" : "Tidak",
                    chkQ5.Checked ? "Ya" : "Tidak",
                    chkQ6.Checked ? "Ya" : "Tidak",
                    chkQ7.Checked ? "Ya" : "Tidak",
                    chkQ8.Checked ? "Ya" : "Tidak"
                };

                int newId = objCM.InsertSafetyInduction(
                    "TEXTILE",
                    "00",
                    txtDate.Text.Trim(),
                    txtName.Text.Trim(),
                    txtPosition.Text.Trim(),
                    txtCompany.Text.Trim(),
                    null,
                    answers,
                    null,
                    null,
                    organizationId,
                    employeeId);

                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Safety Induction saved successfully.";
                ClearForm();
            }
            catch (Exception ex)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Error saving Safety Induction: " + ex.Message;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            txtName.Text = "";
            txtPosition.Text = "";
            txtCompany.Text = "";
            chkQ1.Checked = false;
            chkQ2.Checked = false;
            chkQ3.Checked = false;
            chkQ4.Checked = false;
            chkQ5.Checked = false;
            chkQ6.Checked = false;
            chkQ7.Checked = false;
            chkQ8.Checked = false;
        }
    }
}
