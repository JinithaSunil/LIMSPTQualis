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
using System.Web.UI.WebControls;
using Break = DocumentFormat.OpenXml.Wordprocessing.Break;
using FontSize = DocumentFormat.OpenXml.Wordprocessing.FontSize;
using FormatType = Syncfusion.DocIO.FormatType;
using Paragraph = DocumentFormat.OpenXml.Wordprocessing.Paragraph;
using Run = DocumentFormat.OpenXml.Wordprocessing.Run;
using TableCell = DocumentFormat.OpenXml.Wordprocessing.TableCell;
using TableRow = DocumentFormat.OpenXml.Wordprocessing.TableRow;
using WordDocument = Syncfusion.DocIO.DLS.WordDocument;
using WordText = DocumentFormat.OpenXml.Wordprocessing.Text;
using Bold = DocumentFormat.OpenXml.Wordprocessing.Bold;

namespace LIMS
{
    public partial class LSPro_SamplingPlan : System.Web.UI.Page
    {
        private LSPro_ApplicationBLL _bal = new LSPro_ApplicationBLL();

        private const string ReportFont = "Calibri";
        private const string ReportFontSize = "22"; // 11pt

        // Session wrapper for Grid Data
        private List<LSPro_SamplingPlanDetail_Model> PlanList
        {
            get
            {
                if (Session["SamplingPlanList"] == null)
                    Session["SamplingPlanList"] = new List<LSPro_SamplingPlanDetail_Model>();
                return (List<LSPro_SamplingPlanDetail_Model>)Session["SamplingPlanList"];
            }
            set { Session["SamplingPlanList"] = value; }
        }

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
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Session Timeout!'); setTimeout(function() { window.location = 'Login.aspx'; }, 100); </script>");
                    return;
                }

                if (AppId <= 0)
                {
                    ShowAlert("ApplicationId is missing in the URL.");
                    return;
                }

