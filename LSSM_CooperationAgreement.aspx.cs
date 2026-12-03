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
using W = DocumentFormat.OpenXml.Wordprocessing;

namespace LIMS
{
    public partial class LSSM_CooperationAgreement : System.Web.UI.Page
    {
        DAL.CM _cm = new DAL.CM();
        LSSM_ApplicationBLL objBLL = new LSSM_ApplicationBLL();

        private const string TemplateFile = "~/InputFiles/LSSM_CooperationAgreement_Template.docx";
        private const string AgreementFolder = "~/CooperationAgreement/";
        /**/
        protected void Page_Load(object sender, EventArgs e)
        {
            ScriptManager sm = ScriptManager.GetCurrent(Page);
            if (sm != null) sm.RegisterPostBackControl(btnSubmit);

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

                // company name from the enquiry
                DataTable dt = _cm.BindInquiryCustomer(ToInt(lblInquiryID.Text));
                if (dt.Rows.Count > 0)
                    txtCompany.Text = dt.Rows[0]["CustomerName"].ToString();

                BindDepartments();
                BindStandards();
                LoadAgreement(ToInt(lblApplicationID.Text));
            }
        }

        private void BindStandards()
        {
            DataTable dt = objBLL.GetApplicationStandards();
            chkStandards.DataSource = dt;
            chkStandards.DataTextField = "CertificationStandard";
            chkStandards.DataValueField = "ID";
            chkStandards.DataBind();

            foreach (ListItem li in chkStandards.Items)
                li.Selected = true;
        }

