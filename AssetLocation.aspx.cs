using ClosedXML.Excel;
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
    public partial class AssetLocation : Page
    {
        private readonly string conString =
            ConfigurationManager.ConnectionStrings["CM"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindParentLocations(0);
                BindAssetLocations();
            }
        }

        // ==========================================
        // BIND PARENT LOCATION DROPDOWN
        // ==========================================
        private void BindParentLocations(int currentLocationID)
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                string query = @"
                    ;WITH LocationTree AS
                    (
                        SELECT LocationID
                        FROM AssetLocation
                        WHERE LocationID = @LocationID

                        UNION ALL

                        SELECT L.LocationID
                        FROM AssetLocation L
                        INNER JOIN LocationTree T
                            ON L.ParentLocationID = T.LocationID
                    )
                    SELECT LocationID, LocationName
                    FROM AssetLocation
                    WHERE IsActive = 1
                      AND (@LocationID = 0
                           OR LocationID NOT IN
                              (SELECT LocationID FROM LocationTree))
                    ORDER BY LocationName;";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@LocationID", SqlDbType.Int)
                        .Value = currentLocationID;

                    DataTable dt = new DataTable();

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }

                    ddlParentLocation.Items.Clear();
                    ddlParentLocation.Items.Add(
                        new ListItem("-- Main Location --", ""));

                    ddlParentLocation.DataSource = dt;
                    ddlParentLocation.DataTextField = "LocationName";
                    ddlParentLocation.DataValueField = "LocationID";
                    ddlParentLocation.DataBind();
                }
            }
        }

        // ==========================================
        // BIND LOCATION GRID
        // ==========================================
        private void BindAssetLocations()
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                string query = @"
                    SELECT
                        L.LocationID,
                        L.LocationCode,
                        L.LocationName,
                        L.ParentLocationID,
                        P.LocationName AS ParentLocationName,
                        L.Address,
                        L.IsActive
                    FROM AssetLocation L
                    LEFT JOIN AssetLocation P
                        ON L.ParentLocationID = P.LocationID
                    WHERE
                        (@Search = ''
                         OR L.LocationCode LIKE '%' + @Search + '%'
                         OR L.LocationName LIKE '%' + @Search + '%')
                    ORDER BY
                        CASE WHEN L.ParentLocationID IS NULL
                             THEN L.LocationID
                             ELSE L.ParentLocationID
                        END,
                        L.ParentLocationID,
                        L.LocationName;";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 150)
                        .Value = txtSearch.Text.Trim();

                    DataTable dt = new DataTable();

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }

                    gvAssetLocation.DataSource = dt;
                    gvAssetLocation.DataBind();
                }
            }
        }

        // ==========================================
        // SAVE / UPDATE LOCATION
        // ==========================================
        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            string locationCode = txtLocationCode.Text.Trim();
            string locationName = txtLocationName.Text.Trim();

            if (locationCode == "")
            {
                ShowMessage("Please enter Location Code.", false);
                return;
            }

            if (locationName == "")
            {
                ShowMessage("Please enter Location Name.", false);
                return;
            }

            int locationID = 0;
            int.TryParse(hfLocationID.Value, out locationID);

            int? parentLocationID = null;

            if (!string.IsNullOrEmpty(ddlParentLocation.SelectedValue))
            {
                int parentID;

                if (!int.TryParse(ddlParentLocation.SelectedValue, out parentID))
                {
                    ShowMessage("Invalid parent location.", false);
                    return;
                }

                if (parentID == locationID && locationID > 0)
                {
                    ShowMessage("A location cannot be its own parent.", false);
                    return;
                }

                parentLocationID = parentID;
            }

            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();

                // Check duplicate location code
                string duplicateQuery = @"
                    SELECT COUNT(1)
                    FROM AssetLocation
                    WHERE LocationCode = @LocationCode
                      AND LocationID <> @LocationID;";

                using (SqlCommand cmd = new SqlCommand(duplicateQuery, con))
                {
                    cmd.Parameters.Add("@LocationCode", SqlDbType.NVarChar, 30)
                        .Value = locationCode;

                    cmd.Parameters.Add("@LocationID", SqlDbType.Int)
                        .Value = locationID;

                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    if (count > 0)
                    {
                        ShowMessage("Location Code already exists.", false);
                        return;
                    }
                }

                // Prevent assigning a descendant as the parent
                if (parentLocationID.HasValue && locationID > 0)
                {
                    string cycleQuery = @"
                        ;WITH LocationTree AS
                        (
                            SELECT LocationID
                            FROM AssetLocation
                            WHERE LocationID = @LocationID

                            UNION ALL

                            SELECT L.LocationID
                            FROM AssetLocation L
                            INNER JOIN LocationTree T
                                ON L.ParentLocationID = T.LocationID
                        )
                        SELECT COUNT(1)
                        FROM LocationTree
                        WHERE LocationID = @ParentLocationID;";

                    using (SqlCommand cmd = new SqlCommand(cycleQuery, con))
                    {
                        cmd.Parameters.Add("@LocationID", SqlDbType.Int)
                            .Value = locationID;

                        cmd.Parameters.Add("@ParentLocationID", SqlDbType.Int)
                            .Value = parentLocationID.Value;

                        if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                        {
                            ShowMessage(
                                "You cannot select a child location as the parent.",
                                false);
                            return;
                        }
                    }
                }

                if (locationID == 0)
                {
                    string insertQuery = @"
                        INSERT INTO AssetLocation
                        (
                            LocationCode,
                            LocationName,
                            ParentLocationID,
                            Address,
                            IsActive
                        )
                        VALUES
                        (
                            @LocationCode,
                            @LocationName,
                            @ParentLocationID,
                            @Address,
                            @IsActive
                        );";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                    {
                        AddLocationParameters(
                            cmd, locationCode, locationName,
                            parentLocationID);

                        cmd.ExecuteNonQuery();
                    }

                    ShowMessage("Location added successfully.", true);
                }
                else
                {
                    string updateQuery = @"
                        UPDATE AssetLocation
                        SET
                            LocationCode = @LocationCode,
                            LocationName = @LocationName,
                            ParentLocationID = @ParentLocationID,
                            Address = @Address,
                            IsActive = @IsActive
                        WHERE LocationID = @LocationID;";

                    using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                    {
                        AddLocationParameters(
                            cmd, locationCode, locationName,
                            parentLocationID);

                        cmd.Parameters.Add("@LocationID", SqlDbType.Int)
                            .Value = locationID;

                        cmd.ExecuteNonQuery();
                    }

                    ShowMessage("Location updated successfully.", true);
                }
            }

            ClearForm();
            BindParentLocations(0);
            BindAssetLocations();
        }

        // ==========================================
        // COMMON SQL PARAMETERS
        // ==========================================
        private void AddLocationParameters(
            SqlCommand cmd,
            string locationCode,
            string locationName,
            int? parentLocationID)
        {
            cmd.Parameters.Add("@LocationCode", SqlDbType.NVarChar, 30)
                .Value = locationCode;

            cmd.Parameters.Add("@LocationName", SqlDbType.NVarChar, 150)
                .Value = locationName;

            cmd.Parameters.Add("@ParentLocationID", SqlDbType.Int)
                .Value = parentLocationID.HasValue
                    ? (object)parentLocationID.Value
                    : DBNull.Value;

            cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 500)
                .Value = string.IsNullOrWhiteSpace(txtAddress.Text)
                    ? (object)DBNull.Value
                    : txtAddress.Text.Trim();

            cmd.Parameters.Add("@IsActive", SqlDbType.Bit)
                .Value = ddlIsActive.SelectedValue == "1";
        }

        // ==========================================
        // EDIT LOCATION
        // ==========================================
        protected void gvAssetLocation_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditLocation")
            {
                int locationID = Convert.ToInt32(e.CommandArgument);

                LoadLocation(locationID);
            }
        }

        private void LoadLocation(int locationID)
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                string query = @"
                    SELECT *
                    FROM AssetLocation
                    WHERE LocationID = @LocationID;";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@LocationID", SqlDbType.Int)
                        .Value = locationID;

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            hfLocationID.Value =
                                dr["LocationID"].ToString();

                            txtLocationCode.Text =
                                dr["LocationCode"].ToString();

                            txtLocationName.Text =
                                dr["LocationName"].ToString();

                            txtAddress.Text =
                                dr["Address"] == DBNull.Value
                                    ? ""
                                    : dr["Address"].ToString();

                            ddlIsActive.SelectedValue =
                                Convert.ToBoolean(dr["IsActive"]) ? "1" : "0";

                            string parentID =
                                dr["ParentLocationID"] == DBNull.Value
                                    ? ""
                                    : dr["ParentLocationID"].ToString();

                            BindParentLocations(locationID);

                            if (ddlParentLocation.Items.FindByValue(parentID) != null)
                            {
                                ddlParentLocation.SelectedValue = parentID;
                            }

                            btnSave.Text = "Update Location";
                        }
                    }
                }
            }
        }

        // ==========================================
        // NEW LOCATION
        // ==========================================
        protected void btnNew_Click(object sender, EventArgs e)
        {
            ClearForm();
            BindParentLocations(0);
            lblMessage.Text = "";
        }

        private void ClearForm()
        {
            hfLocationID.Value = "";
            txtLocationCode.Text = "";
            txtLocationName.Text = "";
            txtAddress.Text = "";

            ddlIsActive.SelectedValue = "1";

            btnSave.Text = "Save Location";
        }

        // ==========================================
        // SEARCH
        // ==========================================
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindAssetLocations();
        }

        protected void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            BindAssetLocations();
        }

        // ==========================================
        // MESSAGE
        // ==========================================
        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = success
                ? "message text-success"
                : "message text-danger";
        }
    }
}