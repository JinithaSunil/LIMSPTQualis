//using DocumentFormat.OpenXml;
//using DocumentFormat.OpenXml.Packaging;
//using DocumentFormat.OpenXml.Wordprocessing;
//using LIMS.BLL;
//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.IO;
//using System.Linq;
//using System.Web;
//using System.Web.UI;
//using DataTable = System.Data.DataTable;
//using OpenXmlText = DocumentFormat.OpenXml.Wordprocessing.Text;

//namespace LIMS
//{

//    public partial class LSSM_SV_AuditReportTemplate : System.Web.UI.Page
//    {
//        private const int AuditStage = 6;

//        private const string TemplateFolder = "~/Inputfiles/";
//        private const string DraftFolder = "~/Audit/ReportDrafts/Stage";
//        private const string UploadFolder = "~/Audit/Reports/Stage";

//        private const int StatusReady = 37;
//        private const int StatusUploaded = 38;

//        private const string Checked = "\u2612";     
//        private const string Unchecked = "\u2610";   

//        private const string CertHeading = "Ruang lingkup tersertifikasi:";
//        private static readonly string[] ExtHeadings = { "Perluasan ruang lingkup:", "Penambahan Ruang Lingkup:" };

//        LSSM_AuditAssignmentBLL objBLL = new LSSM_AuditAssignmentBLL();
//        DAL.CM _cm = new DAL.CM();

//        protected void Page_Load(object sender, EventArgs e)
//        {
//            if (IsPostBack) return;

//            int applicationId;
//            if (!int.TryParse(Request.QueryString["id"], out applicationId))
//            {
//                Disable("Application ID is missing.");
//                return;
//            }

//            int status = _cm.GetApplicationStatus(applicationId);
//            if (status != StatusReady && status != StatusUploaded)
//            {
//                Disable("This application is not ready for the surveillance audit report.");
//                return;
//            }

//            hfApplicationID.Value = applicationId.ToString();
//            lblTitle.Text = "Surveillance Final Audit Report";
//            ShowUploaded(applicationId);
//        }

//        private void Disable(string message)
//        {
//            btnDownload.Enabled = false;
//            btnUpload.Enabled = false;
//            Alert(message);
//        }

//        #region Download

//        protected void btnDownload_Click(object sender, EventArgs e)
//        {
//            int applicationId = Convert.ToInt32(hfApplicationID.Value);

//            try
//            {
//                string templateName = "AuditReport_Stage" + AuditStage + ".docx";
//                string templatePath = Server.MapPath(TemplateFolder + templateName);
//                if (!File.Exists(templatePath))
//                {
//                    Alert("Template not found: " + templateName);
//                    return;
//                }

//                Dictionary<string, string> replacements = BuildReplacements(applicationId);
//                if (replacements == null)
//                {
//                    Alert("Surveillance audit assignment not found. Please save the audit assignment first.");
//                    return;
//                }

//                string dir = Server.MapPath(DraftFolder + AuditStage);
//                Directory.CreateDirectory(dir);

//                string fileName = "AuditReport_Stage" + AuditStage + "_App" + applicationId + ".docx";
//                string outputPath = Path.Combine(dir, fileName);

//                File.Copy(templatePath, outputPath, true);

//                using (WordprocessingDocument doc = WordprocessingDocument.Open(outputPath, true))
//                {
//                    MainDocumentPart main = doc.MainDocumentPart;
//                    ReplaceTextInElement(main.Document.Body, replacements);

//                    foreach (HeaderPart h in main.HeaderParts)
//                        ReplaceTextInElement(h.Header, replacements);

//                    foreach (FooterPart f in main.FooterParts)
//                        ReplaceTextInElement(f.Footer, replacements);

//                    main.Document.Save();
//                }

//                Response.Clear();
//                Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
//                Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
//                Response.AddHeader("Content-Length", new FileInfo(outputPath).Length.ToString());
//                Response.TransmitFile(outputPath);
//                Response.Flush();
//                Response.SuppressContent = true;
//                HttpContext.Current.ApplicationInstance.CompleteRequest();
//            }
//            catch (System.Threading.ThreadAbortException)
//            {
//            }
//            catch (Exception ex)
//            {
//                Alert("Download error: " + ex.Message);
//            }
//        }

