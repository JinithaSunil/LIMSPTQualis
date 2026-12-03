using DocumentFormat.OpenXml.Bibliography;
using Dapper;
using LIMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace LIMS.DAL
{
    public class LSSM_S2_AuditAssignmentDAL
    {
        string cs = ConfigurationManager.ConnectionStrings["CM"].ConnectionString;

        public DataTable GetStage1ReportDetails(int reportID)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand("sp_LSSM_S2_GetStage1ReportDetails", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@ReportID", reportID);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    da.Fill(dt);
                }
            }

            return dt;
        }

        public DataTable GetAuditors()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd =
                    new SqlCommand("sp_LSSM_GetAuditors", con);

                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da =
                    new SqlDataAdapter(cmd);

                da.Fill(dt);
            }

            return dt;
        }

        public string GenerateAssignmentNo()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd =
                    new SqlCommand("sp_LSSM_S2_GenerateAssignmentNo", con);

                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                return Convert.ToString(cmd.ExecuteScalar());
            }
        }

        public DataTable GetStage1Reports()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "sp_LSSM_S2_GetStage1Reports", con);

                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                da.Fill(dt);
            }

            return dt;
        }

        public int Save(LSSM_S2_AuditAssignment_Class obj)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd =
                    new SqlCommand("sp_LSSM_S2_SaveAssignment", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AssignmentID", obj.AssignmentID);
                cmd.Parameters.AddWithValue("@AssignmentNo", obj.AssignmentNo);
                cmd.Parameters.AddWithValue("@Stage1ReportID", obj.Stage1ReportID);
                cmd.Parameters.AddWithValue("@AssignmentDate", obj.AssignmentDate);
                cmd.Parameters.AddWithValue("@AuditStartDate", obj.AuditStartDate);
                cmd.Parameters.AddWithValue("@AuditEndDate", obj.AuditEndDate);
                cmd.Parameters.AddWithValue("@AuditLocation", obj.AuditLocation);
                cmd.Parameters.AddWithValue("@CompanyName", obj.CompanyName);
                cmd.Parameters.AddWithValue("@CompanyAddress", obj.CompanyAddress);
                cmd.Parameters.AddWithValue("@Telephone", obj.Telephone);
                cmd.Parameters.AddWithValue("@ContactPerson", obj.ContactPerson);
                cmd.Parameters.AddWithValue("@CertificationScope", obj.CertificationScope);
                cmd.Parameters.AddWithValue("@StandardCode", obj.StandardCode);
                cmd.Parameters.AddWithValue("@CertificationType", obj.CertificationType);
                cmd.Parameters.AddWithValue("@Instructions", obj.Instructions);
                cmd.Parameters.AddWithValue("@Status", obj.Status);
                cmd.Parameters.AddWithValue("@CreatedBy", obj.CreatedBy);

                con.Open();

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void SaveMember(int assignmentID, string role, int employeeID)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd =
                    new SqlCommand("sp_LSSM_S2_SaveAssignmentMember", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AssignmentID", assignmentID);
                cmd.Parameters.AddWithValue("@Role", role);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeID);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }

        public string GenerateAssignmentLetter(int assignmentID)
        {
            DataSet ds = LoadAssignmentLetter(assignmentID);

            LSSM_S2_AuditAssignmentGenerator gen =
                new LSSM_S2_AuditAssignmentGenerator();

            return gen.Generate(ds);
        }

        public DataSet LoadAssignmentLetter(int assignmentID)
        {
            DataSet ds = new DataSet();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd =
                    new SqlCommand("sp_LSSM_S2_LoadAssignmentLetter", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AssignmentID", assignmentID);

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                da.Fill(ds);
            }

            return ds;
        }







        public List<LSSM_S1_AuditAssignment_class> LSSM_PlanTeamAssignmentLetter(int assignmentId)
        {
            using (var con = new SqlConnection(cs))
            {
                return con.Query<LSSM_S1_AuditAssignment_class>("dbo.LSSM_S2_AuditAssignment_GetByAssignmentID",
                    new { AssignmentID = assignmentId },
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }

        public List<LSSM_S1_AuditAssignment_class> GetAll()
        {
            using (var con = new SqlConnection(cs))
            {
                return con.Query<LSSM_S1_AuditAssignment_class>("dbo.LSSM_S2_AuditAssignment_GetAll",
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }

        public List<LSSM_S1_AuditAssignment_class> GetForDropdown()
        {
            using (var con = new SqlConnection(cs))
            {
                return con.Query<LSSM_S1_AuditAssignment_class>("dbo.LSSM_S2_AuditAssignment_GetForDropdown",
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }

        public List<PanelTeamAssignment> GetForDropdownForPanel()
        {
            using (var con = new SqlConnection(cs))
            {
                return con.Query<PanelTeamAssignment>("dbo.LSSM_S2_AuditAssignmentPanel_GetForDropdown",
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }


        public List<PanelTeamAssignment> GetForDropdownForPanel(int assignmentId)
        {
            using (var con = new SqlConnection(cs))
            {
                return con.Query<PanelTeamAssignment>(
                    "dbo.LSSM_S2_AuditAssignmentPanel_GetForDropdown",
                    new { AssignmentID = assignmentId },   // <-- pass the parameter
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }

        public List<PanelTeamAssignment> GetForDropdownForPanelMeeting()
        {
            using (var con = new SqlConnection(cs))
            {
                return con.Query<PanelTeamAssignment>("dbo.LSSM_S2_AuditAssignmentPanelMeeting_GetForDropdown",
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }

        public List<PanelTeamAssignment> LSSM_PlanTeamAssignment(int assignmentId)
        {
            using (var con = new SqlConnection(cs))
            {                
                //return con.Query<LSSM_S1_AuditAssignment_class>("dbo.LSSM_S2_AuditAssignment_GetByAssignmentID",
                return con.Query<PanelTeamAssignment>("usp_GetPanelTeamAssignmentByAssignmentID",
                new { AssignmentID = assignmentId },
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }

        public List<PanelTeamAssignmentMember> LSSM_PanelTeamAssignmentMemberListAll(int assignmentId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"SELECT * FROM LSSM_PanelTeamAssignmentMember WHERE  AssignmentID = @AssignmentID ORDER BY SequenceNo;";

                var parameters = new { AssignmentID = assignmentId };

                return con.Query<PanelTeamAssignmentMember>(query, parameters).ToList();
            }
        }

        public List<RoleNameData> AllRoleNameDisplay()
        {
            List<RoleNameData> items = new List<RoleNameData>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT * FROM Roles";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    /* cmd.Parameters.AddWithValue("@IsActive", 1); */
                    con.Open();
                    using (SqlDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            items.Add(new RoleNameData
                            {
                                RoleId = Convert.ToInt32(sdr["RoleID"]),
                                RoleName = sdr["RoleName"].ToString(),
                            });
                        }
                    }
                }
            }
            return items;
        }

        public List<EmployeeUserDetail_Class> GetEmployeeDetailsListShow(int? employeeDepartmentId, int? roleId)
        {
            using (var con = new SqlConnection(cs))
            {
                string query = @"SELECT e.ID, e.EmployeeID, e.EmployeeName, e.Email, ed.EmployeeDepartmentName, u.UserName, u.RoleID, r.RoleName, 
                                        e.DesignationID, d.DesignationName, dep.DepartmentID, dep.DepartmentName 
                                 FROM Employees e
                                 INNER JOIN Users u ON u.employeeID = e.ID
                                 INNER JOIN EmployeeDepartment ed ON ed.EmployeeDepartmentID = e.DepartmentID
                                 INNER JOIN Roles r ON r.RoleID = u.RoleID
                                 INNER JOIN designation d ON d.DesignationID = e.DesignationID
                                 INNER JOIN Department dep ON dep.DepartmentID = ed.DepartmentID
                                 WHERE (@RoleID IS NULL OR u.RoleID = @RoleID)
                                   AND (@EmployeeDepartmentID IS NULL OR ed.EmployeeDepartmentID = @EmployeeDepartmentID)";

                return con.Query<EmployeeUserDetail_Class>(query, new
                {
                    EmployeeDepartmentID = employeeDepartmentId,
                    RoleID = roleId
                }).ToList();
            }
        }

        public List<LSSM_S1_AuditAssignment_class> LSSM_PlanTeamAssignmentLetter()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"SELECT * FROM LSSM_S2_AuditAssignment ORDER BY AssignmentID DESC";

                return con.Query<LSSM_S1_AuditAssignment_class>(query).ToList();
            }
        }

        public List<LSSM_AuditAssignmentMemberAuditPlan> LSSM_PlanTeamAssignmentEmployeeLetter(int AssignmentId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"SELECT * FROM LSSM_S2_AuditPlan ap
                                 INNER JOIN LSSM_S2_AuditAssignment aas ON aas.AssignmentID = ap.AssignmentID
                                 INNER JOIN LSSM_S2_AuditAssignmentMember aasm ON aasm.AssignmentID = ap.AssignmentID
                                 WHERE ap.AssignmentID = @AssignmentID";

                var parameters = new
                {
                    AssignmentID = AssignmentId
                };

                return con.Query<LSSM_AuditAssignmentMemberAuditPlan>(query, parameters).ToList();
            }
        }

        public PanelTeamAssignment GetPanelTeamAssignmentByAssignmentId(int assignmentId)
        {
            const string sql = @" SELECT TOP 1 * FROM LSSM_PanelTeamAssignment WHERE AssignmentID = @AssignmentID AND PanelTeamIsDeleted = 0 ORDER BY PanelTeamAssignmentID DESC;";

            using (var con = new SqlConnection(cs))
                return con.QueryFirstOrDefault<PanelTeamAssignment>(sql, new { AssignmentID = assignmentId });
        }




        public int InsertMember(PanelTeamAssignmentMember member)
        {
            const string sql = @"INSERT INTO LSSM_PanelTeamAssignmentMember (AssignmentID, EmployeeID, EmployeeName, TeamRole, SequenceNo, CreatedDate)
                                        VALUES (@AssignmentID, @EmployeeID, @EmployeeName, @TeamRole, @SequenceNo, @CreatedDate);

                                        SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (var conn = new SqlConnection(cs))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@AssignmentID", SqlDbType.Int).Value = member.AssignmentID;
                cmd.Parameters.Add("@EmployeeID", SqlDbType.NVarChar, 50).Value = (object)member.EmployeeID ?? DBNull.Value;
                cmd.Parameters.Add("@EmployeeName", SqlDbType.NVarChar, 100).Value = (object)member.EmployeeName ?? DBNull.Value;
                cmd.Parameters.Add("@TeamRole", SqlDbType.NVarChar, 100).Value = (object)member.TeamRole ?? DBNull.Value;
                cmd.Parameters.Add("@SequenceNo", SqlDbType.Int).Value = member.SequenceNo;
                cmd.Parameters.Add("@CreatedDate", SqlDbType.DateTime).Value =
                    member.CreatedDate == default(DateTime) ? DateTime.Now : member.CreatedDate;

                conn.Open();
                object result = cmd.ExecuteScalar();
                return (result != null && result != DBNull.Value)
                    ? Convert.ToInt32(result)
                    : 0;
            }
        }

        public int GetNextSequenceNo(int assignmentId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"SELECT ISNULL(MAX(SequenceNo), 0) + 1 FROM LSSM_PanelTeamAssignmentMember WHERE AssignmentID = @AssignmentID;";

                var parameters = new { AssignmentID = assignmentId };

                return con.QueryFirstOrDefault<int>(query, parameters);
            }
        }

        public int DeleteMember(int panelTeamAssignmentMemberId)
        {
            const string sql = @"DELETE FROM LSSM_PanelTeamAssignmentMember WHERE PanelTeamAssignmentMemberID = @MemberID;";

            using (SqlConnection con = new SqlConnection(cs))
            {
                return con.Execute(sql, new { MemberID = panelTeamAssignmentMemberId });
            }
        }

        public int InsertPanelTeamAssignment(PanelTeamAssignment a)
        {
            const string sql = @"INSERT INTO LSSM_PanelTeamAssignment
                                    (AssignmentID, PanelTeamAssignmentNo, PanelTeamLetterNo, PanelTeamAuditStage, PanelTeamAssignmentDate,
                                     PanelTeamCompanyName, PanelTeamCompanyAddress, PanelTeamTelephone,PanelTeamApplicationID,PanelTeamLetterSubject,
                                     PanelTeamCertificationScope, PanelTeamStandardCode, PanelTeamCertificationType, PanelTeamStatusId,
                                     PanelTeamStatus, PanelTeamCreatedBy, PanelTeamCreatedOn, PanelTeamIsDeleted, CreatedByEmployeeName)
                                    VALUES
                                    (@AssignmentID, @PanelTeamAssignmentNo, @PanelTeamLetterNo, @PanelTeamAuditStage, @PanelTeamAssignmentDate,
                                     @PanelTeamCompanyName, @PanelTeamCompanyAddress, @PanelTeamTelephone, @PanelTeamApplicationID,@PanelTeamLetterSubject,
                                     @PanelTeamCertificationScope, @PanelTeamStandardCode, @PanelTeamCertificationType, @PanelTeamStatusId,
                                     @PanelTeamStatus, @PanelTeamCreatedBy, GETDATE(), 0, @CreatedByEmployeeName);

                                 SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (var con = new SqlConnection(cs))
                return con.QueryFirstOrDefault<int>(sql, a);
        }

        public int UpdatePanelTeamAssignment(PanelTeamAssignment a)
        {
            const string sql = @"UPDATE LSSM_PanelTeamAssignment
                                   SET PanelTeamAssignmentNo       = @PanelTeamAssignmentNo,
                                       PanelTeamLetterNo = @PanelTeamLetterNo,
                                       PanelTeamLetterSubject = @PanelTeamLetterSubject,
                                       PanelTeamAuditStage = @PanelTeamAuditStage,
                                       PanelTeamAssignmentDate     = @PanelTeamAssignmentDate,
                                       PanelTeamCompanyName        = @PanelTeamCompanyName,
                                       PanelTeamCompanyAddress     = @PanelTeamCompanyAddress,
                                       PanelTeamTelephone          = @PanelTeamTelephone,
                                       PanelTeamCertificationScope = @PanelTeamCertificationScope,
                                       PanelTeamStandardCode       = @PanelTeamStandardCode,
                                       PanelTeamCertificationType  = @PanelTeamCertificationType,
                                       PanelTeamModifiedBy         = @PanelTeamModifiedBy,
                                       PanelTeamModifiedOn         = GETDATE(),
                                       PanelTeamCreatedBy          = @PanelTeamCreatedBy,
                                       PanelTeamStatusId           = @PanelTeamStatusId,
                                       PanelTeamStatus             = @PanelTeamStatus,
                                       CreatedByEmployeeName       = @CreatedByEmployeeName
                                 WHERE PanelTeamAssignmentID       = @PanelTeamAssignmentID;";

            using (var con = new SqlConnection(cs))
                return con.Execute(sql, a);
        }

        public int UpdatePanelTeamMeetingMinutes(PanelTeamAssignment a)
        {
            const string sql = @"UPDATE LSSM_PanelTeamAssignment
                                    SET PanelTeamLeadAuditorNames            = @PanelTeamLeadAuditorNames,
                                        PanelTeamAuditorNames                = @PanelTeamAuditorNames,
                                        PanelTeamTechnicalExpertNames        = @PanelTeamTechnicalExpertNames,
                                        PanelTeamMeetingMinutesDate          = @PanelTeamMeetingMinutesDate,
                                        PanelTeamMeetingNumber               = @PanelTeamMeetingNumber,
                                        PanelTeamMeetingDate                 = @PanelTeamMeetingDate,
                                        PanelTeamDocumentsReview             = @PanelTeamDocumentsReview,
                                        PanelTeamManagementSystemEvaluation  = @PanelTeamManagementSystemEvaluation,
                                        PanelTeamAuditVerificationEvaluation = @PanelTeamAuditVerificationEvaluation,
                                        PanelTeamCertificateVerification     = @PanelTeamCertificateVerification,
                                        PanelTeamDecisionRemarks             = @PanelTeamDecisionRemarks,
                                        PanelTeamModifiedBy                  = @PanelTeamModifiedBy,
                                        PanelTeamModifiedOn                  = GETDATE(),
                                        PanelTeamAuditStartDate              = @PanelTeamAuditStartDate,
                                        PanelTeamAuditEndDate                = @PanelTeamAuditEndDate,
                                        PanelTeamStatusId                    = @PanelTeamStatusId, 
                                        PanelTeamStatus                      = @PanelTeamStatus
                                  WHERE AssignmentID = @AssignmentID AND PanelTeamIsDeleted = 0";

            using (var con = new SqlConnection(cs))
                return con.Execute(sql, a);
        }

        public List<PanelTeamAssignment> LSSM_PlanTeamAssignmentData(int AssignmentId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"SELECT * FROM LSSM_S2_AuditPlan ap
                                 INNER JOIN LSSM_PanelTeamAssignment aas ON aas.AssignmentID = ap.AssignmentID
                                 INNER JOIN LSSM_PanelTeamAssignmentMember aasm ON aasm.AssignmentID = ap.AssignmentID
                                 WHERE ap.AssignmentID = @AssignmentID";

                var parameters = new
                {
                    AssignmentID = AssignmentId
                };

                return con.Query<PanelTeamAssignment>(query, parameters).ToList();
            }
        }



        public List<ApplicationModel> LSSM_ApplicationList(int applicationId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"SELECT * FROM LSSM_Application la
                                  INNER JOIN LSSM_ApplicationTransfer lat ON lat.ApplicationID = la.ApplicationID
                                  INNER JOIN LSSM_CooperationAgreement lca ON lca.ApplicationID = la.ApplicationID
                                 WHERE la.ApplicationID = @ApplicationID;";

                var parameters = new { ApplicationID = applicationId };

                return con.Query<ApplicationModel>(query, parameters).ToList();
            }
        }










        public int InsertCertificateIssuance(CertificateIssuance c)
        {
            const string sql = @"
                INSERT INTO dbo.CertificateIssuance
                (
                    ApplicationId, ApplicationNumber, CertificateNumber,
                    CertificateIssueDate, CertificateValidFrom, CertificateValidTo,
                    ComapanyName, OfficeAddress, FactoryAddress,
                    IntegratedStandards, ScopeOfActivities, SectorCode,
                    CertificateCertificateSince, CertificateStatus, CertificationManager,
                    DigitalSignatureImage, QRCode1, QRCode2, CertificateNotes,
                    CreatedDateTime, UpdatedDateTime,
                    CreatedEmployeeId, ApprovedEmployeeId, StatusId, IsEmailSend
                )
                VALUES
                (
                    @ApplicationId, @ApplicationNumber, @CertificateNumber,
                    @CertificateIssueDate, @CertificateValidFrom, @CertificateValidTo,
                    @ComapanyName, @OfficeAddress, @FactoryAddress,
                    @IntegratedStandards, @ScopeOfActivities, @SectorCode,
                    @CertificateCertificateSince, @CertificateStatus, @CertificationManager,
                    @DigitalSignatureImage, @QRCode1, @QRCode2, @CertificateNotes,
                    @CreatedDateTime, @UpdatedDateTime,
                    @CreatedEmployeeId, @ApprovedEmployeeId, @StatusId, @IsEmailSend
                );

                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (var con = new SqlConnection(cs))
                return con.QueryFirstOrDefault<int>(sql, c);
        }

        // ---------- UPDATE ----------
        public int UpdateCertificateIssuance(CertificateIssuance c)
        {
            const string sql = @"UPDATE dbo.CertificateIssuance
                                   SET ApplicationId                = @ApplicationId,
                                       ApplicationNumber            = @ApplicationNumber,
                                       CertificateNumber            = @CertificateNumber,
                                       CertificateIssueDate         = @CertificateIssueDate,
                                       CertificateValidFrom         = @CertificateValidFrom,
                                       CertificateValidTo           = @CertificateValidTo,
                                       ComapanyName                 = @ComapanyName,
                                       OfficeAddress                = @OfficeAddress,
                                       FactoryAddress               = @FactoryAddress,
                                       IntegratedStandards          = @IntegratedStandards,
                                       ScopeOfActivities            = @ScopeOfActivities,
                                       SectorCode                   = @SectorCode,
                                       CertificateCertificateSince  = @CertificateCertificateSince,
                                       CertificateStatus            = @CertificateStatus,
                                       CertificationManager         = @CertificationManager,
                                       DigitalSignatureImage        = @DigitalSignatureImage,
                                       QRCode1                      = @QRCode1,
                                       QRCode2                      = @QRCode2,
                                       CertificateNotes             = @CertificateNotes,
                                       UpdatedDateTime              = @UpdatedDateTime,
                                       CreatedEmployeeId            = @CreatedEmployeeId,
                                       ApprovedEmployeeId           = @ApprovedEmployeeId,
                                       StatusId                     = @StatusId,
                                       IsEmailSend                  = @IsEmailSend
                                 WHERE CertificateIssuanceID = @CertificateIssuanceID;";

            using (var con = new SqlConnection(cs))
                return con.Execute(sql, c);
        }


        // ---------- GET BY APPLICATION ID ----------
        public CertificateIssuance GetCertificateByApplicationId(int applicationId)
        {
            /* const string sql = @"SELECT TOP 1 * FROM dbo.CertificateIssuance WHERE ApplicationId = @ApplicationId ORDER BY CertificateIssuanceID DESC;"; */
            const string sql = @"SELECT * FROM CertificateIssuance ci
                                 INNER JOIN Employees e ON e.EmployeeID = CI.CreatedEmployeeId
                                 WHERE ApplicationId = @ApplicationId";

            using (var con = new SqlConnection(cs))
                return con.QueryFirstOrDefault<CertificateIssuance>(sql, new { ApplicationId = applicationId });
        }
    }
}