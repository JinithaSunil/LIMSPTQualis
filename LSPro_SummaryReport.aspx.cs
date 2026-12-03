using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using LIMS.BLL;
using LIMS.Models;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocIORenderer;
using Syncfusion.Pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Break = DocumentFormat.OpenXml.Wordprocessing.Break;
using FontSize = DocumentFormat.OpenXml.Wordprocessing.FontSize;
using FormatType = Syncfusion.DocIO.FormatType;
using Paragraph = DocumentFormat.OpenXml.Wordprocessing.Paragraph;
using Run = DocumentFormat.OpenXml.Wordprocessing.Run;
using TableCell = DocumentFormat.OpenXml.Wordprocessing.TableCell;
using TableRow = DocumentFormat.OpenXml.Wordprocessing.TableRow;
using WordDocument = Syncfusion.DocIO.DLS.WordDocument;
using WordText = DocumentFormat.OpenXml.Wordprocessing.Text;

namespace LIMS
{
    public partial class LSPro_SummaryReport : System.Web.UI.Page
    {
        private LSPro_ApplicationBLL _bal = new LSPro_ApplicationBLL();

        private const string ReportFont = "Calibri";
        private const string ReportFontSize = "22"; // 11pt //

        private int AppId
        {
            get
            {
                int id;
                return int.TryParse(Request.QueryString["ApplicationId"], out id) ? id : 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Ngo9BigBOggjGyl/VkV+XU9AclRDX3xKf0x/TGpQb19xflBPallYVBYiSV9jS3hTc0RnWX5cd3FcTmBdV091XA==");

            if (!IsPostBack)
            {
                if (Session["EmployeeIdGet"] == null || Convert.ToInt32(Session["EmployeeIdGet"]) <= 0)
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Session Timeout/ Employee Id not Getting!'); setTimeout(function() { window.location = 'Login.aspx'; }, 100); </script>");
                    return;
                }

                txtReportBy.Text = Session["EmployeeName"].ToString();
                if (AppId <= 0)
                {
                    ShowAlert("ApplicationId is missing in the URL.");
                    return;
                }

                LoadData(AppId);
            }
        }

