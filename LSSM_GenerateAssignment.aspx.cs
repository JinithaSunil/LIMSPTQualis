//using System;
//using System.Data;
//using System.Web;
//using LIMS.BLL;

//namespace LIMS
//{
//    public partial class LSSM_GenerateAssignment : System.Web.UI.Page
//    {
//        // Signatory names printed on the letter
//        private const string ManagerName = "Jon Kuwadi";
//        private const string ManagerTitle = "Manager LSM";
//        private const string OperasiName = "Dafa Terra";
//        private const string OperasiTitle = "Bagian Operasi";

//        protected void Page_Load(object sender, EventArgs e)
//        {
//            if (IsPostBack) return;

//            int id;
//            if (!int.TryParse(Request.QueryString["id"], out id))
//            {
//                ShowError("Assignment ID is missing.");
//                return;
//            }

//            // BLL -> DAL -> sp_LSSM_Assignment_Load (Table[0] = header, Table[1] = members)
//            DataSet ds = new LSSM_AuditAssignmentBLL().LoadAssignment(id);
//            if (ds.Tables.Count < 2 || ds.Tables[0].Rows.Count == 0)
//            {
//                ShowError("Assignment not found.");
//                return;
//            }

//            DataRow h = ds.Tables[0].Rows[0];
//            int stage = Convert.ToInt32(h["AuditStage"]);
//            string standar = LSSM_LetterFormat.StandarAcuan(Convert.ToString(h["StandardCode"]));

//            litNoSurat.Text = Enc(h["AssignmentNo"]);
//            litTanggal.Text = LSSM_LetterFormat.Tanggal(Convert.ToDateTime(h["AssignmentDate"]));
//            litStandarIntro.Text = Enc(standar);
//            litCompany.Text = Enc(h["CompanyName"]);
//            litAddress.Text = Enc(h["CompanyAddress"]);
//            litTelp.Text = Enc(h["Telephone"]);
//            litContact.Text = Enc(h["ContactPerson"]);
//            litScope.Text = Enc(h["CertificationScope"]);
//            litStandar.Text = Enc(standar);
//            litTipe.Text = Enc(LSSM_LetterFormat.TipeSertifikasi(stage, Convert.ToString(h["CertificationType"])));
//            litTglTugas.Text = Enc(LSSM_LetterFormat.TanggalPenugasan(
//                Convert.ToDateTime(h["AuditStartDate"]), Convert.ToDateTime(h["AuditEndDate"])));
//            litAuditAddress.Text = Enc(h["AuditLocation"]);

//            litManagerName.Text = ManagerName;
//            litManagerTitle.Text = ManagerTitle;
//            litOperasiName.Text = OperasiName;
//            litOperasiTitle.Text = OperasiTitle;

//            rptTeam.DataSource = ds.Tables[1];
//            rptTeam.DataBind();
//        }

//        // HTML-encode and keep line breaks
//        private static string Enc(object value)
//        {
//            return HttpUtility.HtmlEncode(Convert.ToString(value))
//                .Replace("\r\n", "<br />").Replace("\n", "<br />");
//        }

//        private void ShowError(string message)
//        {
//            pnlLetter.Visible = false;
//            pnlError.Visible = true;
//            litError.Text = HttpUtility.HtmlEncode(message);
//        }
//    }
//}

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
    public partial class LSSM_GenerateAssignment : System.Web.UI.Page
    {
        private const string TemplatePath = "~/AuditAssigment.html";
        private const string LogoPath = "~/images/qualis-logo.png";

        private const string ManagerName = "Jon Kuwadi";
        private const string ManagerTitle = "Manager LSM";
        private const string OperasiName = "Dafa Terra";
        private const string OperasiTitle = "Bagian Operasi";

        protected void Page_Load(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(Request.QueryString["id"], out id))
            {
                Output("Assignment ID is missing.", true);
                return;
            }

            // BLL -> DAL -> sp_LSSM_Assignment_Load (Table[0] = header, Table[1] = members)
            DataSet ds = new LSSM_AuditAssignmentBLL().LoadAssignment(id);
            if (ds.Tables.Count < 2 || ds.Tables[0].Rows.Count == 0)
            {
                Output("Assignment not found.", true);
                return;
            }

            DataRow h = ds.Tables[0].Rows[0];
            int stage = Convert.ToInt32(h["AuditStage"]);
            string standar = LSSM_LetterFormat.StandarAcuan(Convert.ToString(h["StandardCode"]));

            Dictionary<string, string> v = new Dictionary<string, string>
            {
                { "LogoUrl", ResolveUrl(LogoPath) },
                { "NoSurat", Enc(h["AssignmentNo"]) },
                { "Tanggal", Enc(LSSM_LetterFormat.Tanggal(Convert.ToDateTime(h["AssignmentDate"]))) },
                { "StandarAcuan", Enc(standar) },
                { "Company", Enc(h["CompanyName"]) },
                { "Address", Enc(h["CompanyAddress"]) },
                { "Telephone", Enc(h["Telephone"]) },
                { "ContactPerson", Enc(h["ContactPerson"]) },
                { "Scope", Enc(h["CertificationScope"]) },
                { "TipeSertifikasi", Enc(LSSM_LetterFormat.TipeSertifikasi(stage, Convert.ToString(h["CertificationType"]))) },
                { "TanggalPenugasan", Enc(LSSM_LetterFormat.TanggalPenugasan(
                        Convert.ToDateTime(h["AuditStartDate"]), Convert.ToDateTime(h["AuditEndDate"]))) },
                { "AuditAddress", Enc(h["AuditLocation"]) },
                { "TeamRows", BuildTeamRows(ds.Tables[1]) },
                { "ManagerName", Enc(ManagerName) },
                { "ManagerTitle", Enc(ManagerTitle) },
                { "OperasiName", Enc(OperasiName) },
                { "OperasiTitle", Enc(OperasiTitle) }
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

            string dir = Server.MapPath("~/Audit/AssignmentLetters/Stage" + stage);
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, id + ".html"), html, Encoding.UTF8);

            Output(html, false);
        }

        private static string BuildTeamRows(DataTable team)
        {
            StringBuilder sb = new StringBuilder();
            int n = 1;
            foreach (DataRow r in team.Rows)
            {
                sb.Append("<tr><td class=\"no\">").Append(n++).Append("</td><td>")
                  .Append(Enc(r["EmployeeName"])).Append("</td><td class=\"pos\">")
                  .Append(Enc(r["TeamRole"])).Append("</td></tr>");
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