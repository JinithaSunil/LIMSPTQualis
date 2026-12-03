using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class LSPro_PanelReview : Page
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
                int applicationID;
                if (int.TryParse(Request.QueryString["ApplicationID"], out applicationID))
                    txtApplicationID.Text = applicationID.ToString();

                LoadPanelReviewHistory();

                if (int.TryParse(Request.QueryString["PanelReviewID"], out int reviewID))
                    LoadPanelReview(reviewID);
            }
        }

        protected void btnSaveReview_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtApplicationID.Text, out int applicationID) ||
                    applicationID <= 0)
                {
                    ShowMessage("Invalid Application ID.", false);
                    return;
                }

                DateTime? reviewDate = ParseDate(txtReviewDate.Text);

                string reviewNumber = txtPanelReviewNumber.Text.Trim();

                if (string.IsNullOrWhiteSpace(reviewNumber))
                    reviewNumber = "PR-" + DateTime.Now.ToString("yyyyMMddHHmmss");

                int savedID = _panelBLL.SavePanelReview(
                    PanelReviewID,
                    applicationID,
                    reviewNumber,
                    reviewDate,
                    txtReviewSummary.Text,
                    ddlReviewStatus.SelectedValue,
                    OrganizationID,
                    UserID);

                hfPanelReviewID.Value = savedID.ToString();

                LoadPanelReviewHistory();

                ShowMessage("Panel Review saved successfully.", true);
            }
            catch (Exception ex)
            {
                ShowMessage("Unable to save Panel Review: " + ex.Message, false);
            }
        }

        private void LoadPanelReview(int id)
        {
            DataTable dt = _panelBLL.GetPanelReview(id, OrganizationID);

            if (dt.Rows.Count == 0)
            {
                ShowMessage("Panel Review not found.", false);
                return;
            }

            DataRow row = dt.Rows[0];

            hfPanelReviewID.Value = Convert.ToString(row["PanelReviewID"]);
            txtApplicationID.Text = Convert.ToString(row["ApplicationID"]);
            txtPanelReviewNumber.Text = Convert.ToString(row["PanelReviewNumber"]);
            txtReviewSummary.Text = Convert.ToString(row["ReviewSummary"]);
            ddlReviewStatus.SelectedValue = Convert.ToString(row["ReviewStatus"]);

            txtReviewDate.Text = row["ReviewDate"] == DBNull.Value
                ? ""
                : Convert.ToDateTime(row["ReviewDate"]).ToString("yyyy-MM-dd");
        }

        private void LoadPanelReviewHistory()
        {
            if (!int.TryParse(txtApplicationID.Text, out int applicationID))
                return;

            gvPanelReview.DataSource =
                _panelBLL.GetPanelReviewList(applicationID, OrganizationID);

            gvPanelReview.DataBind();
        }

        protected void gvPanelReview_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewReview" &&
                int.TryParse(Convert.ToString(e.CommandArgument), out int id))
            {
                LoadPanelReview(id);
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            hfPanelReviewID.Value = "";
            txtPanelReviewNumber.Text = "";
            txtReviewDate.Text = "";
            txtReviewSummary.Text = "";
            ddlReviewStatus.SelectedValue = "Draft";
        }

        private DateTime? ParseDate(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            return DateTime.ParseExact(
                value, "yyyy-MM-dd", CultureInfo.InvariantCulture);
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