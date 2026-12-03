using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using LIMS.BLL;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using DataTable = System.Data.DataTable;
using OpenXmlText = DocumentFormat.OpenXml.Wordprocessing.Text;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocIORenderer;
using Syncfusion.Pdf;

namespace LIMS
{
    public partial class LSSM_AuditReportTemplate : System.Web.UI.Page
    {
        private const string TemplateFolder = "~/Inputfiles/";
        private const string DraftFolder = "~/Audit/ReportDrafts/Stage";
        private const string UploadFolder = "~/Audit/Reports/Stage";
        private const int MaxFileBytes = 20 * 1024 * 1024;

        LSSM_AuditAssignmentBLL objBLL = new LSSM_AuditAssignmentBLL();
        DAL.CM _cm = new DAL.CM();

        protected void Page_Load(object sender, EventArgs e)
        {
            string licenseKey = "Ngo9BigBOggjGyl/VkV+XU9AclRDX3xKf0x/TGpQb19xflBPallYVBYiSV9jS3hTc0RnWX5cd3FcTmBdV091XA==";
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(licenseKey);
            if (IsPostBack) return;

            int applicationId;
            if (!int.TryParse(Request.QueryString["id"], out applicationId))
            {
                Disable("Application ID is missing.");
                return;
            }

            int stage = ResolveStage(applicationId);
            if (stage == 0)
            {
                Disable("This application is not ready for the audit report.");
                return;
            }

            hfApplicationID.Value = applicationId.ToString();
            hfStage.Value = stage.ToString();
            lblTitle.Text = "Stage " + stage + " Audit Report";
            ShowUploaded(applicationId, stage);
        }

        #region Stage resolution (AuditStatusId)

        private int ResolveStage(int applicationId)
        {
            int appStatus = _cm.GetApplicationStatus(applicationId);

            if ((appStatus == 28 || appStatus == 29) && _cm.GetStepStatus(applicationId, 28, 29) > 0) return 2;
            if ((appStatus == 22 || appStatus == 23) && _cm.GetStepStatus(applicationId, 22, 23) > 0) return 1;
            return 0;
        }

        private string CheckStep(int applicationId, int stage)
        {
            if (ResolveStage(applicationId) != stage)
                return "This application is not at the Stage " + stage + " audit report step.";
            return "";
        }

        private void Disable(string message)
        {
            btnDownload.Enabled = false;
            btnUpload.Enabled = false;
            Alert(message);
        }

        #endregion

        #region Download

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            int applicationId = Convert.ToInt32(hfApplicationID.Value);
            int stage = Convert.ToInt32(hfStage.Value);

            try
            {
                string error = CheckStep(applicationId, stage);
                if (error != "")
                {
                    Alert(error);
                    return;
                }

                string templatePath = Server.MapPath(TemplateFolder + "AuditReport_Stage" + stage + ".docx");
                if (!File.Exists(templatePath))
                {
                    Alert("Template not found: AuditReport_Stage " + stage + ".docx");
                    return;
                }

                Dictionary<string, string> replacements = BuildReplacements(applicationId, stage);
                if (replacements == null)
                {
                    Alert("Audit assignment not found. Please save the audit assignment first.");
                    return;
                }

                string dir = Server.MapPath(DraftFolder + stage);
                Directory.CreateDirectory(dir);

                string fileName = "AuditReport_Stage" + stage + "_App" + applicationId + ".docx";
                string outputPath = Path.Combine(dir, fileName);

                File.Copy(templatePath, outputPath, true);

                using (WordprocessingDocument doc = WordprocessingDocument.Open(outputPath, true))
                {
                    MainDocumentPart main = doc.MainDocumentPart;
                    ReplaceTextInElement(main.Document.Body, replacements);

                    foreach (HeaderPart h in main.HeaderParts)
                        ReplaceTextInElement(h.Header, replacements);

                    foreach (FooterPart f in main.FooterParts)
                        ReplaceTextInElement(f.Footer, replacements);

                    main.Document.Save();
                }

                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
                Response.AddHeader("Content-Length", new FileInfo(outputPath).Length.ToString());
                Response.TransmitFile(outputPath);
                Response.Flush();
                Response.SuppressContent = true;
                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
            catch (System.Threading.ThreadAbortException)
            {
            }
            catch (Exception ex)
            {
                Alert("Download error: " + ex.Message);
            }
        }

