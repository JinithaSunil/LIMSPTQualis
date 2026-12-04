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
    public partial class LSPRO_PanelTeamEvaluation : System.Web.UI.Page
    {
        LSPro_ApplicationBLL objBLL = new LSPro_ApplicationBLL();

        private const string TemplateFile = "~/InputFiles/LSPRO_EvaPanelTeam.docx";
        private const string Folder = "~/LSPRORequest/PanelEvaluation/";

        private DataTable Items
        {
            get { return (DataTable)ViewState["Items"]; }
            set { ViewState["Items"] = value; }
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

            if (Session["UserID"] == null) { Response.Redirect("Login.aspx"); return; }

            if (!IsPostBack)
            {
                //hfRequestID.Value = ToInt(Request.QueryString["ID"]).ToString();
                hfRequestID.Value = ToInt(Request.QueryString["ApplicationId"]).ToString();
                Items = CreateTable();
                LoadData(ToInt(hfRequestID.Value));
            }
        }

        private DataTable CreateTable()
        {
            DataTable t = new DataTable("Items");
            t.Columns.Add("Description", typeof(string));
            t.Columns.Add("YesNo", typeof(string));
            t.Columns.Add("Info", typeof(string));
            return t;
        }

        private void BindGrid()
        {
            gvItems.DataSource = Items;
            gvItems.DataBind();
        }

        private string At(string[] a, int i) => i < a.Length ? a[i] : "";

        private void LoadData(int requestID)
        {
            DataTable dt = objBLL.GetPanelTeamEvaluation(requestID);
            if (dt.Rows.Count == 0) { BindGrid(); return; }
            DataRow r = dt.Rows[0];

            txtCompanyName.Text = GetSafeValue(r, "CompanyName");
            txtProductTypes.Text = GetSafeValue(r, "ProductTypes");
            txtStandardSpec.Text = GetSafeValue(r, "StandardSpec");
            txtNoLHU.Text = GetSafeValue(r, "NoLHU");
            txtTeam1.Text = GetSafeValue(r, "TeamName1");
            txtTeam2.Text = GetSafeValue(r, "TeamName2");
            txtTeam3.Text = GetSafeValue(r, "TeamName3");

            DateTime d;
            if (DateTime.TryParse(GetSafeValue(r, "SignDate"), out d))
                txtSignDate.Text = d.ToString("yyyy-MM-dd");

            DataTable t = CreateTable();
            if (GetSafeValue(r, "Evaluations") != "")
            {
                string[] desc = GetSafeValue(r, "Evaluations").Split('|');
                string[] yes = GetSafeValue(r, "YesValues").Split('|');
                string[] no = GetSafeValue(r, "NoValues").Split('|');
                string[] info = GetSafeValue(r, "Informations").Split('|');

                for (int i = 0; i < desc.Length; i++)
                {
                    string result = yes[i] == "Yes" ? "Yes" : "No";
                    t.Rows.Add(desc[i], result, At(info, i));
                }
            }
            Items = t;
            BindGrid();

            string pdfPath = GetSafeValue(r, "PdfPath");
            if (pdfPath != "" && File.Exists(Server.MapPath(pdfPath)))
            {
                hlPdf.NavigateUrl = pdfPath + "?v=" + DateTime.Now.Ticks;
                hlPdf.Visible = true;
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDesc.Text)) { ShowAlert("Description is required."); return; }

            Items.Rows.Add(txtDesc.Text.Trim(), rblYesNo.SelectedValue, txtInfo.Text.Trim());
            txtDesc.Text = "";
            txtInfo.Text = "";
            rblYesNo.SelectedIndex = 0;
            BindGrid();
        }

        protected void gvItems_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Items.Rows[e.RowIndex].Delete();
            Items.AcceptChanges();
            BindGrid();
        }

        private string JoinColumn(string col)
        {
            List<string> list = new List<string>();
            foreach (DataRow r in Items.Rows) list.Add(r[col].ToString().Replace("|", "/"));
            return string.Join("|", list.ToArray());
        }

        // Helper to extract just Yes or No for the database
        private string JoinYesNoColumn()
        {
            List<string> yesList = new List<string>();
            List<string> noList = new List<string>();
            foreach (DataRow r in Items.Rows)
            {
                string val = r["YesNo"].ToString();
                yesList.Add(val == "Yes" ? "Yes" : "");
                noList.Add(val == "No" ? "No" : "");
            }
            return string.Join("|", yesList.ToArray()) + "##" + string.Join("|", noList.ToArray());
        }

        private int SaveData()
        {
            int requestID = ToInt(hfRequestID.Value);
            if (requestID == 0) throw new Exception("Request ID missing.");

            if (txtDesc.Text.Trim() != "") Items.Rows.Add(txtDesc.Text.Trim(), rblYesNo.SelectedValue, txtInfo.Text.Trim());

            DateTime d;
            DateTime? sDate = DateTime.TryParse(txtSignDate.Text, out d) ? (DateTime?)d : null;

            string yn = JoinYesNoColumn();
            string[] splitYn = yn.Split(new string[] { "##" }, StringSplitOptions.None);
            string yesValues = splitYn[0];
            string noValues = splitYn.Length > 1 ? splitYn[1] : "";

            objBLL.SavePanelTeamEvaluation(requestID,
                txtCompanyName.Text.Trim(), txtProductTypes.Text.Trim(), txtStandardSpec.Text.Trim(), txtNoLHU.Text.Trim(),
                sDate, JoinColumn("Description"), yesValues, noValues, JoinColumn("Info"),
                txtTeam1.Text.Trim(), txtTeam2.Text.Trim(), txtTeam3.Text.Trim(),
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
                DataRow r = objBLL.GetPanelTeamEvaluation(requestID).Rows[0];

                byte[] templateBytes = File.ReadAllBytes(Server.MapPath(TemplateFile));
                using (MemoryStream ms = new MemoryStream())
                {
                    ms.Write(templateBytes, 0, templateBytes.Length);

                    using (WordprocessingDocument doc = WordprocessingDocument.Open(ms, true))
                    {
                        W.Body body = doc.MainDocumentPart.Document.Body;

                        FindAndReplace(body, "{CompanyName}", GetSafeValue(r, "CompanyName"));
                        FindAndReplace(body, "{ProductTypes}", GetSafeValue(r, "ProductTypes"));
                        FindAndReplace(body, "{StandardSpec}", GetSafeValue(r, "StandardSpec"));
                        FindAndReplace(body, "{NoLHU}", GetSafeValue(r, "NoLHU"));
                        FindAndReplace(body, "{TeamName1}", GetSafeValue(r, "TeamName1"));
                        FindAndReplace(body, "{TeamName2}", GetSafeValue(r, "TeamName2"));
                        FindAndReplace(body, "{TeamName3}", GetSafeValue(r, "TeamName3"));

                        DateTime sd;
                        FindAndReplace(body, "{SignDate}", DateTime.TryParse(GetSafeValue(r, "SignDate"), out sd)
                            ? sd.ToString("dd/MM/yyyy") : "");

                        FillDynamicRows(body, r);

                        doc.MainDocumentPart.Document.Save();
                    }

                    Response.Clear();
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + requestID + "-PanelTeamEvaluation.docx");
                    Response.BinaryWrite(ms.ToArray());
                    Response.Flush();
                    Response.End();
                }
            }
            catch (System.Threading.ThreadAbortException) { }
            catch (Exception ex) { ShowAlert(ex.Message); }
        }

        private void FillDynamicRows(OpenXmlElement root, DataRow r)
        {
            W.TableRow template = root.Descendants<W.TableRow>().FirstOrDefault(x => x.InnerText.Contains("{Description}"));
            if (template == null) return;

            if (GetSafeValue(r, "Evaluations") == "") { template.Remove(); return; }

            string[] desc = GetSafeValue(r, "Evaluations").Split('|');
            string[] yes = GetSafeValue(r, "YesValues").Split('|');
            string[] no = GetSafeValue(r, "NoValues").Split('|');
            string[] info = GetSafeValue(r, "Informations").Split('|');

            OpenXmlElement anchor = template;
            for (int i = 0; i < desc.Length; i++)
            {
                W.TableRow row = (W.TableRow)template.CloneNode(true);
                FindAndReplace(row, "{No}", (i + 1).ToString());
                FindAndReplace(row, "{Description}", desc[i]);
                FindAndReplace(row, "{Yes}", At(yes, i));
                FindAndReplace(row, "{NoVal}", At(no, i));
                FindAndReplace(row, "{Information}", At(info, i));

                anchor.InsertAfterSelf(row);
                anchor = row;
            }
            template.Remove();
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

                string baseName = requestID + "-PanelEvaluation";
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

                objBLL.SavePanelTeamEvaluationFiles(requestID, Folder + baseName + ".docx", Folder + baseName + ".pdf", ToInt(Convert.ToString(Session["UserID"])));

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