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
using LIMS.DAL;
using LIMS.Models;

using W = DocumentFormat.OpenXml.Wordprocessing;
namespace LIMS
{
    public partial class LSPRO_ApplicationRequestForm : System.Web.UI.Page
    {
        LSPro_ApplicationBLL objBLL = new LSPro_ApplicationBLL();
        DAL.CM _cm = new DAL.CM();

        protected void Page_Load(object sender, EventArgs e)
        {
            // 1. License & ScriptManager Setup
            string licenseKey = "Ngo9BigBOggjGyl/VkV+XU9AclRDX3xKf0x/TGpQb19xflBPallYVBYiSV9jS3hTc0RnWX5cd3FcTmBdV091XA==";
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(licenseKey);

            ScriptManager sm = ScriptManager.GetCurrent(Page);
            if (sm != null)
            {
                sm.RegisterPostBackControl(btnDownloadWord);
                sm.RegisterPostBackControl(btnUploadRequest);
            }

            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            // 2. Only run this on the FIRST load (not on PostBacks like clicking Save)
            if (!IsPostBack)
            {
                if (Request.QueryString["ID"] != null)
                {
                    // 3. Capture and Save InquiryID
                    string InquiryID = Request.QueryString["ID"].ToString();
                    hdInquiryId.Value = InquiryID;
                    lblInquiryID.Text = InquiryID;

                    // Save to session like the first code snippet
                    Session["InquiryID"] = InquiryID;
                    Session["OrganizationID"] = 1; // If you need this

                    // 4. Fetch Customer Data from the Main Inquiry
                    DataTable dt = _cm.BindInquiryCustomer(Convert.ToInt32(InquiryID));
                    if (dt.Rows.Count > 0)
                    {
                        txtAppCompany.Text = dt.Rows[0]["CustomerName"].ToString();

                        // Build Address
                        List<string> addressParts = new List<string>();
                        foreach (string part in new string[] {
                    dt.Rows[0]["AddressLine1"].ToString(),
                    dt.Rows[0]["AddressLine2"].ToString(),
                    dt.Rows[0]["State"].ToString()
                })
                        {
                            if (part.Trim() != "") addressParts.Add(part.Trim());
                        }
                        txtAppAddress.Text = string.Join(", ", addressParts.ToArray());

                        Session["CustomerId"] = dt.Rows[0]["CustomerId"].ToString();
                        hdCustomerMasterID.Value = dt.Rows[0]["CustomerMasterId"].ToString();
                    }

                    // 5. Load existing Application Request data (if it was saved before)
                    LoadRequest(ToInt(InquiryID));
                }
                else
                {
                    // If no ID in the URL, go back to login or dashboard
                    Response.Redirect("Login.aspx");
                }
            }
        }
        private void LoadRequest(int requestID)
        {
            DataTable dt = objBLL.GetApplicationRequest(requestID);
            if (dt.Rows.Count == 0) return;
            DataRow r = dt.Rows[0];
            string pdfPath = GetSafeValue(r, "PdfPath");
            if (pdfPath != "" && File.Exists(Server.MapPath(pdfPath)))
            {
                hlRequestPdf.NavigateUrl = pdfPath + "?v=" + DateTime.Now.Ticks;
                hlRequestPdf.Visible = true;
            }

            hfRequestID.Value = requestID.ToString();


            txtAppCompany.Text = GetSafeValue(r, "AppCompanyName");
            txtAppAddress.Text = GetSafeValue(r, "AppAddress");
            txtAppPIC.Text = GetSafeValue(r, "AppPIC");
            txtAppPosition.Text = GetSafeValue(r, "AppPosition");
            txtAppTelephone.Text = GetSafeValue(r, "AppTelephone");
            txtAppFax.Text = GetSafeValue(r, "AppFax");

            txtProdCompany.Text = GetSafeValue(r, "ProdCompanyName");
            txtProdAddress.Text = GetSafeValue(r, "ProdAddress");
            txtProdPIC.Text = GetSafeValue(r, "ProdPIC");
            txtProdTelephone.Text = GetSafeValue(r, "ProdTelephone");
            txtProdEmail.Text = GetSafeValue(r, "ProdEmail");
            txtFactCompany.Text = GetSafeValue(r, "FactCompanyName");
            txtFactAddress.Text = GetSafeValue(r, "FactAddress");
            txtFactPIC.Text = GetSafeValue(r, "FactPIC");
            txtFactTelephone.Text = GetSafeValue(r, "FactTelephone");
            txtFactEmail.Text = GetSafeValue(r, "FactEmail");

            txtProductName.Text = GetSafeValue(r, "ProductName");
            txtProductType.Text = GetSafeValue(r, "ProductType");
            txtBrand.Text = GetSafeValue(r, "Brand");
            txtSNINumber.Text = GetSafeValue(r, "SNINumber");
            txtSize.Text = GetSafeValue(r, "Size");

            chkAgree.Checked = GetSafeValue(r, "AgreedTerms") == "True";
            txtSignPlace.Text = GetSafeValue(r, "SignPlace");
            DateTime d;
            if (DateTime.TryParse(GetSafeValue(r, "SignDate"), out d))
                txtSignDate.Text = d.ToString("yyyy-MM-dd");
            txtSignName.Text = GetSafeValue(r, "SignName");


        }


        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                if (!chkAgree.Checked)
                {
                    ShowAlert("Please accept the terms and conditions.");
                    return;
                }
                DateTime d;
                DateTime? signDate = DateTime.TryParse(txtSignDate.Text, out d) ? (DateTime?)d : null;

