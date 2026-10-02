using DocumentFormat.OpenXml.VariantTypes;
using LIMS.DAL;
using OpenXmlPowerTools;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Security;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class GenerateGRNReceipt : System.Web.UI.Page
    {
        DAL.CM _cm = new DAL.CM();
        mailer objEmail = new mailer();
        string PurchaseInvoiceID = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["ID"] != null)
            {

                PurchaseInvoiceID = Request.QueryString["ID"].ToString();
                //string encodedEventID = Convert.ToBase64String(Encoding.UTF8.GetBytes(InwardID));
                //InwardID = _cm.Decode(encodedEventID);
                PurchaseInvoiceID = _cm.Decode(PurchaseInvoiceID);
                Session["PurchaseInvoiceID"] = PurchaseInvoiceID;

                string InwardDate = "";
                string ReceiptNo = "";
                string GRNNumber = "";
                string PurchaseOrderID = "";
                string vendorID = "";
                string VendorName = "";
                string AddressLine1 = "";
                string AddressLine2 = "";
                string PONumber = "";
                string PODate = "";
                string InvoiceNumber = "";
                decimal TotalAmount = 0;
                string Remarks = "";
                string RequestBy = "";
                string Receptionist = "";
                int ReceptionistID = 0;
                string PRList = "";
                StringBuilder sbReception = new StringBuilder();
                StringBuilder sbRequestBy = new StringBuilder();
                // Get the quotation details
                DataTable dtQD = _cm.GetPOGRNDetails(Convert.ToInt32(PurchaseInvoiceID));
                if (dtQD.Rows.Count > 0)
                {                    
                    InvoiceNumber = dtQD.Rows[0]["InvoiceNumber"].ToString();
                    TotalAmount = Convert.ToDecimal(dtQD.Rows[0]["TotalAmount"]);
                    Remarks = dtQD.Rows[0]["Remarks"].ToString();
                    Receptionist = dtQD.Rows[0]["Receptionist"].ToString();
                    if (dtQD.Rows[0]["ReceptionistID"].ToString() != "")
                    {
                        ReceptionistID = Convert.ToInt32(dtQD.Rows[0]["ReceptionistID"].ToString());
                    }
                    InwardDate = Convert.ToDateTime(dtQD.Rows[0]["ReceivedDate"]).ToString("dd-MM-yyyy");
                    GRNNumber = dtQD.Rows[0]["GRNNumber"].ToString();
                    ReceiptNo = GRNNumber.StartsWith("GRN/")
                             ? "TT/" + GRNNumber.Substring(4)
                             : GRNNumber;
                    PurchaseOrderID = dtQD.Rows[0]["PurchaseOrderID"].ToString();
                    PONumber = dtQD.Rows[0]["PONumber"].ToString();
                    PODate = Convert.ToDateTime(dtQD.Rows[0]["PODate"]).ToString("dd-MM-yyyy");
                    vendorID = dtQD.Rows[0]["VendorID"].ToString();

                    DataTable dt = _cm.GetVendorDetails(vendorID);
                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            VendorName = dr["VendorName"].ToString();
                            AddressLine1 = dr["AddressLine1"].ToString();
                            AddressLine2 = dr["AddressLine2"].ToString();
                        }
                    }
                    
                  
                    string tableHtml = @"
                    <table width='100%'>
                        <tr>
                            <td style='border-top:1px solid !important;border-bottom:1px solid !important;width: 30%; text-align: center;'>Tanggal</td>
                            <td style='border-top:1px solid !important;border-bottom:1px solid !important;width: 10%; text-align: center;'>No. LPB</td>
                            <td style='border-top:1px solid !important;border-bottom:1px solid !important;width: 10%; text-align: center;'>Keterangan</td>
                            <td style='border-top:1px solid !important;border-bottom:1px solid !important;width: 15%; text-align: center;'>Qty</td>
                        </tr>";

                    // Loop through the DataTable rows and dynamically create table rows
                    foreach (DataRow row in dtQD.Rows)
                    {
                        // Add each row to the table
                        tableHtml += $@"<tr><td style='width:20%'>" + Convert.ToDateTime(row["ReceivedDate"]).ToString("dd/MM/yyyy") + "</td>" +
                              @"<td style='text-align:center;width:40%'>" + row["GRNNumber"].ToString() + "</td>" +
                              @"<td style='text-align:center;width:20%'>" + row["ItemName"].ToString() + "</td>" +
                              @"<td style='text-align:center;width:20%'>" + Convert.ToInt32(row["ReceivedQty"]).ToString() + "</td></tr>";
                    }
                    tableHtml += $@"<tr><td colspan='4'><hr/></td></tr>";
                    if (dtQD.Rows.Count < 10)
                    {
                        for (int i = dtQD.Rows.Count; i < 10; i++)
                        {
                            tableHtml += $@"<tr><td colspan='4'>&nbsp;</td></tr>";
                        }
                    }
                    // Close the table tag
                    tableHtml += "</table>";

                        sbReception.Append("<div style='width:auto;text-align:center;font-family:Times New Roman;'>");
                        // sbReception.Append("<div> <img src='assets/img/Signature/" + dtReception.Rows[0]["ID"].ToString() + ".png' width='auto' height='40'></div>");
                        sbReception.Append("<div style='font-family:SignatureFont,cursive;font-size:20px;line-height:40px;height:40px;font-weight:bold'>");
                        sbReception.Append(Receptionist);
                        sbReception.Append("</div>");
                        sbReception.Append("<div style='position:relative;display:inline-block;'><img src='assets/img/Signature/ValidSign.png' width='auto' height='100'>");
                        sbReception.Append("<div style='top:85px; font-size:10px; font-weight:bold;'> Date/Time: " + InwardDate + "</div>");
                        sbReception.Append("</div><br/>Receptionist</div>");

                    sbRequestBy.Append("<div style='width:auto;text-align:center;font-family:Times New Roman;'>");
                    // sbRequestBy.Append("<div> <img src='assets/img/Signature/" + dtReception.Rows[0]["ID"].ToString() + ".png' width='auto' height='40'></div>");
                    sbRequestBy.Append("<div style='font-family:SignatureFont,cursive;font-size:20px;line-height:40px;height:40px;font-weight:bold'>");
                    sbRequestBy.Append(RequestBy);
                    sbRequestBy.Append("</div>");
                    sbRequestBy.Append("<div style='position:relative;display:inline-block;'><img src='assets/img/Signature/ValidSign.png' width='auto' height='100'><br/>Requested By");
                    sbRequestBy.Append("</div></div>");


                    // Prepare the email body with the dynamic table
                    string body = objEmail.PrepareMailBodyWith("GRNReceipt.html",
                        "{InwardDate}", InwardDate,
                        "{InvoiceNumber}", InvoiceNumber,
                        "{ReceiptNo}", ReceiptNo,
                        "{TotalAmount}", _cm.FormatCurrency(TotalAmount, "IDR"),
                        "{Remarks}",Remarks,
                        "{GRNNumber}", GRNNumber,
                        "{VendorName}", VendorName,
                        "{AddressLine1}", AddressLine1,
                        "{AddressLine2}", AddressLine2,
                        "{PONumber}", PONumber,
                        "{PODate}", PODate,
                        "{PRList}", PRList,
                        "{SignatureReception}", sbReception.ToString(),
                        "{SignaturePRRequestedBy}", sbRequestBy.ToString(),
                        "{GRNReceipt}", tableHtml
                    );

                    string folderPath = Server.MapPath("/GRNReceipt");
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    // Write the file to the server
                    string filename = Server.MapPath("/GRNReceipt/" + PurchaseOrderID + ".htm");
                    System.IO.File.WriteAllText(filename, body);

                    // Read the generated HTML file and display it on the page
                    string html = File.ReadAllText(filename);
                    divRequest.InnerHtml = html;
                }
            }
        }
    }
}