                Session["SamplingPlanList"] = null;
                LoadHeaderData(AppId);
                LoadGridData(AppId);
            }
        }

        private void LoadHeaderData(int appId)
        {
            try
            {
                var header = _bal.GetHeader(appId);
                if (header != null)
                {
                    txtIDRef.Text = header.ID_Ref;
                    txtCompanyName.Text = header.CompanyName;
                    txtOfficeAddress.Text = header.OfficeAddress;
                    txtFactoryAddress.Text = header.FactoryAddress;
                    txtRespCompanyName.Text = header.RespCompanyName;
                    txtRespCompanyAddress.Text = header.RespCompanyAddress;
                    txtAssignmentLetterNo.Text = header.AssignmentLetterNo;
                    txtSamplingReportNo.Text = header.SamplingReportNo;
                    txtLocOthers.Text = header.LocSamplingOthers;
                    txtCertOthers.Text = header.CertProcessOthers;
                    txtSysOthers.Text = header.CertSystemOthers;
                    txtCommodity.Text = header.Commodity;
                    txtStandardNumber.Text = header.StandardNumber;
                    txtSamplingMethod.Text = header.SamplingMethod;
                    txtSamplingDate.Text = header.SamplingDate;
                    txtSamplingLocations.Text = header.SamplingLocations;

                    // Bind Checkboxes
                    chkLocFactory.Checked = header.LocSampling == "Factory";
                    chkLocMarket.Checked = header.LocSampling == "Market";
                    chkLocPort.Checked = header.LocSampling == "Port";
                    chkLocOthers.Checked = header.LocSampling == "Others";

                    chkCertNew.Checked = header.CertProcess == "New";
                    chkCertRecert.Checked = header.CertProcess == "Re-certification";
                    chkCertSurveillance.Checked = header.CertProcess == "Surveillance";
                    chkCertProdExt.Checked = header.CertProcess == "Product Extension";
                    chkCertBrandExt.Checked = header.CertProcess == "Brand Extension";
                    chkCertTypeExt.Checked = header.CertProcess == "Type Extension";
                    chkCertReSampling.Checked = header.CertProcess == "Re-sampling";
                    chkCertOthers.Checked = header.CertProcess == "Others";

                    chkSys5.Checked = header.CertSystem == "System 5";
                    chkSys1b.Checked = header.CertSystem == "System 1b";
                    chkSysOthers.Checked = header.CertSystem == "Others";
                }
            }
            catch (Exception ex) { ShowAlert("Error loading header: " + ex.Message); }
        }

        private void LoadGridData(int appId)
        {
            try
            {
                var items = _bal.GetDetails(appId);
                if (items != null)
                {
                    PlanList = items;
                }
                BindGrid();
            }
            catch (Exception ex) { ShowAlert("Error loading grid: " + ex.Message); }
        }

        private void BindGrid()
        {
            gvSampling.DataSource = PlanList;
            gvSampling.DataBind();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            var list = PlanList;
            var item = new LSPro_SamplingPlanDetail_Model
            {
                No = list.Count == 0 ? 1 : list.Max(x => x.No) + 1,
                RepBrands = txtRepBrand.Text.Trim(),
                RepTypes = txtRepType.Text.Trim(),
                RepRemarks = txtRepRemarks.Text.Trim(),
                ProdBrands = txtProdBrand.Text.Trim(),
                ProdTypes = txtProdType.Text.Trim(),
                ProdRemarks = txtProdRemarks.Text.Trim(),
                TotalSample = txtTotalSample.Text.Trim(),
                TestSample = txtTestSample.Text.Trim(),
                ArchiveSample = txtArchiveSample.Text.Trim(),
                Remarks = txtRemarks.Text.Trim()
            };
            list.Add(item);
            PlanList = list;

            SaveGridToDatabase();
            ClearGridFields();
            BindGrid();
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            int idx;
            if (!int.TryParse(hfEditIndex.Value, out idx) || idx < 0) return;

            var list = PlanList;
            if (idx >= list.Count) return;

            var item = new LSPro_SamplingPlanDetail_Model
            {
                No = list[idx].No,
                RepBrands = txtRepBrand.Text.Trim(),
                RepTypes = txtRepType.Text.Trim(),
                RepRemarks = txtRepRemarks.Text.Trim(),
                ProdBrands = txtProdBrand.Text.Trim(),
                ProdTypes = txtProdType.Text.Trim(),
                ProdRemarks = txtProdRemarks.Text.Trim(),
                TotalSample = txtTotalSample.Text.Trim(),
                TestSample = txtTestSample.Text.Trim(),
                ArchiveSample = txtArchiveSample.Text.Trim(),
                Remarks = txtRemarks.Text.Trim()
            };
            list[idx] = item;
            PlanList = list;

            SaveGridToDatabase();
            ExitEditMode();
            BindGrid();
        }

        protected void btnCancelEdit_Click(object sender, EventArgs e) { ExitEditMode(); }

        protected void gvSampling_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int idx;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out idx)) return;

            var list = PlanList;
            if (e.CommandName == "DeleteRow")
            {
                list.RemoveAt(idx);
                for (int i = 0; i < list.Count; i++) list[i].No = i + 1;
                PlanList = list;
                SaveGridToDatabase();
                BindGrid();
            }
            else if (e.CommandName == "EditRow")
            {
                var item = list[idx];
                txtRepBrand.Text = item.RepBrands;
                txtRepType.Text = item.RepTypes;
                txtRepRemarks.Text = item.RepRemarks;
                txtProdBrand.Text = item.ProdBrands;
                txtProdType.Text = item.ProdTypes;
                txtProdRemarks.Text = item.ProdRemarks;
                txtTotalSample.Text = item.TotalSample;
                txtTestSample.Text = item.TestSample;
                txtArchiveSample.Text = item.ArchiveSample;
                txtRemarks.Text = item.Remarks;

                hfEditIndex.Value = idx.ToString();
                btnAdd.Visible = false;
                btnUpdate.Visible = true;
                btnCancelEdit.Visible = true;
            }
        }

        private void ClearGridFields()
        {
            txtRepBrand.Text = ""; txtRepType.Text = ""; txtRepRemarks.Text = "";
            txtProdBrand.Text = ""; txtProdType.Text = ""; txtProdRemarks.Text = "";
            txtTotalSample.Text = ""; txtTestSample.Text = ""; txtArchiveSample.Text = ""; txtRemarks.Text = "";
        }

        private void ExitEditMode()
        {
            hfEditIndex.Value = "-1";
            btnAdd.Visible = true;
            btnUpdate.Visible = false;
            btnCancelEdit.Visible = false;
            ClearGridFields();
        }

        private void SaveGridToDatabase()
        {
            try
            {
                var dbItems = PlanList.Select(x => new LSPro_SamplingPlanDetail_Model
                {
                    ApplicationId = AppId,
                    No = x.No,
                    RepBrands = x.RepBrands,
                    RepTypes = x.RepTypes,
                    RepRemarks = x.RepRemarks,
                    ProdBrands = x.ProdBrands,
                    ProdTypes = x.ProdTypes,
                    ProdRemarks = x.ProdRemarks,
                    TotalSample = x.TotalSample,
                    TestSample = x.TestSample,
                    ArchiveSample = x.ArchiveSample,
                    Remarks = x.Remarks
                }).ToList();

                _bal.SaveDetails(AppId, dbItems);
            }
            catch (Exception ex) { ShowAlert("Error saving grid: " + ex.Message); }
        }

        protected void btnSaveData_Click(object sender, EventArgs e)
        {
            try
            {
                int empId = Convert.ToInt32(Session["EmployeeIdGet"]);

                string locSampling = chkLocFactory.Checked ? "Factory" : chkLocMarket.Checked ? "Market" : chkLocPort.Checked ? "Port" : chkLocOthers.Checked ? "Others" : "";
                string certProcess = chkCertNew.Checked ? "New" : chkCertRecert.Checked ? "Re-certification" : chkCertSurveillance.Checked ? "Surveillance" : chkCertProdExt.Checked ? "Product Extension" : chkCertBrandExt.Checked ? "Brand Extension" : chkCertTypeExt.Checked ? "Type Extension" : chkCertReSampling.Checked ? "Re-sampling" : chkCertOthers.Checked ? "Others" : "";
                string certSystem = chkSys5.Checked ? "System 5" : chkSys1b.Checked ? "System 1b" : chkSysOthers.Checked ? "Others" : "";

                var header = new LSPro_SamplingPlanHeader_Model
                {
                    ApplicationId = AppId,
                    ID_Ref = txtIDRef.Text.Trim(),
                    CompanyName = txtCompanyName.Text.Trim(),
                    OfficeAddress = txtOfficeAddress.Text.Trim(),
                    FactoryAddress = txtFactoryAddress.Text.Trim(),
                    RespCompanyName = txtRespCompanyName.Text.Trim(),
                    RespCompanyAddress = txtRespCompanyAddress.Text.Trim(),
                    AssignmentLetterNo = txtAssignmentLetterNo.Text.Trim(),
                    SamplingReportNo = txtSamplingReportNo.Text.Trim(),
                    LocSampling = locSampling,
                    LocSamplingOthers = txtLocOthers.Text.Trim(),
                    CertProcess = certProcess,
                    CertProcessOthers = txtCertOthers.Text.Trim(),
                    CertSystem = certSystem,
                    CertSystemOthers = txtSysOthers.Text.Trim(),
                    Commodity = txtCommodity.Text.Trim(),
                    StandardNumber = txtStandardNumber.Text.Trim(),
                    SamplingMethod = txtSamplingMethod.Text.Trim(),
                    SamplingDate = txtSamplingDate.Text.Trim(),
                    SamplingLocations = txtSamplingLocations.Text.Trim(),
                    CreatedBy = empId
                };

                _bal.SaveHeader(header);
                SaveGridToDatabase();

                ShowMessage("Data Saved Successfully!", true);
            }
            catch (Exception ex) { ShowAlert("Error saving: " + ex.Message); }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect("LSPro_SamplingPlan.aspx?ApplicationId=" + AppId);
        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                btnSaveData_Click(sender, e);

                string templatePath = Server.MapPath("~/InputFiles/LSPRO_SamplingPlan_Template.docx");
                string outputFolder = Server.MapPath("~/GeneratedLetters/");

                if (!File.Exists(templatePath)) { ShowAlert("Template missing."); return; }
                if (!Directory.Exists(outputFolder)) Directory.CreateDirectory(outputFolder);

                string baseFileName = "LSPRO_SamplingPlan_" + AppId;
                string docxPath = Path.Combine(outputFolder, baseFileName + ".docx");
                string pdfPath = Path.Combine(outputFolder, baseFileName + ".pdf");

                byte[] templateBytes = File.ReadAllBytes(templatePath);
                byte[] processedBytes = ProcessDocument(templateBytes);
                File.WriteAllBytes(docxPath, processedBytes);

                byte[] pdfBytes = ConvertToPdf(processedBytes);
                File.WriteAllBytes(pdfPath, pdfBytes);

                string timestamp = DateTime.Now.Ticks.ToString();
                string script = $"<script>window.open('/GeneratedLetters/{baseFileName}.pdf?t={timestamp}', '_blank');</script>";
                ClientScript.RegisterStartupScript(this.GetType(), "OpenPDF", script);
            }
            catch (Exception ex) { ShowAlert("Error generating: " + ex.Message); }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            string baseFileName = "LSPRO_SamplingPlan_" + AppId;
            string pdfPath = Path.Combine(Server.MapPath("~/GeneratedLetters/"), baseFileName + ".pdf");
            if (!File.Exists(pdfPath)) { ShowAlert("Generate report first."); return; }
            string timestamp = DateTime.Now.Ticks.ToString();
            string script = $"<script>window.open('/GeneratedLetters/{baseFileName}.pdf?t={timestamp}', '_blank');</script>";
            ClientScript.RegisterStartupScript(this.GetType(), "OpenPDF", script);
        }

        private byte[] ProcessDocument(byte[] templateBytes)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                stream.Write(templateBytes, 0, templateBytes.Length);
                using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(stream, true))
                {
                    var mainPart = wordDoc.MainDocumentPart;
                    var body = mainPart.Document.Body;

                    // FIX 1: Use Wingdings characters for the Checkboxes
                    string checkedBox = "þ"; // Wingdings character for checked box
                    string emptyBox = "¨";   // Wingdings character for empty box

                    string locString = (chkLocFactory.Checked ? checkedBox : emptyBox) + " Factory   " +
                                       (chkLocMarket.Checked ? checkedBox : emptyBox) + " Market   " +
                                       (chkLocPort.Checked ? checkedBox : emptyBox) + " Port   " +
                                       (chkLocOthers.Checked ? checkedBox : emptyBox) + " Others: " + txtLocOthers.Text;

                    string certProcessString = (chkCertNew.Checked ? checkedBox : emptyBox) + " New   " +
                                               (chkCertRecert.Checked ? checkedBox : emptyBox) + " Re-certification   " +
                                               (chkCertSurveillance.Checked ? checkedBox : emptyBox) + " Surveillance   " +
                                               (chkCertProdExt.Checked ? checkedBox : emptyBox) + " Product Extension   " +
                                               (chkCertBrandExt.Checked ? checkedBox : emptyBox) + " Brand Extension   " +
                                               (chkCertTypeExt.Checked ? checkedBox : emptyBox) + " Type Extension   " +
                                               (chkCertReSampling.Checked ? checkedBox : emptyBox) + " Re-sampling   " +
                                               (chkCertOthers.Checked ? checkedBox : emptyBox) + " Others: " + txtCertOthers.Text;

                    string certSystemString = (chkSys5.Checked ? checkedBox : emptyBox) + " System 5   " +
                                              (chkSys1b.Checked ? checkedBox : emptyBox) + " System 1b   " +
                                              (chkSysOthers.Checked ? checkedBox : emptyBox) + " Others: " + txtSysOthers.Text;

                    var replacements = new Dictionary<string, string>
                    {
                        { "{ID}", txtIDRef.Text },
                        { "{CompanyName}", txtCompanyName.Text },
                        { "{OfficeAddress}", txtOfficeAddress.Text },
                        { "{FactoryAddress}", txtFactoryAddress.Text },
                        { "{RespCompanyName}", txtRespCompanyName.Text },
                        { "{RespCompanyAddress}", txtRespCompanyAddress.Text },
                        { "{AssignmentLetterNo}", txtAssignmentLetterNo.Text },
                        { "{SamplingReportNo}", txtSamplingReportNo.Text },
                        { "{LocSampling}", locString },
                        { "{CertProcess}", certProcessString },
                        { "{CertSystem}", certSystemString },
                        { "{Commodity}", txtCommodity.Text },
                        { "{StandardNumber}", txtStandardNumber.Text },
                        { "{SamplingMethod}", txtSamplingMethod.Text },
                        { "{SamplingDate}", txtSamplingDate.Text },
                        { "{SamplingLocations}", txtSamplingLocations.Text }
                    };

                    foreach (var kvp in replacements)
                        FindAndReplace(body, kvp.Key, kvp.Value);

                    // FIX 2: Call InsertTable with the specific {DataTableShow} placeholder
                    InsertTable(body, PlanList, "{DataTableShow}");

                    mainPart.Document.Save();
                }
                return stream.ToArray();
            }
        }

        private void InsertTable(Body body, List<LSPro_SamplingPlanDetail_Model> items, string placeholder)
        {
            // Find the exact paragraph where the placeholder is
            Paragraph placeholderPara = null;
            foreach (var p in body.Descendants<Paragraph>())
            {
                string text = string.Join("", p.Descendants<WordText>().Select(t => t.Text));
                if (text.Contains(placeholder)) { placeholderPara = p; break; }
            }

            // If placeholder not found in template, exit to avoid adding to bottom
            if (placeholderPara == null) return;

            // If no items, just remove the placeholder text
            if (items == null || items.Count == 0)
            {
                placeholderPara.Remove();
                return;
            }

            int[] widths = { 500, 1200, 1200, 1500, 1200, 1200, 1500, 800, 800, 800, 1200 };
            var tableGrid = new TableGrid();
            foreach (var w in widths) tableGrid.AppendChild(new GridColumn() { Width = w.ToString() });

            TableProperties tblProp = new TableProperties(
                new TableBorders(
                    new TopBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                    new BottomBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                    new LeftBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                    new RightBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                    new InsideHorizontalBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                    new InsideVerticalBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 }
                ),
                new TableLayout() { Type = TableLayoutValues.Fixed },
                new TableWidth() { Width = "5000", Type = TableWidthUnitValues.Pct }
            );

            var table = new DocumentFormat.OpenXml.Wordprocessing.Table();
            table.AppendChild(tblProp);
            table.AppendChild(tableGrid);

            RunProperties CreateRunProps(bool isBold = false)
            {
                var rp = new RunProperties(new RunFonts() { Ascii = "Calibri", HighAnsi = "Calibri", EastAsia = "Calibri" }, new FontSize() { Val = "20" });
                if (isBold) rp.AppendChild(new Bold());
                return rp;
            }

            TableRow headerRow = new TableRow();
            string[] headers = { "No", "Rep. Brand", "Rep. Type", "Rep. Remarks", "Prod. Brand", "Prod. Type", "Prod. Remarks", "Total", "Test", "Archive", "Remarks" };

            for (int i = 0; i < headers.Length; i++)
            {
                TableCell cell = new TableCell();
                cell.AppendChild(new TableCellProperties(new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = widths[i].ToString() }, new Shading { Fill = "B4C6E7" }, new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center }));
                Paragraph p = new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }));
                p.AppendChild(new Run(new WordText(headers[i])) { RunProperties = CreateRunProps(true) });
                cell.AppendChild(p);
                headerRow.AppendChild(cell);
            }
            table.AppendChild(headerRow);

            foreach (var item in items)
            {
                TableRow dataRow = new TableRow();
                TableCell CreateCell(string text, int colIndex)
                {
                    TableCell cell = new TableCell();
                    cell.AppendChild(new TableCellProperties(new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = widths[colIndex].ToString() }, new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center }));
                    Paragraph p = new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }));
                    p.AppendChild(new Run(new WordText(text ?? "")) { RunProperties = CreateRunProps() });
                    cell.AppendChild(p);
                    return cell;
                }

                dataRow.AppendChild(CreateCell(item.No.ToString(), 0));
                dataRow.AppendChild(CreateCell(item.RepBrands, 1));
                dataRow.AppendChild(CreateCell(item.RepTypes, 2));
                dataRow.AppendChild(CreateCell(item.RepRemarks, 3));
                dataRow.AppendChild(CreateCell(item.ProdBrands, 4));
                dataRow.AppendChild(CreateCell(item.ProdTypes, 5));
                dataRow.AppendChild(CreateCell(item.ProdRemarks, 6));
                dataRow.AppendChild(CreateCell(item.TotalSample, 7));
                dataRow.AppendChild(CreateCell(item.TestSample, 8));
                dataRow.AppendChild(CreateCell(item.ArchiveSample, 9));
                dataRow.AppendChild(CreateCell(item.Remarks, 10));
                table.AppendChild(dataRow);
            }

            // Insert table exactly where the placeholder was found
            var newParaForTable = new Paragraph();
            placeholderPara.InsertBeforeSelf(newParaForTable);
            newParaForTable.InsertBeforeSelf(table);

            var spaceAfterTable = new Paragraph(new Run(new WordText("")) { RunProperties = CreateRunProps() });
            placeholderPara.InsertBeforeSelf(spaceAfterTable);

            // Remove the placeholder paragraph
            placeholderPara.Remove();
        }

        private byte[] ConvertToPdf(byte[] docxBytes)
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





        private void FindAndReplace(OpenXmlElement root, string findText, string replaceText)
        {
            if (root == null || string.IsNullOrEmpty(findText)) return;

            foreach (var para in root.Descendants<Paragraph>().ToList())
            {
                string text = string.Join("", para.Descendants<WordText>().Select(t => t.Text));
                if (!text.Contains(findText)) continue;

                var runs = para.Descendants<Run>().ToList();
                if (runs.Count == 0) continue;

                Run firstRun = runs.First();
                string fullText = string.Join("", runs.Select(r => r.Descendants<WordText>().FirstOrDefault()?.Text ?? ""));
                int idx = fullText.IndexOf(findText);

                // Clear existing text in the paragraph
                foreach (var run in runs)
                {
                    var textEl = run.Descendants<WordText>().FirstOrDefault();
                    if (textEl != null) textEl.Text = "";
                }
                firstRun.RemoveAllChildren<WordText>();

                string beforeText = fullText.Substring(0, idx);
                string afterText = fullText.Substring(idx + findText.Length);

                // 1. Add text BEFORE the placeholder (Normal Font)
                if (!string.IsNullOrEmpty(beforeText))
                    firstRun.AppendChild(new WordText(beforeText) { Space = SpaceProcessingModeValues.Preserve });

                // 2. Determine if this placeholder contains checkboxes
                bool isCheckboxLine = findText == "{LocSampling}" || findText == "{CertProcess}" || findText == "{CertSystem}";

                if (isCheckboxLine)
                {
                    // Split the string by our special check mark characters "þ" and "¨"
                    // The Regex keeps the delimiters (the checkbox characters) in the array
                    string[] parts = System.Text.RegularExpressions.Regex.Split(replaceText, "([þ¨])");

                    foreach (string part in parts)
                    {
                        if (string.IsNullOrEmpty(part)) continue;

                        Run newRun = new Run();
                        WordText newText = new WordText(part) { Space = SpaceProcessingModeValues.Preserve };
                        newRun.AppendChild(newText);

                        if (part == "þ" || part == "¨")
                        {
                            // Apply Wingdings ONLY to the checkbox symbol
                            newRun.RunProperties = new RunProperties(
                                new RunFonts() { Ascii = "Wingdings", HighAnsi = "Wingdings" },
                                new FontSize() { Val = "22" } // Slightly larger for visibility
                            );
                        }
                        else
                        {
                            // Apply Normal Font to the words
                            newRun.RunProperties = new RunProperties(
                                new RunFonts() { Ascii = ReportFont, HighAnsi = ReportFont },
                                new FontSize() { Val = ReportFontSize }
                            );
                        }

                        firstRun.InsertAfterSelf(newRun);
                        firstRun = newRun;
                    }
                }
                else
                {
                    // Not a checkbox line, just replace normally
                    Run newRun = new Run(new WordText(replaceText ?? "") { Space = SpaceProcessingModeValues.Preserve })
                    {
                        RunProperties = new RunProperties(
                            new RunFonts() { Ascii = ReportFont, HighAnsi = ReportFont },
                            new FontSize() { Val = ReportFontSize }
                        )
                    };
                    firstRun.InsertAfterSelf(newRun);
                    firstRun = newRun;
                }

                // 3. Add text AFTER the placeholder (Normal Font)
                if (!string.IsNullOrEmpty(afterText))
                {
                    Run afterRun = new Run(new WordText(afterText) { Space = SpaceProcessingModeValues.Preserve })
                    {
                        RunProperties = new RunProperties(
                            new RunFonts() { Ascii = ReportFont, HighAnsi = ReportFont },
                            new FontSize() { Val = ReportFontSize })
                    };
                    firstRun.InsertAfterSelf(afterRun);
                }
            }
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