//        private Dictionary<string, string> BuildReplacements(int applicationId)
//        {
//            int assignmentId = objBLL.GetAssignmentIdByApplication(applicationId, AuditStage);
//            if (assignmentId == 0) return null;

//            DataSet ds = objBLL.LoadAssignment(assignmentId);
//            if (ds.Tables.Count < 2 || ds.Tables[0].Rows.Count == 0) return null;

//            DataRow h = ds.Tables[0].Rows[0];
//            DataTable members = ds.Tables[1];

//            DataTable appTable = objBLL.GetApplication(applicationId);
//            DataRow a = appTable.Rows.Count > 0 ? appTable.Rows[0] : null;

//            DateTime start = Convert.ToDateTime(h["AuditStartDate"]);
//            DateTime end = Convert.ToDateTime(h["AuditEndDate"]);
//            int days = (end.Date - start.Date).Days + 1;
//            string auditDates = LSSM_LetterFormat.TanggalPenugasan(start, end);

//            // scope: certified + extension (both stored in CertificationScope)
//            string certScope, extScope;
//            SplitScope(Val(h, "CertificationScope"), out certScope, out extScope);
//            bool hasExtension = extScope != "" || Val(h, "CertificationType") == "Surveillance + Scope Extension";

//            // standard: "ISO 9001:2015" -> number "9001:2015"
//            string standard = Val(h, "StandardCode");
//            string standardNumber = standard.Replace("ISO", "").Trim();

//            bool multiSite = IsMultiSite(a);

//            return new Dictionary<string, string>
//            {
//                // ----- general -----
//                { "{StaNo}", Val(h, "AssignmentNo") },
//                { "{ReportDate}", LSSM_LetterFormat.Tanggal(DateTime.Today) },
//                { "{Stage}", AuditStage.ToString() },

//                // ----- Profil Organisasi -----
//                { "{Company}", Val(h, "CompanyName") },
//                { "{Address}", Val(h, "CompanyAddress") },
//                { "{ContactPerson}", Val(h, "ContactPerson") },
//                { "{Email}", a == null ? "-" : Dash(First(a, "Email")) },
//                { "{Telephone}", Val(h, "Telephone") },
//                { "{Language}", a == null ? "-" : Dash(First(a, "AuditLanguage")) },
//                { "{AuditLocation}", Val(h, "AuditLocation") },
//                { "{AuditType}", LSSM_LetterFormat.TipeSertifikasi(AuditStage, Val(h, "CertificationType")) },

//                // Tipe Sertifikasi checkboxes
//                { "{ChkInitial}", Unchecked },
//                { "{ChkSurveillance}", Checked },
//                { "{ChkRecert}", Unchecked },
//                { "{ChkScopeExt}", hasExtension ? Checked : Unchecked },

//                // Kriteria Audit checkboxes
//                { "{Chk9001}", Box(standard.Contains("9001")) },
//                { "{Chk14001}", Box(standard.Contains("14001")) },
//                { "{Chk45001}", Box(standard.Contains("45001")) },
//                { "{AuditCriteria}", LSSM_LetterFormat.StandarAcuan(standard) },
//                { "{StandardCode}", standard },
//                { "{StandardNumber}", standardNumber },

//                // Proses Audit checkboxes (the others are ticked by hand in Word)
//                { "{ChkSingleSite}", Box(!multiSite) },
//                { "{ChkMultiSite}", Box(multiSite) },

//                // scope
//                { "{Scope}", certScope + (extScope != "" ? "\n" + extScope : "") },
//                { "{CertifiedScope}", certScope == "" ? "-" : certScope },
//                { "{ScopeExtension}", extScope == "" ? "-" : extScope },
//                { "{ExtendedScope}", extScope == "" ? "-" : extScope },
//                { "{ChkScopeChangeNone}", Box(!hasExtension) },
//                { "{ChkScopeChangeYes}", Box(hasExtension) },

//                { "{NaceCode}", a == null ? "-" : Dash(First(a, "NaceCode", "NACECode", "NACE")) },
//                { "{EffectivePersonnel}", a == null ? "-" : Dash(First(a, "EffectivePersonnel", "EffectiveEmployees", "NoOfEmployees", "TotalEmployees", "EmployeeCount")) },
//                { "{Shift}", a == null ? "-" : Dash(First(a, "ShiftOperation")) },

