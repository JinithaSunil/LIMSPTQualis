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
    public partial class LSSM_GenerateVerification : System.Web.UI.Page
    {
        private const string TemplatePath = "~/VerificationStage1.html";
        private const string LogoPath = "~/images/qualis-logo.png";
        private const string OutputFolder = "~/Generated/Verifications/Stage1";

        private static readonly CultureInfo En = CultureInfo.InvariantCulture;

        protected void Page_Load(object sender, EventArgs e)
        {
            int planID;
            if (!int.TryParse(Request.QueryString["PlanID"], out planID))
            {
                Output("Plan ID is missing.", true);
                return;
            }

            // BLL -> DAL -> sp_LSSM_Verification_Load
            DataSet ds = new LSSM_VerificationBLL().Load(planID);
            if (ds.Tables.Count < 4 || ds.Tables[0].Rows.Count == 0)
            {
                Output("Audit plan not found.", true);
                return;
            }
            if (Convert.ToInt32(ds.Tables[0].Rows[0]["AuditStage"]) != 1)
            {
                Output("Verification of findings is only for Stage I audits.", true);
                return;
            }
            if (ds.Tables[2].Rows.Count == 0)
            {
                Output("Please save the verification first.", true);
                return;
            }

            DataRow p = ds.Tables[0].Rows[0];
            DataRow h = ds.Tables[2].Rows[0];
            DataTable team = ds.Tables[1];
            string certType = Convert.ToString(p["CertificationType"]);

            Dictionary<string, string> v = new Dictionary<string, string>
            {
                { "LogoUrl", ResolveUrl(LogoPath) },
                { "Klien", Enc(p["CompanyName"]) },
                { "Kriteria", Enc(p["AuditCriteria"]) },
                { "TipeAudit", Enc((certType == "Initial" ? "Sertifikasi Awal" : certType) + " – Audit Stage 1") },
                { "Lingkup", Enc(p["CertificationScope"]) },
                { "TanggalAudit", Enc(p["AuditDateText"]) },
                { "TimAuditor", Enc(Auditors(team)) },
                { "ItemRows", BuildRows(ds.Tables[3]) },
                { "TanggalVerifikasi", Enc(Convert.ToDateTime(h["VerificationDate"]).ToString("d-MMM-yyyy", En)) },
                { "LeadName", Enc(h["VerifiedByName"]) }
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

        // "Tri Nuryanti DK & Dafa Terra"
        private static string Auditors(DataTable team)
        {
            List<string> list = new List<string>();
            foreach (string role in new[] { "Lead Auditor", "Auditor", "Auditor in Trainee" })
                foreach (DataRow r in team.Rows)
                    if (Convert.ToString(r["TeamRole"]) == role) list.Add(Convert.ToString(r["EmployeeName"]));
            return string.Join(" & ", list.ToArray());
        }

        private static string BuildRows(DataTable items)
        {
            StringBuilder sb = new StringBuilder();
            foreach (DataRow r in items.Rows)
            {
                string result = ResultText(Convert.ToString(r["VerificationStatus"]));
                string date = Convert.IsDBNull(r["VerificationDate"]) ? ""
                    : Convert.ToDateTime(r["VerificationDate"]).ToString("d-MMM-yyyy", En);
                string note = Convert.ToString(r["VerificationRemarks"]).Trim();

                sb.Append("<tr><td class=\"c\">" + Enc(r["ItemNo"]) + "</td>" +
                          "<td>" + Enc(r["NCText"]) + "</td>" +
                          "<td class=\"c\">" + Enc(r["CorrectiveAction"]) + Attachment(Convert.ToString(r["EvidenceFile"])) + "</td>" +
                          "<td class=\"c\">" + Enc(result) + (date == "" ? "" : "<br />" + Enc(date)) +
                          (note == "" ? "" : "<br />Note: " + Enc(note)) + "</td></tr>");
            }
            return sb.ToString();
        }

        private static string ResultText(string status)
        {
            switch (status)
            {
                case "Accepted": return "OK";
                case "Rejected": return "Tidak OK";
                default: return "Perlu bukti tambahan";
            }
        }

        // images are shown inside the cell, other files by name
        private static string Attachment(string file)
        {
            if (string.IsNullOrEmpty(file)) return "";

            string ext = Path.GetExtension(file).ToLowerInvariant();
            string url = VirtualPathUtility.ToAbsolute(file);

            if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".gif")
                return "<div class=\"att\"><img src=\"" + HttpUtility.HtmlAttributeEncode(url) + "\" alt=\"\" /></div>";

            return "<div class=\"att\">Lampiran: " + Enc(Path.GetFileName(file)) + "</div>";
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