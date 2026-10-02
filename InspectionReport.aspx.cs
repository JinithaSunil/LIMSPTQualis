using System;
using System.IO;
using System.Web;
using LIMS.DAL;

namespace LIMS
{
    public partial class InspectionReport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Form.Enctype = "multipart/form-data";

            if (!IsPostBack)
            {
                txtInspectionDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                txtInspectedBy.Text = "PT. QUALIS INDONESIA";
                txtStandardDocument.Text = "SNI 7391: 2008 ; Customer Specs.";

                txtConclusion1Clause.Text = "4.4.1.1";
                txtConclusion1Description.Text = "Lighting on the road section.";
                txtConclusion1Standard.Text = "SNI 7391: 2008, Customer spec.";

                txtConclusion2Description.Text = "Lighting strength (illuminance).";
                txtConclusion2Standard.Text = "SNI 7391: 2008";

                txtConclusion3Description.Text = "Luminance.";
                txtConclusion3Standard.Text = "SNI 7391: 2008";

                if (Request.QueryString["saved"] == "1")
                {
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                    lblMessage.Text = "Inspection Report saved successfully.";
                }
            }
        }

        private string SaveUploadedFile(HttpPostedFile file, string folderPath, string baseFileName)
        {
            if (file == null || file.ContentLength <= 0) return null;
            if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);
            string ext = Path.GetExtension(file.FileName);
            string fileName = baseFileName + ext;
            file.SaveAs(Path.Combine(folderPath, fileName));
            return fileName;
        }

        private int GetRowCount(string hiddenFieldName)
        {
            int count = 0;
            int.TryParse(Request.Form[hiddenFieldName], out count);
            return count;
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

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

            IAT objCM = new IAT();
            try
            {
                int newInspectionId = objCM.InsertInspectionReport(
                    txtWorkOrderNo.Text.Trim(),
                    txtReportNo.Text.Trim(),
                    txtCompanyName.Text.Trim(),
                    txtCompanyAddress.Text.Trim(),
                    txtLetterNo.Text.Trim(),
                    txtProductName.Text.Trim(),
                    txtProductBrand.Text.Trim(),
                    txtProductType.Text.Trim(),
                    txtProductSpecification.Text.Trim(),
                    txtInspectedLocation.Text.Trim(),
                    txtRoadClassification.Text.Trim(),
                    txtTotalAreaInspected.Text.Trim(),
                    txtNumberOfPointsInspected.Text.Trim(),
                    txtInspectionDate.Text.Trim(),
                    txtInspectedBy.Text.Trim(),
                    txtStandardDocument.Text.Trim(),
                    txtNotes.Text.Trim(),
                    ddlConclusionResult.SelectedValue,
                    txtMeasurementResultNotes.Text.Trim(),
                    organizationId,
                    employeeId);

                string baseFolderPath = Server.MapPath("~/UploadedFilesIAT/InspectionReport/" + newInspectionId + "/");
                string baseRelativePath = "UploadedFilesIAT/InspectionReport/" + newInspectionId + "/";

                int toolCount = GetRowCount("hidToolRowCount");
                int toolSNo = 1;
                for (int i = 0; i < toolCount; i++)
                {
                    string toolName = Request.Form["ToolName_" + i];
                    if (!string.IsNullOrWhiteSpace(toolName))
                        objCM.InsertInspectionReportTool(newInspectionId, toolSNo++, toolName.Trim());
                }

                string picturesFolderPath = baseFolderPath + "Pictures/";
                int pictureCount = GetRowCount("hidPictureRowCount");
                int picSNo = 1;
                for (int i = 0; i < pictureCount; i++)
                {
                    HttpPostedFile file = Request.Files["PictureFile_" + i];
                    string label = Request.Form["PictureLabel_" + i];
                    string caption = Request.Form["PictureCaption_" + i];
                    string savedFile = SaveUploadedFile(file, picturesFolderPath, "Picture" + picSNo);
                    if (savedFile != null)
                    {
                        objCM.InsertInspectionReportPicture(newInspectionId, picSNo, label, caption, baseRelativePath + "Pictures/" + savedFile);
                        picSNo++;
                    }
                }

                objCM.InsertInspectionReportConclusion(newInspectionId, 1, txtConclusion1Clause.Text.Trim(),
                    txtConclusion1Description.Text.Trim(), txtConclusion1Standard.Text.Trim(), ddlConclusion1Result.SelectedValue);
                objCM.InsertInspectionReportConclusion(newInspectionId, 2, txtConclusion2Clause.Text.Trim(),
                    txtConclusion2Description.Text.Trim(), txtConclusion2Standard.Text.Trim(), ddlConclusion2Result.SelectedValue);
                objCM.InsertInspectionReportConclusion(newInspectionId, 3, txtConclusion3Clause.Text.Trim(),
                    txtConclusion3Description.Text.Trim(), txtConclusion3Standard.Text.Trim(), ddlConclusion3Result.SelectedValue);

                int areaCount = GetRowCount("hidAreaRowCount");
                int areaSNo = 1;
                for (int i = 0; i < areaCount; i++)
                {
                    string label = Request.Form["AreaLabel_" + i];
                    string value = Request.Form["AreaValue_" + i];
                    if (!string.IsNullOrWhiteSpace(label) || !string.IsNullOrWhiteSpace(value))
                        objCM.InsertInspectionReportAreaDescription(newInspectionId, areaSNo++, label, value);
                }

                string layoutFolderPath = baseFolderPath + "Layout/";
                int layoutCount = GetRowCount("hidLayoutRowCount");
                int layoutSNo = 1;
                for (int i = 0; i < layoutCount; i++)
                {
                    HttpPostedFile file = Request.Files["LayoutFile_" + i];
                    string caption = Request.Form["LayoutCaption_" + i];
                    string savedFile = SaveUploadedFile(file, layoutFolderPath, "Layout" + layoutSNo);
                    if (savedFile != null)
                    {
                        objCM.InsertInspectionReportLayoutImage(newInspectionId, layoutSNo, caption, baseRelativePath + "Layout/" + savedFile);
                        layoutSNo++;
                    }
                }

                int measurementCount = GetRowCount("hidMeasurementRowCount");
                int measurementSNo = 1;
                for (int i = 0; i < measurementCount; i++)
                {
                    string pointNo = Request.Form["PointNo_" + i];
                    string illuminance = Request.Form["Illuminance_" + i];
                    string luminance = Request.Form["Luminance_" + i];
                    string notes = Request.Form["MeasurementNotes_" + i];
                    if (!string.IsNullOrWhiteSpace(pointNo) || !string.IsNullOrWhiteSpace(illuminance)
                        || !string.IsNullOrWhiteSpace(luminance) || !string.IsNullOrWhiteSpace(notes))
                        objCM.InsertInspectionReportMeasurement(newInspectionId, measurementSNo++, pointNo, illuminance, luminance, notes);
                }

                objCM.InsertInspectionReportSummary(newInspectionId, 1, "Strong Lighting (Illuminance) lux",
                    Request.Form["SummaryAverageIlluminance"], Request.Form["SummaryMinimumIlluminance"],
                    Request.Form["SummaryMaximumIlluminance"], Request.Form["SummaryStandardAverageIlluminance"],
                    Request.Form["SummaryConclusionIlluminance"]);

                objCM.InsertInspectionReportSummary(newInspectionId, 2, "Luminance (cd/m2)",
                    Request.Form["SummaryAverageLuminance"], Request.Form["SummaryMinimumLuminance"],
                    Request.Form["SummaryMaximumLuminance"], Request.Form["SummaryStandardAverageLuminance"],
                    Request.Form["SummaryConclusionLuminance"]);

                string appendixFolderPath = baseFolderPath + "Appendix/";
                int appendixCount = GetRowCount("hidAppendixRowCount");
                int appendixSNo = 1;
                for (int i = 0; i < appendixCount; i++)
                {
                    HttpPostedFile file = Request.Files["AppendixFile_" + i];
                    string title = Request.Form["AppendixTitle_" + i];
                    string savedFile = SaveUploadedFile(file, appendixFolderPath, "Appendix" + appendixSNo);
                    if (savedFile != null)
                    {
                        objCM.InsertInspectionReportAppendix(newInspectionId, appendixSNo, title, baseRelativePath + "Appendix/" + savedFile);
                        appendixSNo++;
                    }
                }
                //AuditLogger.Log("InspectionReport", "Insert", "Inspection Report Created - ID: " + newInspectionId, employeeId);

                string reportUrl = ResolveUrl("~/GenerateInspectionReport.aspx?ID=" + newInspectionId);
                ClientScript.RegisterStartupScript(this.GetType(), "openReport",
                    "window.open('" + reportUrl + "', '_blank');", true);

                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Inspection Report saved successfully.";
            }
            catch (Exception ex)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Error saving Inspection Report: " + ex.Message;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.Url.AbsoluteUri, false);
        }
    }
}
