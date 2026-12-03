<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSSM_ApplicationVerification.aspx.cs" Inherits="LIMS.LSSM_ApplicationVerification" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="container-fluid">

        <div class="panel panel-primary">
            <div class="panel-heading">
                <h4>Application Verification</h4>
            </div>

            <div class="panel-body">
                <asp:MultiView ID="mvWizard" runat="server">
                    <asp:View ID="vwApplicationVerification" runat="server">
                         <asp:HiddenField ID="hdnInquiryId" runat="server" />

                <div class="row">
                            <div class="col-md-3">
                                <label>Application No</label>
                                <asp:TextBox ID="txtApplicationNo" runat="server"
                                    CssClass="form-control" ReadOnly="true" />
                            </div>

                            <div class="col-md-3">
                                <label>Customer</label>
                                <asp:TextBox ID="txtCustomer" runat="server"
                                    CssClass="form-control" ReadOnly="true" />
                            </div>

                            <div class="col-md-3">
                                <label>Contact Person <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddlContactPerson" runat="server"
                                    CssClass="form-control"
                                    AutoPostBack="true"
                                    CausesValidation="false"
                                    OnSelectedIndexChanged="ddlContactPerson_SelectedIndexChanged">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvContact" runat="server"
                                    ControlToValidate="ddlContactPerson" InitialValue="Select Person"
                                    ErrorMessage="Select a contact person"
                                    CssClass="text-danger" Display="Dynamic" ValidationGroup="Verification" />
                            </div>

                            <div class="col-md-3">
                                <label>Telephone <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtTelephone" runat="server" CssClass="form-control" />
                                <asp:RequiredFieldValidator ID="rfvTelephone" runat="server"
                                    ControlToValidate="txtTelephone"
                                    ErrorMessage="Telephone is required"
                                    CssClass="text-danger" Display="Dynamic" ValidationGroup="Verification" />
                            </div>
                        </div>


                        <div class="row">

                            <div class="col-md-4">
                                <label>Email</label>
                                <asp:TextBox ID="txtEmail"
                                    runat="server"
                                    CssClass="form-control" />
                            </div>

                            <div class="col-md-4">
                                <label>NACE Code</label>
                                <asp:Textbox ID="txtNACE"
                                    runat="server"
                                    CssClass="form-control" />
                            </div>

                            <div class="col-md-4">
                                <label>Audit Language</label>
                                <asp:DropDownList ID="ddlLanguage"
                                    runat="server"
                                    CssClass="form-control">
                                    <asp:ListItem>English</asp:ListItem>
                                    <asp:ListItem>Bahasa Indonesia</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                        </div>
                        <br />
                        <div class="row">
                            <div class="panel panel-default">
                                <div class="panel-heading">

                                    <h4>Certification Details</h4>
                                </div>


                                <div class="panel-body">
                                                                                         <asp:HiddenField ID="hdInquiryId" runat="server" />
                                    
                                                            <asp:HiddenField ID="hfApplicationID" runat="server" />
                                    
                                                            <asp:HiddenField ID="hdCustomerMasterID" runat="server" />
                                    <!-- ================================================= -->
                                    <!-- Certification -->
                                    <!-- ================================================= -->


                                    <div class="col-md-6">

                                        <label>Certification Status</label>

                                        <asp:RadioButtonList ID="rblStatus"
                                            runat="server"
                                            RepeatColumns="2">

                                            <asp:ListItem>Initial Certification</asp:ListItem>

                                            <asp:ListItem>Re-Certification</asp:ListItem>

                                            <asp:ListItem>Scope Extension</asp:ListItem>

                                            <asp:ListItem>Scope Reduction</asp:ListItem>

                                            <asp:ListItem>Transfer Certification</asp:ListItem>

                                        </asp:RadioButtonList>

                                    </div>

                                    <div class="col-md-6">

                                        <label>Certification Type</label>

                                        <asp:RadioButtonList ID="rblType"
                                            runat="server"
                                            RepeatDirection="Horizontal">

                                            <asp:ListItem>Single Site</asp:ListItem>

                                            <asp:ListItem>Multi Site</asp:ListItem>

                                        </asp:RadioButtonList>

                                    </div>

                                    <div class="col-md-6">
                                        <label>Certification Standard</label>

                                        <asp:CheckBoxList ID="chkStandard"
                                            runat="server"
                                            RepeatColumns="2">

                                            <asp:ListItem>ISO 9001:2015</asp:ListItem>

                                            <asp:ListItem>ISO 14001:2015</asp:ListItem>

                                            <asp:ListItem>ISO 45001:2018</asp:ListItem>

                                            <asp:ListItem>Integrated Management System</asp:ListItem>

                                        </asp:CheckBoxList>

                                        <div class="mt-3">

                                            <label>Certification Scope</label>

                                            <asp:TextBox ID="txtScope"
                                                runat="server"
                                                TextMode="MultiLine"
                                                Rows="4"
                                                CssClass="form-control" />

                                        </div>

                                    </div>
                                </div>

                            </div>
                        </div>
                        <asp:Label ID="lblInquiryID" runat="server" Style="display: none;"></asp:Label>