//                // ----- dates -----
//                { "{AuditDate}", auditDates },
//                { "{AuditDates}", auditDates },
//                { "{Duration}", days + " man/days" },
//                { "{MajorDueDate}", LSSM_LetterFormat.Tanggal(end.AddMonths(1)) },   // max 1 month after audit
//                { "{MinorDueDate}", LSSM_LetterFormat.Tanggal(end.AddMonths(2)) },   // max 2 months after audit

//                // ----- Profil Tim Auditor -----
//                { "{LeadAuditor}", Names(members, "Lead Auditor") },
//                { "{Auditors}", Names(members, "Auditor", "Auditor in Trainee") },
//                { "{TechnicalExperts}", Names(members, "Technical Expert") },
//                { "{Observers}", Names(members, "Observer", "Translator") },
//                { "{TeamAuditors}", NamesExcept(members, "Lead Auditor", "Technical Expert") },
//                { "{AuditorCount}", members.Rows.Count.ToString() }
//            };
//        }

//        #endregion

//        #region Value helpers

//        private static string Val(DataRow r, string column)
//        {
//            if (!r.Table.Columns.Contains(column) || r[column] == DBNull.Value) return "";
//            return Convert.ToString(r[column]);
//        }

//        // first non-empty value of the given column names ("" if none exists)
//        private static string First(DataRow r, params string[] columns)
//        {
//            foreach (string c in columns)
//            {
//                string v = Val(r, c).Trim();
//                if (v != "") return v;
//            }
//            return "";
//        }

//        private static string Dash(string s) { return string.IsNullOrWhiteSpace(s) ? "-" : s; }

//        private static string Box(bool on) { return on ? Checked : Unchecked; }

//        private static bool IsMultiSite(DataRow a)
//        {
//            if (a == null) return false;

//            string flag = First(a, "IsMultiSite", "MultiSite").ToLowerInvariant();
//            if (flag == "true" || flag == "1" || flag == "yes") return true;

//            int n;
//            return int.TryParse(First(a, "NoOfSites", "SiteCount", "NumberOfSites"), out n) && n > 1;
//        }

//        private static string Names(DataTable members, params string[] roles)
//        {
//            string s = string.Join(", ", members.AsEnumerable()
//                .Where(r => roles.Contains(Convert.ToString(r["TeamRole"])))
//                .Select(r => Convert.ToString(r["EmployeeName"])));
//            return s == "" ? "-" : s;
//        }

//        private static string NamesExcept(DataTable members, params string[] roles)
//        {
//            string s = string.Join(", ", members.AsEnumerable()
//                .Where(r => !roles.Contains(Convert.ToString(r["TeamRole"])))
//                .Select(r => Convert.ToString(r["EmployeeName"])));
//            return s == "" ? "-" : s;
//        }

//        private static void SplitScope(string stored, out string certified, out string extension)
//        {
//            stored = (stored ?? "").Replace("\r\n", "\n");

//            int idx = -1, len = 0;
//            foreach (string heading in ExtHeadings)
//            {
//                int i = stored.IndexOf(heading, StringComparison.OrdinalIgnoreCase);
//                if (i >= 0 && (idx < 0 || i < idx)) { idx = i; len = heading.Length; }
//            }

//            if (idx < 0)
//            {
//                certified = stored.Replace(CertHeading, "").Trim();
//                extension = "";
//                return;
//            }

//            extension = stored.Substring(idx + len).Trim();
//            certified = stored.Substring(0, idx).Replace(CertHeading, "").Trim();
//        }

//        #endregion

//        #region Upload completed report

//        protected void btnUpload_Click(object sender, EventArgs e)
//        {
//            int applicationId = Convert.ToInt32(hfApplicationID.Value);

//            try
//            {
//                if (!fuReport.HasFile)
//                {
//                    Alert("Please choose the completed report file.");
//                    return;
//                }

//                string ext = Path.GetExtension(fuReport.FileName).ToLowerInvariant();
//                if (ext != ".doc" && ext != ".docx" && ext != ".pdf")
//                {
//                    Alert("Please upload a Word (.doc, .docx) or PDF file.");
//                    return;
//                }

//                string dir = Server.MapPath(UploadFolder + AuditStage);
//                Directory.CreateDirectory(dir);

