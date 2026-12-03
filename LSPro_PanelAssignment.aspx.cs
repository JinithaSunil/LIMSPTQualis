using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class LSPro_PanelAssignment : Page
    {
        private readonly LSPro_PanelBLL _panelBLL = new LSPro_PanelBLL();

        private int OrganizationID => Convert.ToInt32(Session["OrganizationID"]);
        private int UserID => Convert.ToInt32(Session["UserID"]);

        private int PanelReviewID =>
            int.TryParse(hfPanelReviewID.Value, out int id) ? id : 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null || Session["OrganizationID"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                hfPanelReviewID.Value = Request.QueryString["PanelReviewID"] ?? "";

                if (PanelReviewID <= 0)
                {
                    ShowMessage("Panel Review reference is missing.", false);
                    return;
                }

                BindEmployees();
                LoadPanelMembers();
            }
        }

        private void BindEmployees()
        {
            // Replace this with your existing employee lookup BLL method.
            DataTable dt = GetEmployeesForDropdown();

            ddlEmployee.DataSource = dt;
            ddlEmployee.DataTextField = "EmployeeName";
            ddlEmployee.DataValueField = "EmployeeID";
            ddlEmployee.DataBind();

            ddlEmployee.Items.Insert(0,
                new ListItem("-- Select Employee --", ""));
        }

        private DataTable GetEmployeesForDropdown()
        {
            // Connect this to the existing employee lookup in your project.
            throw new NotImplementedException(
                "Replace with your existing employee lookup BLL method.");
        }

        protected void btnSaveMember_Click(object sender, EventArgs e)
        {
            try
            {
                if (PanelReviewID <= 0)
                {
                    ShowMessage("Invalid Panel Review.", false);
                    return;
                }

                if (!int.TryParse(ddlEmployee.SelectedValue, out int employeeID))
                {
                    ShowMessage("Please select an employee.", false);
                    return;
                }

                bool chairperson = chkChairperson.Checked;

                if (chairperson && ddlPanelRole.SelectedValue != "Chairperson")
                {
                    ShowMessage("Select the Chairperson role for the chairperson.", false);
                    return;
                }

                int savedID = _panelBLL.SavePanelMember(
                    Convert.ToInt32(hfPanelMemberID.Value == ""
                        ? "0" : hfPanelMemberID.Value),
                    PanelReviewID,
                    employeeID,
                    ddlPanelRole.SelectedValue,
                    chairperson,
                    chkConflict.Checked,
                    txtConflictRemarks.Text,
                    "Assigned",
                    OrganizationID,
                    UserID);

                hfPanelMemberID.Value = savedID.ToString();

                LoadPanelMembers();
                ShowMessage("Panel member saved successfully.", true);
            }
            catch (Exception ex)
            {
                ShowMessage("Unable to save panel member: " + ex.Message, false);
            }
        }

        private void LoadPanelMembers()
        {
            gvPanelMembers.DataSource =
                _panelBLL.GetPanelMembers(PanelReviewID, OrganizationID);

            gvPanelMembers.DataBind();
        }

        protected void gvPanelMembers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "EditMember" ||
                !int.TryParse(Convert.ToString(e.CommandArgument), out int id))
                return;

            DataTable dt = _panelBLL.GetPanelMembers(PanelReviewID, OrganizationID);
            DataRow[] rows = dt.Select("PanelMemberID = " + id);

            if (rows.Length == 0)
                return;

            DataRow row = rows[0];

            hfPanelMemberID.Value = id.ToString();
            ddlEmployee.SelectedValue = Convert.ToString(row["EmployeeID"]);
            ddlPanelRole.SelectedValue = Convert.ToString(row["PanelRole"]);
            chkChairperson.Checked = Convert.ToBoolean(row["IsChairperson"]);
            chkConflict.Checked = Convert.ToBoolean(row["ConflictOfInterest"]);
            txtConflictRemarks.Text = Convert.ToString(row["ConflictRemarks"]);
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            hfPanelMemberID.Value = "";
            ddlEmployee.SelectedIndex = 0;
            chkChairperson.Checked = false;
            chkConflict.Checked = false;
            txtConflictRemarks.Text = "";
        }

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = success
                ? "alert alert-success d-block"
                : "alert alert-danger d-block";
        }
    }
}