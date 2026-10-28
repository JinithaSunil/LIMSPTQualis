using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace LIMS.Models
{
    public class LSSM_S2_AttendanceRegisterGenerator
    {
        public string Generate(DataSet ds)
        {
            if (ds == null || ds.Tables.Count < 2)
                throw new Exception("Attendance data not found.");

            DataRow header = ds.Tables[0].Rows[0];

            string template = HttpContext.Current.Server.MapPath(
                "~/LSSM/Templates/AttendanceRegister.docx");

            if (!File.Exists(template))
                throw new Exception("Attendance template not found.");

            string fileName =
                "Attendance_" +
                header["PlanNo"].ToString().Replace("/", "-") +
                ".docx";

            string output = HttpContext.Current.Server.MapPath(
                "~/LSSM/Reports/" + fileName);

            File.Copy(template, output, true);

            using (WordprocessingDocument word =
                WordprocessingDocument.Open(output, true))
            {
                Replace(word, "{Client}", header["CompanyName"].ToString());

                Replace(word, "{AuditType}", header["AuditType"].ToString());

                Replace(word, "{Standard}",
                    header["StandardCode"].ToString());

                Replace(word, "{Date}",
                    Convert.ToDateTime(header["AuditDate"])
                    .ToString("dd-MMM-yyyy"));

                Replace(word, "{Time}",
                    header["AuditTime"].ToString());

                FillAttendanceTable(word, ds.Tables[1]);

                word.MainDocumentPart.Document.Save();
            }

            return "~/LSSM/Reports/" + fileName;
        }

        private void Replace(
            WordprocessingDocument word,
            string search,
            string replace)
        {
            foreach (Text txt in word.MainDocumentPart
                                    .Document
                                    .Descendants<Text>())
            {
                if (txt.Text.Contains(search))
                    txt.Text = txt.Text.Replace(search, replace);
            }
        }

        private void FillAttendanceTable(
            WordprocessingDocument word,
            DataTable dt)
        {
            Table table =
                word.MainDocumentPart.Document.Body
                .Descendants<Table>()
                .Last();

            int sl = 1;

            foreach (DataRow dr in dt.Rows)
            {
                TableRow row = new TableRow();

                row.Append(Cell(sl.ToString()));

                row.Append(Cell(dr["EmployeeName"].ToString()));

                row.Append(Cell(dr["Department"].ToString()));

                row.Append(Cell(dr["OpeningSignature"].ToString()));

                row.Append(Cell(dr["ClosingSignature"].ToString()));

                table.Append(row);

                sl++;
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