using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
	public partial class MenusLSSM : System.Web.UI.Page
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
			dt=_cm.GetLSSMApplicationStatus();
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
                        case "17"://Application Verified
							if (count > 0)
							{
								spnServiceReview.InnerHtml = count.ToString();
                                spnServiceReview.Attributes.Add("class", "count-pill");
                            }
                            break;
                        case "18"://Service Aggreement
                            if (count > 0)
                            {
                                spnServiceReview.InnerHtml = count.ToString();
                                spnServiceReview.Attributes.Add("class", "count-pill");
                            }
                            break;
                        case "19"://S1-Audit Assignment
                            if (count > 0)
                            {
                                spnS1AuditAssignment.InnerHtml = count.ToString();
                                spnS1AuditAssignment.Attributes.Add("class", "count-pill");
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
                        case "23"://S1-Audit Report
                            if (count > 0)
                            {
                                spnS1AuditReport.InnerHtml = count.ToString();
                                spnS1AuditReport.Attributes.Add("class", "count-pill");
                            }
                            break;
                        case "24"://S1-Verification
                            if (count > 0)
                            {
                                spnS1AuditFindings.InnerHtml = count.ToString();
                                spnS1AuditFindings.Attributes.Add("class", "count-pill");
                            }
                            break;
                        case "25"://S2-Audit Assignment
                            if (count > 0)
                            {
                                spnS1AuditAssignment.InnerHtml = count.ToString();
                                spnS1AuditAssignment.Attributes.Add("class", "count-pill");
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
                        case "28"://S2-Declaration
                            if (count > 0)
                            {
                                spnS2Declaration.InnerHtml = count.ToString();
                                spnS2Declaration.Attributes.Add("class", "count-pill");
                            }
                            break;
                        case "29"://S2-Audit Report
                            if (count > 0)
                            {
                                spnS2AuditReport.InnerHtml = count.ToString();
                                spnS2AuditReport.Attributes.Add("class", "count-pill");
                            }
                            break;
                        case "30"://S2-Corrective Action Report
                            if (count > 0)
                            {
                                spnS2CAR.InnerHtml = count.ToString();
                                spnS2CAR.Attributes.Add("class", "count-pill");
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