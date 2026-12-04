using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using LIMS.BLL;
using W = DocumentFormat.OpenXml.Wordprocessing;

namespace LIMS
{
    public partial class LSPRO_PanelTeamMinutes : System.Web.UI.Page
    {
        LSPro_ApplicationBLL objBLL = new LSPro_ApplicationBLL();

        private const string TemplateFile = "~/InputFiles/LSPRO_PanelTeamMinutes.docx";
        private const string Folder = "~/LSPRORequest/PanelMinutes/";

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

            if (Session["UserID"] == null) { Response.Redirect("Login.aspx"); return; }

            if (!IsPostBack)
            {
                //hfRequestID.Value = ToInt(Request.QueryString["ID"]).ToString();
                hfRequestID.Value = ToInt(Request.QueryString["ApplicationId"]).ToString();
                LoadData(ToInt(hfRequestID.Value));
            }
        }

        private void LoadData(int requestID)
        {
            DataTable dt = objBLL.GetPanelTeamMinutes(requestID);

            // If no minutes saved yet, pull from the main Application Request
            if (dt.Rows.Count == 0)
            {
                DataTable dtApp = objBLL.GetApplicationDataForPanelteamMinutes(requestID);
                if (dtApp.Rows.Count > 0)
                {
                    DataRow app = dtApp.Rows[0];

                    // Pre-fill from Application Request
                    txtProductName.Text = GetSafeValue(app, "ProductName");
                    txtProductTypes.Text = GetSafeValue(app, "ProductType");
                    txtCertStandards.Text = GetSafeValue(app, "SNIStandards");
                    txtBrand.Text = GetSafeValue(app, "Brand");
                    txtApplicantName.Text = GetSafeValue(app, "AppCompanyName");
                    txtApplicantAddress.Text = GetSafeValue(app, "AppAddress");
                    txtDecAppName.Text = GetSafeValue(app, "AppCompanyName");
                    txtDecAddress.Text = GetSafeValue(app, "AppAddress");

                }
                return;
            }

            // If minutes already exist, load the saved data
            DataRow r = dt.Rows[0];

            txtMinutesNo.Text = GetSafeValue(r, "MinutesNo");
            txtDay.Text = GetSafeValue(r, "MeetingDay");
            txtDate.Text = GetSafeValue(r, "MeetingDate");
            txtMonth.Text = GetSafeValue(r, "MeetingMonth");
            txtYear.Text = GetSafeValue(r, "MeetingYear");

            txtProductName.Text = GetSafeValue(r, "ProductName");
            txtProductTypes.Text = GetSafeValue(r, "ProductTypes");
            txtCertStandards.Text = GetSafeValue(r, "CertifiedStandards");

            DateTime d;
            if (DateTime.TryParse(GetSafeValue(r, "SamplingDate"), out d))
                txtSamplingDate.Text = d.ToString("yyyy-MM-dd");

            txtSamplingOfficer.Text = GetSafeValue(r, "SamplingOfficer");
            txtBrand.Text = GetSafeValue(r, "Brand");
            txtLab.Text = GetSafeValue(r, "TestingLaboratory");
            txtApplicantName.Text = GetSafeValue(r, "ApplicantName");
            txtApplicantAddress.Text = GetSafeValue(r, "ApplicantAddress");

            string stdMet = GetSafeValue(r, "DecisionStandardMet");
            if (!string.IsNullOrEmpty(stdMet) && rblStandardMet.Items.FindByValue(stdMet) != null)
                rblStandardMet.SelectedValue = stdMet;

            txtSNINo.Text = GetSafeValue(r, "DecisionSNINo");

            string appGranted = GetSafeValue(r, "DecisionApplication");
            if (!string.IsNullOrEmpty(appGranted) && rblGranted.Items.FindByValue(appGranted) != null)
                rblGranted.SelectedValue = appGranted;

            txtDecAppName.Text = GetSafeValue(r, "DecisionApplicantName");
            txtDecAddress.Text = GetSafeValue(r, "DecisionAddress");
            txtDecProdType.Text = GetSafeValue(r, "DecisionProductType");

            string pdfPath = GetSafeValue(r, "PdfPath");
            if (pdfPath != "" && File.Exists(Server.MapPath(pdfPath)))
            {
                hlPdf.NavigateUrl = pdfPath + "?v=" + DateTime.Now.Ticks;
                hlPdf.Visible = true;
            }
        }

        private int SaveData()
        {
            int requestID = ToInt(hfRequestID.Value);
            if (requestID == 0) throw new Exception("Request ID missing.");

            DateTime d;
            DateTime? sDate = DateTime.TryParse(txtSamplingDate.Text, out d) ? (DateTime?)d : null;

            objBLL.SavePanelTeamMinutes(requestID,
                txtMinutesNo.Text.Trim(), txtDay.Text.Trim(), txtDate.Text.Trim(), txtMonth.Text.Trim(), txtYear.Text.Trim(),
                txtProductName.Text.Trim(), txtProductTypes.Text.Trim(), txtCertStandards.Text.Trim(),
                sDate, txtSamplingOfficer.Text.Trim(), txtBrand.Text.Trim(), txtLab.Text.Trim(),
                txtApplicantName.Text.Trim(), txtApplicantAddress.Text.Trim(),
                rblStandardMet.SelectedValue, txtSNINo.Text.Trim(),
                rblGranted.SelectedValue, txtDecAppName.Text.Trim(), txtDecAddress.Text.Trim(), txtDecProdType.Text.Trim(),
                ToInt(Convert.ToString(Session["UserID"])));

            return requestID;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try { SaveData(); ShowAlert("Saved successfully."); }
            catch (Exception ex) { ShowAlert(ex.Message); }
        }