<asp:Label ID="lblApplicationID" runat="server" Style="display: none;"></asp:Label>
                        <!-- ================================================= -->
                        <!-- Conflict of Interest -->
                        <!-- ================================================= -->

         <div class="row">
    <div class="panel panel-default">
        <div class="panel-heading"><h4 class="panel-title">Impartiality / Conflict of Interest</h4></div>
        <div class="panel-body">
            <div class="col-md-6">
                <label>1. Does the client receive management system consultation from an institution related to PT Qualis?</label>
                <asp:RadioButtonList ID="rblConsultancy" runat="server" RepeatDirection="Horizontal">
                    <asp:ListItem>Yes</asp:ListItem>
                    <asp:ListItem>No</asp:ListItem>
                </asp:RadioButtonList>
                <label>If yes, explain and the solution</label>
                <asp:TextBox ID="txtConsultancyRemarks" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control" />
            </div>
            <div class="col-md-6">
                <label>2. Is there a relationship between the client and PT Qualis?</label>
                <asp:RadioButtonList ID="rblRelationship" runat="server" RepeatDirection="Horizontal">
                    <asp:ListItem>Yes</asp:ListItem>
                    <asp:ListItem>No</asp:ListItem>
                </asp:RadioButtonList>
                <label>If yes, explain and the solution</label>
                <asp:TextBox ID="txtRelationshipRemarks" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control" />
            </div>
        </div>
    </div>
