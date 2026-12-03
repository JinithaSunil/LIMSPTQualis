using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Irony;
using LIMS.BLL;
using LIMS.DAL;
using LIMS.Models;

// ADD THESE USING STATEMENTS FOR SYNC FUSION //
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
using System.IO;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Bold = DocumentFormat.OpenXml.Wordprocessing.Bold;
using BottomBorder = DocumentFormat.OpenXml.Wordprocessing.BottomBorder;
using DataTable = System.Data.DataTable;
using FontSize = DocumentFormat.OpenXml.Wordprocessing.FontSize;
using LeftBorder = DocumentFormat.OpenXml.Wordprocessing.LeftBorder;
using ListItem = System.Web.UI.WebControls.ListItem;
using RightBorder = DocumentFormat.OpenXml.Wordprocessing.RightBorder;
using Run = DocumentFormat.OpenXml.Wordprocessing.Run;
using RunProperties = DocumentFormat.OpenXml.Wordprocessing.RunProperties;
using Table = DocumentFormat.OpenXml.Wordprocessing.Table;
using TableCell = DocumentFormat.OpenXml.Wordprocessing.TableCell;
using TableRow = DocumentFormat.OpenXml.Wordprocessing.TableRow;
using TopBorder = DocumentFormat.OpenXml.Wordprocessing.TopBorder;
using WordText = DocumentFormat.OpenXml.Wordprocessing.Text;

namespace LIMS
{
    public partial class LSSM_PanelAssignment : System.Web.UI.Page
    {
        SqlConnection _sCon = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString);
        string date = DateTime.Today.ToString("dd-MMM-yyyy");
        string time = DateTime.Now.ToString("h:mm:ss tt");
        CM _cm = new CM();
        LSSM_ApplicationBLL objBLL = new LSSM_ApplicationBLL();
        private LSSM_S2_AuditAssignmentBLL _bal;

        protected void Page_Init(object sender, EventArgs e)
        {
            _bal = new LSSM_S2_AuditAssignmentBLL();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            string licenseKey = "Ngo9BigBOggjGyl/VkV+XU9AclRDX3xKf0x/TGpQb19xflBPallYVBYiSV9jS3hTc0RnWX5cd3FcTmBdV091XA==";
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(licenseKey);

            if (!IsPostBack)
            {
                mvWizard.ActiveViewIndex = 0;
                int employeeId = Convert.ToInt32(Session["EmployeeIdGet"]);
                string EmployeeName = Session["EmployeeName"].ToString();
                txtCreatedBy.Text = EmployeeName;

                BindDropdown();
                ClearFields();
            }
        }

