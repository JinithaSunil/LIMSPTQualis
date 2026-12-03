using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class LSPro_ApplicationList : Page
    {
        private string ConnectionString { get { return ConfigurationManager.ConnectionStrings["CM"].ConnectionString; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) BindApplications();
        }

        private void BindApplications()
        {
            // Create LS.usp_Application_List with these parameters and output columns.
            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand("usp_LSPro_Application_List", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ApplicationNo", SqlDbType.VarChar, 30).Value = string.IsNullOrWhiteSpace(txtApplicationNo.Text) ? (object)DBNull.Value : txtApplicationNo.Text.Trim();
                cmd.Parameters.Add("@CompanyName", SqlDbType.VarChar, 150).Value = string.IsNullOrWhiteSpace(txtCompany.Text) ? (object)DBNull.Value : txtCompany.Text.Trim();
                cmd.Parameters.Add("@StatusName", SqlDbType.VarChar, 50).Value = string.IsNullOrWhiteSpace(ddlStatus.SelectedValue) ? (object)DBNull.Value : ddlStatus.SelectedValue;
                cmd.Parameters.Add("@FromDate", SqlDbType.Date).Value = string.IsNullOrWhiteSpace(txtFromDate.Text) ? (object)DBNull.Value : DateTime.Parse(txtFromDate.Text);
                cmd.Parameters.Add("@ToDate", SqlDbType.Date).Value = string.IsNullOrWhiteSpace(txtToDate.Text) ? (object)DBNull.Value : DateTime.Parse(txtToDate.Text);
                DataTable dt = new DataTable();
                using (SqlDataAdapter da = new SqlDataAdapter(cmd)) da.Fill(dt);
                gvApplications.DataSource = dt;
                gvApplications.DataBind();
                lblRecordCount.Text = dt.Rows.Count + " record(s)";
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e) { BindApplications(); }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtApplicationNo.Text = txtCompany.Text = txtFromDate.Text = txtToDate.Text = "";
            ddlStatus.SelectedIndex = 0;
            BindApplications();
        }

        protected void gvApplications_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "OpenApplication")
                Response.Redirect("LSPro_ApplicationEntry.aspx?id=" + Server.UrlEncode(Convert.ToString(e.CommandArgument)));
        }
    }
}
