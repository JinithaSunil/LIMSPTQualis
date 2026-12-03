using PuppeteerSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class WhatsApp : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

       
        protected void btnSendInvoiceWhatsApp_Click(object sender, EventArgs e)
        {
            int invoiceID = 3209;// Convert.ToInt32(hdnInvoiceID.Value);

            // Generate invoice URL
            string invoiceUrl = "http://barodaayurbhavan.rni-solutions.com:8304/generateInvoice.aspx?ID="
                               + invoiceID;

            // Customer mobile number (include country code)
            string mobileNumber = "917022072148";

            string message = "Dear Customer,\n\n" +
                             "Please find your invoice using the link below:\n\n" +
                             invoiceUrl +
                             "\n\nThank you.";

            string whatsappUrl = "https://wa.me/" + mobileNumber +
                                 "?text=" + Server.UrlEncode(message);

            ScriptManager.RegisterStartupScript(
                this,
                this.GetType(),
                "OpenWhatsApp",
                "window.open('" + whatsappUrl + "', '_blank');",
                true
            );
        }

    }
}