</div>

                        <!-- ================================================= -->
                        <!-- Organization -->
                        <!-- ================================================= -->

                        <div class="row">
                            <div class="panel panel-default">
                                <div class="panel-heading">
                                    <h4 class="panel-title">Organization Information
                                    </h4>
                                </div>
                                <div class="panel-body">

                                    <div class="col-md-4">

                                        <label>Audit Location</label>

                                        <asp:TextBox
                                            ID="txtAuditLocation"
                                            runat="server"
                                            CssClass="form-control" />

                                    </div>

                                    <div class="col-md-4">

                                        <label>Number of Employees</label>

                                        <asp:TextBox
                                            ID="txtEmployees"
                                            runat="server"
                                            CssClass="form-control" />

                                    </div>

                                    <div class="col-md-4">

                                        <label>Work Location</label>

                                        <asp:DropDownList
                                            ID="ddlLocation"
                                            runat="server"
                                            CssClass="form-control">

                                            <asp:ListItem>Onsite</asp:ListItem>

                                            <asp:ListItem>Offsite</asp:ListItem>

                                            <asp:ListItem>Permanent</asp:ListItem>

                                            <asp:ListItem>Temporary</asp:ListItem>

                                        </asp:DropDownList>

                                    </div>

                                    <div class="col-md-12">
                                        <div class="mt-3">

                                            <label>Main Process / Activity</label>

                                            <asp:TextBox
                                                ID="txtProcess"
                                                runat="server"
                                                TextMode="MultiLine"
                                                Rows="4"
                                                CssClass="form-control" />

                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
    <div class="panel panel-default">
        <div class="panel-heading"><h4 class="panel-title">Audit Assessment</h4></div>
        <div class="panel-body">
            <div class="col-md-6">
                <label>Audited Work Shifts</label>
                <asp:CheckBoxList ID="chkShifts" runat="server" RepeatDirection="Horizontal">
                    <asp:ListItem Value="NonShift">Non-shift</asp:ListItem>
                    <asp:ListItem Value="Shift1">Shift 1</asp:ListItem>
                    <asp:ListItem Value="Shift2">Shift 2</asp:ListItem>
                    <asp:ListItem Value="Shift3">Shift 3</asp:ListItem>
                </asp:CheckBoxList>
            </div>
            <div class="col-md-6">
                <label>Complexity of ISO 9001</label>
                <asp:RadioButtonList ID="rblComplexity" runat="server" RepeatColumns="2">
                    <asp:ListItem Value="SmallSimple">Small Simple</asp:ListItem>
                    <asp:ListItem Value="SmallComplex">Small Complex</asp:ListItem>
                    <asp:ListItem Value="LargeSimple">Large Simple</asp:ListItem>
                    <asp:ListItem Value="LargeComplex">Large Complex</asp:ListItem>
                </asp:RadioButtonList>
            </div>
            <div class="col-md-6">
                <label>ISO 9001 Risk Level</label>
                <asp:RadioButtonList ID="rblRisk9001" runat="server" RepeatDirection="Horizontal">
                    <asp:ListItem>Low</asp:ListItem>
                    <asp:ListItem>Medium</asp:ListItem>
                    <asp:ListItem>High</asp:ListItem>
                </asp:RadioButtonList>
            </div>
            <div class="col-md-6">
                <label>ISO 45001 Risk Complexity</label>
                <asp:RadioButtonList ID="rblRisk45001" runat="server" RepeatDirection="Horizontal">
                    <asp:ListItem>Low</asp:ListItem>
                    <asp:ListItem>Medium</asp:ListItem>
                    <asp:ListItem>High</asp:ListItem>
                </asp:RadioButtonList>
            </div>
        </div>
    </div>
</div>
                        <!-- ================================================= -->
                        <!-- Audit Planning -->
                        <!-- ================================================= -->

                        <div class="row">
                            <div class="panel panel-default">
                                <div class="panel-heading">
                                    <h4 class="panel-title">Audit Planning
                                    </h4>
                                </div>
                                <div class="panel-body">

                                    <div class="col-md-3">

                                        <label>Total Mandays</label>

                                        <asp:TextBox
                                            ID="txtMandays"
                                            runat="server"
                                            CssClass="form-control" />

                                    </div>

                                    <div class="col-md-3">

                                        <label>Stage I</label>

                                        <asp:TextBox
                                            ID="txtStage1"
                                            runat="server"
                                            CssClass="form-control" />

                                    </div>

                                    <div class="col-md-3">

                                        <label>Stage II</label>

                                        <asp:TextBox
                                            ID="txtStage2"
                                            runat="server"
                                            CssClass="form-control" />

                                    </div>

                                    <div class="col-md-3">

                                        <label>Additional Days</label>

                                        <asp:TextBox
                                            ID="txtAdditional"
                                            runat="server"
                                            CssClass="form-control" />

                                    </div>


                                    <div class="col-md-12">
                                        <div class="mt-3">

                                            <label>Justification</label>

                                            <asp:TextBox
                                                ID="txtReason"
                                                runat="server"
                                                TextMode="MultiLine"
                                                Rows="3"
                                                CssClass="form-control" />

                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <!-- ================================================= -->
                        <!-- Decision -->
                        <!-- ================================================= -->

                        <div class="row">
                            <div class="panel panel-default">
                                <div class="panel-heading">
                                    <h4 class="panel-title">Application Decision
                                    </h4>
                                </div>
                                <div class="panel-body">
                                    <div class="col-md-6">

                                        <label>Competence Available?</label>

                                        <asp:RadioButtonList
                                            ID="rblCompetence"
                                            runat="server"
                                            RepeatDirection="Horizontal">

                                            <asp:ListItem>Yes</asp:ListItem>

                                            <asp:ListItem>No</asp:ListItem>

                                        </asp:RadioButtonList>

                                    </div>

                                    <div class="col-md-6">

                                        <label>Decision</label>

                                        <asp:RadioButtonList
                                            ID="rblDecision"
                                            runat="server"
                                            RepeatDirection="Horizontal">

                                            <asp:ListItem>Approved</asp:ListItem>

                                            <asp:ListItem>Rejected</asp:ListItem>

                                        </asp:RadioButtonList>

                                    </div>

                                    <div class="col-md-6">

                                        <div class="mt-3">

                                            <label>Decision Remarks</label>

                                            <asp:TextBox
                                                ID="txtDecisionRemarks"
                                                runat="server"
                                                TextMode="MultiLine"
                                                Rows="4"
                                                CssClass="form-control" />

                                        </div>

                                    </div>
                                    <div class="col-md-6">
    <label>Is there any NGO personnel who could be biased towards the applicant?</label>
    <asp:RadioButtonList ID="rblNGO" runat="server" RepeatDirection="Horizontal">
        <asp:ListItem>Yes</asp:ListItem>
        <asp:ListItem>No</asp:ListItem>
    </asp:RadioButtonList>
    <label>If any, name of the relevant personnel</label>
    <asp:TextBox ID="txtNGOPersonnel" runat="server" TextMode="MultiLine" Rows="2" CssClass="form-control" />
