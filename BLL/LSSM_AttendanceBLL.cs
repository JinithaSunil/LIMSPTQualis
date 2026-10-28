using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using LIMS.DAL;
using LIMS.Models;

namespace LIMS.BLL
{
    public class LSSM_AttendanceBLL
    {
        private readonly LSSM_AttendanceDAL dal = new LSSM_AttendanceDAL();

        public DataTable GetPlans(int stage) { return dal.GetPlans(stage); }
        public DataSet Load(int planID) { return dal.Load(planID); }

        /// <summary>Validates and saves. Throws ApplicationException with a user-friendly message.</summary>
        public int Save(LSSM_Attendance_Class a)
        {
            if (a.PlanID <= 0)
                throw new ApplicationException("Please select an audit plan.");

            // ignore empty rows
            a.Rows = a.Rows.Where(r => !string.IsNullOrWhiteSpace(r.EmployeeName)).ToList();
            if (a.Rows.Count == 0)
                throw new ApplicationException("Please add at least one attendee.");

            try { return dal.Save(a); }
            catch (SqlException ex)
            {
                if (ex.Number == 50000) throw new ApplicationException(ex.Message);
                throw;
            }
        }
    }
}