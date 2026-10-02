using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web.UI;

namespace LIMS
{
    public partial class Workorder_IAT : System.Web.UI.Page
    {
        LIMS.DAL.IAT _iat = new LIMS.DAL.IAT();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindQueryStringIDs();
                BindDefaults();
                txtNoSurat.Text = GenerateSuratNumber();
            }
        }

        protected void BindQueryStringIDs()
        {
            if (Request.QueryString["q"] != null)
            {
                hdQuotationID.Value = Request.QueryString["q"];

                int inquiryId;
                if (int.TryParse(hdQuotationID.Value, out inquiryId))
                {
                    LoadIATRequestDetails(inquiryId);
                }
            }

            if (Session["RoleID"] != null)
            {
                hdRoleID.Value = Session["RoleID"].ToString();
            }
        }

        private void LoadIATRequestDetails(int inquiryId)
        {
            DataTable dt = _iat.GetIATRequestDetails(inquiryId);
            if (dt.Rows.Count == 0) return;

            DataRow row = dt.Rows[0];

            string departmentCode = row["DepartmentCode"] == DBNull.Value ? "" : row["DepartmentCode"].ToString();
            hdDepartmentCode.Value = departmentCode;
            hdCustomerMasterID.Value = row["CustomerMasterID"] == DBNull.Value ? "" : row["CustomerMasterID"].ToString();
            hdRequestID.Value = row["AdditionalDetailsID"] == DBNull.Value ? "" : row["AdditionalDetailsID"].ToString();

            txtNamaPerusahaan.Text = row["BuyerCustomerName"] == DBNull.Value ? "" : row["BuyerCustomerName"].ToString();
            txtAlamatPerusahaan.Text = row["BuyerAddressLine1"] == DBNull.Value ? "" : row["BuyerAddressLine1"].ToString();

            string contactPerson = row["PayerContactPerson"] == DBNull.Value ? "" : row["PayerContactPerson"].ToString();
            string contactPhone = row["PayerContactNo"] == DBNull.Value ? "" : row["PayerContactNo"].ToString();
            txtContactPerson.Text = string.IsNullOrWhiteSpace(contactPhone) ? contactPerson : (contactPerson + " (" + contactPhone + ")");

            txtPONumber.Text = row["PONo"] == DBNull.Value ? "" : row["PONo"].ToString();

            var common = LIMS.DAL.JsonFieldHelper.FromJson<LIMS.DAL.IATCommonFields>(row["IATFieldsJson"]);
            txtProduk.Text = common.ServiceRequired ?? "";
            txtAlamatInspeksi.Text = common.InspectionLocation ?? "";
            txtTanggalInspeksi.Text = common.RequestedInspectionDate.HasValue
                ? common.RequestedInspectionDate.Value.ToString("yyyy-MM-dd") : "";

            if (string.Equals(departmentCode, "IAT_TEXTILE", StringComparison.OrdinalIgnoreCase))
            {
                var dept = LIMS.DAL.JsonFieldHelper.FromJson<LIMS.DAL.TextileDeptFields>(row["IATTXTFieldsJson"]);
                txtQuantity.Text = dept.ShipmentQty ?? "";
            }
            else if (string.Equals(departmentCode, "IAT_LIGHTING", StringComparison.OrdinalIgnoreCase))
            {
                var dept = LIMS.DAL.JsonFieldHelper.FromJson<LIMS.DAL.LightingDeptFields>(row["IATTXTFieldsJson"]);
                txtQuantity.Text = dept.NumberOfLampPoints.HasValue ? dept.NumberOfLampPoints.Value.ToString() : "";
            }
        }

        protected void BindDefaults()
        {
            txtTanggal.Text = DateTime.Now.ToString("yyyy-MM-dd");
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int flag = 0;
            if (txtTanggal.Text == "") { flag = 1; txtTanggal.BackColor = Color.LightPink; } else { txtTanggal.BackColor = Color.Empty; }
            if (txtPerihal.Text == "") { flag = 1; txtPerihal.BackColor = Color.LightPink; } else { txtPerihal.BackColor = Color.Empty; }
            if (txtNamaPerusahaan.Text == "") { flag = 1; txtNamaPerusahaan.BackColor = Color.LightPink; } else { txtNamaPerusahaan.BackColor = Color.Empty; }
            if (txtAlamatPerusahaan.Text == "") { flag = 1; txtAlamatPerusahaan.BackColor = Color.LightPink; } else { txtAlamatPerusahaan.BackColor = Color.Empty; }
            if (txtProduk.Text == "") { flag = 1; txtProduk.BackColor = Color.LightPink; } else { txtProduk.BackColor = Color.Empty; }
            if (txtTanggalInspeksi.Text == "") { flag = 1; txtTanggalInspeksi.BackColor = Color.LightPink; } else { txtTanggalInspeksi.BackColor = Color.Empty; }
            if (txtContactPerson.Text == "") { flag = 1; txtContactPerson.BackColor = Color.LightPink; } else { txtContactPerson.BackColor = Color.Empty; }
            if (txtAlamatInspeksi.Text == "") { flag = 1; txtAlamatInspeksi.BackColor = Color.LightPink; } else { txtAlamatInspeksi.BackColor = Color.Empty; }
            if (txtNamaInspektur.Text == "") { flag = 1; txtNamaInspektur.BackColor = Color.LightPink; } else { txtNamaInspektur.BackColor = Color.Empty; }

            if (flag != 0)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "notify", "alert('Fill highlighted fields.')", true);
                return;
            }

            txtNoSurat.Text = GenerateSuratNumber();

            int inquiryId = 0;
            int.TryParse(hdQuotationID.Value, out inquiryId);
            int customerMasterId = 0;
            int.TryParse(hdCustomerMasterID.Value, out customerMasterId);

            var inspectorNames = txtNamaInspektur.Text
                .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                .Select(n => n.Trim())
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .ToList();
            string remarks = string.Join("\n", inspectorNames);

            int newWorkOrderId = _iat.InsertIATWorkOrder(
                txtNoSurat.Text,
                customerMasterId == 0 ? (int?)null : customerMasterId,
                DateTime.Now,
                inquiryId,
                remarks);

            Response.Redirect("generateWorkorder_IAT.aspx?q=" + inquiryId + "&w=" + newWorkOrderId);
        }

        private string GenerateSuratNumber()
        {
            int year = DateTime.Now.Year;
            string romanMonth = ToRoman(DateTime.Now.Month);
            int seq = _iat.GetIATWorkOrderSequenceCount(year) + 1;
            return seq.ToString("000") + "/SPK/LI-Qualis/" + romanMonth + "/" + year;
        }

        private static string ToRoman(int month)
        {
            string[] romans = { "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X", "XI", "XII" };
            return romans[month - 1];
        }
    }
}