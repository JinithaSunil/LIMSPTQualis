using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using LIMS.BLL;
using OpenXmlPowerTools;using System.Text.RegularExpressions;
using W = DocumentFormat.OpenXml.Wordprocessing;

namespace LIMS
{
    public partial class LSPRO_Sample_ApplicationVerification : System.Web.UI.Page
    {
        LSPro_ApplicationBLL objBLL = new LSPro_ApplicationBLL();

        private const string TemplateFile = "~/InputFiles/LSPRO_Sample_ApplicationVerification_Template.docx";
        private const string Folder = "~/LSPRORequest/Verification/";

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
            //    LoadData(ToInt(Request.QueryString["ID"]));
            if (!IsPostBack && Request.QueryString["ApplicationId"] != null)
                LoadData(ToInt(Request.QueryString["ApplicationId"]));
        }

        private void LoadData(int verificationID)
        {
            DataTable dt = objBLL.GetSample(verificationID);
            if (dt.Rows.Count == 0) return;
            DataRow r = dt.Rows[0];

            hfVerificationID.Value = verificationID.ToString();
            txtApplicantName.Text = GetSafeValue(r, "ApplicantName");
            txtVerifiedBy.Text = GetSafeValue(r, "VerifiedBy");

            string pdfPath = GetSafeValue(r, "PdfPath");
            if (pdfPath != "" && File.Exists(Server.MapPath(pdfPath)))
            {
                hlPdf.NavigateUrl = pdfPath + "?v=" + DateTime.Now.Ticks;
                hlPdf.Visible = true;
            }
        }
        private int SaveData()
        {
            int id = objBLL.SaveSample(
                ToInt(hfVerificationID.Value),
                txtApplicantName.Text.Trim(),
                txtVerifiedBy.Text.Trim(),
                ToInt(Convert.ToString(Session["UserID"])));

            hfVerificationID.Value = id.ToString();
            return id;
        }

        protected void btnSave_Click(object sender, EventArgs e)
       {
            if (!Page.IsValid) return;

            try
            {
                SaveData(); SetStatus("53");
                ShowAlert("Saved successfully. You can now download the Word file.");
            }
            catch (Exception ex)
            {
                ShowAlert(ex.Message);
            }
        }

        protected void btnDownloadWord_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                // the textboxes are saved first, so the Word file always has the latest data
                int id = SaveData();
                DataRow r = objBLL.GetSample(id).Rows[0];
   

                byte[] templateBytes = File.ReadAllBytes(Server.MapPath(TemplateFile));
                using (MemoryStream ms = new MemoryStream())
                {
                    ms.Write(templateBytes, 0, templateBytes.Length);

                    using (WordprocessingDocument doc = WordprocessingDocument.Open(ms, true))
                    {
                        W.Body body = doc.MainDocumentPart.Document.Body;

                        // every {ColumnName} is replaced by the saved value
                        foreach (DataColumn col in r.Table.Columns)
                            FindAndReplace(body, "{" + col.ColumnName + "}", GetSafeValue(r, col.ColumnName));

                        // documents uploaded for this request: ticked box
                        foreach (DataRow d in objBLL.GetRequestDocuments(ToInt(Request.QueryString["RequestID"])).Rows)
                            FindAndReplace(body, "{Doc_" + d["DocumentID"] + "}", "\u2612");

                        // documents not uploaded: empty box
                        foreach (W.Text t in body.Descendants<W.Text>().ToList())
                        {
                            if (t.Text != null && t.Text.Contains("{Doc_"))
                                t.Text = Regex.Replace(t.Text, @"\{Doc_\d+\}", "\u2610");
                        }
                        doc.MainDocumentPart.Document.Save();
                    }

                    Response.Clear();
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + id + "-ApplicationVerification.docx");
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
                int id = ToInt(hfVerificationID.Value);
                if (id == 0)
                {
                    ShowAlert("Please save first.");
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

                string baseName = id + "-ApplicationVerification";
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
                objBLL.SaveSampleFiles(id, Folder + baseName + ".docx", Folder + baseName + ".pdf",
                    ToInt(Convert.ToString(Session["UserID"])));
                SetStatus("54");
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
        // updates the status of the request given in the address (?RequestID=7)
        private void SetStatus(string status)
        {
            int requestID = ToInt(Request.QueryString["ID"]);
            if (requestID > 0) objBLL.UpdateRequestStatus(requestID, status);
        }
    }
}