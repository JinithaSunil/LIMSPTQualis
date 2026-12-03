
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
    public partial class LSPro_CorrectiveAction : Page
    {
       LSPro_CorrectiveActionBLL objBLL = new LSPro_CorrectiveActionBLL();

        private int OrganizationID
        {
            get { return Convert.ToInt32(Session["OrganizationID"]); }
        }

        private int UserID
        {
            get { return Convert.ToInt32(Session["UserID"]); }
        }

        private int AuditFindingID
        {
            get
            {
                return int.TryParse(hfAuditFindingID.Value, out int id)
                    ? id : 0;
            }
        }

        private int CorrectiveActionID
        {
            get
            {
                return int.TryParse(hfCorrectiveActionID.Value, out int id)
                    ? id : 0;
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
                int findingID;

                if (int.TryParse(Request.QueryString["FindingID"], out findingID))
                    hfAuditFindingID.Value = findingID.ToString();

                int actionID;

                if (int.TryParse(Request.QueryString["CorrectiveActionID"], out actionID))
                    hfCorrectiveActionID.Value = actionID.ToString();

                if (AuditFindingID > 0)
                {
                    LoadFindingDetails();

                    if (CorrectiveActionID > 0)
                        LoadCorrectiveAction(CorrectiveActionID);

                    LoadCorrectiveActionHistory();
                    LoadVerificationHistory();
                    LoadCorrectiveEvidence();
                }
                else
                {
                    ShowMessage("Audit Finding reference is missing.", false);
                }
            }
        }

        // ---------------------------------------------------------
        // 1. LOAD AUDIT FINDING
        // ---------------------------------------------------------

        private void LoadFindingDetails()
        {
            DataTable dt = objBLL.GetAuditFindingDetails(
                AuditFindingID, OrganizationID);

            if (dt.Rows.Count == 0)
            {
                ShowMessage("Audit Finding not found.", false);
                return;
            }

            DataRow row = dt.Rows[0];

            txtFindingNumber.Text = Convert.ToString(row["FindingNumber"]);
            txtFindingDescription.Text = Convert.ToString(row["FindingDescription"]);

            txtDueDate.Text = row["ResponseDueDate"] == DBNull.Value
                ? ""
                : Convert.ToDateTime(row["ResponseDueDate"]).ToString("yyyy-MM-dd");

            hfAuditPlanID.Value = Convert.ToString(row["AuditPlanID"]);
        }

        // ---------------------------------------------------------
        // 2. LOAD CORRECTIVE ACTION
        // ---------------------------------------------------------

        private void LoadCorrectiveAction(int correctiveActionID)
        {
            DataTable dt = objBLL.GetCorrectiveActionDetails(
                correctiveActionID,
                AuditFindingID,
                OrganizationID);

            if (dt.Rows.Count == 0)
            {
                ShowMessage("Corrective Action record not found.", false);
                return;
            }

            DataRow dr = dt.Rows[0];

            hfCorrectiveActionID.Value =
                Convert.ToString(dr["CorrectiveActionID"]);

            txtCARNumber.Text =
                Convert.ToString(dr["CARNumber"]);

            txtRevisionNumber.Text =
                Convert.ToString(dr["RevisionNumber"]);

            txtRootCause.Text =
                Convert.ToString(dr["RootCause"]);

            txtImmediateCorrection.Text =
                Convert.ToString(dr["ImmediateCorrection"]);

            txtCorrectiveAction.Text =
                Convert.ToString(dr["CorrectiveActionDescription"]);

            txtPreventiveAction.Text =
                Convert.ToString(dr["PreventiveActionDescription"]);

            txtManufacturerRemarks.Text =
                Convert.ToString(dr["ManufacturerRemarks"]);

            txtTargetCompletionDate.Text =
                dr["DueDate"] == DBNull.Value
                    ? ""
                    : Convert.ToDateTime(dr["DueDate"])
                        .ToString("yyyy-MM-dd");

            string status = Convert.ToString(dr["ActionStatus"]);

            lblActionStatus.Text = status;

            // Submitted revisions are read-only.
            bool editable = status == "Draft";

            SetEditable(editable);
        }

        // ---------------------------------------------------------
        // 3. SAVE DRAFT
        // ---------------------------------------------------------

        protected void btnSaveDraft_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateFinding())
                    return;

                int savedID = SaveCorrectiveAction("Draft");

                if (savedID > 0)
                {
                    hfCorrectiveActionID.Value = savedID.ToString();

                    LoadCorrectiveAction(savedID);
                    LoadCorrectiveActionHistory();
                    LoadCorrectiveEvidence();

                    ShowMessage("Corrective Action draft saved successfully.", true);
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error saving corrective action: " + ex.Message, false);
            }
        }

        // ---------------------------------------------------------
        // 4. SUBMIT CORRECTIVE ACTION
        // ---------------------------------------------------------

        protected void btnSubmitCorrectiveAction_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateFinding())
                    return;

                if (string.IsNullOrWhiteSpace(txtRootCause.Text))
                {
                    ShowMessage("Please enter the Root Cause Analysis.", false);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtCorrectiveAction.Text))
                {
                    ShowMessage("Please enter the Corrective Action.", false);
                    return;
                }

                int savedID = SaveCorrectiveAction("Submitted");

                if (savedID > 0)
                {
                    hfCorrectiveActionID.Value = savedID.ToString();

                    LoadCorrectiveAction(savedID);
                    LoadCorrectiveActionHistory();

                    ShowMessage(
                        "Corrective Action submitted successfully for auditor verification.",
                        true);
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error submitting corrective action: " + ex.Message, false);
            }
        }

        // ---------------------------------------------------------
        // 5. SAVE / UPDATE CORRECTIVE ACTION
        // ---------------------------------------------------------

        private int SaveCorrectiveAction(string actionStatus)
        {
            DateTime? dueDate = null;

            if (!string.IsNullOrWhiteSpace(txtTargetCompletionDate.Text))
            {
                dueDate = DateTime.Parse(txtTargetCompletionDate.Text);
            }

            return objBLL.SaveCorrectiveAction(
                CorrectiveActionID,
                AuditFindingID,
                OrganizationID,
                UserID,
                dueDate,
                txtRootCause.Text,
                txtImmediateCorrection.Text,
                txtCorrectiveAction.Text,
                txtPreventiveAction.Text,
                txtManufacturerRemarks.Text,
                actionStatus
            );
        }

        private void AddActionParameters(
            SqlCommand cmd,
            DateTime? dueDate,
            string actionStatus)
        {
            cmd.Parameters.Add("@DueDate", SqlDbType.Date)
                .Value = dueDate.HasValue
                    ? (object)dueDate.Value
                    : DBNull.Value;

            cmd.Parameters.Add("@RootCause", SqlDbType.NVarChar, -1)
                .Value = DbValue(txtRootCause.Text);

            cmd.Parameters.Add("@ImmediateCorrection", SqlDbType.NVarChar, -1)
                .Value = DbValue(txtImmediateCorrection.Text);

            cmd.Parameters.Add("@CorrectiveAction", SqlDbType.NVarChar, -1)
                .Value = DbValue(txtCorrectiveAction.Text);

            cmd.Parameters.Add("@PreventiveAction", SqlDbType.NVarChar, -1)
                .Value = DbValue(txtPreventiveAction.Text);

            cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar, -1)
                .Value = DbValue(txtManufacturerRemarks.Text);

            cmd.Parameters.Add("@ActionStatus", SqlDbType.VarChar, 30)
                .Value = actionStatus;

            cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                .Value = OrganizationID;

            cmd.Parameters.Add("@UserID", SqlDbType.Int)
                .Value = UserID;
        }

        private string GenerateCARNumber(SqlConnection con, SqlTransaction tran)
        {
            const string sql = @"
                SELECT 'CAR-' +
                    CONVERT(VARCHAR(8), GETDATE(), 112) + '-' +
                    RIGHT('00000' + CAST(
                        ISNULL(MAX(CAST(RIGHT(CARNumber, 5) AS INT)), 0) + 1
                        AS VARCHAR(5)), 5)
                FROM dbo.LSPro_CorrectiveAction
                WHERE OrganizationID = @OrganizationID
                  AND CARNumber LIKE 'CAR-' +
                      CONVERT(VARCHAR(8), GETDATE(), 112) + '-%';";

            using (SqlCommand cmd = new SqlCommand(sql, con, tran))
            {
                cmd.Parameters.Add("@OrganizationID", SqlDbType.Int)
                    .Value = OrganizationID;

                return Convert.ToString(cmd.ExecuteScalar());
            }
        }

        // ---------------------------------------------------------
        // 6. UPLOAD CORRECTIVE ACTION EVIDENCE
        // ---------------------------------------------------------

        protected void btnUploadCorrectiveEvidence_Click(
     object sender, EventArgs e)
        {
            string physicalPath = "";

            try
            {
                if (CorrectiveActionID <= 0)
                {
                    ShowMessage(
                        "Save the corrective action as a draft before uploading evidence.",
                        false);
                    return;
                }

                if (!fuCorrectiveEvidence.HasFile)
                {
                    ShowMessage("Please select a document to upload.", false);
                    return;
                }

                string extension =
                    Path.GetExtension(fuCorrectiveEvidence.FileName)
                        .ToLowerInvariant();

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

                if (fuCorrectiveEvidence.PostedFile.ContentLength > maxFileSize)
                {
                    ShowMessage("Maximum file size allowed is 10 MB.", false);
                    return;
                }

                string folderVirtual =
                    "~/Uploads/LSPro/CorrectiveAction/";

                string folderPhysical = Server.MapPath(folderVirtual);

                if (!Directory.Exists(folderPhysical))
                    Directory.CreateDirectory(folderPhysical);

                string originalFileName =
                    Path.GetFileName(fuCorrectiveEvidence.FileName);

                string savedFileName =
                    Guid.NewGuid().ToString("N") + extension;

                physicalPath =
                    Path.Combine(folderPhysical, savedFileName);

                string relativePath =
                    folderVirtual + savedFileName;

                // Save physical file.
                fuCorrectiveEvidence.SaveAs(physicalPath);

                try
                {
                    // Save evidence details through BLL.
                    int evidenceID = objBLL.SaveCorrectiveActionEvidence(
                        CorrectiveActionID,
                        txtDocumentDescription.Text,
                        savedFileName,
                        originalFileName,
                        relativePath,
                        extension,
                        fuCorrectiveEvidence.PostedFile.ContentLength,
                        OrganizationID,
                        UserID
                    );

                    if (evidenceID <= 0)
                        throw new Exception("Evidence record could not be saved.");
                }
                catch
                {
                    // Remove physical file if database insertion fails.
                    if (File.Exists(physicalPath))
                        File.Delete(physicalPath);

                    throw;
                }

                txtDocumentDescription.Text = "";

                LoadCorrectiveEvidence();

                ShowMessage("Evidence uploaded successfully.", true);
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Evidence upload failed: " + ex.Message, false);
            }
        }

        // ---------------------------------------------------------
        // 7. LOAD EVIDENCE
        // ---------------------------------------------------------

        private void LoadCorrectiveEvidence()
        {
            if (CorrectiveActionID <= 0)
            {
                gvCorrectiveEvidence.DataSource = null;
                gvCorrectiveEvidence.DataBind();
                return;
            }

            try
            {
                DataTable dt = objBLL.GetCorrectiveActionEvidence(
                    CorrectiveActionID,
                    OrganizationID
                );

                gvCorrectiveEvidence.DataSource = dt;
                gvCorrectiveEvidence.DataBind();
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Unable to load corrective action evidence: " + ex.Message,
                    false
                );
            }
        }

        // ---------------------------------------------------------
        // 8. DELETE EVIDENCE - SOFT DELETE
        // ---------------------------------------------------------

        protected void btnDeleteEvidence_Command(
     object sender, CommandEventArgs e)
        {
            try
            {
                int evidenceID;

                if (!int.TryParse(
                    Convert.ToString(e.CommandArgument), out evidenceID))
                {
                    ShowMessage("Invalid evidence reference.", false);
                    return;
                }

                if (CorrectiveActionID <= 0)
                {
                    ShowMessage("Invalid Corrective Action reference.", false);
                    return;
                }

                bool deleted = objBLL.DeleteCorrectiveActionEvidence(
                    evidenceID,
                    CorrectiveActionID,
                    OrganizationID,
                    UserID);

                if (deleted)
                {
                    LoadCorrectiveEvidence();
                    ShowMessage("Evidence removed successfully.", true);
                }
                else
                {
                    ShowMessage(
                        "Evidence could not be removed. The record may already be deleted or the corrective action is no longer editable.",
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
        // 9. LOAD CORRECTIVE ACTION REVISION HISTORY
        // ---------------------------------------------------------

        private void LoadCorrectiveActionHistory()
        {
            gvCorrectiveActionHistory.DataSource =
                objBLL.GetCorrectiveActionHistory(
                    AuditFindingID, OrganizationID);

            gvCorrectiveActionHistory.DataBind();
        }

       

        // ---------------------------------------------------------
        // 10. VIEW REVISION
        // ---------------------------------------------------------

        protected void gvCorrectiveActionHistory_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewRevision")
            {
                int actionID;

                if (!int.TryParse(Convert.ToString(e.CommandArgument), out actionID))
                    return;

                hfCorrectiveActionID.Value = actionID.ToString();

                LoadCorrectiveAction(actionID);
                LoadCorrectiveEvidence();
                LoadCorrectiveActionHistory();
            }
        }

        // ---------------------------------------------------------
        // 11. LOAD VERIFICATION HISTORY
        // ---------------------------------------------------------
        private void LoadVerificationHistory()
        {
            gvVerificationHistory.DataSource =
                objBLL.GetVerificationHistory(
                    AuditFindingID, OrganizationID);

            gvVerificationHistory.DataBind();
        }


        // ---------------------------------------------------------
        // 12. VALIDATION
        // ---------------------------------------------------------

        private bool ValidateFinding()
        {
            if (AuditFindingID <= 0)
            {
                ShowMessage("Invalid Audit Finding reference.", false);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtRootCause.Text) &&
                string.IsNullOrWhiteSpace(txtCorrectiveAction.Text) &&
                string.IsNullOrWhiteSpace(txtImmediateCorrection.Text))
            {
                ShowMessage("Please enter the corrective action response.", false);
                return false;
            }

            return true;
        }

        // ---------------------------------------------------------
        // 13. EDITABILITY
        // ---------------------------------------------------------

        private void SetEditable(bool editable)
        {
            txtRootCause.ReadOnly = !editable;
            txtImmediateCorrection.ReadOnly = !editable;
            txtCorrectiveAction.ReadOnly = !editable;
            txtPreventiveAction.ReadOnly = !editable;
            txtManufacturerRemarks.ReadOnly = !editable;
            txtTargetCompletionDate.ReadOnly = !editable;

            btnSaveDraft.Visible = editable;
            btnSubmitCorrectiveAction.Visible = editable;

            btnUploadCorrectiveEvidence.Visible = editable;
            fuCorrectiveEvidence.Visible = editable;
            txtDocumentDescription.ReadOnly = !editable;
        }

        // ---------------------------------------------------------
        // 14. CLEAR FORM
        // ---------------------------------------------------------

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtRootCause.Text = "";
            txtImmediateCorrection.Text = "";
            txtCorrectiveAction.Text = "";
            txtPreventiveAction.Text = "";
            txtManufacturerRemarks.Text = "";
            txtTargetCompletionDate.Text = "";
            txtDocumentDescription.Text = "";

            ShowMessage("Editable fields cleared.", true);
        }

        // ---------------------------------------------------------
        // 15. MESSAGE
        // ---------------------------------------------------------

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = message;

            lblMessage.CssClass = success
                ? "alert alert-success d-block"
                : "alert alert-danger d-block";
        }

        private object DbValue(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? (object)DBNull.Value
                : value.Trim();
        }
    }
}
