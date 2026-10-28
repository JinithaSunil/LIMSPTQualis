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
    public partial class LSSM_GenerateAuditPlan : System.Web.UI.Page
    {
        private const string TemplatePath = "~/AuditPlan.html";
        private const string LogoPath = "~/images/qualis-logo.png";
        private const string OutputFolder = "~/Audit/AuditPlans/Stage";

        protected void Page_Load(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(Request.QueryString["id"], out id))
            {
                Output("Plan ID is missing.", true);
                return;
            }

            // BLL -> DAL -> sp_LSSM_Plan_Load (Table[0] header, Table[1] team, Table[2] schedule)
            DataSet ds = new LSSM_AuditPlanBLL().LoadPlan(id);
            if (ds.Tables.Count < 3 || ds.Tables[0].Rows.Count == 0)
            {
                Output("Audit plan not found.", true);
                return;
            }

            DataRow h = ds.Tables[0].Rows[0];
            DataTable team = ds.Tables[1];
            DataTable sch = ds.Tables[2];
            int stage = Convert.ToInt32(h["AuditStage"]);

            string lead = Names(team, "Lead Auditor");
            string aud = Names(team, "Auditor", "Auditor in Trainee");
            string exp = Names(team, "Technical Expert");

            Dictionary<string, string> v = new Dictionary<string, string>
            {
                { "LogoUrl", ResolveUrl(LogoPath) },
                { "PlanNo", Enc(h["PlanNo"]) },
                { "Klien", Enc(h["CompanyName"]) },
                { "Lokasi", Enc(h["AuditLocation"]) },
                { "LingkupSertifikasi", Enc(h["CertificationScope"]) },
                { "KriteriaAudit", Enc(h["AuditCriteria"]) },
                { "TipeAudit", Enc(LSSM_PlanFormat.TipeAudit(stage, Convert.ToString(h["CertificationType"]))) },
                { "PerwakilanAuditee", Enc(h["ClientRepresentative"]) },
                { "SasaranAudit", Lines(Convert.ToString(h["AuditObjective"])) },
                { "Bahasa", Enc(h["LanguageUsed"]) },
                { "LeadCheck", Check(lead) }, { "LeadName", lead == "" ? "Nama" : Enc(lead) },
                { "AuditorCheck", Check(aud) }, { "AuditorName", aud == "" ? "Nama" : Enc(aud) },
                { "ExpertCheck", Check(exp) }, { "ExpertName", exp == "" ? "Nama" : Enc(exp) },
                { "NoSuratTugas", Enc(h["AssignmentNo"]) },
                { "TanggalPlan", Enc(LSSM_LetterFormat.Tanggal(Convert.ToDateTime(h["PreparedDate"]))) },
                { "PreparedByName", Enc(h["PreparedByName"]) },
                { "TimeTable", BuildTimeTable(team, sch, h) },
                { "ScheduleTables", BuildSchedule(sch) }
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

            // keep a copy per stage
            string dir = Server.MapPath(OutputFolder + stage);
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, id + ".html"), html, Encoding.UTF8);

            Output(html, false);
        }

        #region Team

        private static string Names(DataTable team, params string[] roles)
        {
            List<string> list = new List<string>();
            foreach (DataRow r in team.Rows)
                if (Array.IndexOf(roles, Convert.ToString(r["TeamRole"])) >= 0)
                    list.Add(Convert.ToString(r["EmployeeName"]));
            return string.Join(", ", list.ToArray());
        }

        private static string Check(string names)
        {
            return names == "" ? "&#9744;" : "&#9745;";
        }

        #endregion

        #region Total time table

        private static string BuildTimeTable(DataTable team, DataTable sch, DataRow h)
        {
            // distinct audit dates
            List<DateTime> dates = new List<DateTime>();
            foreach (DataRow r in sch.Rows)
            {
                DateTime d = Convert.ToDateTime(r["AuditDate"]).Date;
                if (!dates.Contains(d)) dates.Add(d);
            }
            dates.Sort();
            if (dates.Count == 0)
                for (DateTime d = Convert.ToDateTime(h["AuditStartDate"]).Date; d <= Convert.ToDateTime(h["AuditEndDate"]).Date; d = d.AddDays(1))
                    dates.Add(d);

            // members who spend audit hours
            List<string> members = new List<string>();
            foreach (DataRow r in team.Rows)
            {
                string role = Convert.ToString(r["TeamRole"]);
                if (role == "Lead Auditor" || role == "Auditor" || role == "Auditor in Trainee" || role == "Technical Expert")
                    members.Add(Convert.ToString(r["EmployeeName"]));
            }

            string std = Convert.ToString(h["StandardCode"]);
            int p = std.IndexOf(':');
            if (p > 0) std = std.Substring(0, p);

            int perDay = LSSM_PlanFormat.HoursPerDay;
            int perPerson = dates.Count * perDay;
            int perDayAll = members.Count * perDay;
            int grand = members.Count * perPerson;

            decimal mandays = Convert.IsDBNull(h["AuditDuration"]) ? 0 : Convert.ToDecimal(h["AuditDuration"]);
            if (mandays <= 0) mandays = (decimal)grand / perDay;

            StringBuilder sb = new StringBuilder("<table class=\"tt\"><tr class=\"hd\"><td></td>");
            foreach (DateTime d in dates)
                sb.Append("<td>" + H(std) + "<br />(waktu audit dalam jam)</td>");
            sb.Append("<td>Total<br />(waktu audit dalam jam)</td></tr>");

            sb.Append("<tr><td>Tanggal</td>");
            foreach (DateTime d in dates)
                sb.Append("<td><b>" + H(LSSM_LetterFormat.Tanggal(d)) + "</b></td>");
            sb.Append("<td></td></tr>");

            foreach (string m in members)
            {
                sb.Append("<tr><td>" + H(m) + "</td>");
                foreach (DateTime d in dates) sb.Append("<td>" + perDay + "</td>");
                sb.Append("<td>" + perPerson + "</td></tr>");
            }

            sb.Append("<tr><td>Total</td>");
            foreach (DateTime d in dates) sb.Append("<td>" + perDayAll + "</td>");
            sb.Append("<td>" + grand + " (" + mandays.ToString("0.##") + " mandays)</td></tr></table>");

            return sb.ToString();
        }

        #endregion

        #region Schedule tables (one per date)

        private static string BuildSchedule(DataTable sch)
        {
            StringBuilder sb = new StringBuilder();
            DateTime? cur = null;

            foreach (DataRow r in sch.Rows)
            {
                DateTime d = Convert.ToDateTime(r["AuditDate"]).Date;

                if (!cur.HasValue || cur.Value != d)
                {
                    if (cur.HasValue) sb.Append("</table>");
                    sb.Append("<table class=\"sch\"><colgroup><col style=\"width:12%\" /><col style=\"width:38%\" /><col style=\"width:10%\" /><col style=\"width:14%\" /><col style=\"width:26%\" /></colgroup>" +
                              "<tr><th>Waktu</th><th>Unit Organisasi dan Proses</th><th>Auditor</th><th>Auditee</th><th>Referensi Klausul</th></tr>" +
                              "<tr><td colspan=\"5\" class=\"dt\">Tanggal : " + H(LSSM_LetterFormat.Tanggal(d)) + "</td></tr>");
                    cur = d;
                }

                string from = Tm(r["FromTime"]);
                string to = Tm(r["ToTime"]);
                string time = (to == "" || to == from) ? from : from + " &ndash;<br />" + to;
                string proc = Convert.ToString(r["ProcessName"]).Trim();

                if (proc.Equals("Istirahat", StringComparison.OrdinalIgnoreCase))
                {
                    sb.Append("<tr><td>" + time + "</td><td colspan=\"4\" class=\"brk\">Istirahat</td></tr>");
                    continue;
                }

                string auditor = Convert.ToBoolean(r["IsAllAuditors"])
                    ? "All" : LSSM_PlanFormat.Initials(Convert.ToString(r["AuditorName"]));

                sb.Append("<tr><td>" + time + "</td><td>" + Lines(proc) + "</td><td class=\"c\">" + H(auditor) +
                          "</td><td>" + Enc(r["Auditee"]) + "</td><td>" + Enc(r["ClauseReference"]) + "</td></tr>");
            }

            if (cur.HasValue) sb.Append("</table>");
            return sb.ToString();
        }

        private static string Tm(object v)
        {
            return Convert.IsDBNull(v) ? "" : ((TimeSpan)v).ToString(@"hh\.mm");
        }

        #endregion

        #region Encoding helpers

        private static string H(string s) { return HttpUtility.HtmlEncode(s); }

        private static string Enc(object value)
        {
            return HttpUtility.HtmlEncode(Convert.ToString(value))
                .Replace("\r\n", "<br />").Replace("\n", "<br />");
        }

        // one div per line; lines starting with "1." or "-" get a hanging indent
        private static string Lines(string text)
        {
            StringBuilder sb = new StringBuilder();
            foreach (string raw in (text ?? "").Replace("\r\n", "\n").Split('\n'))
            {
                string line = raw.Trim();
                if (line == "") continue;

                Match m = Regex.Match(line, @"^(\d+\.|-)\s*(.*)$");
                if (m.Success)
                    sb.Append("<div class=\"li\">" + H(m.Groups[1].Value) + "&nbsp;" + H(m.Groups[2].Value) + "</div>");
                else
                    sb.Append("<div>" + H(line) + "</div>");
            }
            return sb.ToString();
        }

        #endregion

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