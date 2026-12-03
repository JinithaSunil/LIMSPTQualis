using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using LIMS.DAL;
using LIMS.Models;

namespace LIMS.BLL
{
    public class LSSM_DeclarationBLL
    {
        private readonly LSSM_DeclarationDAL dal = new LSSM_DeclarationDAL();

        public DataTable GetPlans(int stage) { return dal.GetPlans(stage); }
        public DataSet Load(int planID) { return dal.Load(planID); }

        /// <summary>Validates and saves. Throws ApplicationException with a user-friendly message.</summary>
        public void Save(LSSM_Declaration_Class d)
        {
            if (d.PlanID <= 0)
                throw new ApplicationException("Please select an audit plan.");
            if (d.Rows.Count == 0)
                throw new ApplicationException("The assignment has no team members.");
            if (d.Rows.GroupBy(r => r.EmployeeID).Any(g => g.Count() > 1))
                throw new ApplicationException("The same employee appears more than once.");

            try { dal.Save(d); }
            catch (SqlException ex)
            {
                if (ex.Number == 50000) throw new ApplicationException(ex.Message);
                throw;
            }
        }
    }
}
