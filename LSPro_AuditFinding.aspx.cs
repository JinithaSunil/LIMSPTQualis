
using LIMS.BLL;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class LSPro_AuditFinding : Page
    {
        LSPro_AuditFindingBLL objBLL = new LSPro_AuditFindingBLL();
        private int OrganizationID
        {
            get { return Convert.ToInt32(Session["OrganizationID"]); }
        }

        private int UserID
        {
            get { return Convert.ToInt32(Session["UserID"]); }
        }

        private int AuditPlanID
        {
            get
            {
                int id;
                return int.TryParse(hfAuditPlanID.Value, out id) ? id : 0;
            }
        }

        private int FactoryAssessmentID
        {
            get
            {
                int id;
                return int.TryParse(hfFactoryAssessmentID.Value, out id) ? id : 0;
            }
        }

        private int FactoryAssessmentDetailID
        {
            get
            {
                int id;
                return int.TryParse(
                    hfFactoryAssessmentDetailID.Value, out id) ? id : 0;
            }
        }

        private int AuditFindingID
        {
            get
            {
                int id;
                return int.TryParse(hfAuditFindingID.Value, out id) ? id : 0;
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
                int planID;
                int assessmentID;
                int detailID;
                int findingID;

                if (int.TryParse(Request.QueryString["AuditPlanID"], out planID))
                    hfAuditPlanID.Value = planID.ToString();

                if (int.TryParse(Request.QueryString["FactoryAssessmentID"], out assessmentID))
                    hfFactoryAssessmentID.Value = assessmentID.ToString();

                if (int.TryParse(Request.QueryString["FactoryAssessmentDetailID"], out detailID))
                    hfFactoryAssessmentDetailID.Value = detailID.ToString();

                if (int.TryParse(Request.QueryString["FindingID"], out findingID))
                    hfAuditFindingID.Value = findingID.ToString();

                if (AuditPlanID <= 0)
                {
                    ShowMessage("Audit Plan reference is missing.", false);
                    return;
                }

                LoadAuditReference();
                LoadAssessmentChecklistItems();
                LoadAuditFindings();

                if (AuditFindingID > 0)
                {
                    LoadFindingDetails(AuditFindingID);
                    LoadFindingEvidence();
                }
            }
        }

        // ---------------------------------------------------------
        // 1. LOAD AUDIT REFERENCE
        // ---------------------------------------------------------

        private void LoadAuditReference()
        {
            try
            {
                DataTable dt = objBLL.GetAuditReference(
                    AuditPlanID,
                    OrganizationID
                );

                if (dt == null || dt.Rows.Count == 0)
                {
                    ShowMessage("Audit Plan not found.", false);
                    return;
                }

                DataRow row = dt.Rows[0];

                txtAuditPlanNumber.Text =
                    Convert.ToString(row["AuditPlanNumber"]);

                txtApplicationNumber.Text =
                    Convert.ToString(row["ApplicationNumber"]);

                if (FactoryAssessmentID > 0)
                    LoadFactoryAssessmentReference();
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading audit reference: " + ex.Message, false);
            }
        }

        private void LoadFactoryAssessmentReference()
        {
            try
            {
                DataTable dt = objBLL.GetFactoryAssessmentReference(
                    FactoryAssessmentID,
                    AuditPlanID,
                    OrganizationID);

                if (dt != null && dt.Rows.Count > 0)
                {
                    txtAssessmentNumber.Text =
                        Convert.ToString(dt.Rows[0]["AssessmentNumber"]);
                }
                else
                {
                    txtAssessmentNumber.Text = string.Empty;
                    ShowMessage("Factory Assessment not found.", false);
                }
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Error loading Factory Assessment reference: " + ex.Message,
                    false);
            }
        }

        // ---------------------------------------------------------
        // 2. LOAD CHECKLIST ITEMS
        // ---------------------------------------------------------

        private void LoadAssessmentChecklistItems()
        {
            ddlAssessmentChecklistItem.Items.Clear();

            ddlAssessmentChecklistItem.Items.Add(
                new ListItem("-- Select Checklist Item --", "0"));

            if (FactoryAssessmentID <= 0)
                return;

            try
            {
                DataTable dt = objBLL.GetAssessmentChecklistItems(
                    FactoryAssessmentID,
                    OrganizationID);

                foreach (DataRow row in dt.Rows)
                {
                    string reference =
                        Convert.ToString(row["RequirementReference"]);

                    string requirement =
                        Convert.ToString(row["AssessmentRequirement"]);

                    string displayText = reference;

                    if (!string.IsNullOrWhiteSpace(requirement))
                        displayText += " - " + requirement;

                    ddlAssessmentChecklistItem.Items.Add(
                        new ListItem(
                            displayText,
                            Convert.ToString(row["FactoryAssessmentDetailID"])));
                }

                if (FactoryAssessmentDetailID > 0)
                {
                    ListItem item = ddlAssessmentChecklistItem.Items.FindByValue(
                        FactoryAssessmentDetailID.ToString());

                    if (item != null)
                    {
                        ddlAssessmentChecklistItem.SelectedValue =
                            FactoryAssessmentDetailID.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Error loading assessment checklist items: " + ex.Message,
                    false);
            }
        }
        // ---------------------------------------------------------
        // 3. LOAD FINDING DETAILS
        // ---------------------------------------------------------
        private void LoadFindingDetails(int findingID)
        {
            try
            {
                DataTable dt = objBLL.GetAuditFindingDetails(
                    findingID,
                    OrganizationID);

                if (dt == null || dt.Rows.Count == 0)
                {
                    ShowMessage("Finding record not found.", false);
                    return;
                }

                DataRow dr = dt.Rows[0];

                hfAuditPlanID.Value =
                    Convert.ToString(dr["AuditPlanID"]);

                hfFactoryAssessmentID.Value =
                    dr["FactoryAssessmentID"] == DBNull.Value
                        ? ""
                        : Convert.ToString(dr["FactoryAssessmentID"]);

                hfFactoryAssessmentDetailID.Value =
                    dr["FactoryAssessmentDetailID"] == DBNull.Value
                        ? ""
                        : Convert.ToString(dr["FactoryAssessmentDetailID"]);

                txtFindingNumber.Text =
                    Convert.ToString(dr["FindingNumber"]);

                if (dr["FindingDate"] != DBNull.Value)
                {
                    txtFindingDate.Text =
                        Convert.ToDateTime(dr["FindingDate"])
                            .ToString("yyyy-MM-dd");
                }

                SelectDropDownValue(
                    ddlFindingType,
                    Convert.ToString(dr["FindingType"]));

                SelectDropDownValue(
                    ddlFindingCategory,
                    Convert.ToString(dr["FindingCategory"]));

                SelectDropDownValue(
                    ddlSeverity,
                    Convert.ToString(dr["Severity"]));

                txtRequirementReference.Text =
                    Convert.ToString(dr["RequirementReference"]);

                txtFindingDescription.Text =
                    Convert.ToString(dr["FindingDescription"]);

                txtObjectiveEvidence.Text =
                    Convert.ToString(dr["ObjectiveEvidence"]);

                if (dr["ResponseDueDate"] != DBNull.Value)
                {
                    txtResponseDueDate.Text =
                        Convert.ToDateTime(dr["ResponseDueDate"])
                            .ToString("yyyy-MM-dd");
                }

                txtFindingRemarks.Text =
                    Convert.ToString(dr["Remarks"]);

                lblFindingStatus.Text =
                    Convert.ToString(dr["FindingStatus"]);

                // Restore checklist items and selected checklist item.
                LoadAssessmentChecklistItems();
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Error loading finding details: " + ex.Message,
                    false);
            }
        }


        private void SelectDropDownValue(
            DropDownList ddl, string value)
        {
            ListItem item = ddl.Items.FindByValue(value);

            if (item != null)
                ddl.SelectedValue = value;
        }

        // ---------------------------------------------------------
        // 4. SAVE FINDING
        // ---------------------------------------------------------

        protected void btnSaveFinding_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateFinding())
                    return;

                int savedFindingID = SaveFinding();

                if (savedFindingID > 0)
                {
                    hfAuditFindingID.Value = savedFindingID.ToString();

                    LoadFindingDetails(savedFindingID);
                    LoadFindingEvidence();
                    LoadAuditFindings();

                    ShowMessage("Audit Finding saved successfully.", true);
                }
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Error saving Audit Finding: " + ex.Message,
                    false);
            }
        }

        private int SaveFinding()
        {
            DateTime findingDate;
            DateTime? responseDueDate = null;

            if (!DateTime.TryParse(txtFindingDate.Text, out findingDate))
                throw new Exception("Invalid finding date.");

            if (!string.IsNullOrWhiteSpace(txtResponseDueDate.Text))
            {
                DateTime dueDate;

                if (!DateTime.TryParse(txtResponseDueDate.Text, out dueDate))
                    throw new Exception("Invalid response due date.");

                responseDueDate = dueDate.Date;
            }

            int selectedDetailID = 0;

            int.TryParse(
                ddlAssessmentChecklistItem.SelectedValue,
                out selectedDetailID);

            int? factoryAssessmentID =
                FactoryAssessmentID > 0
                    ? (int?)FactoryAssessmentID
                    : null;

            int? factoryAssessmentDetailID =
                selectedDetailID > 0
                    ? (int?)selectedDetailID
                    : null;

            int findingID = objBLL.SaveAuditFinding(
                AuditFindingID,
                AuditPlanID,
                factoryAssessmentID,
                factoryAssessmentDetailID,
                ddlFindingType.SelectedValue,
                ddlFindingCategory.SelectedValue,
                ddlSeverity.SelectedValue,
                findingDate,
                txtRequirementReference.Text.Trim(),
                txtFindingDescription.Text.Trim(),
                txtObjectiveEvidence.Text.Trim(),
                responseDueDate,
                txtFindingRemarks.Text.Trim(),
                OrganizationID,
                UserID
            );

            return findingID;
        }

        private void AddFindingParameters(
            SqlCommand cmd,
            DateTime findingDate,
            DateTime? responseDueDate,
            int detailID)
        {
            cmd.Parameters.Add("@AuditPlanID", SqlDbType.Int)
                .Value = AuditPlanID;

            cmd.Parameters.Add("@FactoryAssessmentID", SqlDbType.Int)
                .Value = FactoryAssessmentID > 0
                    ? (object)FactoryAssessmentID
                    : DBNull.Value;

            cmd.Parameters.Add("@FactoryAssessmentDetailID", SqlDbType.Int)
                .Value = detailID > 0
                    ? (object)detailID
                    : DBNull.Value;

            cmd.Parameters.Add("@FindingDate", SqlDbType.Date)
                .Value = findingDate.Date;

            cmd.Parameters.Add("@FindingType", SqlDbType.VarChar, 30)
                .Value = ddlFindingType.SelectedValue;

            cmd.Parameters.Add("@FindingCategory", SqlDbType.VarChar, 100)
                .Value = string.IsNullOrWhiteSpace(
                    ddlFindingCategory.SelectedValue)
                    ? (object)DBNull.Value
                    : ddlFindingCategory.SelectedValue;

            cmd.Parameters.Add("@Severity", SqlDbType.VarChar, 30)
                .Value = ddlSeverity.SelectedValue;

            cmd.Parameters.Add("@RequirementReference", SqlDbType.NVarChar, 500)
                .Value = DbValue(txtRequirementReference.Text);

            cmd.Parameters.Add("@FindingDescription", SqlDbType.NVarChar, -1)
                .Value = txtFindingDescription.Text.Trim();

            cmd.Parameters.Add("@ObjectiveEvidence", SqlDbType.NVarChar, -1)
                .Value = txtObjectiveEvidence.Text.Trim();

            cmd.Parameters.Add("@ResponseDueDate", SqlDbType.Date)
                .Value = responseDueDate.HasValue
                    ? (object)responseDueDate.Value
                    : DBNull.Value;

            cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar, -1)
                .Value = DbValue(txtFindingRemarks.Text);

            cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                .Value = OrganizationID;

            cmd.Parameters.Add("@UserID", SqlDbType.Int)
                .Value = UserID;
        }

        // ---------------------------------------------------------
        // 5. GENERATE FINDING NUMBER
        // ---------------------------------------------------------

        private string GenerateFindingNumber()
        {
            // GUID suffix avoids collisions when multiple auditors
            // create findings at the same time.
            return "AF-" +
                DateTime.Now.ToString("yyyyMMdd") + "-" +
                Guid.NewGuid().ToString("N")
                    .Substring(0, 6).ToUpperInvariant();
        }

        // ---------------------------------------------------------
        // 6. VALIDATE FINDING
        // ---------------------------------------------------------

        private bool ValidateFinding()
        {
            if (AuditPlanID <= 0)
            {
                ShowMessage("Audit Plan reference is missing.", false);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtFindingDate.Text))
            {
                ShowMessage("Please enter the finding date.", false);
                return false;
            }

            if (string.IsNullOrWhiteSpace(ddlFindingType.SelectedValue))
            {
                ShowMessage("Please select the finding type.", false);
                return false;
            }

            if (string.IsNullOrWhiteSpace(ddlSeverity.SelectedValue))
            {
                ShowMessage("Please select the severity.", false);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtFindingDescription.Text))
            {
                ShowMessage("Please enter the finding description.", false);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtObjectiveEvidence.Text))
            {
                ShowMessage("Please enter objective evidence.", false);
                return false;
            }

            return true;
        }

        // ---------------------------------------------------------
        // 7. UPLOAD FINDING EVIDENCE
        // ---------------------------------------------------------

        protected void btnUploadEvidence_Click(object sender, EventArgs e)
        {
            string physicalPath = null;

            try
            {
                if (AuditFindingID <= 0)
                {
                    ShowMessage("Save the finding before uploading evidence.", false);
                    return;
                }

                if (!fuFindingEvidence.HasFile)
                {
                    ShowMessage("Please select an evidence file.", false);
                    return;
                }

                string extension =
                    Path.GetExtension(fuFindingEvidence.FileName).ToLowerInvariant();

                string[] allowedExtensions =
                {
            ".pdf", ".jpg", ".jpeg", ".png",
            ".doc", ".docx", ".xls", ".xlsx"
        };

                if (Array.IndexOf(allowedExtensions, extension) < 0)
                {
                    ShowMessage("This file type is not allowed.", false);
                    return;
                }

                const int maxFileSize = 10 * 1024 * 1024;

                long fileSize = fuFindingEvidence.PostedFile.ContentLength;

                if (fileSize <= 0 || fileSize > maxFileSize)
                {
                    ShowMessage("File must be greater than 0 bytes and no larger than 10 MB.", false);
                    return;
                }

                string folderVirtual = "~/Uploads/LSPro/AuditFinding/";
                string folderPhysical = Server.MapPath(folderVirtual);

                if (!Directory.Exists(folderPhysical))
                    Directory.CreateDirectory(folderPhysical);

                string originalFileName =
                    Path.GetFileName(fuFindingEvidence.FileName);

                string savedFileName =
                    Guid.NewGuid().ToString("N") + extension;

                physicalPath = Path.Combine(folderPhysical, savedFileName);

                string relativePath = folderVirtual + savedFileName;

                fuFindingEvidence.SaveAs(physicalPath);

                try
                {
                    
                    int evidenceID = objBLL.SaveAuditFindingEvidence(
                        AuditFindingID,
                        ddlEvidenceType.SelectedValue,
                        txtEvidenceDescription.Text.Trim(),
                        savedFileName,
                        originalFileName,
                        relativePath,
                        extension,
                        fileSize,
                        txtEvidenceReference.Text.Trim(),
                        UserID,
                        OrganizationID
                    );
                }
                catch
                {
                    if (!string.IsNullOrEmpty(physicalPath) && File.Exists(physicalPath))
                        File.Delete(physicalPath);

                    throw;
                }

                txtEvidenceDescription.Text = "";
                txtEvidenceReference.Text = "";

                LoadFindingEvidence();

                ShowMessage("Evidence uploaded successfully.", true);
            }
            catch (Exception ex)
            {
                ShowMessage("Evidence upload failed: " + ex.Message, false);
            }
        }

        // ---------------------------------------------------------
        // 8. LOAD FINDING EVIDENCE
        // ---------------------------------------------------------

        private void LoadFindingEvidence()
        {
            gvFindingEvidence.DataSource = null;
            gvFindingEvidence.DataBind();

            if (AuditFindingID <= 0)
                return;

            try
            {
                DataTable dt = objBLL.GetAuditFindingEvidence(
                    AuditFindingID,
                    OrganizationID);

                gvFindingEvidence.DataSource = dt;
                gvFindingEvidence.DataBind();
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Error loading finding evidence: " + ex.Message,
                    false);
            }
        }

        // ---------------------------------------------------------
        // 9. DELETE EVIDENCE - SOFT DELETE
        // ---------------------------------------------------------

        protected void btnDeleteEvidence_Command(
    object sender, CommandEventArgs e)
        {
            try
            {
                int evidenceID;

                if (!int.TryParse(
                    Convert.ToString(e.CommandArgument),
                    out evidenceID) || evidenceID <= 0)
                {
                    ShowMessage("Invalid evidence record.", false);
                    return;
                }

                if (AuditFindingID <= 0)
                {
                    ShowMessage("Invalid audit finding.", false);
                    return;
                }

                int rowsAffected = objBLL.DeleteAuditFindingEvidence(
                    evidenceID,
                    AuditFindingID,
                    OrganizationID);

                if (rowsAffected > 0)
                {
                    LoadFindingEvidence();
                    ShowMessage("Evidence removed successfully.", true);
                }
                else
                {
                    ShowMessage(
                        "Evidence record not found or already removed.",
                        false);
                }
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Unable to remove evidence: " + ex.Message,
                    false);
            }
        }

        // ---------------------------------------------------------
        // 10. LOAD FINDINGS REGISTER
        // ---------------------------------------------------------

        private void LoadAuditFindings()
        {
            try
            {
                gvAuditFindings.DataSource = null;
                gvAuditFindings.DataBind();

                if (AuditPlanID <= 0)
                    return;

                
                DataTable dt = objBLL.GetAuditFindings(
                    AuditPlanID,
                    OrganizationID);

                gvAuditFindings.DataSource = dt;
                gvAuditFindings.DataBind();
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Error loading audit findings: " + ex.Message,
                    false);
            }
        }

        // ---------------------------------------------------------
        // 11. EDIT EXISTING FINDING
        // ---------------------------------------------------------

        protected void gvAuditFindings_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditFinding")
            {
                int findingID;

                if (!int.TryParse(
                    Convert.ToString(e.CommandArgument), out findingID))
                    return;

                hfAuditFindingID.Value = findingID.ToString();

                LoadFindingDetails(findingID);
                LoadFindingEvidence();

                ShowMessage("Finding loaded for editing.", true);
            }
        }

        // ---------------------------------------------------------
        // 12. CLEAR FORM
        // ---------------------------------------------------------

        protected void btnClear_Click(object sender, EventArgs e)
        {
            hfAuditFindingID.Value = "";

            txtFindingNumber.Text = "";
            txtFindingDate.Text = DateTime.Today.ToString("yyyy-MM-dd");

            ddlFindingType.SelectedIndex = 0;
            ddlFindingCategory.SelectedIndex = 0;
            ddlSeverity.SelectedIndex = 0;

            if (ddlAssessmentChecklistItem.Items.Count > 0)
                ddlAssessmentChecklistItem.SelectedIndex = 0;

            txtRequirementReference.Text = "";
            txtFindingDescription.Text = "";
            txtObjectiveEvidence.Text = "";
            txtResponseDueDate.Text = "";
            txtFindingRemarks.Text = "";

            gvFindingEvidence.DataSource = null;
            gvFindingEvidence.DataBind();

            lblFindingStatus.Text = "New Finding";

            ShowMessage("Form cleared.", true);
        }

        // ---------------------------------------------------------
        // 13. HELPERS
        // ---------------------------------------------------------

        private object DbValue(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? (object)DBNull.Value
                : value.Trim();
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