        private Dictionary<string, string> BuildReplacements(int applicationId, int stage)
        {
            int assignmentId = objBLL.GetAssignmentIdByApplication(applicationId, stage);
            if (assignmentId == 0) return null;

            DataSet ds = objBLL.LoadAssignment(assignmentId);
            if (ds.Tables.Count < 2 || ds.Tables[0].Rows.Count == 0) return null;

            DataRow h = ds.Tables[0].Rows[0];
            DataTable members = ds.Tables[1];

            DataTable appTable = objBLL.GetApplication(applicationId);
            DataRow a = appTable.Rows.Count > 0 ? appTable.Rows[0] : null;

            DateTime start = Convert.ToDateTime(h["AuditStartDate"]);
            DateTime end = Convert.ToDateTime(h["AuditEndDate"]);
            int days = (end.Date - start.Date).Days + 1;
            string auditDates = LSSM_LetterFormat.TanggalPenugasan(start, end);

            return new Dictionary<string, string>
            {
                { "{StaNo}", Val(h, "AssignmentNo") },
                { "{ReportDate}", LSSM_LetterFormat.Tanggal(DateTime.Today) },
                { "{Company}", Val(h, "CompanyName") },
                { "{Address}", Val(h, "CompanyAddress") },
                { "{ContactPerson}", Val(h, "ContactPerson") },
                { "{Email}", a == null ? "-" : Val(a, "Email") },
                { "{Telephone}", Val(h, "Telephone") },
                { "{Language}", a == null ? "-" : Val(a, "AuditLanguage") },
                { "{Scope}", Val(h, "CertificationScope") },
                { "{AuditType}", LSSM_LetterFormat.TipeSertifikasi(stage, Val(h, "CertificationType")) },
                { "{AuditCriteria}", LSSM_LetterFormat.StandarAcuan(Val(h, "StandardCode")) },
                { "{LeadAuditor}", Names(members, "Lead Auditor") },
                { "{TeamAuditors}", NamesExcept(members, "Lead Auditor", "Technical Expert") },
                { "{TechnicalExperts}", Names(members, "Technical Expert") },
                { "{Shift}", a == null ? "-" : Val(a, "ShiftOperation") },
                { "{AuditDate}", auditDates },
                { "{AuditDates}", auditDates },
                { "{AuditLocation}", Val(h, "AuditLocation") },
                { "{Duration}", days + " man/days" },
                { "{AuditorCount}", members.Rows.Count.ToString() },
                { "{Stage}", stage.ToString() }
            };
        }

        private static string Val(DataRow r, string column)
        {
            if (!r.Table.Columns.Contains(column) || r[column] == DBNull.Value) return "";
            return Convert.ToString(r[column]);
        }

        private static string Names(DataTable members, string role)
        {
            string s = string.Join(", ", members.AsEnumerable()
                .Where(r => Convert.ToString(r["TeamRole"]) == role)
                .Select(r => Convert.ToString(r["EmployeeName"])));
            return s == "" ? "-" : s;
        }

        private static string NamesExcept(DataTable members, params string[] roles)
        {
            string s = string.Join(", ", members.AsEnumerable()
                .Where(r => !roles.Contains(Convert.ToString(r["TeamRole"])))
                .Select(r => Convert.ToString(r["EmployeeName"])));
            return s == "" ? "-" : s;
        }

        #endregion

        #region Upload completed report

        private string ValidateUpload(int applicationId, int stage)
        {
            string error = CheckStep(applicationId, stage);
            if (error != "") return error;

            if (!fuReport.HasFile)
                return "Please choose the completed report file.";

            if (fuReport.PostedFile.ContentLength <= 0)
                return "The selected file is empty.";

            if (fuReport.PostedFile.ContentLength > MaxFileBytes)
                return "The file is too large. Maximum size is 20 MB.";

            string ext = Path.GetExtension(fuReport.FileName).ToLowerInvariant();
            if (ext != ".doc" && ext != ".docx" && ext != ".pdf")
                return "Please upload a Word (.doc, .docx) or PDF file.";

            if (objBLL.GetAssignmentIdByApplication(applicationId, stage) <= 0)
                return "Audit assignment not found. Please save the audit assignment first.";

            return "";
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            int applicationId = Convert.ToInt32(hfApplicationID.Value);
            int stage = Convert.ToInt32(hfStage.Value);

            try
            {
                string error = ValidateUpload(applicationId, stage);
                if (error != "")
                {
                    Alert(error);
                    return;
                }

                string ext = Path.GetExtension(fuReport.FileName).ToLowerInvariant();
                byte[] fileBytes = fuReport.FileBytes;
                byte[] pdfBytes = ext == ".pdf" ? fileBytes : ConvertToPdf(fileBytes);

                string dir = Server.MapPath(UploadFolder + stage);
                Directory.CreateDirectory(dir);

                string baseName = "AuditReport_Stage" + stage + "_App" + applicationId
                    + "_" + DateTime.Now.ToString("yyyyMMddHHmmss");

                File.WriteAllBytes(Path.Combine(dir, baseName + ext), fileBytes);
                if (ext != ".pdf")
                    File.WriteAllBytes(Path.Combine(dir, baseName + ".pdf"), pdfBytes);

                UpdateStatuses(applicationId, stage);

                ShowUploaded(applicationId, stage);
                Alert("Report uploaded and PDF generated successfully.");
            }
            catch (Exception ex)
            {
                Alert("Upload error: " + ex.Message);
            }
        }

