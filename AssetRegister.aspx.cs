using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class AssetRegister : System.Web.UI.Page
    {
        string connectionString =
            ConfigurationManager.ConnectionStrings["CM"].ConnectionString;
        DAL.CM _cm = new DAL.CM();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCategories();
                LoadLocations();
                LoadSuppliers();
                BindDepartment();
                GenerateAssetCode();
                LoadAssets();
            }
        }

        private void LoadCategories()
        {
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    @"SELECT AssetCategoryID, CategoryName
                      FROM AssetCategory
                      WHERE IsActive = 1
                      ORDER BY CategoryName", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlCategory.DataSource = dt;
                ddlCategory.DataTextField = "CategoryName";
                ddlCategory.DataValueField = "AssetCategoryID";
                ddlCategory.DataBind();

                ddlCategory.Items.Insert(0,
                    new System.Web.UI.WebControls.ListItem(
                        "-- Select Category --", ""));
            }
        }

        private void LoadLocations()
        {
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    @"SELECT LocationID, LocationName
                      FROM AssetLocation
                      WHERE IsActive = 1
                      ORDER BY LocationName", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlLocation.DataSource = dt;
                ddlLocation.DataTextField = "LocationName";
                ddlLocation.DataValueField = "LocationID";
                ddlLocation.DataBind();

                ddlLocation.Items.Insert(0,
                    new System.Web.UI.WebControls.ListItem(
                        "-- Select Location --", ""));
            }
        }
        private void BindDepartment()
        {
            DataTable dt = _cm.GetAllDepartments();
            if (dt.Rows.Count > 0)
            {
                ddlDepartment.DataSource = dt;
                ddlDepartment.DataTextField = "DepartmentName";
                ddlDepartment.DataValueField = "DepartmentID";
                ddlDepartment.DataBind();
                ddlDepartment.Items.Insert(0, new ListItem("Select Department", ""));
            }

        }
        private void LoadSuppliers()
        {
            DataTable dt = _cm.GetAllSuppliers();
            if (dt.Rows.Count > 0)
            {
                ddlSupplier.DataSource = dt;
                ddlSupplier.DataTextField = "VendorName";
                ddlSupplier.DataValueField = "VendorID";
                ddlSupplier.DataBind();
                ddlSupplier.Items.Insert(0, "Select Supplier");
            }
        }
        private void GenerateAssetCode()
        {
            txtAssetCode.Text =
                "AST-" + DateTime.Now.ToString("yyyyMMddHHmmss");
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindAssetRegister();
        }
        private void BindAssetRegister()
        {
            string search = txtSearch.Text.Trim();

            string sql = @"
        SELECT
            A.AssetID,
            A.AssetCode,
            A.AssetName,
            A.SerialNumber,
            A.ModelNumber,
            A.Manufacturer,
            C.CategoryName,
            A.PurchaseDate,
            A.PurchaseCost,
            A.AccumulatedDepreciation,
            A.BookValue,
            A.AssetStatus
        FROM AssetMaster A
        LEFT JOIN AssetCategory C
            ON A.AssetCategoryID = C.AssetCategoryID
        WHERE
            (@Search = ''
             OR A.AssetCode LIKE '%' + @Search + '%'
             OR A.AssetName LIKE '%' + @Search + '%'
             OR A.SerialNumber LIKE '%' + @Search + '%'
             OR A.Manufacturer LIKE '%' + @Search + '%')
        ORDER BY A.AssetCode";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 150)
                    .Value = search;

                DataTable dt = new DataTable();

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }

                gvAssets.DataSource = dt;
                gvAssets.DataBind();
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            decimal purchaseCost, residualValue;
            int usefulLife, categoryID, locationID;

            if (!decimal.TryParse(txtPurchaseCost.Text, out purchaseCost) ||
                !decimal.TryParse(txtResidualValue.Text, out residualValue) ||
                !int.TryParse(txtUsefulLife.Text, out usefulLife) ||
                !int.TryParse(ddlCategory.SelectedValue, out categoryID) ||
                !int.TryParse(ddlLocation.SelectedValue, out locationID))
            {
                lblMessage.Text = "Please enter valid asset details.";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAssetName.Text) ||
                purchaseCost < 0 || residualValue < 0 ||
                usefulLife <= 0 || residualValue > purchaseCost)
            {
                lblMessage.Text = "Please verify the asset details.";
                return;
            }

            DateTime purchaseDate, capitalizationDate;

            if (!DateTime.TryParse(txtPurchaseDate.Text, out purchaseDate) ||
                !DateTime.TryParse(txtCapitalizationDate.Text,
                    out capitalizationDate) ||
                capitalizationDate < purchaseDate)
            {
                lblMessage.Text = "Invalid purchase or capitalization date.";
                return;
            }

            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;

                    if (string.IsNullOrEmpty(hdnAssetID.Value))
                    {
                        cmd.CommandText = @"
                            INSERT INTO AssetMaster
                            (
                                AssetCode, AssetName, AssetCategoryID,
                                SerialNumber, PurchaseDate,
                                CapitalizationDate, PurchaseCost,
                                ResidualValue, UsefulLifeMonths,
                                DepreciationMethod, LocationID,
                                Manufacturer, BookValue, AssetStatus
                            )
                            VALUES
                            (
                                @AssetCode, @AssetName, @CategoryID,
                                @SerialNumber, @PurchaseDate,
                                @CapitalizationDate, @PurchaseCost,
                                @ResidualValue, @UsefulLife,
                                @DepMethod, @LocationID,
                                @Manufacturer, @BookValue, 'Active'
                            )";
                    }
                    else
                    {
                        cmd.CommandText = @"
                            UPDATE AssetMaster SET
                                AssetName = @AssetName,
                                AssetCategoryID = @CategoryID,
                                SerialNumber = @SerialNumber,
                                PurchaseDate = @PurchaseDate,
                                CapitalizationDate = @CapitalizationDate,
                                PurchaseCost = @PurchaseCost,
                                ResidualValue = @ResidualValue,
                                UsefulLifeMonths = @UsefulLife,
                                DepreciationMethod = @DepMethod,
                                LocationID = @LocationID,
                                Manufacturer = @Manufacturer,
                                BookValue = @BookValue,
                                ModifiedDate = GETDATE()
                            WHERE AssetID = @AssetID
                              AND AssetStatus = 'Active'";
                        cmd.Parameters.AddWithValue(
                            "@AssetID", Convert.ToInt32(hdnAssetID.Value));
                    }

                    cmd.Parameters.AddWithValue("@AssetCode",
                        txtAssetCode.Text);

                    cmd.Parameters.AddWithValue("@AssetName",
                        txtAssetName.Text.Trim());

                    cmd.Parameters.AddWithValue("@CategoryID",
                        categoryID);

                    cmd.Parameters.AddWithValue("@SerialNumber",
                        (object)txtSerialNumber.Text.Trim() ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@PurchaseDate",
                        purchaseDate);

                    cmd.Parameters.AddWithValue("@CapitalizationDate",
                        capitalizationDate);

                    cmd.Parameters.AddWithValue("@PurchaseCost",
                        purchaseCost);

                    cmd.Parameters.AddWithValue("@ResidualValue",
                        residualValue);

                    cmd.Parameters.AddWithValue("@UsefulLife",
                        usefulLife);

                    cmd.Parameters.AddWithValue("@DepMethod",
                        ddlDepMethod.SelectedValue);

                    cmd.Parameters.AddWithValue("@LocationID",
                        locationID);

                    cmd.Parameters.AddWithValue("@Manufacturer",
                        txtManufacturer.Text.Trim());

                    cmd.Parameters.AddWithValue("@BookValue",
                        purchaseCost);

                    int result = cmd.ExecuteNonQuery();

                    lblMessage.Text = result > 0
                        ? "Asset saved successfully."
                        : "Asset could not be saved.";
                }
            }

            ClearForm();
            LoadAssets();
        }
        protected void gvAssets_RowCommand(
    object sender,
    System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditAsset")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                int assetID = Convert.ToInt32(
                    gvAssets.DataKeys[index].Value);

                LoadAssetDetails(assetID);
            }
        }

        private void LoadAssetDetails(int assetID)
        {
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT *
                    FROM AssetMaster
                    WHERE AssetID = @AssetID";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@AssetID", assetID);
                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            hdnAssetID.Value = assetID.ToString();

                            txtAssetCode.Text =
                                dr["AssetCode"].ToString();

                            txtAssetName.Text =
                                dr["AssetName"].ToString();

                            ddlCategory.SelectedValue =
                                dr["AssetCategoryID"].ToString();

                            txtSerialNumber.Text =
                                dr["SerialNumber"].ToString();

                            txtPurchaseDate.Text =
                                Convert.ToDateTime(dr["PurchaseDate"])
                                .ToString("yyyy-MM-dd");

                            txtCapitalizationDate.Text =
                                Convert.ToDateTime(
                                    dr["CapitalizationDate"])
                                .ToString("yyyy-MM-dd");

                            txtPurchaseCost.Text =
                                dr["PurchaseCost"].ToString();

                            txtResidualValue.Text =
                                dr["ResidualValue"].ToString();

                            txtUsefulLife.Text =
                                dr["UsefulLifeMonths"].ToString();

                            ddlDepMethod.SelectedValue =
                                dr["DepreciationMethod"].ToString();

                            ddlLocation.SelectedValue =
                                dr["LocationID"].ToString();

                            txtManufacturer.Text =
                                dr["Manufacturer"].ToString();

                            btnSave.Text = "Update Asset";
                        }
                    }
                }
            }
        }
        protected void btnNewAsset_Click(object sender, EventArgs e)
        {
            ClearForm();

            hdnAssetID.Value = "";

            txtAssetCode.Text = "";
            txtAssetName.Text = "";
            txtSerialNumber.Text = "";
            txtModelNumber.Text = "";
            txtManufacturer.Text = "";
            txtPurchaseDate.Text = "";
            txtCapitalizationDate.Text = "";

            txtPurchaseCost.Text = "0";
            txtAdditionalCost.Text = "0";
            txtResidualValue.Text = "0";
            txtUsefulLife.Text = "";

            txtDepRate.Text = "0";

            txtCustodian.Text = "";
            txtInvoiceNumber.Text = "";
            txtRemarks.Text = "";

            ddlCategory.SelectedIndex = 0;
            ddlLocation.SelectedIndex = 0;
            ddlDepMethod.SelectedIndex = 0;
            ddlAssetStatus.SelectedValue = "Active";

            btnSave.Text = "Save Asset";

            lblMessage.Text = "";

        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            hdnAssetID.Value = "";
            txtAssetName.Text = "";
            txtSerialNumber.Text = "";
            txtPurchaseDate.Text = "";
            txtCapitalizationDate.Text = "";
            txtPurchaseCost.Text = "";
            txtResidualValue.Text = "0";
            txtUsefulLife.Text = "";
            txtManufacturer.Text = "";

            ddlCategory.SelectedIndex = 0;
            ddlLocation.SelectedIndex = 0;
            ddlDepMethod.SelectedIndex = 0;

            btnSave.Text = "Save Asset";
            GenerateAssetCode();
        }
        private void LoadAssets()
        {
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT
                        A.AssetID,
                        A.AssetCode,
                        A.AssetName,
                        A.PurchaseCost,
                        A.AdditionalCost,
                        A.AccumulatedDepreciation,
                        A.BookValue,
                        A.AssetStatus,
                        C.CategoryName
                    FROM AssetMaster A
                    INNER JOIN AssetCategory C
                        ON A.AssetCategoryID = C.AssetCategoryID
                    WHERE A.IsActive = 1
                    ORDER BY A.AssetID DESC";

                SqlDataAdapter da =
                    new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                gvAssets.DataSource = dt;
                gvAssets.DataBind();
            }
        }

        protected void ddlSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlSupplier.SelectedIndex != 0)
            {
                DataTable dt = _cm.GetGRNByVendor(ddlSupplier.SelectedValue);
                if (dt.Rows.Count > 0)
                {
                    ddlGRN.DataSource = dt;
                    ddlGRN.DataTextField = "GRNNumber";
                    ddlGRN.DataValueField = "InwardID";
                    ddlGRN.DataBind();
                    ddlGRN.Items.Insert(0, "Select GRN");
                }
            }
        }
    }
}
    