//                string fileName = "AuditReport_Stage" + AuditStage + "_App" + applicationId
//                    + "_" + DateTime.Now.ToString("yyyyMMddHHmm") + ext;
//                fuReport.SaveAs(Path.Combine(dir, fileName));

//                if (_cm.GetApplicationStatus(applicationId) == StatusReady)
//                    _cm.UpdateApplicationStatus(applicationId, StatusUploaded);

//                ShowUploaded(applicationId);
//                Alert("Report uploaded successfully.");
//            }
//            catch (Exception ex)
//            {
//                Alert("Upload error: " + ex.Message);
//            }
//        }

//        private void ShowUploaded(int applicationId)
//        {
//            string dir = Server.MapPath(UploadFolder + AuditStage);
//            if (!Directory.Exists(dir)) return;

//            string latest = Directory.GetFiles(dir, "AuditReport_Stage" + AuditStage + "_App" + applicationId + "_*")
//                .OrderByDescending(f => f).FirstOrDefault();

//            lblUploaded.Text = latest == null ? "" : "Last uploaded file: " + Path.GetFileName(latest);
//        }

//        #endregion

//        #region Word helpers

//        private void ReplaceTextInElement(OpenXmlElement container, Dictionary<string, string> replacements)
//        {
//            if (container == null) return;

//            foreach (Paragraph p in container.Descendants<Paragraph>().ToList())
//                ReplacePlaceholdersInParagraph(p, replacements);
//        }

//        private void ReplacePlaceholdersInParagraph(Paragraph paragraph, Dictionary<string, string> replacements)
//        {
//            List<Run> runs = paragraph.Descendants<Run>().ToList();
//            if (runs.Count == 0) return;

//            string fullText = string.Concat(runs.Select(r => r.InnerText));
//            if (string.IsNullOrEmpty(fullText)) return;

//            bool matched = false;
//            string newText = fullText;
//            foreach (KeyValuePair<string, string> kvp in replacements)
//            {
//                if (newText.Contains(kvp.Key))
//                {
//                    newText = newText.Replace(kvp.Key, kvp.Value ?? string.Empty);
//                    matched = true;
//                }
//            }

//            if (!matched) return;

//            RunProperties rPr = runs[0].RunProperties != null
//                ? (RunProperties)runs[0].RunProperties.CloneNode(true) : null;

//            for (int i = 1; i < runs.Count; i++) runs[i].Remove();

//            Run first = runs[0];
//            first.RemoveAllChildren<OpenXmlText>();
//            first.RemoveAllChildren<Break>();
//            first.RemoveAllChildren<RunProperties>();
//            if (rPr != null) first.PrependChild(rPr);

//            // multi-line values (scope etc.) become real line breaks in Word
//            string[] lines = newText.Replace("\r\n", "\n").Split('\n');
//            for (int i = 0; i < lines.Length; i++)
//            {
//                if (i > 0) first.AppendChild(new Break());
//                first.AppendChild(new OpenXmlText(lines[i]) { Space = SpaceProcessingModeValues.Preserve });
//            }
//        }

//        #endregion

//        private void Alert(string message)
//        {
//            ScriptManager.RegisterStartupScript(this, GetType(), "msg",
//                "alert('" + message.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ") + "');", true);
//        }
//    }
//}

using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using LIMS.BLL;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using DataTable = System.Data.DataTable;
using OpenXmlText = DocumentFormat.OpenXml.Wordprocessing.Text;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocIORenderer;
using Syncfusion.Pdf;
using Break = DocumentFormat.OpenXml.Wordprocessing.Break;

namespace LIMS
{
    public partial class LSSM_SV_AuditReportTemplate : System.Web.UI.Page
    {
        private const int AuditStage = 6;

        private const string TemplateFolder = "~/Inputfiles/";
        private const string DraftFolder = "~/Audit/ReportDrafts/Stage";
        private const string UploadFolder = "~/Audit/Reports/Stage";
        private const int MaxFileBytes = 20 * 1024 * 1024;

        private const int StatusReady = 37;
        private const int StatusUploaded = 38;

        private const string Checked = "\u2612";
        private const string Unchecked = "\u2610";

        private const string CertHeading = "Ruang lingkup tersertifikasi:";
        private static readonly string[] ExtHeadings = { "Perluasan ruang lingkup:", "Penambahan Ruang Lingkup:" };

