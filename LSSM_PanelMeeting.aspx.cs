using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using LIMS.BLL;
using LIMS.DAL;
using LIMS.Models;

// ADD THESE USING STATEMENTS FOR SYNC FUSION //
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocIORenderer;
using Syncfusion.Pdf;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Break = DocumentFormat.OpenXml.Wordprocessing.Break;
using Column = DocumentFormat.OpenXml.Wordprocessing.Column;
using DataTable = System.Data.DataTable;
using FontSize = DocumentFormat.OpenXml.Wordprocessing.FontSize;
using ListItem = System.Web.UI.WebControls.ListItem;
using PageSize = DocumentFormat.OpenXml.Wordprocessing.PageSize;
using Table = DocumentFormat.OpenXml.Wordprocessing.Table;
using TableCell = DocumentFormat.OpenXml.Wordprocessing.TableCell;
using TableRow = DocumentFormat.OpenXml.Wordprocessing.TableRow;
using WordText = DocumentFormat.OpenXml.Wordprocessing.Text;

namespace LIMS
{
    public partial class LSSM_S2_PanelMeeting : System.Web.UI.Page
    {
        SqlConnection _sCon = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString);
        string date = DateTime.Today.ToString("dd-MMM-yyyy");
        string time = DateTime.Now.ToString("h:mm:ss tt");
        CM _cm = new CM();
        LSSM_ApplicationBLL objBLL = new LSSM_ApplicationBLL();
        private LSSM_S2_AuditAssignmentBLL _bal;

        protected void Page_Init(object sender, EventArgs e)
        {
            _bal = new LSSM_S2_AuditAssignmentBLL();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            string licenseKey = "Ngo9BigBOggjGyl/VkV+XU9AclRDX3xKf0x/TGpQb19xflBPallYVBYiSV9jS3hTc0RnWX5cd3FcTmBdV091XA==";
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(licenseKey);

            if (!IsPostBack)
            {
                mvWizard.ActiveViewIndex = 0;

                BindDropdown();
                ClearFields();
            }
        }

        private void BindDropdown()
        {
            try
            {
                var items1 = _bal.GetAssignmentsPanelMeetingForDropdown();
                if (items1 != null && items1.Count > 0)
                {
                    ddlAssignmentNumber.DataSource = items1;
                    ddlAssignmentNumber.DataTextField = "PanelTeamAssignmentNo";
                    ddlAssignmentNumber.DataValueField = "AssignmentID";
                    ddlAssignmentNumber.DataBind();
                    ddlAssignmentNumber.Items.Insert(0, new ListItem("-- Select --", "0"));
                }
                else
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('AssignmentID Not Found!');</script>");
                }
                //}
            }
            catch (System.Threading.ThreadAbortException)
            {
                // Ignore - caused by Response.End()
            }
            catch (Exception ex)
            {
                int linenum = Convert.ToInt32(ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')));
                var s = new StackTrace(ex);
                Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Error Log Data Save: ' + '" + ex.Message.Replace("'", "\\'") + "'); </script>");
            }
        }

