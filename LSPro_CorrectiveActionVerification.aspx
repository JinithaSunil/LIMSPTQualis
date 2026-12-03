<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSPro_CorrectiveActionVerification.aspx.cs" Inherits="LIMS.LSPro_CorrectiveActionVerification" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .lspro-section {
            background: #fff;
            border: 1px solid #e5e7eb;
            border-radius: 8px;
            padding: 20px;
            margin-bottom: 20px;
        }

        .lspro-section-title {
            font-size: 16px;
            font-weight: 600;
            color: #b34788;
            margin-bottom: 18px;
            padding-bottom: 10px;
            border-bottom: 1px solid #eee;
        }

        .lspro-label {
            font-size: 13px;
            font-weight: 600;
            display: block;
            margin-bottom: 6px;
        }

        .readonly-field {
            background-color: #f8f9fa;
        }

        .required {
            color: red;
        }

        .lspro-grid th {
            background: #f8f5f7;
            white-space: nowrap;
        }

        .lspro-grid td {
            vertical-align: middle;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">

    <asp:HiddenField ID="hfAuditFindingID" runat="server" />
    <asp:HiddenField ID="hfCorrectiveActionID" runat="server" />
    <asp:HiddenField ID="hfCorrectiveActionVerificationID" runat="server" />

          <div class="lspro-page">
    <div class="container-fluid">
        <div class="row">
            <div class="panel panel-primary">
                <div class="panel-heading">
                    <h3 class="panel-title">Corrective Action Verification</h3>
                <p class="text-muted mb-0">
                    Stage 3 - Audit / Factory Assessment
                </p>
            </div>

            <asp:Label ID="lblVerificationStatus" runat="server"
                CssClass="badge bg-warning text-dark"
                Text="Pending Verification" />
        </div>

        <asp:Label ID="lblMessage" runat="server"
            EnableViewState="false" />

        <!-- 1. Audit Reference -->
        <div class="lspro-section">
            <div class="lspro-section-title">
                1. Audit and Finding Reference
            </div>

            <div class="row">

                <div class="col-md-3 mb-3">
                    <label class="lspro-label">Audit Plan Number</label>
                    <asp:TextBox ID="txtAuditPlanNumber" runat="server"
                        CssClass="form-control readonly-field" ReadOnly="true" />
                </div>

                <div class="col-md-3 mb-3">
                    <label class="lspro-label">Finding Number</label>
                    <asp:TextBox ID="txtFindingNumber" runat="server"
                        CssClass="form-control readonly-field" ReadOnly="true" />
                </div>

                <div class="col-md-3 mb-3">
                    <label class="lspro-label">CAR Number</label>
                    <asp:TextBox ID="txtCARNumber" runat="server"
                        CssClass="form-control readonly-field" ReadOnly="true" />
                </div>

                <div class="col-md-3 mb-3">
                    <label class="lspro-label">Revision Number</label>
                    <asp:TextBox ID="txtRevisionNumber" runat="server"
                        CssClass="form-control readonly-field" ReadOnly="true" />
                </div>

                <div class="col-md-12 mb-3">
                    <label class="lspro-label">Original Audit Finding</label>
                    <asp:TextBox ID="txtFindingDescription" runat="server"
                        CssClass="form-control readonly-field"
                        TextMode="MultiLine" Rows="3" ReadOnly="true" />
                </div>

            </div>
        </div>

        <!-- 2. Manufacturer Response -->
        <div class="lspro-section">
            <div class="lspro-section-title">
                2. Manufacturer's Corrective Action Response
            </div>

            <div class="row">

                <div class="col-md-12 mb-3">
                    <label class="lspro-label">Root Cause Analysis</label>
                    <asp:TextBox ID="txtRootCause" runat="server"
                        CssClass="form-control readonly-field"
                        TextMode="MultiLine" Rows="3" ReadOnly="true" />
                </div>

                <div class="col-md-12 mb-3">
                    <label class="lspro-label">Immediate Correction / Containment</label>
                    <asp:TextBox ID="txtImmediateCorrection" runat="server"
                        CssClass="form-control readonly-field"
                        TextMode="MultiLine" Rows="3" ReadOnly="true" />
                </div>

                <div class="col-md-12 mb-3">
                    <label class="lspro-label">Corrective Action</label>
                    <asp:TextBox ID="txtCorrectiveAction" runat="server"
                        CssClass="form-control readonly-field"
                        TextMode="MultiLine" Rows="3" ReadOnly="true" />
                </div>

                <div class="col-md-12 mb-3">
                    <label class="lspro-label">Preventive Action</label>
                    <asp:TextBox ID="txtPreventiveAction" runat="server"
                        CssClass="form-control readonly-field"
                        TextMode="MultiLine" Rows="3" ReadOnly="true" />
                </div>

                <div class="col-md-6 mb-3">
                    <label class="lspro-label">Manufacturer Remarks</label>
                    <asp:TextBox ID="txtManufacturerRemarks" runat="server"
                        CssClass="form-control readonly-field"
                        TextMode="MultiLine" Rows="2" ReadOnly="true" />
                </div>

                <div class="col-md-6 mb-3">
                    <label class="lspro-label">Target Completion Date</label>
                    <asp:TextBox ID="txtTargetCompletionDate" runat="server"
                        CssClass="form-control readonly-field" ReadOnly="true" />
                </div>

            </div>

            <h6 class="mt-3 mb-3">Manufacturer Supporting Evidence</h6>

            <div class="table-responsive">
                <asp:GridView ID="gvSubmittedEvidence" runat="server"
                    AutoGenerateColumns="False"
                    CssClass="table table-bordered table-hover lspro-grid"
                    EmptyDataText="No supporting documents submitted.">

                    <Columns>
                        <asp:TemplateField HeaderText="Sl. No.">
                            <ItemTemplate>
                                <%# Container.DataItemIndex + 1 %>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="DocumentDescription"
                            HeaderText="Description" />

                        <asp:BoundField DataField="OriginalFileName"
                            HeaderText="File Name" />

                        <asp:BoundField DataField="UploadedDate"
                            HeaderText="Uploaded Date"
                            DataFormatString="{0:dd-MMM-yyyy}" />

                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <asp:HyperLink ID="lnkEvidence" runat="server"
                                    Text="View Document"
                                    NavigateUrl='<%# Eval("FilePath") %>'
                                    Target="_blank"
                                    CssClass="btn btn-sm btn-outline-primary" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>

        <!-- 3. Auditor Verification -->
        <div class="lspro-section">
            <div class="lspro-section-title">
                3. Auditor Verification
            </div>

            <div class="row">

                <div class="col-md-4 mb-3">
                    <label class="lspro-label">
                        Verification Date <span class="required">*</span>
                    </label>
                    <asp:TextBox ID="txtVerificationDate" runat="server"
                        CssClass="form-control" TextMode="Date" />
                </div>

                <div class="col-md-4 mb-3">
                    <label class="lspro-label">
                        Verification Method <span class="required">*</span>
                    </label>
                    <asp:DropDownList ID="ddlVerificationMethod" runat="server"
                        CssClass="form-select">
                        <asp:ListItem Text="-- Select Method --" Value="" />
                        <asp:ListItem Text="Document Review" Value="DocumentReview" />
                        <asp:ListItem Text="On-site Verification" Value="OnSite" />
                        <asp:ListItem Text="Photographic Evidence" Value="PhotographicEvidence" />
                        <asp:ListItem Text="Interview" Value="Interview" />
                        <asp:ListItem Text="Other" Value="Other" />
                    </asp:DropDownList>
                </div>

                <div class="col-md-4 mb-3">
                    <label class="lspro-label">
                        Verification Result <span class="required">*</span>
                    </label>
                    <asp:DropDownList ID="ddlVerificationResult" runat="server"
                        CssClass="form-select">
                        <asp:ListItem Text="-- Select Result --" Value="" />
                        <asp:ListItem Text="Effective" Value="Effective" />
                        <asp:ListItem Text="Ineffective" Value="Ineffective" />
                        <asp:ListItem Text="Additional Evidence Required"
                            Value="AdditionalEvidenceRequired" />
                    </asp:DropDownList>
                </div>

                <div class="col-md-12 mb-3">
                    <label class="lspro-label">
                        Verification Remarks <span class="required">*</span>
                    </label>
                    <asp:TextBox ID="txtVerificationRemarks" runat="server"
                        CssClass="form-control"
                        TextMode="MultiLine" Rows="4"
                        placeholder="Record the evidence reviewed, verification performed and conclusion." />
                </div>

                <div class="col-md-4 mb-3">
                    <label class="lspro-label">
                        Corrective Action Effective?
                    </label>
                    <asp:DropDownList ID="ddlIsEffective" runat="server"
                        CssClass="form-select">
                        <asp:ListItem Text="-- Select --" Value="" />
                        <asp:ListItem Text="Yes" Value="1" />
                        <asp:ListItem Text="No" Value="0" />
                    </asp:DropDownList>
                </div>

                <div class="col-md-4 mb-3">
                    <label class="lspro-label">Next Review Date</label>
                    <asp:TextBox ID="txtNextReviewDate" runat="server"
                        CssClass="form-control" TextMode="Date" />
                </div>

                <div class="col-md-4 mb-3">
                    <label class="lspro-label">Closure Date</label>
                    <asp:TextBox ID="txtClosureDate" runat="server"
                        CssClass="form-control" TextMode="Date" />
                </div>

            </div>
        </div>

        <!-- 4. Decision -->
        <div class="lspro-section">
            <div class="lspro-section-title">
                4. Verification Decision
            </div>

            <div class="alert alert-warning">
                Closing a finding requires verification that the corrective
                action has been implemented and is effective. Submission or
                acceptance of a corrective action plan alone does not close
                the finding.
            </div>

            <div class="d-flex justify-content-end gap-2 flex-wrap">

                <asp:Button ID="btnSaveVerification" runat="server"
                    Text="Save Verification"
                    CssClass="btn btn-outline-primary"
                    CausesValidation="false"
                    OnClick="btnSaveVerification_Click" />

                <asp:Button ID="btnReturnForCorrection" runat="server"
                    Text="Return for Correction"
                    CssClass="btn btn-warning"
                    OnClick="btnReturnForCorrection_Click" />

                <asp:Button ID="btnAcceptAndClose" runat="server"
                    Text="Accept and Close Finding"
                    CssClass="btn btn-primary"
                    OnClick="btnAcceptAndClose_Click" />

            </div>
        </div>

        <!-- 5. Verification History -->
        <div class="lspro-section">
            <div class="lspro-section-title">
                5. Verification History
            </div>

            <div class="table-responsive">
                <asp:GridView ID="gvVerificationHistory" runat="server"
                    AutoGenerateColumns="False"
                    CssClass="table table-bordered table-hover lspro-grid"
                    EmptyDataText="No verification history available.">

                    <Columns>
                        <asp:BoundField DataField="VerificationNumber"
                            HeaderText="Verification No." />

                        <asp:BoundField DataField="VerificationDate"
                            HeaderText="Date"
                            DataFormatString="{0:dd-MMM-yyyy}" />

                        <asp:BoundField DataField="VerificationMethod"
                            HeaderText="Method" />

                        <asp:BoundField DataField="VerificationResult"
                            HeaderText="Result" />

                        <asp:BoundField DataField="VerificationRemarks"
                            HeaderText="Auditor Remarks" />

                        <asp:BoundField DataField="VerifiedByName"
                            HeaderText="Verified By" />
                    </Columns>

                </asp:GridView>
            </div>
        </div>

    </div></div>
              </div>

</asp:Content>