        private void LoadData(int appId)
        {
            try
            {
                var data = _bal.GetReportData(appId);
                if (data != null)
                {
                    // AuditPlanMaster & AuditorTeamMaster Data
                    txtAuditPurpose.Text = data.AuditPurpose;
                    txtCompany.Text = data.Company;
                    txtFactoryAddress.Text = data.FactoryAddress;
                    txtAuditDate.Text = data.AuditDate;
                    txtAuditTeam.Text = data.AuditTeam;
                    txtGuidanceStandard.Text = data.GuidanceStandard;
                    txtProductName.Text = data.ProductName;
                    txtBrand.Text = data.Brand;

                    // Summary Report Specific Data (If previously saved)
                    txtMajor.Text = data.MajorCount.ToString();
                    txtMinor.Text = data.MinorCount.ToString();
                    txtObs.Text = data.ObsCount.ToString();
                    txtMinorDetails.Text = data.MinorDetails;
                    txtObservationDetails.Text = data.ObservationDetails;
                    txtPositiveFinding.Text = data.PositiveFinding;
                    txtConclusion.Text = data.Conclusion;
                    txtReportBy.Text = data.ReportBy;
                    txtConfirm.Text = data.Confirm;
                    txtLeadAuditor.Text = data.LeadAuditor;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                ShowAlert("Error loading data: " + ex.Message);
            }
        }

        protected void btnSaveData_Click(object sender, EventArgs e)
        {
            try
            {
                if (AppId <= 0) { ShowAlert("ApplicationId is missing."); return; }
                int employeeId = Convert.ToInt32(Session["EmployeeIdGet"]);

                var model = BuildModelFromForm();
                model.ApplicationId = AppId;
                model.CreatedBy = employeeId;

                _bal.SaveReport(model);
                ShowMessage("Summary Report saved successfully!", true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                ShowAlert("Error saving data: " + ex.Message);
            }
        }

        private LSPro_SummaryReport_Model BuildModelFromForm()
        {
            int major = 0, minor = 0, obs = 0;
            int.TryParse(txtMajor.Text, out major);
            int.TryParse(txtMinor.Text, out minor);
            int.TryParse(txtObs.Text, out obs);

            return new LSPro_SummaryReport_Model
            {
                AuditPurpose = txtAuditPurpose.Text.Trim(),
                Company = txtCompany.Text.Trim(),
                FactoryAddress = txtFactoryAddress.Text.Trim(),
                AuditDate = txtAuditDate.Text.Trim(),
                AuditTeam = txtAuditTeam.Text.Trim(),
                GuidanceStandard = txtGuidanceStandard.Text.Trim(),
                ProductName = txtProductName.Text.Trim(),
                Brand = txtBrand.Text.Trim(),
                MajorCount = major,
                MinorCount = minor,
                ObsCount = obs,
                MinorDetails = txtMinorDetails.Text.Trim(),
                ObservationDetails = txtObservationDetails.Text.Trim(),
                PositiveFinding = txtPositiveFinding.Text.Trim(),
                Conclusion = txtConclusion.Text.Trim(),
                ReportBy = txtReportBy.Text.Trim(),
                Confirm = txtConfirm.Text.Trim(),
                LeadAuditor = txtLeadAuditor.Text.Trim()
            };
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect("LSPro_SummaryReport.aspx?ApplicationId=" + AppId);
        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                btnSaveData_Click(sender, e); // Auto-save before generating

                string templatePath = Server.MapPath("~/InputFiles/LSPRO_Summary_Template.docx");
                string outputFolder = Server.MapPath("~/GeneratedLetters/");

                if (!File.Exists(templatePath))
                {
                    ShowAlert("Template not found at: " + templatePath);
                    return;
                }
                if (!Directory.Exists(outputFolder))
                    Directory.CreateDirectory(outputFolder);

                string baseFileName = "LSPRO_Summary_" + AppId;
                string docxPath = Path.Combine(outputFolder, baseFileName + ".docx");
                string pdfPath = Path.Combine(outputFolder, baseFileName + ".pdf");

                byte[] templateBytes = File.ReadAllBytes(templatePath);
                byte[] processedBytes = ProcessSummaryDocument(templateBytes);
                File.WriteAllBytes(docxPath, processedBytes);

                byte[] pdfBytes = ConvertDocxToPdf_Syncfusion(processedBytes);
                File.WriteAllBytes(pdfPath, pdfBytes);

                string timestamp = DateTime.Now.Ticks.ToString();
                string script = $"<script>window.open('/GeneratedLetters/{baseFileName}.pdf?t={timestamp}', '_blank');</script>";
                ClientScript.RegisterStartupScript(this.GetType(), "OpenPDF", script);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                ShowAlert("Error generating report: " + ex.Message);
            }
        }

        private byte[] ProcessSummaryDocument(byte[] templateBytes)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                stream.Write(templateBytes, 0, templateBytes.Length);
                using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(stream, true))
                {
                    var mainPart = wordDoc.MainDocumentPart;
                    var body = mainPart.Document.Body;

                    var replacements = new Dictionary<string, string>
                    {
                        { "{AuditPurpose}",     txtAuditPurpose.Text.Trim() },
                        { "{Company}",          txtCompany.Text.Trim() },
                        { "{FactoryAddress}",   txtFactoryAddress.Text.Trim() },
                        { "{AuditDate}",        txtAuditDate.Text.Trim() },
                        { "{AuditTeam}",        txtAuditTeam.Text.Trim() },
                        { "{GuidanceStandard}", txtGuidanceStandard.Text.Trim() },
                        { "{ProductName}",      txtProductName.Text.Trim() },
                        { "{Brand}",            txtBrand.Text.Trim() },
                        { "{MajorCount}",       txtMajor.Text.Trim() },
                        { "{MinorCount}",       txtMinor.Text.Trim() },
                        { "{ObsCount}",         txtObs.Text.Trim() },
                        { "{MinorDetails}",     txtMinorDetails.Text.Trim() },
                        { "{ObservationDetails}", txtObservationDetails.Text.Trim() },
                        { "{PositiveFinding}",  txtPositiveFinding.Text.Trim() },
                        { "{Conclusion}",       txtConclusion.Text.Trim() },
                        { "{ReportBy}",         txtReportBy.Text.Trim() },
                        { "{Confirm}",          txtConfirm.Text.Trim() },
                        { "{LeadAuditor}",      txtLeadAuditor.Text.Trim() }
                    };

                    foreach (var kvp in replacements)
                        FindAndReplace(body, kvp.Key, kvp.Value);

                    foreach (var hp in mainPart.HeaderParts)
                        foreach (var kvp in replacements) FindAndReplace(hp.Header, kvp.Key, kvp.Value);
                    foreach (var fp in mainPart.FooterParts)
                        foreach (var kvp in replacements) FindAndReplace(fp.Footer, kvp.Key, kvp.Value);

                    mainPart.Document.Save();
                }
                return stream.ToArray();
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            if (AppId <= 0) { ShowAlert("ApplicationId is missing."); return; }

