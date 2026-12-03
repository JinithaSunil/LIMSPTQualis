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
    public partial class LSSM_GenerateDeclaration : System.Web.UI.Page
    {
        private const string TemplatePath = "~/Declaration.html";
        private const string LogoPath = "~/images/qualis-logo.png";
        private const string OutputFolder = "~/Audit/Declarations/Stage";
        private const string Department = "LSSM";

        protected void Page_Load(object sender, EventArgs e)
        {
            int planID;
            if (!int.TryParse(Request.QueryString["PlanID"], out planID))
            {
                Output("Plan ID is missing.", true);
                return;
            }

            int employeeID = 0;
            int.TryParse(Request.QueryString["EmployeeID"], out employeeID);

            DataSet ds = new LSSM_DeclarationBLL().Load(planID);
            if (ds.Tables.Count < 2 || ds.Tables[0].Rows.Count == 0)
            {
                Output("Audit plan not found.", true);
                return;
            }

            DataRow p = ds.Tables[0].Rows[0];
            DataTable members = ds.Tables[1];
            int stage = Convert.ToInt32(p["AuditStage"]);

            bool saved = false;
            foreach (DataRow m in members.Rows)
                if (!Convert.IsDBNull(m["DeclarationDate"])) saved = true;
            if (!saved)
            {
                Output("Please save the declarations first.", true);
                return;
            }

            string file = Server.MapPath(TemplatePath);
            if (!File.Exists(file))
            {
                Output("Template not found: " + TemplatePath, true);
                return;
            }

            string html = File.ReadAllText(file, Encoding.UTF8);

            Match block = Regex.Match(html, @"<!--PAGE-->(.*?)<!--/PAGE-->", RegexOptions.Singleline);
            if (!block.Success)
            {
                Output("Template has no <!--PAGE--> block.", true);
                return;
            }

            string sta = FormatSTA(Convert.ToString(p["AssignmentNo"]));
            DateTime fallback = Convert.ToDateTime(p["AuditStartDate"]);

            Dictionary<string, string> g = new Dictionary<string, string>
            {
                { "LogoUrl", ResolveUrl(LogoPath) },
                { "NoSTA", Enc(sta) }
            };

            string dir = Server.MapPath(OutputFolder + stage);
            Directory.CreateDirectory(dir);

            string requested = null;
            StringBuilder all = new StringBuilder();

            foreach (DataRow m in members.Rows)
            {
                int empId = Convert.ToInt32(m["EmployeeID"]);
                string page = Fill(block.Groups[1].Value, MemberValues(m, sta, fallback));
                string doc = Fill(html.Replace(block.Value, page), g);

                File.WriteAllText(Path.Combine(dir, planID + "_" + empId + ".html"), doc, Encoding.UTF8);

                all.Append(page);
                if (empId == employeeID) requested = doc;
            }

            if (employeeID > 0)
            {
                if (requested == null)
                {
                    Output("This person is not in the audit team.", true);
                    return;
                }
                Output(requested, false);
                return;
            }

            string combined = Fill(html.Replace(block.Value, all.ToString()), g);
            File.WriteAllText(Path.Combine(dir, planID + ".html"), combined, Encoding.UTF8);
            Output(combined, false);
        }

        private Dictionary<string, string> MemberValues(DataRow m, string sta, DateTime fallback)
        {
            string role = Convert.ToString(m["TeamRole"]);
            DateTime d = Convert.IsDBNull(m["DeclarationDate"]) ? fallback : Convert.ToDateTime(m["DeclarationDate"]);
            bool other = role == "Observer" || role == "Translator";

            return new Dictionary<string, string>
            {
                { "Nama", Enc(m["EmployeeName"]) },
                { "Departemen", Department },
                { "NoSTA", Enc(sta) },
                { "Tanggal", Enc(LSSM_LetterFormat.Tanggal(d)) },
                { "ChkInspektur", Box(false) },
                { "ChkLead", Box(role == "Lead Auditor") },
                { "ChkLeadTrainer", Box(false) },
                { "ChkAuditor", Box(role == "Auditor") },
                { "ChkAuditorTrainer", Box(role == "Auditor in Trainee") },
                { "ChkAhli", Box(role == "Technical Expert") },
                { "ChkPanel", Box(false) },
                { "ChkLain", Box(other) },
                { "LainText", other ? Enc(role) : "" }
            };
        }

        private static string FormatSTA(string no)
        {
            string s = (no ?? "").Replace("LSSM-Qualis", "LSSM/Qualis");
            return Regex.Replace(s, @"/(\d{2})$", "/20$1");
        }

        private static string Fill(string text, Dictionary<string, string> v)
        {
            return Regex.Replace(text, @"\{\{(\w+)\}\}", m =>
            {
                string val;
                return v.TryGetValue(m.Groups[1].Value, out val) ? val : m.Value;
            });
        }

        private static string Box(bool on) { return on ? "&#9746;" : "&#9744;"; }

        private static string Enc(object value)
        {
            return HttpUtility.HtmlEncode(Convert.ToString(value));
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