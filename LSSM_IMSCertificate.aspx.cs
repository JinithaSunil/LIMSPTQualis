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
// ADD THESE USING STATEMENTS FOR SYNC FUSION //
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;   // add this using at the top //
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using ZXing;
// Alias to prevent conflicts with Syncfusion/WebControls
using Break = DocumentFormat.OpenXml.Wordprocessing.Break;
using FormatException = ZXing.FormatException;
using ListItem = System.Web.UI.WebControls.ListItem;
using Paragraph = DocumentFormat.OpenXml.Wordprocessing.Paragraph;
using Run = DocumentFormat.OpenXml.Wordprocessing.Run;
using WordText = DocumentFormat.OpenXml.Wordprocessing.Text;

namespace LIMS
{
    public partial class LSSM_S2_IMSCertificate : System.Web.UI.Page
    {
        SqlConnection _sCon = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString);
        string date = DateTime.Today.ToString("dd-MMM-yyyy");
        string time = DateTime.Now.ToString("h:mm:ss tt");
        CM _cm = new CM();
        // unique id for every picture inserted in the docx (Word dislikes duplicate docPr ids) //
        private uint _imgId = 100;

        LSSM_S2_AuditAssignmentBLL _bal = new LSSM_S2_AuditAssignmentBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    string licenseKey = "Ngo9BigBOggjGyl/VkV+XU9AclRDX3xKf0x/TGpQb19xflBPallYVBYiSV9jS3hTc0RnWX5cd3FcTmBdV091XA==";
                    Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(licenseKey);

                    mvWizard.ActiveViewIndex = 0;

