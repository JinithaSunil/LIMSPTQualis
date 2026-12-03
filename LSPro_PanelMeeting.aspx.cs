using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class LSPro_PanelMeeting : Page
    {
        private readonly LSPro_PanelBLL _panelBLL = new LSPro_PanelBLL();

        private int OrganizationID => Convert.ToInt32(Session["OrganizationID"]);
        private int UserID => Convert.ToInt32(Session["UserID"]);

        private int PanelReviewID =>
            int.TryParse(hfPanelReviewID.Value, out int id) ? id : 0;

        private int PanelMeetingID =>
            int.TryParse(hfPanelMeetingID.Value, out int id) ? id : 0;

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

                LoadMeetings();
            }
        }

        protected void btnSaveMeeting_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime? meetingDate = null;

                if (!string.IsNullOrWhiteSpace(txtMeetingDate.Text))
                    meetingDate = DateTime.Parse(txtMeetingDate.Text);

                int savedID = _panelBLL.SavePanelMeeting(
                    PanelMeetingID,
                    PanelReviewID,
                    txtMeetingNumber.Text,
                    meetingDate,
                    ddlMeetingMode.SelectedValue,
                    txtMeetingLocation.Text,
                    txtMeetingLink.Text,
                    txtAgenda.Text,
                    txtMeetingMinutes.Text,
                    ddlMeetingStatus.SelectedValue,
                    OrganizationID,
                    UserID);

                hfPanelMeetingID.Value = savedID.ToString();

                LoadMeetings();
                ShowMessage("Panel meeting saved successfully.", true);
            }
            catch (Exception ex)
            {
                ShowMessage("Unable to save meeting: " + ex.Message, false);
            }
        }

        private void LoadMeetings()
        {
            gvMeetings.DataSource =
                _panelBLL.GetPanelMeetings(PanelReviewID, OrganizationID);

            gvMeetings.DataBind();
        }

        protected void gvMeetings_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "ViewMeeting" ||
                !int.TryParse(Convert.ToString(e.CommandArgument), out int id))
                return;

            DataTable dt = _panelBLL.GetPanelMeetings(
                PanelReviewID, OrganizationID);

            DataRow[] rows = dt.Select("PanelMeetingID = " + id);

            if (rows.Length == 0)
                return;

            DataRow row = rows[0];

            hfPanelMeetingID.Value = id.ToString();
            txtMeetingNumber.Text = Convert.ToString(row["MeetingNumber"]);

            txtMeetingDate.Text = row["MeetingDate"] == DBNull.Value
                ? ""
                : Convert.ToDateTime(row["MeetingDate"]).ToString("yyyy-MM-ddTHH:mm");

            SelectIfExists(ddlMeetingMode, Convert.ToString(row["MeetingMode"]));
            SelectIfExists(ddlMeetingStatus, Convert.ToString(row["MeetingStatus"]));

            txtMeetingLocation.Text = Convert.ToString(row["MeetingLocation"]);
            txtMeetingLink.Text = Convert.ToString(row["MeetingLink"]);
            txtAgenda.Text = Convert.ToString(row["Agenda"]);
            txtMeetingMinutes.Text = Convert.ToString(row["MeetingMinutes"]);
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