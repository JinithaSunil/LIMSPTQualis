using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using LIMS.BLL;
using LIMS.DAL;
using W = DocumentFormat.OpenXml.Wordprocessing;

namespace LIMS
{
    public partial class LSSM_Application : System.Web.UI.Page
    {
        DAL.CM _cm = new DAL.CM();
        LSSM_ApplicationBLL objBLL = new LSSM_ApplicationBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            string licenseKey = "Ngo9BigBOggjGyl/VkV+XU9AclRDX3xKf0x/TGpQb19xflBPallYVBYiSV9jS3hTc0RnWX5cd3FcTmBdV091XA==";
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(licenseKey);
            ScriptManager sm = ScriptManager.GetCurrent(Page);
            if (sm != null)
            {
                sm.RegisterPostBackControl(btnUploadTaf);
                sm.RegisterPostBackControl(btnDownloadWord);
                sm.RegisterPostBackControl(btnAddDocument);
            }
             if (!Page.IsPostBack)
            {
                mvWizard.ActiveViewIndex = 0;
                if (Request.QueryString["ID"] != null)
                {
                    UpdateWizardUI();
                    BindCelebrationcertificate();
                    string InquiryID = Request.QueryString["ID"].ToString();
                    Session["OrganizationID"] = 1;
                    Session["InquiryID"] = InquiryID;
                    txtApplicationNo.Text = objBLL.GenerateApplicationNo(InquiryID);   // e.g. 009/LSSM-Qualis/VIII/2024
                    hdInquiryId.Value = InquiryID.ToString();
                    DataTable dt = _cm.BindInquiryCustomer(Convert.ToInt32(InquiryID));
                    if (dt.Rows.Count > 0)
                    {
                        txtApplicationDate.Text = Convert.ToDateTime(dt.Rows[0]["Created"]).ToString("yyyy-MM-dd");
                        txtCustomerName.Text = dt.Rows[0]["CustomerName"].ToString();
                        List<string> addressParts = new List<string>();
                        foreach (string part in new string[] {
                        dt.Rows[0]["AddressLine1"].ToString(),
                        dt.Rows[0]["AddressLine2"].ToString(),
                        dt.Rows[0]["State"].ToString() })
                        {
                            if (part.Trim() != "") addressParts.Add(part.Trim());
                        }
                        txtAddress.Text = string.Join(", ", addressParts.ToArray()); Session["CustomerId"] = dt.Rows[0]["CustomerId"].ToString();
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
        private void BindCelebrationcertificate()
        {
            DataTable dt = objBLL.getAllCelebrationcertificate();
            if (dt.Rows.Count > 0)
            {
                ddlDocStandard.DataSource = dt;
                ddlDocStandard.DataTextField = "CertificationStandard";
                ddlDocStandard.DataValueField = "Id";
                ddlDocStandard.DataBind();
                ddlDocStandard.Items.Insert(0, new ListItem("Select Document Certification", ""));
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

                // Enquiry ID from the query string (hidden field is the fallback after postbacks)
                int enquiryID = 0;
                if (Request.QueryString["ID"] != null)
                    int.TryParse(Request.QueryString["ID"], out enquiryID);
                if (enquiryID == 0)
                    int.TryParse(hdInquiryId.Value, out enquiryID);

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
                     Convert.ToInt32(Session["UserID"].ToString()),
                     enquiryID, ToInt(hdCustomerMasterID.Value));

                ViewState["ApplicationID"] = ApplicationID;
                hfApplicationID.Value = ApplicationID.ToString();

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
        protected void btnPreviousDownload_Click(object sender, EventArgs e)
        {
            mvWizard.ActiveViewIndex = 7;   // back to Transfer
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
            //mvWizard.ActiveViewIndex = 8;
            mvWizard.ActiveViewIndex = 7;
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
        tabDownload
    };

            // Reset
            foreach (HtmlAnchor tab in tabs)
            {
                tab.Attributes["class"] = "nav-link";
            }

            // Completed
            for (int i = 0; i < mvWizard.ActiveViewIndex && i < tabs.Length; i++)
            {
                tabs[i].Attributes["class"] = "nav-link completed";
            }

            // Active
            if (mvWizard.ActiveViewIndex < tabs.Length)
                tabs[mvWizard.ActiveViewIndex].Attributes["class"] = "nav-link active";

            int percent = ((mvWizard.ActiveViewIndex + 1) * 100) / tabs.Length;
            lblProgress.Text = percent + "%";
            wizardProgress.Style["width"] = percent + "%";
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

         protected void rblMultiSite_SelectedIndexChanged(object sender, EventArgs e)
        {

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

                // Risk assessment (industry, exposure) - incident history controls are commented out in the aspx
                string risk =
                    "Industry: " + ddlIndustryType.SelectedValue +
                    "; Employees Exposed: " + ToInt(txtEmployeesExposed.Text) +
                    "; Contractors: " + ToInt(txtContractors.Text);
                //"; Fatal: " + ToInt(txtFatal.Text) +
                //"; Major: " + ToInt(txtMajor.Text) +
                //"; Minor: " + ToInt(txtMinor.Text);

                // Hazards, emergency and legal controls are commented out in the aspx
                //string emergencyText = txtEmergencyDetails.Text.Trim() != ""
                //    ? "Details: " + txtEmergencyDetails.Text.Trim()
                //    : "";

                objBLL.SaveApplicationISO45001(
                    applicationID,
                    "",
                    risk,
                    "",
                    "");

                //SaveChecks(applicationID, "ISO45001",
                //    chkHazards, chkPPE, chkFactoryAct, chkFireLicense, chkESI, chkPF,
                //    chkEmergencyPlan, chkFireDrill, chkFirstAid);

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

                // Emergency, resource usage, waste and legal controls are commented out in the aspx
                string impact = "";
                string waste = "";
                string legal = "";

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

                // Transfer reason, remarks and last audit date controls are commented out in the aspx
                string reason = "";
                DateTime? lastAuditDate = null;

                objBLL.SaveApplicationTransfer(
                    applicationID,
                    body,
                    txtCertificateNo.Text.Trim(),
                    lastAuditDate,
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
            try
            {
                if (string.IsNullOrEmpty(hfApplicationID.Value) || hfApplicationID.Value == "0")
                {
                    ShowAlert("Please save General Information first.");
                    return;
                }

                objBLL.UpdateApplicationStatus(Convert.ToInt32(hfApplicationID.Value), 16);
                ShowAlert("Application submitted successfully.");
            }
            catch (Exception ex)
            {
                ShowAlert(ex.Message);
            }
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
        protected void btnDocumentSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(hfApplicationID.Value) || hfApplicationID.Value == "0")
                {
                    ShowAlert("Please save General Information first.");
                    return;
                }

                DataTable dt = GetDocTable();

                if (dt.Rows.Count == 0)
                {
                    ShowAlert("Please add at least one document.");
                    return;
                }

                // marks rows already saved, so clicking Save twice does not insert duplicates
                if (!dt.Columns.Contains("Saved"))
                    dt.Columns.Add("Saved");

                int applicationID = Convert.ToInt32(hfApplicationID.Value);
                int userID = Convert.ToInt32(Session["UserID"]);

                foreach (DataRow dr in dt.Rows)
                {
                    if (dr["Saved"].ToString() == "1") continue;

                    string filePath = dr["DocumentFile"].ToString();

                    // the file must already be in the folder (saved by Add Document)
                    if (!File.Exists(Server.MapPath(filePath)))
                    {
                        ShowAlert("File not found in folder: " + Path.GetFileName(filePath));
                        return;
                    }

                    objBLL.SaveApplicationDocument(
                        0,
                        applicationID,
                        ToInt(dr["CertificationStandardID"].ToString()),
                        filePath,
                        dr["DocumentName"].ToString(),
                        dr["FileExtension"].ToString(),
                        Convert.ToInt64(dr["FileSize"]),
                        userID);

                    dr["Saved"] = "1";
                }

                ViewState["Docs"] = dt;
                BindDocGrid();

                ShowAlert("Documents saved successfully.");
            }
            catch (Exception ex)
            {
                ShowAlert(ex.Message);
            }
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
            //if (r["Accepted"] == DBNull.Value || !Convert.ToBoolean(r["Accepted"]))
            //    blValidation.Items.Add("Declaration is not accepted.");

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

                // fixed file name per application + type, so the old file is overwritten
                string folder = Server.MapPath("~/Uploads/LSSM/");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                string fileName = applicationID + "_DOC" + standardID + Path.GetExtension(fuDocumentFile.FileName);
                fuDocumentFile.SaveAs(Path.Combine(folder, fileName));
                string path = "~/Uploads/LSSM/" + fileName;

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
        // finds the value of a column in the row that has this location type
        private string LocVal(DataTable dt, string type, string col)
        {
            foreach (DataRow row in dt.Rows)
                if (GetSafeValue(row, "LocationType") == type)
                    return GetSafeValue(row, col);
            return "";
        }
        protected void btnDownloadWord_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(hfApplicationID.Value) || hfApplicationID.Value == "0")
                {
                    ShowAlert("Please save General Information first.");
                    return;
                }

                DataTable dt = objBLL.GetApplicationForWord(Convert.ToInt32(hfApplicationID.Value));
                if (dt.Rows.Count == 0)
                {
                    ShowAlert("Application data not found.");
                    return;
                }
                DataRow r = dt.Rows[0];

                string templatePath = Server.MapPath("~/InputFiles/LSSM_Application_Template.docx");
                byte[] fileBytes = File.ReadAllBytes(templatePath);

                using (MemoryStream ms = new MemoryStream())
                {
                    ms.Write(fileBytes, 0, fileBytes.Length);

                    using (WordprocessingDocument doc = WordprocessingDocument.Open(ms, true))
                    {
                        W.Body body = doc.MainDocumentPart.Document.Body;

                        // ---- Application / General information ----
                        FindAndReplace(body, "{ApplicationNo}", GetSafeValue(r, "ApplicationNo"));
                        FindAndReplace(body, "{CompanyName}", GetSafeValue(r, "CustomerName"));
                        FindAndReplace(body, "{CustomerAddress}", GetSafeValue(r, "CustomerAddress"));
                        FindAndReplace(body, "{MainOffice}", GetSafeValue(r, "MainOffice"));
                        FindAndReplace(body, "{ProductionLocation}", GetSafeValue(r, "ProductionLocation"));
                        FindAndReplace(body, "{FillerName}", ddlContactPerson.SelectedIndex > 0 ? ddlContactPerson.SelectedItem.Text : "");
                        FindAndReplace(body, "{FillerPosition}", GetSafeValue(r, "FillerPosition"));
                        FindAndReplace(body, "{Telephone}", GetSafeValue(r, "Telephone"));
                        FindAndReplace(body, "{Email}", GetSafeValue(r, "Email"));
                        FindAndReplace(body, "{Website}", GetSafeValue(r, "Website"));
                        FindAndReplace(body, "{OrganizationArea}", GetSafeValue(r, "OrganizationArea"));
                        FindAndReplace(body, "{BusinessProcess}", GetSafeValue(r, "BusinessProcess"));

                        // ---- Personnel ----
                        FindAndReplace(body, "{EffectivePersonnel}", GetSafeValue(r, "EffectivePersonnel"));
                        FindAndReplace(body, "{Management}", GetSafeValue(r, "Management"));
                        FindAndReplace(body, "{Administration}", GetSafeValue(r, "Administration"));
                        FindAndReplace(body, "{PartTime}", GetSafeValue(r, "PartTime"));
                        FindAndReplace(body, "{Temporary}", GetSafeValue(r, "Temporary"));
                        FindAndReplace(body, "{NonPermanent}", GetSafeValue(r, "NonPermanent"));
                        FindAndReplace(body, "{Subcontractor}", GetSafeValue(r, "Subcontractor"));
                        FindAndReplace(body, "{Shift1}", GetSafeValue(r, "Shift1"));
                        FindAndReplace(body, "{Shift2}", GetSafeValue(r, "Shift2"));
                        FindAndReplace(body, "{Shift3}", GetSafeValue(r, "Shift3"));
                        FindAndReplace(body, "{ShiftDescription}", GetSafeValue(r, "ShiftDescription"));

                        // ---- Scope ----
                        FindAndReplace(body, "{RequestedScope}", GetSafeValue(r, "RequestedScope"));
                        FindAndReplace(body, "{PreviousScope}", GetSafeValue(r, "PreviousScope"));

                        // ---- Locations ----
                        //FindAndReplace(body, "{HQAddress}", GetSafeValue(r, "HQAddress"));
                        //FindAndReplace(body, "{HQActivity}", GetSafeValue(r, "HQActivity"));
                        //FindAndReplace(body, "{HQEmployees}", GetSafeValue(r, "HQEmployees"));
                        //FindAndReplace(body, "{MainAddress}", GetSafeValue(r, "MainAddress"));
                        //FindAndReplace(body, "{MainActivity}", GetSafeValue(r, "MainActivity"));
                        //FindAndReplace(body, "{MainEmployees}", GetSafeValue(r, "MainEmployees"));
                        //FindAndReplace(body, "{Other1Address}", GetSafeValue(r, "Other1Address"));
                        //FindAndReplace(body, "{Other1Activity}", GetSafeValue(r, "Other1Activity"));
                        //FindAndReplace(body, "{Other1Employees}", GetSafeValue(r, "Other1Employees"));
                        //FindAndReplace(body, "{Other2Address}", GetSafeValue(r, "Other2Address"));
                        //FindAndReplace(body, "{Other2Activity}", GetSafeValue(r, "Other2Activity"));
                        //FindAndReplace(body, "{Other2Employees}", GetSafeValue(r, "Other2Employees"));

                        // ---- Locations: one row per saved location ----
                        FillLocationRows(body, objBLL.GetApplicationLocations(Convert.ToInt32(hfApplicationID.Value)));


                        // ---- Appendix C (Transfer) ----
                        FindAndReplace(body, "{PreviousCertificationBody}", GetSafeValue(r, "PreviousCertificationBody"));
                        FindAndReplace(body, "{TransferReason}", GetSafeValue(r, "TransferReason"));
                        FindAndReplace(body, "{LastAuditDate}", GetSafeValue(r, "LastAuditDate"));

                        // ---- Checkboxes: every SP column named Chk_xxx ticks the template checkbox with the same name ----
                        foreach (DataColumn col in r.Table.Columns)
                        {
                            if (col.ColumnName.StartsWith("Chk_"))
                                SetCheckBox(body, col.ColumnName, GetSafeValue(r, col.ColumnName) == "1");
                        }
                        // ---- Standards ticked (☒) or empty (☐) ----
                        string stds = GetSafeValue(r, "CertificationStandard");
                        FindAndReplace(body, "{Chk_ISO9001}", stds.Contains("9001") ? "\u2612" : "\u2610");
                        FindAndReplace(body, "{Chk_ISO14001}", stds.Contains("14001") ? "\u2612" : "\u2610");
                        FindAndReplace(body, "{Chk_ISO45001}", stds.Contains("45001") ? "\u2612" : "\u2610");
                        FindAndReplace(body, "{Chk_Merger}",
    GetSafeValue(r, "IntegratedManagementSystem") == "Yes" ? "\u2612" : "\u2610");
                        // ---- Shift type ----
                        string shiftType = GetSafeValue(r, "ShiftType");
                        FindAndReplace(body, "{Chk_ShiftSame}", shiftType == "ShiftSameWork" ? "\u2612" : "\u2610");
                        FindAndReplace(body, "{Chk_ShiftContinuous}", shiftType == "ContinuousProcess" ? "\u2612" : "\u2610");

                        // ---- Documents: "Yes" for every uploaded document, taken from the query rows ----
                        foreach (DataRow row in dt.Rows)
                        {
                            string docId = GetSafeValue(row, "CertificationStandardID");
                            if (docId != "")
                                FindAndReplace(body, "{Doc_" + docId + "}", "Yes");
                        }

                        // placeholders of documents that were not uploaded become blank
                        foreach (W.Text t in body.Descendants<W.Text>().ToList())
                        {
                            if (t.Text != null && t.Text.Contains("{Doc_"))
                                t.Text = Regex.Replace(t.Text, @"\{Doc_\d+\}", "");
                        }
                        ClearChkPlaceholders(body);
                        FormatCheckSymbols(body);   
                        doc.MainDocumentPart.Document.Save();
                    }

                    Response.Clear();
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                    Response.AddHeader("Content-Disposition",
     "attachment; filename=Application_" + txtApplicationNo.Text.Trim().Replace("/", "-") + ".docx"); Response.BinaryWrite(ms.ToArray());
                    Response.Flush();
                    Response.End();
                }
            }
            catch (System.Threading.ThreadAbortException)
            {
                // Response.End() always throws this; ignore it
            }
            catch (Exception ex)
            {
                ShowAlert(ex.Message);
            }
        }
        // any {Chk_...} placeholder that was not filled becomes an empty box
        private void ClearChkPlaceholders(OpenXmlElement root)
        {
            foreach (W.Paragraph p in root.Descendants<W.Paragraph>().ToList())
            {
                List<W.Text> texts = p.Descendants<W.Text>().ToList();
                if (texts.Count == 0) continue;

                string full = string.Concat(texts.Select(t => t.Text));
                if (!Regex.IsMatch(full, @"\{Chk_[^}]*\}")) continue;

                texts[0].Text = Regex.Replace(full, @"\{Chk_[^}]*\}", "\u2610");
                texts[0].Space = SpaceProcessingModeValues.Preserve;
                for (int i = 1; i < texts.Count; i++)
                    texts[i].Text = "";
            }
        }
        private static W.Text NewText(string s)
        {
            return new W.Text(s) { Space = SpaceProcessingModeValues.Preserve };
        }

        private static W.Run MakeRun(W.Run source, OpenXmlElement content, bool symbolFont)
        {
            W.Run r = new W.Run();
            W.RunProperties rp = source.RunProperties != null
                ? (W.RunProperties)source.RunProperties.CloneNode(true)
                : new W.RunProperties();

            if (symbolFont)
            {
                rp.RemoveAllChildren<W.RunFonts>();
                W.RunFonts fonts = new W.RunFonts
                {
                    Ascii = "Segoe UI Symbol",
                    HighAnsi = "Segoe UI Symbol",
                    EastAsia = "Segoe UI Symbol",
                    ComplexScript = "Segoe UI Symbol"
                };
                if (rp.RunStyle != null) rp.InsertAfter(fonts, rp.RunStyle);
                else rp.InsertAt(fonts, 0);
            }

            if (rp.HasChildren) r.Append(rp);
            r.Append(content);
            return r;
        }

        private void FormatCheckSymbols(OpenXmlElement root)
        {
            const string emptyBox = "\u2610";
            const string crossBox = "\u2612";

            foreach (W.RunStyle rs in root.Descendants<W.RunStyle>().ToList())
                if (rs.Val != null && rs.Val.Value == "HTMLCode") rs.Remove();

            foreach (W.Run run in root.Descendants<W.Run>().ToList())
            {
                bool hasBox = run.Elements<W.Text>().Any(t => t.Text != null &&
                    (t.Text.Contains(emptyBox) || t.Text.Contains(crossBox)));
                if (!hasBox) continue;

                List<OpenXmlElement> newRuns = new List<OpenXmlElement>();

                foreach (OpenXmlElement child in run.ChildElements.ToList())
                {
                    if (child is W.RunProperties) continue;

                    W.Text tx = child as W.Text;
                    if (tx == null || tx.Text == null ||
                        !(tx.Text.Contains(emptyBox) || tx.Text.Contains(crossBox)))
                    {
                        newRuns.Add(MakeRun(run, child.CloneNode(true), false));
                        continue;
                    }

                    System.Text.StringBuilder sb = new System.Text.StringBuilder();
                    foreach (char ch in tx.Text)
                    {
                        if (ch == '\u2610' || ch == '\u2612')
                        {
                            if (sb.Length > 0)
                            {
                                newRuns.Add(MakeRun(run, NewText(sb.ToString()), false));
                                sb.Clear();
                            }
                            newRuns.Add(MakeRun(run, NewText(ch.ToString()), true));
                        }
                        else
                        {
                            sb.Append(ch);
                        }
                    }
                    if (sb.Length > 0)
                        newRuns.Add(MakeRun(run, NewText(sb.ToString()), false));
                }

                OpenXmlElement anchor = run;
                foreach (OpenXmlElement nr in newRuns)
                {
                    anchor.InsertAfterSelf(nr);
                    anchor = nr;
                }
                run.Remove();
            }
        }
        // Returns "" instead of failing when the column is missing or NULL
        private string GetSafeValue(DataRow row, string columnName)
        {
            if (row == null || !row.Table.Columns.Contains(columnName)) return "";
            if (row[columnName] == DBNull.Value) return "";
            return row[columnName].ToString();
        }

        // Replaces one placeholder everywhere in the document (works even when Word splits it across runs)
        private void FindAndReplace(OpenXmlElement root, string find, string value)
        {
            if (value == null) value = "";

            foreach (W.Paragraph p in root.Descendants<W.Paragraph>().ToList())
            {
                List<W.Text> texts = p.Descendants<W.Text>().ToList();
                if (texts.Count == 0) continue;

                string full = string.Concat(texts.Select(t => t.Text));
                if (full.IndexOf(find, StringComparison.Ordinal) < 0) continue;

                string replaced = full.Replace(find, value);

                // result goes in the first text node (keeps its formatting), the rest are cleared
                string[] lines = replaced.Replace("\r\n", "\n").Split('\n');
                texts[0].Text = lines[0];
                texts[0].Space = SpaceProcessingModeValues.Preserve;

                W.Run firstRun = texts[0].Parent as W.Run;
                OpenXmlElement last = texts[0];
                for (int i = 1; i < lines.Length; i++)
                {
                    W.Break br = new W.Break();
                    W.Text t = new W.Text(lines[i]) { Space = SpaceProcessingModeValues.Preserve };
                    firstRun.InsertAfter(br, last);
                    firstRun.InsertAfter(t, br);
                    last = t;
                }

                for (int i = 1; i < texts.Count; i++)
                    texts[i].Text = "";
            }
        }

        // Ticks or unticks the template checkbox that has this name
        private void SetCheckBox(OpenXmlElement root, string name, bool isChecked)
        {
            foreach (W.FormFieldData ffd in root.Descendants<W.FormFieldData>().ToList())
            {
                W.FormFieldName n = ffd.GetFirstChild<W.FormFieldName>();
                if (n == null || n.Val == null || n.Val.Value != name) continue;

                W.CheckBox cb = ffd.GetFirstChild<W.CheckBox>();
                if (cb == null) continue;

                cb.RemoveAllChildren<W.Checked>();
                if (isChecked) cb.Append(new W.Checked());
            }
        }

        private const string TafBackupFolder = "~/CustomerRequestBackUp/";
        private const string TafWordFolder = "~/CustomerRequest/";

        private string EnsureFolder(string virtualPath)
        {
            string folder = Server.MapPath(virtualPath);
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
            return folder;
        }

        // Saves the generated Word file as a backup (new file each download, timestamped)
        private void SaveTafBackup(int applicationID, byte[] bytes)
        {
            string folder = EnsureFolder(TafBackupFolder);
            string fileName = "TAF_" + applicationID + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".docx";
            File.WriteAllBytes(Path.Combine(folder, fileName), bytes);
        }
        private const string TafFilePrefix = "LSSMCustomerRequestForm-";

        protected void btnUploadTaf_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(hfApplicationID.Value) || hfApplicationID.Value == "0")
                {
                    ShowAlert("Please save General Information first.");
                    return;
                }