        public void bindGridView(int assignmentId)
        {
            List<PanelTeamAssignment> filteredData = _bal.LSSM_PlanTeamAssignmentData(assignmentId);
            if (filteredData != null && filteredData.Count > 0)
            {
                PanelTeamAssignment selected = filteredData[0];
                txtMeetingNo.Text = selected.PanelTeamMeetingNumber?.ToString() ?? string.Empty;
                txtMeetingDate.Text = selected.PanelTeamAuditStartDate.HasValue ? selected.PanelTeamAuditEndDate.Value.ToString("yyyy-MM-dd") : "";
                txtSystemEvaluation.Text = selected.PanelTeamManagementSystemEvaluation?.ToString() ?? string.Empty;
                txtVerificationEvaluation.Text = selected.PanelTeamAuditVerificationEvaluation?.ToString() ?? string.Empty;
                txtDecisionRemarks.Text = selected.PanelTeamDecisionRemarks?.ToString() ?? string.Empty;
                //checkbox and radio button data how to show? //

                // ---- Documents Reviewed (CheckBoxList) ----
                chkDocumentsReview.ClearSelection();
                if (!string.IsNullOrWhiteSpace(selected.PanelTeamDocumentsReview))
                {
                    var savedDocs = selected.PanelTeamDocumentsReview
                        .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(d => d.Trim())
                        .ToList();

                    foreach (ListItem item in chkDocumentsReview.Items)
                        item.Selected = savedDocs.Any(d =>
                            string.Equals(d, item.Text, StringComparison.OrdinalIgnoreCase));
                }

                // ---- Certification Decision (RadioButtonList) ----
                rblDecision.ClearSelection();
                if (!string.IsNullOrWhiteSpace(selected.PanelTeamCertificateVerification))
                {
                    var match = rblDecision.Items.FindByValue(selected.PanelTeamCertificateVerification)
                             ?? rblDecision.Items.FindByText(selected.PanelTeamCertificateVerification);
                    if (match != null) match.Selected = true;
                }

            }

            List<LSSM_AuditAssignmentMemberAuditPlan> filteredData1 = _bal.LSSM_PlanTeamAssignmentEmployeeLetter(assignmentId);
            if (filteredData1 != null && filteredData1.Count > 0)
            {
                LSSM_AuditAssignmentMemberAuditPlan selected = filteredData1[0];
                gvPanelMembersList.DataSource = filteredData1;
                gvPanelMembersList.DataBind();
                // Clear textboxes first so stale values don't linger
                txtLeadAuditor.Text = string.Empty;
                txtAuditTeam.Text = string.Empty;
                txtExperts.Text = string.Empty;

                // Loop through EVERY row
                foreach (var row in filteredData1)
                {
                    string role = (row.TeamRole ?? "").Trim();

                    if (role == "Lead Auditor")
                    {
                        // If more than one lead auditor, this appends them with comma
                        txtLeadAuditor.Text = AppendWithComma(txtLeadAuditor.Text, row.EmployeeName);
                    }
                    else if (role == "Auditor in Trainee" || role == "Auditor")
                    {
                        txtAuditTeam.Text = AppendWithComma(txtAuditTeam.Text, row.EmployeeName);
                    }
                    else if (role == "Technical Expert")   // <-- Changed to match dropdown text
                    {
                        txtExperts.Text = AppendWithComma(txtExperts.Text, row.EmployeeName);
                    }
                    else if (role == "Observer")           // <-- Added (was missing from your code)
                    {
                        txtExperts.Text = AppendWithComma(txtExperts.Text, row.EmployeeName);
                        // Assign to whatever textbox you use for observers
                        //txtObservers.Text = AppendWithComma(txtObservers.Text, row.EmployeeName);
                    }
                    else if (role == "Translator")         // <-- Added (was missing from your code)
                    {
                        txtExperts.Text = AppendWithComma(txtExperts.Text, row.EmployeeName);
                        // Assign to whatever textbox you use for translators
                        //txtTranslators.Text = AppendWithComma(txtTranslators.Text, row.EmployeeName);
                    }
                }
            }

        }

        private string AppendWithComma(string current, string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return current;
            return string.IsNullOrWhiteSpace(current) ? value : current + ", " + value;
        }

        private void ClearFields()
        {
            txtCompany.Text = "";
            txtAddress.Text = "";
            //txtPhone.Text = "";
            txtStandard.Text = "";
            //txtCertificationType.Text = "";
            txtScope.Text = "";
            //txtAssignmentDate.Text = "";
        }

