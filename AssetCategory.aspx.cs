
using Irony;
using LIMS;
using Microsoft.Office.Interop.Excel;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class AssetCategory : System.Web.UI.Page
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["CM"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindAssetCategories();
                ClearForm();
            }
        }

        private void BindAssetCategories()
        {
            string sql = @"
                SELECT
                    AssetCategoryID,
                    CategoryCode,
                    CategoryName,
                    AssetGLAccountID,
                    DepreciationGLAccountID,
                    AccumulatedDepGLAccountID,
                    DisposalGLAccountID,
                    IsDepreciable,
                    IsActive
                FROM AssetCategory
                WHERE
                    (@Search = ''
                     OR CategoryCode LIKE '%' + @Search + '%'
                     OR CategoryName LIKE '%' + @Search + '%')
                    AND
                    (@Status = '' OR IsActive = @StatusValue)
                ORDER BY CategoryName";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 150)
                    .Value = txtSearch.Text.Trim();

                cmd.Parameters.Add("@Status", SqlDbType.VarChar, 1)
                    .Value = ddlFilterStatus.SelectedValue;

                cmd.Parameters.Add("@StatusValue", SqlDbType.Bit).Value =
                    ddlFilterStatus.SelectedValue == ""
                        ? (object)DBNull.Value
                        : Convert.ToBoolean(
                            Convert.ToInt32(ddlFilterStatus.SelectedValue));

                System.Data.DataTable dt = new System.Data.DataTable();

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }

                gvAssetCategory.DataSource = dt;
                gvAssetCategory.DataBind();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string categoryCode = txtCategoryCode.Text.Trim().ToUpper();
            string categoryName = txtCategoryName.Text.Trim();

            if (string.IsNullOrWhiteSpace(categoryCode))
            {
                ShowMessage("Please enter category code.", false);
                return;
            }

            if (string.IsNullOrWhiteSpace(categoryName))
            {
                ShowMessage("Please enter category name.", false);
                return;
            }

            int assetCategoryID = 0;
            bool isEdit = int.TryParse(
                hfAssetCategoryID.Value, out assetCategoryID);

            if (IsDuplicateCode(categoryCode, assetCategoryID))
            {
                ShowMessage("Category code already exists.", false);
                return;
            }

            int? assetGLID = ParseNullableInt(txtAssetGLAccountID.Text);
            int? depreciationGLID = ParseNullableInt(txtDepreciationGLAccountID.Text);
            int? accumulatedDepGLID = ParseNullableInt(txtAccumulatedDepGLAccountID.Text);
            int? disposalGLID = ParseNullableInt(txtDisposalGLAccountID.Text);

            if (!AreValidAccountIDs())
                return;

            string sql;

            if (isEdit)
            {
                sql = @"
                    UPDATE AssetCategory
                    SET
                        CategoryCode = @CategoryCode,
                        CategoryName = @CategoryName,
                        AssetGLAccountID = @AssetGLAccountID,
                        DepreciationGLAccountID = @DepreciationGLAccountID,
                        AccumulatedDepGLAccountID = @AccumulatedDepGLAccountID,
                        DisposalGLAccountID = @DisposalGLAccountID,
                        IsDepreciable = @IsDepreciable,
                        IsActive = @IsActive
                    WHERE AssetCategoryID = @AssetCategoryID";
            }
            else
            {
                sql = @"
                    INSERT INTO AssetCategory
                    (
                        CategoryCode,
                        CategoryName,
                        AssetGLAccountID,
                        DepreciationGLAccountID,
                        AccumulatedDepGLAccountID,
                        DisposalGLAccountID,
                        IsDepreciable,
                        IsActive
                    )
                    VALUES
                    (
                        @CategoryCode,
                        @CategoryName,
                        @AssetGLAccountID,
                        @DepreciationGLAccountID,
                        @AccumulatedDepGLAccountID,
                        @DisposalGLAccountID,
                        @IsDepreciable,
                        @IsActive
                    )";
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@CategoryCode", SqlDbType.VarChar, 30)
                        .Value = categoryCode;

                    cmd.Parameters.Add("@CategoryName", SqlDbType.NVarChar, 150)
                        .Value = categoryName;

                    AddNullableInt(cmd, "@AssetGLAccountID", assetGLID);
                    AddNullableInt(cmd, "@DepreciationGLAccountID", depreciationGLID);
                    AddNullableInt(cmd, "@AccumulatedDepGLAccountID", accumulatedDepGLID);
                    AddNullableInt(cmd, "@DisposalGLAccountID", disposalGLID);

                    cmd.Parameters.Add("@IsDepreciable", SqlDbType.Bit)
                        .Value = ddlIsDepreciable.SelectedValue == "1";

                    cmd.Parameters.Add("@IsActive", SqlDbType.Bit)
                        .Value = ddlIsActive.SelectedValue == "1";

                    if (isEdit)
                    {
                        cmd.Parameters.Add("@AssetCategoryID", SqlDbType.Int)
                            .Value = assetCategoryID;
                    }

                    con.Open();

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        ShowMessage(
                            isEdit
                                ? "Asset category updated successfully."
                                : "Asset category created successfully.",
                            true);

                        ClearForm();
                        BindAssetCategories();
                    }
                    else
                    {
                        ShowMessage("No record was saved.", false);
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    ShowMessage("Category code already exists.", false);
                }
                else if (ex.Number == 547)
                {
                    ShowMessage(
                        "Invalid GL Account ID. Please check the Chart of Accounts.",
                        false);
                }
                else
                {
                    ShowMessage("Database error: " + ex.Message, false);
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, false);
            }
        }

        private bool IsDuplicateCode(string categoryCode, int assetCategoryID)
        {
            string sql = @"
                SELECT COUNT(1)
                FROM AssetCategory
                WHERE CategoryCode = @CategoryCode
                  AND AssetCategoryID <> @AssetCategoryID";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@CategoryCode", SqlDbType.VarChar, 30)
                    .Value = categoryCode;

                cmd.Parameters.Add("@AssetCategoryID", SqlDbType.Int)
                    .Value = assetCategoryID;

                con.Open();

                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private bool AreValidAccountIDs()
        {
            int? value;

            value = ParseNullableInt(txtAssetGLAccountID.Text);
            if (!string.IsNullOrWhiteSpace(txtAssetGLAccountID.Text) && !value.HasValue)
            {
                ShowMessage("Enter a valid Asset GL Account ID.", false);
                return false;
            }

            value = ParseNullableInt(txtDepreciationGLAccountID.Text);
            if (!string.IsNullOrWhiteSpace(txtDepreciationGLAccountID.Text) && !value.HasValue)
            {
                ShowMessage("Enter a valid Depreciation GL Account ID.", false);
                return false;
            }

            value = ParseNullableInt(txtAccumulatedDepGLAccountID.Text);
            if (!string.IsNullOrWhiteSpace(txtAccumulatedDepGLAccountID.Text) && !value.HasValue)
            {
                ShowMessage("Enter a valid Accumulated Depreciation GL Account ID.", false);
                return false;
            }

            value = ParseNullableInt(txtDisposalGLAccountID.Text);
            if (!string.IsNullOrWhiteSpace(txtDisposalGLAccountID.Text) && !value.HasValue)
            {
                ShowMessage("Enter a valid Disposal GL Account ID.", false);
                return false;
            }

            return true;
        }

        private int? ParseNullableInt(string value)
        {
            int result;

            if (int.TryParse(value.Trim(), out result))
                return result;

            return null;
        }

        private void AddNullableInt(SqlCommand cmd, string parameter, int? value)
        {
            cmd.Parameters.Add(parameter, SqlDbType.Int).Value =
                value.HasValue ? (object)value.Value : DBNull.Value;
        }

        protected void gvAssetCategory_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditRecord")
            {
                int categoryID;

                if (int.TryParse(Convert.ToString(e.CommandArgument), out categoryID))
                {
                    LoadCategory(categoryID);
                }
            }
        }

        private void LoadCategory(int categoryID)
        {
            string sql = @"
                SELECT *
                FROM AssetCategory
                WHERE AssetCategoryID = @AssetCategoryID";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@AssetCategoryID", SqlDbType.Int)
                    .Value = categoryID;

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        hfAssetCategoryID.Value =
                            dr["AssetCategoryID"].ToString();

                        txtCategoryCode.Text =
                            Convert.ToString(dr["CategoryCode"]);

                        txtCategoryName.Text =
                            Convert.ToString(dr["CategoryName"]);

                        txtAssetGLAccountID.Text =
                            GetValue(dr["AssetGLAccountID"]);

                        txtDepreciationGLAccountID.Text =
                            GetValue(dr["DepreciationGLAccountID"]);

                        txtAccumulatedDepGLAccountID.Text =
                            GetValue(dr["AccumulatedDepGLAccountID"]);

                        txtDisposalGLAccountID.Text =
                            GetValue(dr["DisposalGLAccountID"]);

                        ddlIsDepreciable.SelectedValue =
                            Convert.ToBoolean(dr["IsDepreciable"]) ? "1" : "0";

                        ddlIsActive.SelectedValue =
                            Convert.ToBoolean(dr["IsActive"]) ? "1" : "0";

                        btnSave.Text = "Update Category";
                        ShowMessage("Category loaded for editing.", true);
                    }
                }
            }
        }

        private string GetValue(object value)
        {
            return value == DBNull.Value ? "" : Convert.ToString(value);
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            BindAssetCategories();
        }

        protected void ddlFilterStatus_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            BindAssetCategories();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            BindAssetCategories();
        }

        private void ClearForm()
        {
            hfAssetCategoryID.Value = "";

            txtCategoryCode.Text = "";
            txtCategoryName.Text = "";

            txtAssetGLAccountID.Text = "";
            txtDepreciationGLAccountID.Text = "";
            txtAccumulatedDepGLAccountID.Text = "";
            txtDisposalGLAccountID.Text = "";

            ddlIsDepreciable.SelectedValue = "1";
            ddlIsActive.SelectedValue = "1";

            btnSave.Text = "Save Category";
        }

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = success
                ? "alert alert-success d-block"
                : "alert alert-danger d-block";
        }
    }
}
