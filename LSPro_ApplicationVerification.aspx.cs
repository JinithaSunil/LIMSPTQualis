using LIMS.BLL;
using LIMS.DAL;
using System;
using System.Data;
using System.Web.UI;

using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class LSPro_ApplicationVerification : Page
    {
        DAL.CM _cm = new DAL.CM();
        LSPro_ApplicationBLL objBLL = new LSPro_ApplicationBLL();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int applicationId;
                if (!int.TryParse(Request.QueryString["id"], out applicationId))
                {
                    ShowMessage("A valid Application ID is required.", true);
                    return;
                }
                hfApplicationID.Value = applicationId.ToString();
                LoadApplication(applicationId);
                BindChecklist();
            }
        }

        private void LoadApplication(int applicationId)
        {
            // TODO: Load using LS.usp_Application_Get and verify current user's access.
            lblApplicationNo.Text = "Load from database";
            lblCompany.Text = "Load from database";
            lblApplicationDate.Text = "";
            lblStatus.Text = "Submitted";
        }

        private void BindChecklist()
        {
            // Starter examples only; replace with scheme/product-specific checklist from LS masters.
            DataTable dt = new DataTable();
            dt.Columns.Add("DocumentName"); dt.Columns.Add("FileName"); dt.Columns.Add("Result"); dt.Columns.Add("Remarks");
            dt.Rows.Add("Completed certification application form", "", "Pending", "");
            dt.Rows.Add("Product specifications / technical documentation", "", "Pending", "");
            dt.Rows.Add("Business / legal registration documents", "", "Pending", "");
            dt.Rows.Add("Trademark / brand evidence, where applicable", "", "Pending", "");
            dt.Rows.Add("Quality management documentation, where applicable", "", "Pending", "");
            dt.Rows.Add("Testing / calibration evidence, where applicable", "", "Pending", "");
            gvChecklist.DataSource = dt;
            gvChecklist.DataBind();
        }

        private DataTable ReadChecklist()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("DocumentName"); dt.Columns.Add("Result"); dt.Columns.Add("Remarks");
            foreach (GridViewRow row in gvChecklist.Rows)
            {
                if (row.RowType != DataControlRowType.DataRow) continue;
                string result = ((DropDownList)row.FindControl("ddlResult")).SelectedValue;
                string remarks = ((TextBox)row.FindControl("txtRemarks")).Text.Trim();
                dt.Rows.Add(Server.HtmlDecode(row.Cells[0].Text), result, remarks);
            }
            return dt;
        }

        protected void btnSaveVerification_Click(object sender, EventArgs e)
        {
            try
            {
                int verificationID = 0;

                if (!string.IsNullOrEmpty(hfVerificationID.Value))
                {
                    verificationID = Convert.ToInt32(hfVerificationID.Value);
                }

                int applicationID = Convert.ToInt32(hfApplicationID.Value);

                int userID = Convert.ToInt32(Session["UserID"]);
                int organizationID = Convert.ToInt32(Session["OrganizationID"]);

                int? verifiedBy = userID;

                int savedID = objBLL.SaveLSProApplicationVerification(
                    verificationID,
                    applicationID,
                    DateTime.Now,
                      rblDecision.SelectedValue,
                    txtOverallRemarks.Text.Trim(),
                    txtMissingDocuments.Text.Trim(),
                    verifiedBy,
                    false, // IsFinalVerification
                    organizationID,
                    userID
                );

                if (savedID > 0)
                {
                    hfVerificationID.Value = savedID.ToString();

                    ScriptManager.RegisterStartupScript(
                        this,
                        GetType(),
                        "success",
                        "alert('Application verification saved successfully.');",
                        true
                    );
                }
            }
            catch (Exception ex)
            {
                // Use your existing ERP error logging mechanism here.
                throw;
            }
        }

        protected void btnComplete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(rblDecision.SelectedValue)) { ShowMessage("Select a verification decision.", true); return; }
            DataTable checklist = ReadChecklist();
            foreach (DataRow row in checklist.Rows)
                if (Convert.ToString(row["Result"]) == "Pending")
                { ShowMessage("Resolve all pending checklist items before completing verification.", true); return; }

            if (rblDecision.SelectedValue == "Accepted" && (!chkScope.Checked || !chkCompetency.Checked))
            { ShowMessage("Scope and competency must be confirmed before acceptance.", true); return; }

            // TODO: Call LS.usp_ApplicationVerification_Complete; enforce role and workflow rules in SQL.
            ShowMessage("Decision validated. Connect LS.usp_ApplicationVerification_Complete to record the decision.", false);
        }

        private void ShowMessage(string message, bool error)
        {
            lblMessage.CssClass = error ? "lspro-error" : "lspro-success";
            lblMessage.Text = Server.HtmlEncode(message);
        }
    }
}
