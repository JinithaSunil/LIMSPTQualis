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
    public partial class LSPro_NonConformityReport : System.Web.UI.Page
    {
        private LSPro_ApplicationBLL _bal = new LSPro_ApplicationBLL();

        private const string ReportFont = "Calibri";
        private const string ReportFontSize = "22"; // 11pt //

        private const string DocNo = "TSQ-LSP-QAF-038";
        private const string EffectiveDate = "5/03/2015";
        private const string Revision = "01";

        [Serializable]
        public class NonconformityItem
        {
            public int No { get; set; }
            public string Clause { get; set; }
            public string Nonconformance { get; set; }
            public string Category { get; set; }
            public string CauseAnalysis { get; set; }
            public string Correction { get; set; }
            public string CorrectiveAction { get; set; }
            public string VerificationDate { get; set; }
            public string Checked { get; set; }
        }

        private List<NonconformityItem> NcList
        {
            get
            {
                if (Session["NC_Report_List"] == null)
                    Session["NC_Report_List"] = new List<NonconformityItem>();
                return (List<NonconformityItem>)Session["NC_Report_List"];
            }
            set { Session["NC_Report_List"] = value; }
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

                // CRITICAL: Clear the session list on page load so old ApplicationId data doesn't bleed over
                Session["NC_Report_List"] = null;

                LoadApplicationData(AppId);

                // Fetch only the current ApplicationId's data
                var savedItems = _bal.GetNonConformityReportByAppId(AppId);
                if (savedItems != null && savedItems.Count > 0)
                {
                    NcList = savedItems.Select(x => new NonconformityItem
                    {
                        No = x.No,
                        Clause = x.Clause,
                        Nonconformance = x.Nonconformance,
                        Category = x.Category,
                        CauseAnalysis = x.CauseAnalysis,
                        Correction = x.Correction,
                        CorrectiveAction = x.CorrectiveAction,
                        VerificationDate = x.VerificationDate,
                        Checked = x.Checked
                    }).ToList();
                }

                BindGrid();
            }
        }

        private void LoadApplicationData(int appId)
        {
            try
            {
                var app = _bal.GetApplicationById(appId);
                if (app == null)
                {
                    ShowAlert("Application not found for Id " + appId);
                    return;
                }

                txtCompanyName.Text = app.AppCompanyName ?? "";
                txtAuditLocation.Text = app.FactAddress ?? "";
                txtGuidanceStandard.Text = app.SNINumber ?? "";

                int planId = _bal.GetAuditPlanMasterIdByApplication(appId);
                if (planId > 0)
                {
                    var plan = _bal.GetAuditPlanMasterById(planId);
                    if (plan != null)
                    {
                        txtTypesAudit.Text = plan.AuditType ?? "";

                        if (!string.IsNullOrWhiteSpace(plan.CompanyNameAndAddress))
                            txtCompanyName.Text = SplitFirstLine(plan.CompanyNameAndAddress);

                        if (!string.IsNullOrWhiteSpace(plan.FactoryNameAndAddress))
                            txtAuditLocation.Text = plan.FactoryNameAndAddress;

                        string s = plan.AuditStartDate.HasValue ? plan.AuditStartDate.Value.ToString("dd MMMM yyyy") : "";
                        string en = plan.AuditEndDate.HasValue ? plan.AuditEndDate.Value.ToString("dd MMMM yyyy") : "";
                        if (!string.IsNullOrEmpty(s) && !string.IsNullOrEmpty(en) && s != en)
                            txtAuditDate.Text = s + " - " + en;
                        else if (!string.IsNullOrEmpty(s))
                            txtAuditDate.Text = s;

                        if (!string.IsNullOrWhiteSpace(plan.ReferenceStandard))
                            txtGuidanceStandard.Text = plan.ReferenceStandard;

                        var team = _bal.GetAuditorTeam(planId) ?? new List<AuditorTeamMember>();
                        var names = team
                            .Where(t => !string.IsNullOrWhiteSpace(t.AuditorTeamEmaployeeName))
                            .Select(t => t.AuditorTeamEmaployeeName.Trim())
                            .Distinct()
                            .ToList();
                        txtAuditTeam.Text = string.Join(", ", names);
                    }
                }
            }
            catch (System.Threading.ThreadAbortException) { }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"[LoadApplicationData] {ex}");
                ShowAlert("Error loading application data: " + ex.Message);
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var item = BuildItemFromForm();
                if (item == null) return;

                var list = NcList;
                item.No = list.Count == 0 ? 1 : list.Max(x => x.No) + 1;
                list.Add(item);
                NcList = list;


                // SAVE TO DATABASE BEFORE GENERATING
                int employeeId = Convert.ToInt32(Session["EmployeeIdGet"]);

                var dbItems = NcList.Select(x => new LSPro_NonConformityReport_Model
                {
                    No = x.No,
                    Clause = x.Clause,
                    Nonconformance = x.Nonconformance,
                    Category = x.Category,
                    CauseAnalysis = x.CauseAnalysis,
                    Correction = x.Correction,
                    CorrectiveAction = x.CorrectiveAction,
                    VerificationDate = x.VerificationDate,
                    Checked = x.Checked
                }).ToList();

                _bal.SaveNonConformityReport(AppId, dbItems, employeeId);

                ClearEntryFields();
                BindGrid();
                ShowMessage("Nonconformity added.", true);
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

                var list = NcList;
                if (idx >= list.Count) { ShowAlert("Row no longer exists."); return; }

                item.No = list[idx].No;
                list[idx] = item;
                NcList = list;

                ExitEditMode();
                BindGrid();
                ShowMessage("Nonconformity updated.", true);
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

        protected void gvNC_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int idx;
                if (!int.TryParse(Convert.ToString(e.CommandArgument), out idx)) return;

                var list = NcList;

                if (e.CommandName == "DeleteRow")
                {
                    if (idx >= 0 && idx < list.Count)
                    {
                        list.RemoveAt(idx);
                        for (int i = 0; i < list.Count; i++) list[i].No = i + 1;
                        NcList = list;
                        if (hfEditIndex.Value == idx.ToString())
                            ExitEditMode();
                        BindGrid();
                        ShowMessage("Nonconformity deleted.", true);
                    }
                }
                else if (e.CommandName == "EditRow")
                {
                    if (idx >= 0 && idx < list.Count)
                    {
                        var item = list[idx];
                        txtClause.Text = item.Clause;
                        txtNonconformance.Text = item.Nonconformance;
                        txtCategory.Text = item.Category;
                        txtCauseAnalysis.Text = item.CauseAnalysis;
                        txtCorrection.Text = item.Correction;
                        txtCorrectiveAction.Text = item.CorrectiveAction;
                        txtVerificationDate.Text = item.VerificationDate;
                        txtChecked.Text = item.Checked;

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

        private NonconformityItem BuildItemFromForm()
        {
            if (string.IsNullOrWhiteSpace(txtNonconformance.Text))
            {
                ShowAlert("Nonconformance is required.");
                return null;
            }

            return new NonconformityItem
            {
                Clause = txtClause.Text.Trim(),
                Nonconformance = txtNonconformance.Text.Trim(),
                Category = txtCategory.Text.Trim(),
                CauseAnalysis = txtCauseAnalysis.Text.Trim(),
                Correction = txtCorrection.Text.Trim(),
                CorrectiveAction = txtCorrectiveAction.Text.Trim(),
                VerificationDate = txtVerificationDate.Text.Trim(),
                Checked = txtChecked.Text.Trim()
            };
        }

        private void ClearEntryFields()
        {
            txtClause.Text = "";
            txtNonconformance.Text = "";
            txtCategory.Text = "";
            txtCauseAnalysis.Text = "";
            txtCorrection.Text = "";
            txtCorrectiveAction.Text = "";
            txtVerificationDate.Text = "";
            txtChecked.Text = "";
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
            gvNC.DataSource = NcList;
            gvNC.DataBind();
        }

        private static string SplitFirstLine(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";
            var parts = s.Split(new[] { "\r\n", "\n" }, 2, StringSplitOptions.None);
            return parts[0].Trim();
        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                if (AppId <= 0)
                {
                    ShowAlert("ApplicationId is missing in the URL.");
                    return;
                }

                if (NcList.Count == 0)
                {
                    ShowAlert("Please add at least one nonconformity row before generating.");
                    return;
                }

                // SAVE TO DATABASE BEFORE GENERATING
                int employeeId = Convert.ToInt32(Session["EmployeeIdGet"]);

                var dbItems = NcList.Select(x => new LSPro_NonConformityReport_Model
                {
                    No = x.No,
                    Clause = x.Clause,
                    Nonconformance = x.Nonconformance,
                    Category = x.Category,
                    CauseAnalysis = x.CauseAnalysis,
                    Correction = x.Correction,
                    CorrectiveAction = x.CorrectiveAction,
                    VerificationDate = x.VerificationDate,
                    Checked = x.Checked
                }).ToList();

                _bal.SaveNonConformityReport(AppId, dbItems, employeeId);

                string templatePath = Server.MapPath("~/InputFiles/LSPRO_NCR_Template.docx");
                string outputFolder = Server.MapPath("~/GeneratedLetters/");

                if (!File.Exists(templatePath))
                {
                    ShowAlert("Template not found at: " + templatePath);
                    return;
                }
                if (!Directory.Exists(outputFolder))
                    Directory.CreateDirectory(outputFolder);

                string baseFileName = "LSPRO_NCR_" + AppId;
                string docxPath = Path.Combine(outputFolder, baseFileName + ".docx");
                string pdfPath = Path.Combine(outputFolder, baseFileName + ".pdf");

                byte[] templateBytes = File.ReadAllBytes(templatePath);
                byte[] processedBytes = ProcessNcrDocument(templateBytes);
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
                ShowAlert("Error generating NCR: " + ex.Message);
            }
        }

        private byte[] ProcessNcrDocument(byte[] templateBytes)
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
                        { "{TypesAudit}",        txtTypesAudit.Text.Trim() },
                        { "{CompanyName}",       txtCompanyName.Text.Trim() },
                        { "{AuditLocation}",     txtAuditLocation.Text.Trim() },
                        { "{AuditDate}",         txtAuditDate.Text.Trim() },
                        { "{AuditTeam}",         txtAuditTeam.Text.Trim() },
                        { "{GuidanceStandard}",  txtGuidanceStandard.Text.Trim() },
                        { "{DocNo}",             DocNo },
                        { "{EffectiveDate}",     EffectiveDate },
                        { "{Revision}",          Revision },
                        { "{PageInfo}",          "1 of 1" }
                    };

                    foreach (var kvp in replacements)
                        FindAndReplace(body, kvp.Key, kvp.Value);

                    InsertNonconformityTable(body, NcList);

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

        private void InsertNonconformityTable(Body body, List<NonconformityItem> items)
        {
            if (items == null || items.Count == 0) return;

            int[] widths = { 600, 800, 1600, 900, 1400, 1400, 1400, 1100, 800 };

            var tableGrid = new TableGrid();
            foreach (var w in widths)
            {
                tableGrid.AppendChild(new GridColumn() { Width = w.ToString() });
            }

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
                var rp = new RunProperties(
                    new RunFonts() { Ascii = "Calibri", HighAnsi = "Calibri", EastAsia = "Calibri" },
                    new FontSize() { Val = "24" }
                );
                if (isBold) rp.AppendChild(new Bold());
                return rp;
            }

            TableRow headerRow = new TableRow();
            string[] headers = { "No.", "Clause", "Nonconformance", "Category", "Cause Analysis", "Correction", "Corrective Action", "Verification\nDate", "Checked" };

            for (int i = 0; i < headers.Length; i++)
            {
                TableCell cell = new TableCell();
                cell.AppendChild(new TableCellProperties(
                    new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = widths[i].ToString() },
                    new Shading { Fill = "D9D9D9" },
                    new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center }
                ));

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
                    cell.AppendChild(new TableCellProperties(
                        new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = widths[colIndex].ToString() },
                        new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center }
                    ));

                    var alignment = align ?? JustificationValues.Left;
                    Paragraph p = new Paragraph(new ParagraphProperties(new Justification() { Val = alignment }));

                    if (colIndex == 7 && !string.IsNullOrEmpty(text))
                    {
                        DateTime parsedDate;
                        if (DateTime.TryParse(text, out parsedDate))
                        {
                            text = parsedDate.ToString("dd/MM/yyyy");
                        }
                    }

                    if (!string.IsNullOrEmpty(text))
                    {
                        string[] lines = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
                        for (int i = 0; i < lines.Length; i++)
                        {
                            p.AppendChild(new Run(new WordText(lines[i]) { Space = SpaceProcessingModeValues.Preserve }) { RunProperties = CreateRunProps() });
                            if (i < lines.Length - 1) p.AppendChild(new Run(new Break()) { RunProperties = CreateRunProps() });
                        }
                    }
                    else
                    {
                        p.AppendChild(new Run(new WordText("")) { RunProperties = CreateRunProps() });
                    }

                    cell.AppendChild(p);
                    return cell;
                }

                dataRow.AppendChild(CreateCell(item.No.ToString(), 0, JustificationValues.Center));
                dataRow.AppendChild(CreateCell(item.Clause, 1));
                dataRow.AppendChild(CreateCell(item.Nonconformance, 2));
                dataRow.AppendChild(CreateCell(item.Category, 3));
                dataRow.AppendChild(CreateCell(item.CauseAnalysis, 4));
                dataRow.AppendChild(CreateCell(item.Correction, 5));
                dataRow.AppendChild(CreateCell(item.CorrectiveAction, 6));
                dataRow.AppendChild(CreateCell(item.VerificationDate, 7, JustificationValues.Center));
                dataRow.AppendChild(CreateCell(item.Checked, 8, JustificationValues.Center));

                table.AppendChild(dataRow);
            }

            Paragraph placeholderPara = null;
            foreach (var p in body.Descendants<Paragraph>())
            {
                string text = string.Join("", p.Descendants<WordText>().Select(t => t.Text));
                if (text.Contains("{NonconformanceData}"))
                {
                    placeholderPara = p;
                    break;
                }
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
                Paragraph targetParagraph = null;
                foreach (var p in body.Descendants<Paragraph>())
                {
                    if (p.InnerText.Contains("Created By:"))
                    {
                        targetParagraph = p;
                        break;
                    }
                }

                if (targetParagraph != null)
                {
                    var newParaForTable = new Paragraph();
                    targetParagraph.InsertBeforeSelf(newParaForTable);
                    newParaForTable.InsertBeforeSelf(table);
                    targetParagraph.InsertBeforeSelf(new Paragraph());
                }
                else
                {
                    body.AppendChild(table);
                }
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            if (AppId <= 0)
            {
                ShowAlert("ApplicationId is missing in the URL.");
                return;
            }

            string baseFileName = "LSPRO_NCR_" + AppId;
            string pdfPath = Path.Combine(Server.MapPath("~/GeneratedLetters/"), baseFileName + ".pdf");

            if (!File.Exists(pdfPath))
            {
                ShowAlert("Report is not generated yet. Please click 'Generate Nonconformity Report' first.");
                return;
            }

            string timestamp = DateTime.Now.Ticks.ToString();
            string script = $"<script>window.open('/GeneratedLetters/{baseFileName}.pdf?t={timestamp}', '_blank');</script>";
            ClientScript.RegisterStartupScript(this.GetType(), "OpenPDF", script);
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Clear the Session
                Session["NC_Report_List"] = null;

                // 2. Clear the Database for this AppId (Pass an empty list to your Save method)
                int employeeId = Convert.ToInt32(Session["EmployeeIdGet"]);
                _bal.SaveNonConformityReport(AppId, new List<LSPro_NonConformityReport_Model>(), employeeId);

                // 3. Redirect to reload the page with the same AppId
                Response.Redirect("LSPro_NonConformityReport.aspx?ApplicationId=" + AppId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                ShowAlert("Error clearing data: " + ex.Message);
            }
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
                if (!string.IsNullOrEmpty(lines[i]))
                    r.AppendChild(new WordText(lines[i]) { Space = SpaceProcessingModeValues.Preserve });

                if (i < lines.Length - 1)
                    r.AppendChild(new Break());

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

