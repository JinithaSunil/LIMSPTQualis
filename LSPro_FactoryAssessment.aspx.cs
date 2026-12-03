using LIMS.BLL;
using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class LSPro_FactoryAssessment : System.Web.UI.Page
    {
        LSPro_FactoryAssessmentBLL objBLL = new LSPro_FactoryAssessmentBLL();

        private int AuditPlanID
        {
            get
            {
                int id;
                int.TryParse(hfAuditPlanID.Value, out id);
                return id;
            }
        }

        private int FactoryAssessmentID
        {
            get
            {
                int id;
                int.TryParse(hfFactoryAssessmentID.Value, out id);
                return id;
            }
        }

        private int OrganizationID
        {
            get
            {
                return Convert.ToInt32(Session["OrganizationID"]);
            }
        }

        private int UserID
        {
            get
            {
                return Convert.ToInt32(Session["UserID"]);
            }
        }

        private int EmployeeID
        {
            get
            {
                return Convert.ToInt32(Session["EmployeeID"]);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null ||
                Session["OrganizationID"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                int auditPlanID;
                int assessmentID;

                if (int.TryParse(Request.QueryString["AuditPlanID"], out auditPlanID))
                    hfAuditPlanID.Value = auditPlanID.ToString();

                if (int.TryParse(Request.QueryString["FactoryAssessmentID"], out assessmentID))
                    hfFactoryAssessmentID.Value = assessmentID.ToString();

                if (AuditPlanID <= 0)
                {
                    ShowMessage("Audit Plan ID is missing.", false);
                    SetPageEnabled(false);
                    return;
                }

                LoadAuditReference();

                if (FactoryAssessmentID > 0)
                {
                    LoadFactoryAssessment();
                }
                else
                {
                    txtAssessmentNumber.Text =
                        GenerateAssessmentNumber();

                    lblAssessmentStatus.Text = "Draft";
                }

                LoadAssessmentChecklist();
                LoadAssessmentHistory();
            }
        }

        // ---------------------------------------------------------
        // AUDIT PLAN REFERENCE
        // ---------------------------------------------------------

        private void LoadAuditReference()
        {
            DataTable dt = objBLL.GetAuditReference(
                AuditPlanID,
                OrganizationID);

            if (dt == null || dt.Rows.Count == 0)
            {
                ShowMessage("Audit Plan not found.", false);
                SetPageEnabled(false);
                return;
            }

            DataRow row = dt.Rows[0];

            txtAuditPlanNumber.Text =
                Convert.ToString(row["AuditPlanNumber"]);

            txtApplicationNumber.Text =
                Convert.ToString(row["ApplicationNumber"]);
        }

        private void LoadFactoryDetails()
        {
            DataTable dt = objBLL.GetFactoryDetailsByAuditPlan(
                AuditPlanID,
                OrganizationID);

            if (dt == null || dt.Rows.Count == 0)
                return;

            DataRow row = dt.Rows[0];

            txtManufacturer.Text =
                Convert.ToString(row["ManufacturerName"]);

            txtFactoryName.Text =
                Convert.ToString(row["FactoryName"]);

            txtFactoryAddress.Text =
                Convert.ToString(row["FactoryAddress"]);
        }

        // ---------------------------------------------------------
        // ASSESSMENT NUMBER
        // ---------------------------------------------------------

        private string GenerateAssessmentNumber()
        {
            return "FA-" +
                   DateTime.Now.ToString("yyyyMMdd") +
                   "-" +
                   Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper();
        }

        // ---------------------------------------------------------
        // LOAD EXISTING ASSESSMENT
        // ---------------------------------------------------------

        private void LoadFactoryAssessment()
        {
            DataTable dt = objBLL.GetFactoryAssessment(
                FactoryAssessmentID,
                AuditPlanID,
                OrganizationID);

            if (dt == null || dt.Rows.Count == 0)
            {
                ShowMessage("Factory Assessment not found.", false);
                SetPageEnabled(false);
                return;
            }

            DataRow row = dt.Rows[0];

            txtAssessmentNumber.Text =
                Convert.ToString(row["AssessmentNumber"]);

            SelectDropDownValue(
                ddlAssessmentType,
                Convert.ToString(row["AssessmentType"]));

            SetDateText(txtAssessmentStartDate, row["AssessmentStartDate"]);
            SetDateText(txtAssessmentEndDate, row["AssessmentEndDate"]);

            txtFactoryRepresentative.Text =
                Convert.ToString(row["FactoryRepresentative"]);

            txtStrengths.Text =
                Convert.ToString(row["Strengths"]);

            txtGeneralObservations.Text =
                Convert.ToString(row["GeneralObservations"]);

            txtAuditorConclusion.Text =
                Convert.ToString(row["AuditorConclusion"]);

            SelectDropDownValue(
                ddlAssessmentRecommendation,
                Convert.ToString(row["AssessmentRecommendation"]));

            txtAssessmentRemarks.Text =
                Convert.ToString(row["AssessmentSummary"]);

            lblAssessmentStatus.Text =
                Convert.ToString(row["AssessmentStatus"]);

            LoadAssessmentChecklist();

            if (lblAssessmentStatus.Text == "Submitted" ||
                lblAssessmentStatus.Text == "Completed")
            {
                SetPageEnabled(false);
            }
        }

        // ---------------------------------------------------------
        // CHECKLIST
        // ---------------------------------------------------------

        private void LoadAssessmentChecklist()
        {
            DataTable dt = objBLL.GetFactoryAssessmentChecklist(
                AuditPlanID,
                FactoryAssessmentID,
                OrganizationID);

            gvAssessmentChecklist.DataSource = dt;
            gvAssessmentChecklist.DataBind();
        }

        protected void btnSaveChecklist_Click(object sender, EventArgs e)
        {
            try
            {
                if (FactoryAssessmentID <= 0)
                {
                    SaveAssessment("Draft");
                }

                DataTable details = GetChecklistData();

                objBLL.SaveFactoryAssessmentDetails(
                    FactoryAssessmentID,
                    details,
                    OrganizationID,
                    UserID);

                LoadAssessmentChecklist();

                ShowMessage("Assessment checklist saved successfully.", true);
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Unable to save assessment checklist: " + ex.Message,
                    false);
            }
        }

        private DataTable GetChecklistData()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("ChecklistItemID", typeof(int));
            dt.Columns.Add("RequirementReference", typeof(string));
            dt.Columns.Add("AssessmentRequirement", typeof(string));
            dt.Columns.Add("ComplianceStatus", typeof(string));
            dt.Columns.Add("AuditorObservation", typeof(string));
            dt.Columns.Add("EvidenceReference", typeof(string));

            foreach (GridViewRow row in gvAssessmentChecklist.Rows)
            {
                if (row.RowType != DataControlRowType.DataRow)
                    continue;

                int checklistItemID = Convert.ToInt32(
                    gvAssessmentChecklist.DataKeys[row.RowIndex]
                        .Values["ChecklistItemID"]);

                string requirementReference = Convert.ToString(
                    gvAssessmentChecklist.DataKeys[row.RowIndex]
                        .Values["RequirementReference"]);

                string assessmentRequirement = Convert.ToString(
                    gvAssessmentChecklist.DataKeys[row.RowIndex]
                        .Values["AssessmentRequirement"]);

                DropDownList ddlStatus =
                    row.FindControl("ddlComplianceStatus") as DropDownList;

                TextBox txtObservation =
                    row.FindControl("txtAuditorObservation") as TextBox;

                TextBox txtEvidence =
                    row.FindControl("txtEvidenceReference") as TextBox;

                DataRow dr = dt.NewRow();

                dr["ChecklistItemID"] = checklistItemID;
                dr["RequirementReference"] = requirementReference;
                dr["AssessmentRequirement"] = assessmentRequirement;

                dr["ComplianceStatus"] =
                    ddlStatus == null ? "" : ddlStatus.SelectedValue;

                dr["AuditorObservation"] =
                    txtObservation == null ? "" : txtObservation.Text.Trim();

                dr["EvidenceReference"] =
                    txtEvidence == null ? "" : txtEvidence.Text.Trim();

                dt.Rows.Add(dr);
            }

            return dt;
        }

        // ---------------------------------------------------------
        // SAVE DRAFT
        // ---------------------------------------------------------

        protected void btnSaveDraft_Click(object sender, EventArgs e)
        {
            try
            {
                SaveAssessment("Draft");

                ShowMessage("Factory Assessment draft saved successfully.", true);

                LoadAssessmentHistory();
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Unable to save Factory Assessment: " + ex.Message,
                    false);
            }
        }

        // ---------------------------------------------------------
        // SUBMIT ASSESSMENT
        // ---------------------------------------------------------

        protected void btnSubmitAssessment_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateAssessment())
                    return;

                SaveAssessment("Submitted");

                ShowMessage("Factory Assessment submitted successfully.", true);

                SetPageEnabled(false);

                LoadAssessmentHistory();
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Unable to submit Factory Assessment: " + ex.Message,
                    false);
            }
        }

        // ---------------------------------------------------------
        // SAVE HEADER AND CHECKLIST
        // ---------------------------------------------------------

        private void SaveAssessment(string status)
        {
            DateTime? startDate = ParseNullableDate(
                txtAssessmentStartDate.Text);

            DateTime? endDate = ParseNullableDate(
                txtAssessmentEndDate.Text);

            if (startDate.HasValue && endDate.HasValue &&
                endDate.Value.Date < startDate.Value.Date)
            {
                throw new Exception(
                    "Assessment end date cannot be earlier than start date.");
            }

            string assessmentNumber =
                txtAssessmentNumber.Text.Trim();

            if (string.IsNullOrWhiteSpace(assessmentNumber))
                assessmentNumber = GenerateAssessmentNumber();

            int savedAssessmentID = objBLL.SaveFactoryAssessment(
                FactoryAssessmentID,
                AuditPlanID,
                assessmentNumber,
                ddlAssessmentType.SelectedValue,
                startDate,
                endDate,
                txtFactoryRepresentative.Text.Trim(),
                txtAssessmentRemarks.Text.Trim(),
                txtStrengths.Text.Trim(),
                txtGeneralObservations.Text.Trim(),
                txtAuditorConclusion.Text.Trim(),
                ddlAssessmentRecommendation.SelectedValue,
                status,
                OrganizationID,
                UserID);

            hfFactoryAssessmentID.Value =
                savedAssessmentID.ToString();

            DataTable details = GetChecklistData();

            objBLL.SaveFactoryAssessmentDetails(
                savedAssessmentID,
                details,
                OrganizationID,
                UserID);

            lblAssessmentStatus.Text = status;
        }

        // ---------------------------------------------------------
        // VALIDATION
        // ---------------------------------------------------------

        private bool ValidateAssessment()
        {
            if (string.IsNullOrWhiteSpace(ddlAssessmentType.SelectedValue))
            {
                ShowMessage("Please select assessment type.", false);
                return false;
            }

            DateTime startDate;
            DateTime endDate;

            if (!DateTime.TryParse(
                txtAssessmentStartDate.Text, out startDate))
            {
                ShowMessage("Please enter a valid assessment start date.", false);
                return false;
            }

            if (!DateTime.TryParse(
                txtAssessmentEndDate.Text, out endDate))
            {
                ShowMessage("Please enter a valid assessment end date.", false);
                return false;
            }

            if (endDate.Date < startDate.Date)
            {
                ShowMessage(
                    "Assessment end date cannot be earlier than start date.",
                    false);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtFactoryRepresentative.Text))
            {
                ShowMessage("Please enter the factory representative.", false);
                return false;
            }

            if (string.IsNullOrWhiteSpace(ddlAssessmentRecommendation.SelectedValue))
            {
                ShowMessage("Please select the assessment recommendation.", false);
                return false;
            }

            if (gvAssessmentChecklist.Rows.Count == 0)
            {
                ShowMessage("No assessment checklist is available.", false);
                return false;
            }

            return true;
        }

        // ---------------------------------------------------------
        // RAISE AUDIT FINDING FROM CHECKLIST
        // ---------------------------------------------------------

        protected void gvAssessmentChecklist_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            if (e.CommandName != "RaiseFinding")
                return;

            int checklistItemID;

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument),
                out checklistItemID))
                return;

            try
            {
                // Save current assessment and checklist before navigating.
                SaveAssessment("InProgress");

                string url =
                    "LSPro_AuditFinding.aspx?AuditPlanID=" +
                    AuditPlanID +
                    "&FactoryAssessmentID=" +
                    FactoryAssessmentID +
                    "&FactoryAssessmentDetailID=" +
                    checklistItemID;

                Response.Redirect(url, false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Unable to open audit finding: " + ex.Message,
                    false);
            }
        }

        // ---------------------------------------------------------
        // ASSESSMENT HISTORY
        // ---------------------------------------------------------

        private void LoadAssessmentHistory()
        {
            DataTable dt = objBLL.GetFactoryAssessmentHistory(
                AuditPlanID,
                OrganizationID);

            gvAssessmentHistory.DataSource = dt;
            gvAssessmentHistory.DataBind();
        }

        // ---------------------------------------------------------
        // CLEAR
        // ---------------------------------------------------------

        protected void btnClear_Click(object sender, EventArgs e)
        {
            hfFactoryAssessmentID.Value = "";

            txtAssessmentNumber.Text = GenerateAssessmentNumber();

            ddlAssessmentType.SelectedIndex = 0;

            txtAssessmentStartDate.Text = "";
            txtAssessmentEndDate.Text = "";
            txtFactoryRepresentative.Text = "";
            txtAssessmentRemarks.Text = "";
            txtStrengths.Text = "";
            txtGeneralObservations.Text = "";
            txtAuditorConclusion.Text = "";

            ddlAssessmentRecommendation.SelectedIndex = 0;

            lblAssessmentStatus.Text = "Draft";

            LoadAssessmentChecklist();

            ShowMessage("Assessment form cleared.", true);
        }

        // ---------------------------------------------------------
        // COMMON HELPERS
        // ---------------------------------------------------------

        private void SelectDropDownValue(
            DropDownList ddl,
            string value)
        {
            ddl.ClearSelection();

            ListItem item = ddl.Items.FindByValue(value);

            if (item != null)
                item.Selected = true;
        }

        private void SetDateText(
            TextBox txt,
            object value)
        {
            if (value == null || value == DBNull.Value)
            {
                txt.Text = "";
                return;
            }

            txt.Text = Convert.ToDateTime(value)
                .ToString("yyyy-MM-dd");
        }

        private DateTime? ParseNullableDate(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            DateTime date;

            if (!DateTime.TryParse(
                value,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out date))
            {
                throw new Exception("Invalid date: " + value);
            }

            return date.Date;
        }

        private void SetPageEnabled(bool enabled)
        {
            ddlAssessmentType.Enabled = enabled;

            txtAssessmentStartDate.Enabled = enabled;
            txtAssessmentEndDate.Enabled = enabled;
            txtFactoryRepresentative.Enabled = enabled;
            txtAssessmentRemarks.Enabled = enabled;
            txtStrengths.Enabled = enabled;
            txtGeneralObservations.Enabled = enabled;
            txtAuditorConclusion.Enabled = enabled;

            ddlAssessmentRecommendation.Enabled = enabled;

            gvAssessmentChecklist.Enabled = enabled;

            btnSaveChecklist.Enabled = enabled;
            btnSaveDraft.Enabled = enabled;
            btnSubmitAssessment.Enabled = enabled;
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