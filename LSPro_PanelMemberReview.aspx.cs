using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class LSPro_PanelMemberReview : Page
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

                BindPanelMembers();
                LoadMemberReviewHistory();
            }
        }

        private void BindPanelMembers()
        {
            DataTable dt = _panelBLL.GetPanelMembers(
                PanelReviewID, OrganizationID);

            ddlPanelMember.DataSource = dt;
            ddlPanelMember.DataTextField = "EmployeeName";
            ddlPanelMember.DataValueField = "PanelMemberID";
            ddlPanelMember.DataBind();

            ddlPanelMember.Items.Insert(0,
                new ListItem("-- Select Panel Member --", ""));
        }

        protected void ddlPanelMember_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(ddlPanelMember.SelectedValue, out int memberID))
                return;

            hfPanelMemberID.Value = memberID.ToString();

            DataTable dt = _panelBLL.GetPanelMemberReview(
                PanelReviewID, memberID, OrganizationID);

            if (dt.Rows.Count == 0)
            {
                hfPanelMemberReviewID.Value = "0";
                ClearReviewFields();
                return;
            }

            DataRow row = dt.Rows[0];

            hfPanelMemberReviewID.Value =
                Convert.ToString(row["PanelMemberReviewID"]);

            txtReviewDate.Text = row["ReviewDate"] == DBNull.Value
                ? ""
                : Convert.ToDateTime(row["ReviewDate"]).ToString("yyyy-MM-dd");

            txtTechnicalComments.Text = Convert.ToString(row["TechnicalComments"]);
            txtAuditComments.Text = Convert.ToString(row["AuditComments"]);
            txtLaboratoryComments.Text = Convert.ToString(row["LaboratoryComments"]);
            txtAdditionalInformation.Text =
                Convert.ToString(row["AdditionalInformationRequired"]);

            SelectIfExists(ddlRecommendation,
                Convert.ToString(row["MemberRecommendation"]));

            SelectIfExists(ddlReviewStatus,
                Convert.ToString(row["ReviewStatus"]));
        }

        protected void btnSaveReview_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(ddlPanelMember.SelectedValue, out int memberID))
                {
                    ShowMessage("Please select a panel member.", false);
                    return;
                }

                DateTime? reviewDate = null;

                if (!string.IsNullOrWhiteSpace(txtReviewDate.Text))
                {
                    reviewDate = DateTime.ParseExact(
                        txtReviewDate.Text, "yyyy-MM-dd",
                        CultureInfo.InvariantCulture);
                }

                int reviewID = Convert.ToInt32(
                    string.IsNullOrWhiteSpace(hfPanelMemberReviewID.Value)
                        ? "0" : hfPanelMemberReviewID.Value);

                int savedID = _panelBLL.SavePanelMemberReview(
                    reviewID,
                    PanelReviewID,
                    memberID,
                    reviewDate,
                    txtTechnicalComments.Text,
                    txtAuditComments.Text,
                    txtLaboratoryComments.Text,
                    txtAdditionalInformation.Text,
                    ddlRecommendation.SelectedValue,
                    ddlReviewStatus.SelectedValue,
                    OrganizationID,
                    UserID);

                hfPanelMemberReviewID.Value = savedID.ToString();

                LoadMemberReviewHistory();
                ShowMessage("Member review saved successfully.", true);
            }
            catch (Exception ex)
            {
                ShowMessage("Unable to save member review: " + ex.Message, false);
            }
        }

        private void LoadMemberReviewHistory()
        {
            gvMemberReviews.DataSource =
                _panelBLL.GetPanelMemberReviewList(
                    PanelReviewID, OrganizationID);

            gvMemberReviews.DataBind();
        }

        private void ClearReviewFields()
        {
            txtReviewDate.Text = "";
            txtTechnicalComments.Text = "";
            txtAuditComments.Text = "";
            txtLaboratoryComments.Text = "";
            txtAdditionalInformation.Text = "";
            ddlRecommendation.SelectedIndex = 0;
            ddlReviewStatus.SelectedValue = "Pending";
        }

        private void SelectIfExists(DropDownList ddl, string value)
        {
            if (ddl.Items.FindByValue(value) != null)
                ddl.SelectedValue = value;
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