using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using LIMS.BLL;
using W = DocumentFormat.OpenXml.Wordprocessing;

namespace LIMS
{
    public partial class PanelInvitation : System.Web.UI.Page
    {

        LSPro_ApplicationBLL objBLL = new LSPro_ApplicationBLL();

        private const string TemplateFile = "~/InputFiles/Panel_Invitation_Template.docx";
        private const string Folder = "~/LSPRORequest/PanelInvitation/";

        protected void Page_Load(object sender, EventArgs e)
        {
            ScriptManager sm = ScriptManager.GetCurrent(Page);
            if (sm != null)
            {
                sm.RegisterPostBackControl(btnDownloadWord);
                sm.RegisterPostBackControl(btnUpload);
            }

            string licenseKey = "Ngo9BigBOggjGyl/VkV+XU9AclRDX3xKf0x/TGpQb19xflBPallYVBYiSV9jS3hTc0RnWX5cd3FcTmBdV091XA==";
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(licenseKey);

            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            //if (!IsPostBack && Request.QueryString["ID"] != null)
              //  LoadData(ToInt(Request.QueryString["ID"]));
            if (!IsPostBack && Request.QueryString["ApplicationId"] != null)
                LoadData(ToInt(Request.QueryString["ApplicationId"]));
        }

        private int RequestID
        {
            get { return ToInt(Request.QueryString["ApplicationId"]); }
        }

        private void LoadData(int requestID)
        {
            // defaults, used when nothing is saved yet
            txtLetterDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            txtAttachment.Text = "-";

            DataTable dt = objBLL.GetPanelInvitation(requestID);
            if (dt.Rows.Count == 0) return;

            DataRow r = dt.Rows[0];
            txtLetterNo.Text = GetSafeValue(r, "LetterNo");
            txtAttachment.Text = GetSafeValue(r, "Attachment");
            txtPanelTeam.Text = GetSafeValue(r, "PanelTeam");
            txtMeetingTime.Text = GetSafeValue(r, "MeetingTime");
            txtPlace.Text = GetSafeValue(r, "Place");
            txtCommodity.Text = GetSafeValue(r, "Commodity");
            txtApplicant.Text = GetSafeValue(r, "Applicant");

            DateTime? ld = GetDate(r, "LetterDate");
            if (ld.HasValue) txtLetterDate.Text = ld.Value.ToString("yyyy-MM-dd");
            DateTime? md = GetDate(r, "MeetingDate");
            if (md.HasValue) txtMeetingDate.Text = md.Value.ToString("yyyy-MM-dd");

            string pdfPath = GetSafeValue(r, "PdfPath");
            if (pdfPath != "" && File.Exists(Server.MapPath(pdfPath)))
            {
                hlPdf.NavigateUrl = pdfPath + "?v=" + DateTime.Now.Ticks;
                hlPdf.Visible = true;
            }
        }

        // ---------- Download Word (saves the form first) ----------

        protected void btnDownloadWord_Click(object sender, EventArgs e)
        {
            try
            {
                if (!SaveData()) return;

                byte[] bytes = BuildWordBytes(RequestID);

                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + RequestID + "-PanelInvitation.docx");
                Response.BinaryWrite(bytes);
                Response.Flush();
                Response.SuppressContent = true;
                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                ShowAlert(ex.Message);
            }
        }

