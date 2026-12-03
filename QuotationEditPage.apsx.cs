using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class QuotationEditPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected string FormatItemDescription(object value)
        {
            if (value == null || value == DBNull.Value)
                return "";

            string description = HttpUtility.HtmlEncode(value.ToString());

            // Convert encoded BR tags into actual HTML line breaks
            description = Regex.Replace(
                description,
                @"&lt;br\s*/?&gt;",
                "<br/>",
                RegexOptions.IgnoreCase
            );

            return description;
        }
    }
}