            string baseFileName = "LSPRO_Summary_" + AppId;
            string pdfPath = Path.Combine(Server.MapPath("~/GeneratedLetters/"), baseFileName + ".pdf");

            if (!File.Exists(pdfPath))
            {
                ShowAlert("Report is not generated yet. Please click 'Generate Summary Report' first.");
                return;
            }

            string timestamp = DateTime.Now.Ticks.ToString();
            string script = $"<script>window.open('/GeneratedLetters/{baseFileName}.pdf?t={timestamp}', '_blank');</script>";
            ClientScript.RegisterStartupScript(this.GetType(), "OpenPDF", script);
        }
               
        private byte[] ConvertDocxToPdf_Syncfusion(byte[] docxBytes)
        {
            try
            {
                using (MemoryStream docxStream = new MemoryStream(docxBytes))
                using (WordDocument wordDocument = new WordDocument(docxStream, FormatType.Automatic))
                using (DocIORenderer renderer = new DocIORenderer())
                using (PdfDocument pdfDocument = renderer.ConvertToPDF(wordDocument))
                using (MemoryStream pdfStream = new MemoryStream())
                {
                    pdfDocument.Save(pdfStream);
                    return pdfStream.ToArray();
                }
            }
            catch (Exception ex) { throw new Exception("Syncfusion PDF error: " + ex.Message, ex); }
        }

        private void FindAndReplace(OpenXmlElement root, string findText, string replaceText)
        {
            if (root == null || string.IsNullOrEmpty(findText)) return;
            if (replaceText == null) replaceText = "";
            string[] lines = replaceText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            foreach (var para in root.Descendants<Paragraph>().ToList())
            {
                string text = string.Join("", para.Descendants<WordText>().Select(t => t.Text));
                if (!text.Contains(findText)) continue;
                if (lines.Length <= 1) ReplaceInParagraph(para, findText, replaceText);
                else ReplaceWithMultipleLines(para, findText, lines);
            }
        }

