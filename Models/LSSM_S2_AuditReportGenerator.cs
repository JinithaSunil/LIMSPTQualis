using System;
using System.Data;
using System.IO;
using System.Web;
using DocumentFormat.OpenXml.Packaging;

namespace LIMS.Models
{
    public class LSSM_S2_AuditReportGenerator
    {
        public string Generate(DataSet ds)
        {
            if (ds == null || ds.Tables.Count == 0)
                throw new Exception("Audit report data not found.");

            DataRow header = ds.Tables[0].Rows[0];

            string template = HttpContext.Current.Server.MapPath(
                "~/LSSM/Templates/Stage2AuditReport.docx");

            if (!File.Exists(template))
                throw new Exception("Audit Report template not found.");

            string fileName =
                "Stage2AuditReport_" +
                header["ReportNo"].ToString().Replace("/", "-") +
                ".docx";

            string output = HttpContext.Current.Server.MapPath(
                "~/LSSM/Reports/" + fileName);

            File.Copy(template, output, true);

            using (WordprocessingDocument word =
                WordprocessingDocument.Open(output, true))
            {
                ReplaceHeader(word, header);

                if (ds.Tables.Count > 1)
                    FillFindings(word, ds.Tables[1]);

                if (ds.Tables.Count > 2)
                    FillClauseAssessment(word, ds.Tables[2]);

                if (ds.Tables.Count > 3)
                    FillAnnexures(word, ds.Tables[3]);

                if (ds.Tables.Count > 4)
                    FillCorrectiveActions(word, ds.Tables[4]);

                word.MainDocumentPart.Document.Save();
            }

            return "~/LSSM/Reports/" + fileName;
        }
        private void ReplaceHeader(
    WordprocessingDocument word,
    DataRow dr)
        {
            Replace(word, "{ReportNo}", dr["ReportNo"].ToString());

            Replace(word, "{PlanNo}", dr["PlanNo"].ToString());

            Replace(word, "{AssignmentNo}", dr["AssignmentNo"].ToString());

            Replace(word, "{CustomerName}", dr["CustomerName"].ToString());

            Replace(word, "{Address}", dr["Address"].ToString());

            Replace(word, "{Standard}", dr["StandardCode"].ToString());

            Replace(word, "{AuditDate}", dr["AuditDate"].ToString());

            Replace(word, "{AuditObjective}", dr["AuditObjective"].ToString());

            Replace(word, "{AuditSummary}", dr["AuditSummary"].ToString());

            Replace(word, "{AuditConclusion}", dr["AuditConclusion"].ToString());

            Replace(word, "{Recommendation}", dr["Recommendation"].ToString());

            Replace(word, "{Remarks}", dr["Remarks"].ToString());

            Replace(word, "{MajorNC}", dr["MajorNC"].ToString());

            Replace(word, "{MinorNC}", dr["MinorNC"].ToString());

            Replace(word, "{Observation}", dr["Observation"].ToString());

            Replace(word, "{OFI}", dr["OFI"].ToString());
        }
        private void Replace(
    WordprocessingDocument word,
    string search,
    string replace)
        {
            foreach (var text in word.MainDocumentPart
                                     .Document
                                     .Descendants<DocumentFormat.OpenXml.Wordprocessing.Text>())
            {
                if (text.Text.Contains(search))
                    text.Text = text.Text.Replace(search, replace);
            }
        }
        private void FillFindings(
    WordprocessingDocument word,
    DataTable dt)
        {
            // Clone template finding row

            // Replace

            // {Clause}

            // {Requirement}

            // {Finding}

            // {Category}

            // {Evidence}
        }
        private void FillClauseAssessment(
    WordprocessingDocument word,
    DataTable dt)
        {
            // Clone clause row

            // Replace

            // {ClauseNo}

            // {ClauseTitle}

            // {Status}

            // {Evidence}

            // {Remarks}
        }
        private void FillAnnexures(
    WordprocessingDocument word,
    DataTable dt)
        {
            // Populate Annexure table
        }
        private void FillCorrectiveActions(
    WordprocessingDocument word,
    DataTable dt)
        {
            // Populate CAR Verification table
        }
    }
}