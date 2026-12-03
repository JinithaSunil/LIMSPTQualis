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
using System.Web;
using System.Web.UI.WebControls;
using FormatType = Syncfusion.DocIO.FormatType;
using ListItem = System.Web.UI.WebControls.ListItem;
using Paragraph = DocumentFormat.OpenXml.Wordprocessing.Paragraph;
using Run = DocumentFormat.OpenXml.Wordprocessing.Run;
using WordDocument = Syncfusion.DocIO.DLS.WordDocument;
using WordText = DocumentFormat.OpenXml.Wordprocessing.Text;

namespace LIMS
{
    public partial class LSPRO_Certificate : System.Web.UI.Page
    {
        private LSPro_ApplicationBLL _bal = new LSPro_ApplicationBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Ngo9BigBOggjGyl/VkV+XU9AclRDX3xKf0x/TGpQb19xflBPallYVBYiSV9jS3hTc0RnWX5cd3FcTmBdV091XA==");

            if (!IsPostBack)
            {
                if (Session["EmployeeIdGet"] == null)
                {
                    Response.Redirect("Login.aspx");
                    return;
                }

                BindApplicationDropdown();

                string qsAppId = Request.QueryString["ApplicationId"];
                if (!string.IsNullOrWhiteSpace(qsAppId) && int.TryParse(qsAppId, out int appId) && appId > 0)
                {
                    var item = ddlApplicationNumber.Items.FindByValue(appId.ToString());
                    if (item != null)
                    {
                        ddlApplicationNumber.ClearSelection();
                        item.Selected = true;
                        LoadData(appId);
                    }
                }
            }
        }

        private void BindApplicationDropdown()
        {
            var list = (_bal.GetAuditApplicationNumberForDropdown() ?? new List<AuditPlanMaster>())
                .GroupBy(x => x.ApplicationId)
                .Select(g => g.First())
                .OrderBy(x => x.ApplicationNumber)
                .ToList();

            ddlApplicationNumber.DataSource = list;
            ddlApplicationNumber.DataTextField = "ApplicationNumber";
            ddlApplicationNumber.DataValueField = "ApplicationId";
            ddlApplicationNumber.DataBind();
            ddlApplicationNumber.Items.Insert(0, new ListItem("-- Select --", "0"));
        }

