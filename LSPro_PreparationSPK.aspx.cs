using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Irony;
using LIMS.BLL;
using LIMS.DAL;
using LIMS.Models;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocIORenderer;
using Syncfusion.Pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.UI.WebControls;
using Break = DocumentFormat.OpenXml.Wordprocessing.Break;
using FontSize = DocumentFormat.OpenXml.Wordprocessing.FontSize;
using FormatType = Syncfusion.DocIO.FormatType;
using ListItem = System.Web.UI.WebControls.ListItem;
using OutlineLevel = DocumentFormat.OpenXml.Wordprocessing.OutlineLevel;
using Paragraph = DocumentFormat.OpenXml.Wordprocessing.Paragraph;
using Run = DocumentFormat.OpenXml.Wordprocessing.Run;
using WordDocument = Syncfusion.DocIO.DLS.WordDocument;
using WordText = DocumentFormat.OpenXml.Wordprocessing.Text;

namespace LIMS
{
    public partial class LSPro_PreparationSPK : System.Web.UI.Page
    {
        private LSPro_ApplicationBLL _bal = new LSPro_ApplicationBLL();

        private const string ReportFont = "Calibri";
        private const string ReportFontSize = "22"; // 11pt

        // Footer values from the form (TSQ-LSP-QAF-021)
        private const string DocNo = "TSQ-LSP-QAF-021";
        private const string EffectiveDate = "07/04/2026";
        private const string Revision = "04";

        
        protected void Page_Load(object sender, EventArgs e)
        {
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Ngo9BigBOggjGyl/VkV+XU9AclRDX3xKf0x/TGpQb19xflBPallYVBYiSV9jS3hTc0RnWX5cd3FcTmBdV091XA==");

            if (!IsPostBack)
            {
                if (Session["EmployeeIdGet"] == null || Convert.ToInt32(Session["EmployeeIdGet"]) <= 0)
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts",
                        "<script> alert('Session Timeout/ Employee Id not Getting!'); setTimeout(function() { window.location = 'Login.aspx'; }, 100); </script>");
                    return;
                }

