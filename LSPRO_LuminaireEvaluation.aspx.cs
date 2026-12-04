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
    public partial class LSPRO_LuminaireEvaluation : System.Web.UI.Page
    {
        LSPro_ApplicationBLL objBLL = new LSPro_ApplicationBLL();

        private const string TemplateFile = "~/InputFiles/LuminaireEvaluationTemplate.docx";
        private const string Folder = "~/LSPRORequest/Luminaire/";

        // activities added on this page: one grid row each
        private DataTable Activities
        {
            get { return (DataTable)ViewState["Activities"]; }
            set { ViewState["Activities"] = value; }
        }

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
                //  hfRequestID.Value = ToInt(Request.QueryString["ID"]).ToString();
                hfRequestID.Value = ToInt(Request.QueryString["ApplicationId"]).ToString();
                Activities = CreateTable();
                LoadData(ToInt(hfRequestID.Value));
            }
        }

        private DataTable CreateTable()
        {
            DataTable t = new DataTable("Activities");
            t.Columns.Add("Activity", typeof(string));
            t.Columns.Add("Result", typeof(string));
            t.Columns.Add("Info", typeof(string));
            return t;
        }

        private void BindGrid()
        {
            gvActivities.DataSource = Activities;
            gvActivities.DataBind();
        }

        private string At(string[] a, int i)
        {
            return i < a.Length ? a[i] : "";
        }

        private void LoadData(int requestID)
        {
            DataTable dt = objBLL.GetLuminaire(requestID);
            if (dt.Rows.Count == 0) { BindGrid(); return; }
            DataRow r = dt.Rows[0];

            txtApplicantName.Text = GetSafeValue(r, "ApplicantName");
            txtTypeSize.Text = GetSafeValue(r, "TypeSize");
            txtStandardRef.Text = GetSafeValue(r, "StandardRef");
            txtTestNo.Text = GetSafeValue(r, "TestNo");
            txtApplicantAddress.Text = GetSafeValue(r, "ApplicantAddress");
            DateTime d;
            if (DateTime.TryParse(GetSafeValue(r, "SignDate"), out d))
                txtSignDate.Text = d.ToString("yyyy-MM-dd");
            txtEngineerName.Text = GetSafeValue(r, "EngineerName");

            // saved "A|B|C" columns back into the grid
            DataTable t = CreateTable();
            if (GetSafeValue(r, "Activities") != "")
            {
                string[] a = GetSafeValue(r, "Activities").Split('|');
                string[] res = GetSafeValue(r, "Results").Split('|');
                string[] inf = GetSafeValue(r, "Informations").Split('|');
                for (int i = 0; i < a.Length; i++)
                    t.Rows.Add(a[i], At(res, i), At(inf, i));
            }
            Activities = t;
            BindGrid();

            string pdfPath = GetSafeValue(r, "PdfPath");
            if (pdfPath != "" && File.Exists(Server.MapPath(pdfPath)))
            {
                hlPdf.NavigateUrl = pdfPath + "?v=" + DateTime.Now.Ticks;
                hlPdf.Visible = true;
            }
        }

        // ---------- GRID ----------
        private void AddRow()
        {
            Activities.Rows.Add(txtActivity.Text.Trim(), rblResult.SelectedValue, txtInfo.Text.Trim());
            txtActivity.Text = "";
            txtInfo.Text = "";
            rblResult.SelectedIndex = 0;
            BindGrid();
        }

        protected void btnAddActivity_Click(object sender, EventArgs e)
        {
            if (txtActivity.Text.Trim() == "")
            {
                ShowAlert("Please enter the activity description.");
                return;
            }
            AddRow();
        }

        protected void gvActivities_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Activities.Rows[e.RowIndex].Delete();
            Activities.AcceptChanges();
            BindGrid();
        }

        // joins one grid column with |  (a | typed by the user becomes /)
        private string JoinColumn(string col)
        {
            List<string> list = new List<string>();
            foreach (DataRow r in Activities.Rows)
                list.Add(r[col].ToString().Replace("|", "/"));
            return string.Join("|", list.ToArray());
        }

        // ---------- SAVE ----------
        private int SaveData()
        {
            int requestID = ToInt(hfRequestID.Value);
            if (requestID == 0) throw new Exception("Request ID is missing in the address.");

            // an activity typed in the boxes but not added with + is added now
            if (txtActivity.Text.Trim() != "") AddRow();

            DateTime d;
            DateTime? signDate = DateTime.TryParse(txtSignDate.Text, out d) ? (DateTime?)d : null;

            objBLL.SaveLuminaire(requestID,
                txtApplicantName.Text.Trim(), txtTypeSize.Text.Trim(), txtStandardRef.Text.Trim(), txtTestNo.Text.Trim(),
                txtApplicantAddress.Text.Trim(), signDate, txtEngineerName.Text.Trim(),
                JoinColumn("Activity"), JoinColumn("Result"), JoinColumn("Info"),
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

        // ---------- DOWNLOAD WORD ----------
        protected void btnDownloadWord_Click(object sender, EventArgs e)
        {
            try
            {
                // the data is saved first, so the Word file always has the latest values
                int requestID = SaveData();
                DataRow r = objBLL.GetLuminaire(requestID).Rows[0];

                byte[] templateBytes = File.ReadAllBytes(Server.MapPath(TemplateFile));
                using (MemoryStream ms = new MemoryStream())
                {
                    ms.Write(templateBytes, 0, templateBytes.Length);

                    using (WordprocessingDocument doc = WordprocessingDocument.Open(ms, true))
                    {
                        W.Body body = doc.MainDocumentPart.Document.Body;

                        // date as dd/MM/yyyy
                        DateTime sd;
                        FindAndReplace(body, "{SignDate}", DateTime.TryParse(GetSafeValue(r, "SignDate"), out sd)
                            ? sd.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture) : "");

                        // every other {ColumnName} is replaced by the saved value
                        foreach (DataColumn col in r.Table.Columns)
                            FindAndReplace(body, "{" + col.ColumnName + "}", GetSafeValue(r, col.ColumnName));

                        FillActivityRows(body, r);

                        doc.MainDocumentPart.Document.Save();
                    }

                    Response.Clear();
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + requestID + "-LuminaireEvaluation.docx");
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

        private void FillActivityRows(OpenXmlElement root, DataRow r)
        {
            W.TableRow template = root.Descendants<W.TableRow>()
                .FirstOrDefault(x => x.InnerText.Contains("{Activity}"));
            if (template == null) return;

            if (GetSafeValue(r, "Activities") == "")
            {
                template.Remove();
                return;
            }

            string[] a = GetSafeValue(r, "Activities").Split('|');
            string[] res = GetSafeValue(r, "Results").Split('|');
            string[] inf = GetSafeValue(r, "Informations").Split('|');

            OpenXmlElement anchor = template;
            for (int i = 0; i < a.Length; i++)
            {
                W.TableRow row = (W.TableRow)template.CloneNode(true);
                FindAndReplace(row, "{No}", (i + 1).ToString());
                FindAndReplace(row, "{Activity}", a[i]);
                FindAndReplace(row, "{Ok}", At(res, i) == "OK" ? "\u2714" : "");
                FindAndReplace(row, "{NotOk}", At(res, i) == "NOT OK" ? "\u2714" : "");
                FindAndReplace(row, "{Information}", At(inf, i));
                anchor.InsertAfterSelf(row);
                anchor = row;
            }
            template.Remove();
        }

        // ---------- UPLOAD EDITED WORD -> PDF ----------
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

                string baseName = requestID + "-LuminaireEvaluation";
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
                objBLL.SaveLuminaireFiles(requestID, Folder + baseName + ".docx", Folder + baseName + ".pdf",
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