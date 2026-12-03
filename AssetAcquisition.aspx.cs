using Irony;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class AssetAcquisition : System.Web.UI.Page
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings[
                "CM"].ConnectionString;

        private DataTable AcquisitionTable
        {
            get
            {
                return ViewState["AcquisitionTable"] as DataTable;
            }
            set
            {
                ViewState["AcquisitionTable"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                InitializePage();
            }
        }

        private void InitializePage()
        {
            GenerateAcquisitionNo();

            txtAcquisitionDate.Text =
                DateTime.Today.ToString("yyyy-MM-dd");

            txtCapitalizationDate.Text =
                DateTime.Today.ToString("yyyy-MM-dd");

            txtStatus.Text = "Draft";

            LoadAssetCategories();

            AcquisitionTable = CreateDetailTable();

            AddEmptyRow();

            BindDetails();
        }

        private DataTable CreateDetailTable()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("RowID", typeof(int));
            dt.Columns.Add("AssetName", typeof(string));
            dt.Columns.Add("AssetCategoryID", typeof(string));
            dt.Columns.Add("SerialNumber", typeof(string));
            dt.Columns.Add("Quantity", typeof(decimal));
            dt.Columns.Add("UnitCost", typeof(decimal));
            dt.Columns.Add("AdditionalCost", typeof(decimal));
            dt.Columns.Add("TotalCost", typeof(decimal));
            dt.Columns.Add("UsefulLifeMonths", typeof(int));

            return dt;
        }

        private void AddEmptyRow()
        {
            DataTable dt = AcquisitionTable;

            if (dt == null)
                dt = CreateDetailTable();

            DataRow dr = dt.NewRow();

            dr["RowID"] = dt.Rows.Count + 1;
            dr["AssetName"] = "";
            dr["AssetCategoryID"] = "0";
            dr["SerialNumber"] = "";
            dr["Quantity"] = 1;
            dr["UnitCost"] = 0;
            dr["AdditionalCost"] = 0;
            dr["TotalCost"] = 0;
            dr["UsefulLifeMonths"] = 60;

            dt.Rows.Add(dr);

            AcquisitionTable = dt;
        }

        private void LoadAssetCategories()
        {
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT AssetCategoryID, CategoryName
                    FROM AssetCategory
                    WHERE IsActive = 1
                    ORDER BY CategoryName";

                using (SqlDataAdapter da =
                    new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ViewState["AssetCategories"] = dt;
                }
            }
        }

        private void BindDetails()
        {
            gvAcquisitionDetails.DataSource = AcquisitionTable;
            gvAcquisitionDetails.DataBind();

            CalculateTotal();
        }

        protected void gvAcquisitionDetails_RowDataBound(
            object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DropDownList ddl =
                    e.Row.FindControl("ddlLineCategory")
                    as DropDownList;

                if (ddl != null)
                {
                    DataTable dt =
                        ViewState["AssetCategories"] as DataTable;

                    ddl.DataSource = dt;
                    ddl.DataTextField = "CategoryName";
                    ddl.DataValueField = "AssetCategoryID";
                    ddl.DataBind();

                    ddl.Items.Insert(0,
                        new ListItem("-- Select Category --", "0"));

                    string categoryID =
                        DataBinder.Eval(
                            e.Row.DataItem,
                            "AssetCategoryID").ToString();

                    if (ddl.Items.FindByValue(categoryID) != null)
                        ddl.SelectedValue = categoryID;
                }
            }
        }

        private void CaptureGridRows()
        {
            DataTable dt = CreateDetailTable();

            foreach (GridViewRow row in gvAcquisitionDetails.Rows)
            {
                if (row.RowType != DataControlRowType.DataRow)
                    continue;

                TextBox txtName =
                    row.FindControl("txtLineAssetName") as TextBox;

                DropDownList ddlCategory =
                    row.FindControl("ddlLineCategory") as DropDownList;

                TextBox txtSerial =
                    row.FindControl("txtLineSerial") as TextBox;

                TextBox txtQty =
                    row.FindControl("txtLineQty") as TextBox;

                TextBox txtCost =
                    row.FindControl("txtLineUnitCost") as TextBox;

                TextBox txtAdditional =
                    row.FindControl("txtLineAdditionalCost") as TextBox;

                TextBox txtLife =
                    row.FindControl("txtLineLife") as TextBox;

                decimal qty = 0;
                decimal unitCost = 0;
                decimal additionalCost = 0;
                int life = 0;

                decimal.TryParse(txtQty.Text,
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture, out qty);

                decimal.TryParse(txtCost.Text,
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture, out unitCost);

                decimal.TryParse(txtAdditional.Text,
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture, out additionalCost);

                int.TryParse(txtLife.Text, out life);

                DataRow dr = dt.NewRow();

                dr["RowID"] = dt.Rows.Count + 1;
                dr["AssetName"] = txtName.Text.Trim();
                dr["AssetCategoryID"] =
                    ddlCategory.SelectedValue;
                dr["SerialNumber"] = txtSerial.Text.Trim();
                dr["Quantity"] = qty;
                dr["UnitCost"] = unitCost;
                dr["AdditionalCost"] = additionalCost;
                dr["TotalCost"] =
                    (qty * unitCost) + additionalCost;
                dr["UsefulLifeMonths"] = life;

                dt.Rows.Add(dr);
            }

            AcquisitionTable = dt;
        }

        protected void btnAddRow_Click(object sender, EventArgs e)
        {
            CaptureGridRows();

            AddEmptyRow();

            BindDetails();
        }

        protected void gvAcquisitionDetails_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "RemoveLine")
            {
                CaptureGridRows();

                int index = Convert.ToInt32(e.CommandArgument);

                DataTable dt = AcquisitionTable;

                if (index >= 0 && index < dt.Rows.Count)
                    dt.Rows.RemoveAt(index);

                if (dt.Rows.Count == 0)
                    AddEmptyRow();

                AcquisitionTable = dt;

                BindDetails();
            }
        }

        private decimal CalculateTotal()
        {
            decimal total = 0;

            DataTable dt = AcquisitionTable;

            if (dt != null)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    total += Convert.ToDecimal(dr["TotalCost"]);
                }
            }

            txtTotalAmount.Text = total.ToString("N2");

            return total;
        }

        private void GenerateAcquisitionNo()
        {
            // Temporary number generation.
            // Replace with the ERP document numbering system
            // before production deployment.

            txtAcquisitionNo.Text =
                "AAC-" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
        }

        protected void ddlAcquisitionType_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            bool direct =
                ddlAcquisitionType.SelectedValue == "Direct";

            txtGRNID.Enabled = !direct;
            txtPurchaseInvoiceID.Enabled = !direct;

            if (direct)
            {
                txtGRNID.Text = "";
                txtPurchaseInvoiceID.Text = "";
            }
        }

        private bool ValidateAcquisition()
        {
            if (string.IsNullOrWhiteSpace(txtAcquisitionNo.Text))
            {
                ShowMessage("Acquisition number is required.");
                return false;
            }

            DateTime acquisitionDate;

            if (!DateTime.TryParse(
                txtAcquisitionDate.Text, out acquisitionDate))
            {
                ShowMessage("Enter a valid acquisition date.");
                return false;
            }

            if (AcquisitionTable == null ||
                AcquisitionTable.Rows.Count == 0)
            {
                ShowMessage("Add at least one asset.");
                return false;
            }

            foreach (DataRow dr in AcquisitionTable.Rows)
            {
                if (string.IsNullOrWhiteSpace(
                    dr["AssetName"].ToString()))
                {
                    ShowMessage("Enter asset name for all rows.");
                    return false;
                }

                int categoryID;

                if (!int.TryParse(
                    dr["AssetCategoryID"].ToString(),
                    out categoryID) || categoryID <= 0)
                {
                    ShowMessage("Select category for all assets.");
                    return false;
                }

                decimal qty = Convert.ToDecimal(dr["Quantity"]);
                decimal cost = Convert.ToDecimal(dr["UnitCost"]);
                decimal additional =
                    Convert.ToDecimal(dr["AdditionalCost"]);

                int usefulLife =
                    Convert.ToInt32(dr["UsefulLifeMonths"]);

                if (qty <= 0 || cost < 0 ||
                    additional < 0 || usefulLife <= 0)
                {
                    ShowMessage("Check quantity, costs and useful life.");
                    return false;
                }
            }

            if (CalculateTotal() <= 0)
            {
                ShowMessage("Acquisition total must be greater than zero.");
                return false;
            }

            if (ddlAcquisitionType.SelectedValue == "GRN" &&
                !IsValidOptionalID(txtGRNID.Text))
            {
                ShowMessage("Enter a valid GRN ID.");
                return false;
            }

            if (ddlAcquisitionType.SelectedValue == "Invoice" &&
                !IsValidOptionalID(txtPurchaseInvoiceID.Text))
            {
                ShowMessage("Enter a valid Purchase Invoice ID.");
                return false;
            }

            return true;
        }

        private bool IsValidOptionalID(string value)
        {
            int id;
            return int.TryParse(value, out id) && id > 0;
        }

        protected void btnSaveDraft_Click(object sender, EventArgs e)
        {
            SaveAcquisition("Draft");
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            SaveAcquisition("Pending Approval");
        }

        private void SaveAcquisition(string status)
        {
            CaptureGridRows();

            if (!ValidateAcquisition())
                return;

            int supplierID = 0;
            int grnID = 0;
            int invoiceID = 0;

            int.TryParse(txtSupplierID.Text, out supplierID);
            int.TryParse(txtGRNID.Text, out grnID);
            int.TryParse(txtPurchaseInvoiceID.Text, out invoiceID);

            DateTime acquisitionDate =
                DateTime.Parse(txtAcquisitionDate.Text);

            DateTime? capitalizationDate = null;

            DateTime capDate;

            if (DateTime.TryParse(
                txtCapitalizationDate.Text, out capDate))
            {
                capitalizationDate = capDate;
            }

            int userID = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                con.Open();

                using (SqlTransaction tran =
                    con.BeginTransaction())
                {
                    try
                    {
                        int acquisitionID = 0;

                        string headerQuery = @"
                            INSERT INTO AssetAcquisition
                            (
                                AcquisitionNo,
                                AcquisitionDate,
                                AcquisitionType,
                                SupplierID,
                                GRNID,
                                PurchaseInvoiceID,
                                CapitalizationDate,
                                TotalAmount,
                                Status,
                                Remarks,
                                CreatedBy,
                                CreatedDate
                            )
                            VALUES
                            (
                                @AcquisitionNo,
                                @AcquisitionDate,
                                @AcquisitionType,
                                @SupplierID,
                                @GRNID,
                                @PurchaseInvoiceID,
                                @CapitalizationDate,
                                @TotalAmount,
                                @Status,
                                @Remarks,
                                @CreatedBy,
                                GETDATE()
                            );

                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        using (SqlCommand cmd =
                            new SqlCommand(headerQuery, con, tran))
                        {
                            cmd.Parameters.AddWithValue(
                                "@AcquisitionNo", txtAcquisitionNo.Text);

                            cmd.Parameters.AddWithValue(
                                "@AcquisitionDate", acquisitionDate);

                            cmd.Parameters.AddWithValue(
                                "@AcquisitionType",
                                ddlAcquisitionType.SelectedValue);

                            cmd.Parameters.AddWithValue(
                                "@SupplierID",
                                supplierID > 0
                                    ? (object)supplierID : DBNull.Value);

                            cmd.Parameters.AddWithValue(
                                "@GRNID",
                                grnID > 0 ? (object)grnID : DBNull.Value);

                            cmd.Parameters.AddWithValue(
                                "@PurchaseInvoiceID",
                                invoiceID > 0
                                    ? (object)invoiceID : DBNull.Value);

                            cmd.Parameters.AddWithValue(
                                "@CapitalizationDate",
                                capitalizationDate.HasValue
                                    ? (object)capitalizationDate.Value
                                    : DBNull.Value);

                            cmd.Parameters.AddWithValue(
                                "@TotalAmount", CalculateTotal());

                            cmd.Parameters.AddWithValue(
                                "@Status", status);

                            cmd.Parameters.AddWithValue(
                                "@Remarks", txtRemarks.Text.Trim());

                            cmd.Parameters.AddWithValue(
                                "@CreatedBy", userID);

                            acquisitionID =
                                Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        string detailQuery = @"
                            INSERT INTO AssetAcquisitionDetails
                            (
                                AcquisitionID,
                                AssetID,
                                AssetName,
                                AssetCategoryID,
                                Description,
                                SerialNumber,
                                Quantity,
                                UnitCost,
                                AdditionalCost,
                                TotalCost,
                                UsefulLifeMonths,
                                ResidualValue,
                                CapitalizationDate,
                                Capitalized
                            )
                            VALUES
                            (
                                @AcquisitionID,
                                NULL,
                                @AssetName,
                                @AssetCategoryID,
                                @Description,
                                @SerialNumber,
                                @Quantity,
                                @UnitCost,
                                @AdditionalCost,
                                @TotalCost,
                                @UsefulLifeMonths,
                                @ResidualValue,
                                @CapitalizationDate,
                                0
                            )";

                        foreach (DataRow dr in AcquisitionTable.Rows)
                        {
                            using (SqlCommand cmd =
                                new SqlCommand(detailQuery, con, tran))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@AcquisitionID", acquisitionID);

                                cmd.Parameters.AddWithValue(
                                    "@AssetName", dr["AssetName"]);

                                cmd.Parameters.AddWithValue(
                                    "@AssetCategoryID",
                                    Convert.ToInt32(dr["AssetCategoryID"]));

                                cmd.Parameters.AddWithValue(
                                    "@Description",
                                    dr["AssetName"]);

                                cmd.Parameters.AddWithValue(
                                    "@SerialNumber", dr["SerialNumber"]);

                                cmd.Parameters.AddWithValue(
                                    "@Quantity", dr["Quantity"]);

                                cmd.Parameters.AddWithValue(
                                    "@UnitCost", dr["UnitCost"]);

                                cmd.Parameters.AddWithValue(
                                    "@AdditionalCost",
                                    dr["AdditionalCost"]);

                                cmd.Parameters.AddWithValue(
                                    "@TotalCost", dr["TotalCost"]);

                                cmd.Parameters.AddWithValue(
                                    "@UsefulLifeMonths",
                                    dr["UsefulLifeMonths"]);

                                cmd.Parameters.AddWithValue(
                                    "@ResidualValue", 0);

                                cmd.Parameters.AddWithValue(
                                    "@CapitalizationDate",
                                    capitalizationDate.HasValue
                                        ? (object)capitalizationDate.Value
                                        : DBNull.Value);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();

                        hdnAcquisitionID.Value =
                            acquisitionID.ToString();

                        txtStatus.Text = status;

                        ShowMessage(
                            "Asset acquisition " +
                            txtAcquisitionNo.Text +
                            " saved successfully. Status: " + status);

                        btnSaveDraft.Enabled = false;
                        btnSubmit.Enabled = false;
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();

                        ShowMessage("Error saving acquisition: " +
                            ex.Message);
                    }
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            hdnAcquisitionID.Value = "";

            txtSupplierID.Text = "";
            txtGRNID.Text = "";
            txtPurchaseInvoiceID.Text = "";
            txtRemarks.Text = "";

            ddlAcquisitionType.SelectedIndex = 0;

            txtGRNID.Enabled = false;
            txtPurchaseInvoiceID.Enabled = false;

            txtStatus.Text = "Draft";

            txtAcquisitionDate.Text =
                DateTime.Today.ToString("yyyy-MM-dd");

            txtCapitalizationDate.Text =
                DateTime.Today.ToString("yyyy-MM-dd");

            GenerateAcquisitionNo();

            AcquisitionTable = CreateDetailTable();

            AddEmptyRow();

            BindDetails();

            btnSaveDraft.Enabled = true;
            btnSubmit.Enabled = true;

            lblMessage.Text = "";
        }

        private void ShowMessage(string message)
        {
            lblMessage.Text = message;
        }
    }
}
