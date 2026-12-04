using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class LSPRO_ApplicationListShow : System.Web.UI.Page
    {
        DAL.CM _cm = new DAL.CM();
        private const int PageSize = 10;

        // Keep total in ViewState so RowCommand / pager can reuse it
        private int TotalRecords
        {
            get { return ViewState["TotalRecords"] == null ? 0 : (int)ViewState["TotalRecords"]; }
            set { ViewState["TotalRecords"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                gvApplications.PageSize = PageSize;
                gvApplications.PageIndex = 0;
                BindApplications();
            }
        }
                
        protected void BindApplications()
        {
            // ---- read filters ----
            int? statusId = null;
            if (!string.IsNullOrEmpty(Request.QueryString["t"]))
            {
                int temp;
                if (int.TryParse(Request.QueryString["t"], out temp))
                    statusId = temp;
            }

            string searchText = txtApplicationNo.Text.Trim();

            DateTime? fromDate = null, toDate = null;
            DateTime tempDate;
            if (DateTime.TryParse(txtFromDate.Text, out tempDate)) fromDate = tempDate;
            if (DateTime.TryParse(txtToDate.Text, out tempDate)) toDate = tempDate;

            // ---- fetch page ----
            int totalRecords;
            DataTable dt = _cm.GetLSProApplicationsPaged(statusId, searchText, fromDate, toDate, gvApplications.PageIndex, PageSize, out totalRecords);
            TotalRecords = totalRecords;

            // ---- custom paging wiring ----
            gvApplications.VirtualItemCount = totalRecords;
            gvApplications.DataSource = dt;
            gvApplications.DataBind();

            UpdatePagerSummary();
        }

        private void UpdatePagerSummary()
        {
            if (TotalRecords == 0)
            {
                lblPagerSummary.Text = "No records found.";
                return;
            }

            int start = gvApplications.PageIndex * PageSize + 1;
            int end = Math.Min((gvApplications.PageIndex + 1) * PageSize, TotalRecords);

            lblPagerSummary.Text =
                string.Format("Showing {0}&ndash;{1} of {2} records", start, end, TotalRecords);
        }

        // ============ SEARCH ============ //
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            DateTime from, to;
            if (DateTime.TryParse(txtFromDate.Text, out from) &&
                DateTime.TryParse(txtToDate.Text, out to) && from > to)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "dateErr", "alert('From Date cannot be greater than To Date.');", true);
                return;
            }

            // reset to first page when filters change
            gvApplications.PageIndex = 0;
            BindApplications();
        }

        // ============ RESET ============ //
        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtApplicationNo.Text = "";
            txtFromDate.Text = "";
            txtToDate.Text = "";

            gvApplications.PageIndex = 0;
            BindApplications();
        }

        // ============ PAGING ============ //
        protected void gvApplications_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvApplications.PageIndex = e.NewPageIndex;
            BindApplications();
        }

        // ============ ROW COMMAND ("Next") ============ //
        protected void gvApplications_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Next") return;

            int rowIndex = Convert.ToInt32(e.CommandArgument);
            GridViewRow row = gvApplications.Rows[rowIndex];

            int applicationID = Convert.ToInt32(gvApplications.DataKeys[rowIndex].Values["ApplicationID"]);
            int applicationStatusID = Convert.ToInt32(gvApplications.DataKeys[rowIndex].Values["ApplicationStatusID"]);

            string pageUrl;
            switch (applicationStatusID)
            {
                case 1:
                    pageUrl = "";
                    break;
                default:
                    pageUrl = "MenusLSPro.aspx";
                    break;
            }

            string targetUrl = string.Format("{0}?id={1}", pageUrl, applicationID);
            string script = "window.open('" + targetUrl.Replace("'", "\\'") + "', '_blank');";
            ScriptManager.RegisterStartupScript(this, GetType(), "OpenNewTab", script, true);
        }


    }
}

