using LIMS.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class CRF : System.Web.UI.MasterPage
    {
        DAL.CM _cm = new DAL.CM();
        public decimal TimeDifference { get; private set; }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["TimeDifference"] == null)
                {
                    int organizationID = Convert.ToInt32(
                        Session["OrganizationID"]);

                    TimeDifference = _cm.GetTimeDifference(organizationID);

                    Session["TimeDifference"] = TimeDifference;
                }
                else
                {
                    TimeDifference = Convert.ToDecimal(
                        Session["TimeDifference"]);
                }
                CM.TimeDifference = Convert.ToDecimal(Session["TimeDifference"]);
            }
        }
    }
}