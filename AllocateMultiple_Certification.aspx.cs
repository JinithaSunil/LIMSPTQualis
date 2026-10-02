using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class AllocateMultiple_Certification : System.Web.UI.Page
    {
        DAL.CM _cm = new DAL.CM();
        DAL.IAT _iat = new DAL.IAT();

        const int STATUS_ALLOCATED_FOR_TESTING = 19;
        const string LIST_PAGE = "SampleList_Certification.aspx";   // ASSUMPTION: where to go after Submit

        DataTable _dtOfficers;
        DataTable _dtAllocations;

        int InquiryID
        {
            get
            {
                int id;
                if (int.TryParse(Request.QueryString["ID"], out id)) return id;
                if (Session["InquiryID"] != null && int.TryParse(Session["InquiryID"].ToString(), out id)) return id;
                return 0;
            }
        }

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

            // ASSUMPTION: only RoleID 1/2 (lab head) can allocate
            int roleId = Session["RoleID"] != null ? Convert.ToInt32(Session["RoleID"].ToString()) : 0;
            if (roleId != 1 && roleId != 2)
            {
                Response.Redirect(LIST_PAGE);
                return;
            }

            if (!Page.IsPostBack)
            {
                if (InquiryID == 0)
                {
                    Response.Redirect(LIST_PAGE);
                    return;
                }
                BindAllOfficersDropdown();
                BindReportList();
            }
        }

        // ---------- helpers ----------
        private DataTable GetOfficers()
        {
            if (_dtOfficers == null)
            {
                int supervisorId = Convert.ToInt32(Session["EmployeeID"].ToString());
                _dtOfficers = _cm.GetEmployeeDetails(supervisorId, true);
            }
            return _dtOfficers;
        }

        private DataTable GetAllocations()
        {
            if (_dtAllocations == null)
                _dtAllocations = _iat.GetCertificationAllocations(InquiryID);
            return _dtAllocations;
        }

        private void Alert(string msg)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(),
                "alert('" + msg.Replace("'", "\\'") + "');", true);
        }

        private List<int> GetSelectedIds(ListBox lst)
        {
            List<int> ids = new List<int>();
            foreach (ListItem item in lst.Items)
            {
                int id;
                if (item.Selected && int.TryParse(item.Value, out id)) ids.Add(id);
            }
            return ids;
        }

        // ---------- binding ----------
        private void BindAllOfficersDropdown()
        {
            DataTable dt = GetOfficers();
            lstAllocateAll.DataSource = dt;
            lstAllocateAll.DataTextField = "EmployeeName";
            lstAllocateAll.DataValueField = "ID1";   // same value field as SampleList / AllocateMultiple
            lstAllocateAll.DataBind();
        }

        private void BindReportList()
        {
            _dtAllocations = null;   // always reload from DB
            DataTable dt = _iat.GetCertificationReportsForAllocation(InquiryID);
            gvSampleList.DataSource = dt;
            gvSampleList.DataBind();
        }

        protected void gvSampleList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;

            ListBox lstOfficers = (ListBox)e.Row.FindControl("lstOfficers");
            Label lblAllocated = (Label)e.Row.FindControl("lblAllocated");
            Label lblStatusName = (Label)e.Row.FindControl("lblStatusName");

            int reportId = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "ReportID"));

            lstOfficers.DataSource = GetOfficers();
            lstOfficers.DataTextField = "EmployeeName";
            lstOfficers.DataValueField = "ID1";
            lstOfficers.DataBind();

            // pre-select officers already allocated to this report
            List<string> names = new List<string>();
            DataTable dtAlloc = GetAllocations();
            if (dtAlloc != null && dtAlloc.Columns.Contains("ReportID"))
            {
                foreach (DataRow dr in dtAlloc.Select("ReportID = " + reportId))
                {
                    ListItem li = lstOfficers.Items.FindByValue(dr["EmployeeId"].ToString());
                    if (li != null)
                    {
                        li.Selected = true;
                        names.Add(li.Text);
                    }
                }
            }

            lblAllocated.Text = names.Count > 0 ? string.Join(", ", names.ToArray()) : "-";
            lblStatusName.Text = names.Count > 0 ? "Allocated For Testing" : "Pending Allocation";
        }

        // ---------- save one report ----------
        protected void gvSampleList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "AllocateReport") return;

            int index = int.Parse(e.CommandArgument.ToString());
            int reportId = int.Parse(gvSampleList.DataKeys[index]["ReportID"].ToString());
            int departmentId = int.Parse(gvSampleList.DataKeys[index]["DepartmentID"].ToString());

            ListBox lstOfficers = (ListBox)gvSampleList.Rows[index].FindControl("lstOfficers");
            List<int> selected = GetSelectedIds(lstOfficers);

            if (selected.Count == 0)
            {
                lstOfficers.BackColor = Color.LightPink;
                Alert("Please select at least one officer to allocate.");
                return;
            }

            int supervisorId = Convert.ToInt32(Session["EmployeeID"].ToString());
            int orgId = Convert.ToInt32(Session["OrganizationID"].ToString());

            // removeUnselected = true -> the selection in the list becomes the final officer list for this report
            _iat.SaveCertificationAllocations(InquiryID, reportId, departmentId, supervisorId, orgId, selected, true);

            BindReportList();
            Alert("Allocation saved successfully.");
        }

        // ---------- allocate selected officers to every report ----------
        protected void btnAllocateAll_Click(object sender, EventArgs e)
        {
            List<int> selected = GetSelectedIds(lstAllocateAll);
            if (selected.Count == 0)
            {
                lstAllocateAll.BackColor = Color.LightPink;
                Alert("Please select at least one officer to allocate.");
                return;
            }
            lstAllocateAll.BackColor = Color.Empty;

            int supervisorId = Convert.ToInt32(Session["EmployeeID"].ToString());
            int orgId = Convert.ToInt32(Session["OrganizationID"].ToString());

            for (int i = 0; i < gvSampleList.Rows.Count; i++)
            {
                int reportId = int.Parse(gvSampleList.DataKeys[i]["ReportID"].ToString());
                int departmentId = int.Parse(gvSampleList.DataKeys[i]["DepartmentID"].ToString());

                // removeUnselected = false -> only ADD these officers, keep existing ones
                _iat.SaveCertificationAllocations(InquiryID, reportId, departmentId, supervisorId, orgId, selected, false);
            }

            BindReportList();
            Alert("Bulk allocation completed successfully.");
        }

        // ---------- submit: all reports allocated -> change inquiry status ----------
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            int pending = _iat.GetCertificationUnallocatedReportCount(InquiryID);
            if (pending > 0)
            {
                Alert(pending + " report(s) still have no officer allocated.");
                return;
            }

            _cm.inquiryId = InquiryID;
            _cm.inquiryStatusId = STATUS_ALLOCATED_FOR_TESTING;
            _cm.UpdateInquiryStatus(_cm);

            Response.Redirect(LIST_PAGE);
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect(LIST_PAGE);
        }
    }
}