                BindApplicationDropdown();
                txtLetterDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                //txtLetterNo.Text = BuildDefaultLetterNo();
            }
        }

        private void BindApplicationDropdown()
        {
            try
            {
                var items1 = _bal.GetAuditApplicationNumberForDropdown() ?? new List<AuditPlanMaster>();

                // De-duplicate on ApplicationId
                var list = items1
                    .GroupBy(x => x.ApplicationId)
                    .Select(g => g.First())
                    .OrderBy(x => x.ApplicationNumber)
                    .ToList();

                ddlApplicationNumber.DataSource = list;
                ddlApplicationNumber.DataTextField = "ApplicationNumber";
                ddlApplicationNumber.DataValueField = "ApplicationId";
                ddlApplicationNumber.DataBind();
                ddlApplicationNumber.Items.Insert(0, new ListItem("-- Select --", "0"));

                if (list.Count == 0)
                    ShowMessage("No Application Numbers found.", false);
            }
            catch (System.Threading.ThreadAbortException) { }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"[BindApplicationDropdown] {ex}");
                ShowAlert("Error loading dropdown: " + ex.Message);
            }
        }

        protected void ddlApplicationNumber_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ClearFields();

                if (!int.TryParse(ddlApplicationNumber.SelectedValue, out int appId) || appId <= 0)
                    return;

                // 1. Application (company / factory / product / brand / standard)
                var app = _bal.GetAssignmentById(appId);
                if (app != null)
                {
                    txtCompany.Text = app.AppCompanyName ?? "";
                    txtCompanyAddress.Text = app.AppAddress ?? "";
                    txtFactory.Text = app.FactCompanyName ?? "";
                    txtFactoryAddress.Text = app.FactAddress ?? "";
                    txtProduct.Text = app.ProductName ?? "";
                    txtProductStandard.Text = app.SNINumber ?? "";
                    txtBrand.Text = app.Brand ?? "";
                    txtSamplingAddress.Text = app.FactAddress ?? "";   // default = factory address

                }

                // 2. Saved Audit Plan (overrides application values + dates + observer)
                int planId = _bal.GetAuditPlanMasterIdByApplication(appId);
                if (planId > 0)
                {
                    var plan = _bal.GetAuditPlanMasterById(planId);
                    if (plan != null)
                    {
                        SetSubject(plan.AuditType);

                        SetIfNotEmpty(txtCompany, SplitFirstLine(plan.CompanyNameAndAddress));
                        SetIfNotEmpty(txtCompanyAddress, SplitRest(plan.CompanyNameAndAddress));
                        SetIfNotEmpty(txtFactory, SplitFirstLine(plan.FactoryNameAndAddress));
                        SetIfNotEmpty(txtFactoryAddress, SplitRest(plan.FactoryNameAndAddress));
                        SetIfNotEmpty(txtProduct, plan.ProductName);
                        SetIfNotEmpty(txtBrand, plan.BrandName);
                        SetIfNotEmpty(txtProductStandard, plan.ReferenceStandard);
                        txtObserver.Text = plan.ObserverRegulator ?? "";
                        txtLetterNo.Text = plan.AuditPlanNumber ?? "";
                        txtAuditStartDate.Text = plan.AuditStartDate.HasValue ? plan.AuditStartDate.Value.ToString("yyyy-MM-dd") : "";
                        txtAuditEndDate.Text = plan.AuditEndDate.HasValue ? plan.AuditEndDate.Value.ToString("yyyy-MM-dd") : "";

                        if (string.IsNullOrWhiteSpace(txtSamplingAddress.Text))
                            txtSamplingAddress.Text = txtFactoryAddress.Text;
                    }

                    // 3. Auditor team
                    var team = _bal.GetAuditorTeam(planId) ?? new List<AuditorTeamMember>();
                    gvTeam.DataSource = team;
                    gvTeam.DataBind();
                    FillTeamFields(team);
                }
                else
                {
                    gvTeam.DataSource = null;
                    gvTeam.DataBind();
                }
            }
            catch (System.Threading.ThreadAbortException) { }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ddlApplicationNumber_SelectedIndexChanged: {ex}");
                ShowAlert("Error occurred. Please contact support.");
            }
        }

        private void FillTeamFields(List<AuditorTeamMember> team)
        {
            var leadTechSampling = new List<string>();
            var systemAuditors = new List<string>();

            foreach (var m in team)
            {
                if (string.IsNullOrWhiteSpace(m.AuditorTeamEmaployeeName)) continue;

                string role = (m.RoleName ?? "").ToLowerInvariant();
                string name = m.AuditorTeamEmaployeeName.Trim();

                if (role.Contains("system"))
                    systemAuditors.Add(name);
                else if (m.IsLeadAuditor || role.Contains("lead") || role.Contains("technical") || role.Contains("sampl"))
                    leadTechSampling.Add(name);
                else
                    leadTechSampling.Add(name);   // any other role is still part of the team
            }

            txtLeadTechSampling.Text = string.Join(", ", leadTechSampling.Distinct());
            txtAuditorSystem.Text = string.Join(", ", systemAuditors.Distinct());
        }
                        
        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsValid) return;

                if (!int.TryParse(ddlApplicationNumber.SelectedValue, out int appId) || appId <= 0)
                {
                    ShowAlert("Please select a valid Application Number.");
                    return;
                }

                string templatePath = Server.MapPath("~/InputFiles/LSPRO_SPK_AuditAndPPC_Template.docx");
                string outputFolder = Server.MapPath("~/GeneratedLetters/");

                if (!File.Exists(templatePath))
                {
                    ShowAlert("Template not found at: " + templatePath);
                    return;
                }
                if (!Directory.Exists(outputFolder))
                    Directory.CreateDirectory(outputFolder);

                string baseFileName = "LSPRO_SPK_" + appId;
                string docxPath = Path.Combine(outputFolder, baseFileName + ".docx");
                string pdfPath = Path.Combine(outputFolder, baseFileName + ".pdf");

                byte[] templateBytes = File.ReadAllBytes(templatePath);
                byte[] processedBytes = ProcessSpkDocument(templateBytes);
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
                ShowAlert("Error generating SPK: " + ex.Message);
            }
        }

        private const int ContactTabPosition = 3000;   // twips from the left margin (4500 = about 3.1 inch). Increase to push the phone column right.

        private string BuildContactPersonList()
        {
            var lines = new List<string>();
            int no = 1;

            foreach (GridViewRow row in gvTeam.Rows)
            {
                if (row.RowType != DataControlRowType.DataRow) continue;
                if (row.Cells.Count < 7) continue;   // skips the "No auditor team found" empty row

                // Cells: 0 = #, 1 = Employee Name, 2 = Role, 3 = ContactNumber, 4 = Mobile, 5 = Email, 6 = Team Lead
                string name = System.Net.WebUtility.HtmlDecode(row.Cells[1].Text ?? "").Trim();
                string contactNo = System.Net.WebUtility.HtmlDecode(row.Cells[3].Text ?? "").Trim();
                string mobile = System.Net.WebUtility.HtmlDecode(row.Cells[4].Text ?? "").Trim();

                if (string.IsNullOrWhiteSpace(name)) continue;

                // Prefer Mobile, fall back to ContactNumber
                string phone = !string.IsNullOrWhiteSpace(mobile) ? mobile : contactNo;

                string line = no + ". " + name;
                if (!string.IsNullOrWhiteSpace(phone))
                    line += "\t" + phone;

                lines.Add(line);
                no++;
            }

            return string.Join(Environment.NewLine, lines);
        }
               
        private static void AppendTextWithTabs(Run run, string text)
        {
            string[] parts = (text ?? "").Split('\t');
            for (int i = 0; i < parts.Length; i++)
            {
                if (i > 0)
                    run.AppendChild(new DocumentFormat.OpenXml.Wordprocessing.TabChar());

                if (parts[i].Length > 0)
                    run.AppendChild(new WordText(parts[i]) { Space = SpaceProcessingModeValues.Preserve });
            }
        }

        private static void EnsureTabStop(Paragraph paragraph, int positionTwips)
        {
            // Clamp to the containing table cell width (if the paragraph is inside one)
            var cell = paragraph.Ancestors<DocumentFormat.OpenXml.Wordprocessing.TableCell>().FirstOrDefault();
            var cw = cell?.TableCellProperties?.TableCellWidth;
            int cellWidth;
            if (cw != null && cw.Type != null && cw.Type.Value == TableWidthUnitValues.Dxa
                && int.TryParse(cw.Width, out cellWidth) && cellWidth > 0)
            {
                int maxPos = cellWidth - 400;           // leave room for cell margins and the phone text
                if (positionTwips > maxPos) positionTwips = maxPos;
            }

            var pPr = paragraph.ParagraphProperties;
            if (pPr == null)
            {
                pPr = new ParagraphProperties();
                paragraph.PrependChild(pPr);
            }

            pPr.RemoveAllChildren<DocumentFormat.OpenXml.Wordprocessing.Tabs>();

            var tabs = new DocumentFormat.OpenXml.Wordprocessing.Tabs(
                new DocumentFormat.OpenXml.Wordprocessing.TabStop
                {
                    Val = DocumentFormat.OpenXml.Wordprocessing.TabStopValues.Left,
                    Position = positionTwips
                });

            // Tabs must come before spacing / indent / justification etc.
            OpenXmlElement anchor = pPr.ChildElements.FirstOrDefault(c =>
                c is SpacingBetweenLines || c is Indentation || c is ContextualSpacing ||
                c is Justification || c is ParagraphMarkRunProperties || c is SectionProperties ||
                c is TextAlignment || c is OutlineLevel);

            if (anchor != null) pPr.InsertBefore(tabs, anchor);
            else pPr.AppendChild(tabs);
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

            foreach (var run in runs)
            {
                var textEl = run.Descendants<WordText>().FirstOrDefault();
                if (textEl != null) textEl.Text = "";
            }

            firstRun.RemoveAllChildren<WordText>();

            if (!string.IsNullOrEmpty(beforeText))
                firstRun.AppendChild(new WordText(beforeText) { Space = SpaceProcessingModeValues.Preserve });

            if (!string.IsNullOrEmpty(replaceText))
            {
                Run newRun = new Run(BuildRunProps(firstRun));
                AppendTextWithTabs(newRun, replaceText);
                firstRun.InsertAfterSelf(newRun);
                firstRun = newRun;

                if (replaceText.Contains("\t"))
                    EnsureTabStop(paragraph, ContactTabPosition);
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

            foreach (var run in runs)
            {
                var textEl = run.Descendants<WordText>().FirstOrDefault();
                if (textEl != null) textEl.Text = "";
            }

            firstRun.RemoveAllChildren<WordText>();

            if (!string.IsNullOrEmpty(beforeText))
                firstRun.AppendChild(new WordText(beforeText) { Space = SpaceProcessingModeValues.Preserve });

            bool hasTab = lines.Any(l => l != null && l.Contains("\t"));

            for (int i = 0; i < lines.Length; i++)
            {
                Run r = new Run(BuildRunProps(firstRun));
                AppendTextWithTabs(r, lines[i]);

                if (i < lines.Length - 1)
                    r.AppendChild(new DocumentFormat.OpenXml.Wordprocessing.Break());

                firstRun.InsertAfterSelf(r);
                firstRun = r;
            }

            if (hasTab)
                EnsureTabStop(paragraph, ContactTabPosition);

            if (!string.IsNullOrEmpty(afterText))
            {
                Run afterRun = new Run(BuildRunProps(firstRun));
                afterRun.AppendChild(new WordText(afterText) { Space = SpaceProcessingModeValues.Preserve });
                firstRun.InsertAfterSelf(afterRun);
            }
        }
        
        private byte[] ProcessSpkDocument(byte[] templateBytes)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                stream.Write(templateBytes, 0, templateBytes.Length);

                using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(stream, true))
                {
                    var mainPart = wordDoc.MainDocumentPart;
                    var body = mainPart.Document.Body;

                    DateTime letterDate;
                    if (!DateTime.TryParse(txtLetterDate.Text, out letterDate)) letterDate = DateTime.Today;

                    string auditDateLine = BuildAuditDateLine();
                    string contactPersonList = BuildContactPersonList();

                    var replacements = new Dictionary<string, string>
                    {
                        { "{LetterNo}",              txtLetterNo.Text.Trim() },
                        { "{LetterDate}",            letterDate.ToString("dd MMMM yyyy") },
                        { "{Attachment}",            txtAttachment.Text.Trim() },
                        { "{Subject}",               ddlSubject.SelectedValue },
                        { "{Company}",               txtCompany.Text.Trim() },
                        { "{CompanyAddress}",        txtCompanyAddress.Text.Trim() },
                        { "{Factory}",               txtFactory.Text.Trim() },
                        { "{FactoryAddress}",        txtFactoryAddress.Text.Trim() },
                        { "{ProductName}",           txtProduct.Text.Trim() },
                        { "{ProductStandard}",       txtProductStandard.Text.Trim() },
                        { "{RelatedRegulations}",    txtRelatedRegulations.Text.Trim() },
                        { "{BrandName}",             txtBrand.Text.Trim() },
                        { "{AuditDate}",             auditDateLine },
                        { "{PICContact}",            txtPicContact.Text.Trim() },
                        { "{SamplingAddress}",       txtSamplingAddress.Text.Trim() },
                        { "{LeadTechSampling}",      txtLeadTechSampling.Text.Trim() },
                        { "{AuditorSystem}",         txtAuditorSystem.Text.Trim() },
                        { "{Observer}",              txtObserver.Text.Trim() },
                        { "{WitnessESDM}",           txtWitnessESDM.Text.Trim() },
                        { "{AuditorTeam}",           txtLeadTechSampling.Text.Trim() },
                        { "{ContactPersonList}",     contactPersonList },
                        { "{DocNo}",                 DocNo },
                        { "{EffectiveDate}",         EffectiveDate },
                        { "{Revision}",              Revision },
                        { "{PageInfo}",              "1 of 1" }
                    };

                    foreach (var kvp in replacements)
                        FindAndReplace(body, kvp.Key, kvp.Value);

                    // Header / footer parts
                    foreach (var hp in mainPart.HeaderParts)
                        foreach (var kvp in replacements)
                            FindAndReplace(hp.Header, kvp.Key, kvp.Value);

                    foreach (var fp in mainPart.FooterParts)
                        foreach (var kvp in replacements)
                            FindAndReplace(fp.Footer, kvp.Key, kvp.Value);

                    mainPart.Document.Save();
                }
                return stream.ToArray();
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(ddlApplicationNumber.SelectedValue, out int appId) || appId <= 0)
            {
                ShowAlert("Please select a valid Application Number.");
                return;
            }

            string baseFileName = "LSPRO_SPK_" + appId;
            string pdfPath = Path.Combine(Server.MapPath("~/GeneratedLetters/"), baseFileName + ".pdf");

            if (!File.Exists(pdfPath))
            {
                ShowAlert("SPK is not generated yet. Please click 'Generate SPK' first.");
                return;
            }

            string timestamp = DateTime.Now.Ticks.ToString();
            string script = $"<script>window.open('/GeneratedLetters/{baseFileName}.pdf?t={timestamp}', '_blank');</script>";
            ClientScript.RegisterStartupScript(this.GetType(), "OpenPDF", script);
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.Url.AbsolutePath);
        }

        private string BuildAuditDateLine()
        {
            DateTime s, en;
            bool hasS = DateTime.TryParse(txtAuditStartDate.Text, out s);
            bool hasE = DateTime.TryParse(txtAuditEndDate.Text, out en);

            if (!hasS) return "";
            string line = s.ToString("dd MMMM yyyy");
            if (hasE && en.Date != s.Date)
                line += " - " + en.ToString("dd MMMM yyyy");
            return line;
        }

        private static string BuildDefaultLetterNo()
        {
            string[] roman = { "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X", "XI", "XII" };
            return ".../SPK-Audit/LSP-QI/" + roman[DateTime.Today.Month - 1] + "/" + DateTime.Today.Year;
        }

        private void SetSubject(string auditType)
        {
            if (string.IsNullOrWhiteSpace(auditType)) return;
            var item = ddlSubject.Items.FindByValue(auditType.Trim());
            if (item == null)
                item = ddlSubject.Items.Cast<ListItem>()
                    .FirstOrDefault(i => !string.IsNullOrEmpty(i.Value) &&
                        auditType.IndexOf(i.Value, StringComparison.OrdinalIgnoreCase) >= 0);
            if (item != null)
            {
                ddlSubject.ClearSelection();
                item.Selected = true;
            }
        }

        private static void SetIfNotEmpty(TextBox tb, string value)
        {
            if (!string.IsNullOrWhiteSpace(value)) tb.Text = value;
        }
               
        private static string SplitFirstLine(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";
            var parts = s.Split(new[] { "\r\n", "\n" }, 2, StringSplitOptions.None);
            return parts[0].Trim();
        }

        private static string SplitRest(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";
            var parts = s.Split(new[] { "\r\n", "\n" }, 2, StringSplitOptions.None);
            return parts.Length > 1 ? parts[1].Trim() : "";
        }

        private void ClearFields()
        {
            txtCompany.Text = "";
            txtCompanyAddress.Text = "";
            txtFactory.Text = "";
            txtFactoryAddress.Text = "";
            txtProduct.Text = "";
            txtProductStandard.Text = "";
            txtRelatedRegulations.Text = "";
            txtBrand.Text = "";
            txtAuditStartDate.Text = "";
            txtAuditEndDate.Text = "";
            txtPicContact.Text = "";
            txtSamplingAddress.Text = "";
            txtLeadTechSampling.Text = "";
            txtAuditorSystem.Text = "";
            txtObserver.Text = "";
            txtWitnessESDM.Text = "";
            ddlSubject.ClearSelection();
            gvTeam.DataSource = null;
            gvTeam.DataBind();
        }

        private void ShowMessage(string msg, bool success)
        {
            lblMessage.ForeColor = success ? System.Drawing.Color.Green : System.Drawing.Color.Red;
            lblMessage.Text = msg;
        }

        private void ShowAlert(string msg)
        {
            var safe = (msg ?? "").Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ");
            Page.ClientScript.RegisterStartupScript(GetType(), "ShowAlert_" + Guid.NewGuid().ToString("N"),
                $"<script>alert('{safe}');</script>", addScriptTags: false);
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

                if (lines.Length <= 1)
                    ReplaceInParagraph(para, findText, replaceText);
                else
                    ReplaceWithMultipleLines(para, findText, lines);
            }
        }

        private static RunProperties BuildRunProps(Run source)
        {
            RunProperties rProps = source?.RunProperties != null
                ? (RunProperties)source.RunProperties.CloneNode(true)
                : new RunProperties();

            // Remove existing font/size to avoid duplicate elements, then apply strictly
            rProps.RemoveAllChildren<RunFonts>();
            rProps.RemoveAllChildren<FontSize>();
            rProps.PrependChild(new RunFonts { Ascii = ReportFont, HighAnsi = ReportFont, EastAsia = ReportFont });
            rProps.AppendChild(new FontSize { Val = ReportFontSize });
            return rProps;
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
            catch (Exception ex)
            {
                throw new Exception("Syncfusion PDF conversion error: " + ex.Message, ex);
            }
        }



    }
}
