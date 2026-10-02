using System;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using LIMS.DAL;

namespace LIMS
{
    public partial class Toolverification : Page
    {
        private static readonly string[] ChecklistQuestions = new string[]
        {
            "Does the Tool specification match the request?",
            "Does the Tool function properly?",
            "Is there any defect in the Tool?",
            "Is the Tool routinely maintained?",
            "Has the Tool been calibrated/verified?",
            "If yes, when was the Tool last calibrated/verified and what is the status of that last calibration/verification?",
            "Are the instruction manual, warranty and calibration certificate available?"
        };

        private DataTable ChecklistTable
        {
            get
            {
                if (ViewState["ChecklistTable"] == null)
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add("SNo", typeof(int));
                    dt.Columns.Add("Question", typeof(string));
                    dt.Columns.Add("ActualCondition", typeof(string));
                    dt.Columns.Add("SupportingDocument", typeof(string));
                    dt.Columns.Add("VerificationResult", typeof(string));

                    for (int i = 0; i < ChecklistQuestions.Length; i++)
                    {
                        dt.Rows.Add(i + 1, ChecklistQuestions[i], "", "", "");
                    }

                    ViewState["ChecklistTable"] = dt;
                }
                return (DataTable)ViewState["ChecklistTable"];
            }
            set { ViewState["ChecklistTable"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                BindChecklistGrid();
            }
        }

        private void BindChecklistGrid()
        {
            gvChecklist.DataSource = ChecklistTable;
            gvChecklist.DataBind();
        }

        private void SyncChecklistTableFromGrid()
        {
            DataTable dt = ChecklistTable;
            foreach (GridViewRow row in gvChecklist.Rows)
            {
                if (row.RowType != DataControlRowType.DataRow) continue;
                int sNo = Convert.ToInt32(gvChecklist.DataKeys[row.RowIndex].Value);
                TextBox txtActual = (TextBox)row.FindControl("txtActual");
                TextBox txtSupportingDocument = (TextBox)row.FindControl("txtSupportingDocument");
                DropDownList ddlVerification = (DropDownList)row.FindControl("ddlVerification");

                DataRow dr = dt.Select("SNo = " + sNo).FirstOrDefault();
                if (dr != null)
                {
                    dr["ActualCondition"] = txtActual.Text.Trim();
                    dr["SupportingDocument"] = txtSupportingDocument.Text.Trim();
                    dr["VerificationResult"] = ddlVerification.SelectedValue;
                }
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            SyncChecklistTableFromGrid();
            DataTable checklistRows = ChecklistTable;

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
                string verificationDate = txtDate.Text.Trim();

                int newVerificationId = objCM.InsertToolVerification(
                    verificationDate,
                    txtToolName.Text.Trim(),
                    txtToolCode.Text.Trim(),
                    txtCity.Text.Trim(),
                    txtVerifierName.Text.Trim(),
                    organizationId,
                    employeeId);

                foreach (DataRow row in checklistRows.Rows)
                {
                    objCM.InsertToolVerificationDetail(
                        newVerificationId,
                        row.Field<int>("SNo"),
                        row.Field<string>("Question"),
                        row.Field<string>("ActualCondition"),
                        row.Field<string>("SupportingDocument"),
                        row.Field<string>("VerificationResult"));
                }

                //AuditLogger.Log("ToolVerification", "Insert", "Tool Verification Created - ID: " + newVerificationId, employeeId);

                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Tool Verification saved successfully.";

                ClearForm();

                string reportUrl = ResolveUrl("~/GenerateToolVerification.aspx?ID=" + newVerificationId);
                string script = $"window.open('{reportUrl}', '_blank');";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "openReport", script, true);

            }
            catch (Exception ex)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Error saving Tool Verification: " + ex.Message;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            txtToolName.Text = "";
            txtToolCode.Text = "";
            txtCity.Text = "";
            txtVerifierName.Text = "";

            ViewState["ChecklistTable"] = null;
            BindChecklistGrid();
        }
    }
}
