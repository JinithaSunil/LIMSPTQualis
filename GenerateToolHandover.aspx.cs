using LIMS.DAL;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using DataTable = System.Data.DataTable;

namespace LIMS
{
    public partial class GenerateToolHandover : System.Web.UI.Page
    {
        DAL.IAT _cm = new DAL.IAT(); int HandoverID = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Usertype"] != null)
            {
                if (Request.QueryString["id"] != null)
                {
                    HandoverID = Convert.ToInt32(Request.QueryString["id"].ToString());

                    string HandoverDate = ""; string GiverName = ""; string Department = ""; string RecipientName = "";
                    string ToolName = ""; string InventoryCode = ""; string Specification = ""; string Quantity = ""; string PlannedReturnDate = "";
                    string BorrowDate = ""; string BorrowSignatoryName = ""; string BorrowCondition = "";
                    string ActualReturnDate = ""; string ReturnSignatoryName = ""; string ReturnCondition = "";

                    StringBuilder sbHeader = new StringBuilder();
                    StringBuilder sbToolDetails = new StringBuilder();
                    StringBuilder sbStatement = new StringBuilder();
                    StringBuilder sbRecord = new StringBuilder();
                    mailer objEmail = new mailer();
                    string body = ""; string str = ""; string filename = ""; string html = "";

                    DataTable dtHandover = _cm.GetToolHandoverById(HandoverID);
                    if (dtHandover.Rows.Count > 0)
                    {
                        DataRow row = dtHandover.Rows[0];
                        HandoverDate = row["HandoverDate"] != DBNull.Value ? Convert.ToDateTime(row["HandoverDate"]).ToString("d MMMM yyyy") : "";
                        GiverName = row["GiverName"] != DBNull.Value ? row["GiverName"].ToString() : "";
                        Department = row["Department"] != DBNull.Value ? row["Department"].ToString() : "";
                        RecipientName = row["RecipientName"] != DBNull.Value ? row["RecipientName"].ToString() : "";
                        ToolName = row["EquipmentName"] != DBNull.Value ? row["EquipmentName"].ToString() : "";
                        InventoryCode = row["InventoryCode"] != DBNull.Value ? row["InventoryCode"].ToString() : "";
                        Specification = row["Specification"] != DBNull.Value ? row["Specification"].ToString() : "";
                        Quantity = row["Quantity"] != DBNull.Value ? row["Quantity"].ToString() : "";
                        PlannedReturnDate = row["PlannedReturnDate"] != DBNull.Value ? Convert.ToDateTime(row["PlannedReturnDate"]).ToString("d MMMM yyyy") : "";
                        BorrowDate = row["BorrowDate"] != DBNull.Value ? Convert.ToDateTime(row["BorrowDate"]).ToString("d MMMM yyyy") : "";
                        BorrowSignatoryName = row["BorrowSignatoryName"] != DBNull.Value ? row["BorrowSignatoryName"].ToString() : "";
                        BorrowCondition = row["BorrowCondition"] != DBNull.Value ? row["BorrowCondition"].ToString() : "";
                        ActualReturnDate = row["ActualReturnDate"] != DBNull.Value ? Convert.ToDateTime(row["ActualReturnDate"]).ToString("d MMMM yyyy") : "";
                        ReturnSignatoryName = row["ReturnSignatoryName"] != DBNull.Value ? row["ReturnSignatoryName"].ToString() : "";
                        ReturnCondition = row["ReturnCondition"] != DBNull.Value ? row["ReturnCondition"].ToString() : "";
                    }

                    sbHeader.Append(@"<table style='width:100%; border:none; font-family:Arial, sans-serif; font-size:12px; margin-top:15px;'>
                        <tr>
                            <td style='width:20%; padding:4px; vertical-align:top;'>Date</td>
                            <td style='width:3%; padding:4px; vertical-align:top;'>:</td>
                            <td style='padding:4px;'>" + HandoverDate + @"</td>
                        </tr>
                        <tr>
                            <td style='padding:4px; vertical-align:top;'>Name</td>
                            <td style='padding:4px; vertical-align:top;'>:</td>
                            <td style='padding:4px;'>" + GiverName + @"</td>
                        </tr>
                        <tr>
                            <td style='padding:4px; vertical-align:top;'>Department</td>
                            <td style='padding:4px; vertical-align:top;'>:</td>
                            <td style='padding:4px;'>" + Department + @"</td>
                        </tr>
                    </table>
                    <p style='font-family:Arial, sans-serif; font-size:12px; margin-top:15px;'>Has handed over to <b>" + RecipientName + @"</b> the following tool:</p>");

                    sbToolDetails.Append(@"<table style='width:100%; border:none; font-family:Arial, sans-serif; font-size:12px; margin-top:5px;'>
                        <tr>
                            <td style='width:20%; padding:4px; vertical-align:top;'>Tool Name</td>
                            <td style='width:3%; padding:4px; vertical-align:top;'>:</td>
                            <td style='padding:4px;'>" + ToolName + @"</td>
                        </tr>
                        <tr>
                            <td style='padding:4px; vertical-align:top;'>Inventory Code</td>
                            <td style='padding:4px; vertical-align:top;'>:</td>
                            <td style='padding:4px;'>" + InventoryCode + @"</td>
                        </tr>
                        <tr>
                            <td style='padding:4px; vertical-align:top;'>Specification</td>
                            <td style='padding:4px; vertical-align:top;'>:</td>
                            <td style='padding:4px;'>" + Specification + @"</td>
                        </tr>
                        <tr>
                            <td style='padding:4px; vertical-align:top;'>Quantity</td>
                            <td style='padding:4px; vertical-align:top;'>:</td>
                            <td style='padding:4px;'>" + Quantity + @"</td>
                        </tr>
                        <tr>
                            <td style='padding:4px; vertical-align:top;'>Planned Return Date</td>
                            <td style='padding:4px; vertical-align:top;'>:</td>
                            <td style='padding:4px;'>" + PlannedReturnDate + @"</td>
                        </tr>
                    </table>");

                    sbStatement.Append(@"<p style='font-family:Arial, sans-serif; font-size:12px; margin-top:15px;'>The recipient shall thereafter be responsible for the tool received and will return it by the agreed date.</p>");

                    sbRecord.Append(@"<table style='width:100%; border-collapse:collapse; margin-top:15px; font-size:12px;'>
                        <tr style='background-color:#B4C6E7; text-align:center;'>
                            <th style='border:1px solid black; padding:6px; width:50%;'>Borrow Date</th>
                            <th style='border:1px solid black; padding:6px; width:50%;'>Return Date</th>
                        </tr>
                        <tr>
                            <td style='border:1px solid black; padding:6px; text-align:center;'>" + BorrowDate + @"</td>
                            <td style='border:1px solid black; padding:6px; text-align:center;'>" + ActualReturnDate + @"</td>
                        </tr>
                        <tr>
                            <td style='border:1px solid black; padding:6px;'>Signature:<br/>" + BorrowSignatoryName + @"</td>
                            <td style='border:1px solid black; padding:6px;'>Signature:<br/>" + ReturnSignatoryName + @"</td>
                        </tr>
                        <tr>
                            <td style='border:1px solid black; padding:6px;'>Tool Condition:<br/>" + BorrowCondition + @"</td>
                            <td style='border:1px solid black; padding:6px;'>Tool Condition:<br/>" + ReturnCondition + @"</td>
                        </tr>
                    </table>");

                    body = objEmail.PrepareMailBodyWith("Toolhandover.html",
                        "{Documentno}", "TSQ-IAT-FM-060",
                        "{Revisi}", "01",
                        "{Halaman}", "1 of 1",
                        "{TanggalEfektif}", "27 Jan 2026",
                        "{Header}", sbHeader.ToString(),
                        "{ToolDetails}", sbToolDetails.ToString(),
                        "{Statement}", sbStatement.ToString(),
                        "{Record}", sbRecord.ToString());
                    str = body.ToString();
                    filename = Server.MapPath("//ToolHandover/ToolHandover-" + HandoverID + ".html");
                    System.IO.File.WriteAllText(@filename, str);
                    html = File.ReadAllText(HttpContext.Current.Server.MapPath("//ToolHandover/ToolHandover-" + HandoverID + ".html"));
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