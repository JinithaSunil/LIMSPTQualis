// OpenXML Usings
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using LIMS.BLL;
using LIMS.DAL;
using LIMS.Models;
// Syncfusion Usings
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocIORenderer;
using Syncfusion.Pdf;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;
using Break = DocumentFormat.OpenXml.Wordprocessing.Break;
using Column = DocumentFormat.OpenXml.Wordprocessing.Column;
using FontSize = DocumentFormat.OpenXml.Wordprocessing.FontSize;
using FormatType = Syncfusion.DocIO.FormatType;
using ListItem = System.Web.UI.WebControls.ListItem;
using PageSize = DocumentFormat.OpenXml.Wordprocessing.PageSize;
using Paragraph = DocumentFormat.OpenXml.Wordprocessing.Paragraph;
using Run = DocumentFormat.OpenXml.Wordprocessing.Run;
using Table = DocumentFormat.OpenXml.Wordprocessing.Table;
using TableCell = DocumentFormat.OpenXml.Wordprocessing.TableCell;
using TableRow = DocumentFormat.OpenXml.Wordprocessing.TableRow;
// Aliases to prevent conflicts between OpenXML and Syncfusion
using WordDocument = Syncfusion.DocIO.DLS.WordDocument;
using WordText = DocumentFormat.OpenXml.Wordprocessing.Text;

namespace LIMS
{
    public partial class LSPro_AuditPlan : System.Web.UI.Page
    {
        private LSPro_ApplicationBLL _bal = new LSPro_ApplicationBLL();

        // Define standard fonts here to easily change later if needed
        private const string ReportFont = "Arial";
        private const string ReportFontSize = "20"; // 20 half-points = 10pt