                if (!fuTafWord.HasFile)
                {
                    ShowAlert("Please choose a Word file.");
                    return;
                }

                if (Path.GetExtension(fuTafWord.FileName).ToLower() != ".docx")
                {
                    ShowAlert("Only .docx files are allowed.");
                    return;
                }

                // Inquiry ID comes from the hidden field set in Page_Load (falls back to session)
                string inquiryID = hdInquiryId.Value;
                if (string.IsNullOrEmpty(inquiryID) && Session["InquiryID"] != null)
                    inquiryID = Session["InquiryID"].ToString();

                int inquiryNo = ToInt(inquiryID);
                if (inquiryNo == 0)
                {
                    ShowAlert("Inquiry ID not found.");
                    return;
                }

                string folder = EnsureFolder(TafWordFolder);

                string baseName = TafFilePrefix + inquiryNo;   // LSSMCustomerRequestForm-123
                string wordPath = Path.Combine(folder, baseName + ".docx");
                string pdfPath = Path.Combine(folder, baseName + ".pdf");

                // 1. save the uploaded Word file
                fuTafWord.SaveAs(wordPath);

                // 2. convert Word to PDF (Syncfusion DocIO)
                using (FileStream wordStream = new FileStream(wordPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (Syncfusion.DocIO.DLS.WordDocument wordDoc =
                           new Syncfusion.DocIO.DLS.WordDocument(wordStream, Syncfusion.DocIO.FormatType.Docx))
                using (Syncfusion.DocIORenderer.DocIORenderer renderer = new Syncfusion.DocIORenderer.DocIORenderer())
                {
                    renderer.Settings.PreserveFormFields = true;

                    using (Syncfusion.Pdf.PdfDocument pdfDoc = renderer.ConvertToPDF(wordDoc))
                    using (FileStream pdfStream = new FileStream(pdfPath, FileMode.Create, FileAccess.Write))
                    {
                        pdfDoc.Save(pdfStream);
                    }
                }

                // 3. store both paths in LSSM_Application
                objBLL.SaveApplicationTaf(
                    Convert.ToInt32(hfApplicationID.Value),
                    TafWordFolder + baseName + ".docx",
                    TafWordFolder + baseName + ".pdf",
                    Convert.ToInt32(Session["UserID"]));

                // 4. status 16 as soon as the file is uploaded
                objBLL.UpdateApplicationStatus(Convert.ToInt32(hfApplicationID.Value), 16);

                // 5. show the link; it opens the PDF in a new tab
                hlTafPdf.NavigateUrl = TafWordFolder + baseName + ".pdf?v=" + DateTime.Now.Ticks;
                hlTafPdf.Visible = true;

                ShowAlert("Customer Test Application uploaded and PDF created successfully.");
            }
            catch (Exception ex)
            {
                ShowAlert(ex.Message);
            }
        }