</div>
                                </div>
                            </div>
                        </div>
                                          <!-- ================================================= -->
                        <!-- Save -->
                        <!-- ================================================= -->
                        <div class="row">
                            <div class="col-md-12 text-right" style="margin-bottom: 15px;">
                                <asp:Button
                                    ID="btnSaveVerification"
                                    runat="server"
                                    Text="Save Verification"
                                    CssClass="btn btn-success"
                                    OnClick="btnSaveVerification_Click" />
                            </div>
                        </div>

                        <!-- ================================================= -->
                        <!-- Word / PDF -->
                        <!-- ================================================= -->
                        <div class="row">
                            <div class="panel panel-default">
                                <div class="panel-heading">
                                    <h4 class="panel-title">Verification Form (Word / PDF)</h4>
                                </div>
                                <div class="panel-body">
                                    <div class="col-md-3">
                                        <label>1. Download the filled form</label><br />
                                        <asp:Button
                                            ID="btnDownloadWord"
                                            runat="server"
                                            Text="Download Word"
                                            CssClass="btn btn-warning"
                                            OnClick="btnDownloadWord_Click" />
                                    </div>

                                    <div class="col-md-5">
                                        <label>2. Upload the edited Word file</label><br />
                                        <asp:FileUpload ID="fuVerificationWord" runat="server" accept=".docx" />
                                    </div>

                                    <div class="col-md-4">
                                        <label>&nbsp;</label><br />
                                        <asp:Button
                                            ID="btnUploadVerification"
                                            runat="server"
                                            Text="Upload"
                                            CssClass="btn btn-primary"
                                            OnClick="btnUploadVerification_Click" />
                                        <asp:HyperLink
                                            ID="hlVerificationPdf"
                                            runat="server"
                                            Target="_blank"
                                            Visible="false"
                                            Text="Open PDF"
                                            CssClass="btn btn-success" />
                                    </div>
                                </div>
                            </div>
                        </div>
                        <asp:Button
    ID="btnSubmitApplication"
    runat="server"
    Text="Submit"
    CssClass="btn btn-danger"
    Visible="false"
    OnClientClick="return confirm('Submit this verification?');"
    OnClick="btnSubmitApplication_Click" />
                    </asp:View>
                </asp:MultiView>
            </div>
        </div>
    </div>


</asp:Content>