        private int CurrentPlanMasterId
        {
            get
            {
                int id = 0;
                int.TryParse(hfAuditPlanMasterId.Value, out id);
                return id;
            }
            set
            {
                hfAuditPlanMasterId.Value = value.ToString();
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Register Syncfusion License
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Ngo9BigBOggjGyl/VkV+XU9AclRDX3xKf0x/TGpQb19xflBPallYVBYiSV9jS3hTc0RnWX5cd3FcTmBdV091XA==");

            if (!IsPostBack)
            {
                if (Session["EmployeeName"] != null)
                {
                    string EmployeeName = Session["EmployeeName"].ToString();
                    txtLeadAuditor.Text = EmployeeName;
                }

                if (Session["EmployeeIdGet"] != null)
                {
                    int employeeId = Convert.ToInt32(Session["EmployeeIdGet"]);
                    if (employeeId > 0)
                    {
                        List<RoleNameData> filteredData1 = _bal.AllRoleNameDisplay();
                        if (filteredData1 != null && filteredData1.Count > 0)
                        {
                            ddlRole.DataSource = filteredData1;
                            ddlRole.DataTextField = "RoleName";
                            ddlRole.DataValueField = "RoleId";
                            ddlRole.DataBind();
                            ddlRole.Items.Insert(0, new ListItem("-- Select --", "0"));
                        }
                        BindDropdown();
                        BindGrids();
                    }
                    else
                    {
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Session Timeout/ Employee Id not Getting!'); setTimeout(function() { window.location = 'Login.aspx'; }, 100); </script>");
                    }
                }
            }
        }

        private void BindDropdown()
        {
            try
            {
                // 1. Get both lists
                var items = _bal.GetAssignmentsPanelForDropdown() ?? new List<LsproApplicationRequest>();
                var items1 = _bal.GetAuditApplicationNumberForDropdown() ?? new List<AuditPlanMaster>();

                // 2. Combine them into a single list
                var combinedList = items.Select(x => new AuditPlanMaster
                {
                    ApplicationId = x.RequestID,
                    ApplicationNumber = x.RequestNumber
                }).Concat(
                    items1.Select(x => new AuditPlanMaster
                    {
                        ApplicationId = x.ApplicationId,
                        ApplicationNumber = x.ApplicationNumber
                    })
                ).ToList();

                // 3. Bind to Dropdown
                if (combinedList.Count > 0)
                {
                    ddlApplicationNumber.DataSource = combinedList;
                    ddlApplicationNumber.DataTextField = "ApplicationNumber";
                    ddlApplicationNumber.DataValueField = "ApplicationId";
                    ddlApplicationNumber.DataBind();
                    ddlApplicationNumber.Items.Insert(0, new ListItem("-- Select --", "0"));
                }
                else
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('AssignmentID Not Found!');</script>");
                }
            }
            catch (System.Threading.ThreadAbortException) { }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"[BindDropdown] {ex}");
                Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Error loading dropdown: " + ex.Message.Replace("'", "\\'") + "'); </script>");
            }
        }

        private int SaveMasterAndGetId()
        {
            int appId = 0;
            int.TryParse(ddlApplicationNumber.SelectedValue, out appId);
            if (appId <= 0) return 0;

            var master = new AuditPlanMaster
            {
                AuditPlanMasterId = CurrentPlanMasterId,
                ApplicationId = appId,
                ApplicationNumber = ddlApplicationNumber.SelectedItem.Text,
                AuditType = txtAuditType.Text.Trim(),
                CompanyNameAndAddress = txtCompanyNameAddress.Text.Trim(),
                FactoryNameAndAddress = txtFactoryNameAddress.Text.Trim(),
                AuditStartDate = ParseDate(txtAuditStartDate.Text),
                AuditEndDate = ParseDate(txtAuditEndDate.Text),
                ObserverRegulator = txtObserverRegulator.Text.Trim(),
                ReferenceStandard = txtReferenceStandard.Text.Trim(),
                ProductName = txtProductName.Text.Trim(),
                BrandName = txtBrandName.Text.Trim(),
                LeadAuditorName = txtLeadAuditor.Text.Trim(),
                LeadAuditorId = Convert.ToInt32(Session["EmployeeIdGet"]),
                CreatedEmployeeId = Convert.ToInt32(Session["EmployeeIdGet"]),
                AuditPlanMasterStatusId = 50
            };

            int newId = _bal.UpsertAuditPlanMaster(master);
            CurrentPlanMasterId = newId;
            return newId;
        }

        protected void btnAddMember_Click(object sender, EventArgs e)
        {
            if (ddlEmployee.SelectedValue == "0" || ddlRole.SelectedValue == "0")
            {
                ShowMessage("Please select Role and Employee.", false);
                return;
            }

            int planId = SaveMasterAndGetId();
            if (planId <= 0)
            {
                ShowMessage("Please select a valid Application Number first.", false);
                return;
            }

            var member = new AuditorTeamMember
            {
                AuditPlanMasterId = planId,
                AuditorTeamStatusId = 1,
                AuditorTeamApplicationId = Convert.ToInt32(ddlApplicationNumber.SelectedValue),
                AuditorTeamApplicationNumber = ddlApplicationNumber.SelectedItem.Text,
                AuditorTeamEmaployeeId = Convert.ToInt32(ddlEmployee.SelectedValue),
                AuditorTeamEmaployeeName = ddlEmployee.SelectedItem.Text,
                AuditorTeamEmaployeeRoleId = Convert.ToInt32(ddlRole.SelectedValue),
                IsLeadAuditor = ddlIsTeamLead.SelectedValue == "true"
            };

            _bal.InsertAuditorTeamMember(member);

            BindAuditorGrid();
            ShowMessage("Team member added successfully.", true);
        }

        protected void gvPanelMembersList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteMember")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                _bal.DeleteAuditorTeamMember(id);
                BindAuditorGrid();
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            int planId = SaveMasterAndGetId();
            if (planId <= 0)
            {
                ShowMessage("Please select a valid Application Number first.", false);
                return;
            }

            var row = new AuditScheduleRow
            {
                AuditPlanMasterId = planId,
                AuditScheduleStatusId = 1,
                AuditScheduleDayNumber = int.Parse(txtDayNo.Text.Trim()),
                AuditScheduleDate = ParseDate(txtDayDate.Text),
                AuditScheduleTime = txtTimeSlot.Text.Trim(),
                AuditScheduleAuditorName = txtAuditor.Text.Trim(),
                AuditScheduleAuditorDepartment = txtAuditee.Text.Trim(),
                AuditScheduleClausalstandard = txtClause.Text.Trim()
            };

            int editId = 0;
            int.TryParse(hfEditRowID.Value, out editId);

            if (editId > 0)
            {
                row.AuditScheduleMasterId = editId;
                _bal.UpdateAuditSchedule(row);
            }
            else
            {
                _bal.InsertAuditSchedule(row);
            }

            ResetEntry(true);
            BindScheduleGrid();
            ShowMessage("Schedule row saved successfully.", true);
        }

        protected void gvAuditPlan_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditRow")
            {
                var row = _bal.GetAuditSchedule(CurrentPlanMasterId).FirstOrDefault(x => x.AuditScheduleMasterId == id);
                if (row != null)
                {
                    hfEditRowID.Value = id.ToString();
                    txtDayNo.Text = row.AuditScheduleDayNumber.ToString();
                    txtDayDate.Text = row.AuditScheduleDate?.ToString("yyyy-MM-dd") ?? "";
                    txtTimeSlot.Text = row.AuditScheduleTime;
                    txtAuditor.Text = row.AuditScheduleAuditorName;
                    txtAuditee.Text = row.AuditScheduleAuditorDepartment;
                    txtClause.Text = row.AuditScheduleClausalstandard;

                    btnAdd.Text = "Update Row";
                    btnCancelEdit.Visible = true;
                }
            }
            else if (e.CommandName == "DeleteRow")
            {
                _bal.DeleteAuditSchedule(id);
                if (hfEditRowID.Value == id.ToString()) ResetEntry(true);
                BindScheduleGrid();
            }
        }

        private void BindGrids()
        {
            BindScheduleGrid();
            BindAuditorGrid();
        }

        private void BindScheduleGrid()
        {
            if (CurrentPlanMasterId > 0)
            {
                gvAuditPlan.DataSource = _bal.GetAuditSchedule(CurrentPlanMasterId);
                gvAuditPlan.DataBind();
            }
            else
            {
                gvAuditPlan.DataSource = null;
                gvAuditPlan.DataBind();
            }
        }

        private void BindAuditorGrid()
        {
            if (CurrentPlanMasterId > 0)
            {
                gvPanelMembersList.DataSource = _bal.GetAuditorTeam(CurrentPlanMasterId);
                gvPanelMembersList.DataBind();
            }
            else
            {
                gvPanelMembersList.DataSource = null;
                gvPanelMembersList.DataBind();
            }
        }

        protected void ddlApplicationNumber_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(ddlApplicationNumber.SelectedValue, out int selectedId) || selectedId <= 0)
                {
                    ClearFields();
                    CurrentPlanMasterId = 0;
                    BindGrids();
                    return;
                }

                // 1. First, try to load an EXISTING Audit Plan using the selected ID
                // (This handles cases where the dropdown item comes from the AuditPlanMaster list)
                var savedMaster = _bal.GetAuditPlanMasterById(selectedId);

                if (savedMaster != null)
                {
                    // We found an existing plan! Populate from the saved database values.
                    CurrentPlanMasterId = savedMaster.AuditPlanMasterId;

                    txtAuditType.Text = savedMaster.AuditType ?? "";
                    txtCompanyNameAddress.Text = savedMaster.CompanyNameAndAddress ?? "";
                    txtFactoryNameAddress.Text = savedMaster.FactoryNameAndAddress ?? "";
                    txtProductName.Text = savedMaster.ProductName ?? "";
                    txtBrandName.Text = savedMaster.BrandName ?? "";
                    txtReferenceStandard.Text = savedMaster.ReferenceStandard ?? "";
                    txtObserverRegulator.Text = savedMaster.ObserverRegulator ?? "";
                    txtLeadAuditor.Text = savedMaster.LeadAuditorName ?? "";

                    txtAuditStartDate.Text = savedMaster.AuditStartDate.HasValue ? savedMaster.AuditStartDate.Value.ToString("yyyy-MM-dd") : "";
                    txtAuditEndDate.Text = savedMaster.AuditEndDate.HasValue ? savedMaster.AuditEndDate.Value.ToString("yyyy-MM-dd") : "";
                }
                else
                {
                    // 2. No saved plan found. This means the ID comes from the raw application list.
                    // Load the fresh application data.
                    var item = _bal.GetAssignmentById(selectedId);
                    if (item == null)
                    {
                        // Fallback: If GetAssignmentById failed, it means this ID exists in the 
                        // AuditPlan table but GetAuditPlanMasterById returned null (unlikely, but safe).
                        ClearFields();
                        CurrentPlanMasterId = 0;
                        BindGrids();
                        return;
                    }

                    // Populate from Application table
                    txtAuditType.Text = item.CertScheme ?? "";
                    txtCompanyNameAddress.Text = BuildCompanyAddress(item);
                    txtFactoryNameAddress.Text = BuildFactoryAddress(item);
                    txtProductName.Text = item.ProductName ?? "";
                    txtBrandName.Text = item.Brand ?? "";
                    txtReferenceStandard.Text = item.SNINumber ?? "";

                    // Now check if an Audit Plan exists for this raw Application ID
                    CurrentPlanMasterId = _bal.GetAuditPlanMasterIdByApplication(selectedId);

                    if (CurrentPlanMasterId > 0)
                    {
                        // If an Audit Plan exists for this application, load it to override the raw data
                        var existingPlan = _bal.GetAuditPlanMasterById(CurrentPlanMasterId);
                        if (existingPlan != null)
                        {
                            txtAuditType.Text = existingPlan.AuditType ?? "";
                            txtCompanyNameAddress.Text = existingPlan.CompanyNameAndAddress ?? "";
                            txtFactoryNameAddress.Text = existingPlan.FactoryNameAndAddress ?? "";
                            txtProductName.Text = existingPlan.ProductName ?? "";
                            txtBrandName.Text = existingPlan.BrandName ?? "";
                            txtReferenceStandard.Text = existingPlan.ReferenceStandard ?? "";
                            txtObserverRegulator.Text = existingPlan.ObserverRegulator ?? "";
                            txtLeadAuditor.Text = existingPlan.LeadAuditorName ?? "";

                            txtAuditStartDate.Text = existingPlan.AuditStartDate.HasValue ? existingPlan.AuditStartDate.Value.ToString("yyyy-MM-dd") : "";
                            txtAuditEndDate.Text = existingPlan.AuditEndDate.HasValue ? existingPlan.AuditEndDate.Value.ToString("yyyy-MM-dd") : "";
                        }
                    }
                    else
                    {
                        // Brand new plan for this application
                        txtObserverRegulator.Text = "";
                        txtAuditStartDate.Text = "";
                        txtAuditEndDate.Text = "";
                    }
                }

                // 4. Refresh the Grids
                BindGrids();
            }
            catch (System.Threading.ThreadAbortException) { }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Error in {System.Reflection.MethodBase.GetCurrentMethod().Name}: {ex}");
                ShowAlert("Error occurred. Please contact support.");
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int planId = SaveMasterAndGetId();
            if (planId > 0)
            {
                BindGrids();
                btnGenerate_Click(sender, e);

                int applicationID = Convert.ToInt32(ddlApplicationNumber.SelectedItem.Value);
                int statusID = 50;
                bool isSuccess = _bal.UpdateApplicationStatus(applicationID, statusID);
                if(isSuccess == true)
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Audit Plan saved successfully.');</script>");
                }
                /* ShowMessage("Audit Plan saved successfully.", true); */
            }
            else
            {
                ShowMessage("Please select a valid Application Number.", false);
            }
        }

        protected void btnCancelEdit_Click(object sender, EventArgs e)
        {
            ResetEntry(true);
        }

        private void ResetEntry(bool keepDay)
        {
            hfEditRowID.Value = "0";
            btnAdd.Text = "Add to Schedule";
            btnCancelEdit.Visible = false;

            if (!keepDay)
            {
                txtDayNo.Text = "";
                txtDayDate.Text = "";
            }
            txtTimeSlot.Text = "";
            txtAuditor.Text = "";
            txtAuditee.Text = "";
            txtClause.Text = "";
        }

        private DateTime? ParseDate(string s)
        {
            DateTime d;
            return DateTime.TryParse(s, out d) ? (DateTime?)d : null;
        }

        private void ShowMessage(string msg, bool success)
        {
            lblMessage.ForeColor = success ? System.Drawing.Color.Green : System.Drawing.Color.Red;
            lblMessage.Text = msg;
        }

        protected void ddlRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            int? employeeDepartmentId = null;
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

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.Url.AbsolutePath);
        }

        private static string BuildCompanyAddress(LsproApplicationRequest i)
        {
            var name = i.AppCompanyName ?? "";
            var addr = i.AppAddress ?? "";
            return string.IsNullOrWhiteSpace(addr) ? name : $"{name}{Environment.NewLine}{addr}";
        }

        private static string BuildFactoryAddress(LsproApplicationRequest i)
        {
            var name = i.FactCompanyName ?? "";
            var addr = i.FactAddress ?? "";
            return string.IsNullOrWhiteSpace(addr) ? name : $"{name}{Environment.NewLine}{addr}";
        }

        private void ClearFields()
        {
            txtAuditType.Text = "";
            txtCompanyNameAddress.Text = "";
            txtFactoryNameAddress.Text = "";
            txtProductName.Text = "";
            txtBrandName.Text = "";
            txtReferenceStandard.Text = "";
            txtObserverRegulator.Text = "";
            txtAuditStartDate.Text = "";
            txtAuditEndDate.Text = "";
            txtLeadAuditor.Text = "";
        }

        private void ShowAlert(string msg)
        {
            var safe = (msg ?? "").Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ");
            Page.ClientScript.RegisterStartupScript(GetType(), "ShowAlert_" + Guid.NewGuid().ToString("N"), $"<script>alert('{safe}');</script>", addScriptTags: false);
        }
                
        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                int planId = SaveMasterAndGetId();
                if (planId <= 0)
                {
                    ShowAlert("Please select a valid Application Number before generating.");
                    return;
                }

                var master = _bal.GetAuditPlanMasterById(planId);
                if (master == null)
                {
                    ShowAlert("Audit Plan data not found.");
                    return;
                }

                List<AuditScheduleRow> schedule = _bal.GetAuditSchedule(planId) ?? new List<AuditScheduleRow>();
                List<AuditorTeamMember> team = _bal.GetAuditorTeam(planId) ?? new List<AuditorTeamMember>();

                string templatePath = Server.MapPath("~/InputFiles/LSPRO_AditPlanTemplate1.docx");
                string outputFolder = Server.MapPath("~/GeneratedLetters/");

                if (!Directory.Exists(outputFolder))
                    Directory.CreateDirectory(outputFolder);

                string baseFileName = "LSPRO_AuditPlan_" + planId;
                string docxPath = Path.Combine(outputFolder, baseFileName + ".docx");
                string pdfPath = Path.Combine(outputFolder, baseFileName + ".pdf");

                if (!File.Exists(templatePath))
                {
                    ShowAlert("Template not found at: " + templatePath);
                    return;
                }

                byte[] templateBytes = File.ReadAllBytes(templatePath);
                byte[] processedBytes = ProcessAuditPlanDocument(templateBytes, master, schedule, team);

                File.WriteAllBytes(docxPath, processedBytes);

                byte[] pdfBytes = ConvertDocxToPdf_Syncfusion(processedBytes);
                File.WriteAllBytes(pdfPath, pdfBytes);

                string script = $"<script>window.open('/GeneratedLetters/{baseFileName}.pdf', '_blank');</script>";
                ClientScript.RegisterStartupScript(this.GetType(), "OpenPDF", script);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                ShowAlert("Error generating Audit Plan: " + ex.Message);
            }
        }

        private byte[] ProcessAuditPlanDocument(
            byte[] templateBytes,
            AuditPlanMaster master,
            List<AuditScheduleRow> schedule,
            List<AuditorTeamMember> team)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                stream.Write(templateBytes, 0, templateBytes.Length);

                using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(stream, true))
                {
                    var mainPart = wordDoc.MainDocumentPart;
                    var body = mainPart.Document.Body;

                    // Build Auditor Team Line dynamically: "Name (Role)"
                    var teamParts = new List<string>();

                    if (team != null)
                    {
                        foreach (var member in team)
                        {
                            if (!string.IsNullOrWhiteSpace(member.AuditorTeamEmaployeeName))
                            {
                                // If RoleName is missing, fallback to empty or default
                                string roleName = member.RoleName ?? "";
                                string memberText = string.IsNullOrWhiteSpace(roleName)
                                    ? member.AuditorTeamEmaployeeName
                                    : $"{member.AuditorTeamEmaployeeName} ({roleName})";

                                teamParts.Add(memberText);
                            }
                        }
                    }

                    string auditorTeamLine = string.Join(", ", teamParts);

                    // Format Dates
                    string startDate = master.AuditStartDate?.ToString("dd/MM/yyyy") ?? "";
                    string endDate = master.AuditEndDate?.ToString("dd/MM/yyyy") ?? "";
                    string auditDateLine = startDate;
                    if (!string.IsNullOrEmpty(endDate) && endDate != startDate)
                        auditDateLine += " - " + endDate;

                    // Dictionary of replacements
                    var replacements = new Dictionary<string, string>
                    {
                        { "{AuditType}",             master.AuditType ?? "" },
                        { "{CompanyNameAndAddress}", master.CompanyNameAndAddress ?? "" },
                        { "{FactoryNameAndAddress}", master.FactoryNameAndAddress ?? "" },
                        { "{AuditDate}",             auditDateLine },
                        { "{AuditorTeam}",           auditorTeamLine },
                        { "{ObserverRegulator}",     master.ObserverRegulator ?? "" },
                        { "{ReferenceStandard}",     master.ReferenceStandard ?? "" },
                        { "{ProductName}",           master.ProductName ?? "" },
                        { "{BrandName}",             master.BrandName ?? "" },
                        { "{LeadAuditor}",           master.LeadAuditorName ?? "" },
                        { "{DocNo}",                 "TSQ-LSP-QAF-064" },
                        { "{Revision}",              "02" },
                        { "{PageInfo}",              "Page 1 of 1" },
                        { "{TemplateDate}",          DateTime.Today.ToString("dd/MM/yyyy") }
                    };

                    foreach (var kvp in replacements)
                    {
                        FindAndReplace(body, kvp.Key, kvp.Value);
                    }

                    // Insert Schedule Table (Replacing {Audit Schedule})
                    InsertScheduleTable(body, schedule);

                    mainPart.Document.Save();
                }
                return stream.ToArray();
            }
        }

        private void InsertScheduleTable(Body body, List<AuditScheduleRow> schedule)
        {
            string placeholder = "{Audit Schedule}";
            var targetParagraph = FindParagraphContaining(body, placeholder);
            if (targetParagraph == null) return;

            // 1. Determine total width of the page
            int totalWidth = 0;
            var sectPr = body.Elements<SectionProperties>().LastOrDefault();
            var pgSz = sectPr?.GetFirstChild<PageSize>();
            var pgMar = sectPr?.GetFirstChild<PageMargin>();
            int pageW = pgSz != null && pgSz.Width != null ? (int)pgSz.Width.Value : 11906;
            int left = pgMar != null && pgMar.Left != null ? (int)pgMar.Left.Value : 1440;
            int right = pgMar != null && pgMar.Right != null ? (int)pgMar.Right.Value : 1440;
            totalWidth = pageW - left - right;

            // Proportional widths: 25% - 25% - 25% - 25%
            int wDate = (int)(totalWidth * 0.25);
            int wAud = (int)(totalWidth * 0.25);
            int wAudi = (int)(totalWidth * 0.25);
            int wClause = totalWidth - wDate - wAud - wAudi;

            // 2. Create Table Properties
            Table table = new Table();
            TableProperties tblProps = new TableProperties(
                new TableBorders(
                    new TopBorder { Val = BorderValues.Single, Size = 4, Color = "000000" },
                    new BottomBorder { Val = BorderValues.Single, Size = 4, Color = "000000" },
                    new LeftBorder { Val = BorderValues.Single, Size = 4, Color = "000000" },
                    new RightBorder { Val = BorderValues.Single, Size = 4, Color = "000000" },
                    new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4, Color = "000000" },
                    new InsideVerticalBorder { Val = BorderValues.Single, Size = 4, Color = "000000" }
                ),
                new TableWidth { Width = totalWidth.ToString(), Type = TableWidthUnitValues.Dxa },
                new TableJustification { Val = TableRowAlignmentValues.Center },
                new TableLayout { Type = TableLayoutValues.Fixed }
            );
            table.AppendChild(tblProps);

            // 3. Table Grid
            table.AppendChild(new TableGrid(
                new GridColumn { Width = wDate.ToString() },
                new GridColumn { Width = wAud.ToString() },
                new GridColumn { Width = wAudi.ToString() },
                new GridColumn { Width = wClause.ToString() }
            ));

            // 4. Header Row
            TableRow headerRow = new TableRow();
            headerRow.AppendChild(new TableRowProperties(new TableRowHeight { Val = 400, HeightType = HeightRuleValues.AtLeast }));
            headerRow.Append(
                CreateCell("Date & Time", true, wDate, "D9E2F3"),
                CreateCell("Auditor", true, wAud, "D9E2F3"),
                CreateCell("Auditee / Department", true, wAudi, "D9E2F3"),
                CreateCell("Clausal standard", true, wClause, "D9E2F3")
            );
            table.AppendChild(headerRow);

            // 5. Group Data by Day
            var groups = schedule
                .OrderBy(r => r.AuditScheduleDayNumber)
                .ThenBy(r => r.AuditScheduleDate)
                .ThenBy(r => r.AuditScheduleTime)
                .GroupBy(r => new { r.AuditScheduleDayNumber, r.AuditScheduleDate });

            foreach (var g in groups)
            {
                string dayHeader = $"Day {g.Key.AuditScheduleDayNumber}";
                if (g.Key.AuditScheduleDate.HasValue)
                    dayHeader += $" ({g.Key.AuditScheduleDate.Value:dd/MM/yyyy})";

                // Day Banner Row (Merged across all columns)
                TableRow dayRow = new TableRow();
                dayRow.AppendChild(new TableRowProperties(new TableRowHeight { Val = 400, HeightType = HeightRuleValues.AtLeast }));

                TableCell dayCell = new TableCell();
                dayCell.AppendChild(new TableCellProperties(
                    new TableCellWidth { Width = totalWidth.ToString(), Type = TableWidthUnitValues.Dxa },
                    new GridSpan { Val = 4 },
                    new Shading { Val = ShadingPatternValues.Clear, Fill = "DEEAF6" }
                ));

                Paragraph dayP = new Paragraph(new ParagraphProperties(new Justification { Val = JustificationValues.Left }));

                // Formatting for Day Row
                RunProperties dayRunProps = new RunProperties();
                dayRunProps.AppendChild(new RunFonts { Ascii = ReportFont, HighAnsi = ReportFont, EastAsia = ReportFont });
                dayRunProps.AppendChild(new Bold());
                dayRunProps.AppendChild(new FontSize { Val = ReportFontSize });

                Run dayRun = new Run();
                dayRun.AppendChild(dayRunProps);
                dayRun.AppendChild(new WordText(dayHeader) { Space = SpaceProcessingModeValues.Preserve });

                dayP.AppendChild(dayRun);
                dayCell.AppendChild(dayP);

                dayRow.AppendChild(dayCell);
                table.AppendChild(dayRow);

                // Schedule Rows for this day
                foreach (var row in g)
                {
                    TableRow tr = new TableRow();
                    tr.AppendChild(new TableRowProperties(new TableRowHeight { Val = 400, HeightType = HeightRuleValues.AtLeast }));
                    tr.Append(
                        CreateCell(row.AuditScheduleTime ?? "", false, wDate, null),
                        CreateCell(row.AuditScheduleAuditorName ?? "", false, wAud, null),
                        CreateCell(row.AuditScheduleAuditorDepartment ?? "", false, wAudi, null),
                        CreateCell(row.AuditScheduleClausalstandard ?? "", false, wClause, null)
                    );
                    table.AppendChild(tr);
                }
            }

            // 6. Insert Table and clear placeholder
            targetParagraph.InsertAfterSelf(table);
            table.InsertAfterSelf(new Paragraph()); // Add a blank line after table
            ReplaceInParagraph(targetParagraph, placeholder, "");
        }

        private TableCell CreateCell(string text, bool isBold, int widthDxa, string fillHex)
        {
            TableCell cell = new TableCell();
            TableCellProperties cellProps = new TableCellProperties(
                new TableCellWidth { Width = widthDxa.ToString(), Type = TableWidthUnitValues.Dxa },
                new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center }
            );

            if (!string.IsNullOrEmpty(fillHex))
            {
                cellProps.AppendChild(new Shading { Val = ShadingPatternValues.Clear, Fill = fillHex });
            }

            cell.AppendChild(cellProps);

            Paragraph p = new Paragraph(new ParagraphProperties(new Justification { Val = JustificationValues.Left }));
            Run r = new Run();

            RunProperties rProps = new RunProperties();
            rProps.AppendChild(new RunFonts { Ascii = ReportFont, HighAnsi = ReportFont, EastAsia = ReportFont });
            if (isBold) rProps.AppendChild(new Bold());
            rProps.AppendChild(new FontSize { Val = ReportFontSize });

            r.AppendChild(rProps);
            r.AppendChild(new WordText(text ?? "") { Space = SpaceProcessingModeValues.Preserve });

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

            string[] lines = replaceText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);

            foreach (var para in root.Descendants<Paragraph>())
            {
                string text = string.Join("", para.Descendants<WordText>().Select(t => t.Text));
                if (text.Contains(findText))
                {
                    if (lines.Length <= 1)
                    {
                        ReplaceInParagraph(para, findText, replaceText);
                    }
                    else
                    {
                        ReplaceWithMultipleLines(para, findText, lines);
                    }
                }
            }
        }

        private void ReplaceInParagraph(Paragraph paragraph, string findText, string replaceText)
        {
            var runs = paragraph.Descendants<Run>().ToList();
            if (runs.Count == 0) return;

            string fullText = string.Join("", runs.Select(r => r.Descendants<WordText>().FirstOrDefault()?.Text ?? ""));
            if (!fullText.Contains(findText)) return;

            Run firstRun = runs.First();
            string beforeText = fullText.Substring(0, fullText.IndexOf(findText));
            string afterText = fullText.Substring(fullText.IndexOf(findText) + findText.Length);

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
                Run newRun = (Run)firstRun.CloneNode(true);
                newRun.RemoveAllChildren<WordText>();

                // Ensure Font is strictly applied
                RunProperties rProps = newRun.RunProperties ?? new RunProperties();
                rProps.AppendChild(new RunFonts { Ascii = ReportFont, HighAnsi = ReportFont, EastAsia = ReportFont });
                rProps.AppendChild(new FontSize { Val = ReportFontSize });
                if (newRun.RunProperties == null) newRun.PrependChild(rProps);

                newRun.AppendChild(new WordText(replaceText) { Space = SpaceProcessingModeValues.Preserve });
                firstRun.InsertAfterSelf(newRun);
                firstRun = newRun;
            }

            if (!string.IsNullOrEmpty(afterText))
            {
                Run afterRun = new Run();
                RunProperties rProps = new RunProperties();
                rProps.AppendChild(new RunFonts { Ascii = ReportFont, HighAnsi = ReportFont, EastAsia = ReportFont });
                rProps.AppendChild(new FontSize { Val = ReportFontSize });
                afterRun.AppendChild(rProps);

                afterRun.AppendChild(new WordText(afterText) { Space = SpaceProcessingModeValues.Preserve });
                firstRun.InsertAfterSelf(afterRun);
            }
        }

        private void ReplaceWithMultipleLines(Paragraph paragraph, string findText, string[] lines)
        {
            var runs = paragraph.Descendants<Run>().ToList();
            if (runs.Count == 0) return;

            string fullText = string.Join("", runs.Select(r => r.Descendants<WordText>().FirstOrDefault()?.Text ?? ""));
            if (!fullText.Contains(findText)) return;

            Run firstRun = runs.First();
            string beforeText = fullText.Substring(0, fullText.IndexOf(findText));
            string afterText = fullText.Substring(fullText.IndexOf(findText) + findText.Length);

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
                Run r = new Run();

                // Apply strict font
                RunProperties rProps = new RunProperties();
                rProps.AppendChild(new RunFonts { Ascii = ReportFont, HighAnsi = ReportFont, EastAsia = ReportFont });
                rProps.AppendChild(new FontSize { Val = ReportFontSize });
                r.AppendChild(rProps);

                r.AppendChild(new WordText(lines[i]) { Space = SpaceProcessingModeValues.Preserve });
                firstRun.InsertAfterSelf(r);
                firstRun = r;

                if (i < lines.Length - 1)
                {
                    firstRun.AppendChild(new Break());
                }
            }

            if (!string.IsNullOrEmpty(afterText))
            {
                Run afterRun = new Run();

                // Apply strict font
                RunProperties rProps = new RunProperties();
                rProps.AppendChild(new RunFonts { Ascii = ReportFont, HighAnsi = ReportFont, EastAsia = ReportFont });
                rProps.AppendChild(new FontSize { Val = ReportFontSize });
                afterRun.AppendChild(rProps);

                afterRun.AppendChild(new WordText(afterText) { Space = SpaceProcessingModeValues.Preserve });
                firstRun.InsertAfterSelf(afterRun);
            }
        }

        private byte[] ConvertDocxToPdf_Syncfusion(byte[] docxBytes)
        {
            try
            {
                Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Ngo9BigBOggjGyl/VkV+XU9AclRDX3xKf0x/TGpQb19xflBPallYVBYiSV9jS3hTc0RnWX5cd3FcTmBdV091XA==");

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

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(ddlApplicationNumber.SelectedValue, out int applicationNumber) || applicationNumber <= 0)
                {
                    ShowAlert("Please select a valid Assignment Number.");
                    return;
                }

                string baseFileName = "LSPRO_AuditPlan_" + applicationNumber;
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