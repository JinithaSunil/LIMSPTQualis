
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace LIMS
{
    public partial class AssetBarcode : Page
    {
        private readonly string conStr =
            ConfigurationManager.ConnectionStrings["CM"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindAssets();
            }
        }

        private void BindAssets(string search = "")
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT
                        AssetID,
                        AssetCode,
                        AssetName
                    FROM AssetMaster
                    WHERE IsActive = 1
                      AND (
                            @Search = ''
                            OR AssetCode LIKE '%' + @Search + '%'
                            OR AssetName LIKE '%' + @Search + '%'
                          )
                    ORDER BY AssetCode", con))
                {
                    cmd.Parameters.Add("@Search", SqlDbType.VarChar, 150).Value =
                        search.Trim();

                    DataTable dt = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }

                    rptAssets.DataSource = dt;
                    rptAssets.DataBind();

                    lblCount.Text = "Total Assets: " + dt.Rows.Count;

                    lblMessage.Text = dt.Rows.Count == 0
                        ? "No assets found."
                        : "";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading assets: " + ex.Message;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindAssets(txtSearch.Text);
        }

        protected void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            BindAssets();
        }
    }
}
