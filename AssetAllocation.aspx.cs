
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class AssetAllocation : Page
    {
        private readonly string conStr =
            ConfigurationManager.ConnectionStrings["CM"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindAssets();
                BindAllocations();
                ClearForm();
            }
        }

        private void BindAssets()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT
                    A.AssetID,
                    A.AssetCode + ' - ' + A.AssetName AS AssetDisplay
                FROM AssetMaster A
                WHERE A.IsActive = 1
                  AND NOT EXISTS
                  (
                      SELECT 1
                      FROM AssetAllocation AA
                      WHERE AA.AssetID = A.AssetID
                        AND AA.Status = 'Allocated'
                  )
                ORDER BY A.AssetCode", con))
            {
                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);

                ddlAsset.DataSource = dt;
                ddlAsset.DataTextField = "AssetDisplay";
                ddlAsset.DataValueField = "AssetID";
                ddlAsset.DataBind();
            }

            ddlAsset.Items.Insert(0,
                new ListItem("-- Select Asset --", ""));
        }

        private void BindAllocations(string search = "")
        {
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT
                    AA.AllocationID,
                    AA.AssetID,
                    A.AssetCode,
                    A.AssetName,
                    AA.EmployeeID,
                    AA.DepartmentID,
                    AA.AllocationDate,
                    AA.ExpectedReturnDate,
                    AA.ActualReturnDate,
                    AA.Status
                FROM AssetAllocation AA
                INNER JOIN AssetMaster A
                    ON AA.AssetID = A.AssetID
                WHERE
                    (@Search = ''
                     OR A.AssetCode LIKE '%' + @Search + '%'
                     OR A.AssetName LIKE '%' + @Search + '%')
                ORDER BY
                    CASE WHEN AA.Status = 'Allocated' THEN 0 ELSE 1 END,
                    AA.AllocationDate DESC", con))
            {
                cmd.Parameters.Add("@Search", SqlDbType.VarChar, 150).Value =
                    search.Trim();

                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);

                gvAllocation.DataSource = dt;
                gvAllocation.DataBind();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(ddlAsset.SelectedValue))
                {
                    ShowMessage("Please select an asset.", false);
                    return;
                }

                DateTime allocationDate;

                if (!DateTime.TryParseExact(
                    txtAllocationDate.Text,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out allocationDate))
                {
                    ShowMessage("Please enter a valid allocation date.", false);
                    return;
                }

                DateTime? expectedReturnDate = null;

                if (!string.IsNullOrWhiteSpace(txtExpectedReturnDate.Text))
                {
                    DateTime parsedDate;

                    if (!DateTime.TryParseExact(
                        txtExpectedReturnDate.Text,
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out parsedDate))
                    {
                        ShowMessage("Invalid expected return date.", false);
                        return;
                    }

                    if (parsedDate < allocationDate)
                    {
                        ShowMessage(
                            "Expected return date cannot be before allocation date.",
                            false);
                        return;
                    }

                    expectedReturnDate = parsedDate;
                }

                int? employeeID = ParseOptionalID(txtEmployeeID.Text);
                int? departmentID = ParseOptionalID(txtDepartmentID.Text);

                if (!employeeID.HasValue && !departmentID.HasValue)
                {
                    ShowMessage(
                        "Enter either Employee ID or Department ID.",
                        false);
                    return;
                }

                using (SqlConnection con = new SqlConnection(conStr))
                using (SqlCommand cmd = new SqlCommand(@"
                    INSERT INTO AssetAllocation
                    (
                        AssetID,
                        EmployeeID,
                        DepartmentID,
                        AllocationDate,
                        ExpectedReturnDate,
                        Status,
                        Remarks,
                        CreatedBy,
                        CreatedDate
                    )
                    VALUES
                    (
                        @AssetID,
                        @EmployeeID,
                        @DepartmentID,
                        @AllocationDate,
                        @ExpectedReturnDate,
                        'Allocated',
                        @Remarks,
                        @CreatedBy,
                        GETDATE()
                    )", con))
                {
                    cmd.Parameters.Add("@AssetID", SqlDbType.Int).Value =
                        Convert.ToInt32(ddlAsset.SelectedValue);

                    cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value =
                        (object)employeeID ?? DBNull.Value;

                    cmd.Parameters.Add("@DepartmentID", SqlDbType.Int).Value =
                        (object)departmentID ?? DBNull.Value;

                    cmd.Parameters.Add("@AllocationDate", SqlDbType.Date).Value =
                        allocationDate;

                    cmd.Parameters.Add("@ExpectedReturnDate", SqlDbType.Date).Value =
                        (object)expectedReturnDate ?? DBNull.Value;

                    cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar, 500).Value =
                        string.IsNullOrWhiteSpace(txtRemarks.Text)
                            ? (object)DBNull.Value
                            : txtRemarks.Text.Trim();

                    object userID = Session["UserID"];

                    cmd.Parameters.Add("@CreatedBy", SqlDbType.Int).Value =
                        userID == null
                            ? (object)DBNull.Value
                            : Convert.ToInt32(userID);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                ShowMessage("Asset allocated successfully.", true);

                ClearForm();
                BindAssets();
                BindAllocations(txtSearch.Text);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    ShowMessage(
                        "This asset already has an active allocation.",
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

        private int? ParseOptionalID(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            int result;

            if (!int.TryParse(value, out result) || result <= 0)
                throw new Exception("Employee ID and Department ID must be valid positive numbers.");

            return result;
        }

        protected void gvAllocation_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ReturnAsset")
            {
                try
                {
                    int allocationID = Convert.ToInt32(e.CommandArgument);

                    using (SqlConnection con = new SqlConnection(conStr))
                    using (SqlCommand cmd = new SqlCommand(@"
                        UPDATE AssetAllocation
                        SET
                            Status = 'Returned',
                            ActualReturnDate = CAST(GETDATE() AS DATE)
                        WHERE AllocationID = @AllocationID
                          AND Status = 'Allocated'", con))
                    {
                        cmd.Parameters.Add("@AllocationID", SqlDbType.Int).Value =
                            allocationID;

                        con.Open();

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            ShowMessage("Asset returned successfully.", true);
                        }
                        else
                        {
                            ShowMessage(
                                "Allocation not found or asset is already returned.",
                                false);
                        }
                    }

                    BindAssets();
                    BindAllocations(txtSearch.Text);
                }
                catch (Exception ex)
                {
                    ShowMessage("Error returning asset: " + ex.Message, false);
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindAllocations(txtSearch.Text);
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            if (ddlAsset.Items.Count > 0)
                ddlAsset.SelectedIndex = 0;

            txtEmployeeID.Text = "";
            txtDepartmentID.Text = "";
            txtAllocationDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            txtExpectedReturnDate.Text = "";
            txtStatus.Text = "Allocated";
            txtRemarks.Text = "";
        }

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = success
                ? "ms-3 text-success"
                : "ms-3 text-danger";
        }
    }
}