        protected void ddlApplicationNumber_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClearFields();
            if (int.TryParse(ddlApplicationNumber.SelectedValue, out int appId) && appId > 0)
            {
                LoadData(appId);
            }
        }

        private void LoadData(int appId)
        {
            // 1. Load Base App Data
            var app = _bal.GetApplicationById(appId);
            if (app != null)
            {
                txtCompanyOrClientName.Text = app.AppCompanyName ?? "";
                txtOfficeAddress.Text = app.AppAddress ?? "";
                txtFactoryAddress.Text = app.FactAddress ?? "";
                txtProductName.Text = app.ProductName ?? "";
                txtProductBrand.Text = app.Brand ?? "";
                txtStandardName.Text = app.SNINumber ?? "";
            }

            // 2. Load Saved Certificate Data (if exists)
            var saved = _bal.GetCertificateByApplication(appId);
            if (saved != null)
            {
                txtCertificateNumber.Text = saved.CertificateNumber;
                if (saved.DateOfIssuance.HasValue) txtDateOfIssuance.Text = saved.DateOfIssuance.Value.ToString("yyyy-MM-dd");
                if (saved.DateOfExpiry.HasValue) txtDateOfExpiry.Text = saved.DateOfExpiry.Value.ToString("yyyy-MM-dd");
                txtCompanyOrClientName.Text = saved.CompanyOrClientName;
                txtOfficeAddress.Text = saved.OfficeAddress;
                txtFactoryAddress.Text = saved.FactoryAddress;
                txtDirector.Text = saved.Director;
                txtProductName.Text = saved.ProductName;
                txtProductBrand.Text = saved.ProductBrand;
                txtAggrementOrMOUNO.Text = saved.AggrementOrMOUNO;
                txtMinisterOfIndustryNumber.Text = saved.MinisterOfIndustryNumber;
                txtProductCable.Text = saved.ProductCable;
                txtStandardName.Text = saved.StandardName;
                txtProductDescription.Text = saved.ProductDescription;
                txtElectronicallySignedBy.Text = saved.ElectronicallySignedBy;
                txtElectronicallyPersonsRole.Text = saved.ElectronicallyPersonsRole;
                txtDigitallySignedBy.Text = saved.DigitallySignedBy;
                txtDigitallyPersonsRole.Text = saved.DigitallyPersonsRole;

                txtCPGTableNo.Text = saved.CPGTableNo;
                txtProductStandard.Text = saved.ProductStandard;
                txtCableTypeRatedVoltage.Text = saved.CableTypeRatedVoltage;
                txtSizeNumberCores.Text = saved.SizeNumberCores;
                txtTestResultReportNo.Text = saved.TestResultReportNo;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                int appId = Convert.ToInt32(ddlApplicationNumber.SelectedValue);
                var model = new LSPRO_CertificateModel
                {
                    ApplicationId = appId,
                    CertificateNumber = txtCertificateNumber.Text.Trim(),
                    DateOfIssuance = DateTime.TryParse(txtDateOfIssuance.Text, out var doi) ? doi : (DateTime?)null,
                    DateOfExpiry = DateTime.TryParse(txtDateOfExpiry.Text, out var doe) ? doe : (DateTime?)null,
                    CompanyOrClientName = txtCompanyOrClientName.Text.Trim(),
                    OfficeAddress = txtOfficeAddress.Text.Trim(),
                    FactoryAddress = txtFactoryAddress.Text.Trim(),
                    Director = txtDirector.Text.Trim(),
                    ProductName = txtProductName.Text.Trim(),
                    ProductBrand = txtProductBrand.Text.Trim(),
                    AggrementOrMOUNO = txtAggrementOrMOUNO.Text.Trim(),
                    MinisterOfIndustryNumber = txtMinisterOfIndustryNumber.Text.Trim(),
                    ProductCable = txtProductCable.Text.Trim(),
                    StandardName = txtStandardName.Text.Trim(),
                    ProductDescription = txtProductDescription.Text.Trim(),
                    ElectronicallySignedBy = txtElectronicallySignedBy.Text.Trim(),
                    ElectronicallyPersonsRole = txtElectronicallyPersonsRole.Text.Trim(),
                    DigitallySignedBy = txtDigitallySignedBy.Text.Trim(),
                    DigitallyPersonsRole = txtDigitallyPersonsRole.Text.Trim(),
                    CPGTableNo = txtCPGTableNo.Text.Trim(),
                    ProductStandard = txtProductStandard.Text.Trim(),
                    CableTypeRatedVoltage = txtCableTypeRatedVoltage.Text.Trim(),
                    SizeNumberCores = txtSizeNumberCores.Text.Trim(),
                    TestResultReportNo = txtTestResultReportNo.Text.Trim(),
                    UpdatedBy = Convert.ToInt32(Session["EmployeeIdGet"]),
                    UpdatedDate = DateTime.Now
                };

                int id = _bal.SaveCertificate(model);
                if (id > 0) {
                    btnGenerate_Click(sender, e);
                }
                ShowMessage("Data saved successfully.", true);
            }
            catch (Exception ex)
            {
                ShowAlert("Error saving: " + ex.Message);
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

                string templatePath = Server.MapPath("~/InputFiles/LSPRO_Certificate_Template.docx");
                string outputFolder = Server.MapPath("~/GeneratedLetters/");

                if (!File.Exists(templatePath))
                {
                    ShowAlert("Template not found at: " + templatePath);
                    return;
                }
                if (!Directory.Exists(outputFolder))
                    Directory.CreateDirectory(outputFolder);

                string baseFileName = "LSPRO_Certificate_" + appId;
                string docxPath = Path.Combine(outputFolder, baseFileName + ".docx");
                string pdfPath = Path.Combine(outputFolder, baseFileName + ".pdf");

                byte[] templateBytes = File.ReadAllBytes(templatePath);
                byte[] processedBytes = ProcessCertificateDocument(templateBytes);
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
                ShowAlert("Error generating certificate: " + ex.Message);
            }
        }

        protected void btnUploadAndConvert_Click(object sender, EventArgs e)
        {
            try
            {
                if (!fuWordDoc.HasFile)
                {
                    ShowAlert("Please select a Word file to upload.");
                    return;
                }

                string ext = Path.GetExtension(fuWordDoc.FileName).ToLower();
                if (ext != ".docx" && ext != ".doc")
                {
                    ShowAlert("Only Word files (.docx, .doc) are allowed.");
                    return;
                }

                int appId = Convert.ToInt32(ddlApplicationNumber.SelectedValue);
                string outputFolder = Server.MapPath("~/GeneratedLetters/");
                string baseFileName = "LSPRO_Certificate_" + appId;

                // Read uploaded file into memory
                byte[] uploadedBytes;
                using (var br = new BinaryReader(fuWordDoc.PostedFile.InputStream))
                {
                    uploadedBytes = br.ReadBytes(fuWordDoc.PostedFile.ContentLength);
                }

                // Convert directly to PDF
                byte[] pdfBytes = ConvertDocxToPdf_Syncfusion(uploadedBytes);

                // Save the uploaded Word (overwriting) and the new PDF
                string newDocxPath = Path.Combine(outputFolder, baseFileName + "_Uploaded.docx");
                string newPdfPath = Path.Combine(outputFolder, baseFileName + ".pdf");

                File.WriteAllBytes(newDocxPath, uploadedBytes);
                File.WriteAllBytes(newPdfPath, pdfBytes);

                // Open PDF in new tab
                string timestamp = DateTime.Now.Ticks.ToString();
                string script = $"<script>window.open('/GeneratedLetters/{baseFileName}.pdf?t={timestamp}', '_blank');</script>";
                ClientScript.RegisterStartupScript(this.GetType(), "OpenPDF", script);

                ShowMessage("File uploaded and converted to PDF successfully.", true);
            }
            catch (Exception ex)
            {
                ShowAlert("Upload error: " + ex.Message);
            }
        }
                
        private byte[] ProcessCertificateDocument(byte[] templateBytes)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                stream.Write(templateBytes, 0, templateBytes.Length);

                using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(stream, true))
                {
                    var mainPart = wordDoc.MainDocumentPart;
                    var body = mainPart.Document.Body;

                    DateTime doi = DateTime.TryParse(txtDateOfIssuance.Text, out var d1) ? d1 : DateTime.Today;
                    DateTime doe = DateTime.TryParse(txtDateOfExpiry.Text, out var d2) ? d2 : DateTime.Today;

                    var replacements = new Dictionary<string, string>
                    {
                        { "{CertificateNumber}", txtCertificateNumber.Text.Trim() },
                        { "{DateOfIssuance}", doi.ToString("dd MMMM yyyy") },
                        { "{DateOfExpiry}", doe.ToString("dd MMMM yyyy") },
                        { "{CompanyOrClientName}", txtCompanyOrClientName.Text.Trim() },
                        { "{OfficeAddress}", txtOfficeAddress.Text.Trim() },
                        { "{FactoryAddress}", txtFactoryAddress.Text.Trim() },
                        { "{Director}", txtDirector.Text.Trim() },
                        { "{ProductName}", txtProductName.Text.Trim() },
                        { "{ProductBrand}", txtProductBrand.Text.Trim() },
                        { "{AggrementOrMOUNO}", txtAggrementOrMOUNO.Text.Trim() },
                        { "{MinisterOfIndustryNumber}", txtMinisterOfIndustryNumber.Text.Trim() },
                        { "{ProductCable}", txtProductCable.Text.Trim() },
                        { "{StandardName}", txtStandardName.Text.Trim() },
                        { "{ProductDescription}", txtProductDescription.Text.Trim() },
                        { "{ElectronicallySignedBy}", txtElectronicallySignedBy.Text.Trim() },
                        { "{ElectronicallyPersonsRole}", txtElectronicallyPersonsRole.Text.Trim() },
                        { "{DigitallySignedBy}", txtDigitallySignedBy.Text.Trim() },
                        { "{DigitallyPersonsRole}", txtDigitallyPersonsRole.Text.Trim() },
                        
                        // Appendix 1
                        { "{CPGTableNo}", txtCPGTableNo.Text.Trim() },
                        { "{ComapnyOrClientName}", txtCompanyOrClientName.Text.Trim() }, // Note typo in template
                        { "{CompanyAddress}", txtOfficeAddress.Text.Trim() },
                        { "{ProductName1}", txtProductName.Text.Trim() },
                        { "{ProductBrand1}", txtProductBrand.Text.Trim() },
                        { "{ProductStandard1}", txtProductStandard.Text.Trim() },
                        { "{CableTypeRatedVoltage}", txtCableTypeRatedVoltage.Text.Trim() },
                        { "{SizeNumberCores}", txtSizeNumberCores.Text.Trim() },
                        { "{TestResultReportNo}", txtTestResultReportNo.Text.Trim() }
                    };

                    foreach (var kvp in replacements)
                        FindAndReplace(body, kvp.Key, kvp.Value);

                    // Header / Footer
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

        private void FindAndReplace(OpenXmlElement root, string findText, string replaceText)
        {
            if (root == null || string.IsNullOrEmpty(findText)) return;

            string[] lines = (replaceText ?? "").Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);

            foreach (var para in root.Descendants<Paragraph>().ToList())
            {
                string text = string.Concat(para.Descendants<WordText>().Select(t => t.Text ?? ""));
                if (!text.Contains(findText)) continue;

                ReplaceInParagraph(para, findText, lines);
            }
        }

        private void ReplaceInParagraph(Paragraph paragraph, string findText, string[] lines)
        {
            var texts = paragraph.Descendants<WordText>().ToList();
            if (texts.Count == 0) return;

            // Original offsets/lengths of each text element inside the paragraph text
            var offsets = new int[texts.Count];
            var lengths = new int[texts.Count];
            int running = 0;
            for (int i = 0; i < texts.Count; i++)
            {
                offsets[i] = running;
                lengths[i] = (texts[i].Text ?? "").Length;
                running += lengths[i];
            }

            string fullText = string.Concat(texts.Select(t => t.Text ?? ""));

            // Find all occurrences
            var matches = new List<int>();
            int pos = 0;
            while ((pos = fullText.IndexOf(findText, pos, StringComparison.Ordinal)) >= 0)
            {
                matches.Add(pos);
                pos += findText.Length;
            }

            // Replace from last to first so earlier offsets stay valid
            for (int k = matches.Count - 1; k >= 0; k--)
                ReplaceOne(texts, offsets, lengths, matches[k], findText.Length, lines);
        }

        private void ReplaceOne(List<WordText> texts, int[] offsets, int[] lengths, int idx, int len, string[] lines)
        {
            int endIdx = idx + len; // exclusive
            int s = -1, e = -1;

            for (int i = 0; i < texts.Count; i++)
            {
                int elemEnd = offsets[i] + lengths[i];
                if (s < 0 && idx < elemEnd) s = i;
                if (endIdx <= elemEnd) { e = i; break; }
            }
            if (s < 0 || e < 0) return;

            int sOff = idx - offsets[s];
            int eOff = endIdx - offsets[e];

            WordText startText = texts[s];
            WordText endText = texts[e];
            Run startRun = startText.Ancestors<Run>().FirstOrDefault();
            if (startRun == null) return;

            string sCurrent = startText.Text ?? "";
            string before = sCurrent.Substring(0, Math.Min(sOff, sCurrent.Length));

            string eCurrent = endText.Text ?? "";
            string after = eCurrent.Length >= eOff ? eCurrent.Substring(eOff) : "";

            // Keep text before the placeholder in the original run (original formatting)
            startText.Text = before;
            startText.Space = SpaceProcessingModeValues.Preserve;

            // Build replacement run(s) with the SAME formatting as the placeholder's run
            Run replacement = new Run();
            if (startRun.RunProperties != null)
                replacement.RunProperties = (RunProperties)startRun.RunProperties.CloneNode(true);

            for (int i = 0; i < lines.Length; i++)
            {
                replacement.AppendChild(new WordText(lines[i]) { Space = SpaceProcessingModeValues.Preserve });
                if (i < lines.Length - 1)
                    replacement.AppendChild(new DocumentFormat.OpenXml.Wordprocessing.Break());
            }
            startRun.InsertAfterSelf(replacement);

            if (s == e)
            {
                // Placeholder was inside a single text element: text after it needs its own run
                if (!string.IsNullOrEmpty(after))
                {
                    Run afterRun = new Run();
                    if (startRun.RunProperties != null)
                        afterRun.RunProperties = (RunProperties)startRun.RunProperties.CloneNode(true);
                    afterRun.AppendChild(new WordText(after) { Space = SpaceProcessingModeValues.Preserve });
                    replacement.InsertAfterSelf(afterRun);
                }
            }
            else
            {
                // Placeholder was split across several runs: clear the middle ones, trim the last
                for (int i = s + 1; i < e; i++)
                    texts[i].Text = "";

                endText.Text = after;
                endText.Space = SpaceProcessingModeValues.Preserve;
            }
        }

        private byte[] ConvertDocxToPdf_Syncfusion(byte[] docxBytes)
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

        // ---------------- Utilities ---------------- // 
        private void ClearFields()
        {
            txtCertificateNumber.Text = "";
            txtDateOfIssuance.Text = "";
            txtDateOfExpiry.Text = "";
            txtCompanyOrClientName.Text = "";
            txtOfficeAddress.Text = "";
            txtFactoryAddress.Text = "";
            txtDirector.Text = "";
            txtProductName.Text = "";
            txtProductBrand.Text = "";
            txtAggrementOrMOUNO.Text = "";
            txtMinisterOfIndustryNumber.Text = "";
            txtProductCable.Text = "";
            txtStandardName.Text = "";
            txtProductDescription.Text = "";
            txtElectronicallySignedBy.Text = "";
            txtElectronicallyPersonsRole.Text = "";
            txtDigitallySignedBy.Text = "";
            txtDigitallyPersonsRole.Text = "";
            txtCPGTableNo.Text = "";
            txtProductStandard.Text = "";
            txtCableTypeRatedVoltage.Text = "";
            txtSizeNumberCores.Text = "";
            txtTestResultReportNo.Text = "";
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.Url.AbsolutePath);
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

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(ddlApplicationNumber.SelectedValue, out int appId) || appId <= 0)
            {
                ShowAlert("Please select a valid Application Number.");
                return;
            }

            string baseFileName = "LSPRO_Certificate_" + appId;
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

        protected void btnWordFileDownload_Click(object sender, EventArgs e)
        {            
            try
            {
                int appId = Convert.ToInt32(ddlApplicationNumber.SelectedValue);
                string outputFolder = Server.MapPath("~/GeneratedLetters/");
                string baseFileName = "LSPRO_Certificate_" + appId;
                string docxPath = Path.Combine(outputFolder, baseFileName + ".docx");

                // Check whether Word file exists
                if (!File.Exists(docxPath))
                {
                    ShowAlert("Word file not found. Please generate the document first.");
                    return;
                }

                // Read generated Word file
                byte[] fileBytes = File.ReadAllBytes(docxPath);

                // Download Word file
                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                Response.AddHeader("Content-Disposition","attachment; filename=\"" + baseFileName + ".docx\"");
                Response.BinaryWrite(fileBytes);
                Response.Flush();

                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                ShowAlert("Error downloading: " + ex.Message);
            }
        }



    }
}