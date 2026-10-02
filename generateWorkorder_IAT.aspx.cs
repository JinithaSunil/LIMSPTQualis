using LIMS.DAL;
using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;

namespace LIMS
{
    public partial class generateWorkorder_IAT : System.Web.UI.Page
    {
        LIMS.DAL.IAT _iat = new LIMS.DAL.IAT();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Usertype"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            int inquiryId = 0;
            int.TryParse(Request.QueryString["ID"], out inquiryId);
            if (inquiryId == 0) return;

            DataTable dt = _iat.GetIATRequestDetails(inquiryId);
            if (dt.Rows.Count == 0) return;

            DataRow row = dt.Rows[0];
            string departmentCode = Val(row, "DepartmentCode");
            bool isTextile = string.Equals(departmentCode, "IAT_TEXTILE", StringComparison.OrdinalIgnoreCase);

            var common = LIMS.DAL.JsonFieldHelper.FromJson<LIMS.DAL.IATCommonFields>(row["IATFieldsJson"]) ?? new LIMS.DAL.IATCommonFields();

            string produk = common.ServiceRequired ?? "";
            string quantity = "";
            string alamatInspeksi = common.InspectionLocation ?? "";
            string titleLeft;
            string titleRight;

            if (isTextile)
            {
                var dept = LIMS.DAL.JsonFieldHelper.FromJson<LIMS.DAL.TextileDeptFields>(row["IATTXTFieldsJson"]) ?? new LIMS.DAL.TextileDeptFields();
                if (!string.IsNullOrWhiteSpace(dept.ProductDescription)) produk = dept.ProductDescription;
                quantity = dept.ShipmentQty ?? "";
                if (string.IsNullOrWhiteSpace(alamatInspeksi)) alamatInspeksi = dept.FactoryAddress ?? "";
                titleLeft = "Inspection Manager";
                titleRight = "Operations Supervisor";
            }
            else
            {
                var dept = LIMS.DAL.JsonFieldHelper.FromJson<LIMS.DAL.LightingDeptFields>(row["IATTXTFieldsJson"]) ?? new LIMS.DAL.LightingDeptFields();
                quantity = dept.NumberOfLampPoints.HasValue ? dept.NumberOfLampPoints.Value + " Points" : "";
                if (string.IsNullOrWhiteSpace(alamatInspeksi)) alamatInspeksi = dept.RoadLocation ?? "";
                titleLeft = "PJU Inspection Coordinator";
                titleRight = "IAT Manager";
            }

            string contactPerson = Val(row, "PayerContactPerson");
            string contactPhone = Val(row, "PayerContactNo");
            if (!string.IsNullOrWhiteSpace(contactPhone)) contactPerson = contactPerson + " (" + contactPhone + ")";

            DateTime letterDate = common.RequestDate ?? DateTime.Now;
            string tanggalInspeksi = common.RequestedInspectionDate.HasValue
                ? common.RequestedInspectionDate.Value.ToString("dd MMMM yyyy") : "";

            string letterNo = inquiryId.ToString("000") + "/SPK/LI-Qualis/" + ToRoman(letterDate.Month) + "/" + letterDate.Year;

            var sbInspectors = new StringBuilder();
            sbInspectors.Append("<tr><td style='width:180px;'>Name</td><td>: &nbsp;</td></tr>");

            string documentNo = "", issueDate = "", issueNo = "", revision = "";
            DataTable dtDocument = _iat.GetDocumentDetails("SPK_IAT");
            if (dtDocument.Rows.Count > 0)
            {
                documentNo = dtDocument.Rows[0]["DocumentNo"].ToString();
                issueDate = Convert.ToDateTime(dtDocument.Rows[0]["CreatedDate"]).ToString("dd MMM yyyy");
                issueNo = dtDocument.Rows[0]["IssueNo"].ToString();
                revision = dtDocument.Rows[0]["Revision"].ToString();
            }

            mailer objEmail = new mailer();
            string body = objEmail.PrepareMailBodyWith("WorkOrder_IAT.html",
                "{DocumentNo}", documentNo,
                "{IssueDate}", issueDate,
                "{IssueNo}", issueNo,
                "{Revision}", revision,
                "{Page}", "1 of 1",
                "{WONumber}", letterNo,
                "{Tanggal}", letterDate.ToString("dd MMMM yyyy"),
                "{Lampiran}", "-",
                "{Perihal}", "Work Order for Inspection",
                "{NamaPerusahaan}", Val(row, "BuyerCustomerName"),
                "{AlamatPerusahaan}", Val(row, "BuyerAddressLine1"),
                "{Produk}", produk,
                "{PONumber}", string.IsNullOrWhiteSpace(Val(row, "PONo")) ? "-" : Val(row, "PONo"),
                "{Quantity}", string.IsNullOrWhiteSpace(quantity) ? "-" : quantity,
                "{TanggalInspeksi}", tanggalInspeksi,
                "{ContactPerson}", contactPerson,
                "{AlamatInspeksi}", alamatInspeksi,
                "{InspectorRows}", sbInspectors.ToString(),
                "{ApprovedDate}", letterDate.ToString("dd MMMM yyyy"),
                "{ApproverName}", "",
                "{ApproverTitle}", titleLeft,
                "{SignerName}", "",
                "{SignerTitle}", titleRight,
                "{QualisContact}", common.Attn ?? "");

            string folder = Server.MapPath("~/WorkOrder/");
            if (!System.IO.Directory.Exists(folder)) System.IO.Directory.CreateDirectory(folder);
            System.IO.File.WriteAllText(folder + "WO-IAT-" + inquiryId + ".htm", body);

            divAllocation.InnerHtml = body;

        }

        private static string Val(DataRow row, string column)
        {
            return row[column] == DBNull.Value ? "" : row[column].ToString();
        }

        private static string ToRoman(int month)
        {
            string[] romans = { "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X", "XI", "XII" };
            return romans[month - 1];
        }
    }
}