                int requestID = objBLL.SaveApplicationRequest(
                    ToInt(hfRequestID.Value),
                    txtAppCompany.Text.Trim(),
                    txtAppAddress.Text.Trim(),
                    txtAppPIC.Text.Trim(),
                    txtAppPosition.Text.Trim(),
                    txtAppTelephone.Text.Trim(),
                    txtAppFax.Text.Trim(),
                    txtProdCompany.Text.Trim(),
                    txtProdAddress.Text.Trim(),
                    txtProdPIC.Text.Trim(),
                    txtProdTelephone.Text.Trim(),
                    txtProdEmail.Text.Trim(),
                    txtFactCompany.Text.Trim(),
                    txtFactAddress.Text.Trim(),
                    txtFactPIC.Text.Trim(),
                    txtFactTelephone.Text.Trim(),
                    txtFactEmail.Text.Trim(),
                    txtProductName.Text.Trim(),
                    txtProductType.Text.Trim(),
                    txtBrand.Text.Trim(),
                    txtSNINumber.Text.Trim(),
                    txtSize.Text.Trim(),
                    chkAgree.Checked,
                    txtSignPlace.Text.Trim(),
                    signDate,
                    txtSignName.Text.Trim(), 
                    ToInt(Convert.ToString(Session["UserID"])), ToInt(hdInquiryId.Value), ToInt(hdCustomerMasterID.Value), txtrequestNo.Text.Trim(), "40");

                hfRequestID.Value = requestID.ToString();

                string pdfPath = GenerateRequestPdf(requestID);

