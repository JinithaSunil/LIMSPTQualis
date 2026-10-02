using LIMS.DAL;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class InspectionChecklist : System.Web.UI.Page
    {
        private const string DocumentNo = "TSQ-LI-FM-073";
        private const string RevisionNo = "02";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtChecklistDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                ResetItems();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            if (Session["EmployeeID"] == null)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Employee ID not found in session. Please log in again.";
                return;
            }
            int employeeId = Convert.ToInt32(Session["EmployeeID"]);

            if (Session["OrganizationID"] == null)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Organization ID not found in session. Please log in again.";
                return;
            }
            int organizationId = Convert.ToInt32(Session["OrganizationID"]);

            DataTable rows = FilledItems("ItemName");
            if (rows.Rows.Count == 0)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Please fill at least one row.";
                return;
            }

            IAT objCM = new IAT();

            try
            {
                objCM.InsertInspectionChecklist(
                    ddlDeptCode.SelectedValue,
                    txtClientName.Text.Trim(),
                    txtBookingFormNo.Text.Trim(),
                    txtSPKNo.Text.Trim(),
                    DateTime.Parse(txtChecklistDate.Text.Trim()),
                    txtVerifierName.Text.Trim(),
                    DocumentNo,
                    RevisionNo,
                    rows,
                    organizationId,
                    employeeId);

                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Saved successfully.";
                ClearForm();
            }
            catch (Exception ex)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Error saving: " + ex.Message;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtClientName.Text = "";
            txtBookingFormNo.Text = "";
            txtSPKNo.Text = "";
            txtVerifierName.Text = "";
            ddlDeptCode.SelectedIndex = 0;
            txtChecklistDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            ResetItems();
        }

        private void ResetItems()
        {
            Items = NewItems(0);
            AddDefaults("Dokumen", new string[]
            {
                "Inspection plan", "Berita acara pelaksanaan inspeksi", "Form safety induction", "Form pengukuran Luminance",
                "Form pengukuran Lux", "Daftar Hadir", "Laporan Inspeksi Penerangan Jalan Umum", "Kuesioner", "Surat perintah kerja",
                "Log Book Alat", "Permohonan Inspeksi", "Formulir Verifikasi Administrasi & Teknis", "Peminjaman alat",
                "Verifikasi alat", "Serah terima alat", "Checklist Kelengkapan Dokumen Inspeksi",
                "Pernyataan kerahasiaan dan ketidakberpihakan", "Sertifikat Kalibrasi Alat", "Product specification dari klien"
            });
            AddDefaults("Peralatan", new string[] { "Roll Meter 100 m", "Iluminance Meter", "Lux Meter" });
            AddDefaults("Alat Pelindung Diri", new string[] { "Helm", "Masker", "Sarung Tangan", "Rompi" });
            BindItems();
        }

        private void AddDefaults(string section, string[] names)
        {
            foreach (string name in names)
            {
                DataRow r = Items.NewRow();
                r["Section"] = section;
                r["ItemName"] = name;
                r["Availability"] = "Ya";
                r["Remarks"] = "";
                Items.Rows.Add(r);
            }
        }

        private DataTable Items
        {
            get { return (DataTable)ViewState["Items"]; }
            set { ViewState["Items"] = value; }
        }

        private DataTable NewItems(int rows)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Section");
            dt.Columns.Add("ItemName");
            dt.Columns.Add("Availability");
            dt.Columns.Add("Remarks");
            for (int i = 0; i < rows; i++)
            {
                DataRow r = dt.NewRow();
                r["Section"] = "Dokumen";
                r["Availability"] = "Ya";
                dt.Rows.Add(r);
            }
            return dt;
        }

        private DataTable CollectItems()
        {
            DataTable dt = NewItems(0);
            foreach (RepeaterItem ri in rptItems.Items)
            {
                DataRow r = dt.NewRow();
                r["Section"] = ((DropDownList)ri.FindControl("ddlSection")).SelectedValue;
                r["ItemName"] = ((TextBox)ri.FindControl("txtItemName")).Text.Trim();
                r["Availability"] = ((DropDownList)ri.FindControl("ddlAvailability")).SelectedValue;
                r["Remarks"] = ((TextBox)ri.FindControl("txtRemarks")).Text.Trim();
                dt.Rows.Add(r);
            }
            return dt;
        }

        private void BindItems()
        {
            rptItems.DataSource = Items;
            rptItems.DataBind();
        }

        private DataTable FilledItems(string requiredColumn)
        {
            DataTable dt = CollectItems();
            for (int i = dt.Rows.Count - 1; i >= 0; i--)
            {
                if (string.IsNullOrWhiteSpace(Convert.ToString(dt.Rows[i][requiredColumn]))) dt.Rows.RemoveAt(i);
            }
            return dt;
        }

        protected void btnAddRow_Click(object sender, EventArgs e)
        {
            Items = CollectItems();
            Items.Rows.Add(NewItems(1).Rows[0].ItemArray);
            BindItems();
        }

        protected void rptItems_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Remove") return;
            Items = CollectItems();
            int index = Convert.ToInt32(e.CommandArgument);
            if (Items.Rows.Count > 1) Items.Rows.RemoveAt(index);
            BindItems();
        }
    }
}