using LIMS.DAL;
using System;
using System.Web.UI;

namespace LIMS
{
    public partial class SafetyInductionIAT : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                txtParafDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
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
                    rblQ1.SelectedValue,
                    rblQ2.SelectedValue,
                    rblQ3.SelectedValue,
                    rblQ4.SelectedValue,
                    rblQ5.SelectedValue,
                    rblQ6.SelectedValue,
                    rblQ7.SelectedValue,
                    rblQ8.SelectedValue
                };

                int newId = objCM.InsertSafetyInduction(
                    "IAT",
                    "01",
                    txtDate.Text.Trim(),
                    txtName.Text.Trim(),
                    txtPosition.Text.Trim(),
                    txtCompany.Text.Trim(),
                    txtLocation.Text.Trim(),
                    answers,
                    txtParafName.Text.Trim(),
                    txtParafDate.Text.Trim(),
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
            txtLocation.Text = "";
            txtParafName.Text = "";
            txtParafDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            rblQ1.ClearSelection();
            rblQ2.ClearSelection();
            rblQ3.ClearSelection();
            rblQ4.ClearSelection();
            rblQ5.ClearSelection();
            rblQ6.ClearSelection();
            rblQ7.ClearSelection();
            rblQ8.ClearSelection();
        }
    }
}
