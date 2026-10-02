using LIMS.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using DataTable = System.Data.DataTable;

namespace LIMS
{
    public partial class GenerateInspectionPlan : System.Web.UI.Page
    {
        DAL.IAT _cm = new DAL.IAT(); int InspectionPlanID = 0;

        // Shapes of the JSON saved by InspectionPlan.aspx (InspectionPlan.InspectorsJson / ScheduleJson)
        public class InspectorItem
        {
            public int SNo { get; set; }
            public string InspectorName { get; set; }
        }

        public class ScheduleItem
        {
            public int SNo { get; set; }
            public string DayLabel { get; set; }
            public DateTime? ScheduleDate { get; set; }
            public string TimeSlot { get; set; }
            public string PersonInCharge { get; set; }
            public string Activity { get; set; }
        }

        private static string Enc(string s)
        {
            return HttpUtility.HtmlEncode(s ?? "");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Usertype"] != null)
            {
                if (Request.QueryString["id"] != null)
                {
                    InspectionPlanID = Convert.ToInt32(Request.QueryString["id"].ToString());

                    string CompanyName = ""; string CompanyAddress = "";
                    string InspectionStandard = ""; string InspectionType = ""; string InspectionRequest = "";
                    List<InspectorItem> inspectors = new List<InspectorItem>();
                    List<ScheduleItem> schedules = new List<ScheduleItem>();

                    StringBuilder sbHeader = new StringBuilder();
                    StringBuilder sbSchedule = new StringBuilder();
                    StringBuilder sbFooter = new StringBuilder();
                    StringBuilder sbInspectors = new StringBuilder();
                    mailer objEmail = new mailer();
                    string body = ""; string str = ""; string filename = ""; string html = "";

                    // Single table now: InspectionPlan (inspectors + schedule are JSON columns)
                    DataTable dtPlan = _cm.GetInspectionPlanDetails(InspectionPlanID);
                    if (dtPlan.Rows.Count > 0)
                    {
                        DataRow row = dtPlan.Rows[0];
                        CompanyName = row["CompanyName"] != DBNull.Value ? row["CompanyName"].ToString() : "";
                        CompanyAddress = row["CompanyAddress"] != DBNull.Value ? row["CompanyAddress"].ToString() : "";
                        InspectionStandard = row["InspectionStandard"] != DBNull.Value ? row["InspectionStandard"].ToString() : "";
                        InspectionType = row["InspectionType"] != DBNull.Value ? row["InspectionType"].ToString() : "";
                        InspectionRequest = row["InspectionRequest"] != DBNull.Value ? row["InspectionRequest"].ToString() : "";

                        inspectors = JsonFieldHelper.FromJson<List<InspectorItem>>(row["InspectorsJson"]) ?? new List<InspectorItem>();
                        schedules = JsonFieldHelper.FromJson<List<ScheduleItem>>(row["ScheduleJson"]) ?? new List<ScheduleItem>();
                    }

                    int inspectorNo = 1;
                    foreach (InspectorItem insp in inspectors.OrderBy(x => x.SNo))
                    {
                        sbInspectors.Append(inspectorNo + ". " + Enc(insp.InspectorName) + "<br/>");
                        inspectorNo++;
                    }

                    sbHeader.Append(@"<table style='width:100%; border:none; font-family:Arial, sans-serif; font-size:12px; margin-top:15px;'>
                        <tr>
                            <td style='width:20%; padding:4px; vertical-align:top;'>Nama Perusahaan</td>
                            <td style='width:3%; padding:4px; vertical-align:top;'>:</td>
                            <td style='padding:4px;'>" + Enc(CompanyName) + @"</td>
                        </tr>
                        <tr>
                            <td style='padding:4px; vertical-align:top;'>Alamat Perusahaan</td>
                            <td style='padding:4px; vertical-align:top;'>:</td>
                            <td style='padding:4px;'>" + Enc(CompanyAddress) + @"</td>
                        </tr>
                        <tr>
                            <td style='padding:4px; vertical-align:top;'>Tim Inspektor</td>
                            <td style='padding:4px; vertical-align:top;'>:</td>
                            <td style='padding:4px;'>" + sbInspectors.ToString() + @"</td>
                        </tr>
                        <tr>
                            <td style='padding:4px; vertical-align:top;'>Standar Inspeksi</td>
                            <td style='padding:4px; vertical-align:top;'>:</td>
                            <td style='padding:4px;'>" + Enc(InspectionStandard) + @"</td>
                        </tr>
                        <tr>
                            <td style='padding:4px; vertical-align:top;'>Jenis Inspeksi</td>
                            <td style='padding:4px; vertical-align:top;'>:</td>
                            <td style='padding:4px;'>" + Enc(InspectionType) + @"</td>
                        </tr>
                        <tr>
                            <td style='padding:4px; vertical-align:top;'>Permintaan Inspeksi</td>
                            <td style='padding:4px; vertical-align:top;'>:</td>
                            <td style='padding:4px;'>" + Enc(InspectionRequest) + @"</td>
                        </tr>
                    </table>");

                    sbSchedule.Append(@"<table style='width:100%; border-collapse:collapse; margin-top:15px; font-size:12px;'>
                        <tr style='background-color:#B4C6E7; text-align: center;'>
                            <th style='border:1px solid black; padding:6px; width:20%;'>Tanggal / Watu</th>
                            <th style='border:1px solid black; padding:6px; width:25%;'>Penanggung Jawab</th>
                            <th style='border:1px solid black; padding:6px; width:55%;'>Kegiatan</th>
                        </tr>");

                    string currentDay = null;
                    foreach (ScheduleItem item in schedules.OrderBy(x => x.SNo))
                    {
                        string dayLabel = item.DayLabel ?? "";
                        string scheduleDate = item.ScheduleDate.HasValue
                            ? item.ScheduleDate.Value.ToString("dddd, d MMMM yyyy", new System.Globalization.CultureInfo("id-ID"))
                            : "";

                        if (dayLabel != currentDay)
                        {
                            string dayHeaderText = dayLabel + (string.IsNullOrEmpty(scheduleDate) ? "" : " " + scheduleDate);
                            sbSchedule.Append("<tr style='background-color:#B4C6E7;'><td colspan='3' style='border:1px solid black; padding:6px; font-weight:bold;'>" + Enc(dayHeaderText) + "</td></tr>");
                            currentDay = dayLabel;
                        }

                        sbSchedule.Append("<tr>");
                        sbSchedule.Append("<td style='border:1px solid black; padding:6px;'>" + Enc(item.TimeSlot) + "</td>");
                        sbSchedule.Append("<td style='border:1px solid black; padding:6px;'>" + Enc(item.PersonInCharge) + "</td>");
                        sbSchedule.Append("<td style='border:1px solid black; padding:6px;'>" + Enc(item.Activity) + "</td>");
                        sbSchedule.Append("</tr>");
                    }
                    sbSchedule.Append("</table>");

                    sbFooter.Append(@"<table style='width:100%; margin-top:60px; font-family:Times New Roman; font-size:12px;'>
                        <tr><td style='padding-left:60px;'>Dibuat oleh :</td></tr>
                        <tr><td style='height:80px;'></td></tr>
                        <tr><td style='text-align:center;'>(&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;)</td></tr>
                        <tr><td style='text-align:center;'>Inspektor</td></tr>
                    </table>");

                    body = objEmail.PrepareMailBodyWith("InspectionPlan.html",
                        "{Documentno}", "TSQ-IAT-FM-034",
                        "{Revisi}", "01",
                        "{Halaman}", "1 of 1",
                        "{TanggalEfektif}", "27 Jan 2025",
                        "{Header}", sbHeader.ToString(),
                        "{Schedule}", sbSchedule.ToString(),
                        "{Footer}", sbFooter.ToString());
                    str = body.ToString();
                    filename = Server.MapPath("//InspectionPlan/InspectionPlan-" + InspectionPlanID + ".html");
                    System.IO.File.WriteAllText(@filename, str);
                    html = File.ReadAllText(HttpContext.Current.Server.MapPath("//InspectionPlan/InspectionPlan-" + InspectionPlanID + ".html"));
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