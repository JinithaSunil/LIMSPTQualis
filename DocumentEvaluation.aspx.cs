using System;
using System.Collections.Generic;
using System.Data;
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
    public partial class DocumentEvaluation : System.Web.UI.Page
    {
        LSPro_ApplicationBLL objBLL = new LSPro_ApplicationBLL();

        private const string TemplateFile = "~/InputFiles/DocumentEvaluationTemplate.docx";
        private const string EvalFolder = "~/LSPRODocEval/";
        private const string BackupFolder = "~/LSPRO_Documents_backup/";

        private DataTable Docs
        {
            get { return (DataTable)ViewState["Docs"]; }
            set { ViewState["Docs"] = value; }
        }

        private List<int> ToDelete
        {
            get
            {
                if (ViewState["ToDelete"] == null) ViewState["ToDelete"] = new List<int>();
                return (List<int>)ViewState["ToDelete"];
            }
        }

        private int EditDocID
        {
            get { return ViewState["EditDocID"] == null ? 0 : (int)ViewState["EditDocID"]; }
            set { ViewState["EditDocID"] = value; }
        }

        private DataTable Products
        {
            get { return (DataTable)ViewState["Products"]; }
            set { ViewState["Products"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            ScriptManager sm = ScriptManager.GetCurrent(Page);
            if (sm != null)
            {
                sm.RegisterPostBackControl(btnAdd);
                sm.RegisterPostBackControl(btnDownloadWord);
                sm.RegisterPostBackControl(btnUploadEval);
            }
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Ngo9BigBOggjGyl/VkV+XU9AclRDX3xKf0x/TGpQb19xflBPallYVBYiSV9jS3hTc0RnWX5cd3FcTmBdV091XA==");

            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                //if (Request.QueryString["ID"] != null)
                //  hfRequestID.Value = ToInt(Request.QueryString["ID"]).ToString();
                if (Request.QueryString["ApplicationId"] != null)
                    hfRequestID.Value = ToInt(Request.QueryString["ApplicationId"]).ToString();


                ddlDocument.DataSource = objBLL.GetDocuments();
                ddlDocument.DataTextField = "DocumentName";
                ddlDocument.DataValueField = "DocumentID";
                ddlDocument.DataBind();
                ddlDocument.Items.Insert(0, new ListItem("-- Select Document --", ""));

                Products = CreateProductTable();
                LoadForm(ToInt(hfRequestID.Value));
                LoadDocs(ToInt(hfRequestID.Value));
            }
        }

        // ---------- LOAD ----------
        private void LoadForm(int requestID)
        {
            DataTable dt = objBLL.GetDocInfo(requestID);
            if (dt.Rows.Count == 0) return;
            DataRow r = dt.Rows[0];

            txtManufacturer.Text = GetSafeValue(r, "ManufacturerName");
            txtRepresentative.Text = GetSafeValue(r, "RepresentativeName");
            txtSNIStandards.Text = GetSafeValue(r, "SNIStandards");
            txtCertScheme.Text = GetSafeValue(r, "CertScheme");
            txtBrandRep.Text = GetSafeValue(r, "BrandRepName");
            txtCompanyRep.Text = GetSafeValue(r, "CompanyRepName");

            LoadProducts(r);

            string pdfPath = GetSafeValue(r, "PdfPath");
            if (pdfPath != "" && File.Exists(Server.MapPath(pdfPath)))
            {
                hlEvalPdf.NavigateUrl = pdfPath + "?v=" + DateTime.Now.Ticks;
                hlEvalPdf.Visible = true;
            }
        }

        private void LoadDocs(int requestID)
        {
            DataTable t = new DataTable("Docs");
            t.Columns.Add("RequestDocumentID", typeof(int));
            t.Columns.Add("DocumentID", typeof(int));
            t.Columns.Add("DocumentName", typeof(string));
            t.Columns.Add("DocumentFile", typeof(string));
            t.Columns.Add("FileSize", typeof(long));
            t.Columns.Add("IsNew", typeof(bool));

            DataTable db = objBLL.GetRequestDocuments(requestID);
            foreach (DataRow r in db.Rows)
                t.Rows.Add(Convert.ToInt32(r["RequestDocumentID"]), Convert.ToInt32(r["DocumentID"]), GetSafeValue(r, "DocumentName"),
                           GetSafeValue(r, "DocumentFile"), Convert.ToInt64(r["FileSize"]), false);

            Docs = t;
            ToDelete.Clear();
            ResetEditMode();
            BindGrid();
        }

        private void BindGrid()
        {
            gvDocuments.DataSource = Docs;
            gvDocuments.DataBind();
        }

        // ---------- PRODUCTS (grid, saved as A|B|C in one column each) ----------
        private DataTable CreateProductTable()
        {
            DataTable t = new DataTable("Products");
            t.Columns.Add("ProductName", typeof(string));
            t.Columns.Add("BrandName", typeof(string));
            t.Columns.Add("OwnerName", typeof(string));
            t.Columns.Add("OwnerStatus", typeof(string));
            return t;
        }

        private void BindProducts()
        {
            gvProducts.DataSource = Products;
            gvProducts.DataBind();
        }

        private string At(string[] a, int i)
        {
            return i < a.Length ? a[i] : "";
        }

        // reads the saved "A|B|C" columns back into the grid
        private void LoadProducts(DataRow r)
        {
            DataTable t = CreateProductTable();

            if (GetSafeValue(r, "Products") != "")
            {
                string[] p = GetSafeValue(r, "Products").Split('|');
                string[] b = GetSafeValue(r, "Brands").Split('|');
                string[] o = GetSafeValue(r, "BrandOwners").Split('|');
                string[] s = GetSafeValue(r, "BrandOwnerStatuses").Split('|');

                for (int i = 0; i < p.Length; i++)
                    t.Rows.Add(p[i], At(b, i), At(o, i), At(s, i));
            }

            Products = t;
            BindProducts();
        }

        // joins one grid column with |  (a | typed by the user becomes /)
        private string JoinColumn(string col)
        {
            List<string> list = new List<string>();
            foreach (DataRow r in Products.Rows)
                list.Add(r[col].ToString().Replace("|", "/"));
            return string.Join("|", list.ToArray());
        }

        private void AddProductRow()
        {
            Products.Rows.Add(txtProduct.Text.Trim(), txtBrand.Text.Trim(), txtOwner.Text.Trim(), txtStatus.Text.Trim());
            txtProduct.Text = "";
            txtBrand.Text = "";
            txtOwner.Text = "";
            txtStatus.Text = "";
            BindProducts();
        }

        protected void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (txtProduct.Text.Trim() == "")
            {
                ShowAlert("Please enter the product name.");
                return;
            }
            AddProductRow();
        }

        protected void gvProducts_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Products.Rows[e.RowIndex].Delete();
            Products.AcceptChanges();
            BindProducts();
        }

        // ---------- ADD / UPDATE (grid only, DB save happens on Save) ----------
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlDocument.SelectedValue == "") { ShowAlert("Please select a document."); return; }
                if (!fuDocument.HasFile) { ShowAlert("Please choose a file to upload."); return; }

                int docId = ToInt(ddlDocument.SelectedValue);
                int editId = EditDocID;

                // the same document may only appear once (the row being edited is ignored)
                if (Docs.Select("DocumentID = " + docId + " AND DocumentID <> " + editId).Length > 0)
                {
                    ShowAlert("This document is already added.");
                    return;
                }

                string newRel = EvalFolder + ToInt(hfRequestID.Value) + "_" + docId + "_" + Path.GetFileName(fuDocument.FileName);
                fuDocument.SaveAs(Server.MapPath(newRel));

                // edit mode: the old row is replaced by the new one
                if (editId > 0)
                {
                    foreach (DataRow old in Docs.Select("DocumentID = " + editId))
                        RemoveRow(old, newRel);
                }

                Docs.Rows.Add(0, docId, ddlDocument.SelectedItem.Text, newRel,
                              (long)fuDocument.PostedFile.ContentLength, true);

                ResetEditMode();
                BindGrid();
            }
            catch (Exception ex)
            {
                ShowAlert(ex.Message);
            }
        }

        // ---------- REMOVE / EDIT (grid links) ----------
        protected void gvDocuments_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int docId = ToInt(Convert.ToString(e.CommandArgument));

                if (e.CommandName == "RemoveDoc")
                {
                    foreach (DataRow r in Docs.Select("DocumentID = " + docId))
                        RemoveRow(r, "");

                    if (EditDocID == docId) ResetEditMode();
                    BindGrid();
                }
                else if (e.CommandName == "EditDoc")
                {
                    // put the row into the dropdown: user can keep it or pick another document, then upload again
                    EditDocID = docId;
                    ddlDocument.SelectedValue = docId.ToString();
                    btnAdd.Text = "Update";
                    btnCancelEdit.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ShowAlert(ex.Message);
            }
        }

        protected void btnCancelEdit_Click(object sender, EventArgs e)
        {
            ResetEditMode();
        }

        private void ResetEditMode()
        {
            EditDocID = 0;
            btnAdd.Text = "Add";
            btnCancelEdit.Visible = false;
            if (ddlDocument.Items.Count > 0) ddlDocument.SelectedIndex = 0;
        }

        // removes a row from the grid; new rows lose their uploaded file, saved rows are deleted on Save
        private void RemoveRow(DataRow r, string keepPath)
        {
            if (Convert.ToBoolean(r["IsNew"]))
            {
                string rel = r["DocumentFile"].ToString();
                if (rel != keepPath)
                {
                    string path = Server.MapPath(rel);
                    if (File.Exists(path)) File.Delete(path);
                }
            }
            else
            {
                int rdId = Convert.ToInt32(r["RequestDocumentID"]);
                if (rdId > 0 && !ToDelete.Contains(rdId)) ToDelete.Add(rdId);
            }
            Docs.Rows.Remove(r);
        }

        // ---------- SAVE ----------
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int requestID = ToInt(hfRequestID.Value);
                if (requestID == 0)
                {
                    ShowAlert("Request ID is missing.");
                    return;
                }
                int userID = ToInt(Convert.ToString(Session["UserID"]));

                // a product typed in the boxes but not added with + is added now
                if (txtProduct.Text.Trim() != "") AddProductRow();

                objBLL.SaveDocInfo(requestID,
                    txtManufacturer.Text.Trim(), txtRepresentative.Text.Trim(),
                    txtSNIStandards.Text.Trim(), txtCertScheme.Text.Trim(),
                    JoinColumn("ProductName"), JoinColumn("BrandName"), JoinColumn("OwnerName"), JoinColumn("OwnerStatus"),
                    txtBrandRep.Text.Trim(), txtCompanyRep.Text.Trim(), userID);
                objBLL.UpdateRequestStatus(requestID, "51");

                foreach (DataRow r in Docs.Rows)
                {
                    if (!Convert.ToBoolean(r["IsNew"])) continue;

                    objBLL.SaveRequestDocument(requestID, Convert.ToInt32(r["DocumentID"]),
                        r["DocumentName"].ToString(), r["DocumentFile"].ToString(),
                        Convert.ToInt64(r["FileSize"]), userID);
                }

                LoadDocs(requestID);   // reload so every row has its database id
                ShowAlert("Saved successfully. You can now download the Word file.");
            }
            catch (Exception ex)
            {
                ShowAlert(ex.Message);
            }
        }

        // ---------- DOWNLOAD WORD (from SAVED data) ----------
        protected void btnDownloadWord_Click(object sender, EventArgs e)
        {
            try
            {
                int requestID = ToInt(hfRequestID.Value);
                if (requestID == 0)
                {
                    ShowAlert("Please save first.");
                    return;
                }

                byte[] bytes = FillEvaluationWord(requestID);

                // keep a backup copy of every downloaded Word file (file only, not stored in the database)
                string backupDir = Server.MapPath(BackupFolder);
                if (!Directory.Exists(backupDir)) Directory.CreateDirectory(backupDir);
                File.WriteAllBytes(Path.Combine(backupDir, requestID + "-DocumentEvaluation_" +
                    DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".docx"), bytes);

                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + requestID + "-DocumentEvaluation.docx");
                Response.BinaryWrite(bytes);
                Response.Flush();
                Response.End();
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

        // ---------- UPLOAD EDITED WORD -> PDF ----------
        protected void btnUploadEval_Click(object sender, EventArgs e)
        {
            try
            {
                int requestID = ToInt(hfRequestID.Value);
                if (requestID == 0)
                {
                    ShowAlert("Please save first.");
                    return;
                }

                if (!fuEvalWord.HasFile)
                {
                    ShowAlert("Please choose a Word file.");
                    return;
                }

                if (Path.GetExtension(fuEvalWord.FileName).ToLower() != ".docx")
                {
                    ShowAlert("Only .docx files are allowed.");
                    return;
                }

                string folder = Server.MapPath(EvalFolder);

                string baseName = requestID + "-DocumentEvaluation";
                string wordPath = Path.Combine(folder, baseName + ".docx");
                string pdfPath = Path.Combine(folder, baseName + ".pdf");

                // 1. save the uploaded Word file
                fuEvalWord.SaveAs(wordPath);

                // 2. convert Word to PDF (Syncfusion DocIO), then add the attached documents after it
                byte[] formPdf;
                using (FileStream wordStream = new FileStream(wordPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (Syncfusion.DocIO.DLS.WordDocument wordDoc =
                           new Syncfusion.DocIO.DLS.WordDocument(wordStream, Syncfusion.DocIO.FormatType.Docx))
                using (Syncfusion.DocIORenderer.DocIORenderer renderer = new Syncfusion.DocIORenderer.DocIORenderer())
                using (Syncfusion.Pdf.PdfDocument pdfDoc = renderer.ConvertToPDF(wordDoc))
                {
                    formPdf = PdfToBytes(pdfDoc);
                }

                // every part is a loaded PDF: first the form, then each attachment
                List<Syncfusion.Pdf.Parsing.PdfLoadedDocument> parts = new List<Syncfusion.Pdf.Parsing.PdfLoadedDocument>();
                try
                {
                    parts.Add(new Syncfusion.Pdf.Parsing.PdfLoadedDocument(formPdf));
                    AppendAttachments(parts, requestID);

                    using (Syncfusion.Pdf.PdfDocument finalDoc = new Syncfusion.Pdf.PdfDocument())
                    using (FileStream pdfStream = new FileStream(pdfPath, FileMode.Create, FileAccess.Write))
                    {
                        Syncfusion.Pdf.PdfDocumentBase.Merge(finalDoc, parts.ToArray());
                        finalDoc.Save(pdfStream);
                    }
                }
                finally
                {
                    foreach (Syncfusion.Pdf.Parsing.PdfLoadedDocument d in parts) d.Dispose();
                }

                // 3. store both paths in the database
                objBLL.SaveDocFiles(
                    requestID,
                    EvalFolder + baseName + ".docx",
                    EvalFolder + baseName + ".pdf",
                    ToInt(Convert.ToString(Session["UserID"])));
                objBLL.UpdateRequestStatus(requestID, "52");
                // 4. show the Open PDF link
                hlEvalPdf.NavigateUrl = EvalFolder + baseName + ".pdf?v=" + DateTime.Now.Ticks;
                hlEvalPdf.Visible = true;

                ShowAlert("Uploaded and PDF created successfully.");
            }
            catch (Exception ex)
            {
                ShowAlert(ex.Message);
            }
        }

        // ---------- ATTACHMENTS -> PDF ----------
        // Adds the saved attached documents as loaded PDFs: .pdf as they are, images one page each,
        // .doc/.docx converted. Other file types are skipped.
        private void AppendAttachments(List<Syncfusion.Pdf.Parsing.PdfLoadedDocument> parts, int requestID)
        {
            DataTable docs = objBLL.GetRequestDocuments(requestID);

            foreach (DataRow d in docs.Rows)
            {
                string rel = GetSafeValue(d, "DocumentFile");
                if (rel == "") continue;

                string path = Server.MapPath(rel);
                if (!File.Exists(path)) continue;

                string ext = Path.GetExtension(path).ToLower();

                if (ext == ".pdf")
                {
                    parts.Add(new Syncfusion.Pdf.Parsing.PdfLoadedDocument(File.ReadAllBytes(path)));
                }
                else if (ext == ".jpg" || ext == ".jpeg" || ext == ".png")
                {
                    using (FileStream imgStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                    using (Syncfusion.Pdf.PdfDocument imgDoc = new Syncfusion.Pdf.PdfDocument())
                    {
                        Syncfusion.Pdf.Graphics.PdfBitmap img = new Syncfusion.Pdf.Graphics.PdfBitmap(imgStream);
                        Syncfusion.Pdf.PdfPage page = imgDoc.Pages.Add();
                        Syncfusion.Drawing.SizeF area = page.GetClientSize();

                        // fit the picture inside the page, keep its proportions
                        float scale = Math.Min(area.Width / img.Width, area.Height / img.Height);
                        if (scale > 1) scale = 1;
                        page.Graphics.DrawImage(img, 0, 0, img.Width * scale, img.Height * scale);

                        parts.Add(new Syncfusion.Pdf.Parsing.PdfLoadedDocument(PdfToBytes(imgDoc)));
                    }
                }
                else if (ext == ".docx" || ext == ".doc")
                {
                    using (FileStream wStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                    using (Syncfusion.DocIO.DLS.WordDocument w = new Syncfusion.DocIO.DLS.WordDocument(wStream,
                               ext == ".doc" ? Syncfusion.DocIO.FormatType.Doc : Syncfusion.DocIO.FormatType.Docx))
                    using (Syncfusion.DocIORenderer.DocIORenderer r = new Syncfusion.DocIORenderer.DocIORenderer())
                    using (Syncfusion.Pdf.PdfDocument converted = r.ConvertToPDF(w))
                    {
                        parts.Add(new Syncfusion.Pdf.Parsing.PdfLoadedDocument(PdfToBytes(converted)));
                    }
                }
            }
        }

        // saves a PdfDocument into memory so it can be loaded and merged
        private byte[] PdfToBytes(Syncfusion.Pdf.PdfDocument pdf)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                pdf.Save(ms);
                return ms.ToArray();
            }
        }

        // ---------- BUILD WORD ----------
        // Fills the template from the SAVED data and ticks OK for every saved document
        private byte[] FillEvaluationWord(int requestID)
        {
            DataTable dt = objBLL.GetDocInfo(requestID);
            if (dt.Rows.Count == 0) throw new Exception("Saved data not found.");
            DataRow r = dt.Rows[0];

            DataTable docs = objBLL.GetRequestDocuments(requestID);

            byte[] templateBytes = File.ReadAllBytes(Server.MapPath(TemplateFile));
            using (MemoryStream ms = new MemoryStream())
            {
                ms.Write(templateBytes, 0, templateBytes.Length);

                using (WordprocessingDocument doc = WordprocessingDocument.Open(ms, true))
                {
                    W.Body body = doc.MainDocumentPart.Document.Body;

                    // every placeholder is {ColumnName} from the saved row
                    foreach (DataColumn col in r.Table.Columns)
                        FindAndReplace(body, "{" + col.ColumnName + "}", GetSafeValue(r, col.ColumnName));

                    // one row per product
                    FillProductRows(body, r);

                    TickSubmitted(body, docs);

                    doc.MainDocumentPart.Document.Save();
                }
                return ms.ToArray();
            }
        }

        // repeats the {ProductName} row once for every saved product
        private void FillProductRows(OpenXmlElement root, DataRow r)
        {
            W.TableRow template = root.Descendants<W.TableRow>()
                .FirstOrDefault(x => x.InnerText.Contains("{ProductName}"));
            if (template == null) return;

            string[] p = GetSafeValue(r, "Products").Split('|');
            string[] b = GetSafeValue(r, "Brands").Split('|');
            string[] o = GetSafeValue(r, "BrandOwners").Split('|');
            string[] s = GetSafeValue(r, "BrandOwnerStatuses").Split('|');

            OpenXmlElement anchor = template;
            for (int i = 0; i < p.Length; i++)
            {
                W.TableRow row = (W.TableRow)template.CloneNode(true);
                FindAndReplace(row, "{ProductName}", p[i]);
                FindAndReplace(row, "{BrandName}", At(b, i));
                FindAndReplace(row, "{BrandOwner}", At(o, i));
                FindAndReplace(row, "{BrandOwnerStatus}", At(s, i));
                anchor.InsertAfterSelf(row);
                anchor = row;
            }
            template.Remove();
        }

        // puts a check mark in the OK column of every row whose Document Name was submitted
        private void TickSubmitted(W.Body body, DataTable docs)
        {
            List<string> names = new List<string>();
            foreach (DataRow d in docs.Rows) names.Add(Norm(GetSafeValue(d, "DocumentName")));

            foreach (W.TableRow row in body.Descendants<W.TableRow>())
            {
                List<W.TableCell> cells = row.Elements<W.TableCell>().ToList();

                for (int i = 0; i < cells.Count - 1; i++)
                {
                    if (!IsSubmitted(Norm(cells[i].InnerText), names)) continue;

                    // columns: Name | [Certification Scheme] | OK | NOT OK | Information
                    int ok = i + 1;
                    if (ok + 1 < cells.Count && Regex.IsMatch(Norm(cells[ok].InnerText), @"^[0-9n,\s]+$"))
                        ok = i + 2;   // skip the scheme column

                    SetCheck(cells[ok]);
                    break;
                }
            }
        }

        private void SetCheck(W.TableCell cell)
        {
            W.Paragraph p = cell.Elements<W.Paragraph>().FirstOrDefault();
            if (p == null)
            {
                p = new W.Paragraph();
                cell.Append(p);
            }
            p.RemoveAllChildren<W.Run>();

            if (p.ParagraphProperties == null) p.PrependChild(new W.ParagraphProperties());
            p.ParagraphProperties.Justification = new W.Justification { Val = W.JustificationValues.Center };

            p.Append(new W.Run(
                new W.RunProperties(
                    new W.RunFonts { Ascii = "Segoe UI Symbol", HighAnsi = "Segoe UI Symbol" },
                    new W.FontSize { Val = "20" }),
                new W.Text("✔")));
        }

        private bool IsSubmitted(string cellText, List<string> names)
        {
            if (cellText.Length < 8) return false;
            foreach (string n in names)
                if (n == cellText || n.StartsWith(cellText) || cellText.StartsWith(n)) return true;
            return false;
        }

        // trim, collapse spaces, lower-case
        private string Norm(string s)
        {
            if (s == null) return "";
            return Regex.Replace(s, @"\s+", " ").Trim().ToLower();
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

                string replaced = full.Replace(find, value);

                // result goes in the first text node (keeps its formatting), the rest are cleared
                string[] lines = replaced.Replace("\r\n", "\n").Split('\n');
                texts[0].Text = lines[0];
                texts[0].Space = SpaceProcessingModeValues.Preserve;

                W.Run firstRun = texts[0].Parent as W.Run;
                OpenXmlElement last = texts[0];
                for (int i = 1; i < lines.Length; i++)
                {
                    W.Break br = new W.Break();
                    W.Text t = new W.Text(lines[i]) { Space = SpaceProcessingModeValues.Preserve };
                    firstRun.InsertAfter(br, last);
                    firstRun.InsertAfter(t, br);
                    last = t;
                }

                for (int i = 1; i < texts.Count; i++)
                    texts[i].Text = "";
            }
        }

        // ---------- HELPERS ----------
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