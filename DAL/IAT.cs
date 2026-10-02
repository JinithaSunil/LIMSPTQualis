using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace LIMS.DAL
{
    public static class JsonFieldHelper
    {
        public static string ToJson<T>(T obj)
        {
            return JsonConvert.SerializeObject(obj);
        }

        public static T FromJson<T>(object dbValue) where T : new()
        {
            if (dbValue == null || dbValue == System.DBNull.Value)
                return new T();

            var json = dbValue.ToString();
            return string.IsNullOrWhiteSpace(json)
                ? new T()
                : JsonConvert.DeserializeObject<T>(json);
        }
    }
    public class IATCommonFields
    {
        public string BookingFormNo;
        public DateTime? RequestDate;
        public string Attn;
        public string ApplicantEmail;
        public string ApplicantFax;
        public string CC;
        public string OtherInstructions;
        public string ServiceRequired;

        public string ReferenceProvided;   // "Yes" / "No"
        public string RefOther;
        public string OtherReferenceText;

        public string InspectionLocation;
        public DateTime? RequestedInspectionDate;
        public string PreviousReportNo;
    }
    public class LightingDeptFields
    {
        public string RoadLocation;
        public string LampPowerWatt;
        public int? NumberOfLampPoints;
        public string PoleHeightMeter;
        public string LampType;
        public string LampSpacingMeter;

        public string RefLampPoleData;
        public string RefLampPointList;
        public string RefLayout;
        public string RefCommissioning;

        public string FactorySupplierName;
        public string FactoryAddress;
        public string FactoryContactPerson;
        public string FactoryPhone;
        public string FactoryFax;
    }
    public class TextileDeptFields
    {
        public string BuyerName;
        public string ProductDescription;
        public string ShipmentQty;
        public string PercentReady;
        public DateTime? ShippingDate;

        public string RefApprovedSamples;
        public string RefSwatchCard;
        public string RefLCCopy;
        public string RefCertificate;
        public string RefProductSpec;
        public string RefPOCopy;
        public string RefClientInstructionSheet;
        public string RefConstructionDataForm;
        public string RefDigitalImages;
        public string RefPackingListInvoice;
        public string RefRoadMap;

        public string FactorySupplierName;
        public string FactoryAddress;
        public string FactoryContactPerson;
        public string FactoryPhone;
        public string FactoryFax;
    }

    public class IAT
    {
        SqlConnection _sCon = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ConnectionString);

        //MAINS
        public int ExecuteNonQuery(string query, SqlParameter[] parameters)
        {
            using (SqlCommand cmd = new SqlCommand(query, _sCon))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                try
                {
                    if (_sCon.State != ConnectionState.Open) _sCon.Open();
                    return cmd.ExecuteNonQuery();
                }
                finally
                {
                    if (_sCon.State == ConnectionState.Open) _sCon.Close();
                }
            }
        }
        public object ExecuteScalar(string query, SqlParameter[] parameters)
        {
            using (SqlCommand cmd = new SqlCommand(query, _sCon))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                try
                {
                    if (_sCon.State != ConnectionState.Open) _sCon.Open();
                    return cmd.ExecuteScalar();
                }
                finally
                {
                    if (_sCon.State == ConnectionState.Open) _sCon.Close();
                }
            }
        }
        public DataTable GetDataUsingQuery(string sQuery)
        {
            DataTable dt = new DataTable();
            try
            {
                if (_sCon.State != ConnectionState.Open)
                {
                    _sCon.Open();
                }
                SqlCommand cmd = new SqlCommand(sQuery, _sCon);
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(dt);

            }
            catch
            {

            }
            return dt;
        }
        public DataTable GetDataUsingQueryWithParams(string sQuery, SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            try
            {
                if (_sCon.State != ConnectionState.Open)
                {
                    _sCon.Open();
                }
                SqlCommand cmd = new SqlCommand(sQuery, _sCon);
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(dt);
            }
            catch
            {

            }
            return dt;
        }

        // INSPECTION PLAN

        public DataTable GetInspectionPlanPrefillData(int inquiryId)
        {
            if (_sCon.State == System.Data.ConnectionState.Open)
                _sCon.Close();

            string sQuery = @"
            SELECT TOP 1
                adc.[AdditionalDetailsID],
                adc.[InquiryID],
                adc.[RequestId],
                adc.[DepartmentCode],
                adc.[BuyerCustomerName]  AS CompanyName,
                adc.[BuyerAddressLine1]  AS CompanyAddress,
                adc.[ItemStyleNo],
                adc.[PONo],
                adc.[IATFieldsJson],
                adc.[IATTXTFieldsJson],
                ci.[DepartmentID],
                ci.[productSubCategoryID]
            FROM [dbo].[AdditionalDetails_Certification] adc
            LEFT JOIN [dbo].[CustomerInquiry] ci ON ci.[InquiryId] = adc.[InquiryID]
            WHERE adc.[InquiryID] = @InquiryID
            ORDER BY adc.[AdditionalDetailsID] DESC";

            _sCon.Open();
            SqlCommand cmd = new SqlCommand(sQuery, _sCon);
            cmd.Parameters.AddWithValue("@InquiryID", inquiryId);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
        public DataTable GetRequestedTestParameters(int inquiryId)
        {
            if (_sCon.State == System.Data.ConnectionState.Open)
                _sCon.Close();

            string sQuery = @"SELECT DISTINCT [TestParameter]
                       FROM [dbo].[CRFSampleDetails]
                       WHERE [InquiryId] = @InquiryId";

            _sCon.Open();
            SqlCommand cmd = new SqlCommand(sQuery, _sCon);
            cmd.Parameters.AddWithValue("@InquiryId", inquiryId);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
        public int InsertInspectionPlan(
            string inspectionDate, string companyName, string companyAddress, string inspectionLocation,
            string inspectionStandard, string inspectionType, string inspectionRequest,
            string itemStyleNo, string poNo, string productDescription, string quantity,
            string inspectorsJson, string scheduleJson,
            int organizationId, int createdBy,
            int inquiryId, int requestId, int departmentId, string departmentCode, int productSubCategoryId)
        {
            if (_sCon.State == System.Data.ConnectionState.Open)
                _sCon.Close();

            string sQuery = @"INSERT INTO InspectionPlan
            (InspectionDate, CompanyName, CompanyAddress, InspectionLocation,
             InspectionStandard, InspectionType, InspectionRequest,
             ItemStyleNo, PONo, ProductDescription, Quantity,
             InspectorsJson, ScheduleJson,
             OrganizationID, IsActive, CreatedBy, CreatedDate,
             InquiryID, RequestId, DepartmentID, DepartmentCode, ProductSubCategoryID)
            VALUES
            (@InspectionDate, @CompanyName, @CompanyAddress, @InspectionLocation,
             @InspectionStandard, @InspectionType, @InspectionRequest,
             @ItemStyleNo, @PONo, @ProductDescription, @Quantity,
             @InspectorsJson, @ScheduleJson,
             @OrganizationID, 1, @CreatedBy, GETDATE(),
             @InquiryID, @RequestId, @DepartmentID, @DepartmentCode, @ProductSubCategoryID);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

            _sCon.Open();
            SqlCommand cmd = new SqlCommand(sQuery, _sCon);

            cmd.Parameters.AddWithValue("@InspectionDate", string.IsNullOrWhiteSpace(inspectionDate) ? (object)DBNull.Value : inspectionDate);
            cmd.Parameters.AddWithValue("@CompanyName", companyName);
            cmd.Parameters.AddWithValue("@CompanyAddress", companyAddress);
            cmd.Parameters.AddWithValue("@InspectionLocation", string.IsNullOrWhiteSpace(inspectionLocation) ? (object)DBNull.Value : inspectionLocation);
            cmd.Parameters.AddWithValue("@InspectionStandard", string.IsNullOrWhiteSpace(inspectionStandard) ? (object)DBNull.Value : inspectionStandard);
            cmd.Parameters.AddWithValue("@InspectionType", string.IsNullOrWhiteSpace(inspectionType) ? (object)DBNull.Value : inspectionType);
            cmd.Parameters.AddWithValue("@InspectionRequest", string.IsNullOrWhiteSpace(inspectionRequest) ? (object)DBNull.Value : inspectionRequest);
            cmd.Parameters.AddWithValue("@ItemStyleNo", string.IsNullOrWhiteSpace(itemStyleNo) ? (object)DBNull.Value : itemStyleNo);
            cmd.Parameters.AddWithValue("@PONo", string.IsNullOrWhiteSpace(poNo) ? (object)DBNull.Value : poNo);
            cmd.Parameters.AddWithValue("@ProductDescription", string.IsNullOrWhiteSpace(productDescription) ? (object)DBNull.Value : productDescription);
            cmd.Parameters.AddWithValue("@Quantity", string.IsNullOrWhiteSpace(quantity) ? (object)DBNull.Value : quantity);
            cmd.Parameters.Add("@InspectorsJson", SqlDbType.NVarChar, -1).Value = string.IsNullOrWhiteSpace(inspectorsJson) ? (object)DBNull.Value : inspectorsJson;
            cmd.Parameters.Add("@ScheduleJson", SqlDbType.NVarChar, -1).Value = string.IsNullOrWhiteSpace(scheduleJson) ? (object)DBNull.Value : scheduleJson;
            cmd.Parameters.AddWithValue("@OrganizationID", organizationId);
            cmd.Parameters.AddWithValue("@CreatedBy", createdBy);
            cmd.Parameters.AddWithValue("@InquiryID", inquiryId);
            cmd.Parameters.AddWithValue("@RequestId", requestId);
            cmd.Parameters.AddWithValue("@DepartmentID", departmentId);
            cmd.Parameters.AddWithValue("@DepartmentCode", string.IsNullOrWhiteSpace(departmentCode) ? (object)DBNull.Value : departmentCode);
            cmd.Parameters.AddWithValue("@ProductSubCategoryID", productSubCategoryId);

            return Convert.ToInt32(cmd.ExecuteScalar());
        }
        public DataTable GetInspectionPlan(int inspectionPlanId)
        {
            if (_sCon.State == System.Data.ConnectionState.Open)
                _sCon.Close();

            string sQuery = "SELECT * FROM InspectionPlan WHERE InspectionPlanID=@InspectionPlanID";
            _sCon.Open();
            SqlCommand cmd = new SqlCommand(sQuery, _sCon);
            cmd.Parameters.AddWithValue("@InspectionPlanID", inspectionPlanId);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
        public int UpdateCertificationStatus(int inquiryId, int statusCertificationId, int departmentId)
        {
            if (_sCon.State == System.Data.ConnectionState.Open)
                _sCon.Close();

            string sQuery = "Update CustomerInquiry set StatusCertificationId='" + statusCertificationId +
                             "', CertificationDepartmentID='" + departmentId +
                             "', CertificationStatusUpdatedDate=GETDATE() " +
                             "where InquiryId='" + inquiryId + "'";

            _sCon.Open();
            SqlCommand cmd = new SqlCommand(sQuery, _sCon);
            int modified = cmd.ExecuteNonQuery();
            return modified;
        }
        public DataTable GetCurrentCertificationStatus(int inquiryId)
        {
            if (_sCon.State == System.Data.ConnectionState.Open)
                _sCon.Close();

            string sQuery = @"SELECT ci.InquiryId, ci.StatusCertificationId, ci.CertificationDepartmentID,
                       ci.CertificationStatusUpdatedDate, s.StatusName, s.position
                       FROM CustomerInquiry ci
                       JOIN Status_certification s ON s.StatusCertificationId = ci.StatusCertificationId
                       WHERE ci.InquiryId=@InquiryId";

            _sCon.Open();
            SqlCommand cmd = new SqlCommand(sQuery, _sCon);
            cmd.Parameters.AddWithValue("@InquiryId", inquiryId);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable GetAllocatedInspectors(int inquiryId)
        {
            string query = @"
                SELECT DISTINCT a.EmployeeId,
                       ISNULL(e.EmployeeName, 'Employee ' + CAST(a.EmployeeId AS VARCHAR(50))) AS EmployeeName
                FROM Allocation a
                LEFT JOIN Employees e ON e.ID = a.EmployeeId
                WHERE a.EnquiryID = @InquiryId
                ORDER BY EmployeeName";

            return GetDataUsingQueryWithParams(query, new SqlParameter[] { new SqlParameter("@InquiryId", inquiryId) });
        }
        public DataTable GetCertificationStatusByName(string statusName, int organizationId)
        {
            string query = @"SELECT TOP 1 StatusCertificationId, position
                             FROM Status_certification
                             WHERE StatusName = @StatusName AND OrganizationID = @OrganizationID";

            return GetDataUsingQueryWithParams(query, new SqlParameter[]
            {
                new SqlParameter("@StatusName", statusName),
                new SqlParameter("@OrganizationID", organizationId)
            });
        }
        public bool AdvanceCertificationStatus(int inquiryId, int departmentId, int organizationId, string statusName)
        {
            DataTable target = GetCertificationStatusByName(statusName, organizationId);
            if (target.Rows.Count == 0) return false;  

            int targetId = Convert.ToInt32(target.Rows[0]["StatusCertificationId"]);
            int targetPos = Convert.ToInt32(target.Rows[0]["position"]);

            DataTable current = GetCurrentCertificationStatus(inquiryId);
            if (current.Rows.Count > 0 && current.Rows[0]["position"] != DBNull.Value
                && Convert.ToInt32(current.Rows[0]["position"]) >= targetPos)
                return false;   

            return UpdateCertificationStatus(inquiryId, targetId, departmentId) > 0;
        }

        //GENERATE INSPECTION PLAN
        public DataTable GetInspectionPlanDetails(int inspectionPlanId)
        {
            string query = @"SELECT InspectionDate, CompanyName, CompanyAddress, InspectionLocation,
                                    InspectionStandard, InspectionType, InspectionRequest,
                                    InspectorsJson, ScheduleJson
                             FROM InspectionPlan WHERE InspectionPlanID = @InspectionPlanID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@InspectionPlanID", inspectionPlanId)
            };

            return GetDataUsingQueryWithParams(query, parameters);
        }

        //TOOL VERIFICATION
        public int InsertToolVerification(string verificationDate, string equipmentName, string equipmentCode,
        string city, string verifierName, int organizationId, int createdBy)
        {
            string query = @"INSERT INTO EquipmentVerification
                (VerificationDate, EquipmentName, EquipmentCode, City, VerifierName, OrganizationID, CreatedBy, CreatedDate)
                VALUES
                (@VerificationDate, @EquipmentName, @EquipmentCode, @City, @VerifierName, @OrganizationID, @CreatedBy, GETDATE());
                SELECT CAST(SCOPE_IDENTITY() AS INT);";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@VerificationDate", string.IsNullOrWhiteSpace(verificationDate) ? (object)DBNull.Value : Convert.ToDateTime(verificationDate)),
                new SqlParameter("@EquipmentName", equipmentName),
                new SqlParameter("@EquipmentCode", equipmentCode),
                new SqlParameter("@City", string.IsNullOrWhiteSpace(city) ? (object)DBNull.Value : city),
                new SqlParameter("@VerifierName", string.IsNullOrWhiteSpace(verifierName) ? (object)DBNull.Value : verifierName),
                new SqlParameter("@OrganizationID", organizationId),
                new SqlParameter("@CreatedBy", createdBy)
            };
            object result = ExecuteScalar(query, parameters);
            return Convert.ToInt32(result);
        }
        public void InsertToolVerificationDetail(int verificationId, int sNo, string question,
        string actualCondition, string supportingDocument, string verificationResult)
        {
            string query = @"INSERT INTO EquipmentVerificationDetail
                (VerificationID, SNo, Question, ActualCondition, SupportingDocument, VerificationResult)
                VALUES
                (@VerificationID, @SNo, @Question, @ActualCondition, @SupportingDocument, @VerificationResult)";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@VerificationID", verificationId),
                new SqlParameter("@SNo", sNo),
                new SqlParameter("@Question", question),
                new SqlParameter("@ActualCondition", string.IsNullOrWhiteSpace(actualCondition) ? (object)DBNull.Value : actualCondition),
                new SqlParameter("@SupportingDocument", string.IsNullOrWhiteSpace(supportingDocument) ? (object)DBNull.Value : supportingDocument),
                new SqlParameter("@VerificationResult", string.IsNullOrWhiteSpace(verificationResult) ? (object)DBNull.Value : verificationResult)
            };
            ExecuteNonQuery(query, parameters);
        }

        //GENERATE TOOL VERIFICATION
        public DataTable GetToolVerificationById(int verificationId)
        {
            string query = @"SELECT * FROM EquipmentVerification WHERE VerificationID = @VerificationID";
            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@VerificationID", verificationId)
            };
            return GetDataUsingQueryWithParams(query, parameters);
        }
        public DataTable GetToolVerificationDetails(int verificationId)
        {
            string query = @"SELECT SNo, Question, ActualCondition, SupportingDocument, VerificationResult
        FROM EquipmentVerificationDetail
        WHERE VerificationID = @VerificationID
        ORDER BY SNo";
            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@VerificationID", verificationId)
            };
            return GetDataUsingQueryWithParams(query, parameters);
        }

        //TOOL HANDOVER
        public int InsertToolHandover(string handoverDate, string giverName, string department, string recipientName,
        string equipmentName, string inventoryCode, string specification, int quantity, string plannedReturnDate,
        string borrowDate, string borrowSignatoryName, string borrowCondition,
        string actualReturnDate, string returnSignatoryName, string returnCondition,
        int organizationId, int createdBy)
        {
            string query = @"INSERT INTO EquipmentHandover
                (HandoverDate, GiverName, Department, RecipientName, EquipmentName, InventoryCode, Specification, Quantity,
                 PlannedReturnDate, BorrowDate, BorrowSignatoryName, BorrowCondition, ActualReturnDate, ReturnSignatoryName,
                 ReturnCondition, OrganizationID, CreatedBy, CreatedDate)
                VALUES
                (@HandoverDate, @GiverName, @Department, @RecipientName, @EquipmentName, @InventoryCode, @Specification, @Quantity,
                 @PlannedReturnDate, @BorrowDate, @BorrowSignatoryName, @BorrowCondition, @ActualReturnDate, @ReturnSignatoryName,
                 @ReturnCondition, @OrganizationID, @CreatedBy, GETDATE());
                SELECT CAST(SCOPE_IDENTITY() AS INT);";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@HandoverDate", string.IsNullOrWhiteSpace(handoverDate) ? (object)DBNull.Value : Convert.ToDateTime(handoverDate)),
                new SqlParameter("@GiverName", giverName),
                new SqlParameter("@Department", department),
                new SqlParameter("@RecipientName", recipientName),
                new SqlParameter("@EquipmentName", equipmentName),
                new SqlParameter("@InventoryCode", inventoryCode),
                new SqlParameter("@Specification", string.IsNullOrWhiteSpace(specification) ? (object)DBNull.Value : specification),
                new SqlParameter("@Quantity", quantity),
                new SqlParameter("@PlannedReturnDate", string.IsNullOrWhiteSpace(plannedReturnDate) ? (object)DBNull.Value : Convert.ToDateTime(plannedReturnDate)),
                new SqlParameter("@BorrowDate", string.IsNullOrWhiteSpace(borrowDate) ? (object)DBNull.Value : Convert.ToDateTime(borrowDate)),
                new SqlParameter("@BorrowSignatoryName", string.IsNullOrWhiteSpace(borrowSignatoryName) ? (object)DBNull.Value : borrowSignatoryName),
                new SqlParameter("@BorrowCondition", string.IsNullOrWhiteSpace(borrowCondition) ? (object)DBNull.Value : borrowCondition),
                new SqlParameter("@ActualReturnDate", string.IsNullOrWhiteSpace(actualReturnDate) ? (object)DBNull.Value : Convert.ToDateTime(actualReturnDate)),
                new SqlParameter("@ReturnSignatoryName", string.IsNullOrWhiteSpace(returnSignatoryName) ? (object)DBNull.Value : returnSignatoryName),
                new SqlParameter("@ReturnCondition", string.IsNullOrWhiteSpace(returnCondition) ? (object)DBNull.Value : returnCondition),
                new SqlParameter("@OrganizationID", organizationId),
                new SqlParameter("@CreatedBy", createdBy)
            };
            object result = ExecuteScalar(query, parameters);
            return Convert.ToInt32(result);
        }

        //GENERATE TOOL HANDOVER
        public DataTable GetToolHandoverById(int handoverId)
        {
            string query = @"SELECT * FROM EquipmentHandover WHERE HandoverID = @HandoverID";
            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@HandoverID", handoverId)
            };
            return GetDataUsingQueryWithParams(query, parameters);
        }

        //INSPECTION REPORT
        public int InsertInspectionReport(string workOrderNo, string reportNo, string companyName, string companyAddress,
        string letterNo, string productName, string productBrand, string productType, string productSpecification,
        string inspectedLocation, string roadClassification, string totalAreaInspected, string numberOfPointsInspected,
        string inspectionDate, string inspectedBy, string standardDocument, string notes,
        string conclusionResult, string measurementResultNotes, int organizationId, int createdBy)
        {
            string query = @"INSERT INTO InspectionReport
                (WorkOrderNo, ReportNo, CompanyName, CompanyAddress, LetterNo, ProductName, ProductBrand, ProductType, ProductSpecification,
                 InspectedLocation, RoadClassification, TotalAreaInspected, NumberOfPointsInspected, InspectionDate, InspectedBy,
                 StandardDocument, Notes, ConclusionResult, MeasurementResultNotes, OrganizationID, IsActive, CreatedBy, CreatedDate)
                VALUES
                (@WorkOrderNo, @ReportNo, @CompanyName, @CompanyAddress, @LetterNo, @ProductName, @ProductBrand, @ProductType, @ProductSpecification,
                 @InspectedLocation, @RoadClassification, @TotalAreaInspected, @NumberOfPointsInspected, @InspectionDate, @InspectedBy,
                 @StandardDocument, @Notes, @ConclusionResult, @MeasurementResultNotes, @OrganizationID, 1, @CreatedBy, GETDATE());
                SELECT CAST(SCOPE_IDENTITY() AS INT);";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@WorkOrderNo", string.IsNullOrWhiteSpace(workOrderNo) ? (object)DBNull.Value : workOrderNo),
                new SqlParameter("@ReportNo", string.IsNullOrWhiteSpace(reportNo) ? (object)DBNull.Value : reportNo),
                new SqlParameter("@CompanyName", string.IsNullOrWhiteSpace(companyName) ? (object)DBNull.Value : companyName),
                new SqlParameter("@CompanyAddress", string.IsNullOrWhiteSpace(companyAddress) ? (object)DBNull.Value : companyAddress),
                new SqlParameter("@LetterNo", string.IsNullOrWhiteSpace(letterNo) ? (object)DBNull.Value : letterNo),
                new SqlParameter("@ProductName", string.IsNullOrWhiteSpace(productName) ? (object)DBNull.Value : productName),
                new SqlParameter("@ProductBrand", string.IsNullOrWhiteSpace(productBrand) ? (object)DBNull.Value : productBrand),
                new SqlParameter("@ProductType", string.IsNullOrWhiteSpace(productType) ? (object)DBNull.Value : productType),
                new SqlParameter("@ProductSpecification", string.IsNullOrWhiteSpace(productSpecification) ? (object)DBNull.Value : productSpecification),
                new SqlParameter("@InspectedLocation", string.IsNullOrWhiteSpace(inspectedLocation) ? (object)DBNull.Value : inspectedLocation),
                new SqlParameter("@RoadClassification", string.IsNullOrWhiteSpace(roadClassification) ? (object)DBNull.Value : roadClassification),
                new SqlParameter("@TotalAreaInspected", string.IsNullOrWhiteSpace(totalAreaInspected) ? (object)DBNull.Value : totalAreaInspected),
                new SqlParameter("@NumberOfPointsInspected", string.IsNullOrWhiteSpace(numberOfPointsInspected) ? (object)DBNull.Value : numberOfPointsInspected),
                new SqlParameter("@InspectionDate", string.IsNullOrWhiteSpace(inspectionDate) ? (object)DBNull.Value : Convert.ToDateTime(inspectionDate)),
                new SqlParameter("@InspectedBy", string.IsNullOrWhiteSpace(inspectedBy) ? (object)DBNull.Value : inspectedBy),
                new SqlParameter("@StandardDocument", string.IsNullOrWhiteSpace(standardDocument) ? (object)DBNull.Value : standardDocument),
                new SqlParameter("@Notes", string.IsNullOrWhiteSpace(notes) ? (object)DBNull.Value : notes),
                new SqlParameter("@ConclusionResult", string.IsNullOrWhiteSpace(conclusionResult) ? (object)DBNull.Value : conclusionResult),
                new SqlParameter("@MeasurementResultNotes", string.IsNullOrWhiteSpace(measurementResultNotes) ? (object)DBNull.Value : measurementResultNotes),
                new SqlParameter("@OrganizationID", organizationId),
                new SqlParameter("@CreatedBy", createdBy)
            };
            object result = ExecuteScalar(query, parameters);
            return Convert.ToInt32(result);
        }
        public void InsertInspectionReportTool(int inspectionReportId, int sNo, string toolName)
        {
            string query = @"INSERT INTO InspectionReportTool (InspectionReportID, SNo, ToolName)
                VALUES (@InspectionReportID, @SNo, @ToolName)";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@InspectionReportID", inspectionReportId),
                new SqlParameter("@SNo", sNo),
                new SqlParameter("@ToolName", toolName)
            };
            ExecuteNonQuery(query, parameters);
        }
        public void InsertInspectionReportPicture(int inspectionReportId, int sNo, string label, string caption, string filePath)
        {
            string query = @"INSERT INTO InspectionReportPicture (InspectionReportID, SNo, Label, Caption, FilePath)
                VALUES (@InspectionReportID, @SNo, @Label, @Caption, @FilePath)";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@InspectionReportID", inspectionReportId),
                new SqlParameter("@SNo", sNo),
                new SqlParameter("@Label", string.IsNullOrWhiteSpace(label) ? (object)DBNull.Value : label),
                new SqlParameter("@Caption", string.IsNullOrWhiteSpace(caption) ? (object)DBNull.Value : caption),
                new SqlParameter("@FilePath", filePath)
            };
            ExecuteNonQuery(query, parameters);
        }
        public void InsertInspectionReportConclusion(int inspectionReportId, int sNo, string clause,
        string inspectionDescription, string standardMethod, string result)
        {
            string query = @"INSERT INTO InspectionReportConclusion
                (InspectionReportID, SNo, Clause, InspectionDescription, StandardMethod, Result)
                VALUES (@InspectionReportID, @SNo, @Clause, @InspectionDescription, @StandardMethod, @Result)";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@InspectionReportID", inspectionReportId),
                new SqlParameter("@SNo", sNo),
                new SqlParameter("@Clause", string.IsNullOrWhiteSpace(clause) ? (object)DBNull.Value : clause),
                new SqlParameter("@InspectionDescription", inspectionDescription),
                new SqlParameter("@StandardMethod", standardMethod),
                new SqlParameter("@Result", string.IsNullOrWhiteSpace(result) ? (object)DBNull.Value : result)
            };
            ExecuteNonQuery(query, parameters);
        }
        public void InsertInspectionReportAreaDescription(int inspectionReportId, int sNo, string label, string value)
        {
            string query = @"INSERT INTO InspectionReportAreaDescription (InspectionReportID, SNo, Label, Value)
                VALUES (@InspectionReportID, @SNo, @Label, @Value)";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@InspectionReportID", inspectionReportId),
                new SqlParameter("@SNo", sNo),
                new SqlParameter("@Label", label),
                new SqlParameter("@Value", string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value)
            };
            ExecuteNonQuery(query, parameters);
        }
        public void InsertInspectionReportLayoutImage(int inspectionReportId, int sNo, string caption, string filePath)
        {
            string query = @"INSERT INTO InspectionReportLayoutImage (InspectionReportID, SNo, Caption, FilePath)
                VALUES (@InspectionReportID, @SNo, @Caption, @FilePath)";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@InspectionReportID", inspectionReportId),
                new SqlParameter("@SNo", sNo),
                new SqlParameter("@Caption", string.IsNullOrWhiteSpace(caption) ? (object)DBNull.Value : caption),
                new SqlParameter("@FilePath", filePath)
            };
            ExecuteNonQuery(query, parameters);
        }
        public void InsertInspectionReportMeasurement(int inspectionReportId, int sNo, string pointNo,
        string illuminance, string luminance, string notes)
        {
            string query = @"INSERT INTO InspectionReportMeasurement
                (InspectionReportID, SNo, PointNo, Illuminance, Luminance, Notes)
                VALUES (@InspectionReportID, @SNo, @PointNo, @Illuminance, @Luminance, @Notes)";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@InspectionReportID", inspectionReportId),
                new SqlParameter("@SNo", sNo),
                new SqlParameter("@PointNo", string.IsNullOrWhiteSpace(pointNo) ? (object)DBNull.Value : pointNo),
                new SqlParameter("@Illuminance", string.IsNullOrWhiteSpace(illuminance) ? (object)DBNull.Value : illuminance),
                new SqlParameter("@Luminance", string.IsNullOrWhiteSpace(luminance) ? (object)DBNull.Value : luminance),
                new SqlParameter("@Notes", string.IsNullOrWhiteSpace(notes) ? (object)DBNull.Value : notes)
            };
            ExecuteNonQuery(query, parameters);
        }
        public void InsertInspectionReportSummary(int inspectionReportId, int sNo, string measurementPoint,
        string averageValue, string minimumValue, string maximumValue, string standardAverage, string conclusion)
        {
            string query = @"INSERT INTO InspectionReportSummary
                (InspectionReportID, SNo, MeasurementPoint, AverageValue, MinimumValue, MaximumValue, StandardAverage, Conclusion)
                VALUES (@InspectionReportID, @SNo, @MeasurementPoint, @AverageValue, @MinimumValue, @MaximumValue, @StandardAverage, @Conclusion)";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@InspectionReportID", inspectionReportId),
                new SqlParameter("@SNo", sNo),
                new SqlParameter("@MeasurementPoint", measurementPoint),
                new SqlParameter("@AverageValue", string.IsNullOrWhiteSpace(averageValue) ? (object)DBNull.Value : averageValue),
                new SqlParameter("@MinimumValue", string.IsNullOrWhiteSpace(minimumValue) ? (object)DBNull.Value : minimumValue),
                new SqlParameter("@MaximumValue", string.IsNullOrWhiteSpace(maximumValue) ? (object)DBNull.Value : maximumValue),
                new SqlParameter("@StandardAverage", string.IsNullOrWhiteSpace(standardAverage) ? (object)DBNull.Value : standardAverage),
                new SqlParameter("@Conclusion", string.IsNullOrWhiteSpace(conclusion) ? (object)DBNull.Value : conclusion)
            };
            ExecuteNonQuery(query, parameters);
        }
        public void InsertInspectionReportAppendix(int inspectionReportId, int sNo, string title, string filePath)
        {
            string query = @"INSERT INTO InspectionReportAppendix (InspectionReportID, SNo, Title, FilePath)
                VALUES (@InspectionReportID, @SNo, @Title, @FilePath)";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@InspectionReportID", inspectionReportId),
                new SqlParameter("@SNo", sNo),
                new SqlParameter("@Title", string.IsNullOrWhiteSpace(title) ? (object)DBNull.Value : title),
                new SqlParameter("@FilePath", filePath)
            };
            ExecuteNonQuery(query, parameters);
        }

        //GENERATE INSPECTION REPORT
        public DataTable GetInspectionReportById(int inspectionReportId)
        {
            DataTable dt = new DataTable();
            string query = @"
            SELECT ir.*,
            (SELECT SNo, ToolName
             FROM InspectionReportTool t
             WHERE t.InspectionReportID = ir.InspectionReportID
             ORDER BY SNo FOR JSON PATH) AS ToolsJSON,
            (SELECT SNo, Label, Caption, FilePath
             FROM InspectionReportPicture p
             WHERE p.InspectionReportID = ir.InspectionReportID
             ORDER BY SNo FOR JSON PATH) AS PicturesJSON,
            (SELECT SNo, Clause, InspectionDescription, StandardMethod, Result
             FROM InspectionReportConclusion c
             WHERE c.InspectionReportID = ir.InspectionReportID
             ORDER BY SNo FOR JSON PATH) AS ConclusionsJSON,
            (SELECT SNo, Label, Value
             FROM InspectionReportAreaDescription a
             WHERE a.InspectionReportID = ir.InspectionReportID
             ORDER BY SNo FOR JSON PATH) AS AreaDescriptionsJSON,
            (SELECT SNo, Caption, FilePath
             FROM InspectionReportLayoutImage l
             WHERE l.InspectionReportID = ir.InspectionReportID
             ORDER BY SNo FOR JSON PATH) AS LayoutImagesJSON,
            (SELECT SNo, PointNo, Illuminance, Luminance, Notes
             FROM InspectionReportMeasurement m
             WHERE m.InspectionReportID = ir.InspectionReportID
             ORDER BY SNo FOR JSON PATH) AS MeasurementsJSON,
            (SELECT SNo, MeasurementPoint, AverageValue, MinimumValue, MaximumValue, StandardAverage, Conclusion
             FROM InspectionReportSummary s
             WHERE s.InspectionReportID = ir.InspectionReportID
             ORDER BY SNo FOR JSON PATH) AS SummaryJSON,
            (SELECT SNo, Title, FilePath
             FROM InspectionReportAppendix ap
             WHERE ap.InspectionReportID = ir.InspectionReportID
             ORDER BY SNo FOR JSON PATH) AS AppendixJSON
            FROM InspectionReport ir
            WHERE ir.InspectionReportID = " + inspectionReportId;

            dt = GetDataUsingQuery(query);
            return dt;
        }
        public void UpdateInspectionReportQRLink(int inspectionReportId, string qrUrl)
        {
            string query = @"
          UPDATE [LIMSBISS].[dbo].[InspectionReport]
          SET    [QRLink]       = @QRLink,
                 [ModifiedDate] = @ModifiedDate
          WHERE  [InspectionReportID] = @InspectionReportID";
            SqlParameter[] parameters = new SqlParameter[]
            {
          new SqlParameter("@QRLink", qrUrl),
          new SqlParameter("@ModifiedDate", DateTime.Now),
          new SqlParameter("@InspectionReportID", inspectionReportId)
            };
            ExecuteNonQuery(query, parameters);
        }

        //INSPECTION REPORT LIST
        public DataTable GetInspectionReportList(int organizationId, string searchCode, string searchText, string conclusionResult)
        {
            string query = @"
            SELECT ir.InspectionReportID, ir.WorkOrderNo, ir.ReportNo, ir.CompanyName, ir.ProductName,
                   ir.InspectionDate, ir.ConclusionResult, ir.CreatedDate,
                   e.EmployeeName AS CreatedByName
            FROM InspectionReport ir
            LEFT JOIN Employees e ON e.ID = ir.CreatedBy
            WHERE ir.IsActive = 1
              AND ir.OrganizationID = @OrganizationID
              AND (@SearchCode = '' OR ir.WorkOrderNo LIKE '%' + @SearchCode + '%' OR ir.ReportNo LIKE '%' + @SearchCode + '%')
              AND (@SearchText = '' OR ir.CompanyName LIKE '%' + @SearchText + '%' OR ir.ProductName LIKE '%' + @SearchText + '%')
              AND (@ConclusionResult = '' OR ir.ConclusionResult = @ConclusionResult)
            ORDER BY ir.InspectionReportID DESC";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@OrganizationID", organizationId),
                new SqlParameter("@SearchCode", searchCode ?? ""),
                new SqlParameter("@SearchText", searchText ?? ""),
                new SqlParameter("@ConclusionResult", conclusionResult ?? "")
            };

            return GetDataUsingQueryWithParams(query, parameters);
        }

        //GENERATE WORKORDER_IAT
        public DataTable GetIATRequestDetails(int inquiryId)
        {
            string query = @"
        SELECT TOP 1
            [AdditionalDetailsID],[CustomerMasterID],[DepartmentCode],
            [BuyerCustomerName],[BuyerAddressLine1],
            [PayerContactPerson],[PayerContactNo],[PONo],
            [IATFieldsJson],[IATTXTFieldsJson]
        FROM [dbo].[AdditionalDetails_Certification]
        WHERE [InquiryID] = @InquiryID
          AND [DepartmentCode] IN ('IAT_TEXTILE','IAT_LIGHTING')
        ORDER BY [AdditionalDetailsID] DESC";

            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@InquiryID", inquiryId)
            };

            return GetDataUsingQueryWithParams(query, parameters);
        }
        public int InsertIATWorkOrder(string woNumber, int? customerMasterId, DateTime createdDate, int quotationId, string remarks)
        {
            string query = @"
        INSERT INTO [LIMSPTQualis].[dbo].[WorkOrder]
            ([WONumber],[CustomerMasterID],[createdDate],[QuotationID],[Remarks])
        VALUES
            (@WONumber,@CustomerMasterID,@createdDate,@QuotationID,@Remarks);
        SELECT CAST(SCOPE_IDENTITY() AS INT);";

            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@WONumber", woNumber),
        new SqlParameter("@CustomerMasterID", customerMasterId.HasValue ? (object)customerMasterId.Value : DBNull.Value),
        new SqlParameter("@createdDate", createdDate),
        new SqlParameter("@QuotationID", quotationId),
        new SqlParameter("@Remarks", string.IsNullOrWhiteSpace(remarks) ? (object)DBNull.Value : remarks)
            };

            return Convert.ToInt32(ExecuteScalar(query, parameters));
        }
        public int GetIATWorkOrderSequenceCount(int year)
        {
            string query = @"
        SELECT COUNT(1) FROM [LIMSPTQualis].[dbo].[WorkOrder]
        WHERE YEAR([createdDate]) = @Year AND [WONumber] LIKE '%/SPK/LI-Qualis/%'";

            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@Year", year)
            };

            return Convert.ToInt32(ExecuteScalar(query, parameters));
        }
        public DataTable GetIATWorkOrderById(int workOrderId)
        {
            string query = @"
        SELECT [WONumber],[createdDate],[Remarks]
        FROM [LIMSPTQualis].[dbo].[WorkOrder]
        WHERE [WorkOrderId] = @Id";

            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@Id", workOrderId)
            };

            return GetDataUsingQueryWithParams(query, parameters);
        }
        public DataTable GetDocumentDetails(string documentCode)
        {
            string query = @"
        SELECT [DocumentNo],[CreatedDate],[IssueNo],[Revision]
        FROM [dbo].[Document]
        WHERE [DocumentCode] = @DocumentCode";

            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@DocumentCode", documentCode)
            };

            return GetDataUsingQueryWithParams(query, parameters);
        }

        //CERTIFICATION SAMPLE LIST
        public DataTable GetCertificationInquiryList(string departmentIds, int organizationId, int year, int month)
        {
            // keep only integers so the IN list is safe
            var ids = new System.Collections.Generic.List<int>();
            foreach (var p in (departmentIds ?? "").Split(','))
            {
                int n;
                if (int.TryParse(p.Trim(), out n)) ids.Add(n);
            }

            string deptFilter = ids.Count > 0
                ? " AND c.DepartmentID IN (" + string.Join(",", ids) + ")"
                : "";

            string query = @"
                SELECT c.InquiryId, c.CustomerId, c.EnquirySeries, c.RequestNo, c.Created,
                       c.DepartmentID, c.InquiryStatusId, i.StatusName,
                       a.BuyerCustomerName, a.PONo, a.ItemStyleNo, a.DepartmentCode
                FROM CustomerInquiry c
                INNER JOIN InquiryStatus i ON i.InquiryStatusId = c.InquiryStatusId
                OUTER APPLY (SELECT TOP 1 BuyerCustomerName, PONo, ItemStyleNo, DepartmentCode
                             FROM AdditionalDetails_Certification
                             WHERE InquiryID = c.InquiryId
                             ORDER BY AdditionalDetailsID DESC) a
                WHERE c.InquiryStatusId IN (6,15,1001)
                  AND c.OrganizationID = @OrganizationID
                  AND YEAR(c.Created) = @Year AND MONTH(c.Created) = @Month"
                + deptFilter + @"
                ORDER BY c.InquiryId DESC";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@OrganizationID", organizationId),
                new SqlParameter("@Year", year),
                new SqlParameter("@Month", month)
            };
            return GetDataUsingQueryWithParams(query, parameters);
        }

        //ALLOCATE MULTIPLE - CERTIFICATION

        public DataTable GetCertificationReportsForAllocation(int inquiryId)
        {
            string query = @"
                SELECT r.ReportID, r.ReportName, r.DepartmentID,
                       STUFF((SELECT DISTINCT ', ' + t.TestMethod
                              FROM CRFSampleDetails t
                              WHERE t.InquiryId = @InquiryId
                                AND ISNULL(t.ReportID,0) = r.ReportID
                                AND t.TestMethod IS NOT NULL AND t.TestMethod <> ''
                              FOR XML PATH(''), TYPE).value('.', 'nvarchar(max)'), 1, 2, '') AS TestMethods
                FROM (SELECT DISTINCT ISNULL(s.ReportID,0) AS ReportID, s.ReportName, ci.DepartmentID
                      FROM CRFSampleDetails s
                      INNER JOIN CustomerInquiry ci ON ci.InquiryId = s.InquiryId
                      WHERE s.InquiryId = @InquiryId) r
                ORDER BY r.ReportName";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@InquiryId", inquiryId)
            };
            return GetDataUsingQueryWithParams(query, parameters);
        }
        public DataTable GetCertificationAllocations(int inquiryId)
        {
            string query = @"
                SELECT AllocationId, EmployeeId, ISNULL(ReportID,0) AS ReportID, AcceptedAt
                FROM Allocation
                WHERE EnquiryID = @InquiryId";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@InquiryId", inquiryId)
            };
            return GetDataUsingQueryWithParams(query, parameters);
        }
        // Saves officers for ONE report. Inserts new ones; if removeUnselected, deletes de-selected ones
        // (only those who have not accepted yet, AcceptedAt IS NULL). Returns number of rows inserted/deleted.
        public int SaveCertificationAllocations(int inquiryId, int reportId, int departmentId, int supervisorId,
        int organizationId, System.Collections.Generic.List<int> employeeIds, bool removeUnselected)
        {
            int changes = 0;

            DataTable existing = GetDataUsingQueryWithParams(
                "SELECT EmployeeId, AcceptedAt FROM Allocation WHERE EnquiryID = @EnquiryID AND ISNULL(ReportID,0) = @ReportID",
                new SqlParameter[] { new SqlParameter("@EnquiryID", inquiryId), new SqlParameter("@ReportID", reportId) });

            var existingIds = new System.Collections.Generic.HashSet<int>();
            var acceptedIds = new System.Collections.Generic.HashSet<int>();
            foreach (DataRow dr in existing.Rows)
            {
                int emp = Convert.ToInt32(dr["EmployeeId"]);
                existingIds.Add(emp);
                if (dr["AcceptedAt"] != DBNull.Value) acceptedIds.Add(emp);
            }

            // INSERT new officers
            var selected = new System.Collections.Generic.HashSet<int>();
            foreach (int emp in employeeIds)
            {
                if (!selected.Add(emp)) continue;          // skip duplicates in the input
                if (existingIds.Contains(emp)) continue;   // already allocated

                string insert = @"
                    INSERT INTO Allocation
                        (EmployeeId, DepartmentId, SampleId, Created, OrganizationID, ReportID, EnquiryID, StatusID, SupervisorID, AllocatedAt)
                    VALUES
                        (@EmployeeId, @DepartmentId, 0, GETDATE(), @OrganizationID, @ReportID, @EnquiryID, 19, @SupervisorID, GETDATE())";
                changes += ExecuteNonQuery(insert, new SqlParameter[]
                {
                    new SqlParameter("@EmployeeId", emp),
                    new SqlParameter("@DepartmentId", departmentId),
                    new SqlParameter("@OrganizationID", organizationId),
                    new SqlParameter("@ReportID", reportId),
                    new SqlParameter("@EnquiryID", inquiryId),
                    new SqlParameter("@SupervisorID", supervisorId)
                });
            }

            // DELETE de-selected officers (not yet accepted)
            if (removeUnselected)
            {
                foreach (int emp in existingIds)
                {
                    if (selected.Contains(emp) || acceptedIds.Contains(emp)) continue;

                    string delete = @"DELETE FROM Allocation
                                      WHERE EnquiryID = @EnquiryID AND ISNULL(ReportID,0) = @ReportID
                                        AND EmployeeId = @EmployeeId AND AcceptedAt IS NULL";
                    changes += ExecuteNonQuery(delete, new SqlParameter[]
                    {
                        new SqlParameter("@EnquiryID", inquiryId),
                        new SqlParameter("@ReportID", reportId),
                        new SqlParameter("@EmployeeId", emp)
                    });
                }
            }
            return changes;
        }
        // Number of reports on the inquiry that still have no officer
        public int GetCertificationUnallocatedReportCount(int inquiryId)
        {
            string query = @"
                SELECT COUNT(*)
                FROM (SELECT DISTINCT ISNULL(ReportID,0) AS ReportID
                      FROM CRFSampleDetails WHERE InquiryId = @InquiryId) r
                WHERE NOT EXISTS (SELECT 1 FROM Allocation a
                                  WHERE a.EnquiryID = @InquiryId AND ISNULL(a.ReportID,0) = r.ReportID)";

            return Convert.ToInt32(ExecuteScalar(query, new SqlParameter[] { new SqlParameter("@InquiryId", inquiryId) }));
        }


        //SAFETY INDUCTION
        public int InsertSafetyInduction(string deptCode, string revisionNo, string inductionDate, string fullName,
        string position, string company, string location, string[] answers, string parafName, string parafDate,
        int organizationId, int employeeId)
        {
            string query = @"INSERT INTO dbo.SafetyInduction
                (DeptCode, InductionDate, FullName, Position, Company, Location,
                 Q1_GuestBook, Q2_FollowedBriefing, Q3_UnderstoodInstructions, Q4_KnowsEvacuationRoute,
                 Q5_KnowsAssemblyPoint, Q6_UsesPPE, Q7_KnowsHazards, Q8_KnowsSafetySigns,
                 ParafName, ParafDate, RevisionNo, OrganizationID, CreatedBy)
                VALUES
                (@DeptCode, @InductionDate, @FullName, @Position, @Company, @Location,
                 @Q1, @Q2, @Q3, @Q4, @Q5, @Q6, @Q7, @Q8,
                 @ParafName, @ParafDate, @RevisionNo, @OrganizationID, @CreatedBy);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["LIMSConnection"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@DeptCode", deptCode);
                cmd.Parameters.AddWithValue("@InductionDate", DateTime.Parse(inductionDate));
                cmd.Parameters.AddWithValue("@FullName", fullName);
                cmd.Parameters.AddWithValue("@Position", position);
                cmd.Parameters.AddWithValue("@Company", company);
                cmd.Parameters.AddWithValue("@Location", string.IsNullOrWhiteSpace(location) ? (object)DBNull.Value : location);
                for (int i = 0; i < 8; i++)
                {
                    cmd.Parameters.AddWithValue("@Q" + (i + 1), answers[i]);
                }
                cmd.Parameters.AddWithValue("@ParafName", string.IsNullOrWhiteSpace(parafName) ? (object)DBNull.Value : parafName);
                cmd.Parameters.AddWithValue("@ParafDate", string.IsNullOrWhiteSpace(parafDate) ? (object)DBNull.Value : DateTime.Parse(parafDate));
                cmd.Parameters.AddWithValue("@RevisionNo", revisionNo);
                cmd.Parameters.AddWithValue("@OrganizationID", organizationId);
                cmd.Parameters.AddWithValue("@CreatedBy", employeeId);
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        //Tl ,INSP MINS , ATTENDANCE, ToolLogBook, InspectionChecklist, ImpartialityStatement
        private static object NullIfEmpty(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }
        private static void AppendDetailRows(StringBuilder query, List<SqlParameter> parameters, string table, string fkColumn, string idVariable, DataTable rows)
        {
            for (int i = 0; i < rows.Rows.Count; i++)
            {
                StringBuilder names = new StringBuilder();
                StringBuilder values = new StringBuilder();

                foreach (DataColumn col in rows.Columns)
                {
                    string paramName = "@" + col.ColumnName + i;
                    names.Append(",[" + col.ColumnName + "]");
                    values.Append("," + paramName);
                    parameters.Add(new SqlParameter(paramName, NullIfEmpty(Convert.ToString(rows.Rows[i][col]))));
                }

                query.Append(@"
        INSERT INTO [LIMSPTQualis].[dbo].[" + table + @"]
            ([" + fkColumn + "],[RowNo]" + names + @")
        VALUES
            (" + idVariable + "," + (i + 1) + values + ");");
            }
        }

        public int InsertToolLoan(string deptCode, string borrowerName, string borrowerDept, string targetDept, string purpose,
        DateTime? borrowDate, string borrowSignName, string borrowCondition, DateTime? returnDate, string returnSignName,
        string returnCondition, string remarks, string applicantName, string approverName, string signPlace, DateTime? signDate,
        string documentNo, string revisionNo, DataTable items, int organizationId, int employeeId)
        {
            StringBuilder query = new StringBuilder(@"
        SET XACT_ABORT ON;
        BEGIN TRAN;
        INSERT INTO [LIMSPTQualis].[dbo].[ToolLoan]
            ([DeptCode],[BorrowerName],[BorrowerDept],[TargetDept],[Purpose],[BorrowDate],[BorrowSignName],[BorrowCondition],
             [ReturnDate],[ReturnSignName],[ReturnCondition],[Remarks],[ApplicantName],[ApproverName],[SignPlace],[SignDate],
             [DocumentNo],[RevisionNo],[OrganizationID],[CreatedBy])
        VALUES
            (@DeptCode,@BorrowerName,@BorrowerDept,@TargetDept,@Purpose,@BorrowDate,@BorrowSignName,@BorrowCondition,
             @ReturnDate,@ReturnSignName,@ReturnCondition,@Remarks,@ApplicantName,@ApproverName,@SignPlace,@SignDate,
             @DocumentNo,@RevisionNo,@OrganizationID,@CreatedBy);
        DECLARE @NewID INT = CAST(SCOPE_IDENTITY() AS INT);");

            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@DeptCode", deptCode),
                new SqlParameter("@BorrowerName", borrowerName),
                new SqlParameter("@BorrowerDept", borrowerDept),
                new SqlParameter("@TargetDept", targetDept),
                new SqlParameter("@Purpose", NullIfEmpty(purpose)),
                new SqlParameter("@BorrowDate", borrowDate.HasValue ? (object)borrowDate.Value : DBNull.Value),
                new SqlParameter("@BorrowSignName", NullIfEmpty(borrowSignName)),
                new SqlParameter("@BorrowCondition", NullIfEmpty(borrowCondition)),
                new SqlParameter("@ReturnDate", returnDate.HasValue ? (object)returnDate.Value : DBNull.Value),
                new SqlParameter("@ReturnSignName", NullIfEmpty(returnSignName)),
                new SqlParameter("@ReturnCondition", NullIfEmpty(returnCondition)),
                new SqlParameter("@Remarks", NullIfEmpty(remarks)),
                new SqlParameter("@ApplicantName", NullIfEmpty(applicantName)),
                new SqlParameter("@ApproverName", NullIfEmpty(approverName)),
                new SqlParameter("@SignPlace", NullIfEmpty(signPlace)),
                new SqlParameter("@SignDate", signDate.HasValue ? (object)signDate.Value : DBNull.Value),
                new SqlParameter("@DocumentNo", documentNo),
                new SqlParameter("@RevisionNo", revisionNo),
                new SqlParameter("@OrganizationID", organizationId),
                new SqlParameter("@CreatedBy", employeeId)
            };

            AppendDetailRows(query, parameters, "ToolLoanItem", "ToolLoanID", "@NewID", items);
            query.Append(@"
        COMMIT TRAN;
        SELECT @NewID;");

            return Convert.ToInt32(ExecuteScalar(query.ToString(), parameters.ToArray()));
        }

        public int InsertInspectionMinutes(string deptCode, DateTime minutesDate, string city, string subject, string location,
        string scope, string executorName, string requesterName, string witnesses, string documentNo, string revisionNo,
        DataTable parties, int organizationId, int employeeId)
        {
            StringBuilder query = new StringBuilder(@"
        SET XACT_ABORT ON;
        BEGIN TRAN;
        INSERT INTO [LIMSPTQualis].[dbo].[InspectionMinutes]
            ([DeptCode],[MinutesDate],[City],[Subject],[Location],[Scope],[ExecutorName],[RequesterName],[Witnesses],
             [DocumentNo],[RevisionNo],[OrganizationID],[CreatedBy])
        VALUES
            (@DeptCode,@MinutesDate,@City,@Subject,@Location,@Scope,@ExecutorName,@RequesterName,@Witnesses,
             @DocumentNo,@RevisionNo,@OrganizationID,@CreatedBy);
        DECLARE @NewID INT = CAST(SCOPE_IDENTITY() AS INT);");

            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@DeptCode", deptCode),
                new SqlParameter("@MinutesDate", minutesDate),
                new SqlParameter("@City", city),
                new SqlParameter("@Subject", subject),
                new SqlParameter("@Location", location),
                new SqlParameter("@Scope", NullIfEmpty(scope)),
                new SqlParameter("@ExecutorName", executorName),
                new SqlParameter("@RequesterName", requesterName),
                new SqlParameter("@Witnesses", NullIfEmpty(witnesses)),
                new SqlParameter("@DocumentNo", documentNo),
                new SqlParameter("@RevisionNo", revisionNo),
                new SqlParameter("@OrganizationID", organizationId),
                new SqlParameter("@CreatedBy", employeeId)
            };

            AppendDetailRows(query, parameters, "InspectionMinutesParty", "InspectionMinutesID", "@NewID", parties);
            query.Append(@"
        COMMIT TRAN;
        SELECT @NewID;");

            return Convert.ToInt32(ExecuteScalar(query.ToString(), parameters.ToArray()));
        }

        public int InsertAttendanceList(string deptCode, string location, DateTime attendanceDate, string timeInfo, string activity,
        string documentNo, string revisionNo, DataTable items, int organizationId, int employeeId)
        {
            StringBuilder query = new StringBuilder(@"
        SET XACT_ABORT ON;
        BEGIN TRAN;
        INSERT INTO [LIMSPTQualis].[dbo].[AttendanceList]
            ([DeptCode],[Location],[AttendanceDate],[TimeInfo],[Activity],[DocumentNo],[RevisionNo],[OrganizationID],[CreatedBy])
        VALUES
            (@DeptCode,@Location,@AttendanceDate,@TimeInfo,@Activity,@DocumentNo,@RevisionNo,@OrganizationID,@CreatedBy);
        DECLARE @NewID INT = CAST(SCOPE_IDENTITY() AS INT);");

            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@DeptCode", deptCode),
                new SqlParameter("@Location", location),
                new SqlParameter("@AttendanceDate", attendanceDate),
                new SqlParameter("@TimeInfo", NullIfEmpty(timeInfo)),
                new SqlParameter("@Activity", activity),
                new SqlParameter("@DocumentNo", documentNo),
                new SqlParameter("@RevisionNo", revisionNo),
                new SqlParameter("@OrganizationID", organizationId),
                new SqlParameter("@CreatedBy", employeeId)
            };

            AppendDetailRows(query, parameters, "AttendanceListItem", "AttendanceListID", "@NewID", items);
            query.Append(@"
        COMMIT TRAN;
        SELECT @NewID;");

            return Convert.ToInt32(ExecuteScalar(query.ToString(), parameters.ToArray()));
        }

        public int InsertToolLogBook(string deptCode, string toolName, string inventoryNo, string documentNo, string revisionNo,
        DataTable items, int organizationId, int employeeId)
        {
            StringBuilder query = new StringBuilder(@"
        SET XACT_ABORT ON;
        BEGIN TRAN;
        INSERT INTO [LIMSPTQualis].[dbo].[ToolLogBook]
            ([DeptCode],[ToolName],[InventoryNo],[DocumentNo],[RevisionNo],[OrganizationID],[CreatedBy])
        VALUES
            (@DeptCode,@ToolName,@InventoryNo,@DocumentNo,@RevisionNo,@OrganizationID,@CreatedBy);
        DECLARE @NewID INT = CAST(SCOPE_IDENTITY() AS INT);");

            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@DeptCode", deptCode),
                new SqlParameter("@ToolName", toolName),
                new SqlParameter("@InventoryNo", inventoryNo),
                new SqlParameter("@DocumentNo", documentNo),
                new SqlParameter("@RevisionNo", revisionNo),
                new SqlParameter("@OrganizationID", organizationId),
                new SqlParameter("@CreatedBy", employeeId)
            };

            AppendDetailRows(query, parameters, "ToolLogBookItem", "ToolLogBookID", "@NewID", items);
            query.Append(@"
        COMMIT TRAN;
        SELECT @NewID;");

            return Convert.ToInt32(ExecuteScalar(query.ToString(), parameters.ToArray()));
        }

        public int InsertInspectionChecklist(string deptCode, string clientName, string bookingFormNo, string spkNo, DateTime checklistDate,
        string verifierName, string documentNo, string revisionNo, DataTable items, int organizationId, int employeeId)
        {
            StringBuilder query = new StringBuilder(@"
        SET XACT_ABORT ON;
        BEGIN TRAN;
        INSERT INTO [LIMSPTQualis].[dbo].[InspectionChecklist]
            ([DeptCode],[ClientName],[BookingFormNo],[SPKNo],[ChecklistDate],[VerifierName],[DocumentNo],[RevisionNo],[OrganizationID],[CreatedBy])
        VALUES
            (@DeptCode,@ClientName,@BookingFormNo,@SPKNo,@ChecklistDate,@VerifierName,@DocumentNo,@RevisionNo,@OrganizationID,@CreatedBy);
        DECLARE @NewID INT = CAST(SCOPE_IDENTITY() AS INT);");

            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@DeptCode", deptCode),
                new SqlParameter("@ClientName", clientName),
                new SqlParameter("@BookingFormNo", NullIfEmpty(bookingFormNo)),
                new SqlParameter("@SPKNo", spkNo),
                new SqlParameter("@ChecklistDate", checklistDate),
                new SqlParameter("@VerifierName", NullIfEmpty(verifierName)),
                new SqlParameter("@DocumentNo", documentNo),
                new SqlParameter("@RevisionNo", revisionNo),
                new SqlParameter("@OrganizationID", organizationId),
                new SqlParameter("@CreatedBy", employeeId)
            };

            AppendDetailRows(query, parameters, "InspectionChecklistItem", "InspectionChecklistID", "@NewID", items);
            query.Append(@"
        COMMIT TRAN;
        SELECT @NewID;");

            return Convert.ToInt32(ExecuteScalar(query.ToString(), parameters.ToArray()));
        }

        public int InsertImpartialityStatement(string deptCode, string fullName, string departmentName, string assignmentNo,
        DateTime statementDate, string roles, string otherRole, string signName, string documentNo, string revisionNo,
        int organizationId, int employeeId)
        {
            string query = @"
        INSERT INTO [LIMSPTQualis].[dbo].[ImpartialityStatement]
            ([DeptCode],[FullName],[DepartmentName],[AssignmentNo],[StatementDate],[Roles],[OtherRole],[SignName],
             [DocumentNo],[RevisionNo],[OrganizationID],[CreatedBy])
        VALUES
            (@DeptCode,@FullName,@DepartmentName,@AssignmentNo,@StatementDate,@Roles,@OtherRole,@SignName,
             @DocumentNo,@RevisionNo,@OrganizationID,@CreatedBy);
        SELECT CAST(SCOPE_IDENTITY() AS INT);";

            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@DeptCode", deptCode),
        new SqlParameter("@FullName", fullName),
        new SqlParameter("@DepartmentName", departmentName),
        new SqlParameter("@AssignmentNo", assignmentNo),
        new SqlParameter("@StatementDate", statementDate),
        new SqlParameter("@Roles", roles),
        new SqlParameter("@OtherRole", string.IsNullOrWhiteSpace(otherRole) ? (object)DBNull.Value : otherRole),
        new SqlParameter("@SignName", string.IsNullOrWhiteSpace(signName) ? (object)DBNull.Value : signName),
        new SqlParameter("@DocumentNo", documentNo),
        new SqlParameter("@RevisionNo", revisionNo),
        new SqlParameter("@OrganizationID", organizationId),
        new SqlParameter("@CreatedBy", employeeId)
            };

            return Convert.ToInt32(ExecuteScalar(query, parameters));
        }
    }
}
