using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class PurchaseTracking : System.Web.UI.Page
    {
        DAL.CM _cm = new DAL.CM();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int prID;

                if (int.TryParse(Request.QueryString["PRID"], out prID))
                {
                    LoadPurchaseTracking(prID);
                }
            }
        }
        private void LoadPurchaseTracking(int prID)
        {
            DataTable dt = _cm.GetPRTrackingDetails(prID);

            // First create calculated columns
            _cm.PrepareTrackingColumns(dt);

            // Then populate their values
            foreach (DataRow row in dt.Rows)
            {
                _cm.SetTrackingStatus(row);
            }

            rptPRItems.DataSource = dt;
            rptPRItems.DataBind();
        }
        protected void rptPRItems_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item ||
                e.Item.ItemType == ListItemType.AlternatingItem)
            {
                object enquiryValue = DataBinder.Eval(e.Item.DataItem, "EnquiryID");

                int enquiryID = (enquiryValue == DBNull.Value || enquiryValue == null)
                    ? 0
                    : Convert.ToInt32(enquiryValue);

                Repeater rptVendorQuotations =
                    (Repeater)e.Item.FindControl("rptVendorQuotations");

                if (enquiryID > 0)
                {
                    rptVendorQuotations.DataSource = _cm.GeEnquiryVendorQuotation(enquiryID);
                    rptVendorQuotations.DataBind();
                }
                else
                {
                    rptVendorQuotations.DataSource = null;
                    rptVendorQuotations.DataBind();
                }
            }
        }
        protected string GetGRNUrl(object inwardID)
        {
            if (inwardID == null || inwardID == DBNull.Value)
                return "#";
            string InwardID = inwardID.ToString();

            string encodedEventID = _cm.Encode(InwardID);

            return "generategrn.aspx?ID=" +
                   Server.UrlEncode(encodedEventID);
        }
    }
}