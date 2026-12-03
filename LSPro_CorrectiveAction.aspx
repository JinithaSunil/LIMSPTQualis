<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSPro_CorrectiveAction.aspx.cs" Inherits="LIMS.LSPro_CorrectiveAction" %>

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

        .required {
            color: red;
        }

        .readonly-field {
            background-color: #f8f9fa;
        }

        .lspro-grid th {
            background: #f8f5f7;
            white-space: nowrap;
        }

        .lspro-grid td {
            vertical-align: middle;
        }

        .status-label {
            font-size: 13px;
        }
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">

    <!-- Hidden References -->

    <asp:HiddenField ID="hfAuditFindingID" runat="server" />
    <asp:HiddenField ID="hfCorrectiveActionID" runat="server" />
    <asp:HiddenField ID="hfAuditPlanID" runat="server" />

      <div class="lspro-page">
    <div class="container-fluid">
        <div class="row">
            <div class="panel panel-primary">
                <div class="panel-heading">
                    <h3 class="panel-title">Corrective Action</h3>
                <p class="text-muted mb-0">
                    Stage 3 - Audit / Factory Assessment
                </p>
            </div>

            <div>
                <asp:Label ID="lblActionStatus" runat="server"
                    CssClass="badge bg-secondary status-label"
                    Text="Awaiting Response" />
            </div>

        </div>

        <asp:Label ID="lblMessage" runat="server"
            EnableViewState="false" />

        <!-- 1. Audit Finding Reference -->

        <div class="lspro-section">

            <div class="lspro-section-title">
                1. Audit Finding Reference
            </div>

            <div class="row">

                <div class="col-md-3 mb-3">
                    <label class="lspro-label">Audit Plan ID</label>
                    <asp:TextBox ID="txtAuditPlanID" runat="server"
                        CssClass="form-control readonly-field"
                        ReadOnly="true" />
                </div>

                <div class="col-md-3 mb-3">
                    <label class="lspro-label">Finding Number</label>
                    <asp:TextBox ID="txtFindingNumber" runat="server"
                        CssClass="form-control readonly-field"
                        ReadOnly="true" />
                </div>

                <div class="col-md-3 mb-3">
                    <label class="lspro-label">CAR Number</label>
                    <asp:TextBox ID="txtCARNumber" runat="server"
                        CssClass="form-control readonly-field"
                        ReadOnly="true" />
                </div>

                <div class="col-md-3 mb-3">
                    <label class="lspro-label">Revision Number</label>
                    <asp:TextBox ID="txtRevisionNumber" runat="server"
                        CssClass="form-control readonly-field"
                        ReadOnly="true" />
                </div>

                <div class="col-md-4 mb-3">
                    <label class="lspro-label">Response Due Date</label>
                    <asp:TextBox ID="txtDueDate" runat="server"
                        CssClass="form-control readonly-field"
                        TextMode="Date" ReadOnly="true" />
                </div>

                <div class="col-md-12 mb-3">
                    <label class="lspro-label">Audit Finding Description</label>
                    <asp:TextBox ID="txtFindingDescription" runat="server"
                        CssClass="form-control readonly-field"
                        TextMode="MultiLine" Rows="3"
                        ReadOnly="true" />
                </div>

            </div>

        </div>

        <!-- 2. Root Cause Analysis -->

        <div class="lspro-section">

            <div class="lspro-section-title">
                2. Root Cause Analysis
            </div>

            <div class="row">

                <div class="col-md-12 mb-3">

                    <label class="lspro-label">
                        Root Cause Analysis <span class="required">*</span>
                    </label>

                    <asp:TextBox ID="txtRootCause" runat="server"
                        CssClass="form-control"
                        TextMode="MultiLine" Rows="5"
                        placeholder="Describe the underlying reason for the nonconformity." />

                </div>

            </div>

        </div>

        <!-- 3. Correction and Corrective Action -->

        <div class="lspro-section">

            <div class="lspro-section-title">
                3. Correction and Corrective Action
            </div>

            <div class="row">

                <div class="col-md-12 mb-3">

                    <label class="lspro-label">
                        Immediate Correction / Containment
                    </label>

                    <asp:TextBox ID="txtImmediateCorrection" runat="server"
                        CssClass="form-control"
                        TextMode="MultiLine" Rows="4"
                        placeholder="Describe the immediate action taken to correct or contain the issue." />

                </div>

                <div class="col-md-12 mb-3">

                    <label class="lspro-label">
                        Corrective Action Proposed <span class="required">*</span>
                    </label>

                    <asp:TextBox ID="txtCorrectiveAction" runat="server"
                        CssClass="form-control"
                        TextMode="MultiLine" Rows="4"
                        placeholder="Describe the action planned to eliminate the root cause." />

                </div>

                <div class="col-md-12 mb-3">

                    <label class="lspro-label">
                        Preventive Action
                    </label>

                    <asp:TextBox ID="txtPreventiveAction" runat="server"
                        CssClass="form-control"
                        TextMode="MultiLine" Rows="4"
                        placeholder="Describe measures to prevent similar issues from occurring." />

                </div>

                <div class="col-md-6 mb-3">

                    <label class="lspro-label">
                        Target Completion Date
                    </label>

                    <asp:TextBox ID="txtTargetCompletionDate" runat="server"
                        CssClass="form-control"
                        TextMode="Date" />

                </div>

                <div class="col-md-6 mb-3">

                    <label class="lspro-label">
                        Manufacturer Remarks
                    </label>

                    <asp:TextBox ID="txtManufacturerRemarks" runat="server"
                        CssClass="form-control"
                        TextMode="MultiLine" Rows="2" />

                </div>

            </div>

        </div>

        <!-- 4. Supporting Evidence -->

        <div class="lspro-section">

            <div class="lspro-section-title">
                4. Supporting Evidence
            </div>

            <div class="alert alert-info">
                Upload documents, photographs, revised procedures,
                inspection records or other evidence supporting the
                corrective action.
            </div>

            <div class="row">

                <div class="col-md-5 mb-3">

                    <label class="lspro-label">
                        Document Description
                    </label>

                    <asp:TextBox ID="txtDocumentDescription" runat="server"
                        CssClass="form-control"
                        MaxLength="500"
                        placeholder="Enter document description" />

                </div>

                <div class="col-md-5 mb-3">

                    <label class="lspro-label">
                        Attachment
                    </label>

                    <asp:FileUpload ID="fuCorrectiveEvidence" runat="server"
                        CssClass="form-control" />

                    <small class="text-muted">
                        Allowed: PDF, JPG, PNG, DOC, DOCX, XLS, XLSX.
                        Maximum size: 10 MB.
                    </small>

                </div>

                <div class="col-md-2 mb-3 d-flex align-items-end">

                    <asp:Button ID="btnUploadCorrectiveEvidence" runat="server"
                        Text="Upload"
                        CssClass="btn btn-outline-primary w-100"
                        CausesValidation="false"
                        OnClick="btnUploadCorrectiveEvidence_Click" />

                </div>

            </div>

            <div class="table-responsive">

                <asp:GridView ID="gvCorrectiveEvidence" runat="server"
                    AutoGenerateColumns="False"
                    CssClass="table table-bordered table-hover lspro-grid"
                    DataKeyNames="CorrectiveActionEvidenceID"
                    EmptyDataText="No supporting evidence uploaded.">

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

                                <asp:HyperLink ID="lnkViewEvidence" runat="server"
                                    Text="View"
                                    NavigateUrl='<%# Eval("FilePath") %>'
                                    Target="_blank"
                                    CssClass="btn btn-sm btn-outline-primary" />

                                <asp:LinkButton ID="btnDeleteEvidence" runat="server"
                                    Text="Remove"
                                    CssClass="btn btn-sm btn-outline-danger"
                                    CommandName="DeleteEvidence"
                                    CommandArgument='<%# Eval("CorrectiveActionEvidenceID") %>'
                                    CausesValidation="false"
                                    OnCommand="btnDeleteEvidence_Command" />

                            </ItemTemplate>

                        </asp:TemplateField>

                    </Columns>

                </asp:GridView>

            </div>

        </div>

        <!-- 5. Submission -->

        <div class="lspro-section">

            <div class="lspro-section-title">
                5. Corrective Action Submission
            </div>

            <div class="alert alert-warning">
                Once submitted, the corrective action response will be
                available to the LSPro auditor for verification. Submitted
                revisions should remain available in the revision history.
            </div>

            <div class="d-flex justify-content-end gap-2">

                <asp:Button ID="btnClear" runat="server"
                    Text="Clear"
                    CssClass="btn btn-outline-secondary"
                    CausesValidation="false"
                    OnClick="btnClear_Click" />

                <asp:Button ID="btnSaveDraft" runat="server"
                    Text="Save Draft"
                    CssClass="btn btn-outline-primary"
                    CausesValidation="false"
                    OnClick="btnSaveDraft_Click" />

                <asp:Button ID="btnSubmitCorrectiveAction" runat="server"
                    Text="Submit Corrective Action"
                    CssClass="btn btn-primary"
                    OnClick="btnSubmitCorrectiveAction_Click" />

            </div>

        </div>

        <!-- 6. Revision History -->

        <div class="lspro-section">

            <div class="lspro-section-title">
                6. Corrective Action Revision History
            </div>

            <div class="table-responsive">

                <asp:GridView ID="gvCorrectiveActionHistory" runat="server"
                    AutoGenerateColumns="False"
                    CssClass="table table-bordered table-hover lspro-grid"
                    DataKeyNames="CorrectiveActionID"
                    EmptyDataText="No corrective action history available."
                    OnRowCommand="gvCorrectiveActionHistory_RowCommand">

                    <Columns>

                        <asp:BoundField DataField="CARNumber"
                            HeaderText="CAR Number" />

                        <asp:BoundField DataField="RevisionNumber"
                            HeaderText="Revision" />

                        <asp:BoundField DataField="SubmittedDate"
                            HeaderText="Submitted Date"
                            DataFormatString="{0:dd-MMM-yyyy}" />

                        <asp:BoundField DataField="ActionStatus"
                            HeaderText="Status" />

                        <asp:TemplateField HeaderText="Action">

                            <ItemTemplate>

                                <asp:LinkButton ID="btnViewRevision" runat="server"
                                    Text="View Revision"
                                    CssClass="btn btn-sm btn-outline-primary"
                                    CommandName="ViewRevision"
                                    CommandArgument='<%# Eval("CorrectiveActionID") %>'
                                    CausesValidation="false" />

                            </ItemTemplate>

                        </asp:TemplateField>

                    </Columns>

                </asp:GridView>

            </div>

        </div>

        <!-- 7. Verification History -->

        <div class="lspro-section">

            <div class="lspro-section-title">
                7. Auditor Verification History
            </div>

            <div class="table-responsive">

                <asp:GridView ID="gvVerificationHistory" runat="server"
                    AutoGenerateColumns="False"
                    CssClass="table table-bordered table-hover lspro-grid"
                    EmptyDataText="Corrective action has not yet been verified.">

                    <Columns>

                        <asp:BoundField DataField="VerificationDate"
                            HeaderText="Verification Date"
                            DataFormatString="{0:dd-MMM-yyyy}" />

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

    </div>
        </div>
          </div>

</asp:Content>