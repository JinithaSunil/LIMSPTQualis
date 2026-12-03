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

namespace LIMS
{
    public partial class LSPro_AttendanceList : System.Web.UI.Page
    {
        private LSPro_ApplicationBLL _bal = new LSPro_ApplicationBLL();

        private const string ReportFont = "Calibri";
        private const string ReportFontSize = "22"; // 11pt

        private const string DocNo = "TSQ-LSP-QAF-040";
        private const string EffectiveDate = "04/06/2014";
        private const string Revision = "00";

        [Serializable]
        public class AttendanceItem
        {
            public int No { get; set; }
            public string Name { get; set; }
            public string Dept { get; set; }
            public string SigOpen { get; set; }
            public string SigClose { get; set; }
        }

        private List<AttendanceItem> AttendanceList
        {
            get
            {
                if (Session["Attendance_List"] == null)
                    Session["Attendance_List"] = new List<AttendanceItem>();
                return (List<AttendanceItem>)Session["Attendance_List"];
            }
            set { Session["Attendance_List"] = value; }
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
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Session Timeout/ Employee Id not Getting!'); setTimeout(function() { window.location = 'Login.aspx'; }, 100); </script>");
                    return;
                }

                if (AppId <= 0)
                {
                    ShowAlert("ApplicationId is missing in the URL.");
                    return;
                }

                // Clear session to load fresh data from DB
                Session["Attendance_List"] = null;

