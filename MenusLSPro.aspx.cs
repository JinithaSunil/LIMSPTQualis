using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
	public partial class MenusLSPro : System.Web.UI.Page
	{
		DAL.CM _cm = new DAL.CM();
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!IsPostBack)
			{
				BindMenu();
			}
		}
		protected void BindMenu()
		{
			DataTable dt = new DataTable();
			string statusID = ""; int count = 0;
			dt=_cm.GetLSProApplicationStatus();
			if (dt.Rows.Count > 0)
			{
                spnAll.InnerHtml = dt.Rows[0]["TotalCount"].ToString();
                spnAll.Attributes.Add("class","count-pill");
                foreach (DataRow dr in dt.Rows)
				{
					statusID = dr["ApplicationStatusID"].ToString();
					count = Convert.ToInt32(dr["TotalApplications"].ToString());
                    switch (statusID)
                    {
                        case "16"://New Application
							if (count > 0)
							{
                                spnVerification.InnerHtml = count.ToString();
                                spnVerification.Attributes.Add("class", "count-pill");
                            }                            
                            break;
                      
                        case "20"://S1-Audit Plan
                            if (count > 0)
                            {
                                spnS1AuditPlan.InnerHtml = count.ToString();
                                spnS1AuditPlan.Attributes.Add("class", "count-pill");
                            }
                            break;
                        case "21"://S1-Attendance Register
                            if (count > 0)
                            {
                                spnS1Register.InnerHtml = count.ToString();
                                spnS1Register.Attributes.Add("class", "count-pill");
                            }
                            break;
                        case "22"://S1-Declaration
                            if (count > 0)
                            {
                                spnS1Declaration.InnerHtml = count.ToString();
                                spnS1Declaration.Attributes.Add("class", "count-pill");
                            }
                            break;                      
                        case "26"://S2-Audit Plan
                            if (count > 0)
                            {
                                spnS1AuditPlan.InnerHtml = count.ToString();
                                spnS1AuditPlan.Attributes.Add("class", "count-pill");
                            }
                            break;
                        case "27"://S2-Attendance Register
                            if (count > 0)
                            {
                                spnS2Register.InnerHtml = count.ToString();
                                spnS2Register.Attributes.Add("class", "count-pill");
                            }
                            break;
                       
                        default: 
							break;
                    }
                }
                
				
				
            }
			else
			{
				spnAll.InnerHtml = "0";
            }
        }
	}
}