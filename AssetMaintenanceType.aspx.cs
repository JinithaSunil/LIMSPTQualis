
using Irony;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class AssetMaintenanceType : Page
    {
        private readonly string conString =
            ConfigurationManager.ConnectionStrings["CM"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindMaintenanceTypes();
            }
        }

        // =====================================
        // BIND GRID
        // =====================================
        private void BindMaintenanceTypes()
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                string query = @"
                    SELECT
                        MaintenanceTypeID,
                        MaintenanceTypeCode,
                        MaintenanceTypeName,
                        Description,
                        IsPreventive,
                        IsActive
                    FROM AssetMaintenanceType
                    WHERE
                        (@Search = ''
                         OR MaintenanceTypeCode LIKE '%' + @Search + '%'
                         OR MaintenanceTypeName LIKE '%' + @Search + '%')
                    ORDER BY MaintenanceTypeName;";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 150)
                        .Value = txtSearch.Text.Trim();

                    DataTable dt = new DataTable();

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }

                    gvMaintenanceType.DataSource = dt;
                    gvMaintenanceType.DataBind();
                }
            }
        }

        // =====================================
        // SAVE / UPDATE
        // =====================================
        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            string code = txtMaintenanceTypeCode.Text.Trim();
            string name = txtMaintenanceTypeName.Text.Trim();

            if (string.IsNullOrWhiteSpace(code))
            {
                ShowMessage("Please enter Maintenance Type Code.", false);
                return;
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                ShowMessage("Please enter Maintenance Type Name.", false);
                return;
            }

            int maintenanceTypeID = 0;
            int.TryParse(hfMaintenanceTypeID.Value, out maintenanceTypeID);

            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();

                // Check duplicate code
                string duplicateQuery = @"
                    SELECT COUNT(1)
                    FROM AssetMaintenanceType
                    WHERE MaintenanceTypeCode = @Code
                      AND MaintenanceTypeID <> @ID;";

                using (SqlCommand cmd = new SqlCommand(duplicateQuery, con))
                {
                    cmd.Parameters.Add("@Code", SqlDbType.NVarChar, 30)
                        .Value = code;

                    cmd.Parameters.Add("@ID", SqlDbType.Int)
                        .Value = maintenanceTypeID;

                    if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                    {
                        ShowMessage("Maintenance Type Code already exists.", false);
                        return;
                    }
                }

                if (maintenanceTypeID == 0)
                {
                    string insertQuery = @"
                        INSERT INTO AssetMaintenanceType
                        (
                            MaintenanceTypeCode,
                            MaintenanceTypeName,
                            Description,
                            IsPreventive,
                            IsActive,
                            CreatedBy,
                            CreatedDate
                        )
                        VALUES
                        (
                            @Code,
                            @Name,
                            @Description,
                            @IsPreventive,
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

                    ShowMessage("Maintenance Type added successfully.", true);
                }
                else
                {
                    string updateQuery = @"
                        UPDATE AssetMaintenanceType
                        SET
                            MaintenanceTypeCode = @Code,
                            MaintenanceTypeName = @Name,
                            Description = @Description,
                            IsPreventive = @IsPreventive,
                            IsActive = @IsActive,
                            ModifiedBy = @UserID,
                            ModifiedDate = GETDATE()
                        WHERE MaintenanceTypeID = @ID;";

                    using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                    {
                        AddParameters(cmd, code, name);

                        cmd.Parameters.Add("@UserID", SqlDbType.Int)
                            .Value = GetUserID();

                        cmd.Parameters.Add("@ID", SqlDbType.Int)
                            .Value = maintenanceTypeID;

                        cmd.ExecuteNonQuery();
                    }

                    ShowMessage("Maintenance Type updated successfully.", true);
                }
            }

            ClearForm();
            BindMaintenanceTypes();
        }

        // =====================================
        // COMMON PARAMETERS
        // =====================================
        private void AddParameters(
            SqlCommand cmd,
            string code,
            string name)
        {
            cmd.Parameters.Add("@Code", SqlDbType.NVarChar, 30)
                .Value = code;

            cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 150)
                .Value = name;

            cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 500)
                .Value = string.IsNullOrWhiteSpace(txtDescription.Text)
                    ? (object)DBNull.Value
                    : txtDescription.Text.Trim();

            cmd.Parameters.Add("@IsPreventive", SqlDbType.Bit)
                .Value = ddlIsPreventive.SelectedValue == "1";

            cmd.Parameters.Add("@IsActive", SqlDbType.Bit)
                .Value = ddlIsActive.SelectedValue == "1";
        }

        // =====================================
        // EDIT
        // =====================================
        protected void gvMaintenanceType_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditMaintenanceType")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                LoadMaintenanceType(id);
            }
        }

        private void LoadMaintenanceType(int id)
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                string query = @"
                    SELECT *
                    FROM AssetMaintenanceType
                    WHERE MaintenanceTypeID = @ID;";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            hfMaintenanceTypeID.Value =
                                dr["MaintenanceTypeID"].ToString();

                            txtMaintenanceTypeCode.Text =
                                dr["MaintenanceTypeCode"].ToString();

                            txtMaintenanceTypeName.Text =
                                dr["MaintenanceTypeName"].ToString();

                            txtDescription.Text =
                                dr["Description"] == DBNull.Value
                                    ? ""
                                    : dr["Description"].ToString();

                            ddlIsPreventive.SelectedValue =
                                Convert.ToBoolean(dr["IsPreventive"]) ? "1" : "0";

                            ddlIsActive.SelectedValue =
                                Convert.ToBoolean(dr["IsActive"]) ? "1" : "0";

                            btnSave.Text = "Update Maintenance Type";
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
            hfMaintenanceTypeID.Value = "";
            txtMaintenanceTypeCode.Text = "";
            txtMaintenanceTypeName.Text = "";
            txtDescription.Text = "";

            ddlIsPreventive.SelectedValue = "0";
            ddlIsActive.SelectedValue = "1";

            btnSave.Text = "Save Maintenance Type";
        }

        // =====================================
        // SEARCH
        // =====================================
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindMaintenanceTypes();
        }

        protected void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            BindMaintenanceTypes();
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
