using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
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
    public partial class LSPRO_SamplingReport : System.Web.UI.Page
    {
        private LSPro_ApplicationBLL _bal = new LSPro_ApplicationBLL();

        private const string ReportFont = "Calibri";
        private const string ReportFontSize = "22"; // 11pt

        // Footer values (TSQ-LSP-QAF-034)
        private const string DocNo = "TSQ-LSP-QAF-034";
        private const string EffectiveDate = "4/10/2023";
        private const string Revision = "03";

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
                SetDefaultDateFields();

                // Auto-select application from query string
                string qsAppId = Request.QueryString["ApplicationId"];
                if (!string.IsNullOrWhiteSpace(qsAppId) && int.TryParse(qsAppId, out int appId) && appId > 0)
                {
                    var item = ddlApplicationNumber.Items.FindByValue(appId.ToString());
                    if (item != null)
                    {
                        ddlApplicationNumber.ClearSelection();
                        item.Selected = true;
                        LoadApplicationData(appId);
                    }
                }
            }
        }

        private void SetDefaultDateFields()
        {
            DateTime today = DateTime.Today;
            txtDate.Text = today.ToString("yyyy-MM-dd");
            txtYear.Text = today.Year.ToString();
            ddlDay.ClearSelection();
            ddlMonth.ClearSelection();

            var dayItem = ddlDay.Items.FindByValue(today.DayOfWeek.ToString());
            if (dayItem != null) dayItem.Selected = true;

            var monthItem = ddlMonth.Items.FindByValue(today.ToString("MMMM"));
            if (monthItem != null) monthItem.Selected = true;
        }

        private void BindApplicationDropdown()
        {
            try
            {
                var items1 = _bal.GetAuditApplicationNumberForDropdown() ?? new List<AuditPlanMaster>();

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
                SetDefaultDateFields();

                if (!int.TryParse(ddlApplicationNumber.SelectedValue, out int appId) || appId <= 0)
                    return;

                LoadApplicationData(appId);
            }
            catch (System.Threading.ThreadAbortException) { }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ddlApplicationNumber_SelectedIndexChanged: {ex}");
                ShowAlert("Error occurred. Please contact support.");
            }
        }

        private void LoadApplicationData(int appId)
        {
            // ---------------------------------------------------------
            // 1. Load from Application (base data)
            // ---------------------------------------------------------
            
            var app = _bal.GetApplicationById(appId);
            if (app != null)
            {
                txtCompanyName.Text = app.AppCompanyName ?? "";
                txtCompanyAddress.Text = app.AppAddress ?? "";
                txtFactoryAddress.Text = app.FactAddress ?? "";
                txtProductTypes.Text = app.ProductName ?? "";
                txtProductBrands.Text = app.Brand ?? "";
                txtCommodityStandardNumber.Text = app.SNINumber ?? "";

                txtNameOfSamplingLocation.Text = app.FactCompanyName ?? "";
                txtAddressOfSamplingLocation.Text = app.FactAddress ?? "";
            }

            // ---------------------------------------------------------
            // 2. Load from Audit Plan (overrides application values)
            // ---------------------------------------------------------
            int planId = _bal.GetAuditPlanMasterIdByApplication(appId);
            if (planId > 0)
            {
                var plan = _bal.GetAuditPlanMasterById(planId);
                if (plan != null)
                {
                    SetIfNotEmpty(txtReportNumber, plan.AuditPlanNumber);
                    SetIfNotEmpty(txtStandardTitle, plan.ReferenceStandard);

                    var team = _bal.GetAuditorTeam(planId) ?? new List<AuditorTeamMember>();
                    var samplingOfficer = team
                        .FirstOrDefault(m => m.RoleName != null &&
                            m.RoleName.IndexOf("sampl", StringComparison.OrdinalIgnoreCase) >= 0);

                    if (samplingOfficer != null && !string.IsNullOrWhiteSpace(samplingOfficer.AuditorTeamEmaployeeName))
                    {
                        txtSamplingOfficer.Text = samplingOfficer.AuditorTeamEmaployeeName.Trim();
                    }
                    else
                    {
                        var lead = team.FirstOrDefault(m => m.IsLeadAuditor);
                        if (lead != null)
                            txtSamplingOfficer.Text = lead.AuditorTeamEmaployeeName ?? "";
                    }
                }
            }

            // ---------------------------------------------------------
            // 3. Load previously saved Sampling Report (highest priority)
            //    This MUST run after app + plan so saved values win.
            // ---------------------------------------------------------
            var saved = _bal.GetSamplingReportByApplication(appId);
            if (saved != null)
            {
                SetIfNotEmpty(txtReportNumber, saved.ReportNumber);

                if (!string.IsNullOrWhiteSpace(saved.Day))
                {
                    ddlDay.ClearSelection();
                    var di = ddlDay.Items.FindByValue(saved.Day);
                    if (di != null) di.Selected = true;
                }

                if (saved.Date.HasValue)
                    txtDate.Text = saved.Date.Value.ToString("yyyy-MM-dd");

                if (!string.IsNullOrWhiteSpace(saved.Month))
                {
                    ddlMonth.ClearSelection();
                    var mi = ddlMonth.Items.FindByValue(saved.Month);
                    if (mi != null) mi.Selected = true;
                }

                SetIfNotEmpty(txtYear, saved.Year);
                SetIfNotEmpty(txtCertificationBody, saved.CertificationBody);
                SetIfNotEmpty(txtCommodityStandardNumber, saved.CommodityStandardNumber);
                SetIfNotEmpty(txtStandardTitle, saved.StandardTitle);
                SetIfNotEmpty(txtProductTypes, saved.ProductTypes);
                SetIfNotEmpty(txtProductBrands, saved.ProductBrands);
                SetIfNotEmpty(txtCompanyName, saved.CompanyName);
                SetIfNotEmpty(txtCompanyAddress, saved.CompanyAddress);
                SetIfNotEmpty(txtFactoryAddress, saved.FactoryAddress);
                SetIfNotEmpty(txtLabelOrCodeNumber, saved.LabelOrCodeNumber);
                SetIfNotEmpty(txtAmount, saved.Amount);
                SetIfNotEmpty(txtRepresentingTheQuantity, saved.RepresentingTheQuantity);
                SetIfNotEmpty(txtProductionDateOrCodeOrSerialNumber, saved.ProductionDateOrCodeOrSerialNumber);
                SetIfNotEmpty(txtSamplingMethod, saved.SamplingMethod);
                SetIfNotEmpty(txtNameOfSamplingLocation, saved.NameOfSamplingLocation);
                SetIfNotEmpty(txtAddressOfSamplingLocation, saved.AddressOfSamplingLocation);
                SetIfNotEmpty(txtWitness1, saved.Witness1);
                SetIfNotEmpty(txtWitness2, saved.Witness2);
                SetIfNotEmpty(txtSamplingOfficer, saved.SamplingOfficer);
            }

            // ---------------------------------------------------------
            // 4. Last-resort defaults for fields still empty
            // ---------------------------------------------------------
            if (string.IsNullOrWhiteSpace(txtReportNumber.Text))
                txtReportNumber.Text = BuildDefaultReportNumber();

            if (string.IsNullOrWhiteSpace(txtCertificationBody.Text))
                txtCertificationBody.Text = "PT. Qualis Indonesia Certification Body";
        }

        private static string BuildDefaultReportNumber()
        {
            string[] roman = { "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X", "XI", "XII" };
            return ".../SR/LSP-QI/" + roman[DateTime.Today.Month - 1] + "/" + DateTime.Today.Year;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                if (!int.TryParse(ddlApplicationNumber.SelectedValue, out int appId) || appId <= 0)
                {
                    ShowAlert("Please select a valid Application Number.");
                    return;
                }

                // AuditPlanNumber — pull from the loaded audit plan (same value used in txtReportNumber)
                string auditPlanNumber = null;
                int planId = _bal.GetAuditPlanMasterIdByApplication(appId);
                if (planId > 0)
                {
                    var plan = _bal.GetAuditPlanMasterById(planId);
                    if (plan != null) auditPlanNumber = plan.AuditPlanNumber;
                }
                if (string.IsNullOrWhiteSpace(auditPlanNumber))
                    auditPlanNumber = txtReportNumber.Text.Trim();

                var model = new SamplingReportModel
                {
                    ApplicationId = appId,
                    AuditPlanNumber = auditPlanNumber,            // <-- saved
                    ReportNumber = txtReportNumber.Text.Trim(),
                    Day = ddlDay.SelectedValue,
                    Date = DateTime.TryParse(txtDate.Text, out var d) ? d : (DateTime?)null,
                    Month = ddlMonth.SelectedValue,
                    Year = txtYear.Text.Trim(),
                    CertificationBody = txtCertificationBody.Text.Trim(),
                    CommodityStandardNumber = txtCommodityStandardNumber.Text.Trim(),
                    StandardTitle = txtStandardTitle.Text.Trim(),
                    ProductTypes = txtProductTypes.Text.Trim(),
                    ProductBrands = txtProductBrands.Text.Trim(),
                    CompanyName = txtCompanyName.Text.Trim(),
                    CompanyAddress = txtCompanyAddress.Text.Trim(),
                    FactoryAddress = txtFactoryAddress.Text.Trim(),
                    LabelOrCodeNumber = txtLabelOrCodeNumber.Text.Trim(),
                    Amount = txtAmount.Text.Trim(),
                    RepresentingTheQuantity = txtRepresentingTheQuantity.Text.Trim(),
                    ProductionDateOrCodeOrSerialNumber = txtProductionDateOrCodeOrSerialNumber.Text.Trim(),
                    SamplingMethod = txtSamplingMethod.Text.Trim(),
                    NameOfSamplingLocation = txtNameOfSamplingLocation.Text.Trim(),
                    AddressOfSamplingLocation = txtAddressOfSamplingLocation.Text.Trim(),
                    Witness1 = txtWitness1.Text.Trim(),
                    Witness2 = txtWitness2.Text.Trim(),
                    SamplingOfficer = txtSamplingOfficer.Text.Trim(),
                    UpdatedBy = Convert.ToInt32(Session["EmployeeIdGet"]),
                    UpdatedDate = DateTime.Now
                };

                int id = _bal.SaveSamplingReport(model);
                if(id > 0)
                {
                    btnGenerate_Click(sender, e);
                }

                ShowMessage(id > 0 ? "Sampling report saved successfully (ID: " + id + ")." : "Save failed.", id > 0);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                ShowAlert("Error saving sampling report: " + ex.Message);
            }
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

                string templatePath = Server.MapPath("~/InputFiles/LSPRO_SamplingReport_Template.docx");
                string outputFolder = Server.MapPath("~/GeneratedLetters/");

                if (!File.Exists(templatePath))
                {
                    ShowAlert("Template not found at: " + templatePath);
                    return;
                }
                if (!Directory.Exists(outputFolder))
                    Directory.CreateDirectory(outputFolder);

                string baseFileName = "LSPRO_SamplingReport_" + appId;
                string docxPath = Path.Combine(outputFolder, baseFileName + ".docx");
                string pdfPath = Path.Combine(outputFolder, baseFileName + ".pdf");

                byte[] templateBytes = File.ReadAllBytes(templatePath);
                byte[] processedBytes = ProcessSamplingReportDocument(templateBytes);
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
                ShowAlert("Error generating sampling report: " + ex.Message);
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(ddlApplicationNumber.SelectedValue, out int appId) || appId <= 0)
            {
                ShowAlert("Please select a valid Application Number.");
                return;
            }

            string baseFileName = "LSPRO_SamplingReport_" + appId;
            string pdfPath = Path.Combine(Server.MapPath("~/GeneratedLetters/"), baseFileName + ".pdf");

            if (!File.Exists(pdfPath))
            {
                ShowAlert("Report is not generated yet. Please click 'Generate Report' first.");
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

        private byte[] ProcessSamplingReportDocument(byte[] templateBytes)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                stream.Write(templateBytes, 0, templateBytes.Length);

                using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(stream, true))
                {
                    var mainPart = wordDoc.MainDocumentPart;
                    var body = mainPart.Document.Body;

                    DateTime reportDate;
                    if (!DateTime.TryParse(txtDate.Text, out reportDate)) reportDate = DateTime.Today;

                    var replacements = new Dictionary<string, string>
                    {
                        { "{AuditPlanNumber}",           txtReportNumber.Text.Trim() },
                        { "{Day}",                       ddlDay.SelectedValue },
                        { "{Date}",                      reportDate.ToString("dd") },
                        { "{Month}",                     ddlMonth.SelectedValue },
                        { "{Year}",                      txtYear.Text.Trim() },
                        { "{CertificationBody}",         txtCertificationBody.Text.Trim() },
                        { "{CommodityStandardNumber}",   txtCommodityStandardNumber.Text.Trim() },
                        { "{StandardTitle}",             txtStandardTitle.Text.Trim() },
                        { "{ProductTyp}",                txtProductTypes.Text.Trim() },
                        { "{ProductBrand}",              txtProductBrands.Text.Trim() },
                        { "{CompanyName}",               txtCompanyName.Text.Trim() },
                        { "{CompanyAddress}",            txtCompanyAddress.Text.Trim() },
                        { "{FactoryAddress}",            txtFactoryAddress.Text.Trim() },
                        { "{LabelOrCodeNumber}",         txtLabelOrCodeNumber.Text.Trim() },
                        { "{Amount}",                    txtAmount.Text.Trim() },
                        { "{RepresentingTheQuantity}",   txtRepresentingTheQuantity.Text.Trim() },
                        { "{ProductionDateOrCodeOrSerialNumber}", txtProductionDateOrCodeOrSerialNumber.Text.Trim() },
                        { "{SamplingMethod}",            txtSamplingMethod.Text.Trim() },
                        { "{NameOfSamplingLocation}",    txtNameOfSamplingLocation.Text.Trim() },
                        { "{AddressOfSamplingLocation}", txtAddressOfSamplingLocation.Text.Trim() },
                        { "{Witness1}",                  txtWitness1.Text.Trim() },
                        { "{Witness2}",                  txtWitness2.Text.Trim() },
                        { "{SamplingOfficer}",           txtSamplingOfficer.Text.Trim() },
                        { "{DocNo}",                     DocNo },
                        { "{EffectiveDate}",             EffectiveDate },
                        { "{Revision}",                  Revision },
                        { "{PageInfo}",                  "1 of 1" }
                    };

                    foreach (var kvp in replacements)
                        FindAndReplace(body, kvp.Key, kvp.Value);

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

        // ---------------- Open XML helpers ----------------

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

            for (int i = 0; i < lines.Length; i++)
            {
                Run r = new Run(BuildRunProps(firstRun));
                AppendTextWithTabs(r, lines[i]);

                if (i < lines.Length - 1)
                    r.AppendChild(new DocumentFormat.OpenXml.Wordprocessing.Break());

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
            RunProperties rProps = source?.RunProperties != null
                ? (RunProperties)source.RunProperties.CloneNode(true)
                : new RunProperties();

            rProps.RemoveAllChildren<RunFonts>();
            rProps.RemoveAllChildren<FontSize>();
            rProps.PrependChild(new RunFonts { Ascii = ReportFont, HighAnsi = ReportFont, EastAsia = ReportFont });
            rProps.AppendChild(new FontSize { Val = ReportFontSize });
            return rProps;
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

        // ---------------- Utilities ----------------

        private static void SetIfNotEmpty(TextBox tb, string value)
        {
            if (!string.IsNullOrWhiteSpace(value)) tb.Text = value;
        }

        private void ClearFields()
        {
            txtReportNumber.Text = "";
            txtCommodityStandardNumber.Text = "";
            txtStandardTitle.Text = "";
            txtProductTypes.Text = "";
            txtProductBrands.Text = "";
            txtCompanyName.Text = "";
            txtCompanyAddress.Text = "";
            txtFactoryAddress.Text = "";
            txtLabelOrCodeNumber.Text = "";
            txtAmount.Text = "";
            txtRepresentingTheQuantity.Text = "";
            txtProductionDateOrCodeOrSerialNumber.Text = "";
            txtSamplingMethod.Text = "";
            txtNameOfSamplingLocation.Text = "";
            txtAddressOfSamplingLocation.Text = "";
            txtWitness1.Text = "";
            txtWitness2.Text = "";
            txtSamplingOfficer.Text = "";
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


    }
}