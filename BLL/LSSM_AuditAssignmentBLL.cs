using System;
using System.Data;
using System.Globalization;
using System.Linq;
using LIMS.DAL;
using LIMS.Models;

namespace LIMS.BLL
{
    public class LSSM_AuditAssignmentBLL
    {
        private readonly LSSM_AuditAssignmentDAL dal = new LSSM_AuditAssignmentDAL();

        public DataTable GetStage1Reports() { return dal.GetStage1Reports(); }

        public DataTable GetStage1ReportDetails(int reportID) { return dal.GetStage1ReportDetails(reportID); }

        public DataTable GetAuditors() { return dal.GetAuditors(); }
        public DataTable GetApplication(int applicationId) { return dal.GetApplication(applicationId); }

        public DataTable GetCustomerByEnquiry(int enquiryId) { return dal.GetCustomerByEnquiry(enquiryId); }

        public int GetAssignmentIdByApplication(int applicationId, int stage)
        {
            DataTable dt = dal.GetAssignmentIdByApplication(applicationId, stage);
            return dt.Rows.Count == 0 ? 0 : Convert.ToInt32(dt.Rows[0][0]);
        }
        public string GenerateAssignmentNo(DateTime assignmentDate)
        {
            return dal.GenerateAssignmentNo(assignmentDate);
        }

        /// <summary>Validates and saves. Throws ApplicationException with a user-friendly message.</summary>
        public int Save(LSSM_AuditAssignment_Class obj)
        {
            if (obj.AuditStage != 1 && obj.AuditStage != 2 && obj.AuditStage != 6)
                throw new ApplicationException("Invalid audit stage.");

            if (obj.AuditEndDate < obj.AuditStartDate)
                throw new ApplicationException("Audit end date cannot be before the start date.");

            // ignore empty rows
            obj.Members = obj.Members.Where(m => m.EmployeeID > 0).ToList();

            if (obj.Members.Count == 0)
                throw new ApplicationException("Please add at least one audit team member.");

            if (obj.Members.GroupBy(m => m.EmployeeID).Any(g => g.Count() > 1))
                throw new ApplicationException("The same employee is selected more than once.");

            if (obj.Members.Count(m => m.Role == "Lead Auditor") != 1)
                throw new ApplicationException("The team must have exactly one Lead Auditor.");

            return dal.Save(obj);
        }

        public DataSet LoadAssignment(int assignmentID) { return dal.LoadAssignment(assignmentID); }

        public string GenerateAssignmentLetter(int assignmentID)
        {
            return dal.GenerateAssignmentLetter(assignmentID);
        }
    }

    /// <summary>Helpers for the Surat Tugas format (use them in the generator).</summary>
    public static class LSSM_LetterFormat
    {
        private static readonly CultureInfo Id = new CultureInfo("id-ID");

        /// <summary>19 Agustus 2024</summary>
        public static string Tanggal(DateTime d)
        {
            return d.ToString("d MMMM yyyy", Id);
        }

        /// <summary>Single day: "26 Agustus 2024". Range: "11-13 September 2024".</summary>
        public static string TanggalPenugasan(DateTime start, DateTime end)
        {
            if (start.Date == end.Date) return Tanggal(start);
            if (start.Month == end.Month && start.Year == end.Year)
                return start.Day + "-" + end.Day + " " + end.ToString("MMMM yyyy", Id);
            return Tanggal(start) + " - " + Tanggal(end);
        }

        /// <summary>Stage 1: "Sertifikasi Awal – Stage 1", Stage 2: "Stage 2"</summary>
        public static string TipeSertifikasi(int stage, string certificationType)
        {
            if (stage == 1)
                return (certificationType == "Initial" ? "Sertifikasi Awal" : certificationType) + " – Stage 1";
            if (stage == 6)
                return certificationType == "Surveillance + Scope Extension"
                    ? "Survailen dan Perluasan Ruang Lingkup"
                    : "Survailen";
            return "Stage 2";
        }

        /// <summary>"ISO 9001:2015" -> "SNI ISO 9001:2015"</summary>
        public static string StandarAcuan(string standardCode)
        {
            return "SNI " + standardCode;
        }

    }
}