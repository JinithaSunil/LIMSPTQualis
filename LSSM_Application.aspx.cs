using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using LIMS.BLL;
using LIMS.DAL;
using Org.BouncyCastle.Crypto.Agreement;

namespace LIMS
{
    public partial class LSSM_Application : System.Web.UI.Page
    {
        DAL.CM _cm = new DAL.CM();
        LSSM_ApplicationBLL objBLL = new LSSM_ApplicationBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            ScriptManager sm = ScriptManager.GetCurrent(Page);
            if (sm != null) sm.RegisterPostBackControl(btnDownloadWord);
            if (!Page.IsPostBack)
            {
                mvWizard.ActiveViewIndex = 0;
                if (Request.QueryString["ID"] != null)
                {                   
                    UpdateWizardUI();

                    string InquiryID = Request.QueryString["ID"].ToString();
                    Session["OrganizationID"] = 1;
                    Session["InquiryID"] = InquiryID;
                    txtApplicationNo.Text = "100001";// "ENQ" + InquiryID;
                    hdInquiryId.Value = InquiryID.ToString();
                    DataTable dt = _cm.BindInquiryCustomer(Convert.ToInt32(InquiryID));
                    if (dt.Rows.Count > 0)
                    {
                        txtApplicationDate.Text = Convert.ToDateTime(dt.Rows[0]["Created"]).ToString("yyyy-MM-dd");
                        txtCustomerName.Text = dt.Rows[0]["CustomerName"].ToString();
                        txtAddress.Text += dt.Rows[0]["AddressLine1"].ToString();
                        txtAddress.Text += dt.Rows[0]["AddressLine2"].ToString() + "," + dt.Rows[0]["State"].ToString();
                        Session["CustomerId"] = dt.Rows[0]["CustomerId"].ToString();
                        hdCustomerMasterID.Value = dt.Rows[0]["CustomerMasterId"].ToString();
                        BindContactPerson(Convert.ToInt32(InquiryID));
                        BindSites();
                    }
                }
                else
                {
                    Response.Redirect("Login.aspx");
                }
            }
        }
        private void BindContactPerson(int InquiryId)
        {
            DataTable dt = _cm.BindContactPerson(InquiryId);
            if (dt.Rows.Count > 0)
            {
                ddlContactPerson.DataSource = dt;
                ddlContactPerson.DataTextField = "CustomerName";
                ddlContactPerson.DataValueField = "PersonId";
                ddlContactPerson.DataBind();
                ddlContactPerson.Items.Insert(0, new ListItem("Select Person"));
            }
            dt = _cm.getCustomerQuotation(hdCustomerMasterID.Value);
            if (dt.Rows.Count > 0)
            {
                ddlQuotation.DataSource = dt;
                ddlQuotation.DataTextField = "QuotationNumber";
                ddlQuotation.DataValueField = "QuotationMasterID";
                ddlQuotation.DataBind();
                ddlQuotation.Items.Insert(0, new ListItem("Select Quotation"));
            }
            dt = _cm.getCustomerAgreement(hdCustomerMasterID.Value);
            if (dt.Rows.Count > 0)
            {
                ddlAgreement.DataSource = dt;
                ddlAgreement.DataTextField = "Agreement";
                ddlAgreement.DataValueField = "AgreementID";
                ddlAgreement.DataBind();
                ddlAgreement.Items.Insert(0, new ListItem("Select Agreement"));
            }
        }
        protected void ddlContactPerson_SelectedIndexChanged(object sender, EventArgs e)
        {
            int PersonId = 0;
            if (ddlContactPerson.SelectedIndex != 0)
            {
                PersonId = Convert.ToInt32(ddlContactPerson.SelectedItem.Value);
                DataTable dt = _cm.BindCustomerContactPerson(PersonId);
                if (dt.Rows.Count > 0)
                {
                    txtMobile.Text = dt.Rows[0]["Mobile"].ToString();
                    txtEmail.Text = dt.Rows[0]["Email"].ToString();
                    txtDepartment.Text = dt.Rows[0]["Department"].ToString();
                    txtDesignation.Text = dt.Rows[0]["Designation"].ToString();
                }
            }
        }
        protected void BindSites()
        {
            DataTable dt = CreateSiteTable();

            ViewState["Sites"] = dt;

            gvSites.DataSource = dt;
            gvSites.DataBind();
        }
        private DataTable CreateSiteTable()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("LocationID");
            dt.Columns.Add("LocationType");
            dt.Columns.Add("LocationAddress");
            dt.Columns.Add("Employees");
            dt.Columns.Add("Processes");