        protected void ddlAssignmentNumber_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(ddlAssignmentNumber.SelectedValue, out int assignmentId) || assignmentId <= 0)
                {
                    ClearFields();
                    return;
                }

                var item = _bal.GetAssignmentById(assignmentId);

                if (item == null)
                {
                    ClearFields();
                    // optional: ShowMessage("Assignment not found.");
                    return;
                }

                txtCompany.Text = item.CompanyName ?? "";
                txtAddress.Text = item.CompanyAddress ?? "";
                //txtPhone.Text = item.Telephone ?? "";
                txtStandard.Text = item.StandardCode ?? "";
                //txtCertificationType.Text = item.CertificationType ?? "";
                txtScope.Text = item.CertificationScope ?? "";
                // //txtAssignmentDate.Text = item.AssignmentDate.HasValue ? item.AssignmentDate.Value.ToString("yyyy-MM-dd") : "";



                int panelTeamApplicationID = item.ApplicationID;
                lblPanelTeamApplicationID.Text = panelTeamApplicationID.ToString();

                txtAuditDate.Text = item.AuditStartDate.HasValue ? item.AuditStartDate.Value.ToString("yyyy-MM-dd") : "";
                txtAuditEndDate.Text = item.AuditEndDate.HasValue ? item.AuditEndDate.Value.ToString("yyyy-MM-dd") : "";

                bindGridView(assignmentId);
            }
            catch (System.Threading.ThreadAbortException)
            {
                // Ignore - caused by Response.End()
            }
            catch (Exception ex)
            {
                // 1. LOG the real exception to a persistent sink (Trace / file / DB / EventLog)//
                System.Diagnostics.Trace.TraceError($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Error in " + $"{System.Reflection.MethodBase.GetCurrentMethod().Name}: {ex}");
                // 2. Show a SAFE, generic message to the user (no ex.Message)//
                string safeMessage = "Error occurred. Please contact support.".Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ");
                // 3. Unique key so multiple catches in one request don't overwrite each other//
                string scriptKey = "ShowAlert_" + Guid.NewGuid().ToString("N");
                Page.ClientScript.RegisterStartupScript(this.GetType(), scriptKey, "<script>alert('" + safeMessage + "');</script>", addScriptTags: false);
            }

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // ---------- 1. Validate Assignment ---------- //
                int assignmentId;
                if (!int.TryParse(ddlAssignmentNumber.SelectedValue, out assignmentId) || assignmentId <= 0)
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts",
                        "<script> alert('Please select a valid Assignment Number before saving.');</script>");
                    return;
                }

                // ---------- 2. Validate Date ---------- //
                DateTime assignmentStartDate;
                if (!DateTime.TryParse(txtAuditDate.Text, out assignmentStartDate))
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Please provide a valid Assignment Start Date.');</script>");
                    return;
                }

                DateTime assignmentEndDate;
                if (!DateTime.TryParse(txtAuditEndDate.Text, out assignmentEndDate))
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Please provide a valid Assignment End Date.');</script>");
                    return;
                }

                // ---------- 3. Load existing record (must exist to update) ---------- //
                var existing = _bal.GetPanelTeamAssignmentByAssignmentId(assignmentId);
                if (existing == null || existing.PanelTeamAssignmentID <= 0)
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('No existing Panel Team Assignment found for the selected Assignment. Please create it first.');</script>");
                    return;
                }

                int userId = Convert.ToInt32(Session["EmployeeIdGet"]);
                // ---------- 4. Pull auditor names from the grid ---------- //
                string leadAuditorNames = txtLeadAuditor.Text;
                string auditorNames = txtAuditTeam.Text;
                string techExpertNames = txtExperts.Text;

                foreach (GridViewRow row in gvPanelMembersList.Rows)
                {
                    var lblName = row.FindControl("lblEmployeeName") as Label;
                    var lblRole = row.FindControl("lblRole") as Label;
                    if (lblName == null) continue;

                    string name = lblName.Text.Trim();
                    string role = lblRole != null ? lblRole.Text.Trim() : string.Empty;
                    if (string.IsNullOrEmpty(name)) continue;

                    // Match the role text against known TeamRole values; adjust strings to match your data
                    switch (role.ToLower())
                    {
                        case "lead auditor":
                        case "team leader":
                            leadAuditorNames = string.IsNullOrEmpty(leadAuditorNames)
                                ? name
                                : leadAuditorNames + ", " + name;
                            break;

                        case "auditor":
                            auditorNames = string.IsNullOrEmpty(auditorNames)
                                ? name
                                : auditorNames + ", " + name;
                            break;

                        case "technical expert":
                        case "technical experts":
                            techExpertNames = string.IsNullOrEmpty(techExpertNames)
                                ? name
                                : techExpertNames + ", " + name;
                            break;
                    }
                }

                // ---------- 5. Build the Documents Reviewed string ---------- //
                var reviewedDocs = new List<string>();
                foreach (ListItem item in chkDocumentsReview.Items)
                {
                    if (item.Selected)
                        reviewedDocs.Add(item.Text);
                }
                string documentsReview = string.Join(", ", reviewedDocs);

                // ---------- 6. Build a minimal header containing ONLY the 11 fields ---------- //
                var header = new PanelTeamAssignment
                {
                    PanelTeamAssignmentID = existing.PanelTeamAssignmentID,
                    AssignmentID = assignmentId,

                    // ----- The 11 meeting-minutes columns -----
                    PanelTeamLeadAuditorNames = txtLeadAuditor.Text,
                    PanelTeamAuditorNames = auditorNames,
                    PanelTeamTechnicalExpertNames = techExpertNames,
                    PanelTeamMeetingMinutesDate = DateTime.Now.ToString("yyyy-MM-dd"),
                    PanelTeamMeetingNumber = txtMeetingNo.Text.Trim(),
                    PanelTeamMeetingDate = ParseNullableDate(txtMeetingDate.Text),
                    PanelTeamDocumentsReview = documentsReview,
                    PanelTeamManagementSystemEvaluation = txtSystemEvaluation.Text.Trim(),
                    PanelTeamAuditVerificationEvaluation = txtVerificationEvaluation.Text.Trim(),
                    PanelTeamCertificateVerification = rblDecision.SelectedValue ?? string.Empty,
                    PanelTeamDecisionRemarks = txtDecisionRemarks.Text.Trim(),
                    PanelTeamAuditStartDate = ParseNullableDate(txtAuditDate.Text),
                    PanelTeamAuditEndDate = ParseNullableDate(txtAuditEndDate.Text),
                    PanelTeamStatus = "Panel Meeting Minutes",
                    PanelTeamStatusId = 32,
                };

                // ---------- 7. Update ONLY the meeting-minutes columns ---------- //
                _bal.UpdatePanelTeamMeetingMinutes(header);

                int applicationID =Convert.ToInt32(lblPanelTeamApplicationID.Text);
                int statusID = 32;                
                bool isSuccess = _cm.UpdateApplicationStatus(applicationID, statusID);
                bool isSuccess1 = _cm.UpdateAssignmentStatus(assignmentId, statusID);

                // 3. Check the result and show a message
                if (isSuccess)
                {
                    btnGenerate_Click(sender, e);
                }
                else
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Application Status not updated'); </script>");
                }                                    
                
                Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Panel Meeting Minutes saved successfully.'); </script>");
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError($"[btnSave_Click] SQL: {ex}");
                Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('SQL Error: " + ex.Message.Replace("'", "\\'") + "'); </script>");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"[btnSave_Click] {ex}");
                Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Error Saving: " + ex.Message.Replace("'", "\\'") + "'); </script>");
            }
        }

        private static DateTime? ParseNullableDate(string value)
        {
            DateTime dt;
            if (DateTime.TryParse(value, out dt)) return dt;
            return null;
        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(ddlAssignmentNumber.SelectedValue, out int assignmentId) || assignmentId <= 0)
                {
                    ShowAlert("Please select a valid Assignment Number.");
                    return;
                }

                // 1. Get Data
                List<PanelTeamAssignment> filteredData = _bal.LSSM_PlanTeamAssignmentData(assignmentId);
                if (filteredData == null || filteredData.Count == 0)
                {
                    ShowAlert("Assignment data not found.");
                    return;
                }
                PanelTeamAssignment data = filteredData[0];

                // 2. Paths
                string templatePath = Server.MapPath("~/InputFiles/PanelTeamAssignmentPanelMinutesOfTheMeeting.docx");
                string outputFolder = Server.MapPath("~/GeneratedLetters/");

                if (!Directory.Exists(outputFolder))
                    Directory.CreateDirectory(outputFolder);

                string baseFileName = "PanelTeamMinutes_" + assignmentId;
                string docxPath = Path.Combine(outputFolder, baseFileName + ".docx");
                string pdfPath = Path.Combine(outputFolder, baseFileName + ".pdf");

                // 3. Process Word using OpenXML
                byte[] templateBytes = File.ReadAllBytes(templatePath);
                byte[] processedBytes = ProcessMinutesDocument(templateBytes, data);

                File.WriteAllBytes(docxPath, processedBytes);

                // 4. Convert to PDF using Syncfusion
                byte[] pdfBytes = ConvertDocxToPdf_Syncfusion(processedBytes);
                File.WriteAllBytes(pdfPath, pdfBytes);

                // 5. Open PDF in New Tab
                string script = $@"<script>window.open('/GeneratedLetters/{baseFileName}.pdf', '_blank');</script>";
                ClientScript.RegisterStartupScript(this.GetType(), "OpenPDF", script);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                ShowAlert("Error generating letter: " + ex.Message);
            }
        }

        private void ShowAlert(string msg)
        {
            string safeMsg = msg.Replace("'", "\\'").Replace("\r", "").Replace("\n", "");
            Page.ClientScript.RegisterStartupScript(GetType(), "Alert_" + Guid.NewGuid().ToString("N"),
                $"<script>alert('{safeMsg}');</script>", false);
        }

        private byte[] ProcessMinutesDocument(byte[] templateBytes, PanelTeamAssignment data)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                stream.Write(templateBytes, 0, templateBytes.Length);
                using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(stream, true))
                {
                    var mainPart = wordDoc.MainDocumentPart;
                    var body = mainPart.Document.Body;

                    // Prepare formatted dates
                    string meetingDateFormatted = data.PanelTeamMeetingDate.HasValue
                        ? data.PanelTeamMeetingDate.Value.ToString("dddd, MMMM d, yyyy")
                        : "";

                    string auditDatesFormatted = "";
                    if (data.PanelTeamAuditStartDate.HasValue && data.PanelTeamAuditEndDate.HasValue)
                    {
                        auditDatesFormatted = data.PanelTeamAuditStartDate.Value.ToString("MMMM d") + " - " + data.PanelTeamAuditEndDate.Value.ToString("d, yyyy");
                    }
                    else if (data.PanelTeamAuditStartDate.HasValue)
                    {
                        auditDatesFormatted = data.PanelTeamAuditStartDate.Value.ToString("MMMM d, yyyy");
                    }

                    // Prepare Checkboxes for "The Attachment Consists of"
                    string savedDocs = data.PanelTeamDocumentsReview ?? "";
                    string GetCheck(string docName) => savedDocs.IndexOf(docName, StringComparison.OrdinalIgnoreCase) >= 0 ? "☒ " + docName : "☐ " + docName;
                    // Build the multi-line string for the attachment list (with tabs for columns)
                    List<string> attachmentLines = new List<string>();
                    attachmentLines.Add(GetCheck("Summary Audit Stage 1") + "\t\t" + GetCheck("Audit Summary"));
                    attachmentLines.Add(GetCheck("Summary Audit Stage 2") + "\t\t" + GetCheck("Final Audit Report"));
                    attachmentLines.Add(GetCheck("Audit Report Stage 1") + "\t\t" + GetCheck("Corrective Action Report"));
                    attachmentLines.Add(GetCheck("Verification Audit Stage 1"));
                    string attachmentsText = string.Join("\n", attachmentLines);

                    // Prepare Checkboxes for "Certification Decision"
                    string decision = data.PanelTeamCertificateVerification ?? "";
                    string chkGiven = decision.Equals("Given", StringComparison.OrdinalIgnoreCase) ? "☒ Given" : "☐ Given";
                    string chkNotGiven = decision.Equals("Not Given", StringComparison.OrdinalIgnoreCase) ? "☒ Not given" : "☐ Not given";
                    string chkToBeContinued = decision.Equals("To be continued", StringComparison.OrdinalIgnoreCase) ? "☒ To be continued" : "☐ To be continued";
                    string chkSuspended = decision.Equals("Suspended", StringComparison.OrdinalIgnoreCase) ? "☒ Suspended" : "☐ Suspended";

                    // Build Decision Text (2x2 grid format with tabs)
                    string decisionText = chkGiven + "\t\t" + chkToBeContinued + "\n" + chkNotGiven + "\t\t" + chkSuspended;

                    // Dictionary of replacements
                    Dictionary<string, string> replacements = new Dictionary<string, string>
                    {
                        // Page 1
                        { "{LetterNumber}", data.PanelTeamLetterNo ?? "" },
                        { "{Date1}", meetingDateFormatted },
                        { "{CompanyName}", data.PanelTeamCompanyName ?? "" },
                        { "{CompanyAddress}", data.PanelTeamCompanyAddress ?? "" },
                        { "{AuditCriteria}", data.PanelTeamStandardCode ?? "" },
                        { "{CertifiedScope}", data.PanelTeamCertificationScope ?? "" },
                        { "{AuditsClientQualitySystem}", data.PanelTeamCompanyName ?? "" },
                        { "{AuditImplementationDate}", auditDatesFormatted },

                        { "{LeadAuditor}", data.PanelTeamLeadAuditorNames ?? "" },
                        { "{AuditTeamMember}", data.PanelTeamAuditorNames ?? "" },
                        { "{Experts}", data.PanelTeamTechnicalExpertNames ?? ":" },
                
                        // Page 1 - Attachments & Meeting Decisions
                        { "{TheAttachmentConsists}", attachmentsText },
                        { "{QualityManagementSystem}", data.PanelTeamManagementSystemEvaluation ?? "" },
                        { "{AuditVerificationResults}", data.PanelTeamAuditVerificationEvaluation ?? "" },

                        // Page 2
                        { "{CompanyName1}", data.PanelTeamCompanyName ?? "" },
                        { "{CompanyAddress1}", data.PanelTeamCompanyAddress ?? "" },
                        { "{AuditCriteria1}", data.PanelTeamStandardCode ?? "" },
                        { "{CertifiedScope1}", data.PanelTeamCertificationScope ?? "" },
                
                        // Page 2 - Certification Decision & Signatures
                        { "{CertificationDecision}", decisionText },

                    };

                    foreach (var kvp in replacements)
                    {
                        FindAndReplace(body, kvp.Key, kvp.Value);
                    }

                    // Insert the Table for Panel Team Members
                    InsertPanelMembersTable(body, data);

                    mainPart.Document.Save();

                }
                return stream.ToArray();
            }
        }

        private Paragraph FindParagraphContaining(OpenXmlElement root, string placeholder)
        {
            foreach (var para in root.Descendants<Paragraph>())
            {
                string text = string.Join("", para.Descendants<WordText>().Select(t => t.Text));
                if (text.Contains(placeholder)) return para;
            }
            return null;
        }

        private void InsertPanelMembersTable(Body body, PanelTeamAssignment data)
        {
            string placeholder = "{PanelTemMembers}";
            Paragraph targetParagraph = FindParagraphContaining(body, placeholder);
            if (targetParagraph == null) return;

            // 1. Fetch members
            int assignmentId = data.AssignmentID ?? 0;
            List<PanelTeamAssignment> members = _bal.LSSM_PlanTeamAssignmentData(assignmentId) ?? new List<PanelTeamAssignment>();

            // 2. Find reference table (nearest table above the placeholder, else first table in body)
            Table refTable = targetParagraph.ElementsBefore().OfType<Table>().LastOrDefault()
                             ?? body.Descendants<Table>().FirstOrDefault();

            // 3. Read total width (dxa) and left indent from the reference table
            int totalWidth = 0;
            int leftIndent = 0;
            TableLayout refLayout = null;
            TableCellMarginDefault refMargins = null;

            if (refTable != null)
            {
                var refGrid = refTable.GetFirstChild<TableGrid>();
                if (refGrid != null)
                {
                    foreach (var gc in refGrid.Elements<GridColumn>())
                    {
                        int w;
                        if (int.TryParse(gc.Width?.Value, out w)) totalWidth += w;
                    }
                }

                var refProps = refTable.GetFirstChild<TableProperties>();
                if (refProps != null)
                {
                    var ind = refProps.GetFirstChild<TableIndentation>();
                    if (ind != null && ind.Width != null) leftIndent = ind.Width.Value;

                    refLayout = refProps.GetFirstChild<TableLayout>();
                    refMargins = refProps.GetFirstChild<TableCellMarginDefault>();

                    // If grid was empty, fall back to the reference table's tblW when it is in dxa
                    if (totalWidth == 0)
                    {
                        var tw = refProps.GetFirstChild<TableWidth>();
                        int w;
                        if (tw != null && tw.Type != null && tw.Type.Value == TableWidthUnitValues.Dxa
                            && int.TryParse(tw.Width?.Value, out w))
                            totalWidth = w;
                    }
                }
            }

            // 4. Final fallback: page width minus page margins
            if (totalWidth == 0)
            {
                var sectPr = body.Elements<SectionProperties>().LastOrDefault();
                var pgSz = sectPr?.GetFirstChild<PageSize>();
                var pgMar = sectPr?.GetFirstChild<PageMargin>();
                int pageW = pgSz != null && pgSz.Width != null ? (int)pgSz.Width.Value : 11906;
                int left = pgMar != null && pgMar.Left != null ? (int)pgMar.Left.Value : 1440;
                int right = pgMar != null && pgMar.Right != null ? (int)pgMar.Right.Value : 1440;
                totalWidth = pageW - left - right;
            }

            int colWidth = totalWidth / 2;

            // 5. Table properties (fixed width in dxa, same indent as reference)
            Table table = new Table();
            TableProperties tblProps = new TableProperties(
                new TableBorders(
                    new TopBorder { Val = BorderValues.Single, Size = 4, Color = "000000" },
                    new BottomBorder { Val = BorderValues.Single, Size = 4, Color = "000000" },
                    new LeftBorder { Val = BorderValues.Single, Size = 4, Color = "000000" },
                    new RightBorder { Val = BorderValues.Single, Size = 4, Color = "000000" },
                    new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4, Color = "000000" },
                    new InsideVerticalBorder { Val = BorderValues.Single, Size = 4, Color = "000000" }
                ),
                new TableWidth { Width = totalWidth.ToString(), Type = TableWidthUnitValues.Dxa },
                new TableJustification { Val = TableRowAlignmentValues.Left },
                new TableIndentation { Width = leftIndent, Type = TableWidthUnitValues.Dxa },
                new TableLayout { Type = TableLayoutValues.Fixed }
            );
            if (refMargins != null) tblProps.AppendChild((TableCellMarginDefault)refMargins.CloneNode(true));
            table.AppendChild(tblProps);

            // 6. Grid
            table.AppendChild(new TableGrid(
                new GridColumn { Width = colWidth.ToString() },
                new GridColumn { Width = (totalWidth - colWidth).ToString() }
            ));

            // 7. Header row
            TableRow headerRow = new TableRow();
            headerRow.AppendChild(new TableRowProperties(
                new TableRowHeight { Val = 400, HeightType = HeightRuleValues.AtLeast }));
            headerRow.Append(CreateCell("Panel Team Name", true, false, colWidth));
            headerRow.Append(CreateCell("Panel Team Signature", true, false, totalWidth - colWidth));
            table.AppendChild(headerRow);

            // 8. Data row
            string namesList = "";
            int count = 1;
            foreach (var member in members)
            {
                if (!string.IsNullOrWhiteSpace(member.EmployeeName))
                {
                    namesList += count + ". " + member.EmployeeName + "\n";
                    count++;
                }
            }
            namesList = namesList.TrimEnd('\n');

            TableRow dataRow = new TableRow();
            dataRow.Append(CreateCell(namesList, false, true, colWidth));
            dataRow.Append(CreateCell("", false, false, totalWidth - colWidth));
            table.AppendChild(dataRow);

            // 9. Insert table + spacer paragraph, then clear the placeholder
            targetParagraph.InsertAfterSelf(table);
            table.InsertAfterSelf(new Paragraph());
            ReplaceInParagraph(targetParagraph, placeholder, "");
        }

        private TableCell CreateCell(string text, bool isBold, bool isMultiLine, int widthDxa)
        {
            TableCell cell = new TableCell();
            TableCellProperties cellProps = new TableCellProperties(
                new TableCellWidth { Width = widthDxa.ToString(), Type = TableWidthUnitValues.Dxa },
                new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center }
            );
            cell.AppendChild(cellProps);

            string[] lines = isMultiLine
                ? text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None)
                : new[] { text };

            for (int i = 0; i < lines.Length; i++)
            {
                Paragraph p = new Paragraph();
                p.ParagraphProperties = new ParagraphProperties(
                    new Justification { Val = JustificationValues.Left }
                );

                if (isMultiLine && i < lines.Length - 1)
                {
                    p.ParagraphProperties.AppendChild(new SpacingBetweenLines { After = "60", Line = "240", LineRule = LineSpacingRuleValues.Auto });
                }

                Run r = new Run();
                RunProperties rProps = new RunProperties(new FontSize { Val = "20" }); // 10pt
                if (isBold) rProps.AppendChild(new Bold());

                r.AppendChild(rProps);
                r.AppendChild(new WordText(lines[i]) { Space = SpaceProcessingModeValues.Preserve });

                p.AppendChild(r);
                cell.AppendChild(p);
            }

            return cell;
        }

        private void FindAndReplace(OpenXmlElement root, string findText, string replaceText)
        {
            if (string.IsNullOrEmpty(findText)) return;
            if (replaceText == null) replaceText = "";

            // Split replacement text by newline to handle multi-line text
            string[] lines = replaceText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);

            foreach (var para in root.Descendants<Paragraph>())
            {
                string text = string.Join("", para.Descendants<WordText>().Select(t => t.Text));
                if (text.Contains(findText))
                {
                    if (lines.Length <= 1)
                    {
                        ReplaceInParagraph(para, findText, replaceText);
                    }
                    else
                    {
                        ReplaceWithMultipleLines(para, findText, lines);
                    }
                }
            }
        }

        private void ReplaceInParagraph(Paragraph paragraph, string findText, string replaceText)
        {
            var runs = paragraph.Descendants<Run>().ToList();
            if (runs.Count == 0) return;

            string fullText = string.Join("", runs.Select(r => r.Descendants<WordText>().FirstOrDefault()?.Text ?? ""));
            if (!fullText.Contains(findText)) return;

            Run firstRun = runs.First();
            string beforeText = fullText.Substring(0, fullText.IndexOf(findText));
            string afterText = fullText.Substring(fullText.IndexOf(findText) + findText.Length);

            // Clear all text in all runs
            foreach (var run in runs)
            {
                var textEl = run.Descendants<WordText>().FirstOrDefault();
                if (textEl != null) textEl.Text = "";
            }

            firstRun.RemoveAllChildren<WordText>();

            // Add text before
            if (!string.IsNullOrEmpty(beforeText))
                firstRun.AppendChild(new WordText(beforeText) { Space = SpaceProcessingModeValues.Preserve });

            // Add replacement text (with checkbox font handling)
            var newElements = BuildFormattedElements(replaceText, firstRun);
            foreach (var el in newElements)
            {
                firstRun.InsertAfterSelf(el);
                firstRun = (Run)el; // Update the anchor to the latest element
            }

            // Add text after
            if (!string.IsNullOrEmpty(afterText))
            {
                Run afterRun = new Run();
                afterRun.AppendChild(new WordText(afterText) { Space = SpaceProcessingModeValues.Preserve });
                firstRun.InsertAfterSelf(afterRun);
            }
        }

        private void ReplaceWithMultipleLines(Paragraph paragraph, string findText, string[] lines)
        {
            var runs = paragraph.Descendants<Run>().ToList();
            if (runs.Count == 0) return;

            string fullText = string.Join("", runs.Select(r => r.Descendants<WordText>().FirstOrDefault()?.Text ?? ""));
            if (!fullText.Contains(findText)) return;

            Run firstRun = runs.First();
            string beforeText = fullText.Substring(0, fullText.IndexOf(findText));
            string afterText = fullText.Substring(fullText.IndexOf(findText) + findText.Length);

            foreach (var run in runs)
            {
                var textEl = run.Descendants<WordText>().FirstOrDefault();
                if (textEl != null) textEl.Text = "";
            }

            firstRun.RemoveAllChildren<WordText>();

            if (!string.IsNullOrEmpty(beforeText))
                firstRun.AppendChild(new WordText(beforeText) { Space = SpaceProcessingModeValues.Preserve });

            // Add the multi-line text with tabs and breaks
            for (int i = 0; i < lines.Length; i++)
            {
                string[] tabParts = lines[i].Split('\t');
                for (int j = 0; j < tabParts.Length; j++)
                {
                    var newElements = BuildFormattedElements(tabParts[j], firstRun);
                    foreach (var el in newElements)
                    {
                        firstRun.InsertAfterSelf(el);
                        firstRun = (Run)el; // Update anchor
                    }

                    if (j < tabParts.Length - 1)
                    {
                        firstRun.AppendChild(new TabChar());
                    }
                }

                if (i < lines.Length - 1)
                {
                    firstRun.AppendChild(new Break());
                }
            }

            if (!string.IsNullOrEmpty(afterText))
            {
                Run afterRun = new Run();
                afterRun.AppendChild(new WordText(afterText) { Space = SpaceProcessingModeValues.Preserve });
                firstRun.InsertAfterSelf(afterRun);
            }
        }

        private List<Run> BuildFormattedElements(string text, Run baseRunFormat)
        {
            var elements = new List<Run>();
            if (string.IsNullOrEmpty(text)) return elements;

            // Split by checkbox characters, keeping the checkbox in the array
            string[] parts = System.Text.RegularExpressions.Regex.Split(text, "([☒☐])");

            foreach (string part in parts)
            {
                if (string.IsNullOrEmpty(part)) continue;

                Run newRun = new Run();

                // Copy existing formatting (bold, size, etc.) from the placeholder's run
                if (baseRunFormat.RunProperties != null)
                {
                    newRun.AppendChild(baseRunFormat.RunProperties.CloneNode(true));
                }

                WordText textElement = new WordText(part) { Space = SpaceProcessingModeValues.Preserve };

                // If this part is exactly a checkbox, override font
                if (part == "☒" || part == "☐")
                {
                    RunProperties rProps = newRun.RunProperties ?? new RunProperties();
                    // Remove existing fonts so we don't have conflicts
                    var existingFont = rProps.GetFirstChild<RunFonts>();
                    if (existingFont != null) existingFont.Remove();

                    rProps.AppendChild(new RunFonts { Ascii = "Segoe UI Symbol", HighAnsi = "Segoe UI Symbol", EastAsia = "Segoe UI Symbol" });

                    if (newRun.RunProperties == null)
                        newRun.PrependChild(rProps);
                }

                newRun.AppendChild(textElement);
                elements.Add(newRun);
            }

            return elements;
        }

        private byte[] ConvertDocxToPdf_Syncfusion(byte[] docxBytes)
        {
            try
            {
                Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Ngo9BigBOggjGyl/VkV+XU9AclRDX3xKf0x/TGpQb19xflBPallYVBYiSV9jS3hTc0RnWX5cd3FcTmBdV091XA==");

                using (MemoryStream docxStream = new MemoryStream(docxBytes))
                using (WordDocument wordDocument = new WordDocument(docxStream, FormatType.Automatic))
                {
                    using (DocIORenderer renderer = new DocIORenderer())
                    using (PdfDocument pdfDocument = renderer.ConvertToPDF(wordDocument))
                    {
                        using (MemoryStream pdfStream = new MemoryStream())
                        {
                            pdfDocument.Save(pdfStream);
                            return pdfStream.ToArray();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Syncfusion PDF conversion error: " + ex.Message);
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(ddlAssignmentNumber.SelectedValue, out int assignmentId) || assignmentId <= 0)
                {
                    ShowAlert("Please select a valid Assignment Number.");
                    return;
                }

                string baseFileName = "PanelTeamMinutes_" + assignmentId;
                string outputFolder = Server.MapPath("~/GeneratedLetters/");
                string pdfPath = Path.Combine(outputFolder, baseFileName + ".pdf");

                string script = $@"<script>window.open('/GeneratedLetters/{baseFileName}.pdf', '_blank');</script>";
                ClientScript.RegisterStartupScript(this.GetType(), "OpenPDF", script);
            }
            catch (System.Threading.ThreadAbortException)
            {
                // Ignore - caused by Response.End() //
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Error: ' + '" + ex.Message.Replace("'", "\\'") + "'); </script>");
            }

        }




    }
}