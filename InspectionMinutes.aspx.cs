using LIMS.DAL;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class InspectionMinutes : System.Web.UI.Page
    {
        private const string DocumentNo = "TSQ-IAT-FM-035";
        private const string RevisionNo = "01";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtMinutesDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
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

            DataTable rows = FilledItems("PersonName");
            if (rows.Rows.Count == 0)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Please fill at least one row.";
                return;
            }

            IAT objCM = new IAT();

            try
            {
                objCM.InsertInspectionMinutes(
                    ddlDeptCode.SelectedValue,
                    DateTime.Parse(txtMinutesDate.Text.Trim()),
                    txtCity.Text.Trim(),
                    txtSubject.Text.Trim(),
                    txtLocation.Text.Trim(),
                    txtScope.Text.Trim(),
                    txtExecutorName.Text.Trim(),
                    txtRequesterName.Text.Trim(),
                    txtWitnesses.Text.Trim(),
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
            txtCity.Text = "";
            txtSubject.Text = "";
            txtLocation.Text = "";
            txtScope.Text = "";
            txtExecutorName.Text = "";
            txtRequesterName.Text = "";
            txtWitnesses.Text = "";
            ddlDeptCode.SelectedIndex = 0;
            txtMinutesDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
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
            dt.Columns.Add("PartyName");
            dt.Columns.Add("PersonName");
            dt.Columns.Add("Position");
            for (int i = 0; i < rows; i++) dt.Rows.Add(dt.NewRow());
            return dt;
        }

        private DataTable CollectItems()
        {
            DataTable dt = NewItems(0);
            foreach (RepeaterItem ri in rptItems.Items)
            {
                DataRow r = dt.NewRow();
                r["PartyName"] = ((TextBox)ri.FindControl("txtPartyName")).Text.Trim();
                r["PersonName"] = ((TextBox)ri.FindControl("txtPersonName")).Text.Trim();
                r["Position"] = ((TextBox)ri.FindControl("txtPosition")).Text.Trim();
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