        LSSM_AuditAssignmentBLL objBLL = new LSSM_AuditAssignmentBLL();
        DAL.CM _cm = new DAL.CM();

        protected void Page_Load(object sender, EventArgs e)
        {
            string licenseKey = "Ngo9BigBOggjGyl/VkV+XU9AclRDX3xKf0x/TGpQb19xflBPallYVBYiSV9jS3hTc0RnWX5cd3FcTmBdV091XA==";
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(licenseKey);

            if (IsPostBack) return;

            int applicationId;
            if (!int.TryParse(Request.QueryString["id"], out applicationId))
            {
                Disable("Application ID is missing.");
                return;
            }

            if (!IsReady(applicationId))
            {
                Disable("This application is not ready for the surveillance audit report.");
                return;
            }

            hfApplicationID.Value = applicationId.ToString();
            lblTitle.Text = "Surveillance Final Audit Report";
            ShowUploaded(applicationId);
        }

        #region Status

        private bool IsReady(int applicationId)
        {
            int status = _cm.GetApplicationStatus(applicationId);
            return status == StatusReady || status == StatusUploaded;
        }

        private void Disable(string message)
        {
            btnDownload.Enabled = false;
            btnUpload.Enabled = false;
            Alert(message);
        }

        #endregion

        #region Download

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            int applicationId = Convert.ToInt32(hfApplicationID.Value);

            try
            {
                if (!IsReady(applicationId))
                {
                    Alert("This application is not at the Surveillance audit report step.");
                    return;
                }

                string templatePath = Server.MapPath(TemplateFolder + "AuditReport_Stage" + AuditStage + ".docx");
                if (!File.Exists(templatePath))
                {
                    Alert("Template not found: AuditReport_Stage" + AuditStage + ".docx");
                    return;
                }

                Dictionary<string, string> replacements = BuildReplacements(applicationId);
                if (replacements == null)
                {
                    Alert("Surveillance audit assignment not found. Please save the audit assignment first.");
                    return;
                }

                string dir = Server.MapPath(DraftFolder + AuditStage);
                Directory.CreateDirectory(dir);

                string fileName = "AuditReport_Stage" + AuditStage + "_App" + applicationId + ".docx";
                string outputPath = Path.Combine(dir, fileName);

                File.Copy(templatePath, outputPath, true);

                using (WordprocessingDocument doc = WordprocessingDocument.Open(outputPath, true))
                {
                    MainDocumentPart main = doc.MainDocumentPart;
                    ReplaceTextInElement(main.Document.Body, replacements);

                    foreach (HeaderPart h in main.HeaderParts)
                        ReplaceTextInElement(h.Header, replacements);

                    foreach (FooterPart f in main.FooterParts)
                        ReplaceTextInElement(f.Footer, replacements);

                    main.Document.Save();
                }

                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
                Response.AddHeader("Content-Length", new FileInfo(outputPath).Length.ToString());
                Response.TransmitFile(outputPath);
                Response.Flush();
                Response.SuppressContent = true;
                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
            catch (System.Threading.ThreadAbortException)
            {
            }
            catch (Exception ex)
            {
                Alert("Download error: " + ex.Message);
            }
        }

