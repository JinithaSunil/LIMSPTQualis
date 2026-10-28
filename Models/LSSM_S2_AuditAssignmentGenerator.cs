using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;


namespace LIMS.Models
{
    public class LSSM_S2_AuditAssignmentGenerator
    {
        public string Generate(DataSet ds)
        {
            if (ds == null || ds.Tables.Count == 0)
                throw new Exception("No data found.");

            DataRow dr = ds.Tables[0].Rows[0];

            string template =
                HttpContext.Current.Server.MapPath(
                "~/LSSM/Templates/Stage2AuditAssignment.docx");

            if (!File.Exists(template))
                throw new Exception("Template not found.");

            string fileName =
                "Stage2Assignment_" +
                dr["AssignmentNo"].ToString().Replace("/", "-") +
                ".docx";

            string output =
                HttpContext.Current.Server.MapPath(
                "~/LSSM/Reports/" + fileName);

            File.Copy(template, output, true);

            using (WordprocessingDocument doc =
                WordprocessingDocument.Open(output, true))
            {
                ReplaceText(doc, "{AssignmentNo}", dr["AssignmentNo"].ToString());
                ReplaceText(doc, "{AssignmentDate}", Convert.ToDateTime(dr["AssignmentDate"]).ToString("dd MMM yyyy"));
                ReplaceText(doc, "{CompanyName}", dr["CompanyName"].ToString());
                ReplaceText(doc, "{CompanyAddress}", dr["CompanyAddress"].ToString());
                ReplaceText(doc, "{Telephone}", dr["Telephone"].ToString());
                ReplaceText(doc, "{ContactPerson}", dr["ContactPerson"].ToString());
                ReplaceText(doc, "{CertificationScope}", dr["CertificationScope"].ToString());
                ReplaceText(doc, "{StandardCode}", dr["StandardCode"].ToString());
                ReplaceText(doc, "{CertificationType}", dr["CertificationType"].ToString());
                ReplaceText(doc, "{AuditStartDate}", Convert.ToDateTime(dr["AuditStartDate"]).ToString("dd MMM yyyy"));
                ReplaceText(doc, "{AuditEndDate}", Convert.ToDateTime(dr["AuditEndDate"]).ToString("dd MMM yyyy"));
                ReplaceText(doc, "{AuditLocation}", dr["AuditLocation"].ToString());

                FillAuditTeam(doc, ds.Tables[1]);

                doc.MainDocumentPart.Document.Save();
            }

            return "~/LSSM/Reports/" + fileName;
        }

        private void ReplaceText(
            WordprocessingDocument doc,
            string search,
            string replace)
        {
            foreach (Text txt in doc.MainDocumentPart.Document.Descendants<Text>())
            {
                if (txt.Text.Contains(search))
                {
                    txt.Text = txt.Text.Replace(search, replace);
                }
            }
        }

        private void FillAuditTeam(
            WordprocessingDocument doc,
            DataTable dt)
        {
            Table table = doc.MainDocumentPart.Document.Body
                            .Elements<Table>()
                            .Last();

            foreach (DataRow dr in dt.Rows)
            {
                TableRow row = new TableRow();

                row.Append(CreateCell((dt.Rows.IndexOf(dr) + 1).ToString()));
                row.Append(CreateCell(dr["EmployeeName"].ToString()));
                row.Append(CreateCell(dr["TeamRole"].ToString()));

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