        private void LoadAgreement(int applicationID)
        {
            DataTable dt = objBLL.GetCooperationAgreement(applicationID);

            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                txtSecondPartyName.Text = GetSafeValue(r, "SecondPartyName");
                txtPosition.Text = GetSafeValue(r, "SecondPartyPosition");
                if (GetSafeValue(r, "CompanyName") != "") txtCompany.Text = GetSafeValue(r, "CompanyName");

                ListItem ld = ddlDepartment.Items.FindByValue(GetSafeValue(r, "DepartmentID"));
                if (ld != null)
                {
                    ddlDepartment.ClearSelection();
                    ld.Selected = true;
                }

                // saved selection wins over the default all-ticked
                string savedStandards = GetSafeValue(r, "SelectedStandards");
                if (savedStandards != "")
                {
                    string[] saved = savedStandards.Split(',');
                    foreach (ListItem item in chkStandards.Items)
                        item.Selected = saved.Contains(item.Value);
                }

                string pdfPath = GetSafeValue(r, "PdfPath");
                if (pdfPath != "" && File.Exists(Server.MapPath(pdfPath)))
                {
                    hlPdf.NavigateUrl = pdfPath + "?v=" + DateTime.Now.Ticks;
                    hlPdf.Visible = true;
                }
                DateTime ad;
                if (DateTime.TryParse(GetSafeValue(r, "AgreementDate"), out ad))
                    txtAgreementDate.Text = ad.ToString("yyyy-MM-dd");
                txtOffice.Text = GetSafeValue(r, "Office");
                txtFactory.Text = GetSafeValue(r, "Factory");
            }
        }

        protected void cvStandards_ServerValidate(object source, ServerValidateEventArgs args)
        {
            args.IsValid = chkStandards.Items.Cast<ListItem>().Any(i => i.Selected);
        }

        private bool SaveAgreement()
        {
            int applicationID = ToInt(lblApplicationID.Text);
            if (applicationID == 0)
            {
                ShowAlert("Application ID not found.");
                return false;
            }

            List<string> ids = new List<string>();
            foreach (ListItem li in chkStandards.Items)
                if (li.Selected) ids.Add(li.Value);

            DateTime d;
            DateTime? agreementDate = DateTime.TryParse(txtAgreementDate.Text, out d) ? (DateTime?)d : null;

            objBLL.SaveCooperationAgreement(
                applicationID,
                txtSecondPartyName.Text.Trim(),
                txtPosition.Text.Trim(),
                txtCompany.Text.Trim(),
                string.Join(",", ids.ToArray()),
                ToInt(ddlDepartment.SelectedValue),
                agreementDate,
                txtOffice.Text.Trim(),
                txtFactory.Text.Trim(),
                ToInt(Convert.ToString(Session["UserID"])));

            return true;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                if (SaveAgreement())
                    ShowAlert("Agreement saved successfully.");
            }
            catch (Exception ex)
            {
                ShowAlert(ex.Message);
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                if (!SaveAgreement()) return;

                string pdfPath = GenerateAgreement(ToInt(lblApplicationID.Text));

                objBLL.UpdateApplicationStatus_Forapplication(ToInt(lblApplicationID.Text), 18);
                // the form was posted into a new tab, so the PDF opens there
                Response.Clear();
                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition",
                    "inline; filename=" + lblApplicationID.Text + "-CooperationAgreement.pdf");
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

        // Builds the Word file from the SAVED data, converts it to PDF and returns the PDF path on disk
        private string GenerateAgreement(int applicationID)
        {
            DataTable dt = objBLL.GetCooperationAgreement(applicationID);
            if (dt.Rows.Count == 0) throw new Exception("Agreement data not found.");
            DataRow r = dt.Rows[0];

            List<string> names = new List<string>();
            foreach (ListItem li in chkStandards.Items)
                if (li.Selected) names.Add(li.Text.Trim());

            List<string> sniNames = names.Select(x => "SNI " + x).ToList();

            DateTime gd;
            string agreementDate = DateTime.TryParse(GetSafeValue(r, "AgreementDate"), out gd)
                ? gd.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture) : "";

            string folder = Server.MapPath(AgreementFolder);
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

            string baseName = applicationID + "-CooperationAgreement";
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

                    FindAndReplace(body, "{SecondPartyName}", GetSafeValue(r, "SecondPartyName"));
                    FindAndReplace(body, "{SecondPartyPositionCompany}",
                        (GetSafeValue(r, "SecondPartyPosition") + " " + GetSafeValue(r, "CompanyName")).Trim());
                    FindAndReplace(body, "{Department}", GetSafeValue(r, "DepartmentName"));
                    FindAndReplace(body, "{AgreementDate}", agreementDate);
                    FindAndReplace(body, "{office}", GetSafeValue(r, "Office"));
                    FindAndReplace(body, "{factory}", GetSafeValue(r, "Factory"));

                    // longer placeholders first, so {StdSNIOr} is not touched by {Std}
                    FindAndReplace(body, "{StdSNIOr}", string.Join(" and/or ", sniNames.ToArray()));
                    FindAndReplace(body, "{StdSNI}", string.Join(" / ", sniNames.ToArray()));
                    FindAndReplace(body, "{StdOr}", string.Join(" and/or ", names.ToArray()));
                    FindAndReplace(body, "{Std}", string.Join(" / ", names.ToArray()));
                    string applicationNo = GetSafeValue(r, "ApplicationNo");
                    if (applicationNo == "") applicationNo = applicationID.ToString();
                    FindAndReplace(body, "{ApplicationNO}", applicationNo);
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

            // 3. save both paths in the database
            objBLL.SaveCooperationAgreementFiles(
                applicationID,
                AgreementFolder + baseName + ".docx",
                AgreementFolder + baseName + ".pdf",
                ToInt(Convert.ToString(Session["UserID"])));

            return pdfPath;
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
        private string BuildDisciplines(bool quality, bool safety, bool environment, string style, bool adjective)
        {
            List<string> items = new List<string>();
            if (quality) items.Add("Quality");
            if (safety) items.Add("Occupational Safety and Health");
            if (environment) items.Add(adjective ? "Environmental" : "Environment");

            if (items.Count == 0) return "";
            if (style == "slash") return string.Join("/", items.ToArray());
            if (style == "or") return string.Join(" and/or ", items.ToArray());

            if (items.Count == 1) return items[0];
            if (items.Count == 2) return items[0] + " and " + items[1];
            return string.Join(", ", items.Take(items.Count - 1).ToArray()) + ", and " + items[items.Count - 1];
        }

        private string BuildStandards(bool quality, bool safety, bool environment, bool sni, bool or)
        {
            List<string> items = new List<string>();
            if (quality) items.Add("ISO 9001:2015");
            if (safety) items.Add("ISO 45001:2018");
            if (environment) items.Add("ISO 14001:2015");

            if (sni) items = items.Select(x => "SNI " + x).ToList();
            return string.Join(or ? " and/or " : " / ", items.ToArray());
        }

        // Replaces a placeholder. Normally it sits inside one run, so the formatting stays as it is.
        private void ReplaceText(OpenXmlElement root, string find, string value)
        {
            if (value == null) value = "";

            // 1. placeholder inside one text node
            foreach (W.Text t in root.Descendants<W.Text>().ToList())
            {
                if (t.Text != null && t.Text.Contains(find))
                {
                    t.Text = t.Text.Replace(find, value);
                    t.Space = SpaceProcessingModeValues.Preserve;
                }
            }

            // 2. placeholder split over several runs (Word can do this when the template is edited)
            foreach (W.Paragraph p in root.Descendants<W.Paragraph>().ToList())
            {
                List<W.Text> texts = p.Descendants<W.Text>().ToList();
                if (texts.Count == 0) continue;

                string full = string.Concat(texts.Select(x => x.Text ?? ""));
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
        private void BindDepartments()
        {
            // Assuming you added a method in DAL to get departments
            DataTable dtDept = _cm.GetDepartments(Convert.ToInt32(Session["OrganizationID"]));

            ddlDepartment.DataSource = dtDept;
            ddlDepartment.DataTextField = "DepartmentName";
            ddlDepartment.DataValueField = "DepartmentID";
            ddlDepartment.DataBind();

            ddlDepartment.Items.Insert(0, new ListItem("-- Select Department --", ""));
        }

    }
}