        private void BindDropdown()
        {
            try
            {
                var items = _bal.GetAssignmentsForDropdown() ?? new List<LSSM_S1_AuditAssignment_class>();
                var items1 = _bal.GetAssignmentsPanelForDropdown() ?? new List<PanelTeamAssignment>();

                var combinedList = items.Concat(
                    items1.Select(x => new LSSM_S1_AuditAssignment_class
                    {
                        AssignmentID = x.AssignmentID,
                        AssignmentNo = x.PanelTeamAssignmentNo
                    })
                ).ToList();

                if (combinedList.Count > 0)
                {
                    ddlAssignmentNumber.DataSource = combinedList;
                    ddlAssignmentNumber.DataTextField = "AssignmentNo";
                    ddlAssignmentNumber.DataValueField = "AssignmentID";
                    ddlAssignmentNumber.DataBind();
                    ddlAssignmentNumber.Items.Insert(0, new ListItem("-- Select --", "0"));
                }
                else
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('AssignmentID Not Found!');</script>");
                }
            }
            catch (System.Threading.ThreadAbortException)
            {
                // Ignore - caused by Response.End() //
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"[BindDropdown] {ex}");
                Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Error loading dropdown: " + ex.Message.Replace("'", "\\'") + "'); </script>");
            }
        }

        private void ClearFields()
        {
            txtCompany.Text = "";
            txtAddress.Text = "";
            txtPhone.Text = "";
            txtStandard.Text = "";
            txtCertificationType.Text = "";
            txtScope.Text = "";
            txtAssignmentDate.Text = "";
        }

        protected void ddlAssignmentNumber_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(ddlAssignmentNumber.SelectedValue, out int assignmentId) || assignmentId <= 0)
                {
                    ClearFields();
                    return;
                }

                var item = _bal.GetAssignmentById(assignmentId);

                if (item == null)
                {
                    ClearFields();
                    // optional: ShowMessage("Assignment not found.");
                    return;
                }

                txtCompany.Text = item.CompanyName ?? "";
                txtAddress.Text = item.CompanyAddress ?? "";
                txtPhone.Text = item.Telephone ?? "";
                txtStandard.Text = item.StandardCode ?? "";
                txtCertificationType.Text = item.CertificationType ?? "";
                txtScope.Text = item.CertificationScope ?? "";
                txtAssignmentDate.Text = item.AssignmentDate.HasValue ? item.AssignmentDate.Value.ToString("yyyy-MM-dd") : "";

                ViewState["CurrentPanelTeamStatusId"] = item.AuditStatusId;
                int statusId = Convert.ToInt32(ViewState["CurrentPanelTeamStatusId"]);
                if (statusId == 32)
                {
                    btnSave.Visible = false;
                    btnGenerate.Visible = false;
                    btnAddMember.Visible = false;
                }
                else if (statusId == 0)
                {
                    var items1 = _bal.GetAssignmentsPanelForDropdown(assignmentId) ?? new List<PanelTeamAssignment>();
                    if (items1.Count > 0)
                    {
                        int statusID = items1[0].PanelTeamStatusId ?? 0;
                        ViewState["CurrentPanelTeamStatusId"] = statusID;

                        if (statusID == 32)
                        {
                            btnSave.Visible = false;
                            btnGenerate.Visible = false;
                            btnAddMember.Visible = false;
                        }
                        else
                        {
                            btnSave.Visible = true;
                            btnGenerate.Visible = true;
                            btnAddMember.Visible = true;
                        }
                    }
                    else
                    {
                        btnSave.Visible = true;
                        btnGenerate.Visible = true;
                        btnAddMember.Visible = true;
                        ViewState["CurrentPanelTeamStatusId"] = null;
                    }
                }
                else
                {
                    btnSave.Visible = true;
                    btnGenerate.Visible = true;
                    btnAddMember.Visible = true;
                }


                List<RoleNameData> filteredData1 = _bal.AllRoleNameDisplay();
                if (filteredData1 != null && filteredData1.Count > 0)
                {
                    ddlRole.DataSource = filteredData1;
                    ddlRole.DataTextField = "RoleName";
                    ddlRole.DataValueField = "RoleId";
                    ddlRole.DataBind();
                    ddlRole.Items.Insert(0, new ListItem("-- Select --", "0"));
                }
                bindGridView(assignmentId);
            }
            catch (System.Threading.ThreadAbortException)
            {
                // Ignore - caused by Response.End()
            }
            catch (Exception ex)
            {
                // 1. LOG the real exception to a persistent sink (Trace / file / DB / EventLog)//
                System.Diagnostics.Trace.TraceError($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Error in " + $"{System.Reflection.MethodBase.GetCurrentMethod().Name}: {ex}");
                // 2. Show a SAFE, generic message to the user (no ex.Message)//
                string safeMessage = "Error occurred. Please contact support.".Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ");
                // 3. Unique key so multiple catches in one request don't overwrite each other//
                string scriptKey = "ShowAlert_" + Guid.NewGuid().ToString("N");
                Page.ClientScript.RegisterStartupScript(this.GetType(), scriptKey, "<script>alert('" + safeMessage + "');</script>", addScriptTags: false);
            }
        }

        public void bindGridView(int assignmentId)
        {
            //List<PanelTeamAssignmentMember> filteredData2 = _cm.LSSM_PanelTeamAssignmentMemberList(assignmentId) ?? new List<PanelTeamAssignmentMember>();
            List<PanelTeamAssignmentMember> filteredData2 = _bal.LSSM_PanelTeamAssignmentMemberList(assignmentId) ?? new List<PanelTeamAssignmentMember>();
            gvPanelMembersList.DataSource = filteredData2;
            gvPanelMembersList.DataBind();
        }

        protected void gvPanelMembersList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Find the delete button
                LinkButton btnDelete = (LinkButton)e.Row.FindControl("btnDelete");

                if (btnDelete != null)
                {
                    // 1. Check if ViewState has a value
                    if (ViewState["CurrentPanelTeamStatusId"] != null)
                    {
                        int statusId = Convert.ToInt32(ViewState["CurrentPanelTeamStatusId"]);

                        // 2. Show button if status is 30 or 31 (or basically anything other than 32)
                        // Hide button ONLY if status is 32
                        btnDelete.Visible = (statusId != 32);
                    }
                    else
                    {
                        // 3. If ViewState is null, show the button by default
                        btnDelete.Visible = true;
                    }
                }
            }
        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(ddlAssignmentNumber.SelectedValue, out int assignmentId) || assignmentId <= 0)
                {
                    ShowAlert("Please select a valid Assignment Number.");
                    return;
                }

                // 1. Get Data from existing UI & BLL (No new SP needed!)
                DataSet ds = BuildDataSetFromExistingData(assignmentId);

                if (ds.Tables[0].Rows.Count == 0)
                {
                    ShowAlert("Assignment data not found.");
                    return;
                }

                // 2. Paths
                string templatePath = Server.MapPath("~/InputFiles/PanelTeamAssignmentLetterTemplate1.docx");
                string outputFolder = Server.MapPath("~/GeneratedLetters/");

                if (!Directory.Exists(outputFolder))
                    Directory.CreateDirectory(outputFolder);

                //string baseFileName = "PanelAssignment_" + ds.Tables[0].Rows[0]["LetterNo"].ToString().Replace("/", "_");
                string baseFileName = "PanelTeamAssignmentLetter_" + assignmentId;
                string docxPath = Path.Combine(outputFolder, baseFileName + ".docx");
                string pdfPath = Path.Combine(outputFolder, baseFileName + ".pdf");

                // 3. Process Word using OpenXML
                byte[] templateBytes = File.ReadAllBytes(templatePath);
                byte[] processedBytes = ProcessWordDocument(templateBytes, ds);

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
                ShowAlert("Error generating letter: " + ex.Message);
            }
        }

        private DataSet BuildDataSetFromExistingData(int assignmentId)
        {
            DataSet ds = new DataSet();
            // --- Table 0: Header Info ---//

            var item = _bal.GetAssignmentDataById(assignmentId);
            //var item = _cm.GetAssignmentById(assignmentId);
            if (item == null) return ds;

            DataTable dtHeader = new DataTable();
            dtHeader.Columns.Add("PanelTeamLetterNo");
            dtHeader.Columns.Add("PanelTeamAssignmentDate", typeof(DateTime));
            dtHeader.Columns.Add("PanelTeamCompanyName");
            dtHeader.Columns.Add("PanelTeamCompanyAddress");
            dtHeader.Columns.Add("PanelTeamTelephone");
            dtHeader.Columns.Add("PanelTeamStandardCode");
            dtHeader.Columns.Add("PanelTeamCertificationType");
            dtHeader.Columns.Add("PanelTeamCertificationScope");
            dtHeader.Columns.Add("PanelTeamLetterSubject");
            dtHeader.Columns.Add("CreatedByEmployeeName");
            dtHeader.Columns.Add("ApprovedByEmployeeName");

            dtHeader.Rows.Add(
                item.PanelTeamLetterNo,
                item.PanelTeamAssignmentDate ?? (object)DBNull.Value,
                item.PanelTeamCompanyName,
                item.PanelTeamCompanyAddress,
                item.PanelTeamTelephone,
                item.PanelTeamStandardCode,
                item.PanelTeamCertificationType,
                item.PanelTeamCertificationScope,
                item.PanelTeamLetterSubject,
                item.CreatedByEmployeeName,
                item.ApprovedByEmployeeName
            );
            ds.Tables.Add(dtHeader);
                        
            // --- Table 1: Panel Members ---
            DataTable dtMembers = new DataTable();
            dtMembers.Columns.Add("EmployeeName");
            dtMembers.Columns.Add("TeamRole");

                       
            List<PanelTeamAssignmentMember> members = _bal.LSSM_PanelTeamAssignmentMemberList(assignmentId) ?? new List<PanelTeamAssignmentMember>();
            if (members != null && members.Count > 0)
            {
                foreach (var m in members)
                {
                    dtMembers.Rows.Add(m.EmployeeName, m.TeamRole);
                }
            }
            ds.Tables.Add(dtMembers);
            return ds;
        }

        private byte[] ProcessWordDocument(byte[] templateBytes, DataSet ds)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                stream.Write(templateBytes, 0, templateBytes.Length);
                using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(stream, true))
                {
                    var mainPart = wordDoc.MainDocumentPart;
                    var body = mainPart.Document.Body;

                    DataRow header = ds.Tables[0].Rows[0];

                    // 1. Replace Text Placeholders
                    Dictionary<string, string> replacements = new Dictionary<string, string>
                    {
                        { "{LetterNo}", header["PanelTeamLetterNo"].ToString() },
                        { "{Date}", header["PanelTeamAssignmentDate"] != DBNull.Value ? Convert.ToDateTime(header["PanelTeamAssignmentDate"]).ToString("dd MMMM yyyy") : "" },
                        { "{Date1}", header["PanelTeamAssignmentDate"] != DBNull.Value ? Convert.ToDateTime(header["PanelTeamAssignmentDate"]).ToString("dd MMMM yyyy") : "" },
                        { "{CompanyName}", header["PanelTeamCompanyName"].ToString() },
                        { "{CompanyAddress}", header["PanelTeamCompanyAddress"].ToString() },
                        { "{PhoneNo}", header["PanelTeamTelephone"].ToString() },
                        { "{ReferenceStandard}", header["PanelTeamStandardCode"].ToString() },
                        { "{ReferenceStandard1}", header["PanelTeamStandardCode"].ToString() },
                        { "{CertificationType}", header["PanelTeamCertificationType"].ToString() },
                        { "{Scope}", header["PanelTeamCertificationScope"].ToString() },
                        { "{Regarding}", header["PanelTeamLetterSubject"].ToString() },
                        { "{CreatedBy}", header["CreatedByEmployeeName"].ToString() },
                        { "{ApprovedBy}", header["ApprovedByEmployeeName"].ToString() },

                        { "{CreatedBySign}", "" },
                        { "{ApprovedBySign}", "" }

                    };

                    foreach (var kvp in replacements)
                    {
                        FindAndReplace(body, kvp.Key, kvp.Value);
                    }

                    // 2. Build and Insert Panel Member Table
                    string placeholder = "{PanelListList}";
                    Paragraph targetParagraph = FindParagraphContaining(body, placeholder);

                    if (targetParagraph != null)
                    {
                        // Remove placeholder text
                        ReplaceInParagraph(targetParagraph, placeholder, "");

                        // Build Table
                        Table panelTable = BuildPanelMemberTable(ds.Tables[1]);

                        // Insert table right after the paragraph
                        targetParagraph.InsertAfterSelf(panelTable);

                        // Add a blank paragraph after the table so it doesn't merge with the bottom text
                        Paragraph emptyPara = new Paragraph();
                        panelTable.InsertAfterSelf(emptyPara);
                    }

                    mainPart.Document.Save();
                }
                return stream.ToArray();
            }
        }

        private Table BuildPanelMemberTable(DataTable dtMembers)
        {
            Table table = new Table();

            // Table properties (Borders & Width)
            TableProperties tblProps = new TableProperties(
                new TableBorders(
                    new TopBorder { Val = BorderValues.Single, Size = 4 },
                    new BottomBorder { Val = BorderValues.Single, Size = 4 },
                    new LeftBorder { Val = BorderValues.Single, Size = 4 },
                    new RightBorder { Val = BorderValues.Single, Size = 4 },
                    new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 },
                    new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 }
                ),
                new TableWidth { Width = "5000", Type = TableWidthUnitValues.Pct } // 100% width
            );
            table.AppendChild(tblProps);

            // Table Grid (Widths: 10%, 60%, 30%)
            TableGrid grid = new TableGrid(
                new GridColumn { Width = "800" },   // No
                new GridColumn { Width = "4800" },  // Name
                new GridColumn { Width = "2400" }   // Position
            );
            table.AppendChild(grid);

            // --- HEADER ROW ---
            TableRow headerRow = new TableRow();
            headerRow.Append(CreateCell("No", "D9D9D9", true));
            headerRow.Append(CreateCell("Name", "D9D9D9", true));
            headerRow.Append(CreateCell("Position", "D9D9D9", true));
            table.AppendChild(headerRow);

            // --- DATA ROWS ---
            int count = 1;
            foreach (DataRow row in dtMembers.Rows)
            {
                TableRow tr = new TableRow();
                tr.Append(CreateCell(count.ToString(), null, false));
                tr.Append(CreateCell(row["EmployeeName"].ToString(), null, false, JustificationValues.Left));
                tr.Append(CreateCell(row["TeamRole"].ToString(), null, false));
                table.AppendChild(tr);
                count++;
            }

            return table;
        }

        // Helper to build Table Cells //
        private TableCell CreateCell(string text, string bgColor, bool isBold, JustificationValues? align = null)
        {
            TableCell cell = new TableCell();
            TableCellProperties cellProps = new TableCellProperties(
                new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center }
            );

            // Shading for header
            if (!string.IsNullOrEmpty(bgColor))
            {
                cellProps.AppendChild(new Shading
                {
                    Val = ShadingPatternValues.Clear,
                    Color = "auto",
                    Fill = bgColor
                });
            }
            cell.AppendChild(cellProps);

            Paragraph p = new Paragraph();
            p.ParagraphProperties = new ParagraphProperties(
                new Justification { Val = align ?? JustificationValues.Center }
            );

            Run r = new Run();
            RunProperties rProps = new RunProperties(new FontSize { Val = "20" }); // 10pt
            if (isBold) rProps.AppendChild(new Bold());

            r.AppendChild(rProps);
            r.AppendChild(new WordText(text) { Space = SpaceProcessingModeValues.Preserve });

            p.AppendChild(r);
            cell.AppendChild(p);

            return cell;
        }

        private Paragraph FindParagraphContaining(OpenXmlElement root, string placeholder)
        {
            foreach (var para in root.Descendants<Paragraph>())
            {
                string text = string.Join("", para.Descendants<WordText>().Select(t => t.Text));
                if (text.Contains(placeholder)) return para;
            }
            return null;
        }

        private void FindAndReplace(OpenXmlElement root, string findText, string replaceText)
        {
            if (string.IsNullOrEmpty(findText)) return;
            if (replaceText == null) replaceText = "";

            foreach (var para in root.Descendants<Paragraph>())
            {
                string text = string.Join("", para.Descendants<WordText>().Select(t => t.Text));
                if (text.Contains(findText))
                {
                    ReplaceInParagraph(para, findText, replaceText);
                }
            }
        }

        private bool ReplaceInParagraph(Paragraph paragraph, string findText, string replaceText)
        {
            var runs = paragraph.Descendants<Run>().ToList();
            if (runs.Count == 0) return false;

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
                    textEl.Text = ""; // clear other runs
                }
            }
            return firstTextEl != null;
        }

        private byte[] ConvertDocxToPdf_Syncfusion(byte[] docxBytes)
        {
            try
            {
                // Register License (use your actual key)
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

        private void ShowAlert(string msg)
        {
            string safeMsg = msg.Replace("'", "\\'").Replace("\r", "").Replace("\n", "");
            Page.ClientScript.RegisterStartupScript(GetType(), "Alert_" + Guid.NewGuid().ToString("N"),
                $"<script>alert('{safeMsg}');</script>", false);
        }

        protected void ddlRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            int? employeeDepartmentId = null; //5014;
            int? RoleID = Convert.ToInt32(ddlRole.SelectedValue);

            List<EmployeeUserDetail_Class> filteredData1 = _bal.GetEmployeeDetailsListShow(employeeDepartmentId, RoleID);
            if (filteredData1 != null && filteredData1.Count > 0)
            {
                ddlEmployee.DataSource = filteredData1;
                ddlEmployee.DataTextField = "EmployeeName";
                ddlEmployee.DataValueField = "EmployeeID";
                ddlEmployee.DataBind();
                ddlEmployee.Items.Insert(0, new ListItem("-- Select --", "0"));
            }
        }

        protected void btnAddMember_Click(object sender, EventArgs e)
        {
            try
            {
                // --- Assignment ---
                int assignmentId;
                if (!int.TryParse(ddlAssignmentNumber.SelectedValue, out assignmentId) || assignmentId <= 0)
                {
                    ShowMessage("Please select a valid Assignment Number.", false);
                    return;
                }

                // --- Employee ---
                if (ddlEmployee.SelectedValue == "0" || string.IsNullOrWhiteSpace(ddlEmployee.SelectedValue))
                {
                    ShowMessage("Please select an Employee.", false);
                    return;
                }

                // --- Role ---
                if (ddlRole.SelectedValue == "0" || string.IsNullOrWhiteSpace(ddlRole.SelectedValue))
                {
                    ShowMessage("Please select a Role.", false);
                    return;
                }

                string empId = ddlEmployee.SelectedValue.Trim();

                // --- Duplicate check (same employee cannot be added twice for the same assignment)
                var existing = _bal.LSSM_PanelTeamAssignmentMemberList(assignmentId) ?? new List<PanelTeamAssignmentMember>();
                if (existing.Any(x => string.Equals(x.EmployeeID, empId, StringComparison.OrdinalIgnoreCase)))
                {
                    ShowMessage("This employee is already assigned to the panel.", false);
                    return;
                }

                // --- Next sequence ---
                int nextSeq = _bal.GetNextSequenceNo(assignmentId);

                // --- Model ---
                var member = new PanelTeamAssignmentMember
                {
                    AssignmentID = assignmentId,
                    EmployeeID = empId,
                    EmployeeName = ddlEmployee.SelectedItem.Text.Trim(),
                    TeamRole = ddlRole.SelectedItem.Text,
                    SequenceNo = nextSeq,
                    CreatedDate = DateTime.Now
                };

                // --- Insert ---//
                int newId = _bal.InsertMember(member);
                if (newId > 0)
                {
                    ShowMessage($"Member added successfully. Seq No = {nextSeq}, ID = {newId}", true);
                    bindGridView(assignmentId);

                    // Reset selections
                    ddlEmployee.Items.Clear();
                    ddlEmployee.Items.Insert(0, new ListItem("-- Select --", "0"));
                    ddlRole.SelectedIndex = 0;
                }
                else
                {
                    ShowMessage("Insert failed. No ID returned.", false);
                }
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError($"[btnAddMember_Click] SQL: {ex}");
                ShowMessage("Database error: " + ex.Message, false);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"[btnAddMember_Click] {ex}");
                ShowMessage("Error: " + ex.Message, false);
            }
        }

        private void ShowMessage(string msg, bool success)
        {
            lblMessage.ForeColor = success ? System.Drawing.Color.Green : System.Drawing.Color.Red;
            lblMessage.Text = msg;
        }

        protected void gvPanelMembersList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "DeleteMember") return;

            try
            {
                int memberId;
                if (!int.TryParse(Convert.ToString(e.CommandArgument), out memberId) || memberId <= 0)
                {
                    ShowMessage("Invalid member ID.", false);
                    return;
                }

                int rows = _bal.DeleteMember(memberId);

                if (rows > 0)
                {
                    ShowMessage("Member deleted successfully.", true);

                    // Refresh the grid for the current assignment //
                    int assignmentId;
                    if (int.TryParse(ddlAssignmentNumber.SelectedValue, out assignmentId) && assignmentId > 0)
                        bindGridView(assignmentId);
                }
                else
                {
                    ShowMessage("Delete failed. Member not found.", false);
                }
            }
            catch (SqlException ex)
            {
                // Likely a foreign key violation (e.g. referenced in another table) //
                System.Diagnostics.Trace.TraceError(ex.ToString());
                ShowMessage("Cannot delete: " + ex.Message, false);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                ShowMessage("Error deleting member: " + ex.Message, false);
            }
        }

        protected void gvPanelMembersList_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                // Read the ID from DataKeyNames //
                int memberId = Convert.ToInt32(gvPanelMembersList.DataKeys[e.RowIndex].Value);

                int rows = _bal.DeleteMember(memberId);

                if (rows > 0)
                {
                    ShowMessage("Member deleted successfully.", true);

                    int assignmentId;
                    if (int.TryParse(ddlAssignmentNumber.SelectedValue, out assignmentId) && assignmentId > 0)
                        bindGridView(assignmentId);
                }
                else
                {
                    ShowMessage("Delete failed. Member not found.", false);
                }
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                ShowMessage("Cannot delete: " + ex.Message, false);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                ShowMessage("Error deleting member: " + ex.Message, false);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // ---------- 1. Validate Assignment ---------- //
                int assignmentId;
                if (!int.TryParse(ddlAssignmentNumber.SelectedValue, out assignmentId) || assignmentId <= 0)
                {
                    ShowMessage("Please select a valid Assignment Number before saving.", false);
                    return;
                }

                // ---------- 2. Validate Date ---------- //
                DateTime assignmentDate;
                if (!DateTime.TryParse(txtAssignmentDate.Text, out assignmentDate))
                {
                    ShowMessage("Please provide a valid Assignment Date.", false);
                    return;
                }

                // ---------- 3. Build header model from UI ---------- //
                int userId = Convert.ToInt32(Session["EmployeeIdGet"]);
                string PanelTeamAuditStage = "";
                int year = DateTime.Today.Year;
                int month = DateTime.Today.Month;

                // Roman numeral for month (1 → I … 12 → XII) //
                string[] romanMonths =
                {
                    "", "I", "II", "III", "IV", "V", "VI",
                    "VII", "VIII", "IX", "X", "XI", "XII"
                };

                string romanMonth = romanMonths[month];
                int ApplicationID = 0;

                string PanelTeamLetterNumber = $"{assignmentId:D3}/STP/LSSM-Qualis/{romanMonth}/{year}";
                // => "123/STP/LSSM-Qualis/X/2026" //

                List<LSSM_S1_AuditAssignment_class> responseData = _bal.LSSM_PlanTeamAssignmentLetter();
                if (responseData != null && responseData.Count > 0)
                {
                    LSSM_S1_AuditAssignment_class selectedItem = responseData[0];
                    PanelTeamAuditStage = selectedItem.AuditStage.ToString();
                    ApplicationID = Convert.ToInt32(selectedItem.ApplicationID);
                }

                var header = new PanelTeamAssignment
                {
                    AssignmentID = assignmentId,
                    PanelTeamAssignmentNo = ddlAssignmentNumber.SelectedItem != null ? ddlAssignmentNumber.SelectedItem.Text : string.Empty,
                    PanelTeamLetterNo = PanelTeamLetterNumber,
                    PanelTeamAuditStage = PanelTeamAuditStage,
                    PanelTeamAssignmentDate = assignmentDate,
                    PanelTeamApplicationID = ApplicationID,
                    PanelTeamCompanyName = txtCompany.Text.Trim(),
                    PanelTeamCompanyAddress = txtAddress.Text.Trim(),
                    PanelTeamTelephone = txtPhone.Text.Trim(),
                    PanelTeamCertificationScope = txtScope.Text.Trim(),
                    PanelTeamStandardCode = txtStandard.Text.Trim(),
                    PanelTeamCertificationType = txtCertificationType.Text.Trim(),
                    PanelTeamLetterSubject = txtSubject.Text.Trim(),
                    PanelTeamStatus = "Panel Team Assignment",
                    PanelTeamStatusId = 31,
                    PanelTeamCreatedBy = userId,
                    PanelTeamModifiedBy = userId,
                    CreatedByEmployeeName = txtCreatedBy.Text,                    
                };

                // ---------- 4. Insert or Update ---------- //
                int savedId;
                var existing = _bal.GetPanelTeamAssignmentByAssignmentId(assignmentId);                
                if (existing == null)
                {
                    savedId = _bal.InsertPanelTeamAssignment(header);
                }
                else
                {
                    header.PanelTeamAssignmentID = existing.PanelTeamAssignmentID;
                    _bal.UpdatePanelTeamAssignment(header);
                    savedId = existing.PanelTeamAssignmentID;
                }

                // ---------- 5. Feedback ---------- //
                if (savedId > 0)
                {
                    //int applicationID = Convert.ToInt32(lblPanelTeamApplicationID.Text);
                    int statusID = 31;
                    //bool isSuccess = _cm.UpdateApplicationStatus(applicationID, statusID);
                    bool isSuccess1 = _cm.UpdateAssignmentStatus(assignmentId, statusID);

                    hfAssignmentID.Value = savedId.ToString();
                    ShowMessage((existing == null ? "Saved" : "Updated") + $" successfully. Panel Team Assignment ID = {savedId}", true);
                    btnGenerate_Click(sender, e);
                }
                else
                {
                    ShowMessage("Save failed. No ID returned.", false);
                }
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError($"[btnSave_Click] SQL: {ex}");
                ShowMessage("Database error: " + ex.Message, false);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"[btnSave_Click] {ex}");
                ShowMessage("Error saving: " + ex.Message, false);
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(ddlAssignmentNumber.SelectedValue, out int assignmentId) || assignmentId <= 0)
                {
                    ShowAlert("Please select a valid Assignment Number.");
                    return;
                }

                string baseFileName = "PanelTeamAssignmentLetter_" + assignmentId;
                string outputFolder = Server.MapPath("~/GeneratedLetters/");
                string pdfPath = Path.Combine(outputFolder, baseFileName + ".pdf");

                string script = $@"<script>window.open('/GeneratedLetters/{baseFileName}.pdf', '_blank');</script>";
                ClientScript.RegisterStartupScript(this.GetType(), "OpenPDF", script);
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



    }
}