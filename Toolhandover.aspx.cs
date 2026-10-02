using LIMS.DAL;
using System;
using System.Web.UI;

namespace LIMS
{
    public partial class Toolhandover : System.Web.UI.Page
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

            int employeeId = 0;
            if (Session["EmployeeID"] != null)
            {
                employeeId = Convert.ToInt32(Session["EmployeeID"]);
            }
            else
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Employee ID not found in session. Please log in again.";
                return;
            }

            int organizationId = 0;
            if (Session["OrganizationID"] != null)
            {
                organizationId = Convert.ToInt32(Session["OrganizationID"]);
            }
            else
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Organization ID not found in session. Please log in again.";
                return;
            }

            IAT objCM = new IAT();

            try
            {
                int newHandoverId = objCM.InsertToolHandover(
                    txtDate.Text.Trim(),
                    txtGiverName.Text.Trim(),
                    txtDepartment.Text.Trim(),
                    txtRecipientName.Text.Trim(),
                    txtToolName.Text.Trim(),
                    txtInventoryCode.Text.Trim(),
                    txtSpecification.Text.Trim(),
                    Convert.ToInt32(txtQuantity.Text.Trim()),
                    txtPlannedReturnDate.Text.Trim(),
                    txtBorrowDate.Text.Trim(),
                    txtBorrowSignatoryName.Text.Trim(),
                    txtBorrowCondition.Text.Trim(),
                    txtActualReturnDate.Text.Trim(),
                    txtReturnSignatoryName.Text.Trim(),
                    txtReturnCondition.Text.Trim(),
                    organizationId,
                    employeeId);

              //  AuditLogger.Log("ToolHandover", "Insert", "Tool Handover Created - ID: " + newHandoverId, employeeId);

                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Tool Handover saved successfully.";
                ClearForm();
                string reportUrl = ResolveUrl("~/GenerateToolHandover.aspx?ID=" + newHandoverId);
                string script = $"window.open('{reportUrl}', '_blank');";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "openReport", script, true);
            }
            catch (Exception ex)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Error saving Tool Handover: " + ex.Message;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            txtGiverName.Text = "";
            txtDepartment.Text = "";
            txtRecipientName.Text = "";
            txtToolName.Text = "";
            txtInventoryCode.Text = "";
            txtSpecification.Text = "";
            txtQuantity.Text = "";
            txtPlannedReturnDate.Text = "";
            txtBorrowDate.Text = "";
            txtBorrowSignatoryName.Text = "";
            txtBorrowCondition.Text = "";
            txtActualReturnDate.Text = "";
            txtReturnSignatoryName.Text = "";
            txtReturnCondition.Text = "";
        }
    }
}