                LoadHeaderData(AppId);
                LoadGridData(AppId);
            }
        }

        private void LoadHeaderData(int appId)
        {
            try
            {
                var header = _bal.GetAttendanceHeader(appId);
                if (header != null)
                {
                    txtTopic.Text = header.Topic;
                    txtDateAudit.Text = header.AuditDate;
                    txtOpenMeeting.Text = header.OpeningMeeting;
                    txtCloseMeeting.Text = header.ClosingMeeting;
                    txtLocation.Text = header.Location;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                ShowAlert("Error loading header data: " + ex.Message);
            }
        }

        private void LoadGridData(int appId)
        {
            try
            {
                var savedItems = _bal.GetAttendanceDetails(appId);
                if (savedItems != null && savedItems.Count > 0)
                {
                    AttendanceList = savedItems.Select(x => new AttendanceItem
                    {
                        No = x.No,
                        Name = x.Name,
                        Dept = x.Department,
                        SigOpen = x.SigOpen,
                        SigClose = x.SigClose
                    }).ToList();
                }
                BindGrid();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                ShowAlert("Error loading grid data: " + ex.Message);
            }
        }

        private void SaveGridToDatabase()
        {
            try
            {
                var dbItems = AttendanceList.Select(x => new LSPro_AttendanceDetail_Model
                {
                    ApplicationId = AppId,
                    No = x.No,
                    Name = x.Name,
                    Department = x.Dept,
                    SigOpen = x.SigOpen,
                    SigClose = x.SigClose
                }).ToList();

                _bal.SaveAttendanceDetails(AppId, dbItems);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                ShowAlert("Error saving grid to database: " + ex.Message);
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var item = BuildItemFromForm();
                if (item == null) return;

                var list = AttendanceList;
                item.No = list.Count == 0 ? 1 : list.Max(x => x.No) + 1;
                list.Add(item);
                AttendanceList = list;

                // SAVE TO DB IMMEDIATELY UPON ADD
                SaveGridToDatabase();

                ClearEntryFields();
                BindGrid();
                ShowMessage("Attendee added and saved.", true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                ShowAlert("Error adding row: " + ex.Message);
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                int idx;
                if (!int.TryParse(hfEditIndex.Value, out idx) || idx < 0)
                {
                    ShowAlert("No row selected for edit.");
                    return;
                }

                var item = BuildItemFromForm();
                if (item == null) return;

                var list = AttendanceList;
                if (idx >= list.Count) { ShowAlert("Row no longer exists."); return; }

                item.No = list[idx].No;
                list[idx] = item;
                AttendanceList = list;

                // SAVE TO DB UPON UPDATE
                SaveGridToDatabase();

                ExitEditMode();
                BindGrid();
                ShowMessage("Attendee updated and saved.", true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                ShowAlert("Error updating row: " + ex.Message);
            }
        }

        protected void btnCancelEdit_Click(object sender, EventArgs e)
        {
            ExitEditMode();
        }

        protected void gvAttendance_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int idx;
                if (!int.TryParse(Convert.ToString(e.CommandArgument), out idx)) return;

                var list = AttendanceList;

                if (e.CommandName == "DeleteRow")
                {
                    if (idx >= 0 && idx < list.Count)
                    {
                        list.RemoveAt(idx);
                        for (int i = 0; i < list.Count; i++) list[i].No = i + 1;
                        AttendanceList = list;

                        // SAVE TO DB UPON DELETE
                        SaveGridToDatabase();

                        if (hfEditIndex.Value == idx.ToString())
                            ExitEditMode();
                        BindGrid();
                        ShowMessage("Attendee deleted.", true);
                    }
                }
                else if (e.CommandName == "EditRow")
                {
                    if (idx >= 0 && idx < list.Count)
                    {
                        var item = list[idx];
                        txtName.Text = item.Name;
                        txtDept.Text = item.Dept;
                        txtSigOpen.Text = item.SigOpen;
                        txtSigClose.Text = item.SigClose;

                        hfEditIndex.Value = idx.ToString();
                        btnAdd.Visible = false;
                        btnUpdate.Visible = true;
                        btnCancelEdit.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                ShowAlert("Error processing grid command: " + ex.Message);
            }
        }

        protected void btnSaveData_Click(object sender, EventArgs e)
        {
            try
            {
                if (AppId <= 0)
                {
                    ShowAlert("ApplicationId is missing in the URL.");
                    return;
                }

                int employeeId = Convert.ToInt32(Session["EmployeeIdGet"]);
                var header = new LSPro_AttendanceHeader_Model
                {
                    ApplicationId = AppId,
                    Topic = txtTopic.Text.Trim(),
                    AuditDate = txtDateAudit.Text.Trim(),
                    OpeningMeeting = txtOpenMeeting.Text.Trim(),
                    ClosingMeeting = txtCloseMeeting.Text.Trim(),
                    Location = txtLocation.Text.Trim(),
                    CreatedBy = employeeId
                };

                _bal.SaveAttendanceHeader(AppId, header);
                SaveGridToDatabase();

                ShowMessage("All Data Saved Successfully!", true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                ShowAlert("Error saving data: " + ex.Message);
            }
        }

        private AttendanceItem BuildItemFromForm()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                ShowAlert("Name is required.");
                return null;
            }

            return new AttendanceItem
            {
                Name = txtName.Text.Trim(),
                Dept = txtDept.Text.Trim(),
                SigOpen = txtSigOpen.Text.Trim(),
                SigClose = txtSigClose.Text.Trim()
            };
        }

        private void ClearEntryFields()
        {
            txtName.Text = "";
            txtDept.Text = "";
            txtSigOpen.Text = "";
            txtSigClose.Text = "";
        }

        private void ExitEditMode()
        {
            hfEditIndex.Value = "-1";
            btnAdd.Visible = true;
            btnUpdate.Visible = false;
            btnCancelEdit.Visible = false;
            ClearEntryFields();
        }

        private void BindGrid()
        {
            gvAttendance.DataSource = AttendanceList;
            gvAttendance.DataBind();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Session["Attendance_List"] = null;
                _bal.SaveAttendanceDetails(AppId, new List<LSPro_AttendanceDetail_Model>());
                Response.Redirect("LSPro_AttendanceList.aspx?ApplicationId=" + AppId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                ShowAlert("Error clearing data: " + ex.Message);
            }
        }

        // ==========================================
        // DOCX / PDF GENERATION (Preserved from reference)
        // ==========================================
        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                if (AttendanceList.Count == 0)
                {
                    ShowAlert("Please add at least one attendee before generating.");
                    return;
                }

                //btnSaveData_Click(sender, e); // Auto save before generating

                string templatePath = Server.MapPath("~/InputFiles/LSPRO_Attendance_Template.docx");
                string outputFolder = Server.MapPath("~/GeneratedLetters/");

                if (!File.Exists(templatePath))
                {
                    ShowAlert("Template not found at: " + templatePath);
                    return;
                }
                if (!Directory.Exists(outputFolder))
                    Directory.CreateDirectory(outputFolder);

                string baseFileName = "LSPRO_Attendance_" + AppId;
                string docxPath = Path.Combine(outputFolder, baseFileName + ".docx");
                string pdfPath = Path.Combine(outputFolder, baseFileName + ".pdf");

                byte[] templateBytes = File.ReadAllBytes(templatePath);
                byte[] processedBytes = ProcessAttendanceDocument(templateBytes);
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

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            if (AppId <= 0) { ShowAlert("ApplicationId is missing."); return; }

            string baseFileName = "LSPRO_Attendance_" + AppId;
            string pdfPath = Path.Combine(Server.MapPath("~/GeneratedLetters/"), baseFileName + ".pdf");

            if (!File.Exists(pdfPath))
            {
                ShowAlert("Report is not generated yet. Please click 'Generate' first.");
                return;
            }

            string timestamp = DateTime.Now.Ticks.ToString();
            string script = $"<script>window.open('/GeneratedLetters/{baseFileName}.pdf?t={timestamp}', '_blank');</script>";
            ClientScript.RegisterStartupScript(this.GetType(), "OpenPDF", script);
        }

        private byte[] ProcessAttendanceDocument(byte[] templateBytes)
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
                        { "{Topic}",             txtTopic.Text.Trim() },
                        { "{AuditDate}",         txtDateAudit.Text.Trim() },
                        { "{OpeningMeeting}",    txtOpenMeeting.Text.Trim() },
                        { "{ClosingMeeting}",    txtCloseMeeting.Text.Trim() },
                        { "{Location}",          txtLocation.Text.Trim() },
                        { "{DocNo}",             DocNo },
                        { "{EffectiveDate}",     EffectiveDate },
                        { "{Revision}",          Revision },
                        { "{PageInfo}",          "1 of 1" }
                    };

                    foreach (var kvp in replacements)
                        FindAndReplace(body, kvp.Key, kvp.Value);

                    InsertAttendanceTable(body, AttendanceList);

                    foreach (var hp in mainPart.HeaderParts)
                        foreach (var kvp in replacements) FindAndReplace(hp.Header, kvp.Key, kvp.Value);
                    foreach (var fp in mainPart.FooterParts)
                        foreach (var kvp in replacements) FindAndReplace(fp.Footer, kvp.Key, kvp.Value);

                    mainPart.Document.Save();
                }
                return stream.ToArray();
            }
        }

        private void InsertAttendanceTable(Body body, List<AttendanceItem> items)
        {
            if (items == null || items.Count == 0) return;

            int[] widths = { 600, 2500, 2000, 1500, 1500 };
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
                var rp = new RunProperties(new RunFonts() { Ascii = "Calibri", HighAnsi = "Calibri", EastAsia = "Calibri" }, new FontSize() { Val = "24" });
                if (isBold) rp.AppendChild(new Bold());
                return rp;
            }

            TableRow headerRow = new TableRow();
            string[] headers = { "No", "NAME", "DEPARTMENT/ COMPANY", "OPENING MEETING\n(SIGNATURE)", "CLOSING MEETING\n(SIGNATURE)" };

            for (int i = 0; i < headers.Length; i++)
            {
                TableCell cell = new TableCell();
                cell.AppendChild(new TableCellProperties(new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = widths[i].ToString() }, new Shading { Fill = "D9D9D9" }, new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center }));
                Paragraph p = new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }));
                string[] headerLines = headers[i].Split('\n');
                for (int j = 0; j < headerLines.Length; j++)
                {
                    p.AppendChild(new Run(new WordText(headerLines[j]) { Space = SpaceProcessingModeValues.Preserve }) { RunProperties = CreateRunProps(true) });
                    if (j < headerLines.Length - 1) p.AppendChild(new Run(new Break()) { RunProperties = CreateRunProps(true) });
                }
                cell.AppendChild(p);
                headerRow.AppendChild(cell);
            }
            table.AppendChild(headerRow);

            foreach (var item in items)
            {
                TableRow dataRow = new TableRow();
                TableCell CreateCell(string text, int colIndex, JustificationValues? align = null)
                {
                    TableCell cell = new TableCell();
                    cell.AppendChild(new TableCellProperties(new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = widths[colIndex].ToString() }, new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center }));
                    Paragraph p = new Paragraph(new ParagraphProperties(new Justification() { Val = align ?? JustificationValues.Left }));
                    if (!string.IsNullOrEmpty(text))
                    {
                        string[] lines = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
                        for (int i = 0; i < lines.Length; i++)
                        {
                            p.AppendChild(new Run(new WordText(lines[i]) { Space = SpaceProcessingModeValues.Preserve }) { RunProperties = CreateRunProps() });
                            if (i < lines.Length - 1) p.AppendChild(new Run(new Break()) { RunProperties = CreateRunProps() });
                        }
                    }
                    else { p.AppendChild(new Run(new WordText("")) { RunProperties = CreateRunProps() }); }
                    cell.AppendChild(p);
                    return cell;
                }
                dataRow.AppendChild(CreateCell(item.No.ToString(), 0, JustificationValues.Center));
                dataRow.AppendChild(CreateCell(item.Name, 1));
                dataRow.AppendChild(CreateCell(item.Dept, 2));
                dataRow.AppendChild(CreateCell(item.SigOpen, 3, JustificationValues.Center));
                dataRow.AppendChild(CreateCell(item.SigClose, 4, JustificationValues.Center));
                table.AppendChild(dataRow);
            }

            Paragraph placeholderPara = null;
            foreach (var p in body.Descendants<Paragraph>())
            {
                string text = string.Join("", p.Descendants<WordText>().Select(t => t.Text));
                if (text.Contains("{AttendanceData}")) { placeholderPara = p; break; }
            }

            if (placeholderPara != null)
            {
                var newParaForTable = new Paragraph();
                placeholderPara.InsertBeforeSelf(newParaForTable);
                newParaForTable.InsertBeforeSelf(table);
                var spaceAfterTable = new Paragraph(new Run(new WordText("")) { RunProperties = CreateRunProps() });
                placeholderPara.InsertBeforeSelf(spaceAfterTable);
                placeholderPara.Remove();
            }
            else
            {
                body.AppendChild(table);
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