        // ---------- Upload the edited Word file, create the PDF ----------

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            try
            {
                int requestID = RequestID;
                if (requestID == 0)
                {
                    ShowAlert("Request ID not found.");
                    return;
                }

                if (objBLL.GetPanelInvitation(requestID).Rows.Count == 0)
                {
                    ShowAlert("Please download the Word file once (it saves the form) before uploading.");
                    return;
                }

                if (!fuUpload.HasFile)
                {
                    ShowAlert("Please choose a Word file.");
                    return;
                }

                if (Path.GetExtension(fuUpload.FileName).ToLower() != ".docx")
                {
                    ShowAlert("Only .docx files are allowed.");
                    return;
                }

                string folder = Server.MapPath(Folder);
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

                string baseName = requestID + "-PanelInvitation";
                string wordPath = Path.Combine(folder, baseName + ".docx");
                string pdfPath = Path.Combine(folder, baseName + ".pdf");

                fuUpload.SaveAs(wordPath);
                ConvertToPdf(wordPath, pdfPath);

                objBLL.SavePanelInvitationFiles(requestID, Folder + baseName + ".docx", Folder + baseName + ".pdf",
                    ToInt(Convert.ToString(Session["UserID"])));

                hlPdf.NavigateUrl = Folder + baseName + ".pdf?v=" + DateTime.Now.Ticks;
                hlPdf.Visible = true;
                ShowAlert("Word file uploaded and PDF created successfully.");
            }
            catch (Exception ex)
            {
                ShowAlert(ex.Message);
            }
        }

        // ---------- save ----------

        private bool IsEmpty(TextBox t)
        {
            bool empty = t.Text.Trim() == "";
            t.BackColor = empty ? Color.LightPink : Color.Empty;
            return empty;
        }

        private bool SaveData()
        {
            if (RequestID == 0)
            {
                ShowAlert("Request ID not found.");
                return false;
            }

            bool bad = false;
            foreach (TextBox t in new TextBox[] { txtLetterNo, txtLetterDate, txtPanelTeam, txtMeetingDate,
                                                  txtMeetingTime, txtPlace, txtCommodity, txtApplicant })
                if (IsEmpty(t)) bad = true;

            if (bad)
            {
                ShowAlert("Fill Highlighted Fields.");
                return false;
            }

            DateTime d;
            DateTime? letterDate = DateTime.TryParse(txtLetterDate.Text, out d) ? (DateTime?)d : null;
            DateTime? meetingDate = DateTime.TryParse(txtMeetingDate.Text, out d) ? (DateTime?)d : null;

            objBLL.SavePanelInvitation(
                RequestID,
                txtLetterNo.Text.Trim(),
                letterDate,
                txtAttachment.Text.Trim(),
                string.Join("\n", ParseMembers(txtPanelTeam.Text).ToArray()),
                meetingDate,
                txtMeetingTime.Text.Trim(),
                txtPlace.Text.Trim(),
                txtCommodity.Text.Trim(),
                txtApplicant.Text.Trim(),
                ToInt(Convert.ToString(Session["UserID"])));

            return true;
        }

        // one name per line; a typed "1." in front is removed because Word numbers the names itself
        private List<string> ParseMembers(string text)
        {
            return (text ?? "").Replace("\r", "").Split('\n')
                .Select(x => Regex.Replace(x.Trim(), @"^\d+[\.\)]\s*", ""))
                .Where(x => x != "")
                .ToList();
        }

        // ---------- Word / PDF ----------

        private byte[] BuildWordBytes(int requestID)
        {
            DataTable dt = objBLL.GetPanelInvitation(requestID);
            if (dt.Rows.Count == 0) throw new Exception("Invitation data not found.");
            DataRow r = dt.Rows[0];

            DateTime? letterDate = GetDate(r, "LetterDate");
            DateTime? meetingDate = GetDate(r, "MeetingDate");
            CultureInfo ci = CultureInfo.InvariantCulture;

            byte[] templateBytes = File.ReadAllBytes(Server.MapPath(TemplateFile));
            using (MemoryStream ms = new MemoryStream())
            {
                ms.Write(templateBytes, 0, templateBytes.Length);

                using (WordprocessingDocument doc = WordprocessingDocument.Open(ms, true))
                {
                    W.Body body = doc.MainDocumentPart.Document.Body;

                    FindAndReplace(body, "{LetterDate}", letterDate.HasValue ? letterDate.Value.ToString("d MMMM yyyy", ci) : "");
                    FindAndReplace(body, "{LetterNo}", GetSafeValue(r, "LetterNo"));
                    FindAndReplace(body, "{Attachment}", GetSafeValue(r, "Attachment") == "" ? "-" : GetSafeValue(r, "Attachment"));
                    FindAndReplace(body, "{Day}", meetingDate.HasValue ? meetingDate.Value.ToString("dddd", ci) : "");
                    FindAndReplace(body, "{MeetingDate}", meetingDate.HasValue ? meetingDate.Value.ToString("d MMMM yyyy", ci) : "");
                    FindAndReplace(body, "{MeetingTime}", GetSafeValue(r, "MeetingTime"));
                    FindAndReplace(body, "{Place}", GetSafeValue(r, "Place"));
                    FindAndReplace(body, "{Commodity}", GetSafeValue(r, "Commodity"));
                    FindAndReplace(body, "{Applicant}", GetSafeValue(r, "Applicant"));

                    // Panel team: first name on the "Dear" line, every other name gets its own line
                    List<string> members = ParseMembers(GetSafeValue(r, "PanelTeam"));
                    FindAndReplace(body, "{PanelFirst}", members.Count > 0 ? "1. " + members[0] : "");

                    W.Paragraph tpl = body.Descendants<W.Paragraph>()
                        .FirstOrDefault(p => p.InnerText.Contains("{PanelRest}"));
                    if (tpl != null)
                    {
                        OpenXmlElement anchor = tpl;
                        for (int i = 1; i < members.Count; i++)
                        {
                            W.Paragraph np = (W.Paragraph)tpl.CloneNode(true);
                            SetParagraphText(np, (i + 1) + ". " + members[i]);
                            anchor.InsertAfterSelf(np);
                            anchor = np;
                        }
                        tpl.Remove();
                    }

                    doc.MainDocumentPart.Document.Save();
                }

                return ms.ToArray();
            }
        }

        private void ConvertToPdf(string wordPath, string pdfPath)
        {
            using (FileStream wordStream = new FileStream(wordPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (Syncfusion.DocIO.DLS.WordDocument wordDoc =
                       new Syncfusion.DocIO.DLS.WordDocument(wordStream, Syncfusion.DocIO.FormatType.Docx))
            using (Syncfusion.DocIORenderer.DocIORenderer renderer = new Syncfusion.DocIORenderer.DocIORenderer())
            using (Syncfusion.Pdf.PdfDocument pdfDoc = renderer.ConvertToPDF(wordDoc))
            using (FileStream pdfStream = new FileStream(pdfPath, FileMode.Create, FileAccess.Write))
            {
                pdfDoc.Save(pdfStream);
            }
        }

        // Replaces a placeholder everywhere (works even when Word splits it across runs)
        private void FindAndReplace(OpenXmlElement root, string find, string value)
        {
            if (value == null) value = "";

            foreach (W.Paragraph p in root.Descendants<W.Paragraph>().ToList())
            {
                List<W.Text> texts = p.Descendants<W.Text>().ToList();
                if (texts.Count == 0) continue;

                string full = string.Concat(texts.Select(t => t.Text));
                if (full.IndexOf(find, StringComparison.Ordinal) < 0) continue;

                texts[0].Text = full.Replace(find, value);
                texts[0].Space = SpaceProcessingModeValues.Preserve;
                for (int i = 1; i < texts.Count; i++)
                    texts[i].Text = "";
            }
        }

        private void SetParagraphText(W.Paragraph p, string text)
        {
            List<W.Text> texts = p.Descendants<W.Text>().ToList();
            if (texts.Count == 0) return;

            texts[0].Text = text;
            texts[0].Space = SpaceProcessingModeValues.Preserve;
            for (int i = 1; i < texts.Count; i++)
                texts[i].Text = "";
        }

        // ---------- helpers ----------

        private DateTime? GetDate(DataRow row, string columnName)
        {
            if (row == null || !row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
                return null;
            return Convert.ToDateTime(row[columnName]);
        }

        private int ToInt(string s)
        {
            int v;
            return int.TryParse(s, out v) ? v : 0;
        }

        private string GetSafeValue(DataRow row, string columnName)
        {
            if (row == null || !row.Table.Columns.Contains(columnName)) return "";
            if (row[columnName] == DBNull.Value) return "";
            return row[columnName].ToString();
        }

        private void ShowAlert(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                "alert('" + message.Replace("'", "").Replace("\r", " ").Replace("\n", " ") + "');", true);
        }
    }
}