        private Dictionary<string, string> BuildReplacements(int applicationId)
        {
            int assignmentId = objBLL.GetAssignmentIdByApplication(applicationId, AuditStage);
            if (assignmentId == 0) return null;

            DataSet ds = objBLL.LoadAssignment(assignmentId);
            if (ds.Tables.Count < 2 || ds.Tables[0].Rows.Count == 0) return null;

            DataRow h = ds.Tables[0].Rows[0];
            DataTable members = ds.Tables[1];

            DataTable appTable = objBLL.GetApplication(applicationId);
            DataRow a = appTable.Rows.Count > 0 ? appTable.Rows[0] : null;

            DateTime start = Convert.ToDateTime(h["AuditStartDate"]);
            DateTime end = Convert.ToDateTime(h["AuditEndDate"]);
            int days = (end.Date - start.Date).Days + 1;
            string auditDates = LSSM_LetterFormat.TanggalPenugasan(start, end);

            string certScope, extScope;
            SplitScope(Val(h, "CertificationScope"), out certScope, out extScope);
            bool hasExtension = extScope != "" || Val(h, "CertificationType") == "Surveillance + Scope Extension";

            string standard = Val(h, "StandardCode");
            string standardNumber = standard.Replace("ISO", "").Trim();

            bool multiSite = IsMultiSite(a);

            return new Dictionary<string, string>
            {
                { "{StaNo}", Val(h, "AssignmentNo") },
                { "{ReportDate}", LSSM_LetterFormat.Tanggal(DateTime.Today) },
                { "{Stage}", AuditStage.ToString() },

                { "{Company}", Val(h, "CompanyName") },
                { "{Address}", Val(h, "CompanyAddress") },
                { "{ContactPerson}", Val(h, "ContactPerson") },
                { "{Email}", a == null ? "-" : Dash(First(a, "Email")) },
                { "{Telephone}", Val(h, "Telephone") },
                { "{Language}", a == null ? "-" : Dash(First(a, "AuditLanguage")) },
                { "{AuditLocation}", Val(h, "AuditLocation") },
                { "{AuditType}", LSSM_LetterFormat.TipeSertifikasi(AuditStage, Val(h, "CertificationType")) },

                { "{ChkInitial}", Unchecked },
                { "{ChkSurveillance}", Checked },
                { "{ChkRecert}", Unchecked },
                { "{ChkScopeExt}", hasExtension ? Checked : Unchecked },

                { "{Chk9001}", Box(standard.Contains("9001")) },
                { "{Chk14001}", Box(standard.Contains("14001")) },
                { "{Chk45001}", Box(standard.Contains("45001")) },
                { "{AuditCriteria}", LSSM_LetterFormat.StandarAcuan(standard) },
                { "{StandardCode}", standard },
                { "{StandardNumber}", standardNumber },

                { "{ChkSingleSite}", Box(!multiSite) },
                { "{ChkMultiSite}", Box(multiSite) },

                { "{Scope}", certScope + (extScope != "" ? "\n" + extScope : "") },
                { "{CertifiedScope}", certScope == "" ? "-" : certScope },
                { "{ScopeExtension}", extScope == "" ? "-" : extScope },
                { "{ExtendedScope}", extScope == "" ? "-" : extScope },
                { "{ChkScopeChangeNone}", Box(!hasExtension) },
                { "{ChkScopeChangeYes}", Box(hasExtension) },

                { "{NaceCode}", a == null ? "-" : Dash(First(a, "NaceCode", "NACECode", "NACE")) },
                { "{EffectivePersonnel}", a == null ? "-" : Dash(First(a, "EffectivePersonnel", "EffectiveEmployees", "NoOfEmployees", "TotalEmployees", "EmployeeCount")) },
                { "{Shift}", a == null ? "-" : Dash(First(a, "ShiftOperation")) },

                { "{AuditDate}", auditDates },
                { "{AuditDates}", auditDates },
                { "{Duration}", days + " man/days" },
                { "{MajorDueDate}", LSSM_LetterFormat.Tanggal(end.AddMonths(1)) },
                { "{MinorDueDate}", LSSM_LetterFormat.Tanggal(end.AddMonths(2)) },

                { "{LeadAuditor}", Names(members, "Lead Auditor") },
                { "{Auditors}", Names(members, "Auditor", "Auditor in Trainee") },
                { "{TechnicalExperts}", Names(members, "Technical Expert") },
                { "{Observers}", Names(members, "Observer", "Translator") },
                { "{TeamAuditors}", NamesExcept(members, "Lead Auditor", "Technical Expert") },
                { "{AuditorCount}", members.Rows.Count.ToString() }
            };
        }

        #endregion

        #region Value helpers

        private static string Val(DataRow r, string column)
        {
            if (!r.Table.Columns.Contains(column) || r[column] == DBNull.Value) return "";
            return Convert.ToString(r[column]);
        }

        private static string First(DataRow r, params string[] columns)
        {
            foreach (string c in columns)
            {
                string v = Val(r, c).Trim();
                if (v != "") return v;
            }
            return "";
        }

        private static string Dash(string s) { return string.IsNullOrWhiteSpace(s) ? "-" : s; }

        private static string Box(bool on) { return on ? Checked : Unchecked; }

