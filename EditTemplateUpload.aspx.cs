using DocumentFormat.OpenXml.Bibliography;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class EditTemplateUpload : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ToString());
        string constr = ConfigurationManager.ConnectionStrings["CM"].ConnectionString;
        DAL.CM _cm = new DAL.CM();

        protected void Page_Load(object sender, EventArgs e)
        {
            string licenseKey = "Ngo9BigBOggjGyl/VkV+XU9AclRDX3xKf0x/TGpQb19xflBPallYVBYiSV9jS3hTc0RnWX5cd3FcTmBdV091XA==";
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(licenseKey);

            if (Session["RoleId"] == null)
            {
                Response.Redirect("Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                string roleId = Session["RoleId"].ToString();
                string currentPageUrl = HttpContext.Current.Request.Url.AbsolutePath;
                string pageName = System.IO.Path.GetFileName(currentPageUrl);

                int departmentID = 0;
                int reportID = 0;
                if (Request.QueryString["rpt"] != null && Request.QueryString["dpt"] != null)
                {
                    lblReportId.Text = Encoding.UTF8.GetString(Convert.FromBase64String(Request.QueryString["rpt"]));
                    lblReportId.Visible = false;
                    lblDeparmentId.Text = Encoding.UTF8.GetString(Convert.FromBase64String(Request.QueryString["dpt"]));
                    lblDeparmentId.Visible = false;
                    txtReportName.Enabled = false;
                    reportID = Convert.ToInt32(lblReportId.Text);
                    departmentID = Convert.ToInt32(lblDeparmentId.Text);
                    LoadReportName(reportID, departmentID);

                }
            }
        }

        private void LoadReportName(int reportId, int departmentID)
        {
            string query = "SELECT * FROM ReportList WHERE ReportID = '" + reportId + "' AND DepartmentID = '" + departmentID + "'  AND IsActive = 1";
            using (SqlConnection conn = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            txtReportName.Text = dt.Rows[0]["ReportName"].ToString();
                            lnkTemplate.Text = dt.Rows[0]["Template"].ToString();
                            ViewState["TemplateFileName"] = dt.Rows[0]["Template"].ToString();
                        }
                        else
                        {
                            txtReportName.Text = "";
                            lnkTemplate.Text = "";
                            ViewState["TemplateFileName"] = null;
                            ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('No record found.');", true);
                        }

                    }
                    catch (Exception ex)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "showalert", $"alert('Error loading departments: {ex.Message.Replace("'", "\\'")}');", true);
                    }
                }
            }
        }

        protected void lnkTemplate_Click(object sender, EventArgs e)
        {
            try
            {
                string fileName = ViewState["TemplateFileName"] as string;

                if (string.IsNullOrWhiteSpace(fileName))
                    fileName = lnkTemplate.Text?.Trim();

                if (string.IsNullOrWhiteSpace(fileName))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert","alert('No template available.');", true);
                    return;
                }

                string filePath = Server.MapPath("~/InputFiles/" + fileName);

                if (!System.IO.File.Exists(filePath))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert",
                        "alert('File not found on server.');", true);
                    return;
                }

                Response.Clear();
                Response.ClearHeaders();
                Response.Buffer = true;
                Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                Response.AppendHeader("Content-Disposition", "attachment; filename=\"" + fileName + "\"");
                Response.TransmitFile(filePath);
                Response.Flush();
                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert",
                    $"alert('Download Error: {ex.Message.Replace("'", "\\'")}');", true);
            }
        }

        protected void btnFileUpload_Click(object sender, EventArgs e)
        {
            try
            {
                if (!FileUpload1.HasFile)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please choose a file to upload.');", true);
                    return;
                }

                string uploadedExt = Path.GetExtension(FileUpload1.FileName).ToLowerInvariant();
                if (uploadedExt != ".doc" && uploadedExt != ".docx")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please select a Word document (.doc or .docx).');", true);
                    return;
                }

                // 🔹 Validate ReportID
                if (string.IsNullOrWhiteSpace(lblReportId.Text))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Report ID is missing.');", true);
                    return;
                }

                string UID = "TestRecord-" + lblReportId.Text;
                string pathout = Server.MapPath("~/InputFiles/");

                if (!Directory.Exists(pathout))
                    Directory.CreateDirectory(pathout);

                string outputDocxPath = Path.Combine(pathout, UID + ".docx");

                // 🔹 Read uploaded bytes
                byte[] uploadedBytes;
                using (MemoryStream ms = new MemoryStream())
                {
                    FileUpload1.PostedFile.InputStream.CopyTo(ms);
                    uploadedBytes = ms.ToArray();
                }

                // 🔹 Convert .doc → .docx if needed
                byte[] docxBytes = uploadedExt == ".doc"
                    ? ConvertDocToDocxSyncfusion(uploadedBytes)
                    : uploadedBytes;

                // 🔹 Save file to disk
                File.WriteAllBytes(outputDocxPath, docxBytes);

                // 🔹 Only store the file NAME in the DB (recommended)
                string savedFileName = UID + ".docx";

                // 🔹 Update DB
                bool updated = UpdateReportTemplate(lblReportId.Text, savedFileName);

                if (updated)
                {
                    string fullUrl = Request.Url.AbsoluteUri;
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('File upload successfully.'); setTimeout(function() { window.location = '" + fullUrl + "'; }, 10);</script>");
                }
                else
                {
                    string fullUrl = Request.Url.AbsoluteUri;
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('File saved but database update failed.'); setTimeout(function() { window.location = '" + fullUrl + "'; }, 10);</script>");
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", $"alert('Upload Error: {ex.Message.Replace("'", "\\'")}');", true);
            }
        }

        private bool UpdateReportTemplate(string reportId, string templateFileName)
        {
            string query = @"UPDATE ReportList SET Template = @Template WHERE ReportID = @ReportID";
            using (SqlConnection connection = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@Template", templateFileName);
                cmd.Parameters.AddWithValue("@ReportID", reportId);

                connection.Open();
                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }
                
        /// <summary>Convert legacy .doc bytes to OOXML .docx bytes using Syncfusion DocIO.</summary>
        private byte[] ConvertDocToDocxSyncfusion(byte[] docBytes)
        {
            try
            {
                using (MemoryStream docStream = new MemoryStream(docBytes))
                using (WordDocument wordDocument = new WordDocument(docStream, FormatType.Doc))
                using (MemoryStream docxStream = new MemoryStream())
                {
                    wordDocument.Save(docxStream, FormatType.Docx);
                    return docxStream.ToArray();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Syncfusion .doc to .docx conversion error: {ex.Message}");
            }
        }

        protected void btnCancle_Click(object sender, EventArgs e)
        {
            Response.Redirect("TemplateUpload.aspx");
        }


    }
}