<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSSM_CooperationAgreement.aspx.cs" Inherits="LIMS.LSSM_CooperationAgreement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="container-fluid">
        <div class="panel panel-primary">
            <div class="panel-heading">
                <h4>Cooperation Agreement - Certification of Management System</h4>
            </div>
            

            <div class="panel-body">
                <asp:Label ID="lblInquiryID" runat="server" Style="display: none;"></asp:Label>
                <asp:Label ID="lblApplicationID" runat="server" Style="display: none;"></asp:Label>
                    <!-- Second Party -->
                <!-- Second Party -->
                <div class="row">
                    <div class="panel panel-default">
                        <div class="panel-heading">
                            <h4 class="panel-title">Second Party</h4>
                        </div>
                        <div class="panel-body">
                            <div class="col-md-4">
                                <label>Representative Name <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtSecondPartyName" runat="server" CssClass="form-control" MaxLength="200" />
                                <asp:RequiredFieldValidator ID="rfvName" runat="server"
                                    ControlToValidate="txtSecondPartyName" ErrorMessage="Name is required"
                                    CssClass="text-danger" Display="Dynamic" ValidationGroup="Agreement" />
                            </div>
                            
                            <div class="col-md-4">
    <label>Department <span class="text-danger">*</span></label>
    <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="form-control">
    </asp:DropDownList>
    <asp:RequiredFieldValidator ID="rfvDept" runat="server"
        ControlToValidate="ddlDepartment" InitialValue=""
        ErrorMessage="Department is required"
        CssClass="text-danger" Display="Dynamic" ValidationGroup="Agreement" />
</div>
                            <div class="col-md-4">
                                <label>Position <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtPosition" runat="server" CssClass="form-control" MaxLength="200" />
                                <asp:RequiredFieldValidator ID="rfvPosition" runat="server"
                                    ControlToValidate="txtPosition" ErrorMessage="Position is required"
                                    CssClass="text-danger" Display="Dynamic" ValidationGroup="Agreement" />
                            </div>

                            <div class="col-md-4">
                                <label>Company Name <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtCompany" runat="server" CssClass="form-control" MaxLength="300" />
                                <asp:RequiredFieldValidator ID="rfvCompany" runat="server"
                                    ControlToValidate="txtCompany" ErrorMessage="Company name is required"
                                    CssClass="text-danger" Display="Dynamic" ValidationGroup="Agreement" />
                            </div>



                            <div class="col-md-4">
    <label>Agreement Date <span class="text-danger">*</span></label>
    <asp:TextBox ID="txtAgreementDate" runat="server" CssClass="form-control" TextMode="Date" />
    <asp:RequiredFieldValidator ID="rfvDate" runat="server"
        ControlToValidate="txtAgreementDate" ErrorMessage="Date is required"
        CssClass="text-danger" Display="Dynamic" ValidationGroup="Agreement" />
</div>
<div class="col-md-4">
    <label>Office Address</label>
    <asp:TextBox ID="txtOffice" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="500" />
</div>
<div class="col-md-4">
    <label>Factory Address</label>
    <asp:TextBox ID="txtFactory" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="500" />
</div>
                        </div>
                    </div>
                </div>
                





                <!-- Standards -->
   <asp:CheckBoxList ID="chkStandards" runat="server" RepeatDirection="Horizontal" RepeatColumns="3">
</asp:CheckBoxList>
<asp:CustomValidator ID="cvStandards" runat="server"
    ErrorMessage="Select at least one standard"
    OnServerValidate="cvStandards_ServerValidate"
    CssClass="text-danger" Display="Dynamic" ValidationGroup="Agreement" />

                <!-- Buttons -->
                <div class="row">
                    <div class="col-md-12" style="margin-bottom: 15px;">
                        <asp:Button ID="btnSave" runat="server" Text="Save Draft"
                            CssClass="btn btn-primary" ValidationGroup="Agreement"
                            OnClick="btnSave_Click" />

                        <asp:Button ID="btnSubmit" runat="server" Text="Submit &amp; Open PDF"
                            CssClass="btn btn-success" ValidationGroup="Agreement"
                            OnClientClick="document.forms[0].target='_blank'; setTimeout(function(){ document.forms[0].target=''; }, 1000);"
                            OnClick="btnSubmit_Click" />

                        <asp:HyperLink ID="hlPdf" runat="server" Target="_blank" Visible="false"
                            Text="Open last PDF" CssClass="btn btn-default" />
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        function validateStandards(sender, args) {
            var inputs = document.getElementById('<%= chkStandards.ClientID %>').getElementsByTagName('input');
            args.IsValid = false;
            for (var i = 0; i < inputs.length; i++) {
                if (inputs[i].checked) { args.IsValid = true; break; }
            }
        }
    </script>
</asp:Content>