        private static bool IsMultiSite(DataRow a)
        {
            if (a == null) return false;

            string flag = First(a, "IsMultiSite", "MultiSite").ToLowerInvariant();
            if (flag == "true" || flag == "1" || flag == "yes") return true;

            int n;
            return int.TryParse(First(a, "NoOfSites", "SiteCount", "NumberOfSites"), out n) && n > 1;
        }

        private static string Names(DataTable members, params string[] roles)
        {
            string s = string.Join(", ", members.AsEnumerable()
                .Where(r => roles.Contains(Convert.ToString(r["TeamRole"])))
                .Select(r => Convert.ToString(r["EmployeeName"])));
            return s == "" ? "-" : s;
        }

        private static string NamesExcept(DataTable members, params string[] roles)
        {
            string s = string.Join(", ", members.AsEnumerable()
                .Where(r => !roles.Contains(Convert.ToString(r["TeamRole"])))
                .Select(r => Convert.ToString(r["EmployeeName"])));
            return s == "" ? "-" : s;
        }

        private static void SplitScope(string stored, out string certified, out string extension)
        {
            stored = (stored ?? "").Replace("\r\n", "\n");

            int idx = -1, len = 0;
            foreach (string heading in ExtHeadings)
            {
                int i = stored.IndexOf(heading, StringComparison.OrdinalIgnoreCase);
                if (i >= 0 && (idx < 0 || i < idx)) { idx = i; len = heading.Length; }
            }

            if (idx < 0)
            {
                certified = stored.Replace(CertHeading, "").Trim();
                extension = "";
                return;
            }

            extension = stored.Substring(idx + len).Trim();
            certified = stored.Substring(0, idx).Replace(CertHeading, "").Trim();
        }

        #endregion

        #region Upload completed report

        private string ValidateUpload(int applicationId)
        {
            if (!IsReady(applicationId))
                return "This application is not at the Surveillance audit report step.";

            if (!fuReport.HasFile)
                return "Please choose the completed report file.";

            if (fuReport.PostedFile.ContentLength <= 0)
                return "The selected file is empty.";

            if (fuReport.PostedFile.ContentLength > MaxFileBytes)
                return "The file is too large. Maximum size is 20 MB.";

            string ext = Path.GetExtension(fuReport.FileName).ToLowerInvariant();
            if (ext != ".doc" && ext != ".docx" && ext != ".pdf")
                return "Please upload a Word (.doc, .docx) or PDF file.";

            if (objBLL.GetAssignmentIdByApplication(applicationId, AuditStage) <= 0)
                return "Surveillance audit assignment not found. Please save the audit assignment first.";

            return "";
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            int applicationId = Convert.ToInt32(hfApplicationID.Value);

            try
            {
                string error = ValidateUpload(applicationId);
                if (error != "")
                {
                    Alert(error);
                    return;
                }

                string ext = Path.GetExtension(fuReport.FileName).ToLowerInvariant();
                byte[] fileBytes = fuReport.FileBytes;
                byte[] pdfBytes = ext == ".pdf" ? fileBytes : ConvertToPdf(fileBytes);

                string dir = Server.MapPath(UploadFolder + AuditStage);
                Directory.CreateDirectory(dir);

                string baseName = "AuditReport_Stage" + AuditStage + "_App" + applicationId
                    + "_" + DateTime.Now.ToString("yyyyMMddHHmmss");

                File.WriteAllBytes(Path.Combine(dir, baseName + ext), fileBytes);
                if (ext != ".pdf")
                    File.WriteAllBytes(Path.Combine(dir, baseName + ".pdf"), pdfBytes);

                UpdateStatuses(applicationId);

                ShowUploaded(applicationId);
                Alert("Report uploaded and PDF generated successfully.");
            }
            catch (Exception ex)
            {
                Alert("Upload error: " + ex.Message);
            }
        }

