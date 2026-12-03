using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using LIMS.DAL;
using LIMS.Models;

namespace LIMS.BLL
{
    public class LSSM_VerificationBLL
    {
        private readonly LSSM_VerificationDAL dal = new LSSM_VerificationDAL();

        public DataTable GetPlans() { return dal.GetPlans(); }
        public DataTable GetAuditors() { return dal.GetAuditors(); }
        public DataSet Load(int planID) { return dal.Load(planID); }

        /// <summary>Validates and saves. Throws ApplicationException with a user-friendly message.</summary>
        public int Save(LSSM_Verification_Class v)
        {
            if (v.PlanID <= 0)
                throw new ApplicationException("Please select an audit plan.");
            if (v.VerifiedBy <= 0)
                throw new ApplicationException("Please select the lead auditor.");
            if (v.Items.Count == 0)
                throw new ApplicationException("There are no findings to verify.");

            if (v.Status == "Approved")
            {
                if (string.IsNullOrWhiteSpace(v.Decision))
                    throw new ApplicationException("Please select the overall decision.");

                foreach (LSSM_VerificationItem_Class i in v.Items)
                {
                    if (string.IsNullOrWhiteSpace(i.CorrectiveAction))
                        throw new ApplicationException("Finding " + i.ItemNo + ": please enter the corrective action.");
                    if (!i.VerificationDate.HasValue)
                        throw new ApplicationException("Finding " + i.ItemNo + ": please enter the verification date.");
                }

                if (v.Decision == "AllClosed" && v.Items.Any(i => i.VerificationStatus != "Accepted"))
                    throw new ApplicationException("All findings must be Accepted to choose \"All Findings Closed\".");
            }

            try { return dal.Save(v); }
            catch (SqlException ex)
            {
                if (ex.Number == 50000) throw new ApplicationException(ex.Message);
                throw;
            }
        }
    }
}
