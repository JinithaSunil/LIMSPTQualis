using System;
using System.Collections.Generic;

namespace LIMS.Models
{
    /// <summary>Declarations of ONE plan: one row per assignment member.</summary>
    public class LSSM_Declaration_Class
    {
        public int PlanID { get; set; }
        public int CreatedBy { get; set; }

        public List<LSSM_DeclarationRow_Class> Rows { get; set; }
            = new List<LSSM_DeclarationRow_Class>();
    }

    public class LSSM_DeclarationRow_Class
    {
        public int EmployeeID { get; set; }
        public string TeamRole { get; set; }
        public int SequenceNo { get; set; }
        public DateTime DeclarationDate { get; set; }
    }
}
