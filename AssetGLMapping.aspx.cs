
using Irony;
using LIMS;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class AssetGLMapping : Page
    {
        private readonly string conString =
            ConfigurationManager.ConnectionStrings["CM"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindAssetCategories();
                BindAssetGLMapping();
            }
        }

        // =====================================
        // BIND ASSET CATEGORY DROPDOWN
        // =====================================
        private void BindAssetCategories()
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                string query = @"
                    SELECT AssetCategoryID, CategoryCode + ' - ' + CategoryName AS CategoryName
                    FROM AssetCategory
                    WHERE IsActive = 1
                    ORDER BY CategoryName;";

                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlAssetCategory.DataSource = dt;
                    ddlAssetCategory.DataTextField = "CategoryName";
                    ddlAssetCategory.DataValueField = "AssetCategoryID";
                    ddlAssetCategory.DataBind();
                }
            }

            ddlAssetCategory.Items.Insert(
                0, new ListItem("-- Select Category --", ""));
        }

        // =====================================
        // BIND GL MAPPING GRID
        // =====================================
        private void BindAssetGLMapping()
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                string query = @"
                    SELECT
                        AssetCategoryID,
                        CategoryCode,
                        CategoryName,
                        AssetGLAccountID,
                        DepreciationGLAccountID,
                        AccumulatedDepGLAccountID,
                        DisposalGLAccountID
                    FROM AssetCategory
                    WHERE
                        (@Search = ''
                         OR CategoryCode LIKE '%' + @Search + '%'
                         OR CategoryName LIKE '%' + @Search + '%')
                    ORDER BY CategoryName;";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 150)
                        .Value = txtSearch.Text.Trim();

                    DataTable dt = new DataTable();

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }

                    gvAssetGLMapping.DataSource = dt;
                    gvAssetGLMapping.DataBind();
                }
            }
        }

        // =====================================
        // LOAD SELECTED CATEGORY MAPPING
        // =====================================
        protected void ddlAssetCategory_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadMapping();
        }

        private void LoadMapping()
        {
            ClearMappingFields();

            if (string.IsNullOrEmpty(ddlAssetCategory.SelectedValue))
                return;

            using (SqlConnection con = new SqlConnection(conString))
            {
                string query = @"
                    SELECT
                        AssetGLAccountID,
                        DepreciationGLAccountID,
                        AccumulatedDepGLAccountID,
                        DisposalGLAccountID
                    FROM AssetCategory
                    WHERE AssetCategoryID = @ID;";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@ID", SqlDbType.Int)
                        .Value = Convert.ToInt32(ddlAssetCategory.SelectedValue);

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            txtAssetGLAccountID.Text =
                                GetValue(dr, "AssetGLAccountID");

                            txtDepreciationGLAccountID.Text =
                                GetValue(dr, "DepreciationGLAccountID");

                            txtAccumulatedDepGLAccountID.Text =
                                GetValue(dr, "AccumulatedDepGLAccountID");

                            txtDisposalGLAccountID.Text =
                                GetValue(dr, "DisposalGLAccountID");
                        }
                    }
                }
            }
        }

        private string GetValue(SqlDataReader dr, string column)
        {
            return dr[column] == DBNull.Value
                ? ""
                : dr[column].ToString();
        }

        // =====================================
        // SAVE GL MAPPING
        // =====================================
        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            if (string.IsNullOrEmpty(ddlAssetCategory.SelectedValue))
            {
                ShowMessage("Please select Asset Category.", false);
                return;
            }

            int categoryID =
                Convert.ToInt32(ddlAssetCategory.SelectedValue);

            int? assetGL = ParseAccountID(txtAssetGLAccountID.Text);
            int? depreciationGL = ParseAccountID(txtDepreciationGLAccountID.Text);
            int? accumulatedGL = ParseAccountID(txtAccumulatedDepGLAccountID.Text);
            int? disposalGL = ParseAccountID(txtDisposalGLAccountID.Text);

            if (!ValidateAccountIDs(
                assetGL, depreciationGL, accumulatedGL, disposalGL))
                return;

            using (SqlConnection con = new SqlConnection(conString))
            {
                string query = @"
                    UPDATE AssetCategory
                    SET
                        AssetGLAccountID = @AssetGL,
                        DepreciationGLAccountID = @DepreciationGL,
                        AccumulatedDepGLAccountID = @AccumulatedGL,
                        DisposalGLAccountID = @DisposalGL
                    WHERE AssetCategoryID = @CategoryID;";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@AssetGL", SqlDbType.Int)
                        .Value = DbValue(assetGL);

                    cmd.Parameters.Add("@DepreciationGL", SqlDbType.Int)
                        .Value = DbValue(depreciationGL);

                    cmd.Parameters.Add("@AccumulatedGL", SqlDbType.Int)
                        .Value = DbValue(accumulatedGL);

                    cmd.Parameters.Add("@DisposalGL", SqlDbType.Int)
                        .Value = DbValue(disposalGL);

                    cmd.Parameters.Add("@CategoryID", SqlDbType.Int)
                        .Value = categoryID;

                    con.Open();

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        ShowMessage("GL Mapping saved successfully.", true);
                    }
                    else
                    {
                        ShowMessage("Asset category was not found.", false);
                    }
                }
            }

            BindAssetGLMapping();
        }

        // =====================================
        // VALIDATE ACCOUNT IDs
        // =====================================
        private int? ParseAccountID(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            int id;

            if (!int.TryParse(value.Trim(), out id) || id <= 0)
                throw new FormatException("GL Account ID must be a positive number.");

            return id;
        }

        private bool ValidateAccountIDs(
            int? assetGL,
            int? depreciationGL,
            int? accumulatedGL,
            int? disposalGL)
        {
            return true;
        }

        private object DbValue(int? value)
        {
            return value.HasValue
                ? (object)value.Value
                : DBNull.Value;
        }

        // =====================================
        // EDIT MAPPING FROM GRID
        // =====================================
        protected void gvAssetGLMapping_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditMapping")
            {
                int categoryID = Convert.ToInt32(e.CommandArgument);

                if (ddlAssetCategory.Items.FindByValue(categoryID.ToString()) != null)
                {
                    ddlAssetCategory.SelectedValue = categoryID.ToString();
                    LoadMapping();
                }
            }
        }

        // =====================================
        // CLEAR
        // =====================================
        protected void btnClear_Click(object sender, EventArgs e)
        {
            ddlAssetCategory.SelectedIndex = 0;
            ClearMappingFields();
            lblMessage.Text = "";
        }

        private void ClearMappingFields()
        {
            txtAssetGLAccountID.Text = "";
            txtDepreciationGLAccountID.Text = "";
            txtAccumulatedDepGLAccountID.Text = "";
            txtDisposalGLAccountID.Text = "";
        }

        // =====================================
        // SEARCH
        // =====================================
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindAssetGLMapping();
        }

        protected void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            BindAssetGLMapping();
        }

        // =====================================
        // MESSAGE
        // =====================================
        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = success
                ? "text-success d-block mb-3"
                : "text-danger d-block mb-3";
        }
    }
}
