
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web.Script.Serialization;

namespace LIMS
{
    public partial class PaymentAgainstPR : System.Web.UI.Page
    {
        private readonly string cs =
            ConfigurationManager.ConnectionStrings["constr"].ConnectionString;

        private sealed class PRLine
        {
            public int PRDetailID { get; set; }
            public string ItemName { get; set; }
            public decimal OriginalAmount { get; set; }
            public decimal PreviouslySettled { get; set; }

            public decimal Outstanding =>
                OriginalAmount - PreviouslySettled;
        }

        private sealed class Allocation
        {
            public int PRDetailID { get; set; }
            public decimal Amount { get; set; }
        }

        private sealed class PaymentData
        {
            public int PRID { get; set; }
            public decimal GrossAmount { get; set; }
            public decimal WithholdingAmount { get; set; }
            public decimal OtherDeductionAmount { get; set; }
            public decimal BankCharges { get; set; }
            public decimal NetPaymentAmount { get; set; }
            public decimal ActualBankPaymentAmount { get; set; }
            public int BankAccountID { get; set; }
            public DateTime PaymentDate { get; set; }
            public string BankReference { get; set; }
            public string Remarks { get; set; }
            public string AllocationMethod { get; set; }
            public List<Allocation> Allocations { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtPaymentDate.Text =
                    DateTime.Today.ToString("yyyy-MM-dd");

                BindOpenPaymentRequisitions();
                BindBankAccounts();

                if (!string.IsNullOrEmpty(ddlPR.SelectedValue))
                {
                    LoadPRDetails(
                        Convert.ToInt32(ddlPR.SelectedValue));
                }
            }
        }
       
       
        // --------------------------------------------------
        // 1. LOAD OPEN / PARTIALLY PAID PR
        // --------------------------------------------------

        private void BindOpenPaymentRequisitions()
        {
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(
                "sp_GetOpenPaymentRequisitions", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@ApprovedStatus", SqlDbType.Int).Value = 1018;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvPaymentRequisitions.DataSource = dt;
                    gvPaymentRequisitions.DataBind();
                }
            }
        }

        // --------------------------------------------------
        // 2. LOAD BANK ACCOUNTS
        // --------------------------------------------------

