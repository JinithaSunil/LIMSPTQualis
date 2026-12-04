using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web.UI;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using LIMS.BLL;
using W = DocumentFormat.OpenXml.Wordprocessing;

namespace LIMS
{
    public partial class PanelTeamAssignmentLetter : System.Web.UI.Page
    {
        LSPro_ApplicationBLL objBLL = new LSPro_ApplicationBLL();

        private const string TemplateFile = "~/InputFiles/PanelTeamAssignmentLetter_Template.docx";
        private const string Folder = "~/LSPRORequest/PanelLetter/";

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

            if (!IsPostBack)
            {
                // ID in the address is the request id
                //hfRequestID.Value = ToInt(Request.QueryString["ID"]).ToString();
                hfRequestID.Value = ToInt(Request.QueryString["ApplicationId"]).ToString();
                LoadData(ToInt(hfRequestID.Value));
            }
        }

        private void LoadData(int requestID)
        {
            DataTable dt = objBLL.GetPanelLetter(requestID);
            if (dt.Rows.Count == 0) return;
            DataRow r = dt.Rows[0];

            txtLetterNo.Text = GetSafeValue(r, "LetterNo");
            txtAttachment.Text = GetSafeValue(r, "Attachment");
            DateTime d;
            if (DateTime.TryParse(GetSafeValue(r, "MeetingDate"), out d))
                txtMeetingDate.Text = d.ToString("yyyy-MM-dd");
            txtMeetingTime.Text = GetSafeValue(r, "MeetingTime");
            txtCompanyName.Text = GetSafeValue(r, "CompanyName");
            txtBrand.Text = GetSafeValue(r, "Brand"); 



            txtCompanyAddress.Text = GetSafeValue(r, "CompanyAddress");
            txtProducts.Text = GetSafeValue(r, "Products");
            txtStandards.Text = GetSafeValue(r, "Standards");
             txtMember1.Text = GetSafeValue(r, "Member1");
            txtMember2.Text = GetSafeValue(r, "Member2");

            string pdfPath = GetSafeValue(r, "PdfPath");
            if (pdfPath != "" && File.Exists(Server.MapPath(pdfPath)))
            {
                hlPdf.NavigateUrl = pdfPath + "?v=" + DateTime.Now.Ticks;
                hlPdf.Visible = true;
            }
        }

        // saves the textboxes
        private int SaveData()
        {
            int requestID = ToInt(hfRequestID.Value);
            if (requestID == 0) throw new Exception("Request ID is missing in the address.");

            DateTime d;
            DateTime? meetingDate = DateTime.TryParse(txtMeetingDate.Text, out d) ? (DateTime?)d : null;

            objBLL.SavePanelLetter(requestID,
                txtLetterNo.Text.Trim(), txtAttachment.Text.Trim(), meetingDate, txtMeetingTime.Text.Trim(),
                txtCompanyName.Text.Trim(), txtBrand.Text.Trim(), txtCompanyAddress.Text.Trim(),
                txtProducts.Text.Trim(), txtStandards.Text.Trim(),
                txtMember1.Text.Trim(), txtMember2.Text.Trim(),
                ToInt(Convert.ToString(Session["UserID"])));

            return requestID;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                SaveData();
                ShowAlert("Saved successfully. You can now download the Word file.");
            }
            catch (Exception ex)
            {
                ShowAlert(ex.Message);
            }
        }

        protected void btnDownloadWord_Click(object sender, EventArgs e)
        {
            try
            {
                // the textboxes are saved first, so the Word file always has the latest data
                int requestID = SaveData();
                DataRow r = objBLL.GetPanelLetter(requestID).Rows[0];

                byte[] templateBytes = File.ReadAllBytes(Server.MapPath(TemplateFile));
                using (MemoryStream ms = new MemoryStream())
                {
                    ms.Write(templateBytes, 0, templateBytes.Length);

                    using (WordprocessingDocument doc = WordprocessingDocument.Open(ms, true))
                    {
                        W.Body body = doc.MainDocumentPart.Document.Body;

                        // date as dd/MM/yyyy
                        DateTime md;
                        FindAndReplace(body, "{MeetingDate}", DateTime.TryParse(GetSafeValue(r, "MeetingDate"), out md)
                            ? md.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture) : "");

                        // every other {ColumnName} is replaced by the saved value
                        foreach (DataColumn col in r.Table.Columns)
                            FindAndReplace(body, "{" + col.ColumnName + "}", GetSafeValue(r, col.ColumnName));

                        doc.MainDocumentPart.Document.Save();
                    }

                    Response.Clear();
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + requestID + "-PanelTeamLetter.docx");
                    Response.BinaryWrite(ms.ToArray());
                    Response.Flush();
                    Response.End();
                }
            }
            catch (System.Threading.ThreadAbortException)
            {
                // Response.End() always throws this; ignore it
            }
            catch (Exception ex)
            {
                ShowAlert(ex.Message);
            }
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            try
            {
                int requestID = ToInt(hfRequestID.Value);
                if (requestID == 0)
                {
                    ShowAlert("Request ID is missing in the address.");
                    return;
                }

                if (!fuWord.HasFile)
                {
                    ShowAlert("Please choose a Word file.");
                    return;
                }

                if (Path.GetExtension(fuWord.FileName).ToLower() != ".docx")
                {
                    ShowAlert("Only .docx files are allowed.");
                    return;
                }

                string folder = Server.MapPath(Folder);
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

                string baseName = requestID + "-PanelTeamLetter";
                string wordPath = Path.Combine(folder, baseName + ".docx");
                string pdfPath = Path.Combine(folder, baseName + ".pdf");

                // 1. save the uploaded Word file
                fuWord.SaveAs(wordPath);

                // 2. convert Word to PDF (Syncfusion DocIO)
                using (FileStream wordStream = new FileStream(wordPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (Syncfusion.DocIO.DLS.WordDocument wordDoc =
                           new Syncfusion.DocIO.DLS.WordDocument(wordStream, Syncfusion.DocIO.FormatType.Docx))
                using (Syncfusion.DocIORenderer.DocIORenderer renderer = new Syncfusion.DocIORenderer.DocIORenderer())
                using (Syncfusion.Pdf.PdfDocument pdfDoc = renderer.ConvertToPDF(wordDoc))
                using (FileStream pdfStream = new FileStream(pdfPath, FileMode.Create, FileAccess.Write))
                {
                    pdfDoc.Save(pdfStream);
                }

                // 3. store both paths in the database
                objBLL.SavePanelLetterFiles(requestID, Folder + baseName + ".docx", Folder + baseName + ".pdf",
                    ToInt(Convert.ToString(Session["UserID"])));

                // 4. show the Open PDF button
                hlPdf.NavigateUrl = Folder + baseName + ".pdf?v=" + DateTime.Now.Ticks;
                hlPdf.Visible = true;

                ShowAlert("Uploaded and PDF created successfully.");
            }
            catch (Exception ex)
            {
                ShowAlert(ex.Message);
            }
        }

        // Replaces one placeholder everywhere in the document (works even when Word splits it across runs)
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