        private byte[] ConvertToPdf(byte[] wordBytes)
        {
            try
            {
                using (MemoryStream input = new MemoryStream(wordBytes))
                using (Syncfusion.DocIO.DLS.WordDocument word = new Syncfusion.DocIO.DLS.WordDocument(input, Syncfusion.DocIO.FormatType.Automatic))
                using (Syncfusion.DocIORenderer.DocIORenderer renderer = new Syncfusion.DocIORenderer.DocIORenderer())
                using (Syncfusion.Pdf.PdfDocument pdf = renderer.ConvertToPDF(word))
                using (MemoryStream output = new MemoryStream())
                {
                    pdf.Save(output);
                    return output.ToArray();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("PDF conversion failed: " + ex.Message);
            }
        }

        private string LatestPdf(int applicationId, int stage)
        {
            string dir = Server.MapPath(UploadFolder + stage);
            if (!Directory.Exists(dir)) return null;

            return Directory.GetFiles(dir, "AuditReport_Stage" + stage + "_App" + applicationId + "_*.pdf")
                .OrderByDescending(f => f).FirstOrDefault();
        }

        private void ShowUploaded(int applicationId, int stage)
        {
            string dir = Server.MapPath(UploadFolder + stage);
            if (!Directory.Exists(dir))
            {
                btnPreview.Visible = false;
                return;
            }

            string latest = Directory.GetFiles(dir, "AuditReport_Stage" + stage + "_App" + applicationId + "_*")
                .OrderByDescending(f => f).FirstOrDefault();

            lblUploaded.Text = latest == null ? "" : "Last uploaded file: " + Path.GetFileName(latest);
            btnPreview.Visible = LatestPdf(applicationId, stage) != null;
        }

        protected void btnPreview_Click(object sender, EventArgs e)
        {
            try
            {
                int applicationId = Convert.ToInt32(hfApplicationID.Value);
                int stage = Convert.ToInt32(hfStage.Value);

                string pdfPath = LatestPdf(applicationId, stage);
                if (pdfPath == null)
                {
                    Alert("No PDF found. Please upload the completed report first.");
                    return;
                }

                Response.Clear();
                Response.ClearHeaders();
                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", "inline; filename=" + Path.GetFileName(pdfPath));
                Response.AddHeader("Content-Length", new FileInfo(pdfPath).Length.ToString());
                Response.TransmitFile(pdfPath);
                Response.Flush();
                Response.SuppressContent = true;
                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
            catch (System.Threading.ThreadAbortException)
            {
            }
            catch (Exception ex)
            {
                Alert("Preview error: " + ex.Message);
            }
        }

        private void UpdateStatuses(int applicationId, int stage)
        {
            int target = stage == 1 ? 23 : 29;
            int open = target - 1;

            int assignmentId = objBLL.GetAssignmentIdByApplication(applicationId, stage);

            if (assignmentId > 0 && _cm.GetStepStatus(applicationId, open) == open)
                _cm.UpdateAuditAssignmentStatus(assignmentId, target);

            if (_cm.GetApplicationStatus(applicationId) < target)
                _cm.UpdateApplicationStatus(applicationId, target);
        }

        #endregion

        #region Word helpers

        private void ReplaceTextInElement(OpenXmlElement container, Dictionary<string, string> replacements)
        {
            if (container == null) return;

            foreach (Paragraph p in container.Descendants<Paragraph>().ToList())
                ReplacePlaceholdersInParagraph(p, replacements);
        }

        private void ReplacePlaceholdersInParagraph(Paragraph paragraph, Dictionary<string, string> replacements)
        {
            List<Run> runs = paragraph.Descendants<Run>().ToList();
            if (runs.Count == 0) return;

            string fullText = string.Concat(runs.Select(r => r.InnerText));
            if (string.IsNullOrEmpty(fullText)) return;

            bool matched = false;
            string newText = fullText;
            foreach (KeyValuePair<string, string> kvp in replacements)
            {
                if (newText.Contains(kvp.Key))
                {
                    newText = newText.Replace(kvp.Key, kvp.Value ?? string.Empty);
                    matched = true;
                }
            }

            if (!matched) return;

            RunProperties rPr = runs[0].RunProperties != null
                ? (RunProperties)runs[0].RunProperties.CloneNode(true) : null;

            for (int i = 1; i < runs.Count; i++) runs[i].Remove();

            Run first = runs[0];
            first.RemoveAllChildren<OpenXmlText>();
            first.RemoveAllChildren<RunProperties>();
            if (rPr != null) first.PrependChild(rPr);
            first.AppendChild(new OpenXmlText(newText) { Space = SpaceProcessingModeValues.Preserve });
        }

        #endregion

        private void Alert(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                "alert('" + message.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ") + "');", true);
        }
    }
}