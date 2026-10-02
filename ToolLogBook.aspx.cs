using DocumentFormat.OpenXml.Spreadsheet;
using LIMS.DAL;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class ToolLogBook : System.Web.UI.Page
    {
        private const string DocumentNo = "TSQ-LI-FM-048";
        private const string RevisionNo = "00";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                ResetItems();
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

            DataTable rows = FilledItems("BorrowDate");
            if (rows.Rows.Count == 0)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Please fill at least one row.";
                return;
            }

            IAT objCM = new IAT();

            try
            {
                objCM.InsertToolLogBook(
                    ddlDeptCode.SelectedValue,
                    txtToolName.Text.Trim(),
                    txtInventoryNo.Text.Trim(),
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

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtToolName.Text = "";
            txtInventoryNo.Text = "";
            ddlDeptCode.SelectedIndex = 0;
            ResetItems();
        }

        private void ResetItems()
        {
            Items = NewItems(5);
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
            dt.Columns.Add("BorrowDate");
            dt.Columns.Add("BorrowCondition");
            dt.Columns.Add("ReturnDate");
            dt.Columns.Add("ReturnCondition");
            dt.Columns.Add("BorrowerName");
            for (int i = 0; i < rows; i++)
            {
                DataRow r = dt.NewRow();

                dt.Rows.Add(r);
            }
            return dt;
        }

        private DataTable CollectItems()
        {
            DataTable dt = NewItems(0);
            foreach (RepeaterItem ri in rptItems.Items)
            {
                DataRow r = dt.NewRow();
                r["BorrowDate"] = ((TextBox)ri.FindControl("txtBorrowDate")).Text.Trim();
                r["BorrowCondition"] = ((TextBox)ri.FindControl("txtBorrowCondition")).Text.Trim();
                r["ReturnDate"] = ((TextBox)ri.FindControl("txtReturnDate")).Text.Trim();
                r["ReturnCondition"] = ((TextBox)ri.FindControl("txtReturnCondition")).Text.Trim();
                r["BorrowerName"] = ((TextBox)ri.FindControl("txtBorrowerName")).Text.Trim();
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
            Items.Rows.Add(NewItems(1).Rows[0].ItemArray);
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