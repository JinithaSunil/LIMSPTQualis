using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using LIMS.BLL;

namespace LIMS
{
    public partial class LSSM_GenerateAttendance : System.Web.UI.Page
    {
        private const string TemplatePath = "~/AttendanceRegister.html";
        private const string LogoPath = "~/images/qualis-logo.png";
        private const string OutputFolder = "~/Audit/AttendanceRegisters/Stage";
        private const int MinRows = 14;

        protected void Page_Load(object sender, EventArgs e)
        {
            int planID;
            if (!int.TryParse(Request.QueryString["PlanID"], out planID))
            {
                Output("Plan ID is missing.", true);
                return;
            }

            // BLL -> DAL -> sp_LSSM_Attendance_Load
            DataSet ds = new LSSM_AttendanceBLL().Load(planID);
            if (ds.Tables.Count < 4 || ds.Tables[0].Rows.Count == 0)
            {
                Output("Audit plan not found.", true);
                return;
            }
            if (ds.Tables[2].Rows.Count == 0)
            {
                Output("Please save the attendance register first.", true);
                return;
            }

            DataRow p = ds.Tables[0].Rows[0];
            DataRow h = ds.Tables[2].Rows[0];
            int stage = Convert.ToInt32(p["AuditStage"]);

            Dictionary<string, string> v = new Dictionary<string, string>
            {
                { "LogoUrl", ResolveUrl(LogoPath) },
                { "PlanNo", Enc(p["PlanNo"]) },
                { "Klien", Enc(p["CompanyName"]) },
                { "TipeAudit", Enc(LSSM_LetterFormat.TipeSertifikasi(stage, Convert.ToString(p["CertificationType"]))) },
                { "StandarAcuan", Enc(LSSM_LetterFormat.StandarAcuan(Convert.ToString(p["StandardCode"]))) },
                { "Tanggal", Enc(LSSM_LetterFormat.Tanggal(Convert.ToDateTime(h["AttendanceDate"]))) },
                { "Waktu", Enc(h["AuditTime"]) },
                { "AttendeeRows", BuildRows(ds.Tables[3]) }
            };

            string file = Server.MapPath(TemplatePath);
            if (!File.Exists(file))
            {
                Output("Template not found: " + TemplatePath, true);
                return;
            }

            string html = Regex.Replace(File.ReadAllText(file, Encoding.UTF8), @"\{\{(\w+)\}\}", m =>
            {
                string val;
                return v.TryGetValue(m.Groups[1].Value, out val) ? val : m.Value;
            });

            string dir = Server.MapPath(OutputFolder + stage);
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, planID + ".html"), html, Encoding.UTF8);

            Output(html, false);
        }

        // attendees first, then empty numbered rows so extra people can sign by hand
        private static string BuildRows(DataTable rows)
        {
            StringBuilder sb = new StringBuilder();
            int n = 1;
            foreach (DataRow r in rows.Rows)
                sb.Append("<tr><td class=\"no\">" + n++ + ".</td><td>" + Enc(r["EmployeeName"]) + "</td><td>" +
                          Enc(r["Department"]) + "</td><td class=\"sg\"></td><td class=\"sg\"></td></tr>");

            for (; n <= MinRows; n++)
                sb.Append("<tr><td class=\"no\">" + n + ".</td><td></td><td></td><td class=\"sg\"></td><td class=\"sg\"></td></tr>");

            return sb.ToString();
        }

        private static string Enc(object value)
        {
            return HttpUtility.HtmlEncode(Convert.ToString(value))
                .Replace("\r\n", "<br />").Replace("\n", "<br />");
        }

        private void Output(string content, bool isError)
        {
            Response.Clear();
            Response.ContentType = "text/html";
            Response.ContentEncoding = Encoding.UTF8;
            Response.Write(isError
                ? "<p style='font-family:Arial;color:#b00;text-align:center;padding:40px'>" + HttpUtility.HtmlEncode(content) + "</p>"
                : content);
            Response.Flush();
            Response.SuppressContent = true;
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
    }
}