        // Repeats the template row ({LocAddress} row) once for every saved location
        private void FillLocationRows(OpenXmlElement root, DataTable locations)
        {
            W.TableRow template = root.Descendants<W.TableRow>()
                .FirstOrDefault(r => r.InnerText.Contains("{LocAddress}"));
            if (template == null) return;

            // no locations: keep one empty row
            if (locations == null || locations.Rows.Count == 0)
            {
                FindAndReplace(template, "{LocType}", "");
                FindAndReplace(template, "{LocAddress}", "");
                FindAndReplace(template, "{LocActivity}", "");
                FindAndReplace(template, "{LocEmployees}", "");
                return;
            }

            OpenXmlElement anchor = template;
            foreach (DataRow dr in locations.Rows)
            {
                W.TableRow row = (W.TableRow)template.CloneNode(true);
                FindAndReplace(row, "{LocType}", GetSafeValue(dr, "LocationType"));
                FindAndReplace(row, "{LocAddress}", GetSafeValue(dr, "LocationAddress"));
                FindAndReplace(row, "{LocActivity}", GetSafeValue(dr, "Processes"));
                FindAndReplace(row, "{LocEmployees}", GetSafeValue(dr, "Employees"));
                anchor.InsertAfterSelf(row);
                anchor = row;
            }
            template.Remove();
        }

