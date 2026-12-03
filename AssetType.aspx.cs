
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
    public partial class AssetType : Page
    {
        private readonly string conString =
            ConfigurationManager.ConnectionStrings["CM"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindAssetTypes();
            }
        }

        // =====================================
        // BIND GRID
        // =====================================
        private void BindAssetTypes()
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                string query = @"
                    SELECT
                        AssetTypeID,
                        AssetTypeCode,
                        AssetTypeName,
                        Description,
                        IsActive
                    FROM AssetType
                    WHERE
                        (@Search = ''
                         OR AssetTypeCode LIKE '%' + @Search + '%'
                         OR AssetTypeName LIKE '%' + @Search + '%')
                    ORDER BY AssetTypeName;";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 150)
                        .Value = txtSearch.Text.Trim();

                    DataTable dt = new DataTable();

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }

                    gvAssetType.DataSource = dt;
                    gvAssetType.DataBind();
                }
            }
        }

        // =====================================
        // SAVE / UPDATE
        // =====================================
        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            string code = txtAssetTypeCode.Text.Trim();
            string name = txtAssetTypeName.Text.Trim();

            if (string.IsNullOrWhiteSpace(code))
            {
                ShowMessage("Please enter Type Code.", false);
                return;
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                ShowMessage("Please enter Type Name.", false);
                return;
            }

            int assetTypeID = 0;
            int.TryParse(hfAssetTypeID.Value, out assetTypeID);

            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();

                string duplicateQuery = @"
                    SELECT COUNT(1)
                    FROM AssetType
                    WHERE AssetTypeCode = @Code
                      AND AssetTypeID <> @ID;";

                using (SqlCommand cmd = new SqlCommand(duplicateQuery, con))
                {
                    cmd.Parameters.Add("@Code", SqlDbType.NVarChar, 30)
                        .Value = code;

                    cmd.Parameters.Add("@ID", SqlDbType.Int)
                        .Value = assetTypeID;

                    if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                    {
                        ShowMessage("Type Code already exists.", false);
                        return;
                    }
                }

                if (assetTypeID == 0)
                {
                    string insertQuery = @"
                        INSERT INTO AssetType
                        (
                            AssetTypeCode,
                            AssetTypeName,
                            Description,
                            IsActive,
                            CreatedBy,
                            CreatedDate
                        )
                        VALUES
                        (
                            @Code,
                            @Name,
                            @Description,
                            @IsActive,
                            @UserID,
                            GETDATE()
                        );";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                    {
                        AddParameters(cmd, code, name);

                        cmd.Parameters.Add("@UserID", SqlDbType.Int)
                            .Value = GetUserID();

                        cmd.ExecuteNonQuery();
                    }

                    ShowMessage("Asset Type added successfully.", true);
                }
                else
                {
                    string updateQuery = @"
                        UPDATE AssetType
                        SET
                            AssetTypeCode = @Code,
                            AssetTypeName = @Name,
                            Description = @Description,
                            IsActive = @IsActive,
                            ModifiedBy = @UserID,
                            ModifiedDate = GETDATE()
                        WHERE AssetTypeID = @ID;";

                    using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                    {
                        AddParameters(cmd, code, name);

                        cmd.Parameters.Add("@UserID", SqlDbType.Int)
                            .Value = GetUserID();

                        cmd.Parameters.Add("@ID", SqlDbType.Int)
                            .Value = assetTypeID;

                        cmd.ExecuteNonQuery();
                    }

                    ShowMessage("Asset Type updated successfully.", true);
                }
            }

            ClearForm();
            BindAssetTypes();
        }

        // =====================================
        // PARAMETERS
        // =====================================
        private void AddParameters(
            SqlCommand cmd, string code, string name)
        {
            cmd.Parameters.Add("@Code", SqlDbType.NVarChar, 30)
                .Value = code;

            cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 150)
                .Value = name;

            cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 500)
                .Value = string.IsNullOrWhiteSpace(txtDescription.Text)
                    ? (object)DBNull.Value
                    : txtDescription.Text.Trim();

            cmd.Parameters.Add("@IsActive", SqlDbType.Bit)
                .Value = ddlIsActive.SelectedValue == "1";
        }

        // =====================================
        // EDIT
        // =====================================
        protected void gvAssetType_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditType")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                LoadAssetType(id);
            }
        }

        private void LoadAssetType(int id)
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                string query = @"
                    SELECT *
                    FROM AssetType
                    WHERE AssetTypeID = @ID;";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            hfAssetTypeID.Value = dr["AssetTypeID"].ToString();
                            txtAssetTypeCode.Text = dr["AssetTypeCode"].ToString();
                            txtAssetTypeName.Text = dr["AssetTypeName"].ToString();

                            txtDescription.Text =
                                dr["Description"] == DBNull.Value
                                    ? ""
                                    : dr["Description"].ToString();

                            ddlIsActive.SelectedValue =
                                Convert.ToBoolean(dr["IsActive"]) ? "1" : "0";

                            btnSave.Text = "Update Type";
                        }
                    }
                }
            }
        }

        // =====================================
        // NEW
        // =====================================
        protected void btnNew_Click(object sender, EventArgs e)
        {
            ClearForm();
            lblMessage.Text = "";
        }

        private void ClearForm()
        {
            hfAssetTypeID.Value = "";
            txtAssetTypeCode.Text = "";
            txtAssetTypeName.Text = "";
            txtDescription.Text = "";
            ddlIsActive.SelectedValue = "1";
            btnSave.Text = "Save Type";
        }

        // =====================================
        // SEARCH
        // =====================================
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindAssetTypes();
        }

        protected void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            BindAssetTypes();
        }

        // =====================================
        // USER ID
        // =====================================
        private int GetUserID()
        {
            int userID = 0;

            if (Session["UserID"] != null)
                int.TryParse(Session["UserID"].ToString(), out userID);

            return userID;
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