            return dt;
        }
        protected void btnGeneralSave_Click(object sender, EventArgs e)
        {
            if (ViewState["ApplicationID"] != null)
                objBLL.ApplicationID = Convert.ToInt32(ViewState["ApplicationID"]);
            else
                objBLL.ApplicationID = 0;

            if (Session["CustomerId"] != null)
            {
                objBLL.CustomerID = Convert.ToInt32(Session["CustomerId"].ToString());

                int agreementID = 0;
                int quotationID = 0;
                int contactPersonID = 0;
                int totalEmployees = 0;
                decimal area = 0;
                DateTime appDate = DateTime.Today;

                int.TryParse(ddlAgreement.SelectedValue, out agreementID);
                int.TryParse(ddlQuotation.SelectedValue, out quotationID);
                int.TryParse(ddlContactPerson.SelectedValue, out contactPersonID);
                int.TryParse(txtEmployees.Text, out totalEmployees);
                decimal.TryParse(txtArea.Text, out area);
                DateTime.TryParse(txtApplicationDate.Text, out appDate);

                int ApplicationID = objBLL.SaveApplication(
                     txtApplicationNo.Text,
                     appDate,
                     objBLL.CustomerID,
                     agreementID,
                     quotationID,
                     contactPersonID,
                     txtDesignation.Text,
                     txtDepartment.Text,
                     txtPhone.Text,
                     txtMobile.Text,
                     txtEmail.Text,
                     txtWebsite.Text,
                     txtAddress.Text,
                     txtProductionLocation.Text,
                     area,
                     totalEmployees,
                     txtBusinessProcess.Text,
                     Convert.ToInt32(Session["UserID"].ToString()));

                ViewState["ApplicationID"] = ApplicationID;
                hfApplicationID.Value = ApplicationID.ToString();

                txtApplicationNo.Text = "APP" + ApplicationID.ToString("000000");

                ScriptManager.RegisterStartupScript(this,
                    GetType(),
                    "msg",
                    "alert('Draft Saved Successfully');",
                    true);
            }
        }

        protected void btnNext1_Click(object sender, EventArgs e)
        {
            mvWizard.ActiveViewIndex = 1;
            UpdateWizardUI();
        }

        protected void btnPrevious2_Click(object sender, EventArgs e)
        {
            mvWizard.ActiveViewIndex = 0;
            UpdateWizardUI();
        }

        protected void btnNext2_Click(object sender, EventArgs e)
        {
            mvWizard.ActiveViewIndex = 2;
            UpdateWizardUI();
        }

        protected void btnPrevious3_Click(object sender, EventArgs e)
        {
            mvWizard.ActiveViewIndex = 1;
            UpdateWizardUI();
        }
        protected void btnNext3_Click(object sender, EventArgs e)
        {
            mvWizard.ActiveViewIndex = 3;
            UpdateWizardUI();
        }

        protected void btnPrevious4_Click(object sender, EventArgs e)
        {
            mvWizard.ActiveViewIndex = 2;
            UpdateWizardUI();
        }
        protected void btnNext4_Click(object sender, EventArgs e)
        {
            mvWizard.ActiveViewIndex = 4;
            UpdateWizardUI();
        }

        protected void btnPrevious5_Click(object sender, EventArgs e)
        {
            mvWizard.ActiveViewIndex = 3;
            UpdateWizardUI();
        }


        protected void btnNext5_Click(object sender, EventArgs e)
        {
            mvWizard.ActiveViewIndex = 5;
            UpdateWizardUI();
        }

        protected void btnPrevious6_Click(object sender, EventArgs e)
        {
            mvWizard.ActiveViewIndex = 4;
            UpdateWizardUI();
        }
        protected void btnNext6_Click(object sender, EventArgs e)
        {
            mvWizard.ActiveViewIndex = 6;
            UpdateWizardUI();
        }

        protected void btnPrevious7_Click(object sender, EventArgs e)
        {
            mvWizard.ActiveViewIndex = 5;
            UpdateWizardUI();
        }

        protected void btnNext7_Click(object sender, EventArgs e)
        {
            mvWizard.ActiveViewIndex = 7;
            UpdateWizardUI();
        }
        protected void btnPreviousTransfer_Click(object sender, EventArgs e)
        {
            mvWizard.ActiveViewIndex = 6;
            UpdateWizardUI();
        }
        protected void btnNextTransfer_Click(object sender, EventArgs e)
        {
            mvWizard.ActiveViewIndex = 8;
            UpdateWizardUI();
        }
        protected void btnPreviousDeclaration_Click(object sender, EventArgs e)
        {
            mvWizard.ActiveViewIndex = 7;
            UpdateWizardUI();
        }

        protected void btnNextDeclaration_Click(object sender, EventArgs e)
        {
            mvWizard.ActiveViewIndex = 9;
            LoadReview();
            UpdateWizardUI();
        }
        protected void btnPreviousReview_Click(object sender, EventArgs e)
        {
            mvWizard.ActiveViewIndex = 8;
            UpdateWizardUI();
        }

        private void UpdateWizardUI()
        {
            HtmlAnchor[] tabs =
            {
        tabGeneral,
        tabCertification,
        tabOrganization,
        tabMultiSite,
        tabDocuments,
        tabISO45001,
        tabISO14001,
        tabTransfer,
        tabDeclaration,
        tabReview
    };

            // Reset
            foreach (HtmlAnchor tab in tabs)
            {
                tab.Attributes["class"] = "nav-link";
            }

            // Completed
            for (int i = 0; i < mvWizard.ActiveViewIndex; i++)
            {
                tabs[i].Attributes["class"] = "nav-link completed";
            }

            // Active
            tabs[mvWizard.ActiveViewIndex].Attributes["class"] = "nav-link active";

            lblProgress.Text = ((mvWizard.ActiveViewIndex + 1) * 10) + "%";
            wizardProgress.Style["width"] = ((mvWizard.ActiveViewIndex + 1) * 10) + "%";
        }
        protected void btnCertificationSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (hfApplicationID.Value == "")
                {
                    ScriptManager.RegisterStartupScript(
                        this,
                        GetType(),
                        "msg",
                        "alert('Please save General Information first.');",
                        true);

                    return;
                }

                int applicationID = Convert.ToInt32(hfApplicationID.Value);

                List<string> standards = new List<string>();
                if (chkISO9001.Checked) standards.Add("ISO 9001");
                if (chkISO14001.Checked) standards.Add("ISO 14001");
                if (chkISO45001.Checked) standards.Add("ISO 45001");

                objBLL.SaveApplicationCertification(
                    applicationID,
                    rblApplicationType.SelectedValue.ToString(),
                    txtRequestedScope.Text.Trim(),
                    txtPreviousScope.Text.Trim(),
                    string.Join(",", standards.ToArray()),
                    chkIntegrated.Checked ? "Yes" : "No");

                ScriptManager.RegisterStartupScript(
                    this,
                    GetType(),
                    "msg",
                    "alert('Certification details saved successfully.');",
                    true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(
                    this,
                    GetType(),
                    "msg",
                    "alert('" + ex.Message.Replace("'", "") + "');",
                    true);
            }
        }
        private int ToInt(string s)
        {
            int v;
            return int.TryParse(s, out v) ? v : 0;
        }
        protected void btnOrganizationSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(hfApplicationID.Value) || hfApplicationID.Value == "0")
                {
                    ScriptManager.RegisterStartupScript(
                        this,
                        GetType(),
                        "msg",
                        "alert('Please save General Information first.');",
                        true);
                    return;
                }

                int applicationID = Convert.ToInt32(hfApplicationID.Value);

                objBLL.SaveApplicationOrganization(
                    applicationID,
                    ToInt(txtTotalEmployees.Text),
                    ToInt(txtManagement.Text),
                    ToInt(txtAdministration.Text),
                    ToInt(txtPartTime.Text),
                    ToInt(txtTemporary.Text),
                    ToInt(txtNonPermanentEmployees.Text),
                    ToInt(txtContract.Text),
                    ToInt(txtSubContractor.Text),
                    txtOperational.Text.Trim(),
                    ToInt(txtShift1.Text),
                    ToInt(txtShift2.Text),
                    ToInt(txtShift3.Text),
                    rblShiftType.SelectedValue,
                    txtShiftDescription.Text.Trim(),
                    ToInt(txtDepartments.Text),
                    ToInt(txtProductionLines.Text),
                    ToInt(txtSites.Text),
                    txtOrganizationRemarks.Text.Trim(),
                    ddlWorkingDays.SelectedValue,
                    txtWorkingHours.Text.Trim(),
                    txtMajorActivities.Text.Trim(),
                    Convert.ToInt32(Session["UserID"]));

                ScriptManager.RegisterStartupScript(
                    this,
                    GetType(),
                    "msg",
                    "alert('Organization details saved successfully.');",
                    true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(
                    this,
                    GetType(),
                    "msg",
                    "alert('" + ex.Message.Replace("'", "") + "');",
                    true);
            }
        }

        protected void btnMultiSiteSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(hfApplicationID.Value) || hfApplicationID.Value == "0")
                {
                    ScriptManager.RegisterStartupScript(
                        this,
                        GetType(),
                        "msg",
                        "alert('Please save General Information first.');",
                        true);

                    return;
                }

                int applicationID = Convert.ToInt32(hfApplicationID.Value);
                DataTable dt = (DataTable)ViewState["Sites"];

                foreach (DataRow dr in dt.Rows)
                {
                    objBLL.SaveApplicationLocation(
                        Convert.ToInt32(dr["LocationID"]),
                        applicationID,                                                
                        dr["LocationType"].ToString(),
                        dr["LocationAddress"].ToString(),
                        Convert.ToInt32(dr["Employees"]),
                        dr["Processes"].ToString(),
                        Convert.ToInt32(Session["UserID"]));
                }

                ScriptManager.RegisterStartupScript(
                    this,
                    GetType(),
                    "msg",
                    "alert('Multi-site details saved successfully.');",
                    true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(
                    this,
                    GetType(),
                    "msg",
                    "alert('" + ex.Message.Replace("'", "") + "');",
                    true);
            }
        }

        protected void rblMultiSite_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnAddSite_Click(object sender, EventArgs e)
        {
            DataTable dt;

            if (ViewState["Sites"] == null)
                dt = CreateSiteTable();
            else
                dt = (DataTable)ViewState["Sites"];

            DataRow dr = dt.NewRow();

            dr["LocationID"] = "0";
            dr["LocationType"] = ddlLocationType.SelectedValue;
            dr["LocationAddress"] = txtLocationAddress.Text.Trim();
            dr["Employees"] = txtEmployeeCount.Text.Trim();
            dr["Processes"] = txtProcesses.Text.Trim();

            dt.Rows.Add(dr);

            ViewState["Sites"] = dt;

            gvSites.DataSource = dt;
            gvSites.DataBind();

            ClearSiteControls();
        }
        protected void ClearSiteControls()
        {
            ddlLocationType.ClearSelection();
            txtLocationAddress.Text = "";
            txtProcesses.Text = "";
            txtEmployees.Text = "";
        }
        private string GetChecked(CheckBoxList list)
        {
            List<string> items = new List<string>();
            foreach (ListItem li in list.Items)
            {
                if (li.Selected)
                    items.Add(li.Text);
            }
            return string.Join(", ", items.ToArray());
        }
        protected void btnISO45001Save_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(hfApplicationID.Value) || hfApplicationID.Value == "0")
                {
                    ScriptManager.RegisterStartupScript(
                        this,
                        GetType(),
                        "msg",
                        "alert('Please save General Information first.');",
                        true);
                    return;
                }

                int applicationID = Convert.ToInt32(hfApplicationID.Value);

                // Hazards
                string hazards = GetChecked(chkHazards);

                // Risk assessment (industry, exposure, incidents, PPE)
                string risk =
                    "Industry: " + ddlIndustryType.SelectedValue +
                    "; Employees Exposed: " + ToInt(txtEmployeesExposed.Text) +
                    "; Contractors: " + ToInt(txtContractors.Text) +
                    "; Fatal: " + ToInt(txtFatal.Text) +
                    "; Major: " + ToInt(txtMajor.Text) +
                    "; Minor: " + ToInt(txtMinor.Text) +
                    "; PPE: " + GetChecked(chkPPE);

                // Emergency preparedness
                List<string> emergency = new List<string>();
                if (chkEmergencyPlan.Checked) emergency.Add("Emergency Plan Available");
                if (chkFireDrill.Checked) emergency.Add("Fire Drill Conducted");
                if (chkFirstAid.Checked) emergency.Add("First Aid Team Available");
                string emergencyText = string.Join(", ", emergency.ToArray());
                if (txtEmergencyDetails.Text.Trim() != "")
                    emergencyText += " | Details: " + txtEmergencyDetails.Text.Trim();

                // Legal compliance
                List<string> legal = new List<string>();
                if (chkFactoryAct.Checked) legal.Add("Factories Act");
                if (chkFireLicense.Checked) legal.Add("Fire License");
                if (chkESI.Checked) legal.Add("ESI Compliance");
                if (chkPF.Checked) legal.Add("PF Compliance");

                objBLL.SaveApplicationISO45001(
                    applicationID,
                    hazards,
                    risk,
                    emergencyText,
                    string.Join(", ", legal.ToArray()));

                ScriptManager.RegisterStartupScript(
                    this,
                    GetType(),
                    "msg",
                    "alert('ISO 45001 details saved successfully.');",
                    true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(
                    this,
                    GetType(),
                    "msg",
                    "alert('" + ex.Message.Replace("'", "") + "');",
                    true);
            }
        }

        protected void btnISO14001Save_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(hfApplicationID.Value) || hfApplicationID.Value == "0")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                        "alert('Please save General Information first.');", true);
                    return;
                }

                int applicationID = Convert.ToInt32(hfApplicationID.Value);

                string aspect =
                    "Nature of Business: " + txtEnvBusiness.Text.Trim() +
                    "; Main Activities: " + txtMainActivities.Text.Trim() +
                    "; Process: " + txtProcessDescription.Text.Trim();

                List<string> emergency = new List<string>();
                if (chkOilSpill.Checked) emergency.Add("Oil Spill Response");
                if (chkChemicalLeak.Checked) emergency.Add("Chemical Leak Response");
                if (chkFireEmergency.Checked) emergency.Add("Fire Emergency");

                string impact =
                    "Electricity (kWh): " + txtElectricity.Text.Trim() +
                    "; Water (KL): " + txtWater.Text.Trim() +
                    "; Diesel (L): " + txtDiesel.Text.Trim() +
                    "; LPG/Gas: " + txtGas.Text.Trim() +
                    "; Emergency: " + string.Join(", ", emergency.ToArray()) +
                    "; Procedure: " + txtEnvironmentalEmergency.Text.Trim();

                string waste =
                    "Hazardous (Kg/Month): " + txtHazardWaste.Text.Trim() +
                    "; Non Hazardous: " + txtNonHazardWaste.Text.Trim() +
                    "; Disposal: " + ddlWasteDisposal.SelectedValue;

                string legal =
                    "Laws: " + txtEnvironmentalLaw.Text.Trim() +
                    "; Permits: " + txtEnvironmentalPermit.Text.Trim();

                objBLL.SaveApplicationISO14001(applicationID, aspect, impact, waste, legal);

                ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                    "alert('ISO 14001 details saved successfully.');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                    "alert('" + ex.Message.Replace("'", "") + "');", true);
            }
        }
        private DateTime? ToDate(string s)
        {
            DateTime d;
            return DateTime.TryParse(s, out d) ? (DateTime?)d : null;
        }

        protected void btnSaveTransfer_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(hfApplicationID.Value) || hfApplicationID.Value == "0")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                        "alert('Please save General Information first.');", true);
                    return;
                }

                int applicationID = Convert.ToInt32(hfApplicationID.Value);

                string body = txtCertificationBody.Text.Trim();
                if (txtAccreditationBody.Text.Trim() != "")
                    body += " (Accreditation: " + txtAccreditationBody.Text.Trim() + ")";

                string reason = rblTransferReason.SelectedValue;
                if (txtTransferRemarks.Text.Trim() != "")
                    reason += " - " + txtTransferRemarks.Text.Trim();

                objBLL.SaveApplicationTransfer(
                    applicationID,
                    body,
                    txtCertificateNo.Text.Trim(),
                    ToDate(txtLastAuditDate.Text),
                    reason);

                ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                    "alert('Transfer details saved successfully.');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                    "alert('" + ex.Message.Replace("'", "") + "');", true);
            }
        }

        protected void btnSaveDeclaration_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(hfApplicationID.Value) || hfApplicationID.Value == "0")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                        "alert('Please save General Information first.');", true);
                    return;
                }

                int applicationID = Convert.ToInt32(hfApplicationID.Value);

                bool accepted = chkDeclaration.Checked && chkConfidentiality.Checked
                                && chkImpartiality.Checked && chkTerms.Checked;

                string signaturePath = SaveUploadedFile(fuSignature, applicationID, "SIGN");

                objBLL.SaveApplicationDeclaration(
                    applicationID,
                    txtAuthorizedPerson.Text.Trim(),
                    txtAuthorizedDesignation.Text.Trim(),
                    ToDate(txtDeclarationDate.Text),
                    accepted,
                    signaturePath);

                ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                    "alert('Declaration saved successfully.');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                    "alert('" + ex.Message.Replace("'", "") + "');", true);
            }
        }

        protected void btnSubmitApplication_Click(object sender, EventArgs e)
        {

        }

        protected void btnUploadAdditional_Click(object sender, EventArgs e)
        {

        }
        protected void gvSites_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvSites.EditIndex = e.NewEditIndex;
            BindSiteGrid();
        }

        protected void gvSites_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvSites.EditIndex = -1;
            BindSiteGrid();
        }

        protected void gvSites_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            DataTable dt = (DataTable)ViewState["Sites"];
            GridViewRow row = gvSites.Rows[e.RowIndex];

            dt.Rows[e.RowIndex]["LocationType"] = ((TextBox)row.Cells[0].Controls[0]).Text.Trim();
            dt.Rows[e.RowIndex]["LocationAddress"] = ((TextBox)row.Cells[1].Controls[0]).Text.Trim();
            dt.Rows[e.RowIndex]["Processes"] = ((TextBox)row.Cells[2].Controls[0]).Text.Trim();
            dt.Rows[e.RowIndex]["Employees"] = ((TextBox)row.Cells[3].Controls[0]).Text.Trim();

            ViewState["Sites"] = dt;
            gvSites.EditIndex = -1;
            BindSiteGrid();
        }

        protected void gvSites_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            DataTable dt = (DataTable)ViewState["Sites"];

            dt.Rows[e.RowIndex].Delete();
            dt.AcceptChanges();

            ViewState["Sites"] = dt;
            gvSites.EditIndex = -1;
            BindSiteGrid();
        }
        private void BindSiteGrid()
        {
            gvSites.DataSource = (DataTable)ViewState["Sites"];
            gvSites.DataBind();
        }
        private void LoadReview()
        {
            blValidation.Items.Clear();
            lblValidationSuccess.Text = "";

            if (string.IsNullOrEmpty(hfApplicationID.Value) || hfApplicationID.Value == "0")
            {
                blValidation.Items.Add("Please save General Information first.");
                return;
            }

            DataTable dt = objBLL.GetApplicationReview(Convert.ToInt32(hfApplicationID.Value));

            if (dt.Rows.Count == 0)
            {
                blValidation.Items.Add("Application not found.");
                return;
            }

            DataRow r = dt.Rows[0];

            // Summary
            lblApplicationNo.Text = r["ApplicationNo"].ToString();
            lblApplicationDate.Text = r["ApplicationDate"] == DBNull.Value
                ? "" : Convert.ToDateTime(r["ApplicationDate"]).ToString("dd-MMM-yyyy");
            lblApplicationType.Text = r["ApplicationType"].ToString();

            // Customer
            lblCustomer.Text = txtCustomerName.Text;
            lblContact.Text = ddlContactPerson.SelectedIndex > 0 ? ddlContactPerson.SelectedItem.Text : "";
            lblEmail.Text = r["Email"].ToString();
            lblMobile.Text = r["Mobile"].ToString();

            // Certification
            string standards = r["CertificationStandard"].ToString();
            if (r["IntegratedManagementSystem"].ToString() == "Yes")
                standards += " (Integrated Management System)";
            lblStandards.Text = standards;
            lblScope.Text = r["RequestedScope"].ToString();

            // Organization
            lblEmployees.Text = r["EffectivePersonnel"].ToString();
            lblShifts.Text = r["EffectivePersonnel"] == DBNull.Value ? "" :
                r["ShiftType"].ToString() +
                " (Shift 1: " + r["Shift1"] + ", Shift 2: " + r["Shift2"] + ", Shift 3: " + r["Shift3"] + ")";
            lblSites.Text = r["SiteCount"].ToString();

            // Documents: only rows that really have a document
            DataView dv = new DataView(dt);
            dv.RowFilter = "DocumentName IS NOT NULL";
            gvReviewDocuments.DataSource = dv;
            gvReviewDocuments.DataBind();

            // Validation
            if (string.IsNullOrEmpty(standards))
                blValidation.Items.Add("No certification standard selected.");
            if (string.IsNullOrEmpty(r["RequestedScope"].ToString()))
                blValidation.Items.Add("Requested scope is empty.");
            if (r["EffectivePersonnel"] == DBNull.Value)
                blValidation.Items.Add("Organization details are not saved.");
            if (dv.Count == 0)
                blValidation.Items.Add("No documents uploaded.");
            if (r["Accepted"] == DBNull.Value || !Convert.ToBoolean(r["Accepted"]))
                blValidation.Items.Add("Declaration is not accepted.");

            if (blValidation.Items.Count == 0)
                lblValidationSuccess.Text = "All required details are complete.";
        }
        private string SaveUploadedFile(FileUpload fu, int applicationID, string prefix)
        {
            if (!fu.HasFile) return "";

            string folder = Server.MapPath("~/Uploads/LSSM/");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

            string fileName = applicationID + "_" + prefix + "_" + Path.GetFileName(fu.FileName);
            fu.SaveAs(Path.Combine(folder, fileName));
            return "~/Uploads/LSSM/" + fileName;
        }

        private void ShowAlert(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                "alert('" + message.Replace("'", "") + "');", true);
        }

        private DataTable GetDocTable()
        {
            if (ViewState["Docs"] == null)
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("CertificationStandardID");
                dt.Columns.Add("StandardName");
                dt.Columns.Add("DocumentName");
                dt.Columns.Add("DocumentFile");
                dt.Columns.Add("FileExtension");
                dt.Columns.Add("FileSize");
                ViewState["Docs"] = dt;
            }
            return (DataTable)ViewState["Docs"];
        }

        private void BindDocGrid()
        {
            gvDocuments.DataSource = GetDocTable();
            gvDocuments.DataBind();
        }

        protected void btnAddDocument_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(hfApplicationID.Value) || hfApplicationID.Value == "0")
                {
                    ShowAlert("Please save General Information first.");
                    return;
                }

                if (!fuDocumentFile.HasFile)
                {
                    ShowAlert("Please choose a file.");
                    return;
                }

                int applicationID = Convert.ToInt32(hfApplicationID.Value);
                string standardID = ddlDocStandard.SelectedValue;

                DataTable dt = GetDocTable();

                // one document per type: replace the old row if it exists
                for (int i = dt.Rows.Count - 1; i >= 0; i--)
                {
                    if (dt.Rows[i]["CertificationStandardID"].ToString() == standardID)
                        dt.Rows[i].Delete();
                }
                dt.AcceptChanges();

                string path = SaveUploadedFile(fuDocumentFile, applicationID, "DOC" + standardID);

                DataRow dr = dt.NewRow();
                dr["CertificationStandardID"] = standardID;
                dr["StandardName"] = ddlDocStandard.SelectedItem.Text;
                dr["DocumentName"] = Path.GetFileNameWithoutExtension(fuDocumentFile.FileName);
                dr["DocumentFile"] = path;
                dr["FileExtension"] = Path.GetExtension(fuDocumentFile.FileName);
                dr["FileSize"] = fuDocumentFile.PostedFile.ContentLength;
                dt.Rows.Add(dr);

                ViewState["Docs"] = dt;
                BindDocGrid();
            }
            catch (Exception ex)
            {
                ShowAlert(ex.Message);
            }
        }

        protected void gvDocuments_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvDocuments.EditIndex = e.NewEditIndex;
            BindDocGrid();
        }

        protected void gvDocuments_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvDocuments.EditIndex = -1;
            BindDocGrid();
        }

        protected void gvDocuments_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            DataTable dt = GetDocTable();
            GridViewRow row = gvDocuments.Rows[e.RowIndex];

            dt.Rows[e.RowIndex]["DocumentName"] = ((TextBox)row.Cells[1].Controls[0]).Text.Trim();

            ViewState["Docs"] = dt;
            gvDocuments.EditIndex = -1;
            BindDocGrid();
        }

        protected void gvDocuments_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            DataTable dt = GetDocTable();

            dt.Rows[e.RowIndex].Delete();
            dt.AcceptChanges();

            ViewState["Docs"] = dt;
            gvDocuments.EditIndex = -1;
            BindDocGrid();
        }

        protected void btnDocumentSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(hfApplicationID.Value) || hfApplicationID.Value == "0")
                {
                    ShowAlert("Please save General Information first.");
                    return;
                }

                int applicationID = Convert.ToInt32(hfApplicationID.Value);
                int userID = Convert.ToInt32(Session["UserID"]);

                DataTable dt = GetDocTable();

                if (dt.Rows.Count == 0)
                {
                    ShowAlert("Please add at least one document.");
                    return;
                }

                foreach (DataRow dr in dt.Rows)
                {
                    long size = 0;
                    long.TryParse(dr["FileSize"].ToString(), out size);

                    objBLL.SaveApplicationDocument(
                        0,
                        applicationID,
                        Convert.ToInt32(dr["CertificationStandardID"]),
                        dr["DocumentFile"].ToString(),
                        dr["DocumentName"].ToString(),
                        dr["FileExtension"].ToString(),
                        size,
                        userID);
                }

                ShowAlert("Documents saved successfully.");
            }
            catch (Exception ex)
            {
                ShowAlert(ex.Message);
            }
        }

    }
}