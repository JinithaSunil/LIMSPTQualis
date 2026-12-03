using DocumentFormat.OpenXml.Presentation;
using iTextSharp.text.pdf.security;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Numerics;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace LIMS
{
    public partial class ApplicationList : System.Web.UI.Page
    {
        DAL.CM _cm = new DAL.CM();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindApplications();
            }
        }
        protected void BindApplications()
        {
            DataTable dt = new DataTable();
            if (Request.QueryString["t"] != null)
            {
                string status = Request.QueryString["t"].ToString();
                if (status != "")
                {
                    dt = _cm.GetLSSMApplications(Convert.ToInt32(status));
                }
            }
            else
            {
                if (Request.QueryString["d"] != null)
                {
                    string department = Request.QueryString["d"].ToString();
                    if (department == "LSSM")
                    {
                        dt = _cm.GetLSSMApplications();
                    }
                    if (department == "LSPro")
                    {
                        //dt = _cm.GetLSProApplications();
                    }
                }
            }

            if (dt.Rows.Count > 0)
            {
                gvApplications.DataSource = dt;
                gvApplications.DataBind();
            }
        }

        protected void gvApplications_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Next")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);

                GridViewRow row = gvApplications.Rows[rowIndex];

                Label lblMessage = row.FindControl("lblMessage") as Label;

                int applicationID = Convert.ToInt32(
                    gvApplications.DataKeys[rowIndex].Values["ApplicationID"]);

                int inquiryID = Convert.ToInt32(
                    gvApplications.DataKeys[rowIndex].Values["InquiryID"]);

                int applicationStatusID = _cm.GetApplicationStatus(applicationID);

                string pageUrl = "";
                string extra = "";

                switch (applicationStatusID)
                {
                    case 16: //New Application, Next Application Verification
                        pageUrl = "LSSM_ApplicationVerification.aspx";
                        extra = "&ApplicationID=" + applicationID + "&InquiryID=" + inquiryID;
                        break;

                    case 17: //Application Verified, Next Service Aggreement
                        pageUrl = "LSSM_CooperationAgreement.aspx";
                        extra = "&ApplicationID=" + applicationID + "&InquiryID=" + inquiryID;
                        break;

                    case 18: //Service Aggreement, Next S1-Audit Assignment
                        pageUrl = "LSSM_S2_AuditAssignment.aspx";
                        break;

                    case 19: //S1-Audit Assignment, Next S1-Audit Plan
                        pageUrl = "LSSM_AuditPlan.aspx";
                        break;

                    case 20: //S1-Audit Plan, Next S1-Attendance Register
                        pageUrl = "LSSM_AttendanceRegister.aspx";
                        break;

                    case 21: //S1-Attendance Register, Next S1-Declaration
                        pageUrl = "LSSM_Declaration.aspx";
                        break;

                    case 22: //S1-Declaration, Next S1-Audit Report
                        pageUrl = "LSSM_AuditReportTemplate.aspx";
                        break;

                    case 23: //S1-Audit Report, Next S1-Verification
                        pageUrl = "LSSM_S1_VerificationOfFindings.aspx";
                        break;

                    case 24: //S1-Verification, Next S2-Audit Assignment
                        pageUrl = "LSSM_S2_AuditAssignment.aspx";
                        break;

                    case 25: //S2-Audit Assignment, Next S2-Audit Plan
                        pageUrl = "LSSM_AuditPlan.aspx";
                        break;

                    case 26: //S2-Audit Plan, Next S2-Attendance Register
                        pageUrl = "LSSM_AttendanceRegister.aspx";
                        break;

                    case 27: //S2-Attendance Register, Next S2-Declaration
                        pageUrl = "LSSM_Declaration.aspx";
                        break;

                    case 28: //S2-Declaration, Next S2-Audit Report
                        pageUrl = "LSSM_AuditReportTemplate.aspx";
                        break;

                    case 29: //S2-Audit Report, Next S2-Corrective Action Report
                        pageUrl = "LSSM_S2_CorrectiveActionRequest.aspx";
                        break;

                    case 30: //S2-Corrective Action Report, Next Panel Team Assignment
                        pageUrl = "LSSM_PanelAssignment.aspx";
                        break;

                    case 31: //Panel Team Assignment, Next Panel Meeting Minutes
                        pageUrl = "LSSM_PanelMeeting.aspx";
                        break;

                    case 32: //Panel Meeting Minutes, Next Certificate Issued
                        pageUrl = "LSSM_IMSCertificate.aspx";
                        break;

                    case 33: //Certificate Issued, Next SV-Audit Assignment
                        pageUrl = "LSSM_SV_AuditAssignment.aspx";
                        break;

                    case 34: //SV-Audit Assignment, Next SV-Audit Plan
                        pageUrl = "LSSM_SV_AuditPlan.aspx";
                        break;

                    case 35: //SV-Audit Plan, Next SV-Attendance Register
                        pageUrl = "LSSM_SV_AttendanceRegister.aspx";
                        break;

                    case 36: //SV-Attendance Register, Next SV-Declaration
                        pageUrl = "LSSM_SV_Declaration.aspx";
                        break;

                    case 37: //SV-Declaration, Next SV-Audit Report
                        pageUrl = "LSSM_SV_AuditReportTemplate.aspx";
                        break;

                    case 38: //SV-Audit Report, Next SV-Questionnaire
                        pageUrl = "LSSM_SV_Questionnaire.aspx";
                        break;

                    case 39: //SV-Questionnaire, last step
                        lblMessage.Text = "All steps are completed for this application.";
                        return;

                    default:
                        lblMessage.Text = "No next step is configured for this application status.";
                        return;
                }

                Response.Redirect(pageUrl + "?id=" + applicationID + extra, false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

    }
}