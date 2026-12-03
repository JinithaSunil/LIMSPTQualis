using System;
using System.Data;
using System.Globalization;
using System.Web.UI;

namespace LIMS
{
    public partial class LSPro_PanelDecision : Page
    {
        private readonly LSPro_PanelBLL _panelBLL = new LSPro_PanelBLL();

        private int OrganizationID => Convert.ToInt32(Session["OrganizationID"]);
        private int UserID => Convert.ToInt32(Session["UserID"]);

        private int PanelReviewID =>
            int.TryParse(hfPanelReviewID.Value, out int id) ? id : 0;

        private int PanelDecisionID =>
            int.TryParse(hfPanelDecisionID.Value, out int id) ? id : 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null || Session["OrganizationID"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                hfPanelReviewID.Value = Request.QueryString["PanelReviewID"] ?? "";

                if (PanelReviewID <= 0)
                {
                    ShowMessage("Panel Review reference is missing.", false);
                    return;
                }

                LoadDecisionHistory();
            }
        }

        protected void btnSaveDecision_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ddlDecision.SelectedValue))
                {
                    ShowMessage("Please select a panel decision.", false);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtDecisionDate.Text))
                {
                    ShowMessage("Please select the decision date.", false);
                    return;
                }

                DateTime decisionDate = ParseDate(txtDecisionDate.Text);

                DateTime? validFrom = ParseOptionalDate(txtValidFrom.Text);
                DateTime? validTo = ParseOptionalDate(txtValidTo.Text);

                if (validFrom.HasValue && validTo.HasValue &&
                    validTo.Value < validFrom.Value)
                {
                    ShowMessage("Valid To cannot be earlier than Valid From.", false);
                    return;
                }

                int savedID = _panelBLL.SavePanelDecision(
                    PanelDecisionID,
                    PanelReviewID,
                    txtDecisionNumber.Text,
                    decisionDate,
                    ddlDecision.SelectedValue,
                    txtDecisionRemarks.Text,
                    txtConditions.Text,
                    validFrom,
                    validTo,
                    ddlDecisionStatus.SelectedValue,
                    OrganizationID,
                    UserID);

                hfPanelDecisionID.Value = savedID.ToString();

                LoadDecisionHistory();
                LoadDecisionConditions();

                ShowMessage("Panel decision saved successfully.", true);
            }
            catch (Exception ex)
            {
                ShowMessage("Unable to save panel decision: " + ex.Message, false);
            }
        }

        protected void btnSaveCondition_Click(object sender, EventArgs e)
        {
            try
            {
                if (PanelDecisionID <= 0)
                {
                    ShowMessage("Save the panel decision before adding conditions.", false);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtConditionDescription.Text))
                {
                    ShowMessage("Enter the condition description.", false);
                    return;
                }

                int? responsiblePerson = null;

                if (!string.IsNullOrWhiteSpace(txtResponsiblePerson.Text))
                {
                    if (!int.TryParse(txtResponsiblePerson.Text, out int employeeID))
                    {
                        ShowMessage("Invalid responsible employee ID.", false);
                        return;
                    }

                    responsiblePerson = employeeID;
                }

                int savedID = _panelBLL.SaveDecisionCondition(
                    Convert.ToInt32(
                        string.IsNullOrWhiteSpace(hfDecisionConditionID.Value)
                            ? "0" : hfDecisionConditionID.Value),
                    PanelDecisionID,
                    txtConditionDescription.Text,
                    responsiblePerson,
                    ParseOptionalDate(txtTargetDate.Text),
                    ddlConditionStatus.SelectedValue,
                    null,
                    "",
                    OrganizationID,
                    UserID);

                hfDecisionConditionID.Value = savedID.ToString();

                txtConditionDescription.Text = "";
                txtResponsiblePerson.Text = "";
                txtTargetDate.Text = "";
                ddlConditionStatus.SelectedValue = "Pending";

                LoadDecisionConditions();
                ShowMessage("Decision condition saved successfully.", true);
            }
            catch (Exception ex)
            {
                ShowMessage("Unable to save condition: " + ex.Message, false);
            }
        }

        private void LoadDecisionHistory()
        {
            gvDecisionHistory.DataSource =
                _panelBLL.GetPanelDecisions(PanelReviewID, OrganizationID);

            gvDecisionHistory.DataBind();
        }

        private void LoadDecisionConditions()
        {
            if (PanelDecisionID <= 0)
                return;

            gvDecisionConditions.DataSource =
                _panelBLL.GetDecisionConditions(PanelDecisionID, OrganizationID);

            gvDecisionConditions.DataBind();
        }

        private DateTime ParseDate(string value)
        {
            return DateTime.ParseExact(
                value, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        private DateTime? ParseOptionalDate(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            return ParseDate(value);
        }

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = success
                ? "alert alert-success d-block"
                : "alert alert-danger d-block";
        }
    }
}