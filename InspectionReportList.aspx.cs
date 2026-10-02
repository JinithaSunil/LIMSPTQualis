using System;
using LIMS.DAL;

namespace LIMS
{
    public partial class InspectionReportList : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        private void BindGrid()
        {
            int organizationId = Session["OrganizationID"] != null ? Convert.ToInt32(Session["OrganizationID"]) : 0;

            IAT objIAT = new IAT();
            gvInspectionReportList.DataSource = objIAT.GetInspectionReportList(
                organizationId,
                txtSearch.Text.Trim(),
                txtSearchText.Text.Trim(),
                ddlConclusionFilter.SelectedValue);
            gvInspectionReportList.DataBind();
        }

        protected void ddlConclusionFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGrid();
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            BindGrid();
        }

        protected void txtSearchText_TextChanged(object sender, EventArgs e)
        {
            BindGrid();
        }

        protected void imgSearch_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            BindGrid();
        }
    }
}
