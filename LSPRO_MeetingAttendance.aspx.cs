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
    public partial class LSPRO_MeetingAttendance : System.Web.UI.Page
    {
        LSPro_ApplicationBLL objBLL = new LSPro_ApplicationBLL();

        private const string TemplateFile = "~/InputFiles/LSPRO_Meeting attendance list.docx";
        private const string Folder = "~/LSPRORequest/Attendance/";

        private DataTable Attendees
        {
            get { return (DataTable)ViewState["Attendees"]; }
            set { ViewState["Attendees"] = value; }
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
                //    hfRequestID.Value = ToInt(Request.QueryString["ID"]).ToString();
                hfRequestID.Value = ToInt(Request.QueryString["ApplicationId"]).ToString();

                Attendees = CreateTable();
                LoadData(ToInt(hfRequestID.Value));
            }
        }

        private DataTable CreateTable()
        {
            DataTable t = new DataTable("Attendees");
            t.Columns.Add("Name", typeof(string));
            t.Columns.Add("Info", typeof(string));
            return t;
        }

        private void BindGrid()
        {
            gvAttendees.DataSource = Attendees;
            gvAttendees.DataBind();
        }

        private string At(string[] a, int i) => i < a.Length ? a[i] : "";

        private void LoadData(int requestID)
        {
            DataTable dt = objBLL.GetMeetingAttendance(requestID);
            if (dt.Rows.Count == 0) { BindGrid(); return; }
            DataRow r = dt.Rows[0];

            txtTopic.Text = GetSafeValue(r, "Topic");
            txtPlace.Text = GetSafeValue(r, "Place");
            txtMeetingTime.Text = GetSafeValue(r, "MeetingTime");
            DateTime d;
            if (DateTime.TryParse(GetSafeValue(r, "MeetingDate"), out d))
                txtMeetingDate.Text = d.ToString("yyyy-MM-dd");

            DataTable t = CreateTable();
            if (GetSafeValue(r, "Names") != "")
            {
                string[] n = GetSafeValue(r, "Names").Split('|');
                string[] inf = GetSafeValue(r, "Informations").Split('|');
                for (int i = 0; i < n.Length; i++) t.Rows.Add(n[i], At(inf, i));
            }
            Attendees = t;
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
            if (txtName.Text.Trim() == "") { ShowAlert("Enter name."); return; }
            Attendees.Rows.Add(txtName.Text.Trim(), txtInfo.Text.Trim());
            txtName.Text = ""; txtInfo.Text = "";
            BindGrid();
        }

        protected void gvAttendees_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Attendees.Rows[e.RowIndex].Delete();
            Attendees.AcceptChanges();
            BindGrid();
        }

        private string JoinColumn(string col)
        {
            List<string> list = new List<string>();
            foreach (DataRow r in Attendees.Rows) list.Add(r[col].ToString().Replace("|", "/"));
            return string.Join("|", list.ToArray());
        }

        private int SaveData()
        {
            int requestID = ToInt(hfRequestID.Value);
            if (requestID == 0) throw new Exception("Request ID missing.");

            if (txtName.Text.Trim() != "") Attendees.Rows.Add(txtName.Text.Trim(), txtInfo.Text.Trim()); // Save if left in textbox

            DateTime d;
            DateTime? mDate = DateTime.TryParse(txtMeetingDate.Text, out d) ? (DateTime?)d : null;

            objBLL.SaveMeetingAttendance(requestID, txtTopic.Text.Trim(), mDate, txtMeetingTime.Text.Trim(), txtPlace.Text.Trim(), JoinColumn("Name"), JoinColumn("Info"), ToInt(Convert.ToString(Session["UserID"])));
            return requestID;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try { SaveData(); ShowAlert("Saved."); } catch (Exception ex) { ShowAlert(ex.Message); }
        }

        protected void btnDownloadWord_Click(object sender, EventArgs e)
        {
            try
            {
                int requestID = SaveData();
                DataRow r = objBLL.GetMeetingAttendance(requestID).Rows[0];

                byte[] templateBytes = File.ReadAllBytes(Server.MapPath(TemplateFile));
                using (MemoryStream ms = new MemoryStream())
                {
                    ms.Write(templateBytes, 0, templateBytes.Length);

                    using (WordprocessingDocument doc = WordprocessingDocument.Open(ms, true))
                    {
                        W.Body body = doc.MainDocumentPart.Document.Body;

                        DateTime sd;
                        FindAndReplace(body, "{Date}", DateTime.TryParse(GetSafeValue(r, "MeetingDate"), out sd)
                            ? sd.ToString("dd/MM/yyyy") : "");

                        FindAndReplace(body, "{Topic}", GetSafeValue(r, "Topic"));
                        FindAndReplace(body, "{Time}", GetSafeValue(r, "MeetingTime"));
                        FindAndReplace(body, "{Place}", GetSafeValue(r, "Place"));

                        FillAttendeeRows(body, r);

                        doc.MainDocumentPart.Document.Save();
                    }

                    Response.Clear();
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + requestID + "-MeetingAttendance.docx");
                    Response.BinaryWrite(ms.ToArray());
                    Response.Flush();
                    Response.End();
                }
            }
            catch (System.Threading.ThreadAbortException) { }
            catch (Exception ex) { ShowAlert(ex.Message); }
        }

        private void FillAttendeeRows(OpenXmlElement root, DataRow r)
        {
            W.TableRow template = root.Descendants<W.TableRow>().FirstOrDefault(x => x.InnerText.Contains("{Name}"));
            if (template == null) return;

            if (GetSafeValue(r, "Names") == "") { template.Remove(); return; }

            string[] names = GetSafeValue(r, "Names").Split('|');
            string[] infos = GetSafeValue(r, "Informations").Split('|');

            OpenXmlElement anchor = template;
            for (int i = 0; i < names.Length; i++)
            {
                W.TableRow row = (W.TableRow)template.CloneNode(true);
                FindAndReplace(row, "{No}", (i + 1).ToString());
                FindAndReplace(row, "{Name}", names[i]);
                FindAndReplace(row, "{Information}", At(infos, i));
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

                string baseName = requestID + "-Attendance";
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

                objBLL.SaveMeetingAttendanceFiles(requestID, Folder + baseName + ".docx", Folder + baseName + ".pdf", ToInt(Convert.ToString(Session["UserID"])));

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