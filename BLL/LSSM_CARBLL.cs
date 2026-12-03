using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using LIMS.DAL;
using LIMS.Models;

namespace LIMS.BLL
{
    public class LSSM_CARBLL
    {
        private readonly LSSM_CARDAL dal = new LSSM_CARDAL();

        public DataTable GetPlans() { return dal.GetPlans(); }
        public string GenerateNo(DateTime d) { return dal.GenerateNo(d); }
        public DataSet Load(int planID) { return dal.Load(planID); }

        /// <summary>Validates and saves. Throws ApplicationException with a user-friendly message.</summary>
        public int Save(LSSM_CAR_Class c)
        {
            if (c.PlanID <= 0)
                throw new ApplicationException("Please select an audit plan.");

            foreach (LSSM_CARItem_Class i in c.Items)
            {
                if (i.Category != "Major" && i.Category != "Minor")
                    throw new ApplicationException("Non-conformity " + i.ItemNo + ": select Major or Minor.");
                if (string.IsNullOrWhiteSpace(i.Finding))
                    throw new ApplicationException("Non-conformity " + i.ItemNo + ": please enter the description.");
            }
            foreach (LSSM_CARObservation_Class o in c.Observations)
                if (string.IsNullOrWhiteSpace(o.Observation))
                    throw new ApplicationException("Observation " + o.ObsNo + ": please enter the finding.");

            if (c.Status == "Completed")
            {
                foreach (LSSM_CARItem_Class i in c.Items)
                    if (string.IsNullOrWhiteSpace(i.ClauseNo) || string.IsNullOrWhiteSpace(i.RootCause) ||
                        string.IsNullOrWhiteSpace(i.Correction) || string.IsNullOrWhiteSpace(i.CorrectiveAction))
                        throw new ApplicationException("Non-conformity " + i.ItemNo + ": clause, root cause, correction and corrective action are required.");

                int major = c.Items.Count(i => i.Category == "Major");
                int minor = c.Items.Count(i => i.Category == "Minor");

                if (c.ExpectedMajor >= 0 && major != c.ExpectedMajor)
                    throw new ApplicationException("The Summary Audit reports " + c.ExpectedMajor + " major, but " + major + " are listed.");
                if (c.ExpectedMinor >= 0 && minor != c.ExpectedMinor)
                    throw new ApplicationException("The Summary Audit reports " + c.ExpectedMinor + " minor, but " + minor + " are listed.");
                if (c.ExpectedObservation >= 0 && c.Observations.Count != c.ExpectedObservation)
                    throw new ApplicationException("The Summary Audit reports " + c.ExpectedObservation + " observations, but " + c.Observations.Count + " are listed.");
            }

            try { return dal.Save(c); }
            catch (SqlException ex)
            {
                if (ex.Number == 50000) throw new ApplicationException(ex.Message);
                throw;
            }
        }
    }
}
