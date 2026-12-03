using ClosedXML.Excel;
using LIMS.BLL;
using LIMS.DAL;
using Org.BouncyCastle.Crypto.Agreement;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class LSPro_ApplicationEntry : Page
    {
        private string ConnectionString { get { return ConfigurationManager.ConnectionStrings["CM"].ConnectionString; } }
        DAL.CM _cm = new DAL.CM();
        LSPro_ApplicationBLL objBLL = new LSPro_ApplicationBLL();
        string InquiryID = "";
        private DataTable ProductTable
        {
            get
            {
                if (ViewState["LSProProducts"] == null)
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add("ProductName"); dt.Columns.Add("Category"); dt.Columns.Add("Brand"); dt.Columns.Add("TypeModel"); dt.Columns.Add("Standard");
                    dt.Rows.Add("", "", "", "", "");
                    ViewState["LSProProducts"] = dt;
                }
                return (DataTable)ViewState["LSProProducts"];
            }
            set { ViewState["LSProProducts"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                
                txtApplicationDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                BindCompanies();
                BindProducts();
                if (!string.IsNullOrEmpty(Request.QueryString["id"]))
                {
                    InquiryID = Request.QueryString["ID"].ToString();
                    txtApplicationNo.Text = objBLL.GenerateApplicationNo(InquiryID);   // e.g. 009/LSSM-Qualis/VIII/2024
                    hdInquiryId.Value = InquiryID.ToString();
                    DataTable dt = _cm.BindInquiryCustomer(Convert.ToInt32(InquiryID));
                    if (dt.Rows.Count > 0)
                    {
                        txtApplicationDate.Text = Convert.ToDateTime(dt.Rows[0]["Created"]).ToString("yyyy-MM-dd");
                        ddlCompany.Items.FindByText(dt.Rows[0]["CustomerName"].ToString()).Selected=true;
                        List<string> addressParts = new List<string>();
                        foreach (string part in new string[] {
                        dt.Rows[0]["AddressLine1"].ToString(),
                        dt.Rows[0]["AddressLine2"].ToString(),
                        dt.Rows[0]["State"].ToString() })
                        {
                            if (part.Trim() != "") addressParts.Add(part.Trim());
                        }
                        txtAddress.Text = string.Join(", ", addressParts.ToArray()); Session["CustomerId"] = dt.Rows[0]["CustomerId"].ToString();
                        hdCustomerMasterID.Value = dt.Rows[0]["CustomerMasterId"].ToString();
                        BindContactPerson(Convert.ToInt32(InquiryID));
                    }
                }
                else if (!string.IsNullOrEmpty(Request.QueryString["aid"]))
                    LoadApplication(Convert.ToInt32(Request.QueryString["aid"]));
            }
        }
        private void BindContactPerson(int InquiryId)
        {
            DataTable dt = _cm.BindContactPerson(InquiryId);
            if (dt.Rows.Count > 0)
            {
                ddlContactPerson.DataSource = dt;
                ddlContactPerson.DataTextField = "CustomerName";
                ddlContactPerson.DataValueField = "PersonId";
                ddlContactPerson.DataBind();
                ddlContactPerson.Items.Insert(0, new ListItem("Select Person"));
                ddlContactPerson.Items.FindByText(dt.Rows[0]["CustomerName"].ToString()).Selected = true;
            }
        }
        private int CurrentOrganizationID
        {
            get { return Session["OrganizationID"] == null ? 0 : Convert.ToInt32(Session["OrganizationID"]); }
        }

        private void BindCompanies()
        {
            // Confirmed ERP company source. OrganizationID is taken from authenticated session.
            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(@"SELECT CompanyId, CompanyName FROM dbo.CompanyDetails WHERE (@OrganizationID=0 OR OrganizationID=@OrganizationID) ORDER BY CompanyName", con))
            {
                cmd.Parameters.Add("@OrganizationID", SqlDbType.Int).Value = CurrentOrganizationID;
                con.Open();
                ddlCompany.DataSource = cmd.ExecuteReader();
                ddlCompany.DataTextField = "CompanyName";
                ddlCompany.DataValueField = "CompanyId";
                ddlCompany.DataBind();
                ddlCompany.Items.Insert(0, new ListItem("-- Select company --", ""));
            }
        }

        protected void ddlCompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtVAT.Text = txtTradingName.Text = hdCustomerMasterID.Value = "";
            if (string.IsNullOrEmpty(ddlCompany.SelectedValue)) return;

            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(@"SELECT CustomerMasterId, TradingName, VAT FROM dbo.CompanyDetails WHERE CompanyId=@CompanyId", con))
            {
                cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = Convert.ToInt32(ddlCompany.SelectedValue);
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        hdCustomerMasterID.Value = Convert.ToString(dr["CustomerMasterId"]);
                        txtTradingName.Text = Convert.ToString(dr["TradingName"]);
                        txtVAT.Text = Convert.ToString(dr["VAT"]);
                    }
                }
            }
        }

        private void BindProducts()
        {
            gvProducts.DataSource = ProductTable;
            gvProducts.DataBind();
        }

        private void ReadProductsFromGrid()
        {
            DataTable dt = ProductTable;
            dt.Rows.Clear();
            foreach (GridViewRow row in gvProducts.Rows)
            {
                if (row.RowType != DataControlRowType.DataRow) continue;
                dt.Rows.Add(
                    ((TextBox)row.FindControl("txtProductName")).Text.Trim(),
                    ((TextBox)row.FindControl("txtCategory")).Text.Trim(),
                    ((TextBox)row.FindControl("txtBrand")).Text.Trim(),
                    ((TextBox)row.FindControl("txtType")).Text.Trim(),
                    ((TextBox)row.FindControl("txtStandard")).Text.Trim());
            }
            ProductTable = dt;
        }

        protected void btnAddProduct_Click(object sender, EventArgs e)
        {
            ReadProductsFromGrid();
            ProductTable.Rows.Add("", "", "", "", "");
            BindProducts();
        }

        protected void gvProducts_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "RemoveProduct")
            {
                ReadProductsFromGrid();
                int index = Convert.ToInt32(e.CommandArgument);
                if (ProductTable.Rows.Count > 1 && index >= 0 && index < ProductTable.Rows.Count)
                    ProductTable.Rows.RemoveAt(index);
                BindProducts();
            }
        }

        protected void btnSaveDraft_Click(object sender, EventArgs e) { SaveApplication(false); }
        protected void btnSubmit_Click(object sender, EventArgs e) { SaveApplication(true); }

        private void SaveApplication(bool isSubmit)
        {
            int applicationID = string.IsNullOrEmpty(hfApplicationID.Value)
                ? 0
                : Convert.ToInt32(hfApplicationID.Value);

            // Get products entered in gvProducts
            string productsJSON = GetProductsJson();

            // Select status based on action
            int statusID = isSubmit
                ? 41//Submitted
                : 40;//Draft
            
            int savedID = objBLL.SaveLSProApplication(
                applicationID,
                txtApplicationNo.Text,
                Convert.ToInt32(ddlCompany.SelectedValue),
                Convert.ToDateTime(txtApplicationDate.Text),
                Convert.ToInt32(ddlApplicationType.SelectedValue),
                Convert.ToInt32(ddlScheme.SelectedValue),
                statusID,
                ddlContactPerson.SelectedItem.ToString(),
                txtContactEmail.Text,
                txtContactPhone.Text,
                txtAddress.Text,
                txtManufacturer.Text,
                txtManufacturerAddress.Text,
                txtFactoryName.Text,
                txtFactoryAddress.Text,
                txtRemarks.Text,
                chkDeclaration.Checked,
                1,
                Convert.ToInt32(Session["UserID"]),
                productsJSON
            );

            hfApplicationID.Value = savedID.ToString();
        }

        private void LoadApplication(int applicationId)
        {
            hfApplicationID.Value = applicationId.ToString();
            // TODO: Load header and product rows using LS.usp_Application_Get.
        }

        private void ShowMessage(string message, bool error)
        {
            lblMessage.CssClass = error ? "lspro-error" : "lspro-success";
            lblMessage.Text = Server.HtmlEncode(message);
        }

        private string GetProductsJson()
        {
            List<Dictionary<string, object>> products =
                new List<Dictionary<string, object>>();

            foreach (GridViewRow row in gvProducts.Rows)
            {
                if (row.RowType != DataControlRowType.DataRow)
                    continue;

                TextBox txtProductName =
                    row.FindControl("txtProductName") as TextBox;

                TextBox txtProductCategory =
                    row.FindControl("txtProductCategory") as TextBox;

                TextBox txtBrandName =
                    row.FindControl("txtBrandName") as TextBox;

                TextBox txtTypeModel =
                    row.FindControl("txtTypeModel") as TextBox;

                TextBox txtStandardNumber =
                    row.FindControl("txtStandardNumber") as TextBox;

                TextBox txtStandardTitle =
                    row.FindControl("txtStandardTitle") as TextBox;

                TextBox txtProductDescription =
                    row.FindControl("txtProductDescription") as TextBox;

                string productName =
                    txtProductName != null ? txtProductName.Text.Trim() : "";

                // ProductName is mandatory
                if (string.IsNullOrWhiteSpace(productName))
                    continue;

                Dictionary<string, object> product =
                    new Dictionary<string, object>();

                product["ProductName"] = productName;

                product["ProductCategory"] =
                    txtProductCategory != null
                        ? txtProductCategory.Text.Trim()
                        : null;

                product["BrandName"] =
                    txtBrandName != null
                        ? txtBrandName.Text.Trim()
                        : null;

                product["TypeModel"] =
                    txtTypeModel != null
                        ? txtTypeModel.Text.Trim()
                        : null;

                product["StandardNumber"] =
                    txtStandardNumber != null
                        ? txtStandardNumber.Text.Trim()
                        : null;

                product["StandardTitle"] =
                    txtStandardTitle != null
                        ? txtStandardTitle.Text.Trim()
                        : null;

                product["ProductDescription"] =
                    txtProductDescription != null
                        ? txtProductDescription.Text.Trim()
                        : null;

                products.Add(product);
            }

            JavaScriptSerializer serializer = new JavaScriptSerializer();

            return serializer.Serialize(products);
        }

    }
}
