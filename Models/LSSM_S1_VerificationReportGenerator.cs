using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace LIMS.Models
{
    public class LSSM_S1_VerificationReportGenerator
    {
       
        public string Generate(DataSet ds)
        {
            if (ds == null)
                throw new Exception("No verification data found.");

            if (ds.Tables.Count == 0)
                throw new Exception("Invalid dataset.");

            if (ds.Tables[0].Rows.Count == 0)
                throw new Exception("Verification report not found.");

            DataRow dr = ds.Tables[0].Rows[0];

            string template = HttpContext.Current.Server.MapPath(
                "~/InputFiles/LSSM/LSSM_S1_VerificationReport.docx");

            if (!File.Exists(template))
                throw new Exception("VerificationReport.docx not found.");

            string fileName =
                "Verification_" +
                dr["ReportID"] +
                "_" +
                DateTime.Now.ToString("yyyyMMddHHmmss") +
                ".docx";

            string output = HttpContext.Current.Server.MapPath(
                "~/TestReports/LSSM/" + fileName);

            File.Copy(template, output, true);

            using (WordprocessingDocument doc =
                WordprocessingDocument.Open(output, true))
            {
                ReplaceText(doc, "{ReportNo}", dr["ReportNo"].ToString());
                ReplaceText(doc, "{Organization}", dr["Organization"].ToString());
                ReplaceText(doc, "{AuditDate}", dr["AuditDate"].ToString());
                ReplaceText(doc, "{Verifier}", dr["Verifier"].ToString());
                ReplaceText(doc, "{Decision}", dr["Decision"].ToString());
                ReplaceText(doc, "{Remarks}", dr["Remarks"].ToString());

                FillVerificationTable(doc, ds.Tables[1]);

                doc.MainDocumentPart.Document.Save();
            }

            return "~/LSSM/Reports/" + fileName;
        }

        private void ReplaceText(WordprocessingDocument doc,
                                 string search,
                                 string replace)
        {
            foreach (Text txt in doc.MainDocumentPart.Document.Descendants<Text>())
            {
                if (txt.Text.Contains(search))
                    txt.Text = txt.Text.Replace(search, replace);
            }
        }

        private void FillVerificationTable(
            WordprocessingDocument doc,
            DataTable dt)
        {
            Table table = doc.MainDocumentPart.Document.Body
                .Elements<Table>()
                .Last();

            foreach (DataRow dr in dt.Rows)
            {
                TableRow row = new TableRow();

                row.Append(CreateCell(dr["ClauseNo"].ToString()));
                row.Append(CreateCell(dr["ProcessName"].ToString()));
                row.Append(CreateCell(dr["Finding"].ToString()));
                row.Append(CreateCell(dr["CorrectiveAction"].ToString()));
                row.Append(CreateCell(dr["VerificationStatus"].ToString()));
                row.Append(CreateCell(dr["VerificationRemarks"].ToString()));

                table.Append(row);
            }
        }

        private TableCell CreateCell(string value)
        {
            return new TableCell(
                new Paragraph(
                    new Run(
                        new Text(value ?? ""))));
        }
    }
}