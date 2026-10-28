using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Data;
using System.IO;
using System.Web;

namespace LIMS.Models
{
    public class LSSM_S1_ReportGenerator_class
    {
        public string Generate(DataSet ds)
        {
            DataRow dr = ds.Tables[0].Rows[0];

            string template = HttpContext.Current.Server.MapPath(
                "~/InputFiles/LSSM/LSSM_S1_AuditReport.docx");

            string fileName =
                "Stage1_" +
                dr["ReportID"] +
                "_" +
                DateTime.Now.ToString("yyyyMMddHHmmss") +
                ".docx";

            string output = HttpContext.Current.Server.MapPath(
                "~/TestReport/LSSM/" + fileName);

            File.Copy(template, output, true);

            using (WordprocessingDocument doc =
                WordprocessingDocument.Open(output, true))
            {
                ReplaceText(doc, "{ReportNo}", dr["ReportID"].ToString());
                ReplaceText(doc, "{Organization}", dr["Organization"].ToString());
                ReplaceText(doc, "{Scope}", dr["Scope"].ToString());
                ReplaceText(doc, "{AuditLocation}", dr["AuditLocation"].ToString());
                ReplaceText(doc, "{Conclusion}", dr["Conclusion"].ToString());
            }

            return "~/LSSM/Reports/" + fileName;
        }

        private void ReplaceText(
            WordprocessingDocument doc,
            string search,
            string replace)
        {
            foreach (Text t in doc.MainDocumentPart.Document.Descendants<Text>())
            {
                if (t.Text.Contains(search))
                {
                    t.Text = t.Text.Replace(search, replace);
                }
            }
        }
    }
}