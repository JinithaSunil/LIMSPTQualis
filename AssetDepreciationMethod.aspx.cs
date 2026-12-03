
using Irony;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class AssetDepreciationMethod : Page
    {
        private readonly string conString =
            ConfigurationManager.ConnectionStrings["CM"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDepreciationMethods();
            }
        }

        // =====================================
        // BIND GRID
        // =====================================
        private void BindDepreciationMethods()
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                string query = @"
                    SELECT
                        MethodID,
                        MethodCode,
                        MethodName,
                        CalculationType,
                        Description,
                        IsActive
                    FROM AssetDepreciationMethod
                    WHERE
                        (@Search = ''
                         OR MethodCode LIKE '%' + @Search + '%'
                         OR MethodName LIKE '%' + @Search + '%')
                    ORDER BY MethodName;";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 150)
                        .Value = txtSearch.Text.Trim();

                    DataTable dt = new DataTable();

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }

                    gvDepreciationMethod.DataSource = dt;
                    gvDepreciationMethod.DataBind();
                }
            }
        }

        // =====================================
        // SAVE / UPDATE
        // =====================================
        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            string code = txtMethodCode.Text.Trim();
            string name = txtMethodName.Text.Trim();
            string calculationType = ddlCalculationType.SelectedValue;

            if (string.IsNullOrWhiteSpace(code))
            {
                ShowMessage("Please enter Method Code.", false);
                return;
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                ShowMessage("Please enter Method Name.", false);
                return;
            }

            if (string.IsNullOrWhiteSpace(calculationType))
            {
                ShowMessage("Please select Calculation Type.", false);
                return;
            }

            int methodID = 0;
            int.TryParse(hfMethodID.Value, out methodID);

            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();

                // Check duplicate code
                string duplicateQuery = @"
                    SELECT COUNT(1)
                    FROM AssetDepreciationMethod
                    WHERE MethodCode = @Code
                      AND MethodID <> @ID;";

                using (SqlCommand cmd = new SqlCommand(duplicateQuery, con))
                {
                    cmd.Parameters.Add("@Code", SqlDbType.NVarChar, 30)
                        .Value = code;

                    cmd.Parameters.Add("@ID", SqlDbType.Int)
                        .Value = methodID;

                    if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                    {
                        ShowMessage("Method Code already exists.", false);
                        return;
                    }
                }

                if (methodID == 0)
                {
                    string insertQuery = @"
                        INSERT INTO AssetDepreciationMethod
                        (
                            MethodCode,
                            MethodName,
                            CalculationType,
                            Description,
                            IsActive,
                            CreatedBy,
                            CreatedDate
                        )
                        VALUES
                        (
                            @Code,
                            @Name,
                            @CalculationType,
                            @Description,
                            @IsActive,
                            @UserID,
                            GETDATE()
                        );";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                    {
                        AddParameters(cmd, code, name, calculationType);

                        cmd.Parameters.Add("@UserID", SqlDbType.Int)
                            .Value = GetUserID();

                        cmd.ExecuteNonQuery();
                    }

                    ShowMessage("Depreciation method added successfully.", true);
                }
                else
                {
                    string updateQuery = @"
                        UPDATE AssetDepreciationMethod
                        SET
                            MethodCode = @Code,
                            MethodName = @Name,
                            CalculationType = @CalculationType,
                            Description = @Description,
                            IsActive = @IsActive,
                            ModifiedBy = @UserID,
                            ModifiedDate = GETDATE()
                        WHERE MethodID = @ID;";

                    using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                    {
                        AddParameters(cmd, code, name, calculationType);

                        cmd.Parameters.Add("@UserID", SqlDbType.Int)
                            .Value = GetUserID();

                        cmd.Parameters.Add("@ID", SqlDbType.Int)
                            .Value = methodID;

                        cmd.ExecuteNonQuery();
                    }

                    ShowMessage("Depreciation method updated successfully.", true);
                }
            }

            ClearForm();
            BindDepreciationMethods();
        }

        // =====================================
        // COMMON PARAMETERS
        // =====================================
        private void AddParameters(
            SqlCommand cmd,
            string code,
            string name,
            string calculationType)
        {
            cmd.Parameters.Add("@Code", SqlDbType.NVarChar, 30)
                .Value = code;

            cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 150)
                .Value = name;

            cmd.Parameters.Add("@CalculationType", SqlDbType.NVarChar, 20)
                .Value = calculationType;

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
        protected void gvDepreciationMethod_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditMethod")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                LoadDepreciationMethod(id);
            }
        }

        private void LoadDepreciationMethod(int id)
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                string query = @"
                    SELECT *
                    FROM AssetDepreciationMethod
                    WHERE MethodID = @ID;";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            hfMethodID.Value = dr["MethodID"].ToString();
                            txtMethodCode.Text = dr["MethodCode"].ToString();
                            txtMethodName.Text = dr["MethodName"].ToString();

                            string type = dr["CalculationType"].ToString();

                            if (ddlCalculationType.Items.FindByValue(type) != null)
                                ddlCalculationType.SelectedValue = type;

                            txtDescription.Text =
                                dr["Description"] == DBNull.Value
                                    ? ""
                                    : dr["Description"].ToString();

                            ddlIsActive.SelectedValue =
                                Convert.ToBoolean(dr["IsActive"]) ? "1" : "0";

                            btnSave.Text = "Update Method";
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
            hfMethodID.Value = "";
            txtMethodCode.Text = "";
            txtMethodName.Text = "";
            txtDescription.Text = "";

            ddlCalculationType.SelectedIndex = 0;
            ddlIsActive.SelectedValue = "1";

            btnSave.Text = "Save Method";
        }

        // =====================================
        // SEARCH
        // =====================================
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindDepreciationMethods();
        }

        protected void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            BindDepreciationMethods();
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
