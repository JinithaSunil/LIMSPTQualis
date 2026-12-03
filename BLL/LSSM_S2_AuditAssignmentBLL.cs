using LIMS.DAL;
using LIMS.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace LIMS.BLL
{
    public class LSSM_S2_AuditAssignmentBLL
    {
        LSSM_S2_AuditAssignmentDAL objDAL = new LSSM_S2_AuditAssignmentDAL();

        #region Stage-I Reports

        public DataTable GetStage1Reports()
        {
            return objDAL.GetStage1Reports();
        }

        public DataTable GetStage1ReportDetails(int reportID)
        {
            return objDAL.GetStage1ReportDetails(reportID);
        }

        #endregion

        #region Employees

        public DataTable GetAuditors()
        {
            return objDAL.GetAuditors();
        }

        #endregion

        #region Assignment Number

        public string GenerateAssignmentNo()
        {
            return objDAL.GenerateAssignmentNo();
        }

        #endregion

        #region Save Assignment

        public int Save(LSSM_S2_AuditAssignment_Class obj)
        {
            return objDAL.Save(obj);
        }

        public void SaveMember(int assignmentID, string role, int employeeID)
        {
            objDAL.SaveMember(assignmentID, role, employeeID);
        }

        #endregion

        #region Report

        public string GenerateAssignmentLetter(int assignmentID)
        {
            return objDAL.GenerateAssignmentLetter(assignmentID);
        }

        #endregion







        /// <summary>Fetch a single assignment. Returns null if not found.</summary>
        public LSSM_S1_AuditAssignment_class GetAssignmentById(int assignmentId)
        {
            if (assignmentId <= 0) return null;

            var list = objDAL.LSSM_PlanTeamAssignmentLetter(assignmentId);
            return (list != null && list.Count > 0) ? list[0] : null;
        }

        public PanelTeamAssignment GetAssignmentDataById(int assignmentId)
        {
            if (assignmentId <= 0) return null;

            var list = objDAL.LSSM_PlanTeamAssignment(assignmentId);
            return (list != null && list.Count > 0) ? list[0] : null;
        }

        /// <summary>Fetch every assignment. Never returns null.</summary>
        public List<LSSM_S1_AuditAssignment_class> GetAllAssignments()
        {
            return objDAL.GetAll() ?? new List<LSSM_S1_AuditAssignment_class>();
        }

        /// <summary>Fetch dropdown items. Never returns null.</summary>
        public List<LSSM_S1_AuditAssignment_class> GetAssignmentsForDropdown()
        {
            return objDAL.GetForDropdown() ?? new List<LSSM_S1_AuditAssignment_class>();
        }

        public List<PanelTeamAssignment> GetAssignmentsPanelForDropdown()
        {
            return objDAL.GetForDropdownForPanel() ?? new List<PanelTeamAssignment>();
        }

        public List<PanelTeamAssignment> GetAssignmentsPanelForDropdown(int assignmentId)
        {
            return objDAL.GetForDropdownForPanel(assignmentId) ?? new List<PanelTeamAssignment>();
        }

        public List<PanelTeamAssignment> GetAssignmentsPanelMeetingForDropdown()
        {
            return objDAL.GetForDropdownForPanelMeeting() ?? new List<PanelTeamAssignment>();
        }


        public List<PanelTeamAssignmentMember> LSSM_PanelTeamAssignmentMemberList(int assignmentId)
        {
            return objDAL.LSSM_PanelTeamAssignmentMemberListAll(assignmentId)
                   ?? new List<PanelTeamAssignmentMember>();
        }


        public List<RoleNameData> AllRoleNameDisplay()
        {
            return objDAL.AllRoleNameDisplay() ?? new List<RoleNameData>();
        }

        public List<EmployeeUserDetail_Class> GetEmployeeDetailsListShow(int? employeeDepartmentId, int? roleId)
        {
            return objDAL.GetEmployeeDetailsListShow(employeeDepartmentId, roleId);
        }

        public List<LSSM_S1_AuditAssignment_class> LSSM_PlanTeamAssignmentLetter()
        {
            return objDAL.LSSM_PlanTeamAssignmentLetter();
        }

        public List<LSSM_AuditAssignmentMemberAuditPlan> LSSM_PlanTeamAssignmentEmployeeLetter(int AssignmentId)
        {
            return objDAL.LSSM_PlanTeamAssignmentEmployeeLetter(AssignmentId);
        }

        public PanelTeamAssignment GetPanelTeamAssignmentByAssignmentId(int assignmentId)
        {
            return objDAL.GetPanelTeamAssignmentByAssignmentId(assignmentId);
        }

        public int InsertMember(PanelTeamAssignmentMember member)
        {
            return objDAL.InsertMember(member);
        }

        public int GetNextSequenceNo(int assignmentId)
        {
            return objDAL.GetNextSequenceNo(assignmentId);
        }

        public int DeleteMember(int panelTeamAssignmentMemberId)
        {
            return objDAL.DeleteMember(panelTeamAssignmentMemberId);
        }

        public int InsertPanelTeamAssignment(PanelTeamAssignment a)
        {
            return objDAL.InsertPanelTeamAssignment(a);
        }

        public int UpdatePanelTeamAssignment(PanelTeamAssignment a)
        {
            return objDAL.UpdatePanelTeamAssignment(a);
        }

        public int UpdatePanelTeamMeetingMinutes(PanelTeamAssignment a)
        {
            return objDAL.UpdatePanelTeamMeetingMinutes(a);
        }

        public List<PanelTeamAssignment> LSSM_PlanTeamAssignmentData(int AssignmentId)
        {
            return objDAL.LSSM_PlanTeamAssignmentData(AssignmentId);
        }



        public List<ApplicationModel> LSSM_ApplicationList(int applicationId)
        {
            return objDAL.LSSM_ApplicationList(applicationId);
        }

        public int InsertCertificateIssuance(CertificateIssuance c)
        {
            return objDAL.InsertCertificateIssuance(c);
        }

        public int UpdateCertificateIssuance(CertificateIssuance c)
        {
            return objDAL.UpdateCertificateIssuance(c);
        }

        public CertificateIssuance GetCertificateByApplicationId(int applicationId)
        {
            return objDAL.GetCertificateByApplicationId(applicationId);
        }



    }
}