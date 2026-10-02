using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using LIMS.DAL;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using ZXing;
using A = DocumentFormat.OpenXml.Drawing;
using DW = DocumentFormat.OpenXml.Drawing.Wordprocessing;
using PIC = DocumentFormat.OpenXml.Drawing.Pictures;
using Drawing = DocumentFormat.OpenXml.Wordprocessing.Drawing;
using Paragraph = DocumentFormat.OpenXml.Wordprocessing.Paragraph;
using Run = DocumentFormat.OpenXml.Wordprocessing.Run;
using Table = DocumentFormat.OpenXml.Wordprocessing.Table;
using TableCell = DocumentFormat.OpenXml.Wordprocessing.TableCell;
using TableRow = DocumentFormat.OpenXml.Wordprocessing.TableRow;
using Text = DocumentFormat.OpenXml.Wordprocessing.Text;

namespace LIMS
{
    public partial class GenerateInspectionReport : System.Web.UI.Page
    {
        private IAT _dal = new IAT();
        private uint _imgId = 1;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            try
            {
                if (string.IsNullOrEmpty(Request.QueryString["ID"]))
                {
                    ShowAlertAndClose("Inspection Report ID not provided");
                    return;
                }

                int inspectionReportId = Convert.ToInt32(Request.QueryString["ID"]);
                DataTable dtReport = _dal.GetInspectionReportById(inspectionReportId);

                if (dtReport == null || dtReport.Rows.Count == 0)
                {
                    ShowAlertAndClose("Inspection Report not found");
                    return;
                }

                DataRow d = dtReport.Rows[0];

                string templatePath = Server.MapPath("~/InputFiles/IAT_InspectionReportTemplate.docx");
                if (!File.Exists(templatePath))
                {
                    ShowAlertAndClose("Template not found: IAT_InspectionReportTemplate.docx");
                    return;
                }

                string fileName = $"InspectionReport_{SanitizeFileName(GetVal(d, "ReportNo"))}_{SanitizeFileName(GetVal(d, "WorkOrderNo"))}_{inspectionReportId}.docx";

                string outputFolder = Server.MapPath("~/GeneratedInspectionReports");
                if (!Directory.Exists(outputFolder))
                    Directory.CreateDirectory(outputFolder);

                string outputPath = Path.Combine(outputFolder, fileName);

                string appBaseUrl = ConfigurationManager.AppSettings["AppBaseUrl"]
                                    ?? Request.Url.GetLeftPart(UriPartial.Authority);
                string reportQRUrl = $"{appBaseUrl}/ViewInspectionReport.aspx?InspectionReportID={inspectionReportId}";

                GenerateReport(inspectionReportId, templatePath, outputPath, d, reportQRUrl);

                try
                {
                    _dal.UpdateInspectionReportQRLink(inspectionReportId, reportQRUrl);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"QR link update error: {ex.Message}");
                }

                SendFileToClient(outputPath, fileName);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GenerateInspectionReport Error: {ex.Message}");
                if (ex.InnerException != null)
                    System.Diagnostics.Debug.WriteLine($"Inner Exception: {ex.InnerException.Message}");