                    if (Request.QueryString["id"] != null)
                    {
                        lblApplicationID.Text = Request.QueryString["id"];
                        lblApplicationID.Visible = false;
                        int ApplicationId = Convert.ToInt32(lblApplicationID.Text);
                        // Load existing certificate if one already exists for this application

                        var existingCert = _bal.GetCertificateByApplicationId(ApplicationId);
                        int? employeeDepartmentId = 5014;
                        int? RoleID = 2;

                        List<EmployeeUserDetail_Class> filteredData1 = _bal.GetEmployeeDetailsListShow(employeeDepartmentId, RoleID);
                        if (filteredData1 != null && filteredData1.Count > 0)
                        {
                            ddlManager.DataSource = filteredData1;
                            ddlManager.DataTextField = "EmployeeName";
                            ddlManager.DataValueField = "EmployeeID";
                            ddlManager.DataBind();
                            ddlManager.Items.Insert(0, new ListItem("-- Select --", "0"));
                        }

                        if (existingCert != null)
                        {
                            hfCertificateID.Value = existingCert.CertificateIssuanceID.ToString();
                            txtCertificateNo.Text = existingCert.CertificateNumber;
                            txtIssueDate.Text = existingCert.CertificateIssueDate?.ToString("yyyy-MM-dd");
                            txtValidFrom.Text = existingCert.CertificateValidFrom?.ToString("yyyy-MM-dd");
                            txtValidTo.Text = existingCert.CertificateValidTo?.ToString("yyyy-MM-dd");
                            txtScope.Text = existingCert.ScopeOfActivities;
                            txtSectorCode.Text = existingCert.SectorCode;
                            txtCertificateSince.Text = existingCert.CertificateCertificateSince?.ToString("yyyy-MM-dd");
                            ddlStatus.SelectedValue = existingCert.CertificateStatus;
                            ddlManager.SelectedValue = existingCert.CertificationManager;
                            txtNotes.Text = existingCert.CertificateNotes;
                            txtCompany.Text = existingCert.ComapanyName.ToString();
                            txtOffice.Text = existingCert.OfficeAddress.ToString();
                            txtFactory.Text = existingCert.FactoryAddress.ToString();
                            // After loading selected ApplicationModel
                            BindStandards(existingCert.IntegratedStandards);
                        }
                        else
                        {
                            List<ApplicationModel> filteredData = _bal.LSSM_ApplicationList(ApplicationId);
                            if (filteredData != null && filteredData.Count > 0)
                            {
                                ApplicationModel selected = filteredData[0];
                                txtCertificateNo.Text = selected.CertificateNo.ToString();
                                txtCompany.Text = selected.CompanyName.ToString();
                                txtOffice.Text = selected.Office.ToString();
                                txtFactory.Text = selected.Factory.ToString();
                                // After loading selected ApplicationModel
                                BindStandards(selected.CertificationStandard);
                            }

                        }

                    }
                    else
                    {
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Application ID not getting.'); setTimeout(function() { window.location = 'Menuslssm.aspx'; }, 100); </script>");
                    }

                }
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

        private void BindStandards(string certificationStandardFromDb)
        {
            // Reset all first
            foreach (ListItem item in chkStandards.Items)
                item.Selected = false;

            if (string.IsNullOrWhiteSpace(certificationStandardFromDb))
                return;

            // Normalize DB value once (lowercase, trimmed)
            string dbValue = certificationStandardFromDb.ToLower();

            foreach (ListItem item in chkStandards.Items)
            {
                // Extract the standard code from the item text, e.g. "ISO 9001:2015 - Quality..."
                // We check if the item text (or a key part of it) exists in the DB value.
                string itemText = item.Text.ToLower();

                // Match by a short token so formatting differences don't break it
                if (dbValue.Contains("9001") && itemText.Contains("9001"))
                    item.Selected = true;
                else if (dbValue.Contains("14001") && itemText.Contains("14001"))
                    item.Selected = true;
                else if (dbValue.Contains("45001") && itemText.Contains("45001"))
                    item.Selected = true;
                else if (dbValue.Contains("22000") && itemText.Contains("22000"))
                    item.Selected = true;
                else if (dbValue.Contains("27001") && itemText.Contains("27001"))
                    item.Selected = true;
                else if (dbValue.Contains("50001") && itemText.Contains("50001"))
                    item.Selected = true;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // ---------- 1. Validate ----------
                if (string.IsNullOrEmpty(lblApplicationID.Text))
                {
                    ShowMessage("Application ID is missing.", false);
                    return;
                }

                int applicationId = Convert.ToInt32(lblApplicationID.Text);

                // ---------- 2. Collect selected standards ----------
                var selectedStandards = new List<string>();
                foreach (ListItem item in chkStandards.Items)
                    if (item.Selected)
                        selectedStandards.Add(item.Value);

                // ---------- 3. Signature image handling ----------
                string signatureBase64 = null;
                if (fuSignature.HasFile)
                {
                    using (var ms = new MemoryStream())
                    {
                        fuSignature.PostedFile.InputStream.CopyTo(ms);
                        signatureBase64 = Convert.ToBase64String(ms.ToArray());
                    }
                }

                // ---------- 4. Generate QR file -> returns "LSSM_IMSCertificate_46.png" ----------
                string qrFileName = GenerateQR(applicationId);
                string qrFileName1 = GenerateQR_1(applicationId);
                // ---------- 5. Build model ----------
                var cert = new CertificateIssuance
                {
                    ApplicationId = applicationId,
                    CertificateNumber = txtCertificateNo.Text.Trim(),
                    CertificateIssueDate = ParseNullableDate(txtIssueDate.Text),
                    CertificateValidFrom = ParseNullableDate(txtValidFrom.Text),
                    CertificateValidTo = ParseNullableDate(txtValidTo.Text),
                    ComapanyName = txtCompany.Text.Trim(),
                    OfficeAddress = txtOffice.Text.Trim(),
                    FactoryAddress = txtFactory.Text.Trim(),
                    IntegratedStandards = string.Join(",", selectedStandards),
                    ScopeOfActivities = txtScope.Text.Trim(),
                    SectorCode = txtSectorCode.Text.Trim(),
                    CertificateCertificateSince = ParseNullableDate(txtCertificateSince.Text),
                    CertificateStatus = ddlStatus.SelectedValue,
                    CertificationManager = ddlManager.SelectedValue,
                    DigitalSignatureImage = signatureBase64,
                    QRCode1 = qrFileName,                      // <-- file name saved in DB
                    QRCode2 = qrFileName1,
                    CertificateNotes = txtNotes.Text.Trim(),
                    CreatedDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    UpdatedDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    CreatedEmployeeId = GetCurrentEmployeeId(),
                    StatusId = 1,
                    IsEmailSend = 0
                };

                // ---------- 6. Insert or Update ----------
                int savedId;
                var existing = _bal.GetCertificateByApplicationId(applicationId);

                if (existing == null)
                {
                    savedId = _bal.InsertCertificateIssuance(cert);
                }
                else
                {
                    cert.CertificateIssuanceID = existing.CertificateIssuanceID;

                    // keep old signature if no new one was uploaded
                    if (string.IsNullOrEmpty(cert.DigitalSignatureImage))
                        cert.DigitalSignatureImage = existing.DigitalSignatureImage;

                    _bal.UpdateCertificateIssuance(cert);
                    savedId = existing.CertificateIssuanceID;
                }

                // ---------- 7. Feedback ----------
                if (savedId > 0)
                {
                    int applicationID = Convert.ToInt32(lblApplicationID.Text);
                    int statusID = 33;
                    bool isSuccess = _cm.UpdateApplicationStatus(applicationID, statusID);

                    btnGenerate_Click(sender, e);
                    hfCertificateID.Value = savedId.ToString();
                    ShowMessage((existing == null ? "Saved" : "Updated") + $" successfully. Certificate ID = {savedId}", true);
                }
                else
                {
                    ShowMessage("Save failed. No ID returned.", false);
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, false);
            }
        }

        protected string GenerateQR(int applicationId)
        {
            string baseFileName = "LSSM_IMSCertificate_" + applicationId;
            string qrFileName = baseFileName + ".png";

            // URL the QR points to. Optional web.config key: <add key="QRBaseUrl" value="http://localhost:41414" />
            string baseUrl = ConfigurationManager.AppSettings["QRBaseUrl"];
            if (string.IsNullOrWhiteSpace(baseUrl))
                baseUrl = Request.Url.GetLeftPart(UriPartial.Authority);
            baseUrl = baseUrl.TrimEnd('/');

            string qrContent = baseUrl + "/GeneratedLetters/" + baseFileName + ".pdf";

            string qrFolder = Server.MapPath("~/QRCodeSave/");
            if (!Directory.Exists(qrFolder))
                Directory.CreateDirectory(qrFolder);

            var writer = new BarcodeWriter
            {
                Format = BarcodeFormat.QR_CODE,
                Options = new ZXing.Common.EncodingOptions
                {
                    Width = 300,
                    Height = 300,
                    Margin = 1
                }
            };

            using (Bitmap bmp = writer.Write(qrContent))
            {
                bmp.Save(Path.Combine(qrFolder, qrFileName), ImageFormat.Png);
            }

            return qrFileName;
        }

        protected string GenerateQR_1(int applicationId)
        {
            string baseFileName = "LSSM_IMSCertificate_KAN_" + applicationId;
            string qrFileName = baseFileName + ".png";

            string baseUrl = ConfigurationManager.AppSettings["QRBaseUrl"];
            if (string.IsNullOrWhiteSpace(baseUrl))
                baseUrl = Request.Url.GetLeftPart(UriPartial.Authority);
            baseUrl = baseUrl.TrimEnd('/');

            string qrContent = baseUrl + "/GeneratedLetters/" + baseFileName + ".pdf";

            string qrFolder = Server.MapPath("~/QRCodeSave/");
            if (!Directory.Exists(qrFolder))
                Directory.CreateDirectory(qrFolder);

            string finalPath = Path.Combine(qrFolder, qrFileName);
            string tempPath = Path.Combine(qrFolder, Path.GetFileNameWithoutExtension(qrFileName) + "_" + Guid.NewGuid().ToString("N") + ".png");

            // 1. Setup the QR Writer
            var writer = new BarcodeWriter
            {
                Format = BarcodeFormat.QR_CODE,
                Options = new ZXing.QrCode.QrCodeEncodingOptions
                {
                    // We increased the QR size slightly to 400x400 so the default-size logo fits comfortably
                    Width = 400,
                    Height = 400,
                    Margin = 1,
                    ErrorCorrection = ZXing.QrCode.Internal.ErrorCorrectionLevel.H
                }
            };

            // 2. Generate the base QR code
            using (Bitmap qrBitmap = writer.Write(qrContent))
            {
                string logoPath = Server.MapPath("~/Images/KAN_Logo.png");

                if (File.Exists(logoPath))
                {
                    using (Bitmap logoBitmap = new Bitmap(logoPath))
                    using (Graphics graphics = Graphics.FromImage(qrBitmap))
                    {
                        // Set high quality rendering
                        graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                        graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

                        // --- KEY CHANGE: USE DEFAULT LOGO SIZE ---
                        // Do not calculate a percentage. Use the image's original Width and Height.
                        int logoWidth = logoBitmap.Width;
                        int logoHeight = logoBitmap.Height;

                        // Calculate exact center position based on the default size
                        int x = (qrBitmap.Width - logoWidth) / 2;
                        int y = (qrBitmap.Height - logoHeight) / 2;

                        // Draw the logo at its original size
                        graphics.DrawImage(logoBitmap, new Rectangle(x, y, logoWidth, logoHeight));
                    }
                }

                // 4. Save to temp path
                qrBitmap.Save(tempPath, ImageFormat.Png);
            }

            // 5. Atomically replace the old file with the new one
            if (File.Exists(finalPath))
            {
                try
                {
                    File.Replace(tempPath, finalPath, null);
                }
                catch (IOException)
                {
                    try { File.Delete(finalPath); } catch { }
                    File.Move(tempPath, finalPath);
                }
            }
            else
            {
                File.Move(tempPath, finalPath);
            }

            return qrFileName;
        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(lblApplicationID.Text, out int applicationId) || applicationId <= 0)
                {
                    ShowMessage("Application ID is missing or invalid.", false);
                    return;
                }

                var certData = _bal.GetCertificateByApplicationId(applicationId);
                if (certData == null)
                {
                    ShowMessage("Certificate data not found. Please save the form first.", false);
                    return;
                }

                // make sure QR file exists (re-create if somebody deleted it)
                string qrName = string.IsNullOrWhiteSpace(certData.QRCode1)
                                ? "LSSM_IMSCertificate_" + applicationId + ".png"
                                : certData.QRCode1;
                if (!File.Exists(Server.MapPath("~/QRCodeSave/" + qrName)))
                    GenerateQR(applicationId);
                    GenerateQR_1(applicationId);


                string templatePath = Server.MapPath("~/InputFiles/05CertificateIssuanceLSSM.docx");
                string outputFolder = Server.MapPath("~/GeneratedLetters/");
                if (!Directory.Exists(outputFolder))
                    Directory.CreateDirectory(outputFolder);

                string baseFileName = "LSSM_IMSCertificate_" + applicationId;
                string docxPath = Path.Combine(outputFolder, baseFileName + ".docx");
                string pdfPath = Path.Combine(outputFolder, baseFileName + ".pdf");

                byte[] templateBytes = File.ReadAllBytes(templatePath);
                byte[] processedBytes = ProcessCertificateDocument(templateBytes, certData);
                File.WriteAllBytes(docxPath, processedBytes);

                byte[] pdfBytes = ConvertDocxToPdf_Syncfusion(processedBytes);
                File.WriteAllBytes(pdfPath, pdfBytes);


                string cacheBuster = DateTime.Now.Ticks.ToString();
                string script = $@"<script>window.open('/GeneratedLetters/{baseFileName}.pdf?v={cacheBuster}', '_blank');</script>";
                ClientScript.RegisterStartupScript(this.GetType(), "OpenPDF", script);

                /*
                string script = $@"<script>window.open('/GeneratedLetters/{baseFileName}.pdf', '_blank');</script>";
                ClientScript.RegisterStartupScript(this.GetType(), "OpenPDF", script);
                */
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                ShowMessage("Error generating certificate: " + ex.Message, false);
            }
        }

        private byte[] LoadImageBytes(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;

            value = value.Trim();

            // file name stored in DB
            if (value.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                value.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase))
            {
                string path = Server.MapPath("~/QRCodeSave/" + Path.GetFileName(value)); // GetFileName = path-traversal safe
                return File.Exists(path) ? File.ReadAllBytes(path) : null;
            }

            // fallback: base64
            if (value.Length > 50)
            {
                try { return Convert.FromBase64String(value); }
                catch (FormatException) { return null; }
            }

            return null;
        }

        private byte[] ProcessCertificateDocument(byte[] templateBytes, CertificateIssuance data)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                stream.Write(templateBytes, 0, templateBytes.Length);
                using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(stream, true))
                {
                    var mainPart = wordDoc.MainDocumentPart;
                    var body = mainPart.Document.Body;

                    string validFrom = data.CertificateValidFrom?.ToString("dd MMM yyyy") ?? "";
                    string certificateSince = data.CertificateCertificateSince?.ToString("dd MMM yyyy") ?? "";
                    string certificateValidTo = data.CertificateValidTo?.ToString("dd MMM yyyy") ?? "";

                    string combinedAddress = "";
                    if (!string.IsNullOrWhiteSpace(data.OfficeAddress))
                        combinedAddress += data.OfficeAddress.Trim();
                    if (!string.IsNullOrWhiteSpace(data.FactoryAddress))
                        combinedAddress += string.IsNullOrWhiteSpace(combinedAddress)
                            ? data.FactoryAddress.Trim()
                            : "\nFactory: " + data.FactoryAddress.Trim();

                    var replacements = new Dictionary<string, string>
            {
                { "{CertificateID}", data.CertificateNumber ?? "" },
                { "{CompanyName}", data.ComapanyName ?? "" },
                { "{OfficeAndFactoryAddress}", combinedAddress },
                { "{Standard}", data.IntegratedStandards ?? "" },
                { "{ScopeOfActivities}", data.ScopeOfActivities ?? "" },
                { "{Employee1}", data.EmployeeName ?? "Manager" },
                { "{Employee2}", data.EmployeeName ?? "Authorized Signatory" },
                { "{CertificateSince}", certificateSince },
                { "{ThisCertificatesValidFrom}", validFrom },
                { "{CertiValidTo}", certificateValidTo },
                { "{Supplement}", data.CertificateIssueDate?.ToString("dd MMM yyyy") ?? "" },
                { "{CertificateNotes}", data.CertificateNotes ?? "" }
            };

                    foreach (var kvp in replacements)
                        FindAndReplace(body, kvp.Key, kvp.Value);

                    // ---- Images ----
                    byte[] qr1 = LoadImageBytes(data.QRCode1);
                    if (qr1 != null)
                        ReplaceTextWithImage(mainPart, "{QRCode1}", qr1, 120, 120);

                    byte[] qr2 = LoadImageBytes(data.QRCode2);
                    if (qr2 != null)
                        ReplaceTextWithImage(mainPart, "{QRCode2}", qr2, 120, 120);

                    byte[] sign = LoadImageBytes(data.DigitalSignatureImage);
                    if (sign != null)
                        ReplaceTextWithImage(mainPart, "{DigitalSignature}", sign, 150, 60);

                    mainPart.Document.Save();
                }
                return stream.ToArray();
            }
        }

        private void ReplaceTextWithImage(MainDocumentPart mainPart, string placeholder, byte[] imageBytes, int width, int height)
        {
            var paras = mainPart.Document.Body.Descendants<Paragraph>().ToList();
            foreach (var para in paras)
            {
                string text = string.Concat(para.Descendants<WordText>().Select(t => t.Text));
                if (!text.Contains(placeholder)) continue;

                ImagePart imagePart = mainPart.AddImagePart(ImagePartType.Png);
                using (var ms = new MemoryStream(imageBytes))
                    imagePart.FeedData(ms);

                string relationshipId = mainPart.GetIdOfPart(imagePart);
                Drawing drawing = CreateDrawingElement(relationshipId, width, height, _imgId++);

                var runs = para.Descendants<Run>().ToList();
                if (runs.Count == 0) continue;

                // clear placeholder text from every run, put the image in the first run
                foreach (var r in runs)
                    r.RemoveAllChildren<WordText>();

                runs[0].AppendChild(drawing);
            }
        }

        private Drawing CreateDrawingElement(string relationshipId, int width, int height, uint id)
        {
            long widthEmu = width * 9525L;
            long heightEmu = height * 9525L;

            return new Drawing(
                new DocumentFormat.OpenXml.Drawing.Wordprocessing.Inline(
                    new DocumentFormat.OpenXml.Drawing.Wordprocessing.Extent() { Cx = widthEmu, Cy = heightEmu },
                    new DocumentFormat.OpenXml.Drawing.Wordprocessing.EffectExtent() { LeftEdge = 0L, TopEdge = 0L, RightEdge = 0L, BottomEdge = 0L },
                    new DocumentFormat.OpenXml.Drawing.Wordprocessing.DocProperties() { Id = id, Name = "Picture " + id },
                    new DocumentFormat.OpenXml.Drawing.Wordprocessing.NonVisualGraphicFrameDrawingProperties(
                        new DocumentFormat.OpenXml.Drawing.GraphicFrameLocks() { NoChangeAspect = true }),
                    new DocumentFormat.OpenXml.Drawing.Graphic(
                        new DocumentFormat.OpenXml.Drawing.GraphicData(
                            new DocumentFormat.OpenXml.Drawing.Pictures.Picture(
                                new DocumentFormat.OpenXml.Drawing.Pictures.NonVisualPictureProperties(
                                    new DocumentFormat.OpenXml.Drawing.Pictures.NonVisualDrawingProperties() { Id = id, Name = "Image" + id + ".png" },
                                    new DocumentFormat.OpenXml.Drawing.Pictures.NonVisualPictureDrawingProperties()),
                                new DocumentFormat.OpenXml.Drawing.Pictures.BlipFill(
                                    new DocumentFormat.OpenXml.Drawing.Blip() { Embed = relationshipId },
                                    new DocumentFormat.OpenXml.Drawing.Stretch(new DocumentFormat.OpenXml.Drawing.FillRectangle())),
                                new DocumentFormat.OpenXml.Drawing.Pictures.ShapeProperties(
                                    new DocumentFormat.OpenXml.Drawing.Transform2D(
                                        new DocumentFormat.OpenXml.Drawing.Offset() { X = 0L, Y = 0L },
                                        new DocumentFormat.OpenXml.Drawing.Extents() { Cx = widthEmu, Cy = heightEmu }),
                                    new DocumentFormat.OpenXml.Drawing.PresetGeometry(new DocumentFormat.OpenXml.Drawing.AdjustValueList())
                                    { Preset = DocumentFormat.OpenXml.Drawing.ShapeTypeValues.Rectangle }))
                        )
                        { Uri = "http://schemas.openxmlformats.org/drawingml/2006/picture" })
                )
                {
                    DistanceFromTop = (UInt32Value)0U,
                    DistanceFromBottom = (UInt32Value)0U,
                    DistanceFromLeft = (UInt32Value)0U,
                    DistanceFromRight = (UInt32Value)0U
                });
        }

        private DateTime? ParseNullableDate(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            DateTime dt;
            if (DateTime.TryParse(value, out dt))
                return dt;

            return null;
        }

        private int? GetCurrentEmployeeId()
        {
            // Adjust to how your app stores the logged-in employee
            if (Session["EmployeeIDget"] != null)
                return Convert.ToInt32(Session["EmployeeIDget"]);
            return null;
        }

        private void ShowMessage(string message, bool success)
        {
            string script = $"alert('{message.Replace("'", "\\'")}');";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "msg", script, true);
        }

        protected void btnGenerate_Click1(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(lblApplicationID.Text, out int applicationId) || applicationId <= 0)
                {
                    ShowMessage("Application ID is missing or invalid.", false);
                    return;
                }

                // 1. Get Data (Ensure it was saved first)
                var certData = _bal.GetCertificateByApplicationId(applicationId);
                if (certData == null)
                {
                    ShowMessage("Certificate data not found. Please save the form first.", false);
                    return;
                }

                // 2. Paths
                string templatePath = Server.MapPath("~/InputFiles/05CertificateIssuanceLSSM.docx");
                string outputFolder = Server.MapPath("~/GeneratedLetters/");



                if (!Directory.Exists(outputFolder))
                    Directory.CreateDirectory(outputFolder);

                string baseFileName = "LSSM_IMSCertificate_" + applicationId;
                string docxPath = Path.Combine(outputFolder, baseFileName + ".docx");
                string pdfPath = Path.Combine(outputFolder, baseFileName + ".pdf");

                // 3. Process Word using OpenXML
                byte[] templateBytes = File.ReadAllBytes(templatePath);
                byte[] processedBytes = ProcessCertificateDocument(templateBytes, certData);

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
                ShowMessage("Error generating certificate: " + ex.Message, false);
            }
        }
               
        protected void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(lblApplicationID.Text, out int applicationId) || applicationId <= 0)
                {
                    ShowMessage("Application ID is missing.", false);
                    return;
                }

                string baseFileName = "LSSM_IMSCertificate_" + applicationId;
                string outputFolder = Server.MapPath("~/GeneratedLetters/");
                string pdfPath = Path.Combine(outputFolder, baseFileName + ".pdf");

                if (File.Exists(pdfPath))
                {
                    //string script = $@"<script>window.open('/GeneratedLetters/{baseFileName}.pdf', '_blank');</script>";
                    //ClientScript.RegisterStartupScript(this.GetType(), "OpenPDF", script);

                    string cacheBuster = DateTime.Now.Ticks.ToString();
                    string script = $@"<script>window.open('/GeneratedLetters/{baseFileName}.pdf?v={cacheBuster}', '_blank');</script>";
                    ClientScript.RegisterStartupScript(this.GetType(), "OpenPDF", script);
                }
                else
                {
                    ShowMessage("PDF not found. Please click 'Generate IMS Certificate' first.", false);
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, false);
            }
        }
                
        private void FindAndReplace(OpenXmlElement root, string findText, string replaceText)
        {
            if (string.IsNullOrEmpty(findText)) return;
            if (replaceText == null) replaceText = "";

            string[] lines = replaceText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);

            foreach (var para in root.Descendants<Paragraph>())
            {
                var runs = para.Descendants<Run>().ToList();
                if (!runs.Any()) continue;

                // 1. Get the entire text of the paragraph
                string fullText = string.Join("", runs.Select(r => r.Descendants<WordText>().FirstOrDefault()?.Text ?? ""));

                // 2. Check if the placeholder exists (Case-Insensitive)
                if (fullText.IndexOf(findText, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    // 3. Use Regex to replace all instances in this paragraph
                    string newText = Regex.Replace(fullText, Regex.Escape(findText), replaceText.Replace("$", "$$"), RegexOptions.IgnoreCase);

                    // 4. Keep the first run to preserve the font style (bold, size, etc.)
                    Run firstRun = runs.First();

                    // 5. Clear text from ALL runs in this paragraph
                    foreach (var r in runs)
                    {
                        var textElements = r.Descendants<WordText>().ToList();
                        foreach (var t in textElements)
                        {
                            t.Text = "";
                        }
                    }

                    // 6. Remove any existing text elements from the first run and rebuild
                    firstRun.RemoveAllChildren<WordText>();

                    // 7. Split by newline (in case your DB data has \n for Office/Factory address)
                    string[] newLines = newText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);

                    for (int i = 0; i < newLines.Length; i++)
                    {
                        firstRun.AppendChild(new WordText(newLines[i]) { Space = SpaceProcessingModeValues.Preserve });
                        if (i < newLines.Length - 1)
                            firstRun.AppendChild(new Break());
                    }
                }
            }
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

        protected void btnEmail_Click(object sender, EventArgs e)
        {

        }

    }
}
