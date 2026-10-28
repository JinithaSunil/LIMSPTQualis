using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;

namespace LIMS.Models
{
    public class LSSM_S2_AuditPlanGenerator
    {
        public string Generate(DataSet ds)
        {
            DataRow header = ds.Tables[0].Rows[0];

            string template = HttpContext.Current.Server.MapPath(
                "~/InputFile/LSSM/Stage2AuditPlan.docx");

            string fileName = "AuditPlan_" +
                              header["PlanNo"].ToString().Replace("/", "-") +
                              ".docx";

            string output = HttpContext.Current.Server.MapPath(
                "~/TestReports/LSSM/" + fileName);

            File.Copy(template, output, true);

            using (WordprocessingDocument word =
                WordprocessingDocument.Open(output, true))
            {
                Replace(word, "{PlanNo}", header["PlanNo"].ToString());

                Replace(word, "{AssignmentNo}", header["AssignmentNo"].ToString());

                Replace(word, "{CompanyName}", header["CustomerName"].ToString());

                Replace(word, "{Representative}", header["ClientRepresentative"].ToString());

                Replace(word, "{Address}", header["Address"].ToString());

                Replace(word, "{Scope}", header["CertificationScope"].ToString());

                Replace(word, "{AuditDate}",
                    Convert.ToDateTime(header["AuditDate"]).ToString("dd-MMM-yyyy"));

                Replace(word, "{Criteria}", header["AuditCriteria"].ToString());

                Replace(word, "{Objectives}", header["AuditObjective"].ToString());

                Replace(word, "{Duration}", header["AuditDuration"].ToString());

                Replace(word, "{Language}", header["LanguageUsed"].ToString());

                Replace(word, "{Remarks}", header["Remarks"].ToString());

                FillAuditTeam(word, ds.Tables[1]);

                FillSchedule(word, ds.Tables[2]);

                word.MainDocumentPart.Document.Save();
            }

            return "~/Reports/" + fileName;
        }

        private void Replace(WordprocessingDocument doc,
                             string find,
                             string replace)
        {
            foreach (Text txt in doc.MainDocumentPart.Document.Descendants<Text>())
            {
                if (txt.Text.Contains(find))
                    txt.Text = txt.Text.Replace(find, replace);
            }
        }

        private void FillAuditTeam(
            WordprocessingDocument doc,
            DataTable dt)
        {
            Table table = doc.MainDocumentPart.Document.Body
                            .Elements<Table>()
                            .ElementAt(0);

            foreach (DataRow dr in dt.Rows)
            {
                TableRow row = new TableRow();

                row.Append(Cell(dr["TeamRole"].ToString()));
                row.Append(Cell(dr["EmployeeName"].ToString()));
                row.Append(Cell(dr["Designation"].ToString()));

                table.Append(row);
            }
        }

        private void FillSchedule(
            WordprocessingDocument doc,
            DataTable dt)
        {
            Table table = doc.MainDocumentPart.Document.Body
                            .Elements<Table>()
                            .ElementAt(1);

            foreach (DataRow dr in dt.Rows)
            {
                TableRow row = new TableRow();

                row.Append(Cell(
                    Convert.ToDateTime(dr["AuditDate"]).ToString("dd/MM/yyyy")));

                row.Append(Cell(dr["FromTime"].ToString()));

                row.Append(Cell(dr["ToTime"].ToString()));

                row.Append(Cell(dr["Department"].ToString()));

                row.Append(Cell(dr["ProcessName"].ToString()));

                row.Append(Cell(dr["Auditor"].ToString()));

                row.Append(Cell(dr["Auditee"].ToString()));

                row.Append(Cell(dr["ClauseReference"].ToString()));

                row.Append(Cell(dr["Remarks"].ToString()));

                table.Append(row);
            }
        }

        private TableCell Cell(string value)
        {
            return new TableCell(
                new Paragraph(
                    new Run(
                        new Text(value))));
        }
    }
}