<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSPro_AuditFinding.aspx.cs" Inherits="LIMS.LSPro_AuditFinding" %>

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
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">

    <asp:HiddenField ID="hfAuditPlanID" runat="server" />
    <asp:HiddenField ID="hfFactoryAssessmentID" runat="server" />
    <asp:HiddenField ID="hfFactoryAssessmentDetailID" runat="server" />
    <asp:HiddenField ID="hfAuditFindingID" runat="server" />

    <div class="container-fluid">
        <div class="row">
            <div class="panel panel-primary">
                <div class="panel-heading">
                    <h3 class="panel-title">Audit Findings</h3>
                    <p class="text-muted mb-0">Stage 3 - Factory Assessment</p>
                </div>
                <asp:Label ID="lblFindingStatus" runat="server"
                    CssClass="badge bg-secondary" Text="New Finding" />
            

            <asp:Label ID="lblMessage" runat="server" EnableViewState="false" />

            <!-- Audit Reference -->
            <div class="lspro-section">
                <div class="lspro-section-title">1. Audit Reference</div>

                <div class="row">
                    <div class="col-md-3 mb-3">
                        <label class="lspro-label">Audit Plan Number</label>
                        <asp:TextBox ID="txtAuditPlanNumber" runat="server"
                            CssClass="form-control" ReadOnly="true" />
                    </div>

                    <div class="col-md-3 mb-3">
                        <label class="lspro-label">Application Number</label>
                        <asp:TextBox ID="txtApplicationNumber" runat="server"
                            CssClass="form-control" ReadOnly="true" />
                    </div>

                    <div class="col-md-3 mb-3">
                        <label class="lspro-label">Factory Name</label>
                        <asp:TextBox ID="txtFactoryName" runat="server"
                            CssClass="form-control" ReadOnly="true" />
                    </div>

                    <div class="col-md-3 mb-3">
                        <label class="lspro-label">Assessment Number</label>
                        <asp:TextBox ID="txtAssessmentNumber" runat="server"
                            CssClass="form-control" ReadOnly="true" />
                    </div>
                </div>
            </div>

            <!-- Finding Details -->
            <div class="lspro-section">
                <div class="lspro-section-title">2. Finding Details</div>

                <div class="row">

                    <div class="col-md-3 mb-3">
                        <label class="lspro-label">Finding Number</label>
                        <asp:TextBox ID="txtFindingNumber" runat="server"
                            CssClass="form-control" ReadOnly="true" />
                    </div>

                    <div class="col-md-3 mb-3">
                        <label class="lspro-label">Finding Date <span class="required">*</span></label>
                        <asp:TextBox ID="txtFindingDate" runat="server"
                            CssClass="form-control" TextMode="Date" />
                    </div>

                    <div class="col-md-3 mb-3">
                        <label class="lspro-label">Finding Type <span class="required">*</span></label>
                        <asp:DropDownList ID="ddlFindingType" runat="server"
                            CssClass="form-control">
                            <asp:ListItem Text="-- Select --" Value="" />
                            <asp:ListItem Text="Nonconformity" Value="Nonconformity" />
                            <asp:ListItem Text="Observation" Value="Observation" />
                            <asp:ListItem Text="Opportunity for Improvement" Value="OFI" />
                        </asp:DropDownList>
                    </div>

                    <div class="col-md-3 mb-3">
                        <label class="lspro-label">Severity <span class="required">*</span></label>
                        <asp:DropDownList ID="ddlSeverity" runat="server"
                            CssClass="form-control">
                            <asp:ListItem Text="-- Select --" Value="" />
                            <asp:ListItem Text="Major" Value="Major" />
                            <asp:ListItem Text="Minor" Value="Minor" />
                            <asp:ListItem Text="Other" Value="Other" />
                        </asp:DropDownList>
                    </div>

                    <div class="col-md-6 mb-3">
                        <label class="lspro-label">Finding Category</label>
                        <asp:DropDownList ID="ddlFindingCategory" runat="server"
                            CssClass="form-control">
                            <asp:ListItem Text="-- Select Category --" Value="" />
                        </asp:DropDownList>
                    </div>

                    <div class="col-md-6 mb-3">
                        <label class="lspro-label">Related Assessment Checklist Item</label>
                        <asp:DropDownList ID="ddlAssessmentChecklistItem" runat="server"
                            CssClass="form-control">
                            <asp:ListItem Text="-- Select Checklist Item --" Value="0" />
                        </asp:DropDownList>
                    </div>

                    <div class="col-md-12 mb-3">
                        <label class="lspro-label">Requirement / Clause Reference</label>
                        <asp:TextBox ID="txtRequirementReference" runat="server"
                            CssClass="form-control" MaxLength="500" />
                    </div>

                    <div class="col-md-12 mb-3">
                        <label class="lspro-label">Finding Description <span class="required">*</span></label>
                        <asp:TextBox ID="txtFindingDescription" runat="server"
                            CssClass="form-control" TextMode="MultiLine" Rows="4" />
                    </div>

                    <div class="col-md-12 mb-3">
                        <label class="lspro-label">Objective Evidence <span class="required">*</span></label>
                        <asp:TextBox ID="txtObjectiveEvidence" runat="server"
                            CssClass="form-control" TextMode="MultiLine" Rows="4" />
                    </div>

                    <div class="col-md-4 mb-3">
                        <label class="lspro-label">Response Due Date</label>
                        <asp:TextBox ID="txtResponseDueDate" runat="server"
                            CssClass="form-control" TextMode="Date" />
                    </div>

                    <div class="col-md-8 mb-3">
                        <label class="lspro-label">Auditor Remarks</label>
                        <asp:TextBox ID="txtFindingRemarks" runat="server"
                            CssClass="form-control" TextMode="MultiLine" Rows="2" />
                    </div>
                </div>
            </div>

            <!-- Evidence Attachments -->
            <div class="lspro-section">
                <div class="lspro-section-title">3. Supporting Evidence</div>

                <div class="row">
                    <div class="col-md-3 mb-3">
                        <label class="lspro-label">Evidence Type</label>
                        <asp:DropDownList ID="ddlEvidenceType" runat="server"
                            CssClass="form-select">
                            <asp:ListItem Text="-- Select --" Value="" />
                            <asp:ListItem Text="Photograph" Value="Photograph" />
                            <asp:ListItem Text="Document" Value="Document" />
                            <asp:ListItem Text="Record" Value="Record" />
                            <asp:ListItem Text="Other" Value="Other" />
                        </asp:DropDownList>
                    </div>

                    <div class="col-md-5 mb-3">
                        <label class="lspro-label">Description</label>
                        <asp:TextBox ID="txtEvidenceDescription" runat="server"
                            CssClass="form-control" MaxLength="500" />
                    </div>

                    <div class="col-md-4 mb-3">
                        <label class="lspro-label">Evidence File</label>
                        <asp:FileUpload ID="fuFindingEvidence" runat="server"
                            CssClass="form-control" />
                    </div>

                    <div class="col-md-8 mb-3">
                        <label class="lspro-label">Reference Number / Location</label>
                        <asp:TextBox ID="txtEvidenceReference" runat="server"
                            CssClass="form-control" MaxLength="500" />
                    </div>

                    <div class="col-md-4 mb-3 d-flex align-items-end">
                        <asp:Button ID="btnUploadEvidence" runat="server"
                            Text="Upload Evidence"
                            CssClass="btn btn-outline-primary"
                            CausesValidation="false"
                            OnClick="btnUploadEvidence_Click" />
                    </div>
                </div>

                <asp:GridView ID="gvFindingEvidence" runat="server"
                    AutoGenerateColumns="False"
                    CssClass="table table-bordered table-hover"
                    DataKeyNames="AuditFindingEvidenceID"
                    EmptyDataText="No evidence uploaded.">
                    <Columns>
                        <asp:BoundField DataField="EvidenceType" HeaderText="Type" />
                        <asp:BoundField DataField="EvidenceDescription" HeaderText="Description" />
                        <asp:BoundField DataField="OriginalFileName" HeaderText="File Name" />
                        <asp:BoundField DataField="ReferenceNumber" HeaderText="Reference" />
                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnDeleteEvidence" runat="server"
                                    Text="Remove" CssClass="text-danger"
                                    CommandName="DeleteEvidence"
                                    CommandArgument='<%# Eval("AuditFindingEvidenceID") %>'
                                    CausesValidation="false"
                                    OnCommand="btnDeleteEvidence_Command" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>

            <!-- Actions -->
            <div class="lspro-section">
                <div class="lspro-section-title">4. Finding Actions</div>

                <div class="d-flex justify-content-end gap-2">
                    <asp:Button ID="btnClear" runat="server" Text="Clear"
                        CssClass="btn btn-outline-secondary"
                        CausesValidation="false" OnClick="btnClear_Click" />

                    <asp:Button ID="btnSaveFinding" runat="server"
                        Text="Save Finding"
                        CssClass="btn btn-primary"
                        OnClick="btnSaveFinding_Click" />
                </div>
            </div>

            <!-- Findings List -->
            <div class="lspro-section">
                <div class="lspro-section-title">5. Findings Register</div>

                <asp:GridView ID="gvAuditFindings" runat="server"
                    AutoGenerateColumns="False"
                    CssClass="table table-bordered table-hover"
                    DataKeyNames="AuditFindingID"
                    EmptyDataText="No findings recorded."
                    OnRowCommand="gvAuditFindings_RowCommand">

                    <Columns>
                        <asp:BoundField DataField="FindingNumber" HeaderText="Finding No." />
                        <asp:BoundField DataField="FindingDate" HeaderText="Date"
                            DataFormatString="{0:dd-MMM-yyyy}" />
                        <asp:BoundField DataField="FindingType" HeaderText="Type" />
                        <asp:BoundField DataField="Severity" HeaderText="Severity" />
                        <asp:BoundField DataField="FindingDescription" HeaderText="Description" />
                        <asp:BoundField DataField="FindingStatus" HeaderText="Status" />
                        <asp:BoundField DataField="ResponseDueDate" HeaderText="Due Date"
                            DataFormatString="{0:dd-MMM-yyyy}" />

                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnEditFinding" runat="server"
                                    Text="View / Edit"
                                    CommandName="EditFinding"
                                    CommandArgument='<%# Eval("AuditFindingID") %>'
                                    CausesValidation="false" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>

        </div>
</asp:Content>