                // the form was posted into a new tab, so the PDF opens there
                Response.Clear();
                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", "inline; filename=" + requestID + "-ApplicationRequest.pdf");
                Response.WriteFile(pdfPath);
                Response.Flush();
                Response.SuppressContent = true;
                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                ShowAlert(ex.Message);
            }
        }
        // Replaces one placeholder everywhere in the document (works even when Word splits it across runs)
        // Builds the filled Word file from the SAVED data and returns its bytes
        private byte[] FillRequestWord(int requestID)
        {
            DataTable dt = objBLL.GetApplicationRequest(requestID);
            if (dt.Rows.Count == 0) throw new Exception("Request data not found.");
            DataRow r = dt.Rows[0];

            byte[] templateBytes = File.ReadAllBytes(Server.MapPath(TemplateFile));
            using (MemoryStream ms = new MemoryStream())
            {
                ms.Write(templateBytes, 0, templateBytes.Length);

                using (WordprocessingDocument doc = WordprocessingDocument.Open(ms, true))
                {
                    W.Body body = doc.MainDocumentPart.Document.Body;

                    // date in dd/MM/yyyy
                    DateTime sd;
                    FindAndReplace(body, "{SignDate}", DateTime.TryParse(GetSafeValue(r, "SignDate"), out sd)
                        ? sd.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture) : "");

                    // every other placeholder is {ColumnName} from the saved row
                    foreach (DataColumn col in r.Table.Columns)
                        FindAndReplace(body, "{" + col.ColumnName + "}", GetSafeValue(r, col.ColumnName));

                    doc.MainDocumentPart.Document.Save();
                }

                return ms.ToArray();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                if (!chkAgree.Checked)
                {
                    ShowAlert("Please accept the terms and conditions.");
                    return;
                }

                DateTime d;
                DateTime? signDate = DateTime.TryParse(txtSignDate.Text, out d) ? (DateTime?)d : null;

                int requestID = objBLL.SaveApplicationRequest(
                    ToInt(hfRequestID.Value),
                    txtAppCompany.Text.Trim(),
                    txtAppAddress.Text.Trim(),
                    txtAppPIC.Text.Trim(),
                    txtAppPosition.Text.Trim(),
                    txtAppTelephone.Text.Trim(),
                    txtAppFax.Text.Trim(),
                    txtProdCompany.Text.Trim(),
                    txtProdAddress.Text.Trim(),
                    txtProdPIC.Text.Trim(),
                    txtProdTelephone.Text.Trim(),
                    txtProdEmail.Text.Trim(),
                    txtFactCompany.Text.Trim(),
                    txtFactAddress.Text.Trim(),
                    txtFactPIC.Text.Trim(),
                    txtFactTelephone.Text.Trim(),
                    txtFactEmail.Text.Trim(),
                    txtProductName.Text.Trim(),
                    txtProductType.Text.Trim(),
                    txtBrand.Text.Trim(),
                    txtSNINumber.Text.Trim(),
                    txtSize.Text.Trim(),
                    chkAgree.Checked,
                    txtSignPlace.Text.Trim(),
                    signDate,
                    txtSignName.Text.Trim(),
                    ToInt(Convert.ToString(Session["UserID"])), ToInt(hdInquiryId.Value), ToInt(hdCustomerMasterID.Value), txtrequestNo.Text.Trim(), "40");

                hfRequestID.Value = requestID.ToString();

                txtrequestNo.Text = objBLL.GenerateApplicationNo(requestID.ToString());
                objBLL.UpdateRequestNumber(requestID, txtrequestNo.Text);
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
                int requestID = ToInt(hfRequestID.Value);
                if (requestID == 0)
                {
                    ShowAlert("Please save the request first.");
                    return;
                }

                byte[] bytes = FillRequestWord(requestID);

                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + requestID + "-ApplicationRequest.docx");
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

        protected void btnUploadRequest_Click(object sender, EventArgs e)
        {
            try
            {
                int requestID = ToInt(hfRequestID.Value);
                if (requestID == 0)
                {
                    ShowAlert("Please save the request first.");
                    return;
                }

                if (!fuRequestWord.HasFile)
                {
                    ShowAlert("Please choose a Word file.");
                    return;
                }

                if (Path.GetExtension(fuRequestWord.FileName).ToLower() != ".docx")
                {
                    ShowAlert("Only .docx files are allowed.");
                    return;
                }

                string folder = Server.MapPath(RequestFolder);
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

                string baseName = requestID + "-ApplicationRequest";
                string wordPath = Path.Combine(folder, baseName + ".docx");
                string pdfPath = Path.Combine(folder, baseName + ".pdf");

                // 1. save the uploaded Word file
                fuRequestWord.SaveAs(wordPath);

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
                objBLL.SaveRequestFiles(
                    requestID,
                    RequestFolder + baseName + ".docx",
                    RequestFolder + baseName + ".pdf",
                    ToInt(Convert.ToString(Session["UserID"])),"41");

                // 4. show the Open PDF button (opens the PDF in a new tab)
                hlRequestPdf.NavigateUrl = RequestFolder + baseName + ".pdf?v=" + DateTime.Now.Ticks;
                hlRequestPdf.Visible = true;

                ShowAlert("Uploaded and PDF created successfully.");
            }
            catch (Exception ex)
            {
                ShowAlert(ex.Message);
            }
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

        private const string TemplateFile = "~/InputFiles/LSPRO_ApplicationRequest_Template.docx";
        private const string RequestFolder = "~/CustomerRequest/";

        // Builds the Word file from the SAVED data, converts it to PDF and returns the PDF path on disk
        private string GenerateRequestPdf(int requestID)
        {
            DataTable dt = objBLL.GetApplicationRequest(requestID);
            if (dt.Rows.Count == 0) throw new Exception("Request data not found.");
            DataRow r = dt.Rows[0];

            string folder = Server.MapPath(RequestFolder);
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

            string baseName = requestID + "-ApplicationRequest";
            string wordPath = Path.Combine(folder, baseName + ".docx");
            string pdfPath = Path.Combine(folder, baseName + ".pdf");

            // 1. fill the Word template
            byte[] templateBytes = File.ReadAllBytes(Server.MapPath(TemplateFile));
            using (MemoryStream ms = new MemoryStream())
            {
                ms.Write(templateBytes, 0, templateBytes.Length);

                using (WordprocessingDocument doc = WordprocessingDocument.Open(ms, true))
                {
                    W.Body body = doc.MainDocumentPart.Document.Body;

                    // date in dd/MM/yyyy
                    DateTime sd;
                    FindAndReplace(body, "{SignDate}", DateTime.TryParse(GetSafeValue(r, "SignDate"), out sd)
                        ? sd.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture) : "");

                    // every other placeholder is {ColumnName} from the saved row
                    foreach (DataColumn col in r.Table.Columns)
                        FindAndReplace(body, "{" + col.ColumnName + "}", GetSafeValue(r, col.ColumnName));

                    doc.MainDocumentPart.Document.Save();
                }

                File.WriteAllBytes(wordPath, ms.ToArray());
            }

            // 2. Word to PDF (Syncfusion DocIO)
            using (FileStream wordStream = new FileStream(wordPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (Syncfusion.DocIO.DLS.WordDocument wordDoc =
                       new Syncfusion.DocIO.DLS.WordDocument(wordStream, Syncfusion.DocIO.FormatType.Docx))
            using (Syncfusion.DocIORenderer.DocIORenderer renderer = new Syncfusion.DocIORenderer.DocIORenderer())
            using (Syncfusion.Pdf.PdfDocument pdfDoc = renderer.ConvertToPDF(wordDoc))
            using (FileStream pdfStream = new FileStream(pdfPath, FileMode.Create, FileAccess.Write))
            {
                pdfDoc.Save(pdfStream);
            }
            return pdfPath;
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

        /**********************************************************************/
    }
}