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
    public partial class LSSM_GenerateQuestionnaire : System.Web.UI.Page
    {
        private const string TemplatePath = "~/Questionnaire.html";
        private const string LogoPath = "~/images/qualis-logo.png";

        protected void Page_Load(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(Request.QueryString["id"], out id))
            {
                Output("Questionnaire ID is missing.", true);
                return;
            }

            LSSM_QuestionnaireBLL bll = new LSSM_QuestionnaireBLL();

            // Table[0] = header, Table[1] = answers
            DataSet ds = bll.LoadById(id);
            if (ds.Tables.Count < 2 || ds.Tables[0].Rows.Count == 0)
            {
                Output("Questionnaire not found.", true);
                return;
            }

            DataRow h = ds.Tables[0].Rows[0];
            int stage = Convert.ToInt32(h["AuditStage"]);
            string date = LSSM_LetterFormat.Tanggal(Convert.ToDateTime(h["QuestionnaireDate"]));

            Dictionary<string, string> v = new Dictionary<string, string>
            {
                { "LogoUrl", ResolveUrl(LogoPath) },
                { "Nama", Enc(h["RespondentName"]) },
                { "NamaPerusahaan", Enc(h["CompanyName"]) },
                { "Tanggal", Enc(date) },
                { "SectionARows", BuildRows(ds.Tables[1], "A") },
                { "SectionBRows", BuildRows(ds.Tables[1], "B") },
                { "Saran", Enc(h["Suggestions"]) },
                { "TanggalPenilaian", Enc(date) },
                { "NamaPenilai", Enc(h["RespondentName"]) }
            };

            string file = Server.MapPath(TemplatePath);
            if (!File.Exists(file))
            {
                Output("Template not found: " + TemplatePath, true);
                return;
            }

            string html = File.ReadAllText(file, Encoding.UTF8);

            // single pass, so a value containing {{...}} is never re-replaced
            html = Regex.Replace(html, @"\{\{(\w+)\}\}", m =>
            {
                string val;
                return v.TryGetValue(m.Groups[1].Value, out val) ? val : m.Value;
            });

            string relative = "Audit/Questionnaires/Stage" + stage + "/" + id + ".html";
            string dir = Server.MapPath("~/Audit/Questionnaires/Stage" + stage);
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, id + ".html"), html, Encoding.UTF8);

            bll.UpdateFile(id, relative);

            Output(html, false);
        }

        // one table row per question: No | Pernyataan | 1 | 2 | 3 | 4 | Keterangan
        private static string BuildRows(DataTable answers, string section)
        {
            StringBuilder sb = new StringBuilder();

            foreach (DataRow r in answers.Select("Section = '" + section + "'", "SequenceNo ASC"))
            {
                int score = Convert.IsDBNull(r["Score"]) ? 0 : Convert.ToInt32(r["Score"]);

                sb.Append("<tr><td class=\"c\">").Append(Convert.ToInt32(r["SequenceNo"])).Append("</td><td>")
                  .Append(Enc(r["QuestionText"])).Append("</td>");

                for (int i = 1; i <= 4; i++)
                    sb.Append("<td class=\"c\">").Append(score == i ? "&#10003;" : "&nbsp;").Append("</td>");

                sb.Append("<td>").Append(Enc(r["Remarks"])).Append("</td></tr>");
            }
            return sb.ToString();
        }

        // HTML-encode and keep line breaks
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