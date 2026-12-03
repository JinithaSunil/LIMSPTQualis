using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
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
    public partial class LEDRecordsUpload : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["CM"].ConnectionString;
        DAL.CM _cm = new DAL.CM();

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                // Register Syncfusion License Key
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

                    DataTable dtTemplate = _cm.getReportQuery(lblReportID.Text);
                    string template = dtTemplate.Rows[0]["Template"].ToString();
                    if (template == "" || template == "Null")
                    {
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('No Template Found of this Record.');</script>");
                    }

                    BindEquipmentCheckboxes();
                    LoadPrefillData();

                    txtbrand.Enabled = false;
                    txtstandard.Enabled = false;
                    txtproduct.Enabled = false;
                    txttestMethodNo.Enabled = false;
                    txtworkorder.Enabled = false;
                    txtmodel.Enabled = false;

                    // Show Download / Preview / Submit only after the report has been saved once
                    DataTable saved = GetSavedResults();
                    bool hasSaved = saved != null && saved.Rows.Count > 0;
                    btnDownload.Visible = hasSaved;
                    btnPreView.Visible = hasSaved;
                    btnSubmit.Visible = hasSaved;
                }
            }
            catch (Exception ex)
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Error: " + ex.Message.Replace("'", "\\'") + "'); </script>");
            }
        }

        private void BindEquipmentCheckboxes()
        {
            // FIX: the query had DepartmentId hard-coded to 4009 while a parameter was added but never used.
            // Now uses the session department, same as ElectricalAccessoriesRecordsUpload.
            int DepartmentId = Convert.ToInt32(Session["DeptID"].ToString());
            string query = "SELECT * FROM Calibration_Equipment WHERE DepartmentId = @DepartmentId";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@DepartmentId", DepartmentId);
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        chkEquipmentList.DataSource = reader;
                        chkEquipmentList.DataTextField = "Equipment";
                        chkEquipmentList.DataValueField = "EpID";
                        chkEquipmentList.DataBind();
                    }
                }
            }
        }

        private void CheckSavedEquipment(string equipmentIdsCSV)
        {
            if (string.IsNullOrWhiteSpace(equipmentIdsCSV))
                return;

            var savedIds = equipmentIdsCSV
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(id => id.Trim())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (ListItem item in chkEquipmentList.Items)
            {
                if (savedIds.Contains(item.Value.Trim()))
                {
                    item.Selected = true;
                }
            }
        }


        private void LoadPrefillData()
        {
            int sampleId = Convert.ToInt32(lblSampleID.Text);
            int reportId = Convert.ToInt32(lblReportID.Text);

            DataTable dtcl = _cm.GetCRFCloneList_LED(sampleId);
            int cloneCRFSampleID = Convert.ToInt32(dtcl.Rows[0]["CloneCRFSampleID"].ToString());
            ViewState["CloneCRFSampleID"] = dtcl.Rows[0]["CloneCRFSampleID"].ToString();

            // Test category (needed when saving, same source as ElectricalAccessoriesRecordsUpload)
            DataTable dtCategoryTypeStdTest = _cm.GetCategoryTypeStdTest(lblSampleID.Text);
            if (dtCategoryTypeStdTest != null && dtCategoryTypeStdTest.Rows.Count > 0)
            {
                ViewState["TestCategory"] = dtCategoryTypeStdTest.Rows[0]["TestCategory"].ToString();
            }

            DataTable dts = _cm.GetCRFSampleDetails_LED(sampleId, reportId, cloneCRFSampleID);
            if (dts != null && dts.Rows.Count > 0)
            {
                var standardIds = dts.AsEnumerable()
                    .Where(row => row["TestStandardID"] != null && !string.IsNullOrEmpty(row["TestStandardID"].ToString()))
                    .Select(row => row["TestStandardID"].ToString().Trim()).Distinct().ToList();

                var standardNames = dts.AsEnumerable()
                    .Where(row => row["TestStandard"] != null && !string.IsNullOrEmpty(row["TestStandard"].ToString()))
                    .Select(row => row["TestStandard"].ToString().Trim()).Distinct().ToList();

                lblstandardID.Text = string.Join(", ", standardIds);
                txtstandard.Text = string.Join(" ; ", standardNames);
            }

            DataTable saved = GetSavedResults();
            if (saved != null && saved.Rows.Count > 0)
            {
                txthumidity.Text = saved.Rows[0]["Humidity"].ToString();
                txttemp.Text = saved.Rows[0]["Temperature"].ToString();

                if (!string.IsNullOrEmpty(saved.Rows[0]["TestDate"].ToString()))
                {
                    DateTime testDate;
                    if (DateTime.TryParse(saved.Rows[0]["TestDate"].ToString(), out testDate))
                    {
                        txtstartingdate.Text = testDate.ToString("yyyy-MM-dd");
                    }
                }

                if (!string.IsNullOrEmpty(saved.Rows[0]["TestCompletationDate"].ToString()))
                {
                    DateTime completionDate;
                    if (DateTime.TryParse(saved.Rows[0]["TestCompletationDate"].ToString(), out completionDate))
                    {
                        txtcompletiondate.Text = completionDate.ToString("yyyy-MM-dd");
                    }
                }

                if (saved.Columns.Contains("EquipmentIds"))
                {
                    CheckSavedEquipment(saved.Rows[0]["EquipmentIds"].ToString());
                }
            }

            DataTable dt1 = _cm.GetCustomerEnquiryWithSampleDetails_LED(sampleId);
            if (dt1 != null && dt1.Rows.Count > 0 && dts != null && dts.Rows.Count > 0)
            {
                txtproduct.Text = dt1.Rows[0]["ProductName"].ToString();
                txtbrand.Text = dt1.Rows[0]["BrandProduct"].ToString();
                txtmodel.Text = dt1.Rows[0]["ProductType"].ToString();
                /* txtmodel.Text = dt1.Rows[0]["ProductSerialNo"].ToString(); */
                txttestMethodNo.Text = dts.Rows[0]["TestMethod"].ToString();

                string sis = dts.Rows[0]["sampleIDSeries"].ToString();
                ViewState["SampleIDSeriesVS"] = sis;
                ViewState["sampleName"] = txtproduct.Text;

                // Request number derived from sample ID series (same logic as ElectricalAccessoriesRecordsUpload)
                string requestNo = "";
                if (!string.IsNullOrEmpty(sis) && sis.Contains("/"))
                {
                    string[] parts = sis.Split('/');
                    if (parts.Length > 1)
                    {
                        requestNo = "R/" + parts[1];
                    }
                }
                ViewState["RequestNo"] = requestNo;

                // Sample receipt date
                if (dt1.Columns.Contains("DateOfSampling") && dt1.Rows[0]["DateOfSampling"] != DBNull.Value)
                {
                    ViewState["TestSampleReceiptDate"] = Convert.ToDateTime(dt1.Rows[0]["DateOfSampling"]).ToString("yyyy-MM-dd");
                }

                string CloneCRFSampleID = dt1.Rows[0]["CloneCRFSampleID"].ToString();

                DataTable dtst = _cm.CheckAllAllocated_LED(Convert.ToInt32(CloneCRFSampleID));
                if (dtst != null && dtst.Rows.Count > 0)
                {
                    txtworkorder.Text = dtst.Rows[0]["WorkorderNumber"].ToString();
                }
                else
                {
                    txtworkorder.Text = " ";
                }
            }
            else
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Record Not Found!');</script>");
            }

            string standardID = lblstandardID.Text;
            DataTable dt2 = _cm.GetCustomerEnquiryWithSampleDetails_EA(sampleId, reportId, standardID);
            if (dt2 != null && dt2.Rows.Count > 0)
            {
                int departmentID = Convert.ToInt32(dt2.Rows[0]["DepartmentID"]);
                int productCategoryID = Convert.ToInt32(dt2.Rows[0]["ProductCategoryID"]);
                string StandardID = dt2.Rows[0]["StandardID"].ToString();
                string TestStandardGet = dts.Rows[0]["TestStandard"].ToString();
                txtworkorder.Text = dt2.Rows[0]["WorkorderNumber"].ToString();
                lblReportName.Text = dt2.Rows[0]["ReportName"].ToString();
                string sis = dts.Rows[0]["sampleIDSeries"].ToString();
                string requestNo = "";

                if (!string.IsNullOrEmpty(sis) && sis.Contains("/"))
                {
                    string[] parts = sis.Split('/');
                    if (parts.Length > 1)
                    {
                        requestNo = "R/" + parts[1];
                    }
                }

                txtRequestNo.Text = requestNo;
                ViewState["SampleIDSeriesVS"] = dts.Rows[0]["sampleIDSeries"].ToString();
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

        /// <summary>Applies placeholder replacement to every paragraph inside a container (body, header, footer).</summary>
        private void ReplaceTextInElement(OpenXmlElement container, Dictionary<string, string> replacements)
        {
            if (container == null) return;

            foreach (var paragraph in container.Descendants<Paragraph>().ToList())
            {
                ReplacePlaceholdersInParagraph(paragraph, replacements);
            }
        }

        /// <summary>Walks every header/footer part in the document and replaces placeholders.</summary>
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
                {"{WorkorderNumber}", GetSafeString(row, "WorkOrderNo") },
                {"{Product}", ViewState["sampleName"]?.ToString() ?? string.Empty},
                {"{TestStartDate}", FormatDate(GetSafeString(row, "TestDate"))},
                {"{TestCompletiondate}", FormatDate(GetSafeString(row, "TestCompletationDate"))},
                {"{Temperature}", GetSafeString(row, "Temperature")},
                {"{Humidity}", GetSafeString(row, "Humidity") },
                {"{Method}", GetSafeString(row, "TestMethod")},
                {"{Standard}", GetSafeString(row, "StandardName")},
                {"{TestCategory}", GetSafeString(row, "TestCategory")},
                {"{RequestNo}", GetSafeString(row, "RequestNumber") },
                {"{Ranking}", GetSafeString(row, "Ranking") },
                {"{SampleCode}", GetSafeString(row, "SampleCode") },
                {"{EquipmentNo}", GetSafeString(row, "TestEquipmentNumber") },
                {"{Brand}", GetSafeString(row, "ProductBrand") },
                {"{Type}", GetSafeString(row, "Typesofproducts") },
                {"{Model}", txtmodel.Text },
                {"{ReportNameDisplay}", lblReportName.Text },
                {"{DocNo}",  docNo },
                {"{Revision}", "03" },
                {"{EffectiveDate}", "02/20/2023"}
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
                string equipmentIdsCSV = "";

                List<string> selectedEquipmentIds = new List<string>();

                foreach (ListItem item in chkEquipmentList.Items)
                {
                    if (item.Selected)
                    {
                        selectedEquipmentIds.Add(item.Value);
                    }
                }

                if (selectedEquipmentIds.Count > 0)
                {
                    equipmentIdsCSV = string.Join(",", selectedEquipmentIds);
                    int sampleId = Convert.ToInt32(Request.QueryString["s"].ToLower());
                    int ReportID = Convert.ToInt32(Request.QueryString["r"]);
                    string sampleIdSeries = ViewState["SampleIDSeriesVS"].ToString();

                    // Values that are not editable on the LED page come from ViewState (set in LoadPrefillData)
                    string requestNo = ViewState["RequestNo"]?.ToString() ?? "";
                    string testCategory = ViewState["TestCategory"]?.ToString() ?? "";
                    string receiptDate = txtstartingdate.Text;            // saved as TestDate
                    string completionDate = txtcompletiondate.Text;       // saved as TestCompletationDate
                    string testEquipmentNo = "";

                    DataTable existingData = _cm.GetExistingTestResults_LED_RP(lblSampleID.Text, lblReportID.Text);
                    if (existingData != null && existingData.Rows.Count > 0)
                    {
                        bool isDeleted = _cm.DeleteTestResultsLED(sampleId, ReportID);
                        if (isDeleted)
                        {
                            int result0 = _cm.TestResultsNewAdd_LED(sampleId, sampleIdSeries, ReportID, requestNo, txtworkorder.Text,
                                                                   txtproduct.Text, txtbrand.Text, txtmodel.Text, lblstandardID.Text, txtstandard.Text,
                                                                    txttestMethodNo.Text, testCategory, txttemp.Text, txthumidity.Text, receiptDate,
                                                                   completionDate, equipmentIdsCSV, testEquipmentNo);

                            if (result0 > 0)
                            {
                                b1 = true;
                            }
                        }
                    }
                    else
                    {
                        int result0 = _cm.TestResultsNewAdd_LED(sampleId, sampleIdSeries, ReportID, requestNo, txtworkorder.Text,
                                                               txtproduct.Text, txtbrand.Text, txtmodel.Text, lblstandardID.Text, txtstandard.Text,
                                                               txttestMethodNo.Text, testCategory, txttemp.Text, txthumidity.Text, receiptDate,
                                                               completionDate, equipmentIdsCSV, testEquipmentNo);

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

                                DataTable disResGet = _cm.GetDistinctTestResult_EA(lblSampleID.Text, lblReportID.Text);
                                DataTable docNumberGet = _cm.GetDocumentsNumber(lblReportID.Text);
                                string docNo = docNumberGet.Rows[0]["DocNo"].ToString();

                                if (disResGet.Rows.Count > 0)
                                {
                                    string equipmentIds = disResGet.Rows[0]["EquipmentIds"].ToString();
                                    List<string> equipmentNames = GetEquipmentNamesAsList(equipmentIds);
                                    var replacements = BuildReplacementsDictionary(disResGet, docNo);
                                    using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(outputDocxPath, true))
                                    {
                                        MainDocumentPart mainPart = wordDoc.MainDocumentPart;
                                        ReplaceTextInElement(mainPart.Document.Body, replacements);
                                        ReplaceInAllHeadersAndFooters(mainPart, replacements);
                                        ReplaceEquipmentPlaceholder(mainPart, equipmentNames);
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
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please select at least one equipment.');", true);
                }
            }
            catch (System.Threading.ThreadAbortException)
            {
                // Expected - caused by Response.End()
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", $"alert('Error: {ex.Message.Replace("'", "\\'")}');", true);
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
                Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Error: ' + '" + ex.Message.Replace("'", "\\'") + "'); </script>");
            }
        }
    }
}