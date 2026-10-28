<%@ Page Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSSM_Application.aspx.cs" Inherits="LIMS.LSSM_Application" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .wizard-content {
            min-height: 700px; /* Adjust as needed */
        }

        .step-card {
            min-height: 650px;
        }

        #wizardTabs .nav-link {
            color: #6c757d;
            border-radius: 6px;
            padding: 10px 15px;
            transition: all .3s;
        }

            #wizardTabs .nav-link.active {
                background: #696cff;
                color: #fff !important;
                font-weight: 600;
            }

            #wizardTabs .nav-link.completed {
                background: #28c76f;
                color: #fff !important;
            }

        .wizard-step {
            min-height: 500px;
        }

        .step-indicator {
            display: flex;
            justify-content: space-between;
            margin-bottom: 25px;
        }

        .step-item {
            flex: 1;
            text-align: center;
            position: relative;
        }

            .step-item .circle {
                width: 40px;
                height: 40px;
                border-radius: 50%;
                background: #e9ecef;
                line-height: 40px;
                margin: auto;
                font-weight: bold;
            }

            .step-item.active .circle {
                background: #696cff;
                color: #fff;
            }

            .step-item.completed .circle {
                background: #28c76f;
                color: #fff;
            }

        .step-title {
            margin-top: 8px;
            font-size: 14px;
            font-weight: 600;
        }

        .section-card {
            margin-bottom: 20px;
        }

        .required {
            color: red;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="container-fluid">
        <div class="row">
            <div class="panel panel-primary">
                <div class="panel-heading">
                    <h3 class="panel-title">Certification Application
                    </h3>
                    <small class="text-muted" style="color: white">PT Qualis ERP - Laboratory System & Standards Management (LSSM)
                    </small>
                </div>
                <div class="panel-body">
                    <!-- ===================== Page Header ===================== -->
                    <div class="row">
                        <div class="col-md-4 text-end">

                            <asp:Label ID="lblStatus"
                                runat="server"
                                CssClass="badge bg-label-warning fs-6"
                                Text="Draft"></asp:Label>

                        </div>
                    </div>
                    <!-- ===================== Progress ===================== -->
                    <div class="row">
                        <div class="col-md-12">
                            <div class="card shadow-sm mb-4">

                                <div class="card-body">

                                    <div class="d-flex justify-content-between align-items-center mb-2">

                                        <span class="fw-semibold">Progress

                                        </span>

                                        <span>

                                            <asp:Label ID="lblProgress"
                                                runat="server"
                                                Text="10%">
                                            </asp:Label>

                                        </span>

                                    </div>

                                    <div class="progress" style="height: 8px;">

                                        <div id="wizardProgress"
                                            runat="server"
                                            class="progress-bar progress-bar-striped progress-bar-animated bg-primary"
                                            role="progressbar"
                                            style="width: 10%;">
                                        </div>

                                    </div>

                                </div>

                            </div>
                        </div>
                    </div>
                    <!-- ===================== Wizard Steps ===================== -->
                    <div class="row">
                        <div class="col-md-12">
                            <div class="card">

                                <div class="card-body p-2">

                                    <ul class="nav nav-pills nav-justified"
                                        id="wizardTabs"
                                        role="tablist">

                                        <li class="nav-item">

                                            <a class="nav-link active"
                                                id="tabGeneral" runat="server"
                                                href="javascript:void(0);">

                                                <i class="bx bx-building-house d-block fs-4"></i>

                                                <small>General</small>

                                            </a>

                                        </li>

                                        <li class="nav-item">

                                            <a class="nav-link"
                                                id="tabCertification" runat="server"
                                                href="javascript:void(0);">

                                                <i class="bx bx-certification d-block fs-4"></i>

                                                <small>Certification</small>

                                            </a>

                                        </li>

                                        <li class="nav-item">

                                            <a class="nav-link"
                                                id="tabOrganization" runat="server"
                                                href="javascript:void(0);">

                                                <i class="bx bx-group d-block fs-4"></i>

                                                <small>Organization</small>

                                            </a>

                                        </li>

                                        <li class="nav-item">

                                            <a class="nav-link"
                                                id="tabMultiSite" runat="server"
                                                href="javascript:void(0);">

                                                <i class="bx bx-map d-block fs-4"></i>

                                                <small>Multi Site</small>

                                            </a>

                                        </li>

                                        <li class="nav-item">

                                            <a class="nav-link"
                                                id="tabDocuments" runat="server"
                                                href="javascript:void(0);">

                                                <i class="bx bx-folder-open d-block fs-4"></i>

                                                <small>Documents</small>

                                            </a>

                                        </li>

                                        <li class="nav-item">

                                            <a class="nav-link"
                                                id="tabISO45001" runat="server"
                                                href="javascript:void(0);">

                                                <i class="bx bx-shield-quarter d-block fs-4"></i>

                                                <small>ISO 45001</small>

                                            </a>

                                        </li>

                                        <li class="nav-item">

                                            <a class="nav-link"
                                                id="tabISO14001" runat="server"
                                                href="javascript:void(0);">

                                                <i class="bx bx-leaf d-block fs-4"></i>

                                                <small>ISO 14001</small>

                                            </a>

                                        </li>

                                        <li class="nav-item">

                                            <a class="nav-link"
                                                id="tabTransfer" runat="server"
                                                href="javascript:void(0);">

                                                <i class="bx bx-transfer d-block fs-4"></i>

                                                <small>Transfer</small>

                                            </a>

                                        </li>

                                        <li class="nav-item">

                                            <a class="nav-link"
                                                id="tabDeclaration" runat="server"
                                                href="javascript:void(0);">

                                                <i class="bx bx-edit d-block fs-4"></i>

                                                <small>Declaration</small>

                                            </a>

                                        </li>

                                        <li class="nav-item">

                                            <a class="nav-link"
                                                id="tabReview" runat="server"
                                                href="javascript:void(0);">

                                                <i class="bx bx-check-circle d-block fs-4"></i>

                                                <small>Review</small>

                                            </a>

                                        </li>

                                    </ul>

                                </div>

                            </div>
                        </div>
                    </div>
                    <br />

                    <!-- ===================== Wizard Content ===================== -->
                    <div class="row">
                        <div class="card shadow-sm">
                            <div class="card-body wizard-content">
                                <asp:MultiView ID="mvWizard"
                                    runat="server"
                                    ActiveViewIndex="0">

                                    <asp:View ID="vwGeneral" runat="server">

                                        <!-- ========================= -->
                                        <!-- STEP 1 - GENERAL INFORMATION -->
                                        <!-- ========================= -->

                                        <!-- Application Information -->
                                        <div class="container-fluid">

                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Application Information
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">
                                                        <div class="col-md-3 mb-3">
                                                            <label>Application No</label>

                                                            <asp:TextBox ID="txtApplicationNo"
                                                                runat="server"
                                                                CssClass="form-control"
                                                                ReadOnly="true">
                                                            </asp:TextBox>
                                                            <asp:HiddenField ID="hfApplicationID" runat="server" />
                                                            <asp:HiddenField ID="hdInquiryId" runat="server" />
                                                            <asp:HiddenField ID="hdCustomerMasterID" runat="server" />
                                                        </div>

                                                        <div class="col-md-3 mb-3">

                                                            <label>Application Date</label>

                                                            <asp:TextBox ID="txtApplicationDate"
                                                                runat="server"
                                                                TextMode="Date"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                        <div class="col-md-3 mb-3">

                                                            <label>Status</label>

                                                            <asp:TextBox ID="txtStatus"
                                                                runat="server"
                                                                CssClass="form-control"
                                                                ReadOnly="true"
                                                                Text="Draft">
                                                            </asp:TextBox>

                                                        </div>

                                                        <div class="col-md-3 mb-3">

                                                            <label>Version</label>

                                                            <asp:TextBox ID="txtVersion"
                                                                runat="server"
                                                                CssClass="form-control"
                                                                ReadOnly="true"
                                                                Text="1.0">
                                                            </asp:TextBox>

                                                        </div>

                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <!-- Customer -->
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Customer Information
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">
                                                        <div class="col-md-6 mb-3">

                                                            <label>Customer <span class="text-danger">*</span></label>
                                                            <asp:TextBox ID="txtCustomerName" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>

                                                        </div>

                                                        <div class="col-md-6 mb-3">

                                                            <label>Agreement No</label>
                                                            <asp:DropDownList ID="ddlAgreement" runat="server" CssClass="form-control">
                                                                <asp:ListItem Value="1">Agreement-1</asp:ListItem>
                                                            </asp:DropDownList>

                                                        </div>

                                                        <div class="col-md-6 mb-3">

                                                            <label>Quotation No</label>

                                                            <asp:DropDownList ID="ddlQuotation" runat="server" CssClass="form-control">
                                                                <asp:ListItem Value="1">Quotation-1</asp:ListItem>
                                                            </asp:DropDownList>

                                                        </div>

                                                        <div class="col-md-6 mb-3">

                                                            <label>Contact Person</label>

                                                            <asp:DropDownList
                                                                ID="ddlContactPerson"
                                                                runat="server"
                                                                CssClass="form-control"
                                                                AutoPostBack="true"
                                                                OnSelectedIndexChanged="ddlContactPerson_SelectedIndexChanged">
                                                            </asp:DropDownList>

                                                        </div>

                                                    </div>

                                                </div>

                                            </div>

                                            <div class="row">
                                                <!-- Contact -->
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Contact Details
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <div class="col-md-3 mb-3">

                                                            <label>Designation</label>

                                                            <asp:TextBox
                                                                ID="txtDesignation"
                                                                runat="server"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                        <div class="col-md-3 mb-3">

                                                            <label>Department</label>

                                                            <asp:TextBox
                                                                ID="txtDepartment"
                                                                runat="server"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                        <div class="col-md-3 mb-3">

                                                            <label>Mobile</label>

                                                            <asp:TextBox
                                                                ID="txtMobile"
                                                                runat="server"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                        <div class="col-md-3 mb-3">

                                                            <label>Telephone</label>

                                                            <asp:TextBox
                                                                ID="txtPhone"
                                                                runat="server"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                        <div class="col-md-6 mb-3">

                                                            <label>Email</label>

                                                            <asp:TextBox
                                                                ID="txtEmail"
                                                                runat="server"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                        <div class="col-md-6 mb-3">

                                                            <label>Website</label>

                                                            <asp:TextBox
                                                                ID="txtWebsite"
                                                                runat="server"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                        <div class="col-md-12">

                                                            <label>Head Office Address</label>

                                                            <asp:TextBox
                                                                ID="txtAddress"
                                                                runat="server"
                                                                TextMode="MultiLine"
                                                                Rows="3"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                    </div>

                                                </div>

                                            </div>

                                            <div class="row">
                                                <!-- Organization -->

                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Organization Information
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">
                                                        <div class="col-md-6 mb-3">

                                                            <label>Production Location</label>

                                                            <asp:TextBox
                                                                ID="txtProductionLocation"
                                                                runat="server"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                        <div class="col-md-3 mb-3">

                                                            <label>Organization Area (Sq.m)</label>

                                                            <asp:TextBox
                                                                ID="txtArea"
                                                                runat="server"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                        <div class="col-md-3 mb-3">

                                                            <label>Total Employees</label>

                                                            <asp:TextBox
                                                                ID="txtEmployees"
                                                                runat="server"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                        <div class="col-md-12">

                                                            <label>Business Process Description</label>

                                                            <asp:TextBox
                                                                ID="txtBusinessProcess"
                                                                runat="server"
                                                                TextMode="MultiLine"
                                                                Rows="5"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                    </div>

                                                </div>

                                            </div>
                                            <hr />
                                            <div class="row">
                                                <div class="d-flex justify-content-between">

                                                    <asp:Button
                                                        ID="btnSaveDraft"
                                                        runat="server"
                                                        CssClass="btn btn-outline-secondary"
                                                        Text="Save"
                                                        OnClick="btnGeneralSave_Click" />

                                                    <asp:Button
                                                        ID="btnNext1"
                                                        runat="server"
                                                        CssClass="btn btn-primary"
                                                        Text="Next →"
                                                        OnClick="btnNext1_Click" />

                                                </div>
                                            </div>
                                        </div>
                                    </asp:View>

                                    <asp:View ID="vwCertification" runat="server">

                                        <!-- Step 2 -->

                                        <div class="container-fluid">

                                            <div class="row">
                                                <!-- Certification Standard -->
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Certification Standard
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">
                                                        <div class="col-md-3">

                                                            <asp:CheckBox
                                                                ID="chkISO9001"
                                                                runat="server"
                                                                Text=" ISO 9001 : 2015" />

                                                        </div>

                                                        <div class="col-md-3">

                                                            <asp:CheckBox
                                                                ID="chkISO14001"
                                                                runat="server"
                                                                Text=" ISO 14001 : 2015" />

                                                        </div>

                                                        <div class="col-md-3">

                                                            <asp:CheckBox
                                                                ID="chkISO45001"
                                                                runat="server"
                                                                Text=" ISO 45001 : 2018" />

                                                        </div>

                                                        <div class="col-md-3">

                                                            <asp:CheckBox
                                                                ID="chkIntegrated"
                                                                runat="server"
                                                                Text=" Integrated Management System" />

                                                        </div>

                                                    </div>

                                                </div>

                                            </div>

                                            <div class="row">
                                                <!--Application Type-->
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Application Type
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <asp:RadioButtonList
                                                            ID="rblApplicationType"
                                                            runat="server"
                                                            RepeatDirection="Horizontal">

                                                            <asp:ListItem Text="Initial" Value="Initial" Selected="True" />

                                                            <asp:ListItem Text="Surveillance" Value="Surveillance" />

                                                            <asp:ListItem Text="Recertification" Value="Recertification" />

                                                            <asp:ListItem Text="Transfer" Value="Transfer" />

                                                            <asp:ListItem Text="Extension" Value="Extension" />

                                                            <asp:ListItem Text="Reduction" Value="Reduction" />

                                                        </asp:RadioButtonList>

                                                    </div>

                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Certification Scope
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <div class="col-md-12">

                                                            <label>
                                                                Requested Scope

                                                            </label>

                                                            <asp:TextBox
                                                                ID="txtRequestedScope"
                                                                runat="server"
                                                                CssClass="form-control"
                                                                Rows="5"
                                                                TextMode="MultiLine">

                                                            </asp:TextBox>

                                                        </div>

                                                        <div class="col-md-12 mt-3">

                                                            <label>
                                                                Previous Scope

                                                            </label>

                                                            <asp:TextBox
                                                                ID="txtPreviousScope"
                                                                runat="server"
                                                                CssClass="form-control"
                                                                Rows="5"
                                                                TextMode="MultiLine">

                                                            </asp:TextBox>

                                                        </div>

                                                    </div>

                                                </div>

                                            </div>

                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Integrated Management System
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <div class="col-md-3">

                                                            <asp:CheckBox
                                                                ID="chkIntegratedDocuments"
                                                                runat="server"
                                                                Text="Documentation" />

                                                        </div>

                                                        <div class="col-md-3">

                                                            <asp:CheckBox
                                                                ID="chkIntegratedAudit"
                                                                runat="server"
                                                                Text="Internal Audit" />

                                                        </div>

                                                        <div class="col-md-3">

                                                            <asp:CheckBox
                                                                ID="chkIntegratedMR"
                                                                runat="server"
                                                                Text="Management Review" />

                                                        </div>

                                                        <div class="col-md-3">

                                                            <asp:CheckBox
                                                                ID="chkIntegratedPolicy"
                                                                runat="server"
                                                                Text="Policy & Objectives" />

                                                        </div>

                                                        <div class="col-md-3">

                                                            <asp:CheckBox
                                                                ID="chkIntegratedWI"
                                                                runat="server"
                                                                Text="Work Instructions" />

                                                        </div>

                                                        <div class="col-md-3">

                                                            <asp:CheckBox
                                                                ID="chkIntegratedProcess"
                                                                runat="server"
                                                                Text="Processes" />

                                                        </div>

                                                        <div class="col-md-3">

                                                            <asp:CheckBox
                                                                ID="chkIntegratedImprovement"
                                                                runat="server"
                                                                Text="Improvement" />

                                                        </div>

                                                        <div class="col-md-3">

                                                            <asp:CheckBox
                                                                ID="chkIntegratedResponsibility"
                                                                runat="server"
                                                                Text="Responsibilities" />

                                                        </div>

                                                    </div>

                                                </div>

                                            </div>

                                            <hr />

                                            <div class="row">
                                                <div class="col-md-12">
                                                    <div class="text-end">

                                                        <asp:Button
                                                            ID="btnPrevious2"
                                                            runat="server"
                                                            Text="← Previous"
                                                            CssClass="btn btn-secondary"
                                                            OnClick="btnPrevious2_Click" />

                                                        &nbsp;

                                                                <asp:Button
                                                                    ID="btnSaveDraft2"
                                                                    runat="server"
                                                                    Text="Save"
                                                                    CssClass="btn btn-info"
                                                                    OnClick="btnCertificationSave_Click" />

                                                        &nbsp;

                                                                <asp:Button
                                                                    ID="btnNext2"
                                                                    runat="server"
                                                                    Text="Next →"
                                                                    CssClass="btn btn-primary"
                                                                    OnClick="btnNext2_Click" />

                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </asp:View>

                                    <asp:View ID="vwOrganization" runat="server">
                                        <div class="container-fluid">
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Employee Information
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <div class="col-md-3">
                                                            <label>Total Employees</label>
                                                            <asp:TextBox ID="txtTotalEmployees" runat="server"
                                                                CssClass="form-control"></asp:TextBox>
                                                        </div>

                                                        <div class="col-md-3">
                                                            <label>Management</label>
                                                            <asp:TextBox ID="txtManagement" runat="server"
                                                                CssClass="form-control"></asp:TextBox>
                                                        </div>

                                                        <div class="col-md-3">
                                                            <label>Administration</label>
                                                            <asp:TextBox ID="txtAdministration" runat="server"
                                                                CssClass="form-control"></asp:TextBox>
                                                        </div>

                                                        <div class="col-md-3">
                                                            <label>Operational</label>
                                                            <asp:TextBox ID="txtOperational" runat="server"
                                                                CssClass="form-control"></asp:TextBox>
                                                        </div>

                                                        <div class="col-md-3 mt-3">
                                                            <label>Temporary</label>
                                                            <asp:TextBox ID="txtTemporary" runat="server"
                                                                CssClass="form-control"></asp:TextBox>
                                                        </div>
                                                        <div class="col-md-3 mt-3">
                                                            <label>Temporary</label>
                                                            <asp:TextBox ID="txtNonPermanentEmployees" runat="server"
                                                                CssClass="form-control"></asp:TextBox>
                                                        </div>

                                                        <div class="col-md-3 mt-3">
                                                            <label>Part Time</label>
                                                            <asp:TextBox ID="txtPartTime" runat="server"
                                                                CssClass="form-control"></asp:TextBox>
                                                        </div>

                                                        <div class="col-md-3 mt-3">
                                                            <label>Contract Employees</label>
                                                            <asp:TextBox ID="txtContract" runat="server"
                                                                CssClass="form-control"></asp:TextBox>
                                                        </div>

                                                        <div class="col-md-3 mt-3">
                                                            <label>Sub Contractors</label>
                                                            <asp:TextBox ID="txtSubContractor" runat="server"
                                                                CssClass="form-control"></asp:TextBox>
                                                        </div>

                                                    </div>

                                                </div>

                                            </div>

                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Shift Details
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <div class="col-md-4">

                                                            <label>Shift 1 Employees</label>

                                                            <asp:TextBox
                                                                ID="txtShift1"
                                                                runat="server"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                        <div class="col-md-4">

                                                            <label>Shift 2 Employees</label>

                                                            <asp:TextBox
                                                                ID="txtShift2"
                                                                runat="server"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                        <div class="col-md-4">

                                                            <label>Shift 3 Employees</label>

                                                            <asp:TextBox
                                                                ID="txtShift3"
                                                                runat="server"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>
                                                        <div class="col-md-12">
                                                            <asp:RadioButtonList ID="rblShiftType" runat="server">
                                                                <asp:ListItem Value="ShiftSameWork">Each shift does the same work</asp:ListItem>
                                                                <asp:ListItem Value="ContinuousProcess">Each shift is a job with a continuous process</asp:ListItem>
                                                            </asp:RadioButtonList>
                                                        </div>

                                                        <div class="col-md-12 mt-3">

                                                            <label>
                                                                Shift Description

                                                            </label>

                                                            <asp:TextBox
                                                                ID="txtShiftDescription"
                                                                runat="server"
                                                                Rows="3"
                                                                TextMode="MultiLine"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                    </div>

                                                </div>

                                            </div>
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Organization Structure
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <div class="col-md-4">

                                                            <label>Number of Departments</label>

                                                            <asp:TextBox ID="txtDepartments"
                                                                runat="server"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                        <div class="col-md-4">

                                                            <label>Number of Production Lines</label>

                                                            <asp:TextBox ID="txtProductionLines"
                                                                runat="server"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                        <div class="col-md-4">

                                                            <label>Number of Sites</label>

                                                            <asp:TextBox ID="txtSites"
                                                                runat="server"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                        <div class="col-md-12 mt-3">

                                                            <label>
                                                                Organization Structure Remarks

                                                            </label>

                                                            <asp:TextBox
                                                                ID="txtOrganizationRemarks"
                                                                runat="server"
                                                                Rows="3"
                                                                TextMode="MultiLine"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                    </div>

                                                </div>

                                            </div>
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Operational Information
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <div class="col-md-6">

                                                            <label>Working Days</label>

                                                            <asp:DropDownList
                                                                ID="ddlWorkingDays"
                                                                runat="server"
                                                                CssClass="form-control">

                                                                <asp:ListItem>5 Days</asp:ListItem>
                                                                <asp:ListItem>6 Days</asp:ListItem>
                                                                <asp:ListItem>7 Days</asp:ListItem>

                                                            </asp:DropDownList>

                                                        </div>

                                                        <div class="col-md-6">

                                                            <label>Working Hours</label>

                                                            <asp:TextBox
                                                                ID="txtWorkingHours"
                                                                runat="server"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                        <div class="col-md-12 mt-3">

                                                            <label>
                                                                Major Activities

                                                            </label>

                                                            <asp:TextBox
                                                                ID="txtMajorActivities"
                                                                runat="server"
                                                                Rows="4"
                                                                TextMode="MultiLine"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                    </div>

                                                </div>

                                            </div>

                                            <hr />
                                            <!-- Navigation-->
                                            <div class="row">
                                                <div class="d-flex justify-content-between">

                                                    <div>
                                                        
                                                    <asp:Button
                                                        ID="btnPrevious3"
                                                        runat="server"
                                                        Text="← Previous"
                                                        CssClass="btn btn-secondary"
                                                        OnClick="btnPrevious3_Click" />

                                                        <asp:Button
                                                            ID="btnSaveDraft3"
                                                            runat="server"
                                                            Text="Save"
                                                            CssClass="btn btn-info"
                                                            OnClick="btnOrganizationSave_Click" />

                                                        <asp:Button
                                                            ID="btnNext3"
                                                            runat="server"
                                                            Text="Next →"
                                                            CssClass="btn btn-primary"
                                                            OnClick="btnNext3_Click" />

                                                    </div>

                                                </div>
                                            </div>
                                        </div>
                                    </asp:View>

                                    <asp:View ID="vwMultiSite" runat="server">
                                        <div class="container-fluid">
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Multisite Information
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <div class="col-md-6">

                                                            <label>Is this a Multi Site Certification?</label>

                                                            <asp:RadioButtonList
                                                                ID="rblMultiSite"
                                                                runat="server"
                                                                RepeatDirection="Horizontal"
                                                                AutoPostBack="true"
                                                                OnSelectedIndexChanged="rblMultiSite_SelectedIndexChanged">

                                                                <asp:ListItem Value="0" Selected="True">No</asp:ListItem>
                                                                <asp:ListItem Value="1">Yes</asp:ListItem>

                                                            </asp:RadioButtonList>

                                                        </div>

                                                        <div class="col-md-6">

                                                            <label>No. of Sites</label>

                                                            <asp:TextBox
                                                                ID="txtNoOfSites"
                                                                runat="server"
                                                                CssClass="form-control"
                                                                ReadOnly="true"
                                                                Text="1">
                                                            </asp:TextBox>

                                                        </div>

                                                    </div>

                                                </div>

                                            </div>
                                            <div class="row">
                                                <!--Site Details-->
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Site Details
                                                        </h4>
                                                        <div class="col-md-3">
                                                            <label>Site Name</label><br /><br />
                                                            <asp:DropDownList id="ddlLocationType" runat="server" CssClass="form-control">
                                                                <asp:ListItem>Headquarters</asp:ListItem>
                                                                <asp:ListItem>Main Activity Location</asp:ListItem>
                                                                <asp:ListItem>Other Locations #1</asp:ListItem>
                                                                <asp:ListItem>Other Locations #2</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>

                                                        <div class="col-md-3">
                                                            <label>Location</label><br /><br />
                                                            <asp:TextBox ID="txtLocationAddress" runat="server" CssClass="form-control" />
                                                        </div>

                                                        <div class="col-md-2">
                                                            <label>Activity</label><br /><br />
                                                            <asp:TextBox ID="txtProcesses" runat="server" CssClass="form-control" />
                                                        </div>

                                                        <div class="col-md-2">
                                                            <label>Employees</label><br /><br />
                                                            <asp:TextBox ID="txtEmployeeCount" runat="server" CssClass="form-control" TextMode="Number" />
                                                        </div>
                                                        <asp:Button
                                                            ID="btnAddSite"
                                                            runat="server"
                                                            Text="+ Add Site"
                                                            CssClass="btn btn-success btn-sm"
                                                            OnClick="btnAddSite_Click" />
                                                    </div>
                                                    <div class="panel-body">
                                                    <asp:GridView
    ID="gvSites"
    runat="server"
    CssClass="table table-bordered table-striped"
    AutoGenerateColumns="False"
    OnRowEditing="gvSites_RowEditing"
    OnRowCancelingEdit="gvSites_RowCancelingEdit"
    OnRowUpdating="gvSites_RowUpdating"
    OnRowDeleting="gvSites_RowDeleting">

                                                            <Columns>

                                                                <asp:BoundField
                                                                    HeaderText="Site Name"
                                                                    DataField="LocationType" />

                                                                <asp:BoundField
                                                                    HeaderText="Location"
                                                                    DataField="LocationAddress" />

                                                                <asp:BoundField
                                                                    HeaderText="Activity"
                                                                    DataField="Processes" />

                                                                <asp:BoundField
                                                                    HeaderText="Employees"
                                                                    DataField="Employees" />

                                                                <asp:CommandField
                                                                    ShowEditButton="true"
                                                                    ShowDeleteButton="true" />

                                                            </Columns>

                                                        </asp:GridView>

                                                    </div>

                                                </div>
                                            </div>
                                            <div class="row">
                                                <!--Central Functions-->
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Central Functions
                                                        </h4>

                                                    </div>
                                                    <div class="panel-body">
                                                        <div class="col-md-4">

                                                            <asp:CheckBox
                                                                ID="chkManagementReview"
                                                                runat="server"
                                                                Text="Management Review" />

                                                        </div>

                                                        <div class="col-md-4">

                                                            <asp:CheckBox
                                                                ID="chkInternalAudit"
                                                                runat="server"
                                                                Text="Internal Audit" />

                                                        </div>

                                                        <div class="col-md-4">

                                                            <asp:CheckBox
                                                                ID="chkDocumentControl"
                                                                runat="server"
                                                                Text="Document Control" />

                                                        </div>

                                                        <div class="col-md-4">

                                                            <asp:CheckBox
                                                                ID="chkCorrectiveAction"
                                                                runat="server"
                                                                Text="Corrective Action" />

                                                        </div>

                                                        <div class="col-md-4">

                                                            <asp:CheckBox
                                                                ID="chkPurchasing"
                                                                runat="server"
                                                                Text="Purchasing" />

                                                        </div>

                                                        <div class="col-md-4">

                                                            <asp:CheckBox
                                                                ID="chkTraining"
                                                                runat="server"
                                                                Text="Training" />

                                                        </div>

                                                    </div>

                                                </div>

                                            </div>
                                            <div class="row">
                                                <!--Site Sampling-->
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Site Sampling
                                                        </h4>

                                                    </div>
                                                    <div class="panel-body">

                                                        <div class="col-md-4">

                                                            <label>Sampling Method</label>

                                                            <asp:DropDownList
                                                                ID="ddlSamplingMethod"
                                                                runat="server"
                                                                CssClass="form-control">

                                                                <asp:ListItem>IAF MD 1</asp:ListItem>

                                                                <asp:ListItem>100% Audit</asp:ListItem>

                                                                <asp:ListItem>Risk Based</asp:ListItem>

                                                            </asp:DropDownList>

                                                        </div>

                                                        <div class="col-md-4">

                                                            <label>Selected Sites</label>

                                                            <asp:TextBox
                                                                ID="txtSelectedSites"
                                                                runat="server"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                        <div class="col-md-4">

                                                            <label>Remarks</label>

                                                            <asp:TextBox
                                                                ID="txtSamplingRemarks"
                                                                runat="server"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                    </div>

                                                </div>

                                            </div>
                                            <!--Navigation-->
                                            <hr />
                                            <div class="row">
                                                <div class="d-flex justify-content-between">

                                                    <div>
                                                        
                                                    <asp:Button
                                                        ID="btnPrevious4"
                                                        runat="server"
                                                        Text="← Previous"
                                                        CssClass="btn btn-secondary"
                                                        OnClick="btnPrevious4_Click" />
                                                        <asp:Button
                                                            ID="btnSaveDraft4"
                                                            runat="server"
                                                            Text="Save"
                                                            CssClass="btn btn-info"
                                                            OnClick="btnMultiSiteSave_Click" />

                                                        <asp:Button
                                                            ID="btnNext4"
                                                            runat="server"
                                                            Text="Next →"
                                                            CssClass="btn btn-primary"
                                                            OnClick="btnNext4_Click" />

                                                    </div>

                                                </div>
                                            </div>
                                        </div>
                                    </asp:View>

                                    <asp:View ID="vwDocuments" runat="server">
    <div class="container-fluid">
        <div class="row">
            <div class="panel panel-default">
                <div class="panel-heading">
                    <h4 class="panel-title">Documents
                    </h4>
                    <div class="col-md-4">
                        <label>Document Type</label><br /><br />
                        <asp:DropDownList ID="ddlDocStandard" runat="server" CssClass="form-control">
                            <asp:ListItem Value="1">ISO 9001 : 2015</asp:ListItem>
                            <asp:ListItem Value="2">ISO 14001 : 2015</asp:ListItem>
                            <asp:ListItem Value="3">ISO 45001 : 2018</asp:ListItem>
                            <asp:ListItem Value="4">Additional Supporting Document</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div class="col-md-5">
                        <label>File</label><br /><br />
                        <asp:FileUpload ID="fuDocumentFile" runat="server" />
                    </div>

                    <asp:Button
                        ID="btnAddDocument"
                        runat="server"
                        Text="+ Add Document"
                        CssClass="btn btn-success btn-sm"
                        OnClick="btnAddDocument_Click" />
                </div>
                <div class="panel-body">
                    <asp:GridView
                        ID="gvDocuments"
                        runat="server"
                        AutoGenerateColumns="False"
                        CssClass="table table-bordered table-hover table-striped"
                        OnRowEditing="gvDocuments_RowEditing"
                        OnRowCancelingEdit="gvDocuments_RowCancelingEdit"
                        OnRowUpdating="gvDocuments_RowUpdating"
                        OnRowDeleting="gvDocuments_RowDeleting">

                        <Columns>
                            <asp:BoundField HeaderText="Type" DataField="StandardName" ReadOnly="true" />
                            <asp:BoundField HeaderText="Document Name" DataField="DocumentName" />
                            <asp:BoundField HeaderText="File" DataField="DocumentFile" ReadOnly="true" />
                            <asp:BoundField HeaderText="Size (bytes)" DataField="FileSize" ReadOnly="true" />
                            <asp:CommandField ShowEditButton="true" ShowDeleteButton="true" />
                        </Columns>

                    </asp:GridView>
                </div>
            </div>

            <!--Navigation-->
            <hr />

            <div class="d-flex justify-content-between">
                <div>
                    <asp:Button
                        ID="btnPrevious5"
                        runat="server"
                        Text="← Previous"
                        CssClass="btn btn-secondary"
                        OnClick="btnPrevious5_Click" />

                    <asp:Button
                        ID="btnSaveDraft5"
                        runat="server"
                        Text="Save"
                        CssClass="btn btn-info"
                        OnClick="btnDocumentSave_Click" />

                    <asp:Button
                        ID="btnNext5"
                        runat="server"
                        Text="Next →"
                        CssClass="btn btn-primary"
                        OnClick="btnNext5_Click" />
                </div>
            </div>
        </div>
    </div>
</asp:View>
                                    <asp:View ID="vwISO45001" runat="server">
                                        <div class="container-fluid">
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Occupational Health & Safety
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <div class="col-md-4">
                                                            <label>Industry Type</label>

                                                            <asp:DropDownList ID="ddlIndustryType"
                                                                runat="server"
                                                                CssClass="form-control">

                                                                <asp:ListItem>Manufacturing</asp:ListItem>
                                                                <asp:ListItem>Construction</asp:ListItem>
                                                                <asp:ListItem>Hospital</asp:ListItem>
                                                                <asp:ListItem>Laboratory</asp:ListItem>
                                                                <asp:ListItem>Service</asp:ListItem>

                                                            </asp:DropDownList>

                                                        </div>

                                                        <div class="col-md-4">

                                                            <label>No. of Employees Exposed</label>

                                                            <asp:TextBox
                                                                ID="txtEmployeesExposed"
                                                                runat="server"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                        <div class="col-md-4">

                                                            <label>No. of Contractors</label>

                                                            <asp:TextBox
                                                                ID="txtContractors"
                                                                runat="server"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                    </div>

                                                </div>

                                            </div>

                                            <!--Hazards-->
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Hazard Identification
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <asp:CheckBoxList
                                                            ID="chkHazards"
                                                            runat="server"
                                                            RepeatColumns="2">

                                                            <asp:ListItem>Working at Height</asp:ListItem>

                                                            <asp:ListItem>Electrical</asp:ListItem>

                                                            <asp:ListItem>Confined Space</asp:ListItem>

                                                            <asp:ListItem>Chemical</asp:ListItem>

                                                            <asp:ListItem>Noise</asp:ListItem>

                                                            <asp:ListItem>Dust</asp:ListItem>

                                                            <asp:ListItem>Heavy Machinery</asp:ListItem>

                                                            <asp:ListItem>Forklift</asp:ListItem>

                                                            <asp:ListItem>Radiation</asp:ListItem>

                                                            <asp:ListItem>Fire</asp:ListItem>

                                                        </asp:CheckBoxList>

                                                    </div>

                                                </div>
                                            </div>
                                            <!--Legal Compliance-->
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Legal Compliance
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <div class="row">

                                                            <div class="col-md-6">

                                                                <asp:CheckBox
                                                                    ID="chkFactoryAct"
                                                                    runat="server"
                                                                    Text="Factories Act" />

                                                            </div>

                                                            <div class="col-md-6">

                                                                <asp:CheckBox
                                                                    ID="chkFireLicense"
                                                                    runat="server"
                                                                    Text="Fire License" />

                                                            </div>

                                                            <div class="col-md-6">

                                                                <asp:CheckBox
                                                                    ID="chkESI"
                                                                    runat="server"
                                                                    Text="ESI Compliance" />

                                                            </div>

                                                            <div class="col-md-6">

                                                                <asp:CheckBox
                                                                    ID="chkPF"
                                                                    runat="server"
                                                                    Text="PF Compliance" />

                                                            </div>

                                                        </div>

                                                    </div>

                                                </div>
                                            </div>
                                            <!--Emergency Preparedness-->
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Emergency Preparedness
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <div class="col-md-4">

                                                            <asp:CheckBox
                                                                ID="chkEmergencyPlan"
                                                                runat="server"
                                                                Text="Emergency Plan Available" />

                                                        </div>

                                                        <div class="col-md-4">

                                                            <asp:CheckBox
                                                                ID="chkFireDrill"
                                                                runat="server"
                                                                Text="Fire Drill Conducted" />

                                                        </div>

                                                        <div class="col-md-4">

                                                            <asp:CheckBox
                                                                ID="chkFirstAid"
                                                                runat="server"
                                                                Text="First Aid Team Available" />

                                                        </div>

                                                        <div class="col-md-12 mt-3">

                                                            <label>Emergency Details</label>

                                                            <asp:TextBox
                                                                ID="txtEmergencyDetails"
                                                                runat="server"
                                                                TextMode="MultiLine"
                                                                Rows="3"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                    </div>

                                                </div>

                                            </div>

                                            <!--Incident History-->
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Incident History
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <div class="col-md-4">

                                                            <label>Fatal Accidents</label>

                                                            <asp:TextBox
                                                                ID="txtFatal"
                                                                runat="server"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                        <div class="col-md-4">

                                                            <label>Major Accidents</label>

                                                            <asp:TextBox
                                                                ID="txtMajor"
                                                                runat="server"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                        <div class="col-md-4">

                                                            <label>Minor Accidents</label>

                                                            <asp:TextBox
                                                                ID="txtMinor"
                                                                runat="server"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                    </div>

                                                </div>

                                            </div>

                                            <!--PPE-->
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Personal Protective Equipment
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <asp:CheckBoxList
                                                            ID="chkPPE"
                                                            runat="server"
                                                            RepeatColumns="3">

                                                            <asp:ListItem>Helmet</asp:ListItem>

                                                            <asp:ListItem>Safety Shoes</asp:ListItem>

                                                            <asp:ListItem>Hand Gloves</asp:ListItem>

                                                            <asp:ListItem>Respirator</asp:ListItem>

                                                            <asp:ListItem>Face Shield</asp:ListItem>

                                                            <asp:ListItem>Ear Plug</asp:ListItem>

                                                            <asp:ListItem>Safety Goggles</asp:ListItem>

                                                            <asp:ListItem>Harness</asp:ListItem>

                                                        </asp:CheckBoxList>

                                                    </div>

                                                </div>
                                            </div>
                                            <!-- Navigation-->
                                            <hr />
                                            <div class="row">
                                                <div class="d-flex justify-content-between">

                                                    <div>

                                                    <asp:Button
                                                        ID="btnPrevious6"
                                                        runat="server"
                                                        Text="← Previous"
                                                        CssClass="btn btn-secondary"
                                                        OnClick="btnPrevious6_Click" />

                                                        <asp:Button
                                                            ID="btnSaveDraft6"
                                                            runat="server"
                                                            Text="Save"
                                                            CssClass="btn btn-info"
                                                            OnClick="btnISO45001Save_Click" />

                                                        <asp:Button
                                                            ID="btnNext6"
                                                            runat="server"
                                                            Text="Next →"
                                                            CssClass="btn btn-primary"
                                                            OnClick="btnNext6_Click" />

                                                    </div>

                                                </div>
                                            </div>
                                        </div>
                                    </asp:View>

                                    <asp:View ID="vwISO14001" runat="server">
                                        <div class="container-fluid">
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Previous Certification Body
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">
                                                        <div class="col-md-6">
                                                            <label>Nature of Business</label>
                                                            <asp:TextBox
                                                                ID="txtEnvBusiness"
                                                                runat="server"
                                                                CssClass="form-control">
                                                            </asp:TextBox>
                                                        </div>

                                                        <div class="col-md-6">
                                                            <label>Main Activities</label>
                                                            <asp:TextBox
                                                                ID="txtMainActivities"
                                                                runat="server"
                                                                CssClass="form-control">
                                                            </asp:TextBox>
                                                        </div>

                                                        <div class="col-md-12 mt-3">
                                                            <label>Process Description</label>
                                                            <asp:TextBox
                                                                ID="txtProcessDescription"
                                                                runat="server"
                                                                TextMode="MultiLine"
                                                                Rows="4"
                                                                CssClass="form-control">
                                                            </asp:TextBox>
                                                        </div>

                                                    </div>

                                                </div>

                                            </div>

                                            <!--Environmental Aspects-->
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Environmental Information
                                                        </h4>
                                                        <asp:Button
                                                            ID="btnAddAspect"
                                                            runat="server"
                                                            Text="+ Add Aspect"
                                                            CssClass="btn btn-success btn-sm" />
                                                    </div>
                                                    <div class="panel-body">
                                                        <asp:GridView
                                                            ID="gvEnvironmentalAspect"
                                                            runat="server"
                                                            AutoGenerateColumns="False"
                                                            CssClass="table table-bordered">

                                                            <Columns>

                                                                <asp:BoundField HeaderText="Activity" DataField="Activity" />
                                                                <asp:BoundField HeaderText="Aspect" DataField="Aspect" />
                                                                <asp:BoundField HeaderText="Impact" DataField="Impact" />
                                                                <asp:BoundField HeaderText="Risk Level" DataField="Risk" />
                                                                <asp:CommandField ShowEditButton="true" ShowDeleteButton="true" />

                                                            </Columns>

                                                        </asp:GridView>

                                                    </div>

                                                </div>
                                            </div>

                                            <!-- Environmental Compliance-->
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Legal & Regulatory Compliance
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <div class="col-md-6">

                                                            <label>Applicable Environmental Laws</label>

                                                            <asp:TextBox
                                                                ID="txtEnvironmentalLaw"
                                                                runat="server"
                                                                Rows="4"
                                                                TextMode="MultiLine"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                        <div class="col-md-6">

                                                            <label>Environmental Permits / Consents</label>

                                                            <asp:TextBox
                                                                ID="txtEnvironmentalPermit"
                                                                runat="server"
                                                                Rows="4"
                                                                TextMode="MultiLine"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                    </div>

                                                </div>

                                            </div>

                                            <!-- Waste Management-->
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Waste Management
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">
                                                        <div class="col-md-4">

                                                            <label>Hazardous Waste (Kg/Month)</label>

                                                            <asp:TextBox
                                                                ID="txtHazardWaste"
                                                                runat="server"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                        <div class="col-md-4">

                                                            <label>Non Hazardous Waste</label>

                                                            <asp:TextBox
                                                                ID="txtNonHazardWaste"
                                                                runat="server"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                        <div class="col-md-4">

                                                            <label>Waste Disposal Method</label>

                                                            <asp:DropDownList
                                                                ID="ddlWasteDisposal"
                                                                runat="server"
                                                                CssClass="form-control">

                                                                <asp:ListItem>Authorized Recycler</asp:ListItem>
                                                                <asp:ListItem>Landfill</asp:ListItem>
                                                                <asp:ListItem>Incineration</asp:ListItem>

                                                            </asp:DropDownList>

                                                        </div>

                                                    </div>

                                                </div>

                                            </div>

                                            <!-- Resource Consumption -->
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Resource Consumption
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <div class="col-md-3">
                                                            <label>Electricity (kWh)</label>
                                                            <asp:TextBox ID="txtElectricity" runat="server" CssClass="form-control"></asp:TextBox>
                                                        </div>

                                                        <div class="col-md-3">
                                                            <label>Water (KL)</label>
                                                            <asp:TextBox ID="txtWater" runat="server" CssClass="form-control"></asp:TextBox>
                                                        </div>

                                                        <div class="col-md-3">
                                                            <label>Diesel (L)</label>
                                                            <asp:TextBox ID="txtDiesel" runat="server" CssClass="form-control"></asp:TextBox>
                                                        </div>

                                                        <div class="col-md-3">
                                                            <label>LPG / Gas</label>
                                                            <asp:TextBox ID="txtGas" runat="server" CssClass="form-control"></asp:TextBox>
                                                        </div>

                                                    </div>

                                                </div>

                                            </div>

                                            <!-- Environmental Emergency Preparedness -->
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Environmental Emergency Preparedness
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <div class="col-md-4">
                                                            <asp:CheckBox ID="chkOilSpill" runat="server" Text="Oil Spill Response" />
                                                        </div>

                                                        <div class="col-md-4">
                                                            <asp:CheckBox ID="chkChemicalLeak" runat="server" Text="Chemical Leak Response" />
                                                        </div>

                                                        <div class="col-md-4">
                                                            <asp:CheckBox ID="chkFireEmergency" runat="server" Text="Fire Emergency" />
                                                        </div>

                                                        <div class="col-md-12 mt-3">

                                                            <label>Environmental Emergency Procedure</label>

                                                            <asp:TextBox
                                                                ID="txtEnvironmentalEmergency"
                                                                runat="server"
                                                                Rows="4"
                                                                TextMode="MultiLine"
                                                                CssClass="form-control">
                                                            </asp:TextBox>

                                                        </div>

                                                    </div>

                                                </div>

                                            </div>

                                            <!-- Navigation-->
                                            <hr />
                                            <div class="row">
                                                <div class="d-flex justify-content-between">


                                                    <div>
                                                        
                                                    <asp:Button
                                                        ID="btnPrevious7"
                                                        runat="server"
                                                        Text="← Previous"
                                                        CssClass="btn btn-secondary"
                                                        OnClick="btnPrevious7_Click" />

                                                        <asp:Button
                                                            ID="btnSaveDraft7"
                                                            runat="server"
                                                            Text="Save"
                                                            CssClass="btn btn-info"
                                                            OnClick="btnISO14001Save_Click" />

                                                        <asp:Button
                                                            ID="btnNext7"
                                                            runat="server"
                                                            Text="Next →"
                                                            CssClass="btn btn-primary"
                                                            OnClick="btnNext7_Click" />

                                                    </div>

                                                </div>
                                            </div>
                                        </div>
                                    </asp:View>

                                    <asp:View ID="vwTransfer" runat="server">
                                        <div class="container-fluid">
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Environmental Information
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <div class="col-md-6">
                                                            <label>Certification Body</label>
                                                            <asp:TextBox ID="txtCertificationBody"
                                                                runat="server"
                                                                CssClass="form-control" />
                                                        </div>

                                                        <div class="col-md-6">
                                                            <label>Accreditation Body</label>
                                                            <asp:TextBox ID="txtAccreditationBody"
                                                                runat="server"
                                                                CssClass="form-control" />
                                                        </div>

                                                        <div class="col-md-6 mt-3">
                                                            <label>Certificate Number</label>
                                                            <asp:TextBox ID="txtCertificateNo"
                                                                runat="server"
                                                                CssClass="form-control" />
                                                        </div>

                                                        <div class="col-md-3 mt-3">
                                                            <label>Issue Date</label>
                                                            <asp:TextBox ID="txtIssueDate"
                                                                runat="server"
                                                                TextMode="Date"
                                                                CssClass="form-control" />
                                                        </div>

                                                        <div class="col-md-3 mt-3">
                                                            <label>Expiry Date</label>
                                                            <asp:TextBox ID="txtExpiryDate"
                                                                runat="server"
                                                                TextMode="Date"
                                                                CssClass="form-control" />
                                                        </div>

                                                    </div>

                                                </div>

                                            </div>

                                            <!-- Reason for Transfer -->
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Reason for Transfer
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <asp:RadioButtonList
                                                            ID="rblTransferReason"
                                                            runat="server"
                                                            RepeatColumns="2">

                                                            <asp:ListItem>Commercial</asp:ListItem>

                                                            <asp:ListItem>Customer Preference</asp:ListItem>

                                                            <asp:ListItem>Poor Service</asp:ListItem>

                                                            <asp:ListItem>Certification Body Closed</asp:ListItem>

                                                            <asp:ListItem>Change of Accreditation</asp:ListItem>

                                                            <asp:ListItem>Other</asp:ListItem>

                                                        </asp:RadioButtonList>

                                                        <div class="mt-3">

                                                            <label>Remarks</label>

                                                            <asp:TextBox
                                                                ID="txtTransferRemarks"
                                                                runat="server"
                                                                TextMode="MultiLine"
                                                                Rows="4"
                                                                CssClass="form-control" />

                                                        </div>

                                                    </div>

                                                </div>
                                            </div>
                                            <!-- Existing Certification Details -->
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Existing Certification
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <div class="col-md-4">

                                                            <asp:CheckBox
                                                                ID="chkCertificateValid"
                                                                runat="server"
                                                                Text="Certificate is Valid" />

                                                        </div>

                                                        <div class="col-md-4">

                                                            <asp:CheckBox
                                                                ID="chkSuspended"
                                                                runat="server"
                                                                Text="Certificate Suspended" />

                                                        </div>

                                                        <div class="col-md-4">

                                                            <asp:CheckBox
                                                                ID="chkUnderTransfer"
                                                                runat="server"
                                                                Text="Already Under Transfer" />

                                                        </div>

                                                        <div class="col-md-12 mt-3">

                                                            <label>Certification Scope</label>

                                                            <asp:TextBox
                                                                ID="txtTransferScope"
                                                                runat="server"
                                                                Rows="4"
                                                                TextMode="MultiLine"
                                                                CssClass="form-control" />

                                                        </div>

                                                    </div>

                                                </div>

                                            </div>

                                            <!-- Previous Audit Information -->
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Previous Audit Details
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <div class="col-md-4">

                                                            <label>Last Audit Date</label>

                                                            <asp:TextBox
                                                                ID="txtLastAuditDate"
                                                                runat="server"
                                                                TextMode="Date"
                                                                CssClass="form-control" />

                                                        </div>

                                                        <div class="col-md-4">

                                                            <label>Audit Type</label>

                                                            <asp:DropDownList
                                                                ID="ddlLastAuditType"
                                                                runat="server"
                                                                CssClass="form-control">

                                                                <asp:ListItem>Initial</asp:ListItem>
                                                                <asp:ListItem>Surveillance</asp:ListItem>
                                                                <asp:ListItem>Recertification</asp:ListItem>
                                                                <asp:ListItem>Special Audit</asp:ListItem>

                                                            </asp:DropDownList>

                                                        </div>

                                                        <div class="col-md-4">

                                                            <label>Audit Result</label>

                                                            <asp:DropDownList
                                                                ID="ddlAuditResult"
                                                                runat="server"
                                                                CssClass="form-control">

                                                                <asp:ListItem>Successful</asp:ListItem>
                                                                <asp:ListItem>Pending Closure</asp:ListItem>
                                                                <asp:ListItem>Major NC</asp:ListItem>
                                                                <asp:ListItem>Minor NC</asp:ListItem>

                                                            </asp:DropDownList>

                                                        </div>

                                                    </div>

                                                </div>

                                            </div>

                                            <!-- Documents Required-->
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Transfer Documents
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <asp:CheckBoxList
                                                            ID="chkTransferDocuments"
                                                            runat="server">

                                                            <asp:ListItem>Previous Certificate</asp:ListItem>

                                                            <asp:ListItem>Previous Audit Report</asp:ListItem>

                                                            <asp:ListItem>Corrective Action Report</asp:ListItem>

                                                            <asp:ListItem>Surveillance Report</asp:ListItem>

                                                            <asp:ListItem>Scope of Certification</asp:ListItem>

                                                            <asp:ListItem>Management Review</asp:ListItem>

                                                            <asp:ListItem>Internal Audit Report</asp:ListItem>

                                                        </asp:CheckBoxList>

                                                    </div>

                                                </div>
                                            </div>
                                            <!-- Navigation -->
                                            <hr />
                                            <div class="row">
                                                <div class="d-flex justify-content-between">

                                                    <div>
                                                        
                                                    <asp:Button
                                                        ID="btnPreviousTransfer"
                                                        runat="server"
                                                        Text="← Previous"
                                                        CssClass="btn btn-secondary"
                                                        OnClick="btnPreviousTransfer_Click" />

                                                        <asp:Button
                                                            ID="btnSaveTransfer"
                                                            runat="server"
                                                            Text="Save"
                                                            CssClass="btn btn-info"
                                                            OnClick="btnSaveTransfer_Click" />

                                                        <asp:Button
                                                            ID="btnNextTransfer"
                                                            runat="server"
                                                            Text="Next →"
                                                            CssClass="btn btn-primary"
                                                            OnClick="btnNextTransfer_Click" />

                                                    </div>

                                                </div>
                                            </div>
                                        </div>
                                    </asp:View>

                                    <asp:View ID="vwDeclaration" runat="server">
                                        <div class="container-fluid">
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Applicant Declaration
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <div class="alert alert-info">

                                                            <strong>Declaration</strong>

                                                            <p class="mb-0 mt-2">
                                                                We hereby declare that the information provided in this
                                                                                        application is true, complete and accurate to the best of our
                                                                                        knowledge. We agree to comply with the certification
                                                                                        requirements and permit PT Qualis Certification to conduct
                                                                                        audits, review relevant documents, and verify the information
                                                                                        provided during the certification process.
                                                            </p>

                                                        </div>

                                                        <asp:CheckBox
                                                            ID="chkDeclaration"
                                                            runat="server"
                                                            Text=" I have read and agree to the above declaration." />

                                                    </div>

                                                </div>

                                                <!-- Confidentiality & Impartiality -->
                                                <div class="card mb-3">

                                                    <div class="card-header">
                                                        <h5>Confidentiality & Impartiality</h5>
                                                    </div>

                                                    <div class="card-body">

                                                        <asp:CheckBox
                                                            ID="chkConfidentiality"
                                                            runat="server"
                                                            Text="I understand that PT Qualis will maintain confidentiality of all information submitted." />

                                                        <br />

                                                        <asp:CheckBox
                                                            ID="chkImpartiality"
                                                            runat="server"
                                                            Text="I understand that certification decisions are made independently and impartially." />

                                                    </div>

                                                </div>

                                            </div>

                                            <!-- Applicant Details-->
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Authorized Representative
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <div class="col-md-4">

                                                            <label>Name</label>

                                                            <asp:TextBox
                                                                ID="txtAuthorizedPerson"
                                                                runat="server"
                                                                CssClass="form-control" />

                                                        </div>

                                                        <div class="col-md-4">

                                                            <label>Designation</label>

                                                            <asp:TextBox
                                                                ID="txtAuthorizedDesignation"
                                                                runat="server"
                                                                CssClass="form-control" />

                                                        </div>

                                                        <div class="col-md-4">

                                                            <label>Date</label>

                                                            <asp:TextBox
                                                                ID="txtDeclarationDate"
                                                                runat="server"
                                                                TextMode="Date"
                                                                CssClass="form-control" />

                                                        </div>

                                                    </div>

                                                </div>

                                            </div>

                                            <!-- Digital Signature / Company Seal -->
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Signature
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <div class="col-md-6">

                                                            <label>Upload Signature</label>

                                                            <asp:FileUpload
                                                                ID="fuSignature"
                                                                runat="server" />

                                                        </div>

                                                        <div class="col-md-6">

                                                            <label>Upload Company Seal (Optional)</label>

                                                            <asp:FileUpload
                                                                ID="fuCompanySeal"
                                                                runat="server" />

                                                        </div>

                                                    </div>

                                                </div>

                                            </div>

                                            <!-- Terms & Conditions -->
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Terms & Conditions
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <div style="height: 180px; overflow-y: auto; border: 1px solid #ddd; padding: 15px;">

                                                            <ol>

                                                                <li>All information provided shall be true and complete.</li>

                                                                <li>The applicant shall provide access to records, personnel and facilities during audits.</li>

                                                                <li>The applicant shall inform PT Qualis of significant changes affecting the management system.</li>

                                                                <li>Certification may be suspended or withdrawn if false information is provided.</li>

                                                                <li>The applicant agrees to comply with certification rules and accreditation requirements.</li>

                                                            </ol>

                                                        </div>

                                                        <br />

                                                        <asp:CheckBox
                                                            ID="chkTerms"
                                                            runat="server"
                                                            Text="I accept the Terms & Conditions." />

                                                    </div>

                                                </div>

                                                <!-- Navigation -->
                                                <hr />

                                                <div class="d-flex justify-content-between">

                                                    <div>
                                                        
                                                    <asp:Button
                                                        ID="btnPreviousDeclaration"
                                                        runat="server"
                                                        Text="← Previous"
                                                        CssClass="btn btn-secondary"
                                                        OnClick="btnPreviousDeclaration_Click" />

                                                        <asp:Button
                                                            ID="btnSaveDeclaration"
                                                            runat="server"
                                                            Text="Save"
                                                            CssClass="btn btn-info"
                                                            OnClick="btnSaveDeclaration_Click" />

                                                        <asp:Button
                                                            ID="btnNextDeclaration"
                                                            runat="server"
                                                            Text="Review →"
                                                            CssClass="btn btn-primary"
                                                            OnClick="btnNextDeclaration_Click" />

                                                    </div>

                                                </div>
                                            </div>
                                        </div>
                                    </asp:View>

                                    <asp:View ID="vwReview" runat="server">
                                        <div class="container-fluid">
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Application Summary
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <div class="col-md-3">
                                                            <label>Application No.</label>
                                                            <asp:Label ID="lblApplicationNo" runat="server"
                                                                CssClass="form-control-plaintext fw-bold" />
                                                        </div>

                                                        <div class="col-md-3">
                                                            <label>Application Date</label>
                                                            <asp:Label ID="lblApplicationDate" runat="server"
                                                                CssClass="form-control-plaintext" />
                                                        </div>

                                                        <div class="col-md-3">
                                                            <label>Status</label>
                                                            <asp:Label ID="Label1" runat="server"
                                                                CssClass="badge bg-warning" Text="Draft" />
                                                        </div>

                                                        <div class="col-md-3">
                                                            <label>Application Type</label>
                                                            <asp:Label ID="lblApplicationType" runat="server"
                                                                CssClass="form-control-plaintext" />
                                                        </div>

                                                    </div>

                                                </div>

                                            </div>

                                            <%--Customer Summary--%>
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Customer Information
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <table class="table table-bordered">

                                                            <tr>
                                                                <th width="30%">Customer</th>
                                                                <td>
                                                                    <asp:Label ID="lblCustomer" runat="server" /></td>
                                                            </tr>

                                                            <tr>
                                                                <th>Contact Person</th>
                                                                <td>
                                                                    <asp:Label ID="lblContact" runat="server" /></td>
                                                            </tr>

                                                            <tr>
                                                                <th>Email</th>
                                                                <td>
                                                                    <asp:Label ID="lblEmail" runat="server" /></td>
                                                            </tr>

                                                            <tr>
                                                                <th>Mobile</th>
                                                                <td>
                                                                    <asp:Label ID="lblMobile" runat="server" /></td>
                                                            </tr>

                                                        </table>

                                                    </div>

                                                </div>
                                            </div>

                                            <%--3. Certification Summary--%>
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Certification Details
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <table class="table table-striped">

                                                            <tr>
                                                                <th>Standard(s)</th>
                                                                <td>
                                                                    <asp:Label ID="lblStandards" runat="server" />
                                                                </td>
                                                            </tr>

                                                            <tr>
                                                                <th>Requested Scope</th>
                                                                <td>
                                                                    <asp:Label ID="lblScope" runat="server" />
                                                                </td>
                                                            </tr>

                                                        </table>

                                                    </div>
                                                </div>
                                            </div>

                                            <%--4. Organization Summary--%>
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Organization Information
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <table class="table table-bordered">

                                                            <tr>
                                                                <th>Total Employees</th>
                                                                <td>
                                                                    <asp:Label ID="lblEmployees" runat="server" /></td>
                                                            </tr>

                                                            <tr>
                                                                <th>Working Shifts</th>
                                                                <td>
                                                                    <asp:Label ID="lblShifts" runat="server" /></td>
                                                            </tr>

                                                            <tr>
                                                                <th>Sites</th>
                                                                <td>
                                                                    <asp:Label ID="lblSites" runat="server" /></td>
                                                            </tr>

                                                        </table>

                                                    </div>

                                                </div>
                                            </div>

                                            <%--5. Documents Summary--%>
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Uploaded Documents
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <asp:GridView
                                                            ID="gvReviewDocuments"
                                                            runat="server"
                                                            CssClass="table table-bordered table-hover"
                                                            AutoGenerateColumns="False">

                                                            <Columns>

                                                                <asp:BoundField
                                                                    HeaderText="Document"
                                                                    DataField="DocumentName" />

                                                                <asp:HyperLinkField
                                                                    HeaderText="File"
                                                                    DataTextField="FileName"
                                                                    DataNavigateUrlFields="FilePath"
                                                                    Target="_blank" />

                                                                <asp:BoundField
                                                                    HeaderText="Status"
                                                                    DataField="DocStatus" />

                                                            </Columns>

                                                        </asp:GridView>

                                                    </div>

                                                </div>
                                            </div>

                                            <%--6. Validation Summary--%>
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Application Validation
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <asp:BulletedList
                                                            ID="blValidation"
                                                            runat="server"
                                                            CssClass="text-danger">
                                                        </asp:BulletedList>

                                                        <asp:Label
                                                            ID="lblValidationSuccess"
                                                            runat="server"
                                                            CssClass="text-success fw-bold">
                                                        </asp:Label>

                                                    </div>

                                                </div>
                                            </div>

                                            <%--Final Confirmation--%>
                                            <div class="row">
                                                <div class="panel panel-default">
                                                    <div class="panel-heading">
                                                        <h4 class="panel-title">Final Confirmation
                                                        </h4>
                                                    </div>
                                                    <div class="panel-body">

                                                        <asp:CheckBox
                                                            ID="chkFinalSubmit"
                                                            runat="server"
                                                            Text="I confirm that all information provided is complete and I wish to submit this application for certification review." />

                                                    </div>

                                                </div>
                                            </div>

                                            <%--Navigation--%>
                                            <hr />
                                            <div class="row">
                                                <div class="d-flex justify-content-between">
                                                    <div>
                                                    <asp:Button
                                                        ID="btnPreviousReview"
                                                        runat="server"
                                                        Text="← Previous"
                                                        CssClass="btn btn-secondary"
                                                        OnClick="btnPreviousReview_Click" />

                                                        <asp:Button
                                                            ID="btnSaveDraftReview"
                                                            runat="server"
                                                            Text="Save"
                                                            CssClass="btn btn-info"
                                                            />

<%--                                                        <asp:Button
                                                            ID="btnSubmitApplication"
                                                            runat="server"
                                                            Text="Submit Application"
                                                            CssClass="btn btn-success"
                                                            OnClick="btnSubmitApplication_Click"
                                                            OnClientClick="return confirm('Are you sure you want to submit this certification application? After submission, only authorized personnel will be able to make changes.');" />--%>

                                                        <asp:Button
    ID="btnDownloadWord"
    runat="server"
    Text="Download Word"
    CssClass="btn btn-warning"
    OnClick="btnDownloadWord_Click" />

                                                    </div>
                                                </div>  
                                            </div>
                                        </div>
                                    </asp:View>
                                </asp:MultiView>

                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