        protected void btnDownloadWord_Click(object sender, EventArgs e)
        {
            try
            {
                int requestID = SaveData();
                DataRow r = objBLL.GetPanelTeamMinutes(requestID).Rows[0];

                byte[] templateBytes = File.ReadAllBytes(Server.MapPath(TemplateFile));
                using (MemoryStream ms = new MemoryStream())
                {
                    ms.Write(templateBytes, 0, templateBytes.Length);

                    using (WordprocessingDocument doc = WordprocessingDocument.Open(ms, true))
                    {
                        W.Body body = doc.MainDocumentPart.Document.Body;

                        FindAndReplace(body, "{MinutesNo}", GetSafeValue(r, "MinutesNo"));
                        FindAndReplace(body, "{Day}", GetSafeValue(r, "MeetingDay"));
                        FindAndReplace(body, "{Date}", GetSafeValue(r, "MeetingDate"));
                        FindAndReplace(body, "{Month}", GetSafeValue(r, "MeetingMonth"));
                        FindAndReplace(body, "{Year}", GetSafeValue(r, "MeetingYear"));

                        FindAndReplace(body, "{ProductName}", GetSafeValue(r, "ProductName"));
                        FindAndReplace(body, "{ProductTypes}", GetSafeValue(r, "ProductTypes"));
                        FindAndReplace(body, "{CertStandards}", GetSafeValue(r, "CertifiedStandards"));

                        DateTime sd;
                        FindAndReplace(body, "{SamplingDate}", DateTime.TryParse(GetSafeValue(r, "SamplingDate"), out sd)
                            ? sd.ToString("dd/MM/yyyy") : "");

                        FindAndReplace(body, "{SamplingOfficer}", GetSafeValue(r, "SamplingOfficer"));
                        FindAndReplace(body, "{Brand}", GetSafeValue(r, "Brand"));
                        FindAndReplace(body, "{Lab}", GetSafeValue(r, "TestingLaboratory"));
                        FindAndReplace(body, "{AppName}", GetSafeValue(r, "ApplicantName"));
                        FindAndReplace(body, "{AppAddress}", GetSafeValue(r, "ApplicantAddress"));

                        FindAndReplace(body, "{StandardMet}", GetSafeValue(r, "DecisionStandardMet"));
                        FindAndReplace(body, "{SNINo}", GetSafeValue(r, "DecisionSNINo"));
                        FindAndReplace(body, "{Granted}", GetSafeValue(r, "DecisionApplication"));
                        FindAndReplace(body, "{DecAppName}", GetSafeValue(r, "DecisionApplicantName"));
                        FindAndReplace(body, "{DecAddress}", GetSafeValue(r, "DecisionAddress"));
                        FindAndReplace(body, "{DecProdType}", GetSafeValue(r, "DecisionProductType"));

                        doc.MainDocumentPart.Document.Save();
                    }

                    Response.Clear();
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + requestID + "-PanelTeamMinutes.docx");
                    Response.BinaryWrite(ms.ToArray());
                    Response.Flush();
                    Response.End();
                }
            }
            catch (System.Threading.ThreadAbortException) { }
            catch (Exception ex) { ShowAlert(ex.Message); }
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            try
            {
                int requestID = ToInt(hfRequestID.Value);
                if (requestID == 0 || !fuWord.HasFile || Path.GetExtension(fuWord.FileName).ToLower() != ".docx")
                { ShowAlert("Invalid request or file."); return; }

                string folder = Server.MapPath(Folder);
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

                string baseName = requestID + "-PanelMinutes";
                string wordPath = Path.Combine(folder, baseName + ".docx");
                string pdfPath = Path.Combine(folder, baseName + ".pdf");

                fuWord.SaveAs(wordPath);

                using (FileStream wordStream = new FileStream(wordPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (Syncfusion.DocIO.DLS.WordDocument wordDoc = new Syncfusion.DocIO.DLS.WordDocument(wordStream, Syncfusion.DocIO.FormatType.Docx))
                using (Syncfusion.DocIORenderer.DocIORenderer renderer = new Syncfusion.DocIORenderer.DocIORenderer())
                using (Syncfusion.Pdf.PdfDocument pdfDoc = renderer.ConvertToPDF(wordDoc))
                using (FileStream pdfStream = new FileStream(pdfPath, FileMode.Create, FileAccess.Write))
                {
                    pdfDoc.Save(pdfStream);
                }

                objBLL.SavePanelTeamMinutesFiles(requestID, Folder + baseName + ".docx", Folder + baseName + ".pdf", ToInt(Convert.ToString(Session["UserID"])));

                hlPdf.NavigateUrl = Folder + baseName + ".pdf?v=" + DateTime.Now.Ticks;
                hlPdf.Visible = true;
                ShowAlert("Uploaded and PDF created.");
            }
            catch (Exception ex) { ShowAlert(ex.Message); }
        }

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
                for (int i = 1; i < texts.Count; i++) texts[i].Text = "";
            }
        }

        private int ToInt(string s) => int.TryParse(s, out int v) ? v : 0;

        private string GetSafeValue(DataRow row, string columnName)
        {
            if (row == null || !row.Table.Columns.Contains(columnName)) return "";
            if (row[columnName] == DBNull.Value) return "";
            return row[columnName].ToString();
        }

        private void ShowAlert(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "msg", "alert('" + message.Replace("'", "").Replace("\r", " ").Replace("\n", " ") + "');", true);
        }
    }
}