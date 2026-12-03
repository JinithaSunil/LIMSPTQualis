<%@ Page Title="Factory Assessment" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master"
    AutoEventWireup="true"
    CodeBehind="LSPro_FactoryAssessment.aspx.cs"
    Inherits="LIMS.LSPro_FactoryAssessment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
                .shadow-sm {
    box-shadow: 0 2px 10px rgba(0, 0, 0, 0.2);
}
        .assessment-section {
            margin-bottom: 22px;
            padding: 18px;
            border: 1px solid #e5e5e5;
            border-radius: 6px;
            background: #fff;
        }

            .assessment-section h5 {
                color: #b34788;
                font-weight: 600;
                margin-bottom: 18px;
            }

        .field-label {
            font-weight: 600;
            color: #555;
            margin-bottom: 5px;
        }

        .assessment-section .form-group {
            margin-bottom: 15px;
        }

        .assessment-grid th {
            background: #f7f3f6;
            color: #555;
            vertical-align: middle;
        }

        .assessment-grid td {
            vertical-align: top;
        }

        .assessment-grid textarea {
            min-width: 150px;
            min-height: 65px;
        }

        .assessment-actions {
            margin-top: 20px;
            text-align: right;
        }

        .assessment-status {
            font-weight: 600;
            color: #b34788;
        }

        .required-field {
            color: red;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="lspro-page">
    <div class="container-fluid">
        <div class="row">
            <div class="panel panel-primary">
                <div class="panel-heading">
                    <h3 class="panel-title">Factory Assessment</h3>
                    <p class="text-muted">
                        Stage 3 - Audit / Factory Assessment               
                    </p>
                </div>

                <div class="col-md-4 text-right">
                    <asp:Label ID="lblAssessmentStatus"
                        runat="server"
                        CssClass="assessment-status"
                        Text="Draft" />
                </div>

            <asp:HiddenField ID="hfAuditPlanID" runat="server" />
            <asp:HiddenField ID="hfFactoryAssessmentID" runat="server" />

            <asp:Label ID="lblMessage"
                runat="server"
                EnableViewState="false" />

            <!-- AUDIT REFERENCE -->

            <div class="assessment-section shadow-sm">

                <h5>1. Audit Reference Details</h5>

                <div class="row">

                    <div class="col-md-3 form-group">
                        <div class="field-label">Audit Plan Number</div>
                        <asp:TextBox ID="txtAuditPlanNumber"
                            runat="server"
                            CssClass="form-control"
                            ReadOnly="true" />
                    </div>

                    <div class="col-md-3 form-group">
                        <div class="field-label">Application Number</div>
                        <asp:TextBox ID="txtApplicationNumber"
                            runat="server"
                            CssClass="form-control"
                            ReadOnly="true" />
                    </div>

                    <div class="col-md-3 form-group">
                        <div class="field-label">Manufacturer</div>
                        <asp:TextBox ID="txtManufacturer"
                            runat="server"
                            CssClass="form-control"
                            ReadOnly="true" />
                    </div>

                    <div class="col-md-3 form-group">
                        <div class="field-label">Factory Name</div>
                        <asp:TextBox ID="txtFactoryName"
                            runat="server"
                            CssClass="form-control"
                            ReadOnly="true" />
                    </div>

                    <div class="col-md-12 form-group">
                        <div class="field-label">Factory Address</div>
                        <asp:TextBox ID="txtFactoryAddress"
                            runat="server"
                            CssClass="form-control"
                            TextMode="MultiLine"
                            Rows="2"
                            ReadOnly="true" />
                    </div>

                </div>
            </div>

            <!-- ASSESSMENT DETAILS -->

            <div class="assessment-section shadow-sm">

                <h5>2. Assessment Details</h5>

                <div class="row">

                    <div class="col-md-3 form-group">
                        <div class="field-label">Assessment Number</div>
                        <asp:TextBox ID="txtAssessmentNumber"
                            runat="server"
                            CssClass="form-control"
                            ReadOnly="true" />
                    </div>

                    <div class="col-md-3 form-group">
                        <div class="field-label">Assessment Type</div>
                        <asp:DropDownList ID="ddlAssessmentType"
                            runat="server"
                            CssClass="form-control">
                            <asp:ListItem Text="-- Select --" Value="" />
                            <asp:ListItem Text="Initial Assessment" Value="Initial" />
                            <asp:ListItem Text="Surveillance Assessment" Value="Surveillance" />
                            <asp:ListItem Text="Renewal Assessment" Value="Renewal" />
                            <asp:ListItem Text="Special Assessment" Value="Special" />
                            <asp:ListItem Text="Follow-up Assessment" Value="FollowUp" />
                        </asp:DropDownList>
                    </div>

                    <div class="col-md-3 form-group">
                        <div class="field-label">Assessment Start Date</div>
                        <asp:TextBox ID="txtAssessmentStartDate"
                            runat="server"
                            CssClass="form-control"
                            TextMode="Date" />
                    </div>

                    <div class="col-md-3 form-group">
                        <div class="field-label">Assessment End Date</div>
                        <asp:TextBox ID="txtAssessmentEndDate"
                            runat="server"
                            CssClass="form-control"
                            TextMode="Date" />
                    </div>

                    <div class="col-md-6 form-group">
                        <div class="field-label">Factory Representative</div>
                        <asp:TextBox ID="txtFactoryRepresentative"
                            runat="server"
                            CssClass="form-control"
                            MaxLength="150" />
                    </div>

                    <div class="col-md-6 form-group">
                        <div class="field-label">Assessment Remarks</div>
                        <asp:TextBox ID="txtAssessmentRemarks"
                            runat="server"
                            CssClass="form-control"
                            TextMode="MultiLine"
                            Rows="2" />
                    </div>

                </div>
            </div>

            <!-- CHECKLIST -->

            <div class="assessment-section shadow-sm">

                <h5>3. Factory Assessment Checklist</h5>

                <p class="text-muted">
                    Evaluate each applicable requirement and record objective
                observations and evidence. Checklist requirements should be
                loaded from the applicable certification scheme.
           
                </p>

                <div class="table-responsive">

                    <asp:GridView ID="gvAssessmentChecklist"
                        runat="server"
                        AutoGenerateColumns="false"
                        CssClass="table table-bordered assessment-grid"
                        DataKeyNames="ChecklistItemID,RequirementReference,AssessmentRequirement"
                        EmptyDataText="No checklist requirements available."
                        OnRowCommand="gvAssessmentChecklist_RowCommand">

                        <Columns>

                            <asp:TemplateField HeaderText="Sl. No.">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                                <ItemStyle Width="55px" />
                            </asp:TemplateField>

                            <asp:BoundField
                                DataField="RequirementReference"
                                HeaderText="Reference" />

                            <asp:BoundField
                                DataField="AssessmentRequirement"
                                HeaderText="Assessment Requirement" />

                            <asp:TemplateField HeaderText="Compliance Status">
                                <ItemTemplate>
                                    <asp:DropDownList ID="ddlComplianceStatus"
                                        runat="server"
                                        CssClass="form-control"
                                        SelectedValue='<%# Eval("ComplianceStatus") == DBNull.Value || Convert.ToString(Eval("ComplianceStatus")) == "" ? "" : Eval("ComplianceStatus") %>'>

                                        <asp:ListItem Text="-- Select --" Value="" />
                                        <asp:ListItem Text="Compliant" Value="Compliant" />
                                        <asp:ListItem Text="Non-Compliant" Value="NonCompliant" />
                                        <asp:ListItem Text="Partially Compliant" Value="PartiallyCompliant" />
                                        <asp:ListItem Text="Not Applicable" Value="NotApplicable" />
                                        <asp:ListItem Text="Not Verified" Value="NotVerified" />

                                    </asp:DropDownList>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Auditor Observation">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtAuditorObservation"
                                        runat="server"
                                        CssClass="form-control"
                                        TextMode="MultiLine"
                                        Rows="2"
                                        Text='<%# Bind("AuditorObservation") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Evidence Reference">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtEvidenceReference"
                                        runat="server"
                                        CssClass="form-control"
                                        Text='<%# Bind("EvidenceReference") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Finding">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnRaiseFinding"
                                        runat="server"
                                        Text="Raise Finding"
                                        CssClass="btn btn-sm btn-outline-danger"
                                        CommandName="RaiseFinding"
                                        CommandArgument='<%# Eval("ChecklistItemID") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>

                    </asp:GridView>

                </div>

                <asp:Button ID="btnSaveChecklist"
                    runat="server"
                    Text="Save Checklist"
                    CssClass="btn btn-outline-primary"
                    OnClick="btnSaveChecklist_Click" />

            </div>

            <!-- ASSESSMENT SUMMARY -->

            <div class="assessment-section shadow-sm">

                <h5>4. Assessment Summary</h5>

                <div class="row">

                    <div class="col-md-6 form-group">
                        <div class="field-label">Strengths</div>
                        <asp:TextBox ID="txtStrengths"
                            runat="server"
                            CssClass="form-control"
                            TextMode="MultiLine"
                            Rows="3" />
                    </div>

                    <div class="col-md-6 form-group">
                        <div class="field-label">General Observations</div>
                        <asp:TextBox ID="txtGeneralObservations"
                            runat="server"
                            CssClass="form-control"
                            TextMode="MultiLine"
                            Rows="3" />
                    </div>

                    <div class="col-md-6 form-group">
                        <div class="field-label">Auditor Conclusion</div>
                        <asp:TextBox ID="txtAuditorConclusion"
                            runat="server"
                            CssClass="form-control"
                            TextMode="MultiLine"
                            Rows="3" />
                    </div>

                    <div class="col-md-6 form-group">
                        <div class="field-label">Assessment Recommendation</div>
                        <asp:DropDownList ID="ddlAssessmentRecommendation"
                            runat="server"
                            CssClass="form-control">

                            <asp:ListItem Text="-- Select Recommendation --" Value="" />
                            <asp:ListItem Text="Recommend Approval" Value="RecommendApproval" />
                            <asp:ListItem Text="Recommend Approval Subject to Corrective Action" Value="ConditionalApproval" />
                            <asp:ListItem Text="Further Assessment Required" Value="FurtherAssessment" />
                            <asp:ListItem Text="Do Not Recommend" Value="DoNotRecommend" />

                        </asp:DropDownList>
                    </div>

                </div>
            </div>

            <!-- ACTIONS -->

            <div class="assessment-actions shadow-sm">

                <asp:Button ID="btnClear"
                    runat="server"
                    Text="Clear"
                    CssClass="btn btn-secondary"
                    CausesValidation="false"
                    OnClick="btnClear_Click" />

                <asp:Button ID="btnSaveDraft"
                    runat="server"
                    Text="Save Draft"
                    CssClass="btn btn-outline-primary"
                    OnClick="btnSaveDraft_Click" />

                <asp:Button ID="btnSubmitAssessment"
                    runat="server"
                    Text="Submit Assessment"
                    CssClass="btn btn-primary"
                    OnClick="btnSubmitAssessment_Click"
                    OnClientClick="return confirm('Submit this factory assessment?');" />

            </div>

            <!-- ASSESSMENT HISTORY -->

            <div class="assessment-section  shadow-sm mt-4">

                <h5>5. Assessment History</h5>

                <div class="table-responsive">

                    <asp:GridView ID="gvAssessmentHistory"
                        runat="server"
                        AutoGenerateColumns="false"
                        CssClass="table table-bordered table-striped"
                        EmptyDataText="No assessment history available.">

                        <Columns>

                            <asp:BoundField
                                DataField="AssessmentNumber"
                                HeaderText="Assessment Number" />

                            <asp:BoundField
                                DataField="AssessmentType"
                                HeaderText="Assessment Type" />

                            <asp:BoundField
                                DataField="AssessmentStartDate"
                                HeaderText="Start Date"
                                DataFormatString="{0:dd-MMM-yyyy}" />

                            <asp:BoundField
                                DataField="AssessmentEndDate"
                                HeaderText="End Date"
                                DataFormatString="{0:dd-MMM-yyyy}" />

                            <asp:BoundField
                                DataField="AssessmentStatus"
                                HeaderText="Status" />

                            <asp:BoundField
                                DataField="CreatedDate"
                                HeaderText="Created Date"
                                DataFormatString="{0:dd-MMM-yyyy}" />

                        </Columns>

                    </asp:GridView>

                </div>
            </div>
            </div>
        </div>
        </div>
        </div>
</asp:Content>
