using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using LIMS.DAL;

namespace LIMS
{
    public partial class InspectionPlan : Page
    {
        private const int IATDepartmentID = 4013;
        private const string DeptCodeLighting = "IAT_LIGHTING";
        private const string DeptCodeTextile = "IAT_TEXTILE";

        // Looked up by name in Status_certification (ID + position are resolved in IAT.AdvanceCertificationStatus)
        private const string StatusInspectionPlanGenerated = "Inspection Plan Generated";

        private DataTable InspectorTable
        {
            get
            {
                if (ViewState["InspectorTable"] == null)
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add("SNo", typeof(int));
                    dt.Columns.Add("InspectorName", typeof(string));
                    dt.Rows.Add(1, "");
                    ViewState["InspectorTable"] = dt;
                }
                return (DataTable)ViewState["InspectorTable"];
            }
            set { ViewState["InspectorTable"] = value; }
        }

        private DataTable ScheduleTable
        {
            get
            {
                if (ViewState["ScheduleTable"] == null)
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add("SNo", typeof(int));
                    dt.Columns.Add("DayLabel", typeof(string));
                    dt.Columns.Add("ScheduleDate", typeof(DateTime));
                    dt.Columns.Add("TimeSlot", typeof(string));
                    dt.Columns.Add("PersonInCharge", typeof(string));
                    dt.Columns.Add("Activity", typeof(string));
                    dt.Rows.Add(1, "Day 1", DBNull.Value, "", "", "");
                    ViewState["ScheduleTable"] = dt;
                }
                return (DataTable)ViewState["ScheduleTable"];
            }
            set { ViewState["ScheduleTable"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["ID"] == null)
                {
                    Response.Redirect("Login.aspx");
                    return;
                }

                int inquiryId;
                if (!int.TryParse(Request.QueryString["ID"], out inquiryId))
                {
                    Response.Redirect("Login.aspx");
                    return;
                }

                hdInquiryId.Value = inquiryId.ToString();
                hdRequestId.Value = inquiryId.ToString(); // RequestId == InquiryId, same convention as booking form pages

                txtDate.Text = DateTime.Now.ToString("yyyy-MM-dd");

                LoadPrefillData(inquiryId);
                PrefillInspectorsFromAllocation(inquiryId);

                BindInspectorGrid();
                BindScheduleGrid();
            }
        }

        private void LoadPrefillData(int inquiryId)
        {
            IAT objCM = new IAT();

            DataTable dtPrefill = objCM.GetInspectionPlanPrefillData(inquiryId);
            if (dtPrefill.Rows.Count > 0)
            {
                DataRow row = dtPrefill.Rows[0];

                string departmentCode = row["DepartmentCode"] == DBNull.Value ? "" : row["DepartmentCode"].ToString();
                hdDepartmentCode.Value = departmentCode;
                hdDepartmentId.Value = row["DepartmentID"] == DBNull.Value ? IATDepartmentID.ToString() : row["DepartmentID"].ToString();
                hdProductSubCategoryId.Value = row["productSubCategoryID"] == DBNull.Value ? "0" : row["productSubCategoryID"].ToString();

                txtCompanyName.Text = row["CompanyName"] == DBNull.Value ? "" : row["CompanyName"].ToString();
                txtCompanyAddress.Text = row["CompanyAddress"] == DBNull.Value ? "" : row["CompanyAddress"].ToString();

                // Common fields (IATCommonFields) - same JSON shape written by both PJU and Textile booking forms
                if (row["IATFieldsJson"] != DBNull.Value)
                {
                    var common = DAL.JsonFieldHelper.FromJson<DAL.IATCommonFields>(row["IATFieldsJson"]);
                    txtInspectionLocation.Text = common.InspectionLocation ?? "";
                    if (common.RequestedInspectionDate.HasValue)
                        txtDate.Text = common.RequestedInspectionDate.Value.ToString("yyyy-MM-dd");
                }

                if (departmentCode == DeptCodeTextile)
                {
                    pnlTextileDetails.Visible = true;

                    txtItemStyleNo.Text = row["ItemStyleNo"] == DBNull.Value ? "" : row["ItemStyleNo"].ToString();
                    txtPONumber.Text = row["PONo"] == DBNull.Value ? "" : row["PONo"].ToString();

                    if (row["IATTXTFieldsJson"] != DBNull.Value)
                    {
                        var textileDept = DAL.JsonFieldHelper.FromJson<DAL.TextileDeptFields>(row["IATTXTFieldsJson"]);
                        txtProductDescription.Text = textileDept.ProductDescription ?? "";
                        txtQuantity.Text = textileDept.ShipmentQty ?? "";
                    }
                }
                else
                {
                    pnlTextileDetails.Visible = false;
                }
            }

            // Auto-suggest Inspection Type from whichever tests/services were selected on the booking form
            DataTable dtTests = objCM.GetRequestedTestParameters(inquiryId);
            if (dtTests.Rows.Count > 0)
            {
                var names = dtTests.AsEnumerable()
                    .Select(r => r.Field<string>("TestParameter"))
                    .Where(n => !string.IsNullOrWhiteSpace(n));
                txtInspectionType.Text = string.Join(", ", names);
            }
        }

        // One inspector row per officer allocated to this inquiry (Allocation table)
        private void PrefillInspectorsFromAllocation(int inquiryId)
        {
            DataTable dtOfficers = new IAT().GetAllocatedInspectors(inquiryId);
            if (dtOfficers.Rows.Count == 0) return;   // keep the default single empty row

            DataTable dt = new DataTable();
            dt.Columns.Add("SNo", typeof(int));
            dt.Columns.Add("InspectorName", typeof(string));
            int sNo = 1;
            foreach (DataRow r in dtOfficers.Rows)
                dt.Rows.Add(sNo++, r["EmployeeName"].ToString());

            InspectorTable = dt;
        }

        private void BindInspectorGrid()
        {
            gvInspector.DataSource = InspectorTable;
            gvInspector.DataBind();
        }

        private void BindScheduleGrid()
        {
            gvSchedule.DataSource = ScheduleTable;
            gvSchedule.DataBind();
        }

        private void SyncInspectorTableFromGrid()
        {
            DataTable dt = InspectorTable;
            foreach (GridViewRow row in gvInspector.Rows)
            {
                if (row.RowType != DataControlRowType.DataRow) continue;
                int sNo = Convert.ToInt32(gvInspector.DataKeys[row.RowIndex].Value);
                TextBox txtInspectorName = (TextBox)row.FindControl("txtInspectorName");
                DataRow dr = dt.Select("SNo = " + sNo).FirstOrDefault();
                if (dr != null)
                {
                    dr["InspectorName"] = txtInspectorName.Text.Trim();
                }
            }
        }

        private void SyncScheduleTableFromGrid()
        {
            DataTable dt = ScheduleTable;
            foreach (GridViewRow row in gvSchedule.Rows)
            {
                if (row.RowType != DataControlRowType.DataRow) continue;
                int sNo = Convert.ToInt32(gvSchedule.DataKeys[row.RowIndex].Value);
                TextBox txtDayLabel = (TextBox)row.FindControl("txtDayLabel");
                TextBox txtScheduleDate = (TextBox)row.FindControl("txtScheduleDate");
                TextBox txtTimeSlot = (TextBox)row.FindControl("txtTimeSlot");
                TextBox txtPersonInCharge = (TextBox)row.FindControl("txtPersonInCharge");
                TextBox txtActivity = (TextBox)row.FindControl("txtActivity");

                DataRow dr = dt.Select("SNo = " + sNo).FirstOrDefault();
                if (dr != null)
                {
                    dr["DayLabel"] = txtDayLabel.Text.Trim();
                    DateTime scheduleDate;
                    dr["ScheduleDate"] = DateTime.TryParse(txtScheduleDate.Text, out scheduleDate) ? (object)scheduleDate : DBNull.Value;
                    dr["TimeSlot"] = txtTimeSlot.Text.Trim();
                    dr["PersonInCharge"] = txtPersonInCharge.Text.Trim();
                    dr["Activity"] = txtActivity.Text.Trim();
                }
            }
        }

        protected void btnAddInspector_Click(object sender, EventArgs e)
        {
            SyncInspectorTableFromGrid();
            DataTable dt = InspectorTable;
            int nextSNo = dt.Rows.Count == 0 ? 1 : dt.AsEnumerable().Max(r => r.Field<int>("SNo")) + 1;
            dt.Rows.Add(nextSNo, "");
            BindInspectorGrid();
        }

        protected void gvInspector_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "RemoveInspector")
            {
                SyncInspectorTableFromGrid();
                int sNo = Convert.ToInt32(e.CommandArgument);
                DataTable dt = InspectorTable;
                DataRow dr = dt.Select("SNo = " + sNo).FirstOrDefault();
                if (dr != null && dt.Rows.Count > 1)
                {
                    dt.Rows.Remove(dr);
                }
                BindInspectorGrid();
            }
        }

        protected void btnAddSchedule_Click(object sender, EventArgs e)
        {
            SyncScheduleTableFromGrid();
            DataTable dt = ScheduleTable;
            int nextSNo = dt.Rows.Count == 0 ? 1 : dt.AsEnumerable().Max(r => r.Field<int>("SNo")) + 1;
            dt.Rows.Add(nextSNo, "", DBNull.Value, "", "", "");
            BindScheduleGrid();
        }

        protected void gvSchedule_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "RemoveSchedule")
            {
                SyncScheduleTableFromGrid();
                int sNo = Convert.ToInt32(e.CommandArgument);
                DataTable dt = ScheduleTable;
                DataRow dr = dt.Select("SNo = " + sNo).FirstOrDefault();
                if (dr != null && dt.Rows.Count > 1)
                {
                    dt.Rows.Remove(dr);
                }
                BindScheduleGrid();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            SyncInspectorTableFromGrid();
            SyncScheduleTableFromGrid();

            DataTable inspectorRows = InspectorTable;
            DataTable scheduleRows = ScheduleTable;

            if (inspectorRows.AsEnumerable().All(r => string.IsNullOrWhiteSpace(r.Field<string>("InspectorName"))))
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Please enter at least one Inspector.";
                return;
            }

            int employeeId = 0;
            if (Session["EmployeeID"] != null)
            {
                employeeId = Convert.ToInt32(Session["EmployeeID"]);
            }
            else
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Employee ID not found in session. Please log in again.";
                return;
            }

            int organizationId = 0;
            if (Session["OrganizationID"] != null)
            {
                organizationId = Convert.ToInt32(Session["OrganizationID"]);
            }
            else
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Organization ID not found in session. Please log in again.";
                return;
            }

            int inquiryId = 0;
            int.TryParse(hdInquiryId.Value, out inquiryId);
            int requestId = 0;
            int.TryParse(hdRequestId.Value, out requestId);
            int departmentId = 0;
            int.TryParse(hdDepartmentId.Value, out departmentId);
            if (departmentId == 0) departmentId = IATDepartmentID;
            int productSubCategoryId = 0;
            int.TryParse(hdProductSubCategoryId.Value, out productSubCategoryId);
            string departmentCode = hdDepartmentCode.Value;

            IAT objCM = new IAT();

            try
            {
                string inspectionDate = txtDate.Text.Trim();
                string inspectorsJson = SerializeInspectors(inspectorRows);
                string scheduleJson = SerializeSchedule(scheduleRows);

                int newInspectionPlanID = objCM.InsertInspectionPlan(
                    inspectionDate,
                    txtCompanyName.Text.Trim(),
                    txtCompanyAddress.Text.Trim(),
                    txtInspectionLocation.Text.Trim(),
                    txtInspectionStandard.Text.Trim(),
                    txtInspectionType.Text.Trim(),
                    txtInspectionRequest.Text.Trim(),
                    departmentCode == DeptCodeTextile ? txtItemStyleNo.Text.Trim() : null,
                    departmentCode == DeptCodeTextile ? txtPONumber.Text.Trim() : null,
                    departmentCode == DeptCodeTextile ? txtProductDescription.Text.Trim() : null,
                    departmentCode == DeptCodeTextile ? txtQuantity.Text.Trim() : null,
                    inspectorsJson,
                    scheduleJson,
                    organizationId,
                    employeeId,
                    inquiryId, requestId, departmentId, departmentCode, productSubCategoryId);

                // Advance certification status (looked up by name from Status_certification; never moves backwards)
                objCM.AdvanceCertificationStatus(inquiryId, departmentId, organizationId, StatusInspectionPlanGenerated);

                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Inspection Plan saved successfully. Opening report...";

                string reportUrl = ResolveUrl("~/GenerateInspectionPlan.aspx?ID=" + newInspectionPlanID);
                string script = "window.open('" + reportUrl + "', '_blank');";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "openReport", script, true);

                try
                {
                    ClearForm();
                }
                catch (Exception Ex)
                {
                    
                }
            }
            catch (Exception ex)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Error saving Inspection Plan: " + ex.Message;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            txtCompanyName.Text = "";
            txtCompanyAddress.Text = "";
            txtInspectionLocation.Text = "";
            txtInspectionStandard.Text = "";
            txtInspectionType.Text = "";
            txtInspectionRequest.Text = "";
            txtItemStyleNo.Text = "";
            txtPONumber.Text = "";
            txtProductDescription.Text = "";
            txtQuantity.Text = "";

            ViewState["InspectorTable"] = null;
            ViewState["ScheduleTable"] = null;

            // keep the allocated officers after Clear
            int inqId;
            if (int.TryParse(hdInquiryId.Value, out inqId)) PrefillInspectorsFromAllocation(inqId);

            BindInspectorGrid();
            BindScheduleGrid();
        }

        // ---------- JSON helpers, replacing InspectionPlanInspector / InspectionPlanSchedule child tables ----------

        private string SerializeInspectors(DataTable dt)
        {
            var list = new System.Collections.Generic.List<object>();
            foreach (DataRow row in dt.Rows)
            {
                string name = row.Field<string>("InspectorName");
                if (string.IsNullOrWhiteSpace(name)) continue;
                list.Add(new { SNo = row.Field<int>("SNo"), InspectorName = name.Trim() });
            }
            return DAL.JsonFieldHelper.ToJson(list);
        }

        private string SerializeSchedule(DataTable dt)
        {
            var list = new System.Collections.Generic.List<object>();
            foreach (DataRow row in dt.Rows)
            {
                string dayLabel = row.Field<string>("DayLabel");
                string timeSlot = row.Field<string>("TimeSlot");
                string personInCharge = row.Field<string>("PersonInCharge");
                string activity = row.Field<string>("Activity");
                if (string.IsNullOrWhiteSpace(dayLabel) && string.IsNullOrWhiteSpace(timeSlot)
                    && string.IsNullOrWhiteSpace(personInCharge) && string.IsNullOrWhiteSpace(activity)) continue;

                list.Add(new
                {
                    SNo = row.Field<int>("SNo"),
                    DayLabel = dayLabel,
                    ScheduleDate = row.IsNull("ScheduleDate") ? (DateTime?)null : row.Field<DateTime>("ScheduleDate"),
                    TimeSlot = timeSlot,
                    PersonInCharge = personInCharge,
                    Activity = activity
                });
            }
            return DAL.JsonFieldHelper.ToJson(list);
        }
    }
}