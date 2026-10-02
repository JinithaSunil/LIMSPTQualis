using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Validation;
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
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using ZXing;
using A = DocumentFormat.OpenXml.Drawing;
using BookmarkEnd = DocumentFormat.OpenXml.Wordprocessing.BookmarkEnd;
using BookmarkStart = DocumentFormat.OpenXml.Wordprocessing.BookmarkStart;
using Break = DocumentFormat.OpenXml.Wordprocessing.Break;
using DataTable = System.Data.DataTable;
using DW = DocumentFormat.OpenXml.Drawing.Wordprocessing;
using FontSize = DocumentFormat.OpenXml.Wordprocessing.FontSize;
using Hyperlink = DocumentFormat.OpenXml.Wordprocessing.Hyperlink;
using PageSize = DocumentFormat.OpenXml.Wordprocessing.PageSize;
using PIC = DocumentFormat.OpenXml.Drawing.Pictures;
using Table = DocumentFormat.OpenXml.Wordprocessing.Table;
using TableCell = DocumentFormat.OpenXml.Wordprocessing.TableCell;
using TableRow = DocumentFormat.OpenXml.Wordprocessing.TableRow;
using WordText = DocumentFormat.OpenXml.Wordprocessing.Text;
using WP = DocumentFormat.OpenXml.Drawing.Wordprocessing;

namespace LIMS
{
    public partial class CreateReportFromTemplate_PS : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["CM"].ConnectionString;
        LIMS.DAL.CM _cm = new LIMS.DAL.CM();

        private const int DefaultPageWidthTwips = 11906;
        private const int DefaultPageHeightTwips = 16838;
        private const int DefaultMarginTwips = 1000;
        private const int A4_PAGE_WIDTH_TWIPS = 13200;
        private const int LEFT_MARGIN_TWIPS = 1000;
        private const int RIGHT_MARGIN_TWIPS = 1000;
        private const int USABLE_WIDTH_TWIPS = A4_PAGE_WIDTH_TWIPS - LEFT_MARGIN_TWIPS - RIGHT_MARGIN_TWIPS;
        private int _drawingIdCounter = 1000;

        private class PlaceholderFile
        {
            public string Placeholder { get; set; }
            public byte[] FileBytes { get; set; }
            public string FileName { get; set; }

            public static PlaceholderFile FromPath(string placeholder, string filePath)
            {
                if (string.IsNullOrWhiteSpace(filePath))
                    throw new ArgumentException("filePath is null or empty", nameof(filePath));
                if (!File.Exists(filePath))
                    throw new FileNotFoundException($"Source report not found: {filePath}", filePath);

                return new PlaceholderFile
                {
                    Placeholder = placeholder,
                    FileBytes = File.ReadAllBytes(filePath),
                    FileName = Path.GetFileName(filePath)
                };
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                string licenseKey = "Ngo9BigBOggjGyl/VkV+XU9AclRDX3xKf0x/TGpQb19xflBPallYVBYiSV9jS3hTc0RnWX5cd3FcTmBdV091XA==";
                Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(licenseKey);

                int sampleID = 0;
                string CategoryName = "";
                string path = Server.MapPath("~/Inputfiles/");
                string pathout = Server.MapPath("~/TestReport/");
                string pathOut = Server.MapPath("~/Reports/");

                if (Request.QueryString["s"] != null && Request.QueryString["c"] != null)
                {
                    sampleID = Convert.ToInt32(Request.QueryString["s"]);
                    ViewState["SampleIDGet"] = sampleID;
                    CategoryName = Request.QueryString["c"].ToString();
                }

                string s = "", c = "", t = "";
                if (Request.QueryString["s"] != null) s = Request.QueryString["s"].ToString();
                _cm.sampleId = Convert.ToInt32(s);
                if (Request.QueryString["c"] != null) c = Request.QueryString["c"].ToString();
                if (Request.QueryString["t"] != null) t = Request.QueryString["t"].ToString();

                int ID = Convert.ToInt32(s);
                string SampleUID = "";
                DataTable dt = _cm.getSampleUID(ID);

                if (dt.Rows.Count > 0)
                {
                    SampleUID = dt.Rows[0]["SampleID"].ToString();
                    GenerateQR(SampleUID);
                }

                int cloneCRFSampleID = 0;
                string templatePath = "";
                string recordName = "";

                DataTable dtCloneCRFSampleIDGet = _cm.CRFSampleDetails_PS(ID);
                if (dtCloneCRFSampleIDGet == null || dtCloneCRFSampleIDGet.Rows.Count == 0)
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('No Records Found.'); setTimeout(function() { window.location = 'GenerateReport.aspx'; }, 10);</script>");
                    return;
                }
                else
                {
                    recordName = dtCloneCRFSampleIDGet.Rows[0]["ReportName"].ToString();
                }

                DataTable dt1 = _cm.getReportQuery_PS(recordName);
                if (dt1.Rows.Count > 0)
                {
                    string template = dt1.Rows[0]["Template"].ToString();
                    templatePath = Path.Combine(path, template);

                    try
                    {
                        if (Directory.Exists(path))
                        {
                            string[] allTemplates = Directory.GetFiles(path, "*.docx");
                            Debug.WriteLine($"All templates in Inputfiles ({allTemplates.Length} files):");
                            foreach (var file in allTemplates)
                            {
                                Debug.WriteLine($"  - {Path.GetFileName(file)}");
                            }
                        }
                        else
                        {
                            Debug.WriteLine($"Inputfiles directory does not exist: {path}");
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Error listing templates: {ex.Message}");
                    }
                }

                if (!File.Exists(templatePath))
                    throw new FileNotFoundException($"Template not found: {templatePath}");

                // -------- Step 1: collect ALL report paths --------
                var reportTriples = new List<Tuple<int, string>>();
                foreach (DataRow row in dtCloneCRFSampleIDGet.Rows)
                {
                    if (cloneCRFSampleID == 0)
                        cloneCRFSampleID = Convert.ToInt32(row["CloneCRFSampleID"]);

                    int reportID = Convert.ToInt32(row["ReportID"]);
                    if (reportTriples.Any(x => x.Item1 == reportID))
                        continue;

                    string sampleUid = "SID=" + ID + "_RPID=" + reportID;
                    if (!Directory.Exists(pathOut))
                        Directory.CreateDirectory(pathOut);

                    string reportPath = Path.Combine(pathOut, "TestReport-" + sampleUid + ".docx");
                    reportTriples.Add(Tuple.Create(reportID, reportPath));
                }

                if (reportTriples.Count == 0)
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('No Records Found.'); setTimeout(function() { window.location = 'GenerateReport.aspx'; }, 10);</script>");
                    return;
                }

                // -------- Step 2: build list of DOCX sources --------
                var files = new List<PlaceholderFile>();
                foreach (var triple in reportTriples)
                {
                    if (!File.Exists(triple.Item2))
                        continue;

                    files.Add(PlaceholderFile.FromPath("{TestingAndMeasurement}", triple.Item2));
                }

                if (files.Count == 0)
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('None of the generated report files were found on disk.'); </script>");
                    return;
                }

                // -------- Step 3: merge DOCX sources into ONE docx --------
                byte[] mergedBytes;
                try
                {
                    mergedBytes = GenerateMergedDocument(files, templatePath);
                }
                catch (Exception exMerge)
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Merge failed: " + exMerge.Message.Replace("'", "\\'") + "'); </script>");
                    return;
                }

                // -------- Step 4: FIT + CENTER every table in the merged DOCX --------
                mergedBytes = FitAndCenterAllTables(mergedBytes, USABLE_WIDTH_TWIPS);

                // -------- Step 6: gather EA details --------
                DataTable EAdetails = _cm.EA_DetailsGet(sampleID);
                if (EAdetails == null || EAdetails.Rows.Count == 0)
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Record Not Found!');</script>");
                    return;
                }

                // -------- Step 7: process MERGED bytes --------
                byte[] processedBytes = ProcessDocument(mergedBytes, ID, sampleID, SampleUID, EAdetails.Rows[0]);
                string uniqueFileName = SampleUID;
                string outputDocxPath = pathout + "TestReport-" + uniqueFileName + ".docx";
                string outputPdfPath = pathout + "TestReport-" + uniqueFileName + ".pdf";

                string directory = Path.GetDirectoryName(outputPdfPath);
                if (!Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                // Writes validate-<SampleUID>.log next to the report. Remove once the docx opens cleanly.
                ValidateDocx(processedBytes, pathout + "validate-" + uniqueFileName + ".log");

                File.WriteAllBytes(outputDocxPath, processedBytes);

                byte[] finalPdfBytes = ConvertDocxToPdfSyncfusion(processedBytes);
                File.WriteAllBytes(outputPdfPath, finalPdfBytes);

                Response.Clear();
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-disposition", "inline; filename=TestReport-" + uniqueFileName + ".pdf");
                Response.TransmitFile(outputPdfPath);
                Response.Flush();
                Response.End();
            }
            catch (System.Threading.ThreadAbortException)
            {
                // Response.End() throws this by design; not an error.
            }
            catch (Exception ex)
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Error: " + ex.Message.Replace("'", "\\'") + "'); </script>");
            }
        }

        #region Validation (diagnostic)

        private void ValidateDocx(byte[] docxBytes, string logPath)
        {
            var sb = new StringBuilder();
            try
            {
                using (var ms = new MemoryStream(docxBytes))
                using (var doc = WordprocessingDocument.Open(ms, false))
                {
                    var validator = new OpenXmlValidator(FileFormatVersions.Office2010);
                    foreach (var err in validator.Validate(doc))
                    {
                        sb.AppendLine("Desc : " + err.Description);
                        sb.AppendLine("Path : " + err.Path?.XPath);
                        sb.AppendLine("Part : " + err.Part?.Uri);
                        sb.AppendLine("Node : " + err.Node?.LocalName);
                        sb.AppendLine("----");
                    }
                }
                File.WriteAllText(logPath, sb.Length == 0 ? "No validation errors." : sb.ToString());
            }
            catch (Exception ex)
            {
                try { File.WriteAllText(logPath, "Validator failed: " + ex); } catch { }
            }
        }

        #endregion

        #region Schema-order / integrity helpers

        private static readonly string[] TblPrOrder =
        {
            "tblStyle","tblpPr","tblOverlap","bidiVisual","tblStyleRowBandSize","tblStyleColBandSize",
            "tblW","jc","tblCellSpacing","tblInd","tblBorders","shd","tblLayout","tblCellMar","tblLook",
            "tblCaption","tblDescription","tblPrChange"
        };

        private static readonly string[] TcPrOrder =
        {
            "cnfStyle","tcW","gridSpan","hMerge","vMerge","tcBorders","shd","noWrap","tcMar",
            "textDirection","tcFitText","vAlign","hideMark","headers","cellIns","cellDel","cellMerge","tcPrChange"
        };

        private static void SortChildrenBySchema(OpenXmlElement parent, string[] order)
        {
            var children = parent.ChildElements.ToList();
            var sorted = children
                .Select((c, i) => new { c, i, k = Array.IndexOf(order, c.LocalName) })
                .OrderBy(x => x.k < 0 ? int.MaxValue : x.k)
                .ThenBy(x => x.i)
                .Select(x => x.c)
                .ToList();

            foreach (var c in children) c.Remove();
            foreach (var c in sorted) parent.AppendChild(c);
        }

        /// <summary>A table cell must always end with a paragraph.</summary>
        private static void EnsureCellEndsWithParagraph(OpenXmlElement container)
        {
            var cell = container as TableCell;
            if (cell == null) return;
            if (!(cell.LastChild is Paragraph))
                cell.AppendChild(new Paragraph());
        }

        /// <summary>Makes every wp:docPr id unique (cloned drawings keep their source ids).</summary>
        private void RenumberDrawingIds(WordprocessingDocument doc)
        {
            uint next = 1;
            var main = doc.MainDocumentPart;
            if (main == null) return;

            foreach (var dp in main.Document.Body.Descendants<DW.DocProperties>())
                dp.Id = next++;

            foreach (var h in main.HeaderParts)
                if (h.Header != null)
                    foreach (var dp in h.Header.Descendants<DW.DocProperties>()) dp.Id = next++;

            foreach (var f in main.FooterParts)
                if (f.Footer != null)
                    foreach (var dp in f.Footer.Descendants<DW.DocProperties>()) dp.Id = next++;
        }

        #endregion

        private byte[] ProcessDocument(byte[] inputBytes, int ID, int sampleID, string SampleUID, DataRow eaRow)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                stream.Write(inputBytes, 0, inputBytes.Length);
                using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(stream, true))
                {
                    string qrImagePath = Server.MapPath("~/TestReport/" + SampleUID + ".png");
                    InsertSingleImageOpenXML(wordDoc, "{QR_Code}", qrImagePath, 1.0, 1.0);

                    FindAndReplaceOpenXML(wordDoc, "{WorkOrederNumber}", GetSafeValue(eaRow, "WorkorderNumber"));
                    FindAndReplaceOpenXML(wordDoc, "{ReportNumber}", GetSafeValue(eaRow, "TestReportNo"));
                    FindAndReplaceOpenXML(wordDoc, "{RequestNo}", GetSafeValue(eaRow, "RequestNo"));

                    FindAndReplaceOpenXML(wordDoc, "{ClientName}", GetSafeValue(eaRow, "Attention"));
                    FindAndReplaceOpenXML(wordDoc, "{ClientAddress}", GetSafeValue(eaRow, "Address"));
                    FindAndReplaceOpenXML(wordDoc, "{CompanyName}", GetSafeValue(eaRow, "Applicant"));
                    FindAndReplaceOpenXML(wordDoc, "{CompanyAddress}", GetSafeValue(eaRow, "Address"));
                    FindAndReplaceOpenXML(wordDoc, "{ManufacturerName}", GetSafeValue(eaRow, "FactoryName"));
                    FindAndReplaceOpenXML(wordDoc, "{ManufacturerAddress}", GetSafeValue(eaRow, "FactoryAddress"));
                    FindAndReplaceOpenXML(wordDoc, "{LetterNumber}", GetSafeValue(eaRow, "LotNumber"));

                    FindAndReplaceOpenXML(wordDoc, "{ProductName}", GetSafeValue(eaRow, "ProductName"));
                    FindAndReplaceOpenXML(wordDoc, "{ProductBrand}", GetSafeValue(eaRow, "BrandProduct"));
                    FindAndReplaceOpenXML(wordDoc, "{ProductType}", GetSafeValue(eaRow, "MaterialType"));
                    FindAndReplaceOpenXML(wordDoc, "{ProductSpecification}", GetSafeValue(eaRow, "ProductSpecification"));
                    FindAndReplaceOpenXML(wordDoc, "{ProductColor}", GetSafeValue(eaRow, "Color"));
                    FindAndReplaceOpenXML(wordDoc, "{ProductSerialNumber}", GetSafeValue(eaRow, "ProductSerialNo"));
                    FindAndReplaceOpenXML(wordDoc, "{ProductQuantity}", GetSafeValue(eaRow, "ProductQuantity"));

                    FindAndReplaceOpenXML(wordDoc, "{ProductReceptionDate}", GetSafeDate(eaRow, "IssueDate"));
                    FindAndReplaceOpenXML(wordDoc, "{DateOfTesting}", GetSafeDate(eaRow, "TestPeriod"));

                    FindAndReplaceOpenXML(wordDoc, "{TestReportNumber}", GetSafeValue(eaRow, "TestReportNo"));
                    FindAndReplaceOpenXML(wordDoc, "{TestReportNo}", GetSafeValue(eaRow, "TestReportNo"));
                    FindAndReplaceOpenXML(wordDoc, "{DocNo}", "TSQ-LAB-QAF-086");

                    FindAndReplaceOpenXML(wordDoc, "{Rating}", GetSafeValue(eaRow, "Ranking"));
                    FindAndReplaceOpenXML(wordDoc, "{Rating1}", GetSafeValue(eaRow, "Ranking"));
                    FindAndReplaceOpenXML(wordDoc, "{TestMethod}", GetSafeValue(eaRow, "TestMethod"));
                    FindAndReplaceOpenXML(wordDoc, "{TestCategory}", GetSafeValue(eaRow, "TestCategory"));

                    FindAndReplaceOpenXML(wordDoc, "{LabHeadName}", GetSafeValue(eaRow, "LabHeadName"));
                    FindAndReplaceOpenXML(wordDoc, "{TestSummary}", GetSafeValue(eaRow, "TestSummary"));
                    FindAndReplaceOpenXML(wordDoc, "{TestData}", GetSafeValue(eaRow, "TestData"));

                    FindAndReplaceOpenXML(wordDoc, "{SampleReceivedDate}", GetSafeDate(eaRow, "TestSample"));
                    FindAndReplaceOpenXML(wordDoc, "{StandardName}", GetSafeValue(eaRow, "StandardName"));

                    FindAndReplaceOpenXML(wordDoc, "{CountryOfOrigin}", GetSafeValue(eaRow, "CountryOrigin"));
                    FindAndReplaceOpenXML(wordDoc, "{CountryOfDestination}", GetSafeValue(eaRow, "CountryDestination"));
                    FindAndReplaceOpenXML(wordDoc, "{Remarks}", GetSafeValue(eaRow, "Remarks1"));
                    FindAndReplaceOpenXML(wordDoc, "{TypeNumber}", GetSafeValue(eaRow, "TypeNumber"));

                    DataTable dt3 = _cm.getLEDdetailsForImages(ID);
                    List<Tuple<string, string>> imageData = new List<Tuple<string, string>>();
                    if (dt3 != null)
                    {
                        foreach (DataRow row in dt3.Rows)
                        {
                            string imageFileName = row["filename"].ToString().Trim();
                            string imageName = row["SampleText"].ToString();
                            if (!string.IsNullOrEmpty(imageFileName))
                            {
                                string fullImagePath = Server.MapPath("~/SampleImages/") + imageFileName;
                                if (File.Exists(fullImagePath))
                                    imageData.Add(Tuple.Create(fullImagePath, imageName));
                            }
                        }
                    }
                    InsertGalleryImagesOpenXML(wordDoc, "{images}", imageData);

                    int departmentId = 3006;
                    List<string> equipmentNames = new List<string>();
                    DataTable dtEquipment = GetEquipmentNamesDepartmentWise(departmentId);
                    if (dtEquipment != null && dtEquipment.Rows.Count > 0)
                    {
                        equipmentNames = dtEquipment.AsEnumerable()
                            .Select(row => row["Equipment"].ToString())
                            .ToList();
                    }
                    /* CreateReportTableEquipmentsOpenXML(wordDoc, "{MeasuringEquipment}", equipmentNames); */

                    CleanupUnresolvedPlaceholders(wordDoc);

                    // Final pass: fit + center every table (also re-sorts tblPr/tcPr into schema order)
                    FitAndCenterAllTablesInDocument(wordDoc, USABLE_WIDTH_TWIPS);

                    // Unique wp:docPr ids across the whole document
                    RenumberDrawingIds(wordDoc);

                    wordDoc.MainDocumentPart.Document.Save();
                }
                return stream.ToArray();
            }
        }

        private byte[] FitAndCenterAllTables(byte[] docxBytes, int targetUsableWidthTwips)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                stream.Write(docxBytes, 0, docxBytes.Length);
                stream.Position = 0;

                using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(stream, true))
                {
                    FitAndCenterAllTablesInDocument(wordDoc, targetUsableWidthTwips);
                    wordDoc.MainDocumentPart.Document.Save();
                }

                return stream.ToArray();
            }
        }

        private void FitAndCenterAllTablesInDocument(WordprocessingDocument doc, int targetUsableWidthTwips)
        {
            var mainPart = doc.MainDocumentPart;
            if (mainPart == null) return;

            FitAndCenterTablesInElement(mainPart.Document.Body, targetUsableWidthTwips);

            foreach (var headerPart in mainPart.HeaderParts)
                if (headerPart.Header != null)
                    FitAndCenterTablesInElement(headerPart.Header, targetUsableWidthTwips);

            foreach (var footerPart in mainPart.FooterParts)
                if (footerPart.Footer != null)
                    FitAndCenterTablesInElement(footerPart.Footer, targetUsableWidthTwips);
        }

        private void FitAndCenterTablesInElement(OpenXmlElement element, int targetUsableWidthTwips)
        {
            foreach (var table in element.Descendants<Table>().ToList())
                FitAndCenterTable(table, targetUsableWidthTwips);
        }

        private void FitAndCenterTable(Table table, int targetUsableWidthTwips)
        {
            var tblPr = table.GetFirstChild<TableProperties>();
            if (tblPr == null)
            {
                tblPr = new TableProperties();
                table.InsertAt(tblPr, 0);
            }

            // 1. Remove left indent
            tblPr.GetFirstChild<TableIndentation>()?.Remove();

            // 2. Determine current width
            var tblW = tblPr.GetFirstChild<TableWidth>();
            long currentWidthTwips = 0;

            if (tblW != null && tblW.Type != null && tblW.Type.Value == TableWidthUnitValues.Dxa
                && long.TryParse(tblW.Width?.Value, out long explicitWidth) && explicitWidth > 0)
            {
                currentWidthTwips = explicitWidth;
            }
            else
            {
                var gridCols = table.Elements<TableGrid>().FirstOrDefault();
                if (gridCols != null)
                {
                    foreach (var col in gridCols.Elements<GridColumn>())
                    {
                        if (col.Width != null && long.TryParse(col.Width.Value, out long w))
                            currentWidthTwips += w;
                    }
                }
            }

            if (currentWidthTwips > 0 && currentWidthTwips > targetUsableWidthTwips)
            {
                // 3. Rescale to fit
                double scale = (double)targetUsableWidthTwips / currentWidthTwips;

                if (tblW == null)
                {
                    tblW = new TableWidth();
                    tblPr.AppendChild(tblW);
                }
                tblW.Width = targetUsableWidthTwips.ToString();
                tblW.Type = TableWidthUnitValues.Dxa;

                var grid = table.Elements<TableGrid>().FirstOrDefault();
                if (grid != null)
                {
                    foreach (var col in grid.Elements<GridColumn>())
                    {
                        if (col.Width != null && long.TryParse(col.Width.Value, out long w))
                            col.Width = ((long)Math.Round(w * scale)).ToString();
                    }
                }

                foreach (var row in table.Elements<TableRow>())
                {
                    foreach (var cell in row.Elements<TableCell>())
                    {
                        var tcPr = cell.GetFirstChild<TableCellProperties>();
                        if (tcPr == null) continue;
                        var tcW = tcPr.GetFirstChild<TableCellWidth>();
                        if (tcW?.Width == null) continue;
                        if (!long.TryParse(tcW.Width.Value, out long cw) || cw <= 0) continue;
                        tcW.Width = ((long)Math.Round(cw * scale)).ToString();
                    }
                }

                var tblLayout = tblPr.GetFirstChild<TableLayout>();
                if (tblLayout == null)
                {
                    tblLayout = new TableLayout();
                    tblPr.AppendChild(tblLayout);
                }
                tblLayout.Type = TableLayoutValues.Fixed;
            }
            else if (currentWidthTwips > 0)
            {
                var tblLayout = tblPr.GetFirstChild<TableLayout>();
                if (tblLayout == null)
                {
                    tblLayout = new TableLayout();
                    tblPr.AppendChild(tblLayout);
                }
                if (tblLayout.Type == null)
                    tblLayout.Type = TableLayoutValues.Fixed;
            }

            // 4. Center it
            var jc = tblPr.GetFirstChild<TableJustification>();
            if (jc == null)
            {
                jc = new TableJustification();
                tblPr.AppendChild(jc);
            }
            jc.Val = TableRowAlignmentValues.Center;

            // 5. Put tblPr children back into schema order (Word rejects wrong order)
            SortChildrenBySchema(tblPr, TblPrOrder);

            // 6. Same for every cell's tcPr
            foreach (var tcPr in table.Elements<TableRow>()
                                      .SelectMany(r => r.Elements<TableCell>())
                                      .Select(c => c.GetFirstChild<TableCellProperties>())
                                      .Where(p => p != null)
                                      .ToList())
            {
                SortChildrenBySchema(tcPr, TcPrOrder);
            }
        }

        private byte[] GenerateMergedDocument(List<PlaceholderFile> files, string templatePath)
        {
            var log = new StringBuilder();
            log.AppendLine($"=== GenerateMergedDocument @ {DateTime.Now:O} ===");
            log.AppendLine($"Template: {templatePath}");
            log.AppendLine($"File count: {files?.Count ?? 0}");

            if (files == null || files.Count == 0)
                throw new ArgumentException("No source files supplied.", nameof(files));

            byte[] templateBytes = File.ReadAllBytes(templatePath);

            var sourceStreams = new List<MemoryStream>();
            var sourceDocs = new List<WordprocessingDocument>();

            try
            {
                foreach (var file in files)
                {
                    var ms = new MemoryStream(file.FileBytes);
                    sourceStreams.Add(ms);
                    sourceDocs.Add(WordprocessingDocument.Open(ms, false));
                }

                using (MemoryStream targetStream = new MemoryStream())
                {
                    targetStream.Write(templateBytes, 0, templateBytes.Length);

                    using (WordprocessingDocument targetDoc = WordprocessingDocument.Open(targetStream, true))
                    {
                        var targetMainPart = targetDoc.MainDocumentPart;
                        var targetBody = targetMainPart.Document.Body;

                        Paragraph placeholderParagraph = FindParagraphContaining(targetBody, files[0].Placeholder);
                        if (placeholderParagraph == null)
                        {
                            log.AppendLine($"ERROR: placeholder '{files[0].Placeholder}' NOT found.");
                            File.WriteAllText(Server.MapPath("~/TestReport/merge-debug.log"), log.ToString());
                            throw new Exception($"Placeholder '{files[0].Placeholder}' not found in the template.");
                        }

                        log.AppendLine("Placeholder found.");
                        var placeholderParent = placeholderParagraph.Parent;
                        OpenXmlElement insertAfter = placeholderParagraph;

                        for (int i = 0; i < files.Count; i++)
                        {
                            var file = files[i];
                            var sourceDoc = sourceDocs[i];

                            var pages = SplitBodyIntoPages(sourceDoc.MainDocumentPart.Document.Body);
                            log.AppendLine($"Source[{i}] {file.FileName}: pages = {pages.Count}");

                            if (pages.Count == 0) { log.AppendLine("  -> SKIP."); continue; }

                            int startPage, endPageInclusive;
                            if (pages.Count >= 3)
                            {
                                startPage = 1;
                                endPageInclusive = pages.Count - 2;
                            }
                            else
                            {
                                startPage = 0;
                                endPageInclusive = pages.Count - 1;
                            }

                            log.AppendLine($"  -> taking pages {startPage + 1}..{endPageInclusive + 1}");

                            if (i > 0)
                            {
                                Paragraph pageBreakPara = new Paragraph(
                                    new Run(new Break { Type = BreakValues.Page }));
                                insertAfter.InsertAfterSelf(pageBreakPara);
                                insertAfter = pageBreakPara;
                            }

                            int inserted = 0;
                            for (int pageIndex = startPage; pageIndex <= endPageInclusive; pageIndex++)
                            {
                                foreach (var element in pages[pageIndex])
                                {
                                    OpenXmlElement cloned = element.CloneNode(true);

                                    // Strip cloned section properties (they'd change layout mid-doc)
                                    foreach (var sectPr in cloned.Descendants<SectionProperties>().ToList())
                                        sectPr.Remove();

                                    // Strip header/footer references (relationships won't resolve)
                                    foreach (var hdr in cloned.Descendants<HeaderReference>().ToList())
                                        hdr.Remove();
                                    foreach (var ftr in cloned.Descendants<FooterReference>().ToList())
                                        ftr.Remove();

                                    // Unwrap mc:AlternateContent, drop bookmarks/comments/footnote refs, paraIds
                                    SanitizeClonedElement(cloned);

                                    // Remap images / VML images / hyperlinks
                                    RemapImageRelationships(cloned, sourceDoc.MainDocumentPart, targetMainPart);

                                    // Remove anything still pointing at a relationship the target doesn't have
                                    RemoveDanglingRelationships(cloned, targetMainPart);

                                    insertAfter.InsertAfterSelf(cloned);
                                    insertAfter = cloned;
                                    inserted++;
                                }
                            }
                            log.AppendLine($"  -> inserted {inserted} elements.");
                        }

                        placeholderParagraph.Remove();
                        log.AppendLine("Placeholder removed.");

                        // If the placeholder lived in a table cell, the cell must still end with a paragraph
                        EnsureCellEndsWithParagraph(placeholderParent);

                        RenumberDrawingIds(targetDoc);
                        targetMainPart.Document.Save();
                    }

                    File.WriteAllText(Server.MapPath("~/TestReport/merge-debug.log"), log.ToString());
                    return targetStream.ToArray();
                }
            }
            finally
            {
                foreach (var doc in sourceDocs) doc.Dispose();
                foreach (var ms in sourceStreams) ms.Dispose();
            }
        }

        #region Page splitting (explicit breaks + heuristic fallback)

        private List<List<OpenXmlElement>> SplitBodyIntoPages(Body body)
        {
            var (usableWidthTwips, usableHeightTwips) = GetUsablePageDimensions(body);

            var pages = new List<List<OpenXmlElement>>();
            var currentPage = new List<OpenXmlElement>();
            double currentHeightTwips = 0;

            foreach (var element in body.Elements().ToList())
            {
                if (element is SectionProperties) continue;

                bool forcedBreakBefore = ParagraphHasPageBreakBefore(element);
                if (forcedBreakBefore && currentPage.Count > 0)
                {
                    pages.Add(currentPage);
                    currentPage = new List<OpenXmlElement>();
                    currentHeightTwips = 0;
                }

                double elementHeight = EstimateElementHeightTwips(element, usableWidthTwips);

                if (currentPage.Count > 0 &&
                    currentHeightTwips + elementHeight > usableHeightTwips &&
                    elementHeight <= usableHeightTwips)
                {
                    pages.Add(currentPage);
                    currentPage = new List<OpenXmlElement>();
                    currentHeightTwips = 0;
                }

                currentPage.Add(element);
                currentHeightTwips += elementHeight;

                if (ParagraphEndsWithPageBreak(element))
                {
                    pages.Add(currentPage);
                    currentPage = new List<OpenXmlElement>();
                    currentHeightTwips = 0;
                }
            }

            if (currentPage.Count > 0) pages.Add(currentPage);
            if (pages.Count == 0) pages.Add(new List<OpenXmlElement>());

            return pages;
        }

        private (int widthTwips, int heightTwips) GetUsablePageDimensions(Body body)
        {
            var sectPr = body.Elements<SectionProperties>().FirstOrDefault();

            int pageWidth = DefaultPageWidthTwips;
            int pageHeight = DefaultPageHeightTwips;
            int marginLeft = DefaultMarginTwips, marginRight = DefaultMarginTwips;
            int marginTop = DefaultMarginTwips, marginBottom = DefaultMarginTwips;

            if (sectPr != null)
            {
                var pgSz = sectPr.GetFirstChild<PageSize>();
                if (pgSz?.Width != null) pageWidth = (int)pgSz.Width.Value;
                if (pgSz?.Height != null) pageHeight = (int)pgSz.Height.Value;

                var pgMar = sectPr.GetFirstChild<PageMargin>();
                if (pgMar != null)
                {
                    if (pgMar.Left != null) marginLeft = (int)pgMar.Left.Value;
                    if (pgMar.Right != null) marginRight = (int)pgMar.Right.Value;
                    if (pgMar.Top != null) marginTop = (int)pgMar.Top.Value;
                    if (pgMar.Bottom != null) marginBottom = (int)pgMar.Bottom.Value;
                }
            }

            int usableWidth = Math.Max(1000, pageWidth - marginLeft - marginRight);
            int usableHeight = Math.Max(1000, pageHeight - marginTop - marginBottom);
            return (usableWidth, usableHeight);
        }

        private double EstimateElementHeightTwips(OpenXmlElement element, int usableWidthTwips)
        {
            if (element is Paragraph paragraph) return EstimateParagraphHeightTwips(paragraph, usableWidthTwips);
            if (element is Table table) return EstimateTableHeightTwips(table, usableWidthTwips);
            return 0;
        }

        private double EstimateParagraphHeightTwips(Paragraph paragraph, int usableWidthTwips)
        {
            const double LineSpacingFactor = 1.20;
            const double AvgCharWidthFactor = 0.50;
            const int DefaultFontSizeHalfPoints = 22;

            int fontSizeHalfPoints = DefaultFontSizeHalfPoints;
            var sizes = paragraph.Descendants<RunProperties>()
                .Select(rp => rp.GetFirstChild<FontSize>())
                .Where(fs => fs?.Val != null)
                .Select(fs => int.TryParse(fs.Val.Value, out int v) ? v : DefaultFontSizeHalfPoints)
                .ToList();
            if (sizes.Count > 0) fontSizeHalfPoints = (int)sizes.Average();

            double fontSizeTwips = fontSizeHalfPoints * 10.0;
            double lineHeightTwips = fontSizeTwips * LineSpacingFactor;
            double avgCharWidthTwips = Math.Max(1, fontSizeTwips * AvgCharWidthFactor);
            double charsPerLine = Math.Max(1, usableWidthTwips / avgCharWidthTwips);

            string text = GetParagraphFullText(paragraph);
            int totalLines = Math.Max(1, (int)Math.Ceiling(text.Length / charsPerLine));

            double spacingBefore = 0, spacingAfter = 0;
            var spacing = paragraph.ParagraphProperties?.SpacingBetweenLines;
            if (spacing != null)
            {
                if (spacing.Before != null && int.TryParse(spacing.Before.Value, out int before))
                    spacingBefore = before;
                if (spacing.After != null && int.TryParse(spacing.After.Value, out int after))
                    spacingAfter = after;
            }

            double inlineImageHeight = 0;
            foreach (var extent in paragraph.Descendants<WP.Extent>())
                if (extent.Cy != null && extent.Cy.HasValue)
                    inlineImageHeight += extent.Cy.Value / 914400.0 * 1440.0;

            return (totalLines * lineHeightTwips) + spacingBefore + spacingAfter + inlineImageHeight;
        }

        private double EstimateTableHeightTwips(Table table, int usableWidthTwips)
        {
            const int TableRowPaddingTwips = 60;
            double total = 0;

            foreach (var row in table.Elements<TableRow>())
            {
                var trHeight = row.TableRowProperties?.GetFirstChild<TableRowHeight>();
                if (trHeight?.Val != null && trHeight.HeightType != null &&
                    trHeight.HeightType.Value != HeightRuleValues.Auto)
                {
                    total += trHeight.Val.Value + TableRowPaddingTwips;
                    continue;
                }

                int cellCount = Math.Max(1, row.Elements<TableCell>().Count());
                int approxCellWidth = Math.Max(500, usableWidthTwips / cellCount);

                double tallestCellHeight = 0;
                foreach (var cell in row.Elements<TableCell>())
                {
                    var gridSpan = cell.TableCellProperties?.GetFirstChild<GridSpan>();
                    int span = gridSpan?.Val != null ? gridSpan.Val.Value : 1;
                    int cellWidth = approxCellWidth * Math.Max(1, span);

                    double cellHeight = 0;
                    foreach (var para in cell.Elements<Paragraph>())
                        cellHeight += EstimateParagraphHeightTwips(para, cellWidth);

                    if (cellHeight > tallestCellHeight) tallestCellHeight = cellHeight;
                }

                total += tallestCellHeight + TableRowPaddingTwips;
            }

            return total;
        }

        private bool ParagraphHasPageBreakBefore(OpenXmlElement element)
        {
            var paragraph = element as Paragraph;
            return paragraph?.ParagraphProperties?.GetFirstChild<PageBreakBefore>() != null;
        }

        private bool ParagraphEndsWithPageBreak(OpenXmlElement element)
        {
            var paragraph = element as Paragraph;
            if (paragraph == null) return false;

            bool hasManualBreak = paragraph.Descendants<Break>()
                .Any(b => b.Type != null && b.Type.Value == BreakValues.Page);
            bool hasLastRenderedBreak = paragraph.Descendants<LastRenderedPageBreak>().Any();
            bool hasSectionBreak = paragraph.ParagraphProperties?.GetFirstChild<SectionProperties>() != null;

            return hasManualBreak || hasLastRenderedBreak || hasSectionBreak;
        }

        #endregion

        #region Clone sanitizing

        /// <summary>
        /// Cloned content from another package can carry things that only make sense
        /// inside that package. Word reports them all as "unspecified error" in document.xml.
        /// </summary>
        private void SanitizeClonedElement(OpenXmlElement root)
        {
            // 1. mc:AlternateContent: its Requires="wps" etc. needs prefixes declared on the
            //    root element, which the template does not have. Unwrap it (Fallback first).
            foreach (var ac in root.Descendants<AlternateContent>().ToList())
            {
                var parent = ac.Parent;
                if (parent == null) continue;

                OpenXmlElement source = (OpenXmlElement)ac.GetFirstChild<AlternateContentFallback>()
                                        ?? ac.GetFirstChild<AlternateContentChoice>();
                if (source != null)
                {
                    foreach (var child in source.ChildElements.ToList())
                    {
                        child.Remove();
                        parent.InsertBefore(child, ac);
                    }
                }
                ac.Remove();
            }

            // 2. Bookmarks, comments, footnote/endnote references point at ids that don't exist
            //    (or collide) in the template.
            foreach (var el in root.Descendants<BookmarkStart>().Cast<OpenXmlElement>().ToList()) el.Remove();
            foreach (var el in root.Descendants<BookmarkEnd>().Cast<OpenXmlElement>().ToList()) el.Remove();
            foreach (var el in root.Descendants<CommentRangeStart>().Cast<OpenXmlElement>().ToList()) el.Remove();
            foreach (var el in root.Descendants<CommentRangeEnd>().Cast<OpenXmlElement>().ToList()) el.Remove();
            foreach (var el in root.Descendants<CommentReference>().Cast<OpenXmlElement>().ToList()) el.Remove();
            foreach (var el in root.Descendants<FootnoteReference>().Cast<OpenXmlElement>().ToList()) el.Remove();
            foreach (var el in root.Descendants<EndnoteReference>().Cast<OpenXmlElement>().ToList()) el.Remove();

            // 3. Duplicate w14:paraId / w14:textId across merged sources
            const string w14 = "http://schemas.microsoft.com/office/word/2010/wordml";
            var paras = root.Descendants<Paragraph>().ToList();
            if (root is Paragraph rp) paras.Add(rp);
            foreach (var p in paras)
            {
                p.RemoveAttribute("paraId", w14);
                p.RemoveAttribute("textId", w14);
            }
        }

        /// <summary>
        /// Removes (the run containing) any element whose r:id / r:embed / r:link / r:dm ...
        /// attribute doesn't resolve in the target part: charts, OLE objects, SmartArt, etc.
        /// </summary>
        private void RemoveDanglingRelationships(OpenXmlElement root, MainDocumentPart targetPart)
        {
            const string rNs = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

            var valid = new HashSet<string>();
            foreach (var p in targetPart.Parts) valid.Add(p.RelationshipId);
            foreach (var r in targetPart.HyperlinkRelationships) valid.Add(r.Id);
            foreach (var r in targetPart.ExternalRelationships) valid.Add(r.Id);

            foreach (var el in root.Descendants().ToList())
            {
                bool bad = false;
                foreach (var attr in el.GetAttributes())
                {
                    if (attr.NamespaceUri == rNs &&
                        !string.IsNullOrEmpty(attr.Value) &&
                        !valid.Contains(attr.Value))
                    {
                        bad = true;
                        break;
                    }
                }
                if (!bad) continue;

                OpenXmlElement victim = el.Ancestors<Run>().FirstOrDefault() ?? el;
                if (victim.Parent != null)
                {
                    Debug.WriteLine($"Removed unsupported element <{el.LocalName}> with dangling relationship.");
                    victim.Remove();
                }
            }
        }

        #endregion

        #region Image / hyperlink remapping

        private void RemapImageRelationships(OpenXmlElement clonedElement, MainDocumentPart sourcePart, MainDocumentPart targetPart)
        {
            // --- DrawingML images ---
            foreach (var blip in clonedElement.Descendants<A.Blip>().ToList())
            {
                string sourceRelId = blip.Embed?.Value;
                if (!string.IsNullOrEmpty(sourceRelId))
                {
                    ImagePart sourceImagePart = null;
                    try { sourceImagePart = sourcePart.GetPartById(sourceRelId) as ImagePart; }
                    catch { /* id not found */ }

                    if (sourceImagePart != null)
                        blip.Embed = CopyImagePart(sourceImagePart, targetPart);
                    else
                        blip.Embed = null; // never leave a dangling relationship id
                }

                // linked (external) images can't be remapped safely
                if (blip.Link != null) blip.Link = null;
            }

            // --- VML images (legacy pictures / watermarks) ---
            foreach (var img in clonedElement.Descendants<DocumentFormat.OpenXml.Vml.ImageData>().ToList())
            {
                string relId = img.RelationshipId?.Value;
                if (string.IsNullOrEmpty(relId)) continue;

                ImagePart sourceImagePart = null;
                try { sourceImagePart = sourcePart.GetPartById(relId) as ImagePart; }
                catch { /* id not found */ }

                if (sourceImagePart != null)
                    img.RelationshipId = CopyImagePart(sourceImagePart, targetPart);
                else
                    img.RelationshipId = null;
            }

            // --- Hyperlinks ---
            foreach (var link in clonedElement.Descendants<Hyperlink>().ToList())
            {
                string relId = link.Id?.Value;
                if (string.IsNullOrEmpty(relId)) continue;

                var rel = sourcePart.HyperlinkRelationships.FirstOrDefault(r => r.Id == relId);
                if (rel != null)
                {
                    var newRel = targetPart.AddHyperlinkRelationship(rel.Uri, rel.IsExternal);
                    link.Id = newRel.Id;
                }
                else
                {
                    link.Id = null;
                }
            }
        }

        private string CopyImagePart(ImagePart sourceImagePart, MainDocumentPart targetPart)
        {
            ImagePart newImagePart = targetPart.AddImagePart(GetImagePartTypeFromContentType(sourceImagePart.ContentType));
            using (Stream s = sourceImagePart.GetStream(FileMode.Open, FileAccess.Read))
                newImagePart.FeedData(s);
            return targetPart.GetIdOfPart(newImagePart);
        }

        private PartTypeInfo GetImagePartTypeFromContentType(string contentType)
        {
            switch (contentType?.ToLowerInvariant())
            {
                case "image/png": return ImagePartType.Png;
                case "image/jpeg": return ImagePartType.Jpeg;
                case "image/gif": return ImagePartType.Gif;
                case "image/bmp": return ImagePartType.Bmp;
                case "image/tiff": return ImagePartType.Tiff;
                case "image/x-emf": return ImagePartType.Emf;
                case "image/x-wmf": return ImagePartType.Wmf;
                default: return ImagePartType.Png;
            }
        }

        #endregion

        #region Convert DOCX -> PDF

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

        #endregion

        protected void GenerateQR(string SampleID)
        {
            string baseUrl = Request.Url.GetLeftPart(UriPartial.Authority);
            string QRCodeFilePath = baseUrl + "/TestReport/TestReport-" + SampleID + ".pdf";
            string QRCodeFileName = SampleID + ".png";

            string barcodeFolderPath = Server.MapPath("~/TestReport/");
            if (!Directory.Exists(barcodeFolderPath))
                Directory.CreateDirectory(barcodeFolderPath);

            BarcodeWriter barcodeWriter = new BarcodeWriter();
            barcodeWriter.Format = BarcodeFormat.QR_CODE;
            using (Bitmap barcodeBitmap = barcodeWriter.Write(QRCodeFilePath))
            {
                string barcodeFilePath = Path.Combine(barcodeFolderPath, QRCodeFileName);
                barcodeBitmap.Save(barcodeFilePath);
            }
        }

        public DataTable GetEquipmentNamesDepartmentWise(int departmentId)
        {
            DataTable dt = new DataTable();
            string query = @"SELECT * FROM Calibration_Equipment WHERE DepartmentId = @DepartmentId";
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@DepartmentId", departmentId);
                try
                {
                    connection.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        adapter.Fill(dt);
                }
                catch (Exception ex)
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts",
                        "<script> alert('Error: " + ex.Message.Replace("'", "\\'") + "'); </script>");
                }
            }
            return dt;
        }

        private string GetSafeValue(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName)) return "";
            return row[columnName] == DBNull.Value || row[columnName] == null ? "" : row[columnName].ToString();
        }

        private string GetSafeDate(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName)) return "";
            if (row[columnName] == DBNull.Value || row[columnName] == null) return "";
            DateTime parsed;
            if (DateTime.TryParse(row[columnName].ToString(), out parsed))
                return parsed.ToString("dd MMMM yyyy");
            return "";
        }

        private void FindAndReplaceOpenXML(WordprocessingDocument doc, string findText, string replaceText)
        {
            if (string.IsNullOrEmpty(findText)) return;
            if (replaceText == null) replaceText = "";

            var mainPart = doc.MainDocumentPart;
            if (mainPart == null) return;

            ReplaceAllInElementOpenXML(mainPart.Document.Body, findText, replaceText);

            foreach (var headerPart in mainPart.HeaderParts)
                if (headerPart.Header != null)
                    ReplaceAllInElementOpenXML(headerPart.Header, findText, replaceText);

            foreach (var footerPart in mainPart.FooterParts)
                if (footerPart.Footer != null)
                    ReplaceAllInElementOpenXML(footerPart.Footer, findText, replaceText);
        }

        private void ReplaceAllInElementOpenXML(OpenXmlElement element, string findText, string replaceText)
        {
            foreach (var paragraph in element.Descendants<Paragraph>().ToList())
                ReplaceInParagraphOpenXML(paragraph, findText, replaceText);
        }

        private bool ReplaceInParagraphOpenXML(Paragraph paragraph, string findText, string replaceText)
        {
            var runs = paragraph.Descendants<Run>().ToList();
            if (runs.Count == 0) return false;

            foreach (var run in runs)
            {
                var textElement = run.Descendants<WordText>().FirstOrDefault();
                if (textElement != null && textElement.Text.Contains(findText))
                {
                    textElement.Text = textElement.Text.Replace(findText, replaceText);
                    textElement.Space = SpaceProcessingModeValues.Preserve;
                    return true;
                }
            }

            string fullText = string.Join("", runs.Select(r => r.Descendants<WordText>().FirstOrDefault()?.Text ?? ""));
            if (!fullText.Contains(findText)) return false;

            string newFullText = fullText.Replace(findText, replaceText);

            WordText firstTextEl = null;
            foreach (var run in runs)
            {
                var textEl = run.Descendants<WordText>().FirstOrDefault();
                if (textEl == null) continue;
                if (firstTextEl == null)
                {
                    firstTextEl = textEl;
                    textEl.Text = newFullText;
                    textEl.Space = SpaceProcessingModeValues.Preserve;
                }
                else
                {
                    textEl.Text = "";
                }
            }

            return firstTextEl != null;
        }

        private string GetParagraphFullText(Paragraph paragraph)
        {
            return string.Join("", paragraph.Descendants<WordText>().Select(t => t.Text));
        }

        private Paragraph FindParagraphContaining(OpenXmlElement root, string placeholder)
        {
            foreach (var para in root.Descendants<Paragraph>())
            {
                if (GetParagraphFullText(para).Contains(placeholder))
                    return para;
            }
            return null;
        }

        private void CleanupUnresolvedPlaceholders(WordprocessingDocument doc)
        {
            var mainPart = doc.MainDocumentPart;
            if (mainPart == null) return;

            var regex = new System.Text.RegularExpressions.Regex(@"\{[A-Za-z][A-Za-z0-9_.\*:'/ ]{0,60}\}");

            void CleanElement(OpenXmlElement element)
            {
                foreach (var paragraph in element.Descendants<Paragraph>().ToList())
                {
                    string fullText = GetParagraphFullText(paragraph);
                    if (string.IsNullOrEmpty(fullText)) continue;

                    var matches = regex.Matches(fullText);
                    foreach (System.Text.RegularExpressions.Match m in matches)
                    {
                        if (GetParagraphFullText(paragraph).Contains(m.Value))
                            ReplaceInParagraphOpenXML(paragraph, m.Value, "");
                    }
                }
            }

            CleanElement(mainPart.Document.Body);
            foreach (var headerPart in mainPart.HeaderParts)
                if (headerPart.Header != null) CleanElement(headerPart.Header);
            foreach (var footerPart in mainPart.FooterParts)
                if (footerPart.Footer != null) CleanElement(footerPart.Footer);
        }

        private PartTypeInfo GetImagePartTypeFromExtension(string filePath)
        {
            switch (Path.GetExtension(filePath).ToLowerInvariant())
            {
                case ".png": return ImagePartType.Png;
                case ".jpg":
                case ".jpeg": return ImagePartType.Jpeg;
                case ".gif": return ImagePartType.Gif;
                case ".bmp": return ImagePartType.Bmp;
                default: return ImagePartType.Png;
            }
        }

        private Drawing CreateImageDrawing(MainDocumentPart mainPart, string imagePath, double widthInches, double heightInches, string imageDescription)
        {
            PartTypeInfo imageType = GetImagePartTypeFromExtension(imagePath);
            ImagePart imagePart = mainPart.AddImagePart(imageType);
            using (FileStream fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
            {
                imagePart.FeedData(fs);
            }
            string relationshipId = mainPart.GetIdOfPart(imagePart);

            long widthEmu = (long)(widthInches * 914400);
            long heightEmu = (long)(heightInches * 914400);
            uint id = (uint)_drawingIdCounter++;

            return new Drawing(
                new DW.Inline(
                    new DW.Extent() { Cx = widthEmu, Cy = heightEmu },
                    new DW.EffectExtent() { LeftEdge = 0L, TopEdge = 0L, RightEdge = 0L, BottomEdge = 0L },
                    new DW.DocProperties() { Id = id, Name = "Picture " + id, Description = imageDescription ?? "" },
                    new DW.NonVisualGraphicFrameDrawingProperties(new A.GraphicFrameLocks() { NoChangeAspect = true }),
                    new A.Graphic(
                        new A.GraphicData(
                            new PIC.Picture(
                                new PIC.NonVisualPictureProperties(
                                    new PIC.NonVisualDrawingProperties() { Id = 0U, Name = "Picture " + id },
                                    new PIC.NonVisualPictureDrawingProperties()),
                                new PIC.BlipFill(
                                    new A.Blip() { Embed = relationshipId },
                                    new A.Stretch(new A.FillRectangle())),
                                new PIC.ShapeProperties(
                                    new A.Transform2D(
                                        new A.Offset() { X = 0L, Y = 0L },
                                        new A.Extents() { Cx = widthEmu, Cy = heightEmu }),
                                    new A.PresetGeometry(new A.AdjustValueList()) { Preset = A.ShapeTypeValues.Rectangle })
                            )
                        )
                        { Uri = "http://schemas.openxmlformats.org/drawingml/2006/picture" }
                    )
                )
                {
                    DistanceFromTop = 0U,
                    DistanceFromBottom = 0U,
                    DistanceFromLeft = 0U,
                    DistanceFromRight = 0U
                }
            );
        }

        private void InsertSingleImageOpenXML(WordprocessingDocument doc, string placeholder, string imagePath, double widthInches, double heightInches)
        {
            var mainPart = doc.MainDocumentPart;
            var body = mainPart.Document.Body;

            Paragraph targetParagraph = FindParagraphContaining(body, placeholder);
            if (targetParagraph == null) return;

            ReplaceInParagraphOpenXML(targetParagraph, placeholder, "");

            if (!File.Exists(imagePath)) return;

            Run imageRun = new Run();
            imageRun.AppendChild(CreateImageDrawing(mainPart, imagePath, widthInches, heightInches, "QRCode"));
            targetParagraph.AppendChild(imageRun);

            if (targetParagraph.ParagraphProperties == null)
                targetParagraph.ParagraphProperties = new ParagraphProperties();
            targetParagraph.ParagraphProperties.Justification = new Justification() { Val = JustificationValues.Center };
        }

        private void InsertGalleryImagesOpenXML(WordprocessingDocument doc, string placeholder, List<Tuple<string, string>> imageData, double imageWidthInches = 1.6, double imageHeightInches = 1.6)
        {
            var mainPart = doc.MainDocumentPart;
            var body = mainPart.Document.Body;

            Paragraph targetParagraph = FindParagraphContaining(body, placeholder);
            if (targetParagraph == null) return;

            ReplaceInParagraphOpenXML(targetParagraph, placeholder, "");

            if (imageData == null || imageData.Count == 0) return;

            const int imagesPerRow = 2;
            int totalImages = imageData.Count;
            int rows = (int)Math.Ceiling((double)totalImages / imagesPerRow);
            int colWidth = USABLE_WIDTH_TWIPS / imagesPerRow;

            Table table = new Table();

            // Schema order: tblW, jc, tblBorders, tblLayout
            table.AppendChild(new TableProperties(
                new TableWidth() { Width = USABLE_WIDTH_TWIPS.ToString(), Type = TableWidthUnitValues.Dxa },
                new TableJustification() { Val = TableRowAlignmentValues.Center },
                new TableBorders(
                    new TopBorder() { Val = BorderValues.Single, Size = 4 },
                    new LeftBorder() { Val = BorderValues.Single, Size = 4 },
                    new BottomBorder() { Val = BorderValues.Single, Size = 4 },
                    new RightBorder() { Val = BorderValues.Single, Size = 4 },
                    new InsideHorizontalBorder() { Val = BorderValues.Single, Size = 4 },
                    new InsideVerticalBorder() { Val = BorderValues.Single, Size = 4 }
                ),
                new TableLayout() { Type = TableLayoutValues.Fixed }
            ));

            TableGrid grid = new TableGrid();
            for (int i = 0; i < imagesPerRow; i++)
                grid.AppendChild(new GridColumn() { Width = colWidth.ToString() });
            table.AppendChild(grid);

            int imageIndex = 0;
            for (int r = 0; r < rows; r++)
            {
                TableRow tableRow = new TableRow();
                bool mergeThisRow = (r == rows - 1) && (totalImages % imagesPerRow == 1);

                for (int col = 0; col < imagesPerRow; col++)
                {
                    if (mergeThisRow && col == 1) continue;

                    int span = (mergeThisRow && col == 0) ? imagesPerRow : 1;

                    TableCell cell = new TableCell();

                    // Schema order: tcW, gridSpan, tcMar (top,left,bottom,right), vAlign
                    TableCellProperties cellProps = new TableCellProperties();
                    cellProps.AppendChild(new TableCellWidth() { Width = (colWidth * span).ToString(), Type = TableWidthUnitValues.Dxa });
                    if (span > 1)
                        cellProps.AppendChild(new GridSpan() { Val = span });
                    cellProps.AppendChild(new TableCellMargin(
                        new TopMargin() { Width = "100", Type = TableWidthUnitValues.Dxa },
                        new DocumentFormat.OpenXml.Wordprocessing.LeftMargin() { Width = "100", Type = TableWidthUnitValues.Dxa },
                        new BottomMargin() { Width = "100", Type = TableWidthUnitValues.Dxa },
                        new DocumentFormat.OpenXml.Wordprocessing.RightMargin() { Width = "100", Type = TableWidthUnitValues.Dxa }));
                    cellProps.AppendChild(new TableCellVerticalAlignment() { Val = TableVerticalAlignmentValues.Center });
                    cell.AppendChild(cellProps);

                    if (imageIndex < totalImages)
                    {
                        string imagePath = imageData[imageIndex].Item1;
                        string imageName = imageData[imageIndex].Item2;

                        Paragraph imgPara = new Paragraph();
                        imgPara.ParagraphProperties = new ParagraphProperties(new Justification() { Val = JustificationValues.Center });

                        if (File.Exists(imagePath))
                        {
                            Run imgRun = new Run();
                            imgRun.AppendChild(CreateImageDrawing(mainPart, imagePath, imageWidthInches, imageHeightInches, imageName));
                            imgPara.AppendChild(imgRun);
                        }
                        else
                        {
                            Run missingRun = new Run();
                            missingRun.AppendChild(new RunProperties(new FontSize() { Val = "18" }));
                            missingRun.AppendChild(new WordText() { Text = $"Missing: {imageName}", Space = SpaceProcessingModeValues.Preserve });
                            imgPara.AppendChild(missingRun);
                        }
                        cell.AppendChild(imgPara);

                        Paragraph captionPara = new Paragraph();
                        captionPara.ParagraphProperties = new ParagraphProperties(new Justification() { Val = JustificationValues.Center });
                        Run captionRun = new Run();
                        captionRun.AppendChild(new RunProperties(new RunFonts() { Ascii = "Arial", HighAnsi = "Arial" }, new FontSize() { Val = "20" }));
                        captionRun.AppendChild(new WordText() { Text = imageName, Space = SpaceProcessingModeValues.Preserve });
                        captionPara.AppendChild(captionRun);
                        cell.AppendChild(captionPara);

                        imageIndex++;
                    }
                    else
                    {
                        cell.AppendChild(new Paragraph());
                    }

                    tableRow.AppendChild(cell);
                }

                table.AppendChild(tableRow);
            }

            var parent = targetParagraph.Parent;
            targetParagraph.InsertAfterSelf(table);

            if (parent is TableCell)
            {
                // A cell must end with a paragraph
                EnsureCellEndsWithParagraph(parent);
            }
            else if (table.NextSibling() == null || table.NextSibling() is SectionProperties)
            {
                // Keep a paragraph after the table in the body
                table.InsertAfterSelf(new Paragraph());
            }
        }

    }

}

/*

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
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using ZXing;
using A = DocumentFormat.OpenXml.Drawing;
using Break = DocumentFormat.OpenXml.Wordprocessing.Break;
using DataTable = System.Data.DataTable;
using DW = DocumentFormat.OpenXml.Drawing.Wordprocessing;
using FontSize = DocumentFormat.OpenXml.Wordprocessing.FontSize;
using PageSize = DocumentFormat.OpenXml.Wordprocessing.PageSize;
using PIC = DocumentFormat.OpenXml.Drawing.Pictures;
using Table = DocumentFormat.OpenXml.Wordprocessing.Table;
using TableCell = DocumentFormat.OpenXml.Wordprocessing.TableCell;
using TableRow = DocumentFormat.OpenXml.Wordprocessing.TableRow;
using WordText = DocumentFormat.OpenXml.Wordprocessing.Text;
using WP = DocumentFormat.OpenXml.Drawing.Wordprocessing;

namespace LIMS
{

    public partial class CreateReportFromTemplate_PS : System.Web.UI.Page
    {

        string connectionString = ConfigurationManager.ConnectionStrings["CM"].ConnectionString;
        LIMS.DAL.CM _cm = new LIMS.DAL.CM();

        private const int DefaultPageWidthTwips = 11906;
        private const int DefaultPageHeightTwips = 16838;
        private const int DefaultMarginTwips = 1440;
        private const int A4_PAGE_WIDTH_TWIPS = 12240;
        private const int LEFT_MARGIN_TWIPS = 1440;
        private const int RIGHT_MARGIN_TWIPS = 1440;
        private const int USABLE_WIDTH_TWIPS = A4_PAGE_WIDTH_TWIPS - LEFT_MARGIN_TWIPS - RIGHT_MARGIN_TWIPS;
        private int _drawingIdCounter = 1000;

        private class PlaceholderFile
        {
            public string Placeholder { get; set; }
            public byte[] FileBytes { get; set; }
            public string FileName { get; set; }

            public static PlaceholderFile FromPath(string placeholder, string filePath)
            {
                if (string.IsNullOrWhiteSpace(filePath))
                    throw new ArgumentException("filePath is null or empty", nameof(filePath));
                if (!File.Exists(filePath))
                    throw new FileNotFoundException($"Source report not found: {filePath}", filePath);

                return new PlaceholderFile
                {
                    Placeholder = placeholder,
                    FileBytes = File.ReadAllBytes(filePath),
                    FileName = Path.GetFileName(filePath)
                };
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                string licenseKey = "Ngo9BigBOggjGyl/VkV+XU9AclRDX3xKf0x/TGpQb19xflBPallYVBYiSV9jS3hTc0RnWX5cd3FcTmBdV091XA==";
                Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(licenseKey);

                int sampleID = 0;
                string CategoryName = "";
                string path = Server.MapPath("~/Inputfiles/");
                string pathout = Server.MapPath("~/TestReport/");
                string pathOut = Server.MapPath("~/Reports/");

                if (Request.QueryString["s"] != null && Request.QueryString["c"] != null)
                {
                    sampleID = Convert.ToInt32(Request.QueryString["s"]);
                    ViewState["SampleIDGet"] = sampleID;
                    CategoryName = Request.QueryString["c"].ToString();
                }

                string s = "", c = "", t = "";
                if (Request.QueryString["s"] != null) s = Request.QueryString["s"].ToString();
                _cm.sampleId = Convert.ToInt32(s);
                if (Request.QueryString["c"] != null) c = Request.QueryString["c"].ToString();
                if (Request.QueryString["t"] != null) t = Request.QueryString["t"].ToString();

                int ID = Convert.ToInt32(s);
                string SampleUID = "";
                DataTable dt = _cm.getSampleUID(ID);

                if (dt.Rows.Count > 0)
                {
                    SampleUID = dt.Rows[0]["SampleID"].ToString();
                    GenerateQR(SampleUID);
                }

                int cloneCRFSampleID = 0;
                string templatePath = "";
                string recordName = "";

                DataTable dtCloneCRFSampleIDGet = _cm.CRFSampleDetails_PS(ID);
                if (dtCloneCRFSampleIDGet == null || dtCloneCRFSampleIDGet.Rows.Count == 0)
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('No Records Found.'); setTimeout(function() { window.location = 'GenerateReport.aspx'; }, 10);</script>");
                    return;
                }
                else
                {
                    recordName = dtCloneCRFSampleIDGet.Rows[0]["ReportName"].ToString();
                }
                //templatePath = path + "EA_ReportTemplate_1.docx";
                DataTable dt1 = _cm.getReportQuery_PS(recordName);
                if (dt1.Rows.Count > 0)
                {
                    string template = dt1.Rows[0]["Template"].ToString();
                    templatePath = Path.Combine(path, template);

                    try
                    {
                        if (Directory.Exists(path))
                        {
                            string[] allTemplates = Directory.GetFiles(path, "*.docx");
                            Debug.WriteLine($"All templates in Inputfiles ({allTemplates.Length} files):");
                            foreach (var file in allTemplates)
                            {
                                Debug.WriteLine($"  - {Path.GetFileName(file)}");
                            }
                        }
                        else
                        {
                            Debug.WriteLine($"Inputfiles directory does not exist: {path}");
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Error listing templates: {ex.Message}");
                    }
                }

                if (!File.Exists(templatePath))
                    throw new FileNotFoundException($"Template not found: {templatePath}");

                // -------- Step 1: collect ALL report paths --------
                var reportTriples = new List<Tuple<int, string>>();
                foreach (DataRow row in dtCloneCRFSampleIDGet.Rows)
                {
                    if (cloneCRFSampleID == 0)
                        cloneCRFSampleID = Convert.ToInt32(row["CloneCRFSampleID"]);

                    int reportID = Convert.ToInt32(row["ReportID"]);
                    if (reportTriples.Any(x => x.Item1 == reportID))
                        continue;

                    string sampleUid = "SID=" + ID + "_RPID=" + reportID;
                    if (!Directory.Exists(pathOut))
                        Directory.CreateDirectory(pathOut);

                    string reportPath = Path.Combine(pathOut, "TestReport-" + sampleUid + ".docx");
                    reportTriples.Add(Tuple.Create(reportID, reportPath));
                }

                if (reportTriples.Count == 0)
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('No Records Found.'); setTimeout(function() { window.location = 'GenerateReport.aspx'; }, 10);</script>");
                    return;
                }

                // -------- Step 2: build list of DOCX sources --------
                var files = new List<PlaceholderFile>();
                foreach (var triple in reportTriples)
                {
                    if (!File.Exists(triple.Item2))
                        continue;

                    files.Add(PlaceholderFile.FromPath("{TestingAndMeasurement}", triple.Item2));
                }

                if (files.Count == 0)
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('None of the generated report files were found on disk.'); </script>");
                    return;
                }

                // -------- Step 3: merge DOCX sources into ONE docx --------
                byte[] mergedBytes;
                try
                {
                    mergedBytes = GenerateMergedDocument(files, templatePath);
                }
                catch (Exception exMerge)
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Merge failed: " + exMerge.Message.Replace("'", "\\'") + "'); </script>");
                    return;
                }

                // -------- Step 4: FIT + CENTER every table in the merged DOCX --------
                // ===== NEW =====
                mergedBytes = FitAndCenterAllTables(mergedBytes, USABLE_WIDTH_TWIPS);

                // -------- Step 6: gather EA details --------
                DataTable EAdetails = _cm.EA_DetailsGet(sampleID);
                if (EAdetails == null || EAdetails.Rows.Count == 0)
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Record Not Found!');</script>");
                    return;
                }

                // -------- Step 7: process MERGED bytes --------
                byte[] processedBytes = ProcessDocument(mergedBytes, ID, sampleID, SampleUID, EAdetails.Rows[0]);
                string uniqueFileName = SampleUID;
                string outputDocxPath = pathout + "TestReport-" + uniqueFileName + ".docx";
                string outputPdfPath = pathout + "TestReport-" + uniqueFileName + ".pdf";

                string directory = Path.GetDirectoryName(outputPdfPath);
                if (!Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                File.WriteAllBytes(outputDocxPath, processedBytes);
                // ===== FIX for the 'pdfBytes' name collision ===== //
                byte[] finalPdfBytes = ConvertDocxToPdfSyncfusion(processedBytes);
                File.WriteAllBytes(outputPdfPath, finalPdfBytes);

                Response.Clear();
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-disposition", "inline; filename=TestReport-" + uniqueFileName + ".pdf");
                Response.TransmitFile(outputPdfPath);
                Response.Flush();
                Response.End();
            }
            catch (Exception ex)
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Error: " + ex.Message.Replace("'", "\\'") + "'); </script>");
            }
        }

        private byte[] ProcessDocument(byte[] inputBytes, int ID, int sampleID, string SampleUID, DataRow eaRow)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                stream.Write(inputBytes, 0, inputBytes.Length);
                using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(stream, true))
                {
                    string qrImagePath = Server.MapPath("~/TestReport/" + SampleUID + ".png");
                    InsertSingleImageOpenXML(wordDoc, "{QR_Code}", qrImagePath, 1.0, 1.0);

                    FindAndReplaceOpenXML(wordDoc, "{WorkOrederNumber}", GetSafeValue(eaRow, "WorkorderNumber"));
                    FindAndReplaceOpenXML(wordDoc, "{ReportNumber}", GetSafeValue(eaRow, "TestReportNo"));
                    FindAndReplaceOpenXML(wordDoc, "{RequestNo}", GetSafeValue(eaRow, "RequestNo"));

                    FindAndReplaceOpenXML(wordDoc, "{ClientName}", GetSafeValue(eaRow, "Attention"));
                    FindAndReplaceOpenXML(wordDoc, "{ClientAddress}", GetSafeValue(eaRow, "Address"));
                    FindAndReplaceOpenXML(wordDoc, "{CompanyName}", GetSafeValue(eaRow, "Applicant"));
                    FindAndReplaceOpenXML(wordDoc, "{CompanyAddress}", GetSafeValue(eaRow, "Address"));
                    FindAndReplaceOpenXML(wordDoc, "{ManufacturerName}", GetSafeValue(eaRow, "FactoryName"));
                    FindAndReplaceOpenXML(wordDoc, "{ManufacturerAddress}", GetSafeValue(eaRow, "FactoryAddress"));
                    FindAndReplaceOpenXML(wordDoc, "{LetterNumber}", GetSafeValue(eaRow, "LotNumber"));

                    FindAndReplaceOpenXML(wordDoc, "{ProductName}", GetSafeValue(eaRow, "ProductName"));
                    FindAndReplaceOpenXML(wordDoc, "{ProductBrand}", GetSafeValue(eaRow, "BrandProduct"));
                    FindAndReplaceOpenXML(wordDoc, "{ProductType}", GetSafeValue(eaRow, "MaterialType"));
                    FindAndReplaceOpenXML(wordDoc, "{ProductSpecification}", GetSafeValue(eaRow, "ProductSpecification"));
                    FindAndReplaceOpenXML(wordDoc, "{ProductColor}", GetSafeValue(eaRow, "Color"));
                    FindAndReplaceOpenXML(wordDoc, "{ProductSerialNumber}", GetSafeValue(eaRow, "ProductSerialNo"));
                    FindAndReplaceOpenXML(wordDoc, "{ProductQuantity}", GetSafeValue(eaRow, "ProductQuantity"));

                    FindAndReplaceOpenXML(wordDoc, "{ProductReceptionDate}", GetSafeDate(eaRow, "IssueDate"));
                    FindAndReplaceOpenXML(wordDoc, "{DateOfTesting}", GetSafeDate(eaRow, "TestPeriod"));

                    FindAndReplaceOpenXML(wordDoc, "{TestReportNumber}", GetSafeValue(eaRow, "TestReportNo"));
                    FindAndReplaceOpenXML(wordDoc, "{TestReportNo}", GetSafeValue(eaRow, "TestReportNo"));
                    FindAndReplaceOpenXML(wordDoc, "{DocNo}", "TSQ-LAB-QAF-086");

                    FindAndReplaceOpenXML(wordDoc, "{Rating}", GetSafeValue(eaRow, "Ranking"));
                    FindAndReplaceOpenXML(wordDoc, "{Rating1}", GetSafeValue(eaRow, "Ranking"));
                    FindAndReplaceOpenXML(wordDoc, "{TestMethod}", GetSafeValue(eaRow, "TestMethod"));
                    FindAndReplaceOpenXML(wordDoc, "{TestCategory}", GetSafeValue(eaRow, "TestCategory"));

                    FindAndReplaceOpenXML(wordDoc, "{LabHeadName}", GetSafeValue(eaRow, "LabHeadName"));
                    FindAndReplaceOpenXML(wordDoc, "{TestSummary}", GetSafeValue(eaRow, "TestSummary"));
                    FindAndReplaceOpenXML(wordDoc, "{TestData}", GetSafeValue(eaRow, "TestData"));

                    FindAndReplaceOpenXML(wordDoc, "{SampleReceivedDate}", GetSafeDate(eaRow, "TestSample"));
                    FindAndReplaceOpenXML(wordDoc, "{StandardName}", GetSafeValue(eaRow, "StandardName"));

                    FindAndReplaceOpenXML(wordDoc, "{CountryOfOrigin}", GetSafeValue(eaRow, "CountryOrigin"));
                    FindAndReplaceOpenXML(wordDoc, "{CountryOfDestination}", GetSafeValue(eaRow, "CountryDestination"));
                    FindAndReplaceOpenXML(wordDoc, "{Remarks}", GetSafeValue(eaRow, "Remarks1"));
                    FindAndReplaceOpenXML(wordDoc, "{TypeNumber}", GetSafeValue(eaRow, "TypeNumber"));

                    DataTable dt3 = _cm.getLEDdetailsForImages(ID);
                    List<Tuple<string, string>> imageData = new List<Tuple<string, string>>();
                    if (dt3 != null)
                    {
                        foreach (DataRow row in dt3.Rows)
                        {
                            string imageFileName = row["filename"].ToString().Trim();
                            string imageName = row["SampleText"].ToString();
                            if (!string.IsNullOrEmpty(imageFileName))
                            {
                                string fullImagePath = Server.MapPath("~/SampleImages/") + imageFileName;
                                if (File.Exists(fullImagePath))
                                    imageData.Add(Tuple.Create(fullImagePath, imageName));
                            }
                        }
                    }
                    InsertGalleryImagesOpenXML(wordDoc, "{images}", imageData);

                    int departmentId = 3006;
                    List<string> equipmentNames = new List<string>();
                    DataTable dtEquipment = GetEquipmentNamesDepartmentWise(departmentId);
                    if (dtEquipment != null && dtEquipment.Rows.Count > 0)
                    {
                        equipmentNames = dtEquipment.AsEnumerable()
                            .Select(row => row["Equipment"].ToString())
                            .ToList();
                    }
                    // // //// CreateReportTableEquipmentsOpenXML(wordDoc, "{MeasuringEquipment}", equipmentNames); //// // //

CleanupUnresolvedPlaceholders(wordDoc);

//// Final pass: fit + center every table
FitAndCenterAllTablesInDocument(wordDoc, USABLE_WIDTH_TWIPS);

wordDoc.MainDocumentPart.Document.Save();
                }
                return stream.ToArray();
            }
        }

        private byte[] FitAndCenterAllTables(byte[] docxBytes, int targetUsableWidthTwips)
{
    using (MemoryStream stream = new MemoryStream())
    {
        stream.Write(docxBytes, 0, docxBytes.Length);
        stream.Position = 0;

        using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(stream, true))
        {
            FitAndCenterAllTablesInDocument(wordDoc, targetUsableWidthTwips);
            wordDoc.MainDocumentPart.Document.Save();
        }

        return stream.ToArray();
    }
}

private void FitAndCenterAllTablesInDocument(WordprocessingDocument doc, int targetUsableWidthTwips)
{
    var mainPart = doc.MainDocumentPart;
    if (mainPart == null) return;

    FitAndCenterTablesInElement(mainPart.Document.Body, targetUsableWidthTwips);

    foreach (var headerPart in mainPart.HeaderParts)
        if (headerPart.Header != null)
            FitAndCenterTablesInElement(headerPart.Header, targetUsableWidthTwips);

    foreach (var footerPart in mainPart.FooterParts)
        if (footerPart.Footer != null)
            FitAndCenterTablesInElement(footerPart.Footer, targetUsableWidthTwips);
}

private void FitAndCenterTablesInElement(OpenXmlElement element, int targetUsableWidthTwips)
{
    foreach (var table in element.Descendants<Table>().ToList())
        FitAndCenterTable(table, targetUsableWidthTwips);
}

private void FitAndCenterTable(Table table, int targetUsableWidthTwips)
{
    var tblPr = table.GetFirstChild<TableProperties>();
    if (tblPr == null)
    {
        tblPr = new TableProperties();
        table.InsertAt(tblPr, 0);
    }

    ////// 1. Remove left indent
    var tblInd = tblPr.GetFirstChild<TableIndentation>();
    tblInd?.Remove();

    ////// 2. Determine current width
    var tblW = tblPr.GetFirstChild<TableWidth>();
    long currentWidthTwips = 0;

    if (tblW != null && tblW.Type != null && tblW.Type.Value == TableWidthUnitValues.Dxa
        && long.TryParse(tblW.Width?.Value, out long explicitWidth) && explicitWidth > 0)
    {
        currentWidthTwips = explicitWidth;
    }
    else
    {
        var gridCols = table.Elements<TableGrid>().FirstOrDefault();
        if (gridCols != null)
        {
            foreach (var col in gridCols.Elements<GridColumn>())
            {
                if (col.Width != null && long.TryParse(col.Width.Value, out long w))
                    currentWidthTwips += w;
            }
        }
    }

    if (currentWidthTwips > 0 && currentWidthTwips > targetUsableWidthTwips)
    {
        //// 3. Rescale to fit
        double scale = (double)targetUsableWidthTwips / currentWidthTwips;

        if (tblW == null)
        {
            tblW = new TableWidth();
            tblPr.AppendChild(tblW);
        }
        tblW.Width = targetUsableWidthTwips.ToString();
        tblW.Type = TableWidthUnitValues.Dxa;

        var grid = table.Elements<TableGrid>().FirstOrDefault();
        if (grid != null)
        {
            foreach (var col in grid.Elements<GridColumn>())
            {
                if (col.Width != null && long.TryParse(col.Width.Value, out long w))
                    col.Width = ((long)Math.Round(w * scale)).ToString();
            }
        }

        foreach (var row in table.Elements<TableRow>())
        {
            foreach (var cell in row.Elements<TableCell>())
            {
                var tcPr = cell.GetFirstChild<TableCellProperties>();
                if (tcPr == null) continue;
                var tcW = tcPr.GetFirstChild<TableCellWidth>();
                if (tcW?.Width == null) continue;
                if (!long.TryParse(tcW.Width.Value, out long cw) || cw <= 0) continue;
                tcW.Width = ((long)Math.Round(cw * scale)).ToString();
            }
        }

        var tblLayout = tblPr.GetFirstChild<TableLayout>();
        if (tblLayout == null)
        {
            tblLayout = new TableLayout();
            tblPr.AppendChild(tblLayout);
        }
        tblLayout.Type = TableLayoutValues.Fixed;
    }
    else if (currentWidthTwips > 0)
    {
        var tblLayout = tblPr.GetFirstChild<TableLayout>();
        if (tblLayout == null)
        {
            tblLayout = new TableLayout();
            tblPr.AppendChild(tblLayout);
        }
        if (tblLayout.Type == null)
            tblLayout.Type = TableLayoutValues.Fixed;
    }

    //// 4. Center it
    var jc = tblPr.GetFirstChild<TableJustification>();
    if (jc == null)
    {
        jc = new TableJustification();
        tblPr.AppendChild(jc);
    }
    jc.Val = TableRowAlignmentValues.Center;
}

private byte[] GenerateMergedDocument(List<PlaceholderFile> files, string templatePath)
{
    var log = new StringBuilder();
    log.AppendLine($"=== GenerateMergedDocument @ {DateTime.Now:O} ===");
    log.AppendLine($"Template: {templatePath}");
    log.AppendLine($"File count: {files?.Count ?? 0}");

    if (files == null || files.Count == 0)
        throw new ArgumentException("No source files supplied.", nameof(files));

    byte[] templateBytes = File.ReadAllBytes(templatePath);

    var sourceStreams = new List<MemoryStream>();
    var sourceDocs = new List<WordprocessingDocument>();

    try
    {
        foreach (var file in files)
        {
            var ms = new MemoryStream(file.FileBytes);
            sourceStreams.Add(ms);
            sourceDocs.Add(WordprocessingDocument.Open(ms, false));
        }

        using (MemoryStream targetStream = new MemoryStream())
        {
            targetStream.Write(templateBytes, 0, templateBytes.Length);

            using (WordprocessingDocument targetDoc = WordprocessingDocument.Open(targetStream, true))
            {
                var targetMainPart = targetDoc.MainDocumentPart;
                var targetBody = targetMainPart.Document.Body;

                Paragraph placeholderParagraph = FindParagraphContaining(targetBody, files[0].Placeholder);
                if (placeholderParagraph == null)
                {
                    log.AppendLine($"ERROR: placeholder '{files[0].Placeholder}' NOT found.");
                    File.WriteAllText(Server.MapPath("~/TestReport/merge-debug.log"), log.ToString());
                    throw new Exception($"Placeholder '{files[0].Placeholder}' not found in the template.");
                }

                log.AppendLine("Placeholder found.");
                OpenXmlElement insertAfter = placeholderParagraph;

                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    var sourceDoc = sourceDocs[i];

                    var pages = SplitBodyIntoPages(sourceDoc.MainDocumentPart.Document.Body);
                    log.AppendLine($"Source[{i}] {file.FileName}: pages = {pages.Count}");

                    if (pages.Count == 0) { log.AppendLine("  -> SKIP."); continue; }

                    int startPage, endPageInclusive;
                    if (pages.Count >= 3)
                    {
                        startPage = 1;
                        endPageInclusive = pages.Count - 2;
                    }
                    else
                    {
                        startPage = 0;
                        endPageInclusive = pages.Count - 1;
                    }

                    log.AppendLine($"  -> taking pages {startPage + 1}..{endPageInclusive + 1}");

                    if (i > 0)
                    {
                        Paragraph pageBreakPara = new Paragraph(
                            new Run(new Break { Type = BreakValues.Page }));
                        insertAfter.InsertAfterSelf(pageBreakPara);
                        insertAfter = pageBreakPara;
                    }

                    int inserted = 0;
                    for (int pageIndex = startPage; pageIndex <= endPageInclusive; pageIndex++)
                    {
                        foreach (var element in pages[pageIndex])
                        {
                            OpenXmlElement cloned = element.CloneNode(true);

                            // Strip cloned section properties (they'd change layout mid-doc)
                            foreach (var sectPr in cloned.Descendants<SectionProperties>().ToList())
                                sectPr.Remove();

                            // Strip header/footer references (relationships won't resolve)
                            foreach (var hdr in cloned.Descendants<HeaderReference>().ToList())
                                hdr.Remove();
                            foreach (var ftr in cloned.Descendants<FooterReference>().ToList())
                                ftr.Remove();

                            // Remap images
                            RemapImageRelationships(cloned, sourceDoc.MainDocumentPart, targetMainPart);

                            insertAfter.InsertAfterSelf(cloned);
                            insertAfter = cloned;
                            inserted++;
                        }
                    }
                    log.AppendLine($"  -> inserted {inserted} elements.");
                }

                placeholderParagraph.Remove();
                log.AppendLine("Placeholder removed.");

                targetMainPart.Document.Save();
            }

            File.WriteAllText(Server.MapPath("~/TestReport/merge-debug.log"), log.ToString());
            return targetStream.ToArray();
        }
    }
    finally
    {
        foreach (var doc in sourceDocs) doc.Dispose();
        foreach (var ms in sourceStreams) ms.Dispose();
    }
}

#region Page splitting (explicit breaks + heuristic fallback)

private List<List<OpenXmlElement>> SplitBodyIntoPages(Body body)
{
    var (usableWidthTwips, usableHeightTwips) = GetUsablePageDimensions(body);

    var pages = new List<List<OpenXmlElement>>();
    var currentPage = new List<OpenXmlElement>();
    double currentHeightTwips = 0;

    foreach (var element in body.Elements().ToList())
    {
        if (element is SectionProperties) continue;

        bool forcedBreakBefore = ParagraphHasPageBreakBefore(element);
        if (forcedBreakBefore && currentPage.Count > 0)
        {
            pages.Add(currentPage);
            currentPage = new List<OpenXmlElement>();
            currentHeightTwips = 0;
        }

        double elementHeight = EstimateElementHeightTwips(element, usableWidthTwips);

        if (currentPage.Count > 0 &&
            currentHeightTwips + elementHeight > usableHeightTwips &&
            elementHeight <= usableHeightTwips)
        {
            pages.Add(currentPage);
            currentPage = new List<OpenXmlElement>();
            currentHeightTwips = 0;
        }

        currentPage.Add(element);
        currentHeightTwips += elementHeight;

        if (ParagraphEndsWithPageBreak(element))
        {
            pages.Add(currentPage);
            currentPage = new List<OpenXmlElement>();
            currentHeightTwips = 0;
        }
    }

    if (currentPage.Count > 0) pages.Add(currentPage);
    if (pages.Count == 0) pages.Add(new List<OpenXmlElement>());

    return pages;
}

private (int widthTwips, int heightTwips) GetUsablePageDimensions(Body body)
{
    var sectPr = body.Elements<SectionProperties>().FirstOrDefault();

    int pageWidth = DefaultPageWidthTwips;
    int pageHeight = DefaultPageHeightTwips;
    int marginLeft = DefaultMarginTwips, marginRight = DefaultMarginTwips;
    int marginTop = DefaultMarginTwips, marginBottom = DefaultMarginTwips;

    if (sectPr != null)
    {
        var pgSz = sectPr.GetFirstChild<PageSize>();
        if (pgSz?.Width != null) pageWidth = (int)pgSz.Width.Value;
        if (pgSz?.Height != null) pageHeight = (int)pgSz.Height.Value;

        var pgMar = sectPr.GetFirstChild<PageMargin>();
        if (pgMar != null)
        {
            if (pgMar.Left != null) marginLeft = (int)pgMar.Left.Value;
            if (pgMar.Right != null) marginRight = (int)pgMar.Right.Value;
            if (pgMar.Top != null) marginTop = (int)pgMar.Top.Value;
            if (pgMar.Bottom != null) marginBottom = (int)pgMar.Bottom.Value;
        }
    }

    int usableWidth = Math.Max(1000, pageWidth - marginLeft - marginRight);
    int usableHeight = Math.Max(1000, pageHeight - marginTop - marginBottom);
    return (usableWidth, usableHeight);
}

private double EstimateElementHeightTwips(OpenXmlElement element, int usableWidthTwips)
{
    if (element is Paragraph paragraph) return EstimateParagraphHeightTwips(paragraph, usableWidthTwips);
    if (element is Table table) return EstimateTableHeightTwips(table, usableWidthTwips);
    return 0;
}

private double EstimateParagraphHeightTwips(Paragraph paragraph, int usableWidthTwips)
{
    const double LineSpacingFactor = 1.20;
    const double AvgCharWidthFactor = 0.50;
    const int DefaultFontSizeHalfPoints = 22;

    int fontSizeHalfPoints = DefaultFontSizeHalfPoints;
    var sizes = paragraph.Descendants<RunProperties>()
        .Select(rp => rp.GetFirstChild<FontSize>())
        .Where(fs => fs?.Val != null)
        .Select(fs => int.TryParse(fs.Val.Value, out int v) ? v : DefaultFontSizeHalfPoints)
        .ToList();
    if (sizes.Count > 0) fontSizeHalfPoints = (int)sizes.Average();

    double fontSizeTwips = fontSizeHalfPoints * 10.0;
    double lineHeightTwips = fontSizeTwips * LineSpacingFactor;
    double avgCharWidthTwips = Math.Max(1, fontSizeTwips * AvgCharWidthFactor);
    double charsPerLine = Math.Max(1, usableWidthTwips / avgCharWidthTwips);

    string text = GetParagraphFullText(paragraph);
    int totalLines = Math.Max(1, (int)Math.Ceiling(text.Length / charsPerLine));

    double spacingBefore = 0, spacingAfter = 0;
    var spacing = paragraph.ParagraphProperties?.SpacingBetweenLines;
    if (spacing != null)
    {
        if (spacing.Before != null && int.TryParse(spacing.Before.Value, out int before))
            spacingBefore = before;
        if (spacing.After != null && int.TryParse(spacing.After.Value, out int after))
            spacingAfter = after;
    }

    double inlineImageHeight = 0;
    foreach (var extent in paragraph.Descendants<WP.Extent>())
        if (extent.Cy != null && extent.Cy.HasValue)
            inlineImageHeight += extent.Cy.Value / 914400.0 * 1440.0;

    return (totalLines * lineHeightTwips) + spacingBefore + spacingAfter + inlineImageHeight;
}

private double EstimateTableHeightTwips(Table table, int usableWidthTwips)
{
    const int TableRowPaddingTwips = 60;
    double total = 0;

    foreach (var row in table.Elements<TableRow>())
    {
        var trHeight = row.TableRowProperties?.GetFirstChild<TableRowHeight>();
        if (trHeight?.Val != null && trHeight.HeightType != null &&
            trHeight.HeightType.Value != HeightRuleValues.Auto)
        {
            total += trHeight.Val.Value + TableRowPaddingTwips;
            continue;
        }

        int cellCount = Math.Max(1, row.Elements<TableCell>().Count());
        int approxCellWidth = Math.Max(500, usableWidthTwips / cellCount);

        double tallestCellHeight = 0;
        foreach (var cell in row.Elements<TableCell>())
        {
            var gridSpan = cell.TableCellProperties?.GetFirstChild<GridSpan>();
            int span = gridSpan?.Val != null ? gridSpan.Val.Value : 1;
            int cellWidth = approxCellWidth * Math.Max(1, span);

            double cellHeight = 0;
            foreach (var para in cell.Elements<Paragraph>())
                cellHeight += EstimateParagraphHeightTwips(para, cellWidth);

            if (cellHeight > tallestCellHeight) tallestCellHeight = cellHeight;
        }

        total += tallestCellHeight + TableRowPaddingTwips;
    }

    return total;
}

private bool ParagraphHasPageBreakBefore(OpenXmlElement element)
{
    var paragraph = element as Paragraph;
    return paragraph?.ParagraphProperties?.GetFirstChild<PageBreakBefore>() != null;
}

private bool ParagraphEndsWithPageBreak(OpenXmlElement element)
{
    var paragraph = element as Paragraph;
    if (paragraph == null) return false;

    bool hasManualBreak = paragraph.Descendants<Break>()
        .Any(b => b.Type != null && b.Type.Value == BreakValues.Page);
    bool hasLastRenderedBreak = paragraph.Descendants<LastRenderedPageBreak>().Any();
    bool hasSectionBreak = paragraph.ParagraphProperties?.GetFirstChild<SectionProperties>() != null;

    return hasManualBreak || hasLastRenderedBreak || hasSectionBreak;
}

#endregion

#region Image remapping

private void RemapImageRelationships(OpenXmlElement clonedElement, MainDocumentPart sourcePart, MainDocumentPart targetPart)
{
    var blips = clonedElement.Descendants<A.Blip>().ToList();
    foreach (var blip in blips)
    {
        string sourceRelId = blip.Embed?.Value;
        if (string.IsNullOrEmpty(sourceRelId)) continue;

        var sourceImagePart = sourcePart.GetPartById(sourceRelId) as ImagePart;
        if (sourceImagePart == null) continue;

        ImagePart newImagePart = targetPart.AddImagePart(GetImagePartTypeFromContentType(sourceImagePart.ContentType));
        using (Stream sourceImgStream = sourceImagePart.GetStream(FileMode.Open, FileAccess.Read))
        using (Stream newImgStream = newImagePart.GetStream(FileMode.Create, FileAccess.Write))
        {
            sourceImgStream.CopyTo(newImgStream);
        }

        blip.Embed = targetPart.GetIdOfPart(newImagePart);
    }
}

private PartTypeInfo GetImagePartTypeFromContentType(string contentType)
{
    switch (contentType?.ToLowerInvariant())
    {
        case "image/png": return ImagePartType.Png;
        case "image/jpeg": return ImagePartType.Jpeg;
        case "image/gif": return ImagePartType.Gif;
        case "image/bmp": return ImagePartType.Bmp;
        case "image/tiff": return ImagePartType.Tiff;
        case "image/x-emf": return ImagePartType.Emf;
        case "image/x-wmf": return ImagePartType.Wmf;
        default: return ImagePartType.Png;
    }
}

#endregion

#region Convert DOCX -> PDF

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

#endregion

protected void GenerateQR(string SampleID)
{
    string baseUrl = Request.Url.GetLeftPart(UriPartial.Authority);
    string QRCodeFilePath = baseUrl + "/TestReport/TestReport-" + SampleID + ".pdf";
    string QRCodeFileName = SampleID + ".png";

    string barcodeFolderPath = Server.MapPath("~/TestReport/");
    if (!Directory.Exists(barcodeFolderPath))
        Directory.CreateDirectory(barcodeFolderPath);

    BarcodeWriter barcodeWriter = new BarcodeWriter();
    barcodeWriter.Format = BarcodeFormat.QR_CODE;
    Bitmap barcodeBitmap = barcodeWriter.Write(QRCodeFilePath);
    string barcodeFileName = QRCodeFileName;
    string barcodeFilePath = Path.Combine(barcodeFolderPath, barcodeFileName);
    barcodeBitmap.Save(barcodeFilePath);
}

public DataTable GetEquipmentNamesDepartmentWise(int departmentId)
{
    DataTable dt = new DataTable();
    string query = @"SELECT * FROM Calibration_Equipment WHERE DepartmentId = @DepartmentId";
    using (SqlConnection connection = new SqlConnection(connectionString))
    using (SqlCommand command = new SqlCommand(query, connection))
    {
        command.Parameters.AddWithValue("@DepartmentId", departmentId);
        try
        {
            connection.Open();
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                adapter.Fill(dt);
        }
        catch (Exception ex)
        {
            Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts",
                "<script> alert('Error: " + ex.Message.Replace("'", "\\'") + "'); </script>");
        }
    }
    return dt;
}

private string GetSafeValue(DataRow row, string columnName)
{
    if (!row.Table.Columns.Contains(columnName)) return "";
    return row[columnName] == DBNull.Value || row[columnName] == null ? "" : row[columnName].ToString();
}

private string GetSafeDate(DataRow row, string columnName)
{
    if (!row.Table.Columns.Contains(columnName)) return "";
    if (row[columnName] == DBNull.Value || row[columnName] == null) return "";
    DateTime parsed;
    if (DateTime.TryParse(row[columnName].ToString(), out parsed))
        return parsed.ToString("dd MMMM yyyy");
    return "";
}

private void FindAndReplaceOpenXML(WordprocessingDocument doc, string findText, string replaceText)
{
    if (string.IsNullOrEmpty(findText)) return;
    if (replaceText == null) replaceText = "";

    var mainPart = doc.MainDocumentPart;
    if (mainPart == null) return;

    ReplaceAllInElementOpenXML(mainPart.Document.Body, findText, replaceText);

    foreach (var headerPart in mainPart.HeaderParts)
        if (headerPart.Header != null)
            ReplaceAllInElementOpenXML(headerPart.Header, findText, replaceText);

    foreach (var footerPart in mainPart.FooterParts)
        if (footerPart.Footer != null)
            ReplaceAllInElementOpenXML(footerPart.Footer, findText, replaceText);
}

private void ReplaceAllInElementOpenXML(OpenXmlElement element, string findText, string replaceText)
{
    foreach (var paragraph in element.Descendants<Paragraph>().ToList())
        ReplaceInParagraphOpenXML(paragraph, findText, replaceText);
}

private bool ReplaceInParagraphOpenXML(Paragraph paragraph, string findText, string replaceText)
{
    var runs = paragraph.Descendants<Run>().ToList();
    if (runs.Count == 0) return false;

    foreach (var run in runs)
    {
        var textElement = run.Descendants<WordText>().FirstOrDefault();
        if (textElement != null && textElement.Text.Contains(findText))
        {
            textElement.Text = textElement.Text.Replace(findText, replaceText);
            textElement.Space = SpaceProcessingModeValues.Preserve;
            return true;
        }
    }

    string fullText = string.Join("", runs.Select(r => r.Descendants<WordText>().FirstOrDefault()?.Text ?? ""));
    if (!fullText.Contains(findText)) return false;

    string newFullText = fullText.Replace(findText, replaceText);

    WordText firstTextEl = null;
    foreach (var run in runs)
    {
        var textEl = run.Descendants<WordText>().FirstOrDefault();
        if (textEl == null) continue;
        if (firstTextEl == null)
        {
            firstTextEl = textEl;
            textEl.Text = newFullText;
            textEl.Space = SpaceProcessingModeValues.Preserve;
        }
        else
        {
            textEl.Text = "";
        }
    }

    return firstTextEl != null;
}

private string GetParagraphFullText(Paragraph paragraph)
{
    return string.Join("", paragraph.Descendants<WordText>().Select(t => t.Text));
}

private Paragraph FindParagraphContaining(OpenXmlElement root, string placeholder)
{
    foreach (var para in root.Descendants<Paragraph>())
    {
        if (GetParagraphFullText(para).Contains(placeholder))
            return para;
    }
    return null;
}

private void CleanupUnresolvedPlaceholders(WordprocessingDocument doc)
{
    var mainPart = doc.MainDocumentPart;
    if (mainPart == null) return;

    var regex = new System.Text.RegularExpressions.Regex(@"\{[A-Za-z][A-Za-z0-9_.\*:'/ ]{0,60}\}");

    void CleanElement(OpenXmlElement element)
    {
        foreach (var paragraph in element.Descendants<Paragraph>().ToList())
        {
            string fullText = GetParagraphFullText(paragraph);
            if (string.IsNullOrEmpty(fullText)) continue;

            var matches = regex.Matches(fullText);
            foreach (System.Text.RegularExpressions.Match m in matches)
            {
                if (GetParagraphFullText(paragraph).Contains(m.Value))
                    ReplaceInParagraphOpenXML(paragraph, m.Value, "");
            }
        }
    }

    CleanElement(mainPart.Document.Body);
    foreach (var headerPart in mainPart.HeaderParts)
        if (headerPart.Header != null) CleanElement(headerPart.Header);
    foreach (var footerPart in mainPart.FooterParts)
        if (footerPart.Footer != null) CleanElement(footerPart.Footer);
}

private PartTypeInfo GetImagePartTypeFromExtension(string filePath)
{
    switch (Path.GetExtension(filePath).ToLowerInvariant())
    {
        case ".png": return ImagePartType.Png;
        case ".jpg":
        case ".jpeg": return ImagePartType.Jpeg;
        case ".gif": return ImagePartType.Gif;
        case ".bmp": return ImagePartType.Bmp;
        default: return ImagePartType.Png;
    }
}

private Drawing CreateImageDrawing(MainDocumentPart mainPart, string imagePath, double widthInches, double heightInches, string imageDescription)
{
    PartTypeInfo imageType = GetImagePartTypeFromExtension(imagePath);
    ImagePart imagePart = mainPart.AddImagePart(imageType);
    using (FileStream fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
    {
        imagePart.FeedData(fs);
    }
    string relationshipId = mainPart.GetIdOfPart(imagePart);

    long widthEmu = (long)(widthInches * 914400);
    long heightEmu = (long)(heightInches * 914400);
    uint id = (uint)_drawingIdCounter++;

    return new Drawing(
        new DW.Inline(
            new DW.Extent() { Cx = widthEmu, Cy = heightEmu },
            new DW.EffectExtent() { LeftEdge = 0L, TopEdge = 0L, RightEdge = 0L, BottomEdge = 0L },
            new DW.DocProperties() { Id = id, Name = "Picture " + id, Description = imageDescription ?? "" },
            new DW.NonVisualGraphicFrameDrawingProperties(new A.GraphicFrameLocks() { NoChangeAspect = true }),
            new A.Graphic(
                new A.GraphicData(
                    new PIC.Picture(
                        new PIC.NonVisualPictureProperties(
                            new PIC.NonVisualDrawingProperties() { Id = 0U, Name = "Picture " + id },
                            new PIC.NonVisualPictureDrawingProperties()),
                        new PIC.BlipFill(
                            new A.Blip() { Embed = relationshipId },
                            new A.Stretch(new A.FillRectangle())),
                        new PIC.ShapeProperties(
                            new A.Transform2D(
                                new A.Offset() { X = 0L, Y = 0L },
                                new A.Extents() { Cx = widthEmu, Cy = heightEmu }),
                            new A.PresetGeometry(new A.AdjustValueList()) { Preset = A.ShapeTypeValues.Rectangle })
                    )
                )
                { Uri = "http://schemas.openxmlformats.org/drawingml/2006/picture" }
            )
        )
        {
            DistanceFromTop = 0U,
            DistanceFromBottom = 0U,
            DistanceFromLeft = 0U,
            DistanceFromRight = 0U
        }
    );
}

private void InsertSingleImageOpenXML(WordprocessingDocument doc, string placeholder, string imagePath, double widthInches, double heightInches)
{
    var mainPart = doc.MainDocumentPart;
    var body = mainPart.Document.Body;

    Paragraph targetParagraph = FindParagraphContaining(body, placeholder);
    if (targetParagraph == null) return;

    ReplaceInParagraphOpenXML(targetParagraph, placeholder, "");

    if (!File.Exists(imagePath)) return;

    Run imageRun = new Run();
    imageRun.AppendChild(CreateImageDrawing(mainPart, imagePath, widthInches, heightInches, "QRCode"));
    targetParagraph.AppendChild(imageRun);

    if (targetParagraph.ParagraphProperties == null)
        targetParagraph.ParagraphProperties = new ParagraphProperties();
    targetParagraph.ParagraphProperties.Justification = new Justification() { Val = JustificationValues.Center };
}

private void InsertGalleryImagesOpenXML(WordprocessingDocument doc, string placeholder, List<Tuple<string, string>> imageData, double imageWidthInches = 1.6, double imageHeightInches = 1.6)
{
    var mainPart = doc.MainDocumentPart;
    var body = mainPart.Document.Body;

    Paragraph targetParagraph = FindParagraphContaining(body, placeholder);
    if (targetParagraph == null) return;

    ReplaceInParagraphOpenXML(targetParagraph, placeholder, "");

    if (imageData == null || imageData.Count == 0) return;

    const int imagesPerRow = 2;
    int totalImages = imageData.Count;
    int rows = (int)Math.Ceiling((double)totalImages / imagesPerRow);
    int colWidth = USABLE_WIDTH_TWIPS / imagesPerRow;

    Table table = new Table();
    table.AppendChild(new TableProperties(
        new TableBorders(
            new TopBorder() { Val = BorderValues.Single, Size = 4 },
            new BottomBorder() { Val = BorderValues.Single, Size = 4 },
            new LeftBorder() { Val = BorderValues.Single, Size = 4 },
            new RightBorder() { Val = BorderValues.Single, Size = 4 },
            new InsideHorizontalBorder() { Val = BorderValues.Single, Size = 4 },
            new InsideVerticalBorder() { Val = BorderValues.Single, Size = 4 }
        ),
        new TableLayout() { Type = TableLayoutValues.Fixed },
        new TableWidth() { Width = USABLE_WIDTH_TWIPS.ToString(), Type = TableWidthUnitValues.Dxa },
        new TableJustification() { Val = TableRowAlignmentValues.Center }
    ));

    TableGrid grid = new TableGrid();
    for (int i = 0; i < imagesPerRow; i++)
        grid.AppendChild(new GridColumn() { Width = colWidth.ToString() });
    table.AppendChild(grid);

    int imageIndex = 0;
    for (int r = 0; r < rows; r++)
    {
        TableRow tableRow = new TableRow();
        bool mergeThisRow = (r == rows - 1) && (totalImages % imagesPerRow == 1);

        for (int col = 0; col < imagesPerRow; col++)
        {
            if (mergeThisRow && col == 1) continue;

            TableCell cell = new TableCell();
            TableCellProperties cellProps = new TableCellProperties(
                new TableCellVerticalAlignment() { Val = TableVerticalAlignmentValues.Center },
                new TableCellMargin(
                    new TopMargin() { Width = "100", Type = TableWidthUnitValues.Dxa },
                    new BottomMargin() { Width = "100", Type = TableWidthUnitValues.Dxa },
                    new DocumentFormat.OpenXml.Wordprocessing.LeftMargin() { Width = "100", Type = TableWidthUnitValues.Dxa },
                    new DocumentFormat.OpenXml.Wordprocessing.RightMargin() { Width = "100", Type = TableWidthUnitValues.Dxa })
            );
            if (mergeThisRow && col == 0)
                cellProps.AppendChild(new GridSpan() { Val = imagesPerRow });
            cell.AppendChild(cellProps);

            if (imageIndex < totalImages)
            {
                string imagePath = imageData[imageIndex].Item1;
                string imageName = imageData[imageIndex].Item2;

                Paragraph imgPara = new Paragraph();
                imgPara.ParagraphProperties = new ParagraphProperties(new Justification() { Val = JustificationValues.Center });

                if (File.Exists(imagePath))
                {
                    Run imgRun = new Run();
                    imgRun.AppendChild(CreateImageDrawing(mainPart, imagePath, imageWidthInches, imageHeightInches, imageName));
                    imgPara.AppendChild(imgRun);
                }
                else
                {
                    Run missingRun = new Run();
                    missingRun.AppendChild(new RunProperties(new FontSize() { Val = "18" }));
                    missingRun.AppendChild(new WordText() { Text = $"Missing: {imageName}", Space = SpaceProcessingModeValues.Preserve });
                    imgPara.AppendChild(missingRun);
                }
                cell.AppendChild(imgPara);

                Paragraph captionPara = new Paragraph();
                captionPara.ParagraphProperties = new ParagraphProperties(new Justification() { Val = JustificationValues.Center });
                Run captionRun = new Run();
                captionRun.AppendChild(new RunProperties(new RunFonts() { Ascii = "Arial", HighAnsi = "Arial" }, new FontSize() { Val = "20" }));
                captionRun.AppendChild(new WordText() { Text = imageName, Space = SpaceProcessingModeValues.Preserve });
                captionPara.AppendChild(captionRun);
                cell.AppendChild(captionPara);

                imageIndex++;
            }
            else
            {
                cell.AppendChild(new Paragraph());
            }

            tableRow.AppendChild(cell);
        }

        table.AppendChild(tableRow);
    }

    targetParagraph.Parent.InsertAfter(table, targetParagraph);
}

    }
}

*/