        /***************************************************************************/
        private DataTable CreateSiteTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("LocationID");
            dt.Columns.Add("LocationType");
            dt.Columns.Add("LocationAddress");
            dt.Columns.Add("Employees");
            dt.Columns.Add("Processes");
            dt.Columns.Add("Saved");          // 1 = in the database, 0 = not saved yet
            return dt;
        }

        protected void btnAddSite_Click(object sender, EventArgs e)
        {
            if (txtLocationAddress.Text.Trim() == "")
            {
                ShowAlert("Please enter the location.");
                return;
            }

            DataTable dt = ViewState["Sites"] == null ? CreateSiteTable() : (DataTable)ViewState["Sites"];

            DataRow dr = dt.NewRow();
            dr["LocationID"] = "0";
            dr["LocationType"] = ddlLocationType.SelectedValue;
            dr["LocationAddress"] = txtLocationAddress.Text.Trim();
            dr["Employees"] = ToInt(txtEmployeeCount.Text).ToString();
            dr["Processes"] = txtProcesses.Text.Trim();
            dr["Saved"] = "0";
            dt.Rows.Add(dr);

            ViewState["Sites"] = dt;
            BindSiteGrid();
            ClearSiteControls();
        }

        protected void ClearSiteControls()
        {
            ddlLocationType.ClearSelection();
            txtLocationAddress.Text = "";
            txtProcesses.Text = "";
            txtEmployeeCount.Text = "";      // was txtEmployees, which cleared the General Information box
        }

