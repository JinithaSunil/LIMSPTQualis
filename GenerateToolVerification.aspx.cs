using LIMS.DAL;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using DataTable = System.Data.DataTable;

namespace LIMS
{
    public partial class GenerateToolVerification : System.Web.UI.Page
    {
        DAL.IAT _cm = new DAL.IAT(); int VerificationID = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Usertype"] != null)
            {
                if (Request.QueryString["id"] != null)
                {
                    VerificationID = Convert.ToInt32(Request.QueryString["id"].ToString());

                    string ToolName = ""; string ToolCode = ""; string City = ""; string VerifierName = ""; string VerificationDate = "";

                    StringBuilder sbHeader = new StringBuilder();
                    StringBuilder sbChecklist = new StringBuilder();
                    StringBuilder sbFooter = new StringBuilder();
                    mailer objEmail = new mailer();
                    string body = ""; string str = ""; string filename = ""; string html = "";

                    DataTable dtVerification = _cm.GetToolVerificationById(VerificationID);
                    if (dtVerification.Rows.Count > 0)
                    {
                        DataRow row = dtVerification.Rows[0];
                        ToolName = row["EquipmentName"] != DBNull.Value ? row["EquipmentName"].ToString() : "";
                        ToolCode = row["EquipmentCode"] != DBNull.Value ? row["EquipmentCode"].ToString() : "";
                        City = row["City"] != DBNull.Value ? row["City"].ToString() : "";
                        VerifierName = row["VerifierName"] != DBNull.Value ? row["VerifierName"].ToString() : "";
                        VerificationDate = row["VerificationDate"] != DBNull.Value ? Convert.ToDateTime(row["VerificationDate"]).ToString("d MMMM yyyy", new System.Globalization.CultureInfo("id-ID")) : "";
                    }

                    sbHeader.Append(@"<table style='width:100%; border:none; font-family:Arial, sans-serif; font-size:12px; margin-top:15px;'>
                        <tr>
                            <td style='width:20%; padding:4px; vertical-align:top;'>Tool Name</td>
                            <td style='width:3%; padding:4px; vertical-align:top;'>:</td>
                            <td style='padding:4px;'>" + ToolName + @"</td>
                        </tr>
                        <tr>
                            <td style='padding:4px; vertical-align:top;'>Tool Code</td>
                            <td style='padding:4px; vertical-align:top;'>:</td>
                            <td style='padding:4px;'>" + ToolCode + @"</td>
                        </tr>
                    </table>");

                    DataTable dtDetails = _cm.GetToolVerificationDetails(VerificationID);

                    sbChecklist.Append(@"<table style='width:100%; border-collapse:collapse; margin-top:15px; font-size:12px;'>
                        <tr style='background-color:#B4C6E7; text-align: center;'>
                            <th style='border:1px solid black; padding:6px; width:5%;'>No</th>
                            <th style='border:1px solid black; padding:6px; width:30%;'>Fulfillment</th>
                            <th style='border:1px solid black; padding:6px; width:25%;'>Current Condition</th>
                            <th style='border:1px solid black; padding:6px; width:25%;'>Supporting Document</th>
                            <th style='border:1px solid black; padding:6px; width:15%;'>Verification (OK / Not OK)</th>
                        </tr>");

                    foreach (DataRow row in dtDetails.Rows)
                    {
                        string sNo = row["SNo"] != DBNull.Value ? row["SNo"].ToString() : "";
                        string question = row["Question"] != DBNull.Value ? row["Question"].ToString() : "";
                        string actualCondition = row["ActualCondition"] != DBNull.Value ? row["ActualCondition"].ToString() : "";
                        string supportingDocument = row["SupportingDocument"] != DBNull.Value ? row["SupportingDocument"].ToString() : "";
                        string verificationResult = row["VerificationResult"] != DBNull.Value ? row["VerificationResult"].ToString() : "";

                        sbChecklist.Append("<tr>");
                        sbChecklist.Append("<td style='border:1px solid black; padding:6px; text-align:center;'>" + sNo + "</td>");
                        sbChecklist.Append("<td style='border:1px solid black; padding:6px;'>" + question + "</td>");
                        sbChecklist.Append("<td style='border:1px solid black; padding:6px;'>" + actualCondition + "</td>");
                        sbChecklist.Append("<td style='border:1px solid black; padding:6px;'>" + supportingDocument + "</td>");
                        sbChecklist.Append("<td style='border:1px solid black; padding:6px; text-align:center;'>" + verificationResult + "</td>");
                        sbChecklist.Append("</tr>");
                    }
                    sbChecklist.Append("</table>");

                    sbFooter.Append(@"<table style='width:100%; margin-top:40px; font-family:Times New Roman; font-size:12px;'>
                        <tr>
                            <td style='width:60%;'></td>
                            <td style='width:40%; border:1px solid black; padding:10px; text-align:center;'>
                                " + City + ", " + VerificationDate + @"<br/>
                                Verifier<br/><br/><br/><br/>
                                (&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;)
                            </td>
                        </tr>
                    </table>");

                    body = objEmail.PrepareMailBodyWith("Toolverification.html",
                        "{Documentno}", "TSQ-IAT-FM-059",
                        "{Revisi}", "00",
                        "{Halaman}", "1 of 1",
                        "{TanggalEfektif}", "5 Mei 2025",
                        "{Header}", sbHeader.ToString(),
                        "{Checklist}", sbChecklist.ToString(),
                        "{Footer}", sbFooter.ToString());
                    str = body.ToString();
                    filename = Server.MapPath("//ToolVerification/ToolVerification-" + VerificationID + ".html");
                    System.IO.File.WriteAllText(@filename, str);
                    html = File.ReadAllText(HttpContext.Current.Server.MapPath("//ToolVerification/ToolVerification-" + VerificationID + ".html"));
                    divCRFReview.InnerHtml = html;
                    GC.Collect();
                }
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
        }
    }
}