        private void BindBankAccounts()
        {
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(
                "sp_GetBankAccountsForPayment", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlBankAccount.DataSource = dt;
                    ddlBankAccount.DataTextField = "AccountName";
                    ddlBankAccount.DataValueField = "AccountID";
                    ddlBankAccount.DataBind();

                    ddlBankAccount.Items.Insert(
                        0, new System.Web.UI.WebControls.ListItem(
                            "Select Bank Account", ""));
                }
            }
        }

        // --------------------------------------------------
        // 3. PR SELECTION
        // --------------------------------------------------

        protected void ddlPR_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlPR.SelectedValue))
                return;

            LoadPRDetails(
                Convert.ToInt32(ddlPR.SelectedValue));
        }

        // --------------------------------------------------
        // 4. LOAD PR HEADER AND LINE ITEMS
        // --------------------------------------------------

        private void LoadPRDetails(int prID)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                // Adjust header column names to your schema.
                string headerSql = @"
                   SELECT PR.PaymentRequisitionID,
                        PR.RequisitionNumber,
                        PR.RequisitionDate,
                        E.EmployeeName AS Payee,
                        ISNULL(SUM(PRD.totalprice), 0) AS PRAmount
                    FROM PaymentRequisitionMaster PR
                    INNER JOIN PaymentRequisitionDetails PRD
                        ON PRD.PaymentRequisitionID = PR.PaymentRequisitionID
                    LEFT JOIN Employees E
                        ON E.ID = PR.RequisitionBy
                        WHERE PR.PaymentRequisitionID = @PRID
                    GROUP BY
                        PR.PaymentRequisitionID, PR.RequisitionNumber,
                        PR.RequisitionDate, E.EmployeeName";

                using (SqlCommand cmd = new SqlCommand(
                    headerSql, con))
                {
                    cmd.Parameters.AddWithValue("@PRID", prID);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            txtPayee.Text =
                                Convert.ToString(dr["Payee"]);

                            txtPRDate.Text =
                                Convert.ToDateTime(dr["RequisitionDate"])
                                .ToString("dd-MMM-yyyy");

                            ViewState["PRAmount"] =
                                Convert.ToDecimal(dr["PRAmount"]);
                        }
                    }
                }

                BindPRLineItems(con, prID);
            }
        }

        private void BindPRLineItems(
            SqlConnection con, int prID)
        {
            string sql = @"
                
                SELECT
                    D.PaymentRequisitionDetailsID AS PRDetailID,
                    D.ItemDescription AS ItemName,
                    D.totalprice AS OriginalAmount,

                    ISNULL(SUM(
                        CASE
                            WHEN S.Status = 'Posted'
                            THEN SD.GrossSettledAmount
                            ELSE 0
                        END
                    ), 0) AS PreviouslySettled

                FROM PaymentRequisitionDetails D

                LEFT JOIN PaymentRequisitionSettlementDetails SD
                    ON SD.PRDetailID = D.PaymentRequisitionID

                LEFT JOIN PaymentRequisitionSettlement S
                    ON S.SettlementID = SD.SettlementID

                WHERE D.PaymentRequisitionID = @PRID

                GROUP BY
                    D.PaymentRequisitiondetailsID, D.ItemDescription, D.totalprice";

            DataTable dt = new DataTable();

            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@PRID", prID);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            ViewState["PRLines"] = dt;

            decimal original = 0;
            decimal previous = 0;

            foreach (DataRow row in dt.Rows)
            {
                original += Convert.ToDecimal(row["OriginalAmount"]);
                previous += Convert.ToDecimal(row["PreviouslySettled"]);
            }

            // Update server-side values for the next postback.
            ViewState["PRAmount"] = original;
            ViewState["PreviousSettlement"] = previous;

            // The current ASPX uses static table rows.
            // Replace those rows with a Repeater/GridView bound to dt
            // for production.
        }

        // --------------------------------------------------
        // 5. READ AND VALIDATE PAYMENT DATA
        // --------------------------------------------------

        private PaymentData GetPaymentData()
        {
            if (string.IsNullOrEmpty(ddlPR.SelectedValue))
                throw new Exception("Select a Payment Requisition.");

            if (string.IsNullOrEmpty(ddlBankAccount.SelectedValue))
                throw new Exception("Select a bank account.");

            if (string.IsNullOrWhiteSpace(txtPaymentDate.Text))
                throw new Exception("Enter payment date.");

            int prID = Convert.ToInt32(ddlPR.SelectedValue);

            decimal gross = ReadDecimal(
                Request.Form["txtGrossSettlement"]);

            decimal withholding = ReadDecimal(
                Request.Form["txtWithholding"]);

            decimal other = ReadDecimal(
                Request.Form["txtOtherDeduction"]);

            decimal charges = ReadDecimal(
                Request.Form["txtBankCharges"]);

            bool taxEnabled =
                Request.Form["chkWithholding"] == "on";

            if (!taxEnabled)
                withholding = 0;

            decimal net = gross - withholding - other;

            decimal actualBankPayment = net + charges;

            if (gross <= 0)
                throw new Exception("Gross settlement must be greater than zero.");

            if (withholding < 0 || other < 0 || charges < 0)
                throw new Exception("Negative amounts are not allowed.");

            if (withholding + other > gross)
                throw new Exception(
                    "Deductions cannot exceed gross settlement.");

            var serializer = new JavaScriptSerializer();

            string allocationJson = hdnAllocationData.Value;

            var allocations = serializer.Deserialize<List<Allocation>>(
                allocationJson ?? "[]");

            if (allocations == null || allocations.Count == 0)
                throw new Exception("No PR line allocations found.");

            decimal allocationTotal =
                allocations.Sum(x => x.Amount);

            if (Math.Abs(allocationTotal - gross) > 0.005m)
                throw new Exception(
                    "PR allocation total does not match gross settlement.");

            return new PaymentData
            {
                PRID = prID,
                GrossAmount = gross,
                WithholdingAmount = withholding,
                OtherDeductionAmount = other,
                BankCharges = charges,
                NetPaymentAmount = net,
                ActualBankPaymentAmount = actualBankPayment,
                BankAccountID = Convert.ToInt32(
                    ddlBankAccount.SelectedValue),
                PaymentDate = DateTime.ParseExact(
                    txtPaymentDate.Text,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture),
                BankReference = txtBankReference.Text.Trim(),
                Remarks = txtRemarks.Text.Trim(),
                AllocationMethod = ddlAllocationMethod.SelectedValue,
                Allocations = allocations
            };
        }

        private decimal ReadDecimal(string value)
        {
            decimal result;

            if (!decimal.TryParse(
                value,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out result))
            {
                throw new Exception("Invalid payment amount.");
            }

            return result;
        }

        // --------------------------------------------------
        // 6. SERVER-SIDE VALIDATION AGAINST CURRENT PR BALANCE
        // --------------------------------------------------

        private void ValidateAgainstDatabase(
            SqlConnection con,
            SqlTransaction tran,
            PaymentData payment)
        {
            string sql = @"
                SELECT
                    D.ID,
                    D.Amount,
                    ISNULL(SUM(
                        CASE WHEN S.Status = 'Posted'
                        THEN SD.GrossSettledAmount
                        ELSE 0 END
                    ), 0) AS PreviouslySettled

                FROM PurchaseRequisitionDetails D

                LEFT JOIN PaymentRequisitionSettlementDetails SD
                    ON SD.PRDetailID = D.ID

                LEFT JOIN PaymentRequisitionSettlement S
                    ON S.SettlementID = SD.SettlementID

                WHERE D.PRID = @PRID

                GROUP BY D.ID, D.Amount";

            DataTable dt = new DataTable();

            using (SqlCommand cmd = new SqlCommand(sql, con, tran))
            {
                cmd.Parameters.AddWithValue("@PRID", payment.PRID);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.SelectCommand.Transaction = tran;
                    da.Fill(dt);
                }
            }

            var outstanding = dt.AsEnumerable().ToDictionary(
                r => Convert.ToInt32(r["ID"]),
                r => Convert.ToDecimal(r["Amount"]) -
                     Convert.ToDecimal(r["PreviouslySettled"]));

            foreach (Allocation allocation in payment.Allocations)
            {
                if (!outstanding.ContainsKey(allocation.PRDetailID))
                    throw new Exception("Invalid PR line item.");

                if (allocation.Amount < 0 ||
                    allocation.Amount >
                    outstanding[allocation.PRDetailID] + 0.005m)
                {
                    throw new Exception(
                        "Payment allocation exceeds line item balance.");
                }
            }

            decimal totalOutstanding = outstanding.Values.Sum();

            if (payment.GrossAmount > totalOutstanding + 0.005m)
                throw new Exception(
                    "Payment exceeds the current PR outstanding balance.");
        }

        // --------------------------------------------------
        // 7. SAVE PAYMENT SETTLEMENT
        // --------------------------------------------------

        private int SaveSettlement(
            SqlConnection con,
            SqlTransaction tran,
            PaymentData payment,
            string status)
        {
            string sql = @"
                INSERT INTO PaymentRequisitionSettlement
                (
                    PRID,
                    PaymentDate,
                    GrossSettlementAmount,
                    WithholdingAmount,
                    OtherDeductionAmount,
                    NetPaymentAmount,
                    BankCharges,
                    ActualBankPaymentAmount,
                    BankAccountID,
                    BankReference,
                    Remarks,
                    Status,
                    CreatedBy,
                    CreatedOn
                )
                VALUES
                (
                    @PRID,
                    @PaymentDate,
                    @Gross,
                    @Withholding,
                    @Other,
                    @Net,
                    @Charges,
                    @ActualBank,
                    @BankAccountID,
                    @BankReference,
                    @Remarks,
                    @Status,
                    @CreatedBy,
                    GETDATE()
                );

                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            int settlementID;

            using (SqlCommand cmd = new SqlCommand(sql, con, tran))
            {
                cmd.Parameters.AddWithValue("@PRID", payment.PRID);
                cmd.Parameters.AddWithValue("@PaymentDate", payment.PaymentDate);
                cmd.Parameters.AddWithValue("@Gross", payment.GrossAmount);
                cmd.Parameters.AddWithValue("@Withholding", payment.WithholdingAmount);
                cmd.Parameters.AddWithValue("@Other", payment.OtherDeductionAmount);
                cmd.Parameters.AddWithValue("@Net", payment.NetPaymentAmount);
                cmd.Parameters.AddWithValue("@Charges", payment.BankCharges);
                cmd.Parameters.AddWithValue("@ActualBank", payment.ActualBankPaymentAmount);
                cmd.Parameters.AddWithValue("@BankAccountID", payment.BankAccountID);
                cmd.Parameters.AddWithValue("@BankReference", payment.BankReference);
                cmd.Parameters.AddWithValue("@Remarks", payment.Remarks);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@CreatedBy", GetCurrentUserID());

                settlementID = Convert.ToInt32(cmd.ExecuteScalar());
            }

            foreach (Allocation allocation in payment.Allocations)
            {
                if (allocation.Amount <= 0)
                    continue;

                string detailSql = @"
                    INSERT INTO PaymentRequisitionSettlementDetails
                    (
                        SettlementID,
                        PRDetailID,
                        GrossSettledAmount
                    )
                    VALUES
                    (
                        @SettlementID,
                        @PRDetailID,
                        @Amount
                    )";

                using (SqlCommand cmd = new SqlCommand(
                    detailSql, con, tran))
                {
                    cmd.Parameters.AddWithValue("@SettlementID", settlementID);
                    cmd.Parameters.AddWithValue("@PRDetailID", allocation.PRDetailID);
                    cmd.Parameters.AddWithValue("@Amount", allocation.Amount);

                    cmd.ExecuteNonQuery();
                }
            }

            return settlementID;
        }

        // --------------------------------------------------
        // 8. SAVE DRAFT
        // --------------------------------------------------

        protected void btnSaveDraft_Click(
            object sender, EventArgs e)
        {
            try
            {
                PaymentData payment = GetPaymentData();

                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    using (SqlTransaction tran =
                        con.BeginTransaction(
                            System.Data.IsolationLevel.Serializable))
                    {
                        try
                        {
                            ValidateAgainstDatabase(
                                con, tran, payment);

                            int settlementID = SaveSettlement(
                                con, tran, payment, "Draft");

                            tran.Commit();

                            lblMessage.CssClass = "text-success";
                            lblMessage.Text =
                                "Payment draft saved successfully. Settlement ID: "
                                + settlementID;
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        // --------------------------------------------------
        // 9. POST PAYMENT AND GENERATE VOUCHER
        // --------------------------------------------------

        protected void btnPostVoucher_Click(
            object sender, EventArgs e)
        {
            try
            {
                PaymentData payment = GetPaymentData();

                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    using (SqlTransaction tran =
                        con.BeginTransaction(
                            System.Data.IsolationLevel.Serializable))
                    {
                        try
                        {
                            ValidateAgainstDatabase(
                                con, tran, payment);

                            int settlementID = SaveSettlement(
                                con, tran, payment, "Draft");

                            // This stored procedure must invoke your
                            // existing Voucher Engine and GL posting logic.
                            int voucherID = PostVoucher(
                                con, tran, settlementID, payment);

                            tran.Commit();

                            lblMessage.CssClass = "text-success";
                            lblMessage.Text =
                                "Payment posted successfully. Voucher ID: "
                                + voucherID;

                            LoadPRDetails(payment.PRID);
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        // --------------------------------------------------
        // 10. EXISTING VOUCHER ENGINE INTEGRATION
        // --------------------------------------------------

        private int PostVoucher(
            SqlConnection con,
            SqlTransaction tran,
            int settlementID,
            PaymentData payment)
        {
            using (SqlCommand cmd = new SqlCommand(
                "sp_PostPaymentRequisitionSettlement", con, tran))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@SettlementID", settlementID);

                cmd.Parameters.AddWithValue(
                    "@UserID", GetCurrentUserID());

                SqlParameter voucherParameter =
                    cmd.Parameters.Add("@VoucherID", SqlDbType.Int);

                voucherParameter.Direction =
                    ParameterDirection.Output;

                cmd.ExecuteNonQuery();

                if (voucherParameter.Value == DBNull.Value)
                    throw new Exception(
                        "Voucher generation failed.");

                return Convert.ToInt32(voucherParameter.Value);
            }
        }

        // --------------------------------------------------
        // 11. CANCEL
        // --------------------------------------------------

        protected void btnCancel_Click(
            object sender, EventArgs e)
        {
            Response.Redirect("PaymentRequisitionList.aspx");
        }

        // --------------------------------------------------
        // 12. USER ID
        // --------------------------------------------------

        private int GetCurrentUserID()
        {
            // Replace with your existing session variable.
            if (Session["UserID"] == null)
                throw new Exception("User session expired.");

            return Convert.ToInt32(Session["UserID"]);
        }

        // --------------------------------------------------
        // 13. DISPLAY ERROR
        // --------------------------------------------------

        private void ShowError(string message)
        {
            lblMessage.CssClass = "text-danger";
            lblMessage.Text =
                Server.HtmlEncode(message);
        }
        private void LoadPRSettlementDetails(int prid)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(
                "dbo.sp_GetPRSettlementDetails", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@PRID", SqlDbType.Int).Value = prid;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            rptPRSettlementDetails.DataSource = dt;
            rptPRSettlementDetails.DataBind();
        }
        protected void gvPaymentRequisitions_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (gvPaymentRequisitions.SelectedDataKey == null)
                return;

            int prid = Convert.ToInt32(
                gvPaymentRequisitions.SelectedDataKey.Value);

            hfPRID.Value = prid.ToString();

            // Load the selected PR's line items and outstanding amounts
            LoadPRSettlementDetails(prid);

            pnlSettlementDetails.Visible = true;
        }
    }
}
