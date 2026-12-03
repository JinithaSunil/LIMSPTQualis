using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using LIMS.BLL;
using LIMS.DAL;
using Org.BouncyCastle.Crypto.Agreement;
using A = DocumentFormat.OpenXml.Drawing;
using DW = DocumentFormat.OpenXml.Drawing.Wordprocessing;
using PIC = DocumentFormat.OpenXml.Drawing.Pictures;
using W = DocumentFormat.OpenXml.Wordprocessing;
namespace LIMS
{
    public partial class LSSM_ApplicationVerification : System.Web.UI.Page
    {
        DAL.CM _cm = new DAL.CM();
        LSSM_ApplicationBLL objBLL = new LSSM_ApplicationBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            ScriptManager sm = ScriptManager.GetCurrent(Page);
            if (sm != null)
            {
                sm.RegisterPostBackControl(btnDownloadWord);
                sm.RegisterPostBackControl(btnUploadVerification);
            }
            string licenseKey = "Ngo9BigBOggjGyl/VkV+XU9AclRDX3xKf0x/TGpQb19xflBPallYVBYiSV9jS3hTc0RnWX5cd3FcTmBdV091XA==";
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(licenseKey);

            if (!IsPostBack)
            {
                if (Request.QueryString["InquiryID"] == null || Request.QueryString["ApplicationID"] == null)
                {
                    Response.Redirect("Login.aspx");
                    return;
                }

                lblInquiryID.Text = Request.QueryString["InquiryID"];
                lblApplicationID.Text = Request.QueryString["ApplicationID"];

                Session["InquiryID"] = lblInquiryID.Text;
                Session["ApplicationID"] = lblApplicationID.Text;
                Session["OrganizationID"] = 1;
                hdInquiryId.Value = lblInquiryID.Text;

                DataTable dt = _cm.BindInquiryCustomer(Convert.ToInt32(lblInquiryID.Text));
                if (dt.Rows.Count > 0)
                {
                    txtCustomer.Text = dt.Rows[0]["CustomerName"].ToString();
                    Session["CustomerId"] = dt.Rows[0]["CustomerId"].ToString();
                    hdCustomerMasterID.Value = dt.Rows[0]["CustomerMasterId"].ToString();
                    BindContactPerson(Convert.ToInt32(lblInquiryID.Text));
                    LoadVerification(Convert.ToInt32(lblApplicationID.Text));   // also fills Application No

                    mvWizard.ActiveViewIndex = 0;
                }
            }
        }
        protected void ddlContactPerson_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlContactPerson.SelectedIndex > 0)
            {
                DataTable dt = _cm.BindCustomerContactPerson(ToInt(ddlContactPerson.SelectedValue));
                if (dt.Rows.Count > 0)
                {
                    txtTelephone.Text = dt.Rows[0]["Mobile"].ToString();
                    txtEmail.Text = dt.Rows[0]["Email"].ToString();
                }
            }
            else
            {
                txtTelephone.Text = "";
                txtEmail.Text = "";
            }
        }
        private void BindContactPerson(int InquiryId)
        {
            DataTable dt = _cm.BindContactPerson(InquiryId);
            if (dt.Rows.Count > 0)
            {
                ddlContactPerson.DataSource = dt;
                ddlContactPerson.DataTextField = "CustomerName";
                ddlContactPerson.DataValueField = "PersonId";
                ddlContactPerson.DataBind();
                ddlContactPerson.Items.Insert(0, new ListItem("Select Person"));
            }
         
          
        }
        private int ToInt(string s)
        {
            int v;
            return int.TryParse(s, out v) ? v : 0;
        }

        private int? ToIntN(string s)
        {
            int v;
            return int.TryParse(s, out v) ? (int?)v : null;
        }

        private decimal? ToDec(string s)
        {
            decimal v;
            return decimal.TryParse(s, out v) ? (decimal?)v : null;
        }

        private void ShowAlert(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                "alert('" + message.Replace("'", "") + "');", true);
        }

        private void SelectRadio(RadioButtonList rbl, string value)
        {
            rbl.ClearSelection();
            ListItem li = rbl.Items.FindByValue(value);
            if (li != null) li.Selected = true;
        }

        private void LoadVerification(int ApplicationID)
        {
           // int applicationID = objBLL.GetApplicationIdByEnquiry(ToInt(Request.QueryString["ID"]));
            if (ApplicationID == 0) return;
            DataTable dt = objBLL.GetApplicationVerification(ApplicationID);
            if (dt.Rows.Count == 0) return;
            DataRow r = dt.Rows[0];

            txtApplicationNo.Text = GetSafeValue(r, "ApplicationNo");
            txtTelephone.Text = GetSafeValue(r, "Telephone");
            txtEmail.Text = GetSafeValue(r, "Email");
            txtScope.Text = GetSafeValue(r, "Scope");
            txtAuditLocation.Text = GetSafeValue(r, "AuditLocation");
            txtEmployees.Text = GetSafeValue(r, "Employees");
            txtProcess.Text = GetSafeValue(r, "MainProcess");
            txtMandays.Text = GetSafeValue(r, "TotalMandays");
            txtStage1.Text = GetSafeValue(r, "Stage1");
            txtStage2.Text = GetSafeValue(r, "Stage2");
            txtAdditional.Text = GetSafeValue(r, "AdditionalDays");
            txtReason.Text = GetSafeValue(r, "Justification");
            txtDecisionRemarks.Text = GetSafeValue(r, "DecisionRemarks");

            ListItem li;
            ddlContactPerson.ClearSelection();
            li = ddlContactPerson.Items.FindByValue(GetSafeValue(r, "ContactPersonID"));
            if (li != null) li.Selected = true;

            //ddlNACE.ClearSelection();
            //li = ddlNACE.Items.FindByText(GetSafeValue(r, "NACECode"));
            //if (li != null) li.Selected = true;

            ddlLanguage.ClearSelection();
            li = ddlLanguage.Items.FindByValue(GetSafeValue(r, "AuditLanguage"));
            if (li != null) li.Selected = true;

            ddlLocation.ClearSelection();
            li = ddlLocation.Items.FindByValue(GetSafeValue(r, "WorkLocation"));
            if (li != null) li.Selected = true;

            SelectRadio(rblStatus, GetSafeValue(r, "CertificationStatus"));
            SelectRadio(rblType, GetSafeValue(r, "CertificationType"));
            SelectRadio(rblCompetence, GetSafeValue(r, "CompetenceAvailable"));
            SelectRadio(rblDecision, GetSafeValue(r, "Decision"));
            string[] shifts = GetSafeValue(r, "AuditShifts").Split(',');
            foreach (ListItem item in chkShifts.Items)
                item.Selected = shifts.Contains(item.Value);

            SelectRadio(rblComplexity, GetSafeValue(r, "ComplexityISO9001"));
            SelectRadio(rblRisk9001, GetSafeValue(r, "RiskISO9001"));
            SelectRadio(rblRisk45001, GetSafeValue(r, "RiskISO45001"));
            SelectRadio(rblConsultancy, GetSafeValue(r, "ConsultancyConflict"));
            SelectRadio(rblRelationship, GetSafeValue(r, "RelationshipConflict"));
            SelectRadio(rblNGO, GetSafeValue(r, "NGOBias"));
            txtConsultancyRemarks.Text = GetSafeValue(r, "ConsultancyRemarks");
            txtRelationshipRemarks.Text = GetSafeValue(r, "RelationshipRemarks");
            txtNGOPersonnel.Text = GetSafeValue(r, "NGOPersonnel");

            string[] standards = GetSafeValue(r, "CertificationStandard").Split(',');
            foreach (ListItem item in chkStandard.Items)
                item.Selected = standards.Contains(item.Value);
            string pdfPath = GetSafeValue(r, "VerificationPdfPath");
            if (pdfPath != "" && File.Exists(Server.MapPath(pdfPath)))

            {
                hlVerificationPdf.NavigateUrl = pdfPath + "?v=" + DateTime.Now.Ticks;
                hlVerificationPdf.Visible = true;
            }
            btnSubmitApplication.Visible = true;
            // fill from the contact when the application has no phone/email saved
            if (ddlContactPerson.SelectedIndex > 0 && (txtTelephone.Text.Trim() == "" || txtEmail.Text.Trim() == ""))
            {
                DataTable dc = _cm.BindCustomerContactPerson(ToInt(ddlContactPerson.SelectedValue));
                if (dc.Rows.Count > 0)
                {
                    if (txtTelephone.Text.Trim() == "") txtTelephone.Text = dc.Rows[0]["Mobile"].ToString();
                    if (txtEmail.Text.Trim() == "") txtEmail.Text = dc.Rows[0]["Email"].ToString();
                }
            }
        }
        private string GetSafeValue(DataRow row, string columnName)
        {
            if (row == null || !row.Table.Columns.Contains(columnName)) return "";
            if (row[columnName] == DBNull.Value) return "";
            return row[columnName].ToString();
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

        private bool SaveVerification(string status)
        {
            //int applicationID = objBLL.GetApplicationIdByEnquiry(ToInt(Request.QueryString["ID"]));
            int applicationID = Convert.ToInt32(lblApplicationID.Text);
            if (applicationID == 0)
            {
                ShowAlert("Application not found for this enquiry. Save the application first.");
                return false;
            }

            if (rblStatus.SelectedIndex < 0)
            {
                ShowAlert("Please select Certification Status.");
                return false;
            }
            if (rblType.SelectedIndex < 0)
            {
                ShowAlert("Please select Certification Type.");
                return false;
            }

            List<string> standards = new List<string>();
            foreach (ListItem li in chkStandard.Items)
                if (li.Selected) standards.Add(li.Value);

            if (standards.Count == 0)
            {
                ShowAlert("Please select at least one Certification Standard.");
                return false;
            }

            List<string> shifts = new List<string>();
            foreach (ListItem li in chkShifts.Items)
                if (li.Selected) shifts.Add(li.Value);

            objBLL.SaveApplicationVerification(
                applicationID,
                txtNACE.Text.Trim(),
                ddlLanguage.SelectedValue,
                rblStatus.SelectedValue,
                rblType.SelectedValue,
                string.Join(",", standards.ToArray()),
                txtScope.Text.Trim(),
                txtAuditLocation.Text.Trim(),
                ToIntN(txtEmployees.Text),
                ddlLocation.SelectedValue,
                txtProcess.Text.Trim(),
                ToDec(txtMandays.Text),
                ToDec(txtStage1.Text),
                ToDec(txtStage2.Text),
                ToDec(txtAdditional.Text),
                txtReason.Text.Trim(),
                rblCompetence.SelectedValue,
                rblDecision.SelectedValue,
                txtDecisionRemarks.Text.Trim(),
                status,
                Convert.ToInt32(Session["UserID"]),
                string.Join(",", shifts.ToArray()),
                rblComplexity.SelectedValue,
                rblRisk9001.SelectedValue,
                rblRisk45001.SelectedValue,
                rblConsultancy.SelectedValue,
                txtConsultancyRemarks.Text.Trim(),
                rblRelationship.SelectedValue,
                txtRelationshipRemarks.Text.Trim(),
                rblNGO.SelectedValue,
                txtNGOPersonnel.Text.Trim());

            return true;
        }

        protected void btnSaveVerification_Click(object sender, EventArgs e)
        {
            try
            {
                if (SaveVerification("Draft"))
                    ShowAlert("Verification saved successfully.");
            }
            catch (Exception ex)
            {
                ShowAlert(ex.Message);
            }
        }

        protected void btnSubmitVerification_Click(object sender, EventArgs e)
        {
            try
            {
                if (SaveVerification("Submitted"))
                    ShowAlert("Verification submitted for approval.");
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
                //int enquiryID = ToInt(Request.QueryString["ID"]);
                //if (enquiryID == 0)
                //{
                //    ShowAlert("Enquiry ID not found.");
                //    return;
                //}

                //int applicationID = objBLL.GetApplicationIdByEnquiry(enquiryID);
                int applicationID = Convert.ToInt32(lblApplicationID.Text);
                if (applicationID == 0)
                {
                    ShowAlert("Application not found for this enquiry.");
                    return;
                }

                DataTable dt = objBLL.GetApplicationVerification(applicationID);
                if (dt.Rows.Count == 0)
                {
                    ShowAlert("Verification data not found.");
                    return;
                }
                DataRow r = dt.Rows[0];

                string templatePath = Server.MapPath("~/InputFiles/LLSM_Verification.docx");
                byte[] fileBytes = File.ReadAllBytes(templatePath);

                using (MemoryStream ms = new MemoryStream())
                {
                    ms.Write(fileBytes, 0, fileBytes.Length);

                    using (WordprocessingDocument doc = WordprocessingDocument.Open(ms, true))
                    {
                        W.Body body = doc.MainDocumentPart.Document.Body;

                        // values typed on the page
                        FindAndReplace(body, "{CompanyName}", txtCustomer.Text);
                        FindAndReplace(body, "{ContactPerson}",
                            ddlContactPerson.SelectedIndex > 0 ? ddlContactPerson.SelectedItem.Text : "");
                        FindAndReplace(body, "{Telephone}",
    txtTelephone.Text.Trim() != "" ? txtTelephone.Text.Trim() : GetSafeValue(r, "Telephone"));
                        FindAndReplace(body, "{Email}",
                            txtEmail.Text.Trim() != "" ? txtEmail.Text.Trim() : GetSafeValue(r, "Email"));

                        // companion = logged-in user, mentoring date = today
                        string loginName = Session["UserName"] != null ? Session["UserName"].ToString() : "";
                        FindAndReplace(body, "{CompanionName}", loginName);
                        FindAndReplace(body, "{MentoringDate}",
                            DateTime.Today.ToString("MMMM dd, yyyy", System.Globalization.CultureInfo.InvariantCulture));

                        // review date = the day the decision was saved
                        string reviewDate = "";
                        if (r.Table.Columns.Contains("ReviewedOn") && r["ReviewedOn"] != DBNull.Value)
                            reviewDate = Convert.ToDateTime(r["ReviewedOn"])
                                .ToString("MMMM dd, yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        FindAndReplace(body, "{ReviewDate}", reviewDate);

                        // 1. text values from the database: {ColumnName} is replaced by its value
                        foreach (DataColumn col in r.Table.Columns)
                        {
                            if (col.ColumnName.StartsWith("Chk_")) continue;
                            FindAndReplace(body, "{" + col.ColumnName + "}", GetSafeValue(r, col.ColumnName));
                        }

                        // 2. signature only when Approved
                        string signatureFile = "";
                        if (GetSafeValue(r, "Decision") == "Approved" && GetSafeValue(r, "ReviewedBy") != "")
                        {
                            string png = Server.MapPath("~/Signatures/" + GetSafeValue(r, "ReviewedBy") + ".png");
                            string jpg = Server.MapPath("~/Signatures/" + GetSafeValue(r, "ReviewedBy") + ".jpg");
                            if (File.Exists(png)) signatureFile = png;
                            else if (File.Exists(jpg)) signatureFile = jpg;
                        }

                        if (signatureFile != "")
                            ReplacePlaceholderWithImage(doc, "{ReviewerSignature}", signatureFile);
                        else
                            FindAndReplace(body, "{ReviewerSignature}", "");

                        // 3. checkboxes: {Chk_...} becomes a ticked or empty box (done last, so the symbol run is not merged away)
                        foreach (DataColumn col in r.Table.Columns)
                        {
                            if (!col.ColumnName.StartsWith("Chk_")) continue;
                            bool isChecked = GetSafeValue(r, col.ColumnName) == "1";
                            ReplaceCheckBox(body, "{" + col.ColumnName + "}", isChecked);
                            SetCheckBox(body, col.ColumnName, isChecked);
                        }

                        doc.MainDocumentPart.Document.Save();
                    }

                    Response.Clear();
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                    Response.AddHeader("Content-Disposition",
                        "attachment; filename=" + applicationID + "-Verification.docx");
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
        private void ReplaceCheckBox(OpenXmlElement root, string placeholder, bool isChecked)
        {
            const string symbolFont = "Segoe UI Symbol";
            string symbol = isChecked ? "\u2612" : "\u2610";

            foreach (W.Paragraph p in root.Descendants<W.Paragraph>().ToList())
            {
                while (true)
                {
                    List<W.Text> texts = p.Descendants<W.Text>().ToList();
                    string full = string.Concat(texts.Select(t => t.Text ?? ""));
                    int start = full.IndexOf(placeholder, StringComparison.Ordinal);
                    if (start < 0) break;
                    int end = start + placeholder.Length;   // exclusive

                    // first and last text nodes covered by the placeholder
                    W.Text first = null, last = null;
                    int firstOffset = 0, lastOffset = 0, pos = 0;
                    int firstIndex = -1, lastIndex = -1;
                    for (int i = 0; i < texts.Count; i++)
                    {
                        int len = (texts[i].Text ?? "").Length;
                        if (first == null && start < pos + len)
                        {
                            first = texts[i]; firstOffset = start - pos; firstIndex = i;
                        }
                        if (first != null && end <= pos + len)
                        {
                            last = texts[i]; lastOffset = end - pos; lastIndex = i;
                            break;
                        }
                        pos += len;
                    }
                    if (first == null || last == null) break;

                    W.Run firstRun = first.Parent as W.Run;
                    W.Run lastRun = last.Parent as W.Run;
                    if (firstRun == null || lastRun == null) break;

                    string before = (first.Text ?? "").Substring(0, firstOffset);
                    string after = (last.Text ?? "").Substring(lastOffset);

                    // run that keeps the text after the placeholder (and anything after it in the same run)
                    W.Run afterRun = new W.Run();
                    if (lastRun.RunProperties != null)
                        afterRun.Append((W.RunProperties)lastRun.RunProperties.CloneNode(true));
                    afterRun.Append(new W.Text(after) { Space = SpaceProcessingModeValues.Preserve });
                    foreach (OpenXmlElement sibling in last.ElementsAfter().ToList())
                    {
                        sibling.Remove();
                        afterRun.Append(sibling);
                    }

                    // run that holds the symbol, with its own font
                    W.RunProperties symbolProps = firstRun.RunProperties != null
                        ? (W.RunProperties)firstRun.RunProperties.CloneNode(true)
                        : new W.RunProperties();
                    symbolProps.RemoveAllChildren<W.RunStyle>();
                    symbolProps.RemoveAllChildren<W.RunFonts>();
                    symbolProps.PrependChild(new W.RunFonts
                    {
                        Ascii = symbolFont,
                        HighAnsi = symbolFont,
                        EastAsia = symbolFont,
                        ComplexScript = symbolFont
                    });
                    W.Run symbolRun = new W.Run(symbolProps, new W.Text(symbol));

                    // text before the placeholder stays; everything the placeholder covered is emptied
                    first.Text = before;
                    first.Space = SpaceProcessingModeValues.Preserve;
                    for (int i = firstIndex + 1; i <= lastIndex; i++)
                        texts[i].Text = "";

                    lastRun.InsertAfterSelf(symbolRun);
                    symbolRun.InsertAfterSelf(afterRun);
                }
            }
        }
        private const string VerificationFolder = "~/CustomerRequest/";

        protected void btnUploadVerification_Click(object sender, EventArgs e)
        {
            try
            {
                //int applicationID = objBLL.GetApplicationIdByEnquiry(ToInt(Request.QueryString["ID"]));
                int applicationID = Convert.ToInt32(lblApplicationID.Text);
                if (applicationID == 0)
                {
                    ShowAlert("Application not found for this enquiry.");
                    return;
                }

                if (!fuVerificationWord.HasFile)
                {
                    ShowAlert("Please choose a Word file.");
                    return;
                }

                if (Path.GetExtension(fuVerificationWord.FileName).ToLower() != ".docx")
                {
                    ShowAlert("Only .docx files are allowed.");
                    return;
                }

                string folder = Server.MapPath(VerificationFolder);
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

                string baseName = applicationID + "-Verification";
                string wordPath = Path.Combine(folder, baseName + ".docx");
                string pdfPath = Path.Combine(folder, baseName + ".pdf");

                // 1. save the uploaded Word file
                fuVerificationWord.SaveAs(wordPath);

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
                objBLL.SaveVerificationFiles(
                    applicationID,
                    VerificationFolder + baseName + ".docx",
                    VerificationFolder + baseName + ".pdf",
                    Convert.ToInt32(Session["UserID"]));

                // 4. show the Open PDF button (opens the PDF in a new tab)
                hlVerificationPdf.NavigateUrl = VerificationFolder + baseName + ".pdf?v=" + DateTime.Now.Ticks;
                hlVerificationPdf.Visible = true;
                btnSubmitApplication.Visible = true;

                ShowAlert("Verification uploaded and PDF created successfully.");
            }
            catch (Exception ex)
            {
                ShowAlert(ex.Message);
            }
        }
        // Replaces the paragraph that holds only this placeholder with the picture
        private void ReplacePlaceholderWithImage(WordprocessingDocument doc, string placeholder, string imagePath)
        {
            // makes the placeholder one piece of text first (Word may split it across runs)
            FindAndReplace(doc.MainDocumentPart.Document.Body, placeholder, placeholder);

            W.Text t = doc.MainDocumentPart.Document.Body.Descendants<W.Text>()
                .FirstOrDefault(x => x.Text != null && x.Text.Contains(placeholder));
            if (t == null) return;

            W.Run run = t.Parent as W.Run;
            if (run == null) return;

            double heightPx = 60, widthPx;
            using (System.Drawing.Image img = System.Drawing.Image.FromFile(imagePath))
                widthPx = img.Width * heightPx / img.Height;
            long cx = (long)(widthPx * 9525);
            long cy = (long)(heightPx * 9525);

            string ext = Path.GetExtension(imagePath).ToLower();
            PartTypeInfo type = (ext == ".jpg" || ext == ".jpeg") ? ImagePartType.Jpeg : ImagePartType.Png;
            MainDocumentPart main = doc.MainDocumentPart;
            ImagePart imagePart = main.AddImagePart(type);
            using (FileStream fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                imagePart.FeedData(fs);
            string relId = main.GetIdOfPart(imagePart);

            W.Drawing drawing = new W.Drawing(
                new DW.Inline(
                    new DW.Extent { Cx = cx, Cy = cy },
                    new DW.EffectExtent { LeftEdge = 0L, TopEdge = 0L, RightEdge = 0L, BottomEdge = 0L },
                    new DW.DocProperties { Id = (uint)new Random().Next(1000, 99999), Name = "Signature" },
                    new DW.NonVisualGraphicFrameDrawingProperties(new A.GraphicFrameLocks { NoChangeAspect = true }),
                    new A.Graphic(
                        new A.GraphicData(
                            new PIC.Picture(
                                new PIC.NonVisualPictureProperties(
                                    new PIC.NonVisualDrawingProperties { Id = 0U, Name = "signature" },
                                    new PIC.NonVisualPictureDrawingProperties()),
                                new PIC.BlipFill(
                                    new A.Blip { Embed = relId },
                                    new A.Stretch(new A.FillRectangle())),
                                new PIC.ShapeProperties(
                                    new A.Transform2D(
                                        new A.Offset { X = 0L, Y = 0L },
                                        new A.Extents { Cx = cx, Cy = cy }),
                                    new A.PresetGeometry(new A.AdjustValueList()) { Preset = A.ShapeTypeValues.Rectangle })))
                        { Uri = "http://schemas.openxmlformats.org/drawingml/2006/picture" }))
                { DistanceFromTop = 0U, DistanceFromBottom = 0U, DistanceFromLeft = 0U, DistanceFromRight = 0U });

            run.RemoveAllChildren<W.Text>();
            run.Append(drawing);
        }
     
        // Saves the generated Word file as a backup (new file each download, timestamped)
    
        private void SetCheckBox(OpenXmlElement root, string name, bool isChecked)
        {
            foreach (W.FormFieldData ffd in root.Descendants<W.FormFieldData>().ToList())
            {
                W.FormFieldName n = ffd.GetFirstChild<W.FormFieldName>();
                if (n == null || n.Val == null || n.Val.Value != name) continue;

                W.CheckBox cb = ffd.GetFirstChild<W.CheckBox>();
                if (cb == null) continue;

                cb.RemoveAllChildren<W.Checked>();
                if (isChecked) cb.Append(new W.Checked());
            }
        }
        private static W.Text NewText(string s)
        {
            return new W.Text(s) { Space = SpaceProcessingModeValues.Preserve };
        }

        private static W.Run MakeRun(W.Run source, OpenXmlElement content, bool symbolFont)
        {
            W.Run r = new W.Run();
            W.RunProperties rp = source.RunProperties != null
                ? (W.RunProperties)source.RunProperties.CloneNode(true)
                : new W.RunProperties();

            if (symbolFont)
            {
                rp.RemoveAllChildren<W.RunFonts>();
                W.RunFonts fonts = new W.RunFonts
                {
                    Ascii = "Segoe UI Symbol",
                    HighAnsi = "Segoe UI Symbol",
                    EastAsia = "Segoe UI Symbol",
                    ComplexScript = "Segoe UI Symbol"
                };
                if (rp.RunStyle != null) rp.InsertAfter(fonts, rp.RunStyle);
                else rp.InsertAt(fonts, 0);
            }

            if (rp.HasChildren) r.Append(rp);
            r.Append(content);
            return r;
        }

        private void FormatCheckSymbols(OpenXmlElement root)
        {
            const string emptyBox = "\u2610";
            const string crossBox = "\u2612";

            foreach (W.RunStyle rs in root.Descendants<W.RunStyle>().ToList())
                if (rs.Val != null && rs.Val.Value == "HTMLCode") rs.Remove();

            foreach (W.Run run in root.Descendants<W.Run>().ToList())
            {
                bool hasBox = run.Elements<W.Text>().Any(t => t.Text != null &&
                    (t.Text.Contains(emptyBox) || t.Text.Contains(crossBox)));
                if (!hasBox) continue;

                List<OpenXmlElement> newRuns = new List<OpenXmlElement>();

                foreach (OpenXmlElement child in run.ChildElements.ToList())
                {
                    if (child is W.RunProperties) continue;

                    W.Text tx = child as W.Text;
                    if (tx == null || tx.Text == null ||
                        !(tx.Text.Contains(emptyBox) || tx.Text.Contains(crossBox)))
                    {
                        newRuns.Add(MakeRun(run, child.CloneNode(true), false));
                        continue;
                    }

                    System.Text.StringBuilder sb = new System.Text.StringBuilder();
                    foreach (char ch in tx.Text)
                    {
                        if (ch == '\u2610' || ch == '\u2612')
                        {
                            if (sb.Length > 0)
                            {
                                newRuns.Add(MakeRun(run, NewText(sb.ToString()), false));
                                sb.Clear();
                            }
                            newRuns.Add(MakeRun(run, NewText(ch.ToString()), true));
                        }
                        else
                        {
                            sb.Append(ch);
                        }
                    }
                    if (sb.Length > 0)
                        newRuns.Add(MakeRun(run, NewText(sb.ToString()), false));
                }

                OpenXmlElement anchor = run;
                foreach (OpenXmlElement nr in newRuns)
                {
                    anchor.InsertAfterSelf(nr);
                    anchor = nr;
                }
                run.Remove();
            }
        }
        protected void btnSubmitApplication_Click(object sender, EventArgs e)
        {
            try
            {
                // int applicationID = objBLL.GetApplicationIdByEnquiry(ToInt(Request.QueryString["ID"]));
                int applicationID = Convert.ToInt32(lblApplicationID.Text);
                if (applicationID == 0)
                {
                    ShowAlert("Application not found for this enquiry.");
                    return;
                }

                objBLL.UpdateApplicationStatus(applicationID, 17);
                ShowAlert("Application submitted successfully.");
                //btnSubmitApplication.Visible = false;
                ScriptManager.RegisterStartupScript(this, GetType(), "submitDone",
         "alert('Application submitted successfully.'); window.location.href = 'ApplicationList.aspx';", true);
              
            }
            catch (Exception ex)
            {
                ShowAlert(ex.Message);
            }
        }
    }
}