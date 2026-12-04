using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class MenusLSPro : System.Web.UI.Page
    {
        DAL.CM _cm = new DAL.CM();

        private int AppId
        {
            get
            {
                int id;
                return int.TryParse(Request.QueryString["id"], out id) ? id : 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (AppId <= 0)
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('ApplicationId is missing in the URL!');</script>");
                    return;
                }

                //  Rewrite every menu link in one pass
                AppendAppIdToAllLinks(this, AppId);
            }
        }

        private void AppendAppIdToAllLinks(Control root, int appId)
        {
            foreach (Control c in root.Controls)
            {
                if (c is HtmlAnchor a
                    && a.Attributes["class"] != null
                    && a.Attributes["class"].Split(' ').Contains("menu-link"))
                {
                    string href = a.HRef;

                    if (!string.IsNullOrWhiteSpace(href) && href != "#")
                    {
                        string sep = href.Contains("?") ? "&" : "?";
                        a.HRef = $"{href}{sep}ApplicationId={appId}";
                    }
                }
                else if (c.HasControls())
                {
                    AppendAppIdToAllLinks(c, appId);
                }
            }
        }



    }
}