        private byte[] ConvertToPdf(byte[] wordBytes)
        {
            try
            {
                using (MemoryStream input = new MemoryStream(wordBytes))
                using (Syncfusion.DocIO.DLS.WordDocument word = new Syncfusion.DocIO.DLS.WordDocument(input, Syncfusion.DocIO.FormatType.Automatic))
                using (Syncfusion.DocIORenderer.DocIORenderer renderer = new Syncfusion.DocIORenderer.DocIORenderer())
                using (Syncfusion.Pdf.PdfDocument pdf = renderer.ConvertToPDF(word))
                using (MemoryStream output = new MemoryStream())
                {
                    pdf.Save(output);
                    return output.ToArray();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("PDF conversion failed: " + ex.Message);
            }
        }

        private string LatestPdf(int applicationId)
        {
            string dir = Server.MapPath(UploadFolder + AuditStage);
            if (!Directory.Exists(dir)) return null;

            return Directory.GetFiles(dir, "AuditReport_Stage" + AuditStage + "_App" + applicationId + "_*.pdf")
                .OrderByDescending(f => f).FirstOrDefault();
        }

        private void ShowUploaded(int applicationId)
        {
            string dir = Server.MapPath(UploadFolder + AuditStage);
            if (!Directory.Exists(dir))
            {
                btnPreview.Visible = false;
                return;
            }

            string latest = Directory.GetFiles(dir, "AuditReport_Stage" + AuditStage + "_App" + applicationId + "_*")
                .OrderByDescending(f => f).FirstOrDefault();

            lblUploaded.Text = latest == null ? "" : "Last uploaded file: " + Path.GetFileName(latest);
            btnPreview.Visible = LatestPdf(applicationId) != null;
        }

        protected void btnPreview_Click(object sender, EventArgs e)
        {
            try
            {
                int applicationId = Convert.ToInt32(hfApplicationID.Value);

                string pdfPath = LatestPdf(applicationId);
                if (pdfPath == null)
                {
                    Alert("No PDF found. Please upload the completed report first.");
                    return;
                }

                Response.Clear();
                Response.ClearHeaders();
                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", "inline; filename=" + Path.GetFileName(pdfPath));
                Response.AddHeader("Content-Length", new FileInfo(pdfPath).Length.ToString());
                Response.TransmitFile(pdfPath);
                Response.Flush();
                Response.SuppressContent = true;
                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
            catch (System.Threading.ThreadAbortException)
            {
            }
            catch (Exception ex)
            {
                Alert("Preview error: " + ex.Message);
            }
        }

        private void UpdateStatuses(int applicationId)
        {
            int target = 38;
            int open = 37;

            int assignmentId = objBLL.GetAssignmentIdByApplication(applicationId, AuditStage);

            if (assignmentId > 0 && _cm.GetApplicationStatus(applicationId) >= open)
                _cm.UpdateAuditAssignmentStatus(assignmentId, target);

            if (_cm.GetApplicationStatus(applicationId) < target)
                _cm.UpdateApplicationStatus(applicationId, target);
        }

        #endregion

        #region Word helpers

        private void ReplaceTextInElement(OpenXmlElement container, Dictionary<string, string> replacements)
        {
            if (container == null) return;

            foreach (Paragraph p in container.Descendants<Paragraph>().ToList())
                ReplacePlaceholdersInParagraph(p, replacements);
        }

        private void ReplacePlaceholdersInParagraph(Paragraph paragraph, Dictionary<string, string> replacements)
        {
            List<Run> runs = paragraph.Descendants<Run>().ToList();
            if (runs.Count == 0) return;

            string fullText = string.Concat(runs.Select(r => r.InnerText));
            if (string.IsNullOrEmpty(fullText)) return;

            bool matched = false;
            string newText = fullText;
            foreach (KeyValuePair<string, string> kvp in replacements)
            {
                if (newText.Contains(kvp.Key))
                {
                    newText = newText.Replace(kvp.Key, kvp.Value ?? string.Empty);
                    matched = true;
                }
            }

            if (!matched) return;

            RunProperties rPr = runs[0].RunProperties != null
                ? (RunProperties)runs[0].RunProperties.CloneNode(true) : null;

            for (int i = 1; i < runs.Count; i++) runs[i].Remove();

            Run first = runs[0];
            first.RemoveAllChildren<OpenXmlText>();
            first.RemoveAllChildren<Break>();
            first.RemoveAllChildren<RunProperties>();
            if (rPr != null) first.PrependChild(rPr);

            string[] lines = newText.Replace("\r\n", "\n").Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                if (i > 0) first.AppendChild(new Break());
                first.AppendChild(new OpenXmlText(lines[i]) { Space = SpaceProcessingModeValues.Preserve });
            }
        }

        #endregion

        private void Alert(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                "alert('" + message.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ") + "');", true);
        }
    }
}