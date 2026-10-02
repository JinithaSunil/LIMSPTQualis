using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using OpenXmlPowerTools;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocIORenderer;
using Syncfusion.Pdf;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Break = DocumentFormat.OpenXml.Wordprocessing.Break;
using DataTable = System.Data.DataTable;
using FontSize = DocumentFormat.OpenXml.Wordprocessing.FontSize;
using ListItem = System.Web.UI.WebControls.ListItem;
using OpenXmlText = DocumentFormat.OpenXml.Wordprocessing.Text;

namespace LIMS
{
    public partial class ElectricalFOCableRecordsUpload : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["CM"].ConnectionString;
        DAL.CM _cm = new DAL.CM();

        protected void Page_Load(object sender, EventArgs e)
        {
            string licenseKey = "Ngo9BigBOggjGyl/VkV+XU9AclRDX3xKf0x/TGpQb19xflBPallYVBYiSV9jS3hTc0RnWX5cd3FcTmBdV091XA==";
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(licenseKey);

            if (!IsPostBack)
            {
                if (Request.QueryString["s"] != null)
                {
                    _cm.sampleId = Convert.ToInt32(Request.QueryString["s"].ToLower());
                    lblSampleID.Text = Request.QueryString["s"].ToLower();
                }
                if (Request.QueryString["r"] != null)
                {
                    _cm.ReportID = Request.QueryString["r"];
                    lblReportID.Text = _cm.ReportID;
                }

                DataTable dt1 = _cm.getReportQuery(lblReportID.Text);
                string template = dt1.Rows[0]["Template"].ToString();
                if (template == "" || template == "Null")
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('No Template Found of this Record.');</script>");
                }

                upperDataLoad();
                txtDate.Text = DateTime.Today.ToString("yyyy-MM-dd");   // default = today

                DataTable saved = GetSavedResults();
                if (saved != null && saved.Rows.Count > 0)
                {
                    btnDownload.Visible = true;
                    btnPreView.Visible = true;
                    btnSubmit.Visible = true;
                    FileUploadDiv.Visible = true;

                    txtType.Text = saved.Rows[0]["TypesOfProducts"].ToString();
                    txtSize.Text = saved.Rows[0]["Size"].ToString();
                    txtGrade.Text = saved.Rows[0]["Grade"].ToString();
                    txtVoltage.Text = saved.Rows[0]["Voltage"].ToString();
                    txtRefSpec.Text = saved.Rows[0]["StandardName"].ToString();
                    txtTestMethodNo.Text = saved.Rows[0]["TestMethod"].ToString();
                    txtJobOrderNo.Text = saved.Rows[0]["WorkOrderNo"].ToString();
                    txtWorkSheetNo.Text = saved.Rows[0]["WorkSheetNo"].ToString();
                    txtRoomNo.Text = saved.Rows[0]["RoomNo"].ToString();
                    txthumidity.Text = saved.Rows[0]["Humidity"].ToString();
                    txttemp.Text = saved.Rows[0]["Temperature"].ToString();
                    txtTestEquipmentNo.Text = saved.Rows[0]["TestEquipmentNumber"].ToString();
                    txtEquipment.Text = saved.Rows[0]["EquipmentIds"].ToString();

                    if (!string.IsNullOrEmpty(saved.Rows[0]["TestCompletationDate"].ToString()))
                    {
                        DateTime TestCompletationDate;
                        if (DateTime.TryParse(saved.Rows[0]["TestCompletationDate"].ToString(), out TestCompletationDate))
                        {
                            txtDate.Text = TestCompletationDate.ToString("yyyy-MM-dd");
                        }
                    }
                }
                else
                {
                    btnDownload.Visible = false;
                    btnPreView.Visible = false;
                    btnSubmit.Visible = false;
                    FileUploadDiv.Visible = false;
                }
            }
        }

        private void upperDataLoad()
        {
            int sampleId = Convert.ToInt32(lblSampleID.Text);
            int reportID = Convert.ToInt32(lblReportID.Text);

            DataTable dtcl = _cm.GetCRFCloneList_LED(sampleId);
            int cloneCRFSampleID = Convert.ToInt32(dtcl.Rows[0]["CloneCRFSampleID"].ToString());
            ViewState["CloneCRFSampleID"] = dtcl.Rows[0]["CloneCRFSampleID"].ToString();

            DataTable dts = _cm.GetCRFSampleDetails_LED(sampleId, reportID, cloneCRFSampleID);
            if (dts != null && dts.Rows.Count > 0)
            {
                var standardIds = dts.AsEnumerable()
                                    .Where(row => row["TestStandardID"] != null && !string.IsNullOrEmpty(row["TestStandardID"].ToString()))
                                    .Select(row => row["TestStandardID"].ToString().Trim()).Distinct().ToList();

                var standardNames = dts.AsEnumerable()
                                      .Where(row => row["TestStandard"] != null && !string.IsNullOrEmpty(row["TestStandard"].ToString()))
                                      .Select(row => row["TestStandard"].ToString().Trim()).Distinct().ToList();

                lblstandardID.Text = string.Join(", ", standardIds);
                txtRefSpec.Text = string.Join(" ; ", standardNames);
                ViewState["SampleIDSeriesVS"] = dts.Rows[0]["sampleIDSeries"].ToString();
            }

            DataTable dt1 = _cm.GetCustomerEnquiryWithSampleDetails_FOC(sampleId, reportID);
            if (dt1 != null && dt1.Rows.Count > 0)
            {
                txtJobOrderNo.Text = dt1.Rows[0]["WorkorderNumber"].ToString();
                lblReportName.Text = dt1.Rows[0]["ReportName"].ToString();
                txtType.Text = dt1.Rows[0]["ProductType"].ToString();
                txtTestMethodNo.Text = dt1.Rows[0]["TestMethod"].ToString();
                txtSize.Text = dt1.Rows[0]["SizeOfSample"].ToString();
                txtRoomNo.Text = "Mechanical";
                txtWorkSheetNo.Text = "-";

                if (ViewState["SampleIDSeriesVS"] == null && dt1.Columns.Contains("SampleIDSeries"))
                {
                    ViewState["SampleIDSeriesVS"] = dt1.Rows[0]["SampleIDSeries"].ToString();
                }
            }
            else
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Record Not Found!');</script>");
            }
        }

        private DataTable GetSavedResults()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(@"SELECT * FROM TestResultsLED WHERE SampleID = @SampleID and ReportID = @ReportID", conn))
            {
                cmd.Parameters.AddWithValue("@SampleID", lblSampleID.Text);
                cmd.Parameters.AddWithValue("@ReportID", lblReportID.Text);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    conn.Open();
                    da.Fill(dt);
                    conn.Close();
                }
            }
            return dt;
        }

        private List<string> GetEquipmentNamesAsList(string equipmentIds)
        {
            var equipmentList = new List<string>();

            if (string.IsNullOrEmpty(equipmentIds))
                return equipmentList;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string[] ids = equipmentIds.Split(',').Select(id => id.Trim()).Where(id => !string.IsNullOrEmpty(id)).ToArray();

                    if (ids.Length == 0)
                        return equipmentList;

                    string parameterPlaceholders = string.Join(",", ids.Select((_, index) => $"@id{index}"));

                    string query = $@"SELECT * FROM Calibration_Equipment WHERE EpID IN ({parameterPlaceholders}) ORDER BY EpID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        for (int i = 0; i < ids.Length; i++)
                        {
                            cmd.Parameters.AddWithValue($"@id{i}", ids[i]);
                        }

                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                equipmentList.Add(reader["Equipment"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting equipment names: {ex.Message}");
            }

            return equipmentList;
        }

        private string GetSafeString(DataRow row, string columnName)
        {
            try
            {
                if (row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value)
                {
                    return row[columnName].ToString();
                }
                return "[Not Found]";
            }
            catch
            {
                return "[Error]";
            }
        }

        private string FormatDate(string dateString)
        {
            if (string.IsNullOrEmpty(dateString))
                return string.Empty;

            try
            {
                DateTime date;
                if (DateTime.TryParse(dateString, out date))
                {
                    return date.ToString("dd/MM/yyyy");
                }
                return dateString;
            }
            catch
            {
                return dateString;
            }
        }

        private void ReplacePlaceholdersInParagraph(Paragraph paragraph, Dictionary<string, string> replacements)
        {
            var runs = paragraph.Descendants<Run>().ToList();
            if (runs.Count == 0) return;

            string fullText = string.Concat(runs.Select(r => r.InnerText));
            if (string.IsNullOrEmpty(fullText)) return;

            bool matched = false;
            string newText = fullText;
            foreach (var kvp in replacements)
            {
                if (!string.IsNullOrEmpty(kvp.Key) && newText.Contains(kvp.Key))
                {
                    newText = newText.Replace(kvp.Key, kvp.Value ?? string.Empty);
                    matched = true;
                }
            }

            if (!matched) return;

            RunProperties rPr = runs[0].RunProperties != null
                ? (RunProperties)runs[0].RunProperties.CloneNode(true)
                : null;

            for (int i = 1; i < runs.Count; i++)
            {
                runs[i].Remove();
            }

            Run firstRun = runs[0];
            firstRun.RemoveAllChildren<OpenXmlText>();
            firstRun.RemoveAllChildren<RunProperties>();
            if (rPr != null)
            {
                firstRun.PrependChild(rPr);
            }
            firstRun.AppendChild(new OpenXmlText(newText) { Space = SpaceProcessingModeValues.Preserve });
        }

        /// <summary>Applies placeholder replacement to every paragraph inside a container (body, header, footer).</summary> ///
        private void ReplaceTextInElement(OpenXmlElement container, Dictionary<string, string> replacements)
        {
            if (container == null) return;

            foreach (var paragraph in container.Descendants<Paragraph>().ToList())
            {
                ReplacePlaceholdersInParagraph(paragraph, replacements);
            }
        }

        /// <summary>Equivalent of ReplaceInAllHeaders - walks every header/footer part in the document.</summary> ///
        private void ReplaceInAllHeadersAndFooters(MainDocumentPart mainPart, Dictionary<string, string> replacements)
        {
            foreach (var headerPart in mainPart.HeaderParts)
            {
                ReplaceTextInElement(headerPart.Header, replacements);
            }

            foreach (var footerPart in mainPart.FooterParts)
            {
                ReplaceTextInElement(footerPart.Footer, replacements);
            }
        }

        private void ReplaceEquipmentPlaceholder(MainDocumentPart mainPart, List<string> equipmentNames)
        {
            if (equipmentNames == null || equipmentNames.Count == 0) return;

            Body body = mainPart.Document.Body;

            Paragraph targetParagraph = body.Descendants<Paragraph>()
                .FirstOrDefault(p => string.Concat(p.Descendants<OpenXmlText>().Select(t => t.Text)).Contains("{Equipment}"));

            if (targetParagraph == null) return;

            var templateRun = targetParagraph.Descendants<Run>().FirstOrDefault();

            RunProperties rPrTemplate = templateRun?.RunProperties != null ? (RunProperties)templateRun.RunProperties.CloneNode(true) : null;
            ParagraphProperties pPrTemplate = targetParagraph.ParagraphProperties != null ? (ParagraphProperties)targetParagraph.ParagraphProperties.CloneNode(true) : null;
            OpenXmlElement insertAfterElement = targetParagraph;

            for (int i = 0; i < equipmentNames.Count; i++)
            {
                Paragraph newPara = new Paragraph();
                if (pPrTemplate != null)
                    newPara.ParagraphProperties = (ParagraphProperties)pPrTemplate.CloneNode(true);

                Run newRun = new Run();
                if (rPrTemplate != null)
                    newRun.RunProperties = (RunProperties)rPrTemplate.CloneNode(true);

                newRun.AppendChild(new OpenXmlText($"{i + 1}. {equipmentNames[i]}") { Space = SpaceProcessingModeValues.Preserve });
                newPara.AppendChild(newRun);

                insertAfterElement.InsertAfterSelf(newPara);
                insertAfterElement = newPara;
            }

            targetParagraph.Remove();
        }

        private Dictionary<string, string> BuildReplacementsDictionary(DataTable disResGet, string docNo)
        {
            DataRow row = disResGet.Rows[0];

            return new Dictionary<string, string>
            {
                {"{Type}", GetSafeString(row, "TypesOfProducts") },
                {"{Size}", GetSafeString(row, "Size") },
                {"{Grade}", GetSafeString(row, "Grade") },
                {"{Voltage}", GetSafeString(row, "Voltage") },
                {"{Date}", FormatDate(GetSafeString(row, "TestCompletationDate")) },
                {"{RoomNo}", GetSafeString(row, "RoomNo") },
                {"{RoomTemp}", GetSafeString(row, "Temperature") },
                {"{RoomHumidity}", GetSafeString(row, "Humidity") },
                {"{RefSpec}", GetSafeString(row, "StandardName") },
                {"{TestMethodNo}", GetSafeString(row, "TestMethod") },
                {"{JobOrderNo}", GetSafeString(row, "WorkOrderNo") },
                {"{WorkSheetNo}", GetSafeString(row, "WorkSheetNo") },
                {"{EquipmentNo}", GetSafeString(row, "TestEquipmentNumber") },
                {"{Equipment}", GetSafeString(row, "EquipmentIds") },
                {"{ReportNameDisplay}", lblReportName.Text },
                {"{DocNo}",  docNo },
                {"{Revision}", "03" },
                {"{EffectiveDate}", "06/01/2020"}
            };
        }

        private void CreateBasicTemplateOpenXml(string outputDocxPath)
        {
            using (WordprocessingDocument wordDoc = WordprocessingDocument.Create(outputDocxPath, DocumentFormat.OpenXml.WordprocessingDocumentType.Document))
            {
                MainDocumentPart mainPart = wordDoc.AddMainDocumentPart();
                mainPart.Document = new Document();
                Body body = mainPart.Document.AppendChild(new Body());

                Paragraph title = new Paragraph(
                    new ParagraphProperties(new Justification { Val = JustificationValues.Center }),
                    new Run(
                        new RunProperties(new Bold(), new FontSize { Val = "32" }),
                        new OpenXmlText("Test Results Report")));
                body.Append(title);

                Paragraph info = new Paragraph(
                    new Run(new OpenXmlText($"Sample ID: SMP/1001-0125") { Space = SpaceProcessingModeValues.Preserve }),
                    new Run(new Break()),
                    new Run(new OpenXmlText($"Test Date: {DateTime.Now:dd/MM/yyyy}") { Space = SpaceProcessingModeValues.Preserve }));
                body.Append(info);

                Paragraph placeholder = new Paragraph(new Run(new OpenXmlText("{TestingAndMeasurement}")));
                body.Append(placeholder);

                mainPart.Document.Save();
            }
        }

        private void ConvertDocxToPdf(string docxPath, string pdfPath)
        {
            using (FileStream docStream = new FileStream(docxPath, FileMode.Open, FileAccess.Read))
            using (WordDocument wordDocument = new WordDocument(docStream, FormatType.Docx))
            {
                using (DocIORenderer renderer = new DocIORenderer())
                {
                    using (Syncfusion.Pdf.PdfDocument pdfDocument = renderer.ConvertToPDF(wordDocument))
                    {
                        using (FileStream pdfStream = new FileStream(pdfPath, FileMode.Create, FileAccess.ReadWrite))
                        {
                            pdfDocument.Save(pdfStream);
                        }
                    }
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                bool b1 = false;
                string cloneCFRsampleID = ViewState["CloneCRFSampleID"].ToString();
                string equipmentText = txtEquipment.Text.Trim();

                int sampleId = Convert.ToInt32(Request.QueryString["s"].ToLower());
                int ReportID = Convert.ToInt32(Request.QueryString["r"]);
                string sampleIdSeries = ViewState["SampleIDSeriesVS"].ToString();

                DataTable existingData = _cm.GetExistingTestResults_LED_RP(lblSampleID.Text, lblReportID.Text);
                if (existingData != null && existingData.Rows.Count > 0)
                {
                    bool isDeleted = _cm.DeleteTestResultsLED(sampleId, ReportID);
                    if (isDeleted)
                    {
                        int result0 = _cm.TestResultsNewAdd_FOC(sampleId, sampleIdSeries, ReportID, txtJobOrderNo.Text, txtType.Text,
                                                                txtSize.Text, txtGrade.Text, txtVoltage.Text, lblstandardID.Text, txtRefSpec.Text,
                                                                txtTestMethodNo.Text, txtRoomNo.Text, txttemp.Text, txthumidity.Text,
                                                                txtDate.Text, txtDate.Text, txtWorkSheetNo.Text,
                                                                equipmentText, txtTestEquipmentNo.Text);

                        if (result0 > 0)
                        {
                            b1 = true;
                        }
                    }
                }
                else
                {
                    int result0 = _cm.TestResultsNewAdd_FOC(sampleId, sampleIdSeries, ReportID, txtJobOrderNo.Text, txtType.Text,
                                                            txtSize.Text, txtGrade.Text, txtVoltage.Text, lblstandardID.Text, txtRefSpec.Text,
                                                            txtTestMethodNo.Text, txtRoomNo.Text, txttemp.Text, txthumidity.Text,
                                                            txtDate.Text, txtDate.Text, txtWorkSheetNo.Text,
                                                            equipmentText, txtTestEquipmentNo.Text);

                    if (result0 > 0)
                    {
                        b1 = true;
                    }
                }

                if (b1 == true)
                {
                    string SampleUID = "SID=" + lblSampleID.Text + "_RPID=" + lblReportID.Text;
                    string pathOut = Server.MapPath("~/Reports/");
                    string pathIn = Server.MapPath("~/Inputfiles/");
                    DataTable dt1 = _cm.getReportQuery(lblReportID.Text);
                    string template = dt1.Rows[0]["Template"].ToString();

                    if (template == "" || template == "Null")
                    {
                        string fullUrl = Request.Url.AbsoluteUri;
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('No Template Found of this Record.'); setTimeout(function() { window.location = '" + fullUrl + "'; }, 10);</script>");
                    }
                    else
                    {
                        string templatePath = Path.Combine(pathIn, template);

                        if (!Directory.Exists(pathOut))
                            Directory.CreateDirectory(pathOut);

                        string outputDocxPath = Path.Combine(pathOut, "TestReport-" + SampleUID + ".docx");
                        string outputPdfPath = Path.Combine(pathOut, "TestReport-" + SampleUID + ".pdf");

                        try
                        {
                            if (File.Exists(templatePath))
                            {
                                File.Copy(templatePath, outputDocxPath, true);
                            }
                            else
                            {
                                CreateBasicTemplateOpenXml(outputDocxPath);
                            }

                            // Reads the saved row straight from TestResultsLED (SELECT *) so the new columns are always available
                            DataTable disResGet = GetSavedResults();
                            DataTable docNumberGet = _cm.GetDocumentsNumber(lblReportID.Text);
                            string docNo = docNumberGet.Rows[0]["DocNo"].ToString();

                            if (disResGet.Rows.Count > 0)
                            {
                                var replacements = BuildReplacementsDictionary(disResGet, docNo);
                                using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(outputDocxPath, true))
                                {
                                    MainDocumentPart mainPart = wordDoc.MainDocumentPart;
                                    ReplaceTextInElement(mainPart.Document.Body, replacements);
                                    ReplaceInAllHeadersAndFooters(mainPart, replacements);
                                    mainPart.Document.Save();
                                }
                            }

                            ConvertDocxToPdf(outputDocxPath, outputPdfPath);

                            Response.Clear();
                            Response.ContentType = "application/pdf";
                            Response.AddHeader("Content-Disposition", $"inline; filename=TestReport-{SampleUID}.pdf");
                            Response.TransmitFile(outputPdfPath);
                            Response.Flush();
                            Response.End();
                        }
                        catch (System.Threading.ThreadAbortException)
                        {
                            // Expected - caused by Response.End()
                        }
                        catch (Exception ex)
                        {
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Error: ' + '" + ex.Message.Replace("'", "\\'") + "'); </script>");
                        }
                    }
                }
            }
            catch (System.Threading.ThreadAbortException)
            {
                // Expected - caused by Response.End()
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", $"alert('Error: {ex.Message}');", true);
            }
        }

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            try
            {
                string SampleUID = "SID=" + lblSampleID.Text + "_RPID=" + lblReportID.Text;
                string pathout = Server.MapPath("~/Reports/");
                string outputDocxPath = Path.Combine(pathout, "TestReport-" + SampleUID + ".docx");

                if (!File.Exists(outputDocxPath))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                        "alert('File not found. Please click Save & Preview first to generate the report.');", true);
                    return;
                }

                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                Response.AddHeader("Content-Disposition", $"attachment; filename=TestReport-{SampleUID}.docx");
                Response.AddHeader("Content-Length", new FileInfo(outputDocxPath).Length.ToString());
                Response.TransmitFile(outputDocxPath);
                Response.Flush();
                Response.End();
            }
            catch (System.Threading.ThreadAbortException)
            {
                // Ignore - caused by Response.End()
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                    $"alert('Download Error: {ex.Message.Replace("'", "\\'")}');", true);
            }
        }

        protected void btnPreView_Click(object sender, EventArgs e)
        {
            try
            {
                string SampleUID = "SID=" + lblSampleID.Text + "_RPID=" + lblReportID.Text;
                string pathout = Server.MapPath("~/Reports/");
                string outputPdfPath = Path.Combine(pathout, "TestReport-" + SampleUID + ".pdf");

                if (!File.Exists(outputPdfPath))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                        "alert('File not found. Please click Save & Preview first to generate the report.');", true);
                    return;
                }

                Response.Clear();
                Response.ClearHeaders();
                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", $"inline; filename=TestReport-{SampleUID}.pdf");
                Response.AddHeader("Content-Length", new FileInfo(outputPdfPath).Length.ToString());
                Response.TransmitFile(outputPdfPath);
                Response.Flush();
                Response.SuppressContent = true;
                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
            catch (System.Threading.ThreadAbortException)
            {
                // Ignore - caused by Response.End()
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                    $"alert('Preview Error: {ex.Message.Replace("'", "\\'")}');", true);
            }
        }

        protected void btnFileUpload_Click(object sender, EventArgs e)
        {
            try
            {
                if (!FileUpload1.HasFile)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please choose a file to upload.');", true);
                    return;
                }

                string uploadedExt = Path.GetExtension(FileUpload1.FileName).ToLowerInvariant();
                if (uploadedExt != ".doc" && uploadedExt != ".docx")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please select a Word document (.doc or .docx).');", true);
                    return;
                }

                string SampleUID = "SID=" + lblSampleID.Text + "_RPID=" + lblReportID.Text;
                string pathout = Server.MapPath("~/Reports/");

                if (!Directory.Exists(pathout))
                    Directory.CreateDirectory(pathout);

                string outputDocxPath = Path.Combine(pathout, "TestReport-" + SampleUID + ".docx");
                string outputPdfPath = Path.Combine(pathout, "TestReport-" + SampleUID + ".pdf");

                byte[] uploadedBytes;
                using (MemoryStream ms = new MemoryStream())
                {
                    FileUpload1.PostedFile.InputStream.CopyTo(ms);
                    uploadedBytes = ms.ToArray();
                }

                byte[] docxBytes = uploadedExt == ".doc" ? ConvertDocToDocxSyncfusion(uploadedBytes) : uploadedBytes;
                File.WriteAllBytes(outputDocxPath, docxBytes);
                byte[] pdfBytes = ConvertDocxToPdfSyncfusion(docxBytes);
                File.WriteAllBytes(outputPdfPath, pdfBytes);

                btnDownload.Visible = true;
                btnPreView.Visible = true;
                btnSubmit.Visible = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('File uploaded and converted successfully.');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", $"alert('Upload Error: {ex.Message.Replace("'", "\\'")}');", true);
            }
        }

        /// <summary>Convert DOCX bytes to PDF bytes using Syncfusion DocIO/DocIORenderer.</summary>
        private byte[] ConvertDocxToPdfSyncfusion(byte[] docxBytes)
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
                throw new Exception($"Syncfusion PDF conversion error: {ex.Message}");
            }
        }

        /// <summary>Convert legacy .doc bytes to OOXML .docx bytes using Syncfusion DocIO.</summary>
        private byte[] ConvertDocToDocxSyncfusion(byte[] docBytes)
        {
            try
            {
                using (MemoryStream docStream = new MemoryStream(docBytes))
                using (WordDocument wordDocument = new WordDocument(docStream, FormatType.Doc))
                using (MemoryStream docxStream = new MemoryStream())
                {
                    wordDocument.Save(docxStream, FormatType.Docx);
                    return docxStream.ToArray();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Syncfusion .doc to .docx conversion error: {ex.Message}");
            }
        }


        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                string cloneCFRsampleID = ViewState["CloneCRFSampleID"].ToString();

                int sampleStatusID = 27;
                int res1 = _cm.UpdateCRFSampleDetailsStatus_LED(sampleStatusID, cloneCFRsampleID, lblReportID.Text);
                if (res1 > 0)
                {
                    int res2 = _cm.UpdateCRFCloneStatus_LED(sampleStatusID, cloneCFRsampleID);
                    if (res2 > 0)
                    {
                        int res3 = _cm.updateSampleDetailStatus_LED(sampleStatusID, lblSampleID.Text);
                        if (res3 > 0)
                        {
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Successfully Submit'); setTimeout(function() { window.location = 'WorkList_ElectricalAccessories.aspx'; }, 10);</script>");
                        }
                    }
                }
            }
            catch (System.Threading.ThreadAbortException)
            {
                // Ignore - caused by Response.End()
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Error: ' + '" + ex.Message.Replace("'", "\\'") + "'); </script>");
            }

        }


    }
}
