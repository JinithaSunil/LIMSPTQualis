using System;
using System.Data;
using System.Data.SqlClient;
using LIMS.DAL;
using LIMS.Models;

namespace LIMS.BLL
{
    public class LSSM_AuditPlanBLL
    {
        private readonly LSSM_AuditPlanDAL dal = new LSSM_AuditPlanDAL();

        public DataTable GetAuditors() { return dal.GetAuditors(); }
        public DataTable GetAssignments(int stage) { return dal.GetAssignments(stage); }
        public DataSet LoadAssignment(int assignmentID) { return dal.LoadAssignment(assignmentID); }
        public DataSet LoadPlan(int planID) { return dal.LoadPlan(planID); }
        public string GenerateNo(DateTime d) { return dal.GenerateNo(d); }

        /// <summary>Validates and saves. Throws ApplicationException with a user-friendly message.</summary>
        public int Save(LSSM_AuditPlan_Class p)
        {
            if (p.AuditStage != 1 && p.AuditStage != 2 && p.AuditStage != 6)
                throw new ApplicationException("Invalid audit stage.");
            if (p.AssignmentID <= 0)
                throw new ApplicationException("Please select an assignment.");
            if (p.AuditDuration <= 0)
                throw new ApplicationException("Please enter the audit duration (mandays).");
            if (string.IsNullOrWhiteSpace(p.AuditObjective))
                throw new ApplicationException("Please enter the audit objectives.");
            if (p.PreparedBy <= 0)
                throw new ApplicationException("Please select who prepared the plan.");
            if (p.Schedule.Count == 0)
                throw new ApplicationException("Please add at least one schedule row.");

            foreach (LSSM_AuditPlanSchedule_Class r in p.Schedule)
                if (r.ToTime.HasValue && r.ToTime.Value < r.FromTime)
                    throw new ApplicationException("End time cannot be before start time (" + r.AuditDate.ToString("dd-MM-yyyy") + ").");

            try { return dal.Save(p); }
            catch (SqlException ex)
            {
                if (ex.Number == 50000) throw new ApplicationException(ex.Message);
                throw;
            }
        }
    }

    public static class LSSM_PlanFormat
    {
        public const int HoursPerDay = 8;

        /// <summary>"Sertifikasi Awal – Stage 1"</summary>
        public static string TipeAudit(int stage, string certificationType)
        {
            if (stage == 6) return LSSM_LetterFormat.TipeSertifikasi(6, certificationType);
            string t = certificationType == "Initial" ? "Sertifikasi Awal" : certificationType;
            return t + " – Stage " + stage;
        }

        /// <summary>"Tri Nuryanti DK" -> "TN", "Margono" -> "M"</summary>
        public static string Initials(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "";
            string[] w = name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string s = "";
            for (int i = 0; i < w.Length && i < 2; i++) s += char.ToUpper(w[i][0]);
            return s;
        }
    }
}