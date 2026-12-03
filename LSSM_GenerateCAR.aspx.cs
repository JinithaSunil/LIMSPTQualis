using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using LIMS.BLL;

namespace LIMS
{
    public partial class LSSM_GenerateCAR : System.Web.UI.Page
    {
        private const string TemplatePath = "~/CAR.html";
        private const string LogoPath = "~/images/qualis-logo.png";
        private const string OutputFolder = "~/Generated/CorrectiveActions/Stage2";
        private const int MinObsRows = 3;

        private static readonly CultureInfo En = CultureInfo.InvariantCulture;

        protected void Page_Load(object sender, EventArgs e)
        {
            int planID;
            if (!int.TryParse(Request.QueryString["PlanID"], out planID))
            {
                Output("Plan ID is missing.", true);
                return;
            }

            // BLL -> DAL -> sp_LSSM_CAR_Load
            DataSet ds = new LSSM_CARBLL().Load(planID);
            if (ds.Tables.Count < 5 || ds.Tables[0].Rows.Count == 0)
            {
                Output("Audit plan not found.", true);
                return;
            }
            if (Convert.ToInt32(ds.Tables[0].Rows[0]["AuditStage"]) != 2)
            {
                Output("The CAR is only for Stage II audits.", true);
                return;
            }
            if (ds.Tables[2].Rows.Count == 0)
            {
                Output("Please save the CAR first.", true);
                return;
            }

            DataRow p = ds.Tables[0].Rows[0];
            DataTable team = ds.Tables[1];
            DataTable items = ds.Tables[3];
            DataTable obs = ds.Tables[4];

            int major = 0, minor = 0;
            foreach (DataRow r in items.Rows)
            {
                if (Convert.ToString(r["Category"]) == "Major") major++; else minor++;
            }

            Dictionary<string, string> v = new Dictionary<string, string>
            {
                { "LogoUrl", ResolveUrl(LogoPath) },
                { "Klien", Enc(p["CompanyName"]) },
                { "Kriteria", Enc(p["AuditCriteria"]) },
                { "TipeAudit", Enc(LSSM_PlanFormat.TipeAudit(2, Convert.ToString(p["CertificationType"]))) },
                { "Lingkup", Enc(p["CertificationScope"]) },
                { "TanggalAudit", Enc(p["AuditDateText"]) },
                { "Lokasi", Enc(p["AuditLocation"]) },
                { "TeamRows", BuildTeamRows(team, major, minor, obs.Rows.Count) },
                { "ItemRows", BuildItems(items) },
                { "ObsRows", BuildObservations(obs) }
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

            string dir = Server.MapPath(OutputFolder);
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, planID + ".html"), html, Encoding.UTF8);

            Output(html, false);
        }

        // header row + one row per member; the counts sit in the right column of the first three rows
        private static string BuildTeamRows(DataTable team, int major, int minor, int obs)
        {
            string[] counts = { "Major : " + major, "Minor : " + minor, "Observasi : " + obs };
            int rows = Math.Max(3, team.Rows.Count + 1);
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < rows; i++)
            {
                string name = "", role = "";
                if (i == 0) { name = "Nama"; role = "Tugas dalam tim"; }
                else if (i - 1 < team.Rows.Count)
                {
                    name = Enc(team.Rows[i - 1]["EmployeeName"]);
                    role = Enc(team.Rows[i - 1]["TeamRole"]);
                }

                sb.Append("<tr><td class=\"" + (i == 0 ? "c" : "") + "\">" + name + "</td><td class=\"" + (i == 0 ? "c" : "") + "\">" + role + "</td><td>" +
                          (i < 3 ? counts[i] : "") + "</td></tr>");
            }
            return sb.ToString();
        }

        private static string BuildItems(DataTable items)
        {
            if (items.Rows.Count == 0)
                return "<tr><td class=\"c\">-</td><td>Tidak ada ketidaksesuaian Major / Minor</td><td></td><td></td><td></td><td></td></tr>";

            StringBuilder sb = new StringBuilder();
            foreach (DataRow r in items.Rows)
            {
                string result = Convert.ToString(r["VerificationResult"]).Trim();
                string date = Convert.IsDBNull(r["VerificationDate"]) ? ""
                    : Convert.ToDateTime(r["VerificationDate"]).ToString("d-MMM-yyyy", En);

                sb.Append("<tr><td class=\"c\">" + Enc(r["ItemNo"]) + "</td>" +
                          "<td><div class=\"u\"><div>" + Enc(r["Finding"]) + "</div>" +
                          "<div class=\"k\">Kategori ketidaksesuaian: " + Enc(r["Category"]) + "<br />Klausul ketidaksesuaian: " + Enc(r["ClauseNo"]) + "</div></div></td>" +
                          "<td>" + Enc(r["RootCause"]) + "</td>" +
                          "<td>" + Enc(r["Correction"]) + "</td>" +
                          "<td>" + Enc(r["CorrectiveAction"]) + "</td>" +
                          "<td class=\"c\">" + Enc(result) + (date == "" ? "" : (result == "" ? "" : "<br />") + Enc(date)) + "</td></tr>");
            }
            return sb.ToString();
        }

        private static string BuildObservations(DataTable obs)
        {
            StringBuilder sb = new StringBuilder();
            int n = 1;
            foreach (DataRow r in obs.Rows)
                sb.Append("<tr><td class=\"c\">" + n++ + "</td><td>" + Enc(r["Observation"]) + "</td><td>" + Enc(r["ImprovementPlan"]) + "</td></tr>");

            for (; n <= MinObsRows; n++)
                sb.Append("<tr><td class=\"c\">&nbsp;</td><td></td><td></td></tr>");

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