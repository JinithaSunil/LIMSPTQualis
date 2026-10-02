using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class SampleList_Certification : System.Web.UI.Page
    {
        DAL.CM _cm = new DAL.CM();
        DAL.IAT _iat = new DAL.IAT();

        const int STATUS_CRF_RECEIVED = 6;
        const int STATUS_ACCEPTED_BY_LAB = 21;   
        const int STATUS_CRF_REJECTED = 1001;
        const string ALLOCATION_PAGE = "AllocateMultiple_Certification.aspx";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Usertype"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (Session["EmployeeName"] != null)
            {
                Label lblUserName = (Label)Master.FindControl("lblUserName");
                lblUserName.Text = Session["EmployeeName"].ToString();
            }
            if (Session["Email"] != null)
            {
                Label lblUserEmail = (Label)Master.FindControl("lblUserEmail");
                lblUserEmail.Text = Session["Email"].ToString();
            }

            if (!Page.IsPostBack)
            {
                BindYear();
                ddlYear.Items.FindByValue(DateTime.Now.Year.ToString()).Selected = true;
                ddlMonth.Items.FindByValue(DateTime.Now.Month.ToString()).Selected = true;
                BindSampleList();
            }
        }

        protected void BindYear()
        {
            List<int> years = new List<int>();
            int currentYear = DateTime.Now.Year;
            for (int year = currentYear; year >= currentYear - 5; year--)
                years.Add(year);

            ddlYear.DataSource = years;
            ddlYear.DataBind();
            ddlYear.Items.Insert(0, "Select Year");
        }

        private void BindSampleList()
        {
            if (Session["Type"] == null || ddlYear.SelectedIndex == 0 || ddlMonth.SelectedIndex == 0)
                return;

            int year = Convert.ToInt32(ddlYear.SelectedValue);
            int month = Convert.ToInt32(ddlMonth.SelectedValue);

            int orgId = Convert.ToInt32(Session["OrganizationID"].ToString());
            string deptIds = "";
            if (Session["Type"].ToString() != "Others")
            {
                deptIds = Session["DepartmentID"].ToString();
                if (deptIds == "2") deptIds = "2,4";
                else if (deptIds == "4") deptIds = "4,1";
            }
            DataTable dt = _iat.GetCertificationInquiryList(deptIds, orgId, year, month);
            gvSampleList.DataSource = dt;
            gvSampleList.DataBind();
        }

        private bool IsLabHead()
        {
            // ASSUMPTION: RoleID 1 and 2 are the roles that could allocate in SampleList.aspx
            int roleId = Convert.ToInt32(Session["RoleID"].ToString());
            return roleId == 1 || roleId == 2;
        }

        protected void gvSampleList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;

            Button btnAccept = (Button)e.Row.FindControl("btnAccept");
            Button btnReject = (Button)e.Row.FindControl("btnReject");
            Button btnAllocate = (Button)e.Row.FindControl("btnAllocate");
            HyperLink hypCustCRF = (HyperLink)e.Row.FindControl("hypCustCRF");

            int statusId = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "InquiryStatusId"));
            int inquiryId = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "InquiryId"));

            string deptCode = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DepartmentCode")).Trim().ToUpper();
            switch (deptCode)
            {
                case "IAT_LIGHTING":
                    hypCustCRF.NavigateUrl = "~/CreateRequestCustomerFM_IAT.aspx?ID=" + inquiryId;
                    hypCustCRF.Visible = true;
                    break;
                case "IAT_TEXTILE":
                    hypCustCRF.NavigateUrl = "~/CreateRequestCustomerFM_Textile.aspx?ID=" + inquiryId;
                    hypCustCRF.Visible = true;
                    break;
                default:
                    hypCustCRF.Visible = false;   // no form saved / unknown type
                    break;
            }

            btnAccept.Visible = false;
            btnReject.Visible = false;
            btnAllocate.Visible = false;

            bool labHead = IsLabHead();
            switch (statusId)
            {
                case STATUS_CRF_RECEIVED:
                    btnAccept.Visible = labHead;
                    btnReject.Visible = labHead;
                    break;
                case STATUS_ACCEPTED_BY_LAB:
                    btnAllocate.Visible = labHead;   // accepted earlier but not yet allocated
                    break;
                case STATUS_CRF_REJECTED:
                default:
                    break;
            }
        }

        protected void gvSampleList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index;
            if (!int.TryParse(e.CommandArgument.ToString(), out index)) return;

            int inquiryId = int.Parse(gvSampleList.DataKeys[index]["InquiryId"].ToString());

            switch (e.CommandName)
            {
                case "Accept":
                    _cm.inquiryId = inquiryId;
                    _cm.inquiryStatusId = STATUS_ACCEPTED_BY_LAB;
                    _cm.UpdateInquiryStatus(_cm);
                    Session["InquiryID"] = inquiryId;
                    Response.Redirect(ALLOCATION_PAGE + "?ID=" + inquiryId);
                    break;

                case "Reject":
                    _cm.inquiryId = inquiryId;
                    _cm.inquiryStatusId = STATUS_CRF_REJECTED;
                    _cm.UpdateInquiryStatus(_cm);
                    BindSampleList();
                    break;
                case "Allocate":
                    Session["InquiryID"] = inquiryId;
                    Response.Redirect(ALLOCATION_PAGE + "?ID=" + inquiryId);
                    break;
            }
        }

        protected void ddlYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlMonth.SelectedIndex == 0) ddlMonth.BorderColor = Color.Red;
            else BindSampleList();
        }

        protected void ddlMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlMonth.SelectedIndex == 0) ddlMonth.BorderColor = Color.Red;
            else BindSampleList();
        }
    }
}