        protected void gvSites_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            DataTable dt = (DataTable)ViewState["Sites"];
            GridViewRow row = gvSites.Rows[e.RowIndex];

            dt.Rows[e.RowIndex]["LocationType"] = ((TextBox)row.Cells[0].Controls[0]).Text.Trim();
            dt.Rows[e.RowIndex]["LocationAddress"] = ((TextBox)row.Cells[1].Controls[0]).Text.Trim();
            dt.Rows[e.RowIndex]["Processes"] = ((TextBox)row.Cells[2].Controls[0]).Text.Trim();
            dt.Rows[e.RowIndex]["Employees"] = ToInt(((TextBox)row.Cells[3].Controls[0]).Text).ToString();
            dt.Rows[e.RowIndex]["Saved"] = "0";   // edited, so it needs saving again

            ViewState["Sites"] = dt;
            gvSites.EditIndex = -1;
            BindSiteGrid();
        }

        protected void gvSites_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            DataTable dt = (DataTable)ViewState["Sites"];

            // a saved location is also removed from the database, otherwise it would still print in Word
            int locationID = ToInt(dt.Rows[e.RowIndex]["LocationID"].ToString());
            if (locationID > 0)
                objBLL.DeleteApplicationLocation(locationID);

            dt.Rows[e.RowIndex].Delete();
            dt.AcceptChanges();

            ViewState["Sites"] = dt;
            gvSites.EditIndex = -1;
            BindSiteGrid();
        }

        // shows what is really in the database (with the real LocationIDs)
        private void LoadSitesFromDb(int applicationID)
        {
            DataTable db = objBLL.GetApplicationLocations(applicationID);
            DataTable dt = CreateSiteTable();

            foreach (DataRow r in db.Rows)
            {
                DataRow n = dt.NewRow();
                n["LocationID"] = r["LocationID"].ToString();
                n["LocationType"] = r["LocationType"].ToString();
                n["LocationAddress"] = r["LocationAddress"].ToString();
                n["Employees"] = r["Employees"].ToString();
                n["Processes"] = r["Processes"].ToString();
                n["Saved"] = "1";
                dt.Rows.Add(n);
            }

            ViewState["Sites"] = dt;
            BindSiteGrid();
        }

        protected void btnMultiSiteSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(hfApplicationID.Value) || hfApplicationID.Value == "0")
                {
                    ShowAlert("Please save General Information first.");
                    return;
                }

                int applicationID = Convert.ToInt32(hfApplicationID.Value);
                DataTable dt = (DataTable)ViewState["Sites"];

                if (dt == null || dt.Rows.Count == 0)
                {
                    ShowAlert("Please add at least one site.");
                    return;
                }

                foreach (DataRow dr in dt.Rows)
                {
                    if (dr["Saved"].ToString() == "1") continue;   // 

                    objBLL.SaveApplicationLocation(
                        ToInt(dr["LocationID"].ToString()),
                        applicationID,
                        dr["LocationType"].ToString(),
                        dr["LocationAddress"].ToString(),
                        ToInt(dr["Employees"].ToString()),
                        dr["Processes"].ToString(),
                        Convert.ToInt32(Session["UserID"]));
                }

                LoadSitesFromDb(applicationID);
                ShowAlert("Multi-site details saved successfully.");
            }
            catch (Exception ex)
            {
                ShowAlert(ex.Message);
            }
        }
    }
}
