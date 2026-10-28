using System;
using System.Collections.Generic;

namespace LIMS.Models
{
    /// <summary>Attendance register of ONE audit plan (Stage I or Stage II).</summary>
    public class LSSM_Attendance_Class
    {
        public int PlanID { get; set; }
        public DateTime AttendanceDate { get; set; }
        public string AuditTime { get; set; }
        public string Status { get; set; }
        public int CreatedBy { get; set; }

        public List<LSSM_AttendanceRow_Class> Rows { get; set; }
            = new List<LSSM_AttendanceRow_Class>();
    }

    public class LSSM_AttendanceRow_Class
    {
        public string EmployeeName { get; set; }
        public string Department { get; set; }
    }
}