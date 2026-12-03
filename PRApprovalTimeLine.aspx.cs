using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class PRApprovalTimeLine : System.Web.UI.Page
    {
        DAL.CM _cm = new DAL.CM();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int prID;

                if (int.TryParse(Request.QueryString["PRID"], out prID))
                {
                   BindApprovalTimeline(prID);
                }
            }

        }
        private DataTable _approvalData;

        private void BindApprovalTimeline(int prID)
        {
            _approvalData = _cm.GetPRApprovalTimeline(prID);

            if (_approvalData == null || _approvalData.Rows.Count == 0)
            {
                pnlNoHistory.Visible = true;
                rptApprovalTimeline.DataSource = null;
                rptApprovalTimeline.DataBind();
                return;
            }

            pnlNoHistory.Visible = false;

            // Get unique PR items
            DataTable dtItems = _approvalData.DefaultView.ToTable(
                true,
                "PurchaseRequisitionID",
                "ItemCode",
                "ItemName"
            );

            rptApprovalTimeline.DataSource = dtItems;
            rptApprovalTimeline.DataBind();
        }
        protected void rptApprovalTimeline_ItemDataBound(
       object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item &&
                e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            if (_approvalData == null)
                return;

            DataRowView row = (DataRowView)e.Item.DataItem;

            int detailID = Convert.ToInt32(
                row["PurchaseRequisitionID"]);

            DataRow[] historyRows = _approvalData.Select(
                "PurchaseRequisitionID = " + detailID +
                " AND PRHistoryID IS NOT NULL",
                "ApprovalLevel ASC, createddate ASC");

            DataTable itemHistory = _approvalData.Clone();

            foreach (DataRow historyRow in historyRows)
            {
                itemHistory.ImportRow(historyRow);
            }

            string itemStatus = "Not Started";

            if (itemHistory.Rows.Count > 0)
            {
                DataRow[] activeRows = itemHistory.Select(
                    "IsSkipped IS NULL OR IsSkipped = 0");

                if (activeRows.Length == 0)
                    itemStatus = "Skipped";
                else if (activeRows.Any(r =>
                    r["Status"] != DBNull.Value &&
                    Convert.ToInt32(r["Status"]) == 1))
                    itemStatus = "Approval Pending";
                else if (activeRows.Any(r =>
                    r["Status"] != DBNull.Value &&
                    Convert.ToInt32(r["Status"]) == 0))
                    itemStatus = "Pending";
                else if (activeRows.All(r =>
                    r["Status"] != DBNull.Value &&
                    Convert.ToInt32(r["Status"]) == 2))
                    itemStatus = "Approved";
                else
                    itemStatus = "In Progress";
            }

            Label lblItemStatus =
                (Label)e.Item.FindControl("lblItemStatus");

            if (lblItemStatus != null)
                lblItemStatus.Text = itemStatus;

            Repeater rptItemApproval =
                (Repeater)e.Item.FindControl("rptItemApproval");

            rptItemApproval.DataSource = itemHistory;
            rptItemApproval.DataBind();
        }
        public string GetTimelineClass(object status, object isSkipped)
        {
            if (isSkipped != DBNull.Value &&
                isSkipped != null &&
                Convert.ToInt32(isSkipped) == 1)
                return "waiting";

            if (status == null || status == DBNull.Value)
                return "waiting";

            int s = Convert.ToInt32(status);

            switch (s)
            {
                case 2:
                    return "approved";

                case 0:
                case 1:
                    return "pending";

                default:
                    return "waiting";
            }
        }
        public string GetTimelineIcon(object status, object isSkipped)
        {
            if (isSkipped != DBNull.Value &&
                isSkipped != null &&
                Convert.ToInt32(isSkipped) == 1)
                return "↷";

            if (status == null || status == DBNull.Value)
                return "○";

            int s = Convert.ToInt32(status);

            switch (s)
            {
                case 2:
                    return "✓";

                case 0:
                    return "◷";

                case 1:
                    return "⌛";

                default:
                    return "○";
            }
        }
        public string GetTimelineStatus(object status, object isSkipped)
        {
            if (isSkipped != DBNull.Value &&
                isSkipped != null &&
                Convert.ToInt32(isSkipped) == 1)
                return "Skipped";

            if (status == null || status == DBNull.Value)
                return "Not Processed";

            int s = Convert.ToInt32(status);

            switch (s)
            {
                case 2:
                    return "Approved";

                case 1:
                    return "Pending Approval";

                case 0:
                    return "Assignment Pending";

                default:
                    return "Unknown";
            }
        }
    }
}