                try
                {
                    if (!Response.IsClientConnected)
                        return;

                    Response.Clear();
                    Response.ContentType = "text/html";

                    string errorMsg = "Error generating inspection report: " + ex.Message;
                    if (ex.InnerException != null)
                        errorMsg += "\\nInner Exception: " + ex.InnerException.Message;

                    string script = $"<script>alert('{errorMsg.Replace("'", "\\'")}'); window.close();</script>";
                    Response.Write(script);
                    Response.Flush();
                }
                catch
                {
                }
                finally
                {
                    try { Response.End(); } catch { }
                }
            }
        }

        private string SanitizeFileName(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            foreach (char c in Path.GetInvalidFileNameChars())
                value = value.Replace(c, '_');
            return value;
        }

        private void ShowAlertAndClose(string message)
        {
            try
            {
                if (!Response.IsClientConnected)
                    return;

                Response.Clear();
                Response.ContentType = "text/html";
                string safeMessage = message.Replace("'", "\\'").Replace("\r", "").Replace("\n", " ");
                Response.Write($"<script>alert('{safeMessage}'); window.close();</script>");
                Response.Flush();
            }
            catch
            {
            }
            finally
            {
                try { Response.End(); } catch { }
            }
        }

        private void SendFileToClient(string filePath, string fileName)
        {
            try
            {
                if (!Response.IsClientConnected)
                    return;

                Response.Clear();
                Response.Buffer = false;
                Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                Response.AppendHeader("Content-Disposition", $"attachment; filename=\"{fileName}\"");
                Response.AppendHeader("Content-Length", new FileInfo(filePath).Length.ToString());
                Response.WriteFile(filePath);
                Response.Flush();
            }
            catch (HttpException ex)
            {
                System.Diagnostics.Debug.WriteLine($"Client disconnected during file send: {ex.Message}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error sending file: {ex.Message}");
                throw;
            }
            finally
            {
                try { Response.End(); } catch { }
            }
        }

        private void GenerateReport(int inspectionReportId, string templatePath, string outputPath, DataRow d, string qrUrl)
        {
            _imgId = 1;
            File.Copy(templatePath, outputPath, true);

            using (WordprocessingDocument doc = WordprocessingDocument.Open(outputPath, true))
            {
                var mainPart = doc.MainDocumentPart;
                var body = mainPart.Document.Body;

                ReplaceInElement(body, "{WorkOrederNumber}", GetVal(d, "WorkOrderNo"));
                ReplaceInElement(body, "{ReportNumber}", GetVal(d, "ReportNo"));
                ReplaceInElement(body, "{CompanyName}", GetVal(d, "CompanyName"));
                ReplaceInElement(body, "{CompanyAddress}", GetVal(d, "CompanyAddress"));
                ReplaceInElement(body, "{LetterNumber}", GetVal(d, "LetterNo"));
                ReplaceInElement(body, "{ProductName}", GetVal(d, "ProductName"));
                ReplaceInElement(body, "{ProductBrand}", GetVal(d, "ProductBrand"));
                ReplaceInElement(body, "{ProductType}", GetVal(d, "ProductType"));
                ReplaceInElement(body, "{ProductSpecification}", GetVal(d, "ProductSpecification"));
                ReplaceInElement(body, "{Locationtobeinspected}", GetVal(d, "InspectedLocation"));
                ReplaceInElement(body, "{TrafficClassification}", GetVal(d, "RoadClassification"));
                ReplaceInElement(body, "{Inspectedarea}", GetVal(d, "TotalAreaInspected"));
                ReplaceInElement(body, "{Inspectedpoint}", GetVal(d, "NumberOfPointsInspected"));
                ReplaceInElement(body, "{DateOfInspection}", GetDate(d, "InspectionDate"));
                ReplaceInElement(body, "{StandardDocument}", GetVal(d, "StandardDocument"));
                ReplaceInElement(body, "{Standard,specification}", GetVal(d, "StandardDocument"));
                ReplaceInElement(body, "{Note}", GetVal(d, "Notes"));
                ReplaceInElement(body, "{streetlightingresult}", GetVal(d, "ConclusionResult"));
                ReplaceInElement(body, "{ApprovalDate}", DateTime.Now.ToString("dd-MMM-yyyy"));

                InsertToolsTable(body, "{InspectionEquipment}", GetVal(d, "ToolsJSON"));
                InsertPicturesGrid(mainPart, "{images}", GetVal(d, "PicturesJSON"));
                InsertConclusionTable(body, "{OverallConclusion}", GetVal(d, "ConclusionsJSON"));
                InsertTestingAndMeasurementSection(mainPart, "{TestingAndMeasurement}",
                    GetVal(d, "AreaDescriptionsJSON"), GetVal(d, "LayoutImagesJSON"),
                    GetVal(d, "MeasurementsJSON"), GetVal(d, "SummaryJSON"),
                    GetVal(d, "MeasurementResultNotes"), GetVal(d, "AppendixJSON"));

                string qrPath = GenerateQRCodeImage(qrUrl, inspectionReportId);
                InsertImageAtAllPlaceholders(mainPart, body, "{QR_Code}", qrPath, 800100L, 800100L);

                mainPart.Document.Save();
            }
        }

        private void ReplaceInElement(OpenXmlElement element, string placeholder, string value)
        {
            value = value ?? "";

            foreach (var para in element.Descendants<Paragraph>().ToList())
            {
                var textNodes = para.Descendants<Text>().ToList();

                bool replaced = false;
                foreach (var t in textNodes)
                {
                    if (t.Text.Contains(placeholder))
                    {
                        t.Text = t.Text.Replace(placeholder, value);
                        t.Space = SpaceProcessingModeValues.Preserve;
                        replaced = true;
                    }
                }
                if (replaced) continue;

                var runs = para.Elements<Run>().ToList();
                if (runs.Count < 2) continue;

                string combined = string.Concat(runs.SelectMany(r => r.Elements<Text>()).Select(t => t.Text));
                if (!combined.Contains(placeholder)) continue;

                string newText = combined.Replace(placeholder, value);
                var firstRun = runs[0];
                foreach (var t in firstRun.Elements<Text>().ToList()) t.Remove();
                firstRun.AppendChild(new Text(newText) { Space = SpaceProcessingModeValues.Preserve });
                for (int i = 1; i < runs.Count; i++) runs[i].Remove();
            }
        }

        private void InsertToolsTable(OpenXmlElement body, string placeholder, string json)
        {
            if (string.IsNullOrWhiteSpace(json)) { ReplaceInElement(body, placeholder, ""); return; }

            JArray arr;
            try { arr = JArray.Parse(json); } catch { ReplaceInElement(body, placeholder, ""); return; }
            if (arr.Count == 0) { ReplaceInElement(body, placeholder, ""); return; }

            var para = FindParagraph(body, placeholder);
            if (para == null) return;

            int[] widths = { 10, 90 };
            var table = BuildTable(widths);
            table.AppendChild(BuildHeaderRow(new[] { "No", "Inspection Equipment / Tool Name" }, fontSizeHp: "20"));

            foreach (var item in arr)
            {
                var row = new TableRow();
                row.AppendChild(MakeCell(item["SNo"]?.ToString() ?? "", true, false, null, "20"));
                row.AppendChild(MakeCell(item["ToolName"]?.ToString() ?? "", false, false, null, "20"));
                table.AppendChild(row);
            }

            para.InsertAfterSelf(table);
            para.Remove();
        }

        private void InsertConclusionTable(OpenXmlElement body, string placeholder, string json)
        {
            if (string.IsNullOrWhiteSpace(json)) { ReplaceInElement(body, placeholder, "No conclusion available."); return; }

            JArray arr;
            try { arr = JArray.Parse(json); } catch { ReplaceInElement(body, placeholder, "Error loading conclusion."); return; }
            if (arr.Count == 0) { ReplaceInElement(body, placeholder, "No conclusion available."); return; }

            var para = FindParagraph(body, placeholder);
            if (para == null) return;

            int[] widths = { 10, 35, 35, 20 };
            var table = BuildTable(widths);
            table.AppendChild(BuildHeaderRow(new[] { "Clause", "Inspection Description", "Standard / Method", "Result" }, fontSizeHp: "18"));

            foreach (var item in arr)
            {
                var row = new TableRow();
                row.AppendChild(MakeCell(item["Clause"]?.ToString() ?? "", true, false, null, "18"));
                row.AppendChild(MakeCell(item["InspectionDescription"]?.ToString() ?? "", false, false, null, "18"));
                row.AppendChild(MakeCell(item["StandardMethod"]?.ToString() ?? "", false, false, null, "18"));
                row.AppendChild(MakeCell(item["Result"]?.ToString() ?? "", true, true, null, "18"));
                table.AppendChild(row);
            }

            para.InsertAfterSelf(table);
            para.Remove();
        }

        private void InsertTestingAndMeasurementSection(MainDocumentPart mainPart, string placeholder,
            string areaJson, string layoutJson, string measurementJson, string summaryJson,
            string measurementNotes, string appendixJson)
        {
            var body = mainPart.Document.Body;
            var anchorPara = FindParagraph(body, placeholder);
            if (anchorPara == null) return;

            Paragraph cursor = anchorPara;

            cursor = InsertHeadingAfter(cursor, "a. Description of the Area Being Measured");
            cursor = InsertAreaDescriptionTable(cursor, areaJson);

            cursor = InsertHeadingAfter(cursor, "b. Measurement Layout");
            cursor = InsertLayoutImagesGrid(mainPart, cursor, layoutJson);

            cursor = InsertHeadingAfter(cursor, "c. Measurement Results");
            cursor = InsertMeasurementTable(cursor, measurementJson);

            cursor = InsertHeadingAfter(cursor, "d. Summary of Results");
            cursor = InsertSummaryTable(cursor, summaryJson);

            if (!string.IsNullOrWhiteSpace(measurementNotes))
                cursor = InsertPlainParagraphAfter(cursor, "Notes: " + measurementNotes, italic: true);

            cursor = InsertHeadingAfter(cursor, "5. Appendix");
            cursor = InsertAppendixGrid(mainPart, cursor, appendixJson);

            anchorPara.Remove();
        }

        private Paragraph InsertHeadingAfter(Paragraph after, string headingText)
        {
            var run = new Run(
                new RunProperties(new Bold(), new FontSize { Val = "22" }),
                new Text(headingText) { Space = SpaceProcessingModeValues.Preserve });
            var para = new Paragraph(run);
            after.InsertAfterSelf(para);
            return para;
        }

        private Paragraph InsertPlainParagraphAfter(Paragraph after, string text, bool italic = false)
        {
            var rProps = new RunProperties(new FontSize { Val = "20" });
            if (italic) rProps.PrependChild(new Italic());
            var run = new Run(rProps, new Text(text) { Space = SpaceProcessingModeValues.Preserve });
            var para = new Paragraph(run);
            after.InsertAfterSelf(para);
            return para;
        }

        private Paragraph InsertAreaDescriptionTable(Paragraph after, string json)
        {
            var holder = new Paragraph();
            after.InsertAfterSelf(holder);

            if (string.IsNullOrWhiteSpace(json)) { holder.Remove(); return after; }

            JArray arr;
            try { arr = JArray.Parse(json); } catch { holder.Remove(); return after; }
            if (arr.Count == 0) { holder.Remove(); return after; }

            int[] widths = { 50, 50 };
            var table = BuildTable(widths);
            foreach (var item in arr)
            {
                var row = new TableRow();
                row.AppendChild(MakeCell(item["Label"]?.ToString() ?? "", false, true, null, "20"));
                row.AppendChild(MakeCell(item["Value"]?.ToString() ?? "", true, false, null, "20"));
                table.AppendChild(row);
            }

            holder.InsertAfterSelf(table);
            holder.Remove();
            return GetTrailingParagraph(table);
        }

        private Paragraph InsertMeasurementTable(Paragraph after, string json)
        {
            var holder = new Paragraph();
            after.InsertAfterSelf(holder);

            if (string.IsNullOrWhiteSpace(json)) { holder.Remove(); return after; }

            JArray arr;
            try { arr = JArray.Parse(json); } catch { holder.Remove(); return after; }
            if (arr.Count == 0) { holder.Remove(); return after; }

            int[] widths = { 20, 27, 27, 26 };
            var table = BuildTable(widths);
            table.AppendChild(BuildHeaderRow(new[] { "Point No.", "Illuminance (lux)", "Luminance (cd/m2)", "Notes" }, fontSizeHp: "18"));

            foreach (var item in arr)
            {
                var row = new TableRow();
                row.AppendChild(MakeCell(item["PointNo"]?.ToString() ?? "", true, false, null, "18"));
                row.AppendChild(MakeCell(item["Illuminance"]?.ToString() ?? "", true, false, null, "18"));
                row.AppendChild(MakeCell(item["Luminance"]?.ToString() ?? "", true, false, null, "18"));
                row.AppendChild(MakeCell(item["Notes"]?.ToString() ?? "", false, false, null, "18"));
                table.AppendChild(row);
            }

            holder.InsertAfterSelf(table);
            holder.Remove();
            return GetTrailingParagraph(table);
        }

        private Paragraph InsertSummaryTable(Paragraph after, string json)
        {
            var holder = new Paragraph();
            after.InsertAfterSelf(holder);

            if (string.IsNullOrWhiteSpace(json)) { holder.Remove(); return after; }

            JArray arr;
            try { arr = JArray.Parse(json); } catch { holder.Remove(); return after; }
            if (arr.Count == 0) { holder.Remove(); return after; }

            var table = BuildTable(null);
            table.AppendChild(BuildHeaderRow(
                new[] { "Measurement Point", "Average", "Minimum", "Maximum", "Standard Average", "Conclusion" },
                fontSizeHp: "18"));

            foreach (var item in arr)
            {
                var row = new TableRow();
                row.AppendChild(MakeCell(item["MeasurementPoint"]?.ToString() ?? "", false, true, null, "18"));
                row.AppendChild(MakeCell(item["AverageValue"]?.ToString() ?? "", true, false, null, "18"));
                row.AppendChild(MakeCell(item["MinimumValue"]?.ToString() ?? "", true, false, null, "18"));
                row.AppendChild(MakeCell(item["MaximumValue"]?.ToString() ?? "", true, false, null, "18"));
                row.AppendChild(MakeCell(item["StandardAverage"]?.ToString() ?? "", true, false, null, "18"));
                row.AppendChild(MakeCell(item["Conclusion"]?.ToString() ?? "", true, false, null, "18"));
                table.AppendChild(row);
            }

            holder.InsertAfterSelf(table);
            holder.Remove();
            return GetTrailingParagraph(table);
        }

        private Paragraph InsertLayoutImagesGrid(MainDocumentPart mainPart, Paragraph after, string json)
        {
            return InsertCaptionedImagesGrid(mainPart, after, json, "Caption", null);
        }

        private Paragraph InsertAppendixGrid(MainDocumentPart mainPart, Paragraph after, string json)
        {
            return InsertCaptionedImagesGrid(mainPart, after, json, "Title", null);
        }

        private Paragraph InsertPicturesGrid(MainDocumentPart mainPart, string placeholder, string json)
        {
            var body = mainPart.Document.Body;
            var para = FindParagraph(body, placeholder);
            if (para == null) return null;

            if (string.IsNullOrWhiteSpace(json)) { para.Remove(); return null; }

            JArray arr;
            try { arr = JArray.Parse(json); } catch { para.Remove(); return null; }
            if (arr.Count == 0) { para.Remove(); return null; }

            var table = BuildImageGridTable(mainPart, arr, "Label", "Caption");
            if (table == null) { para.Remove(); return null; }

            para.InsertAfterSelf(table);
            para.Remove();
            return GetTrailingParagraph(table);
        }

        private Paragraph InsertCaptionedImagesGrid(MainDocumentPart mainPart, Paragraph after, string json,
            string captionField, string secondCaptionField)
        {
            var holder = new Paragraph();
            after.InsertAfterSelf(holder);

            if (string.IsNullOrWhiteSpace(json)) { holder.Remove(); return after; }

            JArray arr;
            try { arr = JArray.Parse(json); } catch { holder.Remove(); return after; }
            if (arr.Count == 0) { holder.Remove(); return after; }

            var table = BuildImageGridTable(mainPart, arr, captionField, secondCaptionField);
            if (table == null) { holder.Remove(); return after; }

            holder.InsertAfterSelf(table);
            holder.Remove();
            return GetTrailingParagraph(table);
        }

        private Table BuildImageGridTable(MainDocumentPart mainPart, JArray arr, string topCaptionField, string bottomCaptionField)
        {
            var validItems = new List<JObject>();
            foreach (JObject item in arr)
            {
                try
                {
                    string fp = HttpContext.Current.Server.MapPath("~/" + item["FilePath"]?.ToString());
                    if (File.Exists(fp)) validItems.Add(item);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error mapping image path: {ex.Message}");
                }
            }

            if (validItems.Count == 0) return null;

            const int imagesPerRow = 2;
            const long maxW = 2794000L;
            const long maxH = 2286000L;
            int rows = (int)Math.Ceiling((double)validItems.Count / imagesPerRow);

            var tblProps = new TableProperties(
                new TableBorders(
                    new TopBorder { Val = BorderValues.None },
                    new BottomBorder { Val = BorderValues.None },
                    new LeftBorder { Val = BorderValues.None },
                    new RightBorder { Val = BorderValues.None },
                    new InsideHorizontalBorder { Val = BorderValues.None },
                    new InsideVerticalBorder { Val = BorderValues.None }
                ),
                new TableWidth { Width = "5000", Type = TableWidthUnitValues.Pct }
            );
            var table = new Table();
            table.AppendChild(tblProps);

            int idx = 0;
            for (int r = 0; r < rows; r++)
            {
                var row = new TableRow();
                for (int c = 0; c < imagesPerRow; c++)
                {
                    var cell = new TableCell();

                    if (idx < validItems.Count)
                    {
                        var item = validItems[idx++];
                        string topCaption = topCaptionField != null ? item[topCaptionField]?.ToString() : null;
                        string bottomCaption = bottomCaptionField != null ? item[bottomCaptionField]?.ToString() : null;
                        string imgPath = HttpContext.Current.Server.MapPath("~/" + item["FilePath"]?.ToString());

                        if (!string.IsNullOrWhiteSpace(topCaption))
                        {
                            var capPara = new Paragraph(
                                new ParagraphProperties(new Justification { Val = JustificationValues.Center }),
                                new Run(new RunProperties(new Bold(), new FontSize { Val = "18" }),
                                    new Text(topCaption) { Space = SpaceProcessingModeValues.Preserve }));
                            cell.AppendChild(capPara);
                        }

                        var imgPara = new Paragraph(
                            new ParagraphProperties(new Justification { Val = JustificationValues.Center }));

                        try
                        {
                            long cx = maxW, cy = maxH;
                            try
                            {
                                using (var bmp = new System.Drawing.Bitmap(imgPath))
                                {
                                    float ratio = (float)bmp.Width / bmp.Height;
                                    long wEmu = (long)(bmp.Width * 914400L / 96);
                                    long hEmu = (long)(bmp.Height * 914400L / 96);
                                    if (wEmu > maxW) { wEmu = maxW; hEmu = (long)(maxW / ratio); }
                                    if (hEmu > maxH) { hEmu = maxH; wEmu = (long)(maxH * ratio); }
                                    cx = wEmu; cy = hEmu;
                                }
                            }
                            catch (Exception ex)
                            {
                                System.Diagnostics.Debug.WriteLine($"Error getting image dimensions: {ex.Message}");
                            }

                            ImagePart imgPart = mainPart.AddImagePart(GetImagePartTypeInfo(imgPath));
                            using (var fs = new FileStream(imgPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                                imgPart.FeedData(fs);

                            imgPara.AppendChild(new Run(BuildDrawing(mainPart.GetIdOfPart(imgPart), cx, cy, _imgId++)));
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"BuildImageGridTable image error: {ex.Message}");
                            imgPara.AppendChild(new Run(new Text("[Image could not be loaded]")));
                        }

                        cell.AppendChild(imgPara);

                        if (!string.IsNullOrWhiteSpace(bottomCaption))
                        {
                            var capPara2 = new Paragraph(
                                new ParagraphProperties(new Justification { Val = JustificationValues.Center }),
                                new Run(new RunProperties(new Italic(), new FontSize { Val = "18" }),
                                    new Text(bottomCaption) { Space = SpaceProcessingModeValues.Preserve }));
                            cell.AppendChild(capPara2);
                        }
                    }
                    else
                    {
                        cell.AppendChild(new Paragraph());
                    }

                    row.AppendChild(cell);
                }
                table.AppendChild(row);
            }

            return table;
        }

        private Paragraph GetTrailingParagraph(Table table)
        {
            var trailing = new Paragraph();
            table.InsertAfterSelf(trailing);
            return trailing;
        }

        private void InsertImageAtAllPlaceholders(MainDocumentPart mainPart, OpenXmlElement searchIn,
            string placeholder, string imagePath, long cxEmu, long cyEmu)
        {
            if (string.IsNullOrEmpty(imagePath) || !File.Exists(imagePath))
            {
                ReplaceInElement(searchIn, placeholder, "");
                return;
            }

            var paras = FindAllParagraphs(searchIn, placeholder);
            foreach (var para in paras)
            {
                try
                {
                    ImagePart imgPart = mainPart.AddImagePart(GetImagePartTypeInfo(imagePath));
                    using (var fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                        imgPart.FeedData(fs);

                    foreach (var t in para.Descendants<Text>().ToList())
                        if (t.Text.Contains(placeholder))
                            t.Text = t.Text.Replace(placeholder, "");

                    foreach (var r in para.Elements<Run>()
                        .Where(r => !r.Descendants<Drawing>().Any()
                                    && string.IsNullOrEmpty(string.Concat(r.Elements<Text>().Select(t => t.Text))))
                        .ToList())
                        r.Remove();

                    para.AppendChild(new Run(BuildDrawing(mainPart.GetIdOfPart(imgPart), cxEmu, cyEmu, _imgId++)));
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"InsertImageAtAllPlaceholders error: {ex.Message}");
                }
            }
        }

        private Drawing BuildDrawing(string rId, long cx, long cy, uint id)
        {
            return new Drawing(
                new DW.Inline(
                    new DW.Extent { Cx = cx, Cy = cy },
                    new DW.EffectExtent { LeftEdge = 0L, TopEdge = 0L, RightEdge = 0L, BottomEdge = 0L },
                    new DW.DocProperties { Id = id, Name = $"Image{id}" },
                    new DW.NonVisualGraphicFrameDrawingProperties(
                        new A.GraphicFrameLocks { NoChangeAspect = true }),
                    new A.Graphic(
                        new A.GraphicData(
                            new PIC.Picture(
                                new PIC.NonVisualPictureProperties(
                                    new PIC.NonVisualDrawingProperties { Id = 0U, Name = $"Img{id}" },
                                    new PIC.NonVisualPictureDrawingProperties(
                                        new A.PictureLocks { NoChangeAspect = true })
                                ),
                                new PIC.BlipFill(
                                    new A.Blip { Embed = rId, CompressionState = A.BlipCompressionValues.Print },
                                    new A.Stretch(new A.FillRectangle())
                                ),
                                new PIC.ShapeProperties(
                                    new A.Transform2D(
                                        new A.Offset { X = 0L, Y = 0L },
                                        new A.Extents { Cx = cx, Cy = cy }),
                                    new A.PresetGeometry(new A.AdjustValueList())
                                    { Preset = A.ShapeTypeValues.Rectangle }
                                )
                            )
                        )
                        { Uri = "http://schemas.openxmlformats.org/drawingml/2006/picture" }
                    )
                )
                { DistanceFromTop = 0U, DistanceFromBottom = 0U, DistanceFromLeft = 0U, DistanceFromRight = 0U }
            );
        }

        private Table BuildTable(int[] colWidthPercents)
        {
            var table = new Table();
            var borders = new TableBorders(
                new TopBorder { Val = BorderValues.Single, Size = 4, Space = 0, Color = "000000" },
                new BottomBorder { Val = BorderValues.Single, Size = 4, Space = 0, Color = "000000" },
                new LeftBorder { Val = BorderValues.Single, Size = 4, Space = 0, Color = "000000" },
                new RightBorder { Val = BorderValues.Single, Size = 4, Space = 0, Color = "000000" },
                new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4, Space = 0, Color = "000000" },
                new InsideVerticalBorder { Val = BorderValues.Single, Size = 4, Space = 0, Color = "000000" }
            );
            var tblProps = new TableProperties(
                borders,
                new TableWidth { Width = "5000", Type = TableWidthUnitValues.Pct },
                new TableLayout { Type = TableLayoutValues.Autofit }
            );
            table.AppendChild(tblProps);

            if (colWidthPercents != null)
            {
                var tblGrid = new TableGrid();
                foreach (int w in colWidthPercents)
                    tblGrid.AppendChild(new GridColumn { Width = (w * 50).ToString() });
                table.AppendChild(tblGrid);
            }

            return table;
        }

        private TableRow BuildHeaderRow(string[] headers, string fontSizeHp = "18")
        {
            var row = new TableRow();
            foreach (string h in headers)
            {
                var cell = new TableCell();
                var tcProps = new TableCellProperties(
                    new Shading { Val = ShadingPatternValues.Clear, Fill = "D9D9D9", Color = "auto" },
                    new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center }
                );
                cell.AppendChild(tcProps);

                var rProps = new RunProperties(new Bold(), new FontSize { Val = fontSizeHp });
                var run = new Run();
                run.AppendChild(rProps);
                run.AppendChild(new Text(h) { Space = SpaceProcessingModeValues.Preserve });

                var para = new Paragraph(
                    new ParagraphProperties(new Justification { Val = JustificationValues.Center }),
                    run);
                cell.AppendChild(para);
                row.AppendChild(cell);
            }
            return row;
        }

        private TableCell MakeCell(string value, bool center, bool bold,
            string shadingHex = null, string fontSizeHp = "18")
        {
            var cell = new TableCell();
            var tcProps = new TableCellProperties(
                new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center }
            );
            if (shadingHex != null)
                tcProps.PrependChild(new Shading { Val = ShadingPatternValues.Clear, Fill = shadingHex, Color = "auto" });
            cell.AppendChild(tcProps);

            var rProps = new RunProperties(new FontSize { Val = fontSizeHp });
            if (bold) rProps.PrependChild(new Bold());
            var run = new Run();
            run.AppendChild(rProps);
            run.AppendChild(new Text(value ?? "") { Space = SpaceProcessingModeValues.Preserve });

            var para = new Paragraph();
            if (center)
                para.AppendChild(new ParagraphProperties(new Justification { Val = JustificationValues.Center }));
            para.AppendChild(run);
            cell.AppendChild(para);
            return cell;
        }

        private Paragraph FindParagraph(OpenXmlElement element, string placeholder)
        {
            return element.Descendants<Paragraph>()
                .FirstOrDefault(p => string.Concat(p.Descendants<Text>().Select(t => t.Text))
                                         .Contains(placeholder));
        }

        private List<Paragraph> FindAllParagraphs(OpenXmlElement element, string placeholder)
        {
            return element.Descendants<Paragraph>()
                .Where(p => string.Concat(p.Descendants<Text>().Select(t => t.Text))
                                       .Contains(placeholder))
                .ToList();
        }

        private string GetVal(DataRow row, string col)
        {
            try
            {
                return row.Table.Columns.Contains(col) && row[col] != DBNull.Value && row[col] != null
                    ? row[col].ToString() : "";
            }
            catch { return ""; }
        }

        private string GetDate(DataRow row, string col)
        {
            try
            {
                if (!row.Table.Columns.Contains(col) || row[col] == DBNull.Value || row[col] == null)
                    return "";
                return DateTime.TryParse(row[col].ToString(), out DateTime dt)
                    ? dt.ToString("dd-MMM-yyyy") : row[col].ToString();
            }
            catch { return ""; }
        }

        private PartTypeInfo GetImagePartTypeInfo(string filePath)
        {
            string ext = Path.GetExtension(filePath)?.ToLowerInvariant();
            switch (ext)
            {
                case ".jpg":
                case ".jpeg": return ImagePartType.Jpeg;
                case ".gif": return ImagePartType.Gif;
                case ".bmp": return ImagePartType.Bmp;
                default: return ImagePartType.Png;
            }
        }

        private string GenerateQRCodeImage(string url, int inspectionReportId)
        {
            string folderPath = Server.MapPath("~/QRCodeSave/");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string filePath = Path.Combine(folderPath, $"InspectionReport_{inspectionReportId}_QR.png");
            try
            {
                var writer = new BarcodeWriter
                {
                    Format = BarcodeFormat.QR_CODE,
                    Options = new ZXing.Common.EncodingOptions { Width = 250, Height = 250, Margin = 1 }
                };
                using (var bmp = writer.Write(url))
                    bmp.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"QR generation error: {ex.Message}");
            }
            return filePath;
        }
    }
}