        private void ReplaceInParagraph(Paragraph paragraph, string findText, string replaceText)
        {
            var runs = paragraph.Descendants<Run>().ToList();
            if (runs.Count == 0) return;
            string fullText = string.Join("", runs.Select(r => r.Descendants<WordText>().FirstOrDefault()?.Text ?? ""));
            int idx = fullText.IndexOf(findText);
            if (idx < 0) return;
            Run firstRun = runs.First();
            string beforeText = fullText.Substring(0, idx);
            string afterText = fullText.Substring(idx + findText.Length);
            foreach (var run in runs) { var textEl = run.Descendants<WordText>().FirstOrDefault(); if (textEl != null) textEl.Text = ""; }
            firstRun.RemoveAllChildren<WordText>();
            if (!string.IsNullOrEmpty(beforeText)) firstRun.AppendChild(new WordText(beforeText) { Space = SpaceProcessingModeValues.Preserve });
            if (!string.IsNullOrEmpty(replaceText))
            {
                Run newRun = new Run(BuildRunProps(firstRun));
                newRun.AppendChild(new WordText(replaceText) { Space = SpaceProcessingModeValues.Preserve });
                firstRun.InsertAfterSelf(newRun);
                firstRun = newRun;
            }
            if (!string.IsNullOrEmpty(afterText))
            {
                Run afterRun = new Run(BuildRunProps(firstRun));
                afterRun.AppendChild(new WordText(afterText) { Space = SpaceProcessingModeValues.Preserve });
                firstRun.InsertAfterSelf(afterRun);
            }
        }

        private void ReplaceWithMultipleLines(Paragraph paragraph, string findText, string[] lines)
        {
            var runs = paragraph.Descendants<Run>().ToList();
            if (runs.Count == 0) return;
            string fullText = string.Join("", runs.Select(r => r.Descendants<WordText>().FirstOrDefault()?.Text ?? ""));
            int idx = fullText.IndexOf(findText);
            if (idx < 0) return;
            Run firstRun = runs.First();
            string beforeText = fullText.Substring(0, idx);
            string afterText = fullText.Substring(idx + findText.Length);
            foreach (var run in runs) { var textEl = run.Descendants<WordText>().FirstOrDefault(); if (textEl != null) textEl.Text = ""; }
            firstRun.RemoveAllChildren<WordText>();
            if (!string.IsNullOrEmpty(beforeText)) firstRun.AppendChild(new WordText(beforeText) { Space = SpaceProcessingModeValues.Preserve });
            for (int i = 0; i < lines.Length; i++)
            {
                Run r = new Run(BuildRunProps(firstRun));
                if (!string.IsNullOrEmpty(lines[i])) r.AppendChild(new WordText(lines[i]) { Space = SpaceProcessingModeValues.Preserve });
                if (i < lines.Length - 1) r.AppendChild(new Break());
                firstRun.InsertAfterSelf(r);
                firstRun = r;
            }
            if (!string.IsNullOrEmpty(afterText))
            {
                Run afterRun = new Run(BuildRunProps(firstRun));
                afterRun.AppendChild(new WordText(afterText) { Space = SpaceProcessingModeValues.Preserve });
                firstRun.InsertAfterSelf(afterRun);
            }
        }

        private static RunProperties BuildRunProps(Run source)
        {
            RunProperties rProps = source?.RunProperties != null ? (RunProperties)source.RunProperties.CloneNode(true) : new RunProperties();
            rProps.RemoveAllChildren<RunFonts>();
            rProps.RemoveAllChildren<FontSize>();
            rProps.PrependChild(new RunFonts { Ascii = ReportFont, HighAnsi = ReportFont, EastAsia = ReportFont });
            rProps.AppendChild(new FontSize { Val = ReportFontSize });
            return rProps;
        }

        private void ShowMessage(string msg, bool success)
        {
            lblMessage.ForeColor = success ? System.Drawing.Color.Green : System.Drawing.Color.Red;
            lblMessage.Text = msg;
        }

        private void ShowAlert(string msg)
        {
            var safe = (msg ?? "").Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ");
            Page.ClientScript.RegisterStartupScript(GetType(), "ShowAlert_" + Guid.NewGuid().ToString("N"), $"<script>alert('{safe}');</script>", addScriptTags: false);
        }


    }
}