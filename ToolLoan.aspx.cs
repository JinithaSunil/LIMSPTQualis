using DocumentFormat.OpenXml.Spreadsheet;
using LIMS.DAL;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class ToolLoan : System.Web.UI.Page
    {
        private const string DocumentNo = "TSQ-LI-FM-056";
        private const string RevisionNo = "00";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtSignDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                txtSignPlace.Text = "Tangerang";
                Items = NewItems(4);
                BindItems();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            if (Session["EmployeeID"] == null)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Employee ID not found in session. Please log in again.";
                return;
            }
            int employeeId = Convert.ToInt32(Session["EmployeeID"]);

            if (Session["OrganizationID"] == null)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Organization ID not found in session. Please log in again.";
                return;
            }
            int organizationId = Convert.ToInt32(Session["OrganizationID"]);

            DataTable rows = FilledItems("ToolName");
            if (rows.Rows.Count == 0)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Please fill at least one row.";
                return;
            }

            IAT objCM = new IAT();

            try
            {
                objCM.InsertToolLoan(
                    ddlDeptCode.SelectedValue,
                    txtBorrowerName.Text.Trim(),
                    txtBorrowerDept.Text.Trim(),
                    txtTargetDept.Text.Trim(),
                    txtPurpose.Text.Trim(),
                    ParseDate(txtBorrowDate.Text),
                    txtBorrowSignName.Text.Trim(),
                    txtBorrowCondition.Text.Trim(),
                    ParseDate(txtReturnDate.Text),
                    txtReturnSignName.Text.Trim(),
                    txtReturnCondition.Text.Trim(),
                    txtLoanRemarks.Text.Trim(),
                    txtApplicantName.Text.Trim(),
                    txtApproverName.Text.Trim(),
                    txtSignPlace.Text.Trim(),
                    ParseDate(txtSignDate.Text),
                    DocumentNo,
                    RevisionNo,
                    rows,
                    organizationId,
                    employeeId);

                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Saved successfully.";
                ClearForm();
            }
            catch (Exception ex)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Error saving: " + ex.Message;
            }
        }

        private DateTime? ParseDate(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? (DateTime?)null : DateTime.Parse(value.Trim());
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtBorrowerName.Text = "";
            txtBorrowerDept.Text = "";
            txtTargetDept.Text = "";
            txtPurpose.Text = "";
            txtBorrowDate.Text = "";
            txtBorrowSignName.Text = "";
            txtBorrowCondition.Text = "";
            txtReturnDate.Text = "";
            txtReturnSignName.Text = "";
            txtReturnCondition.Text = "";
            txtLoanRemarks.Text = "";
            txtApplicantName.Text = "";
            txtApproverName.Text = "";
            txtSignPlace.Text = "Tangerang";
            ddlDeptCode.SelectedIndex = 0;
            txtSignDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            Items = NewItems(4);
            BindItems();
        }

        private DataTable Items
        {
            get { return (DataTable)ViewState["Items"]; }
            set { ViewState["Items"] = value; }
        }

        private DataTable NewItems(int rows)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ToolCode");
            dt.Columns.Add("ToolName");
            dt.Columns.Add("Specification");
            dt.Columns.Add("Quantity");
            dt.Columns.Add("Duration");
            dt.Columns.Add("Remarks");
            for (int i = 0; i < rows; i++) dt.Rows.Add(dt.NewRow());
            return dt;
        }

        private DataTable CollectItems()
        {
            DataTable dt = NewItems(0);
            foreach (RepeaterItem ri in rptItems.Items)
            {
                DataRow r = dt.NewRow();
                r["ToolCode"] = ((TextBox)ri.FindControl("txtToolCode")).Text.Trim();
                r["ToolName"] = ((TextBox)ri.FindControl("txtToolName")).Text.Trim();
                r["Specification"] = ((TextBox)ri.FindControl("txtSpecification")).Text.Trim();
                r["Quantity"] = ((TextBox)ri.FindControl("txtQuantity")).Text.Trim();
                r["Duration"] = ((TextBox)ri.FindControl("txtDuration")).Text.Trim();
                r["Remarks"] = ((TextBox)ri.FindControl("txtRemarks")).Text.Trim();
                dt.Rows.Add(r);
            }
            return dt;
        }

        private void BindItems()
        {
            rptItems.DataSource = Items;
            rptItems.DataBind();
        }

        private DataTable FilledItems(string requiredColumn)
        {
            DataTable dt = CollectItems();
            for (int i = dt.Rows.Count - 1; i >= 0; i--)
            {
                if (string.IsNullOrWhiteSpace(Convert.ToString(dt.Rows[i][requiredColumn]))) dt.Rows.RemoveAt(i);
            }
            return dt;
        }

        protected void btnAddRow_Click(object sender, EventArgs e)
        {
            Items = CollectItems();
            Items.Rows.Add(Items.NewRow());
            BindItems();
        }

        protected void rptItems_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Remove") return;
            Items = CollectItems();
            int index = Convert.ToInt32(e.CommandArgument);
            if (Items.Rows.Count > 1) Items.Rows.RemoveAt(index);
            BindItems();
        }
    }
}