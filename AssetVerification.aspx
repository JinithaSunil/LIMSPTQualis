<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="AssetVerification.aspx.cs" Inherits="LIMS.AssetVerification" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Asset Verification</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="row clearfix">
        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
            <div class="card">
                <hr class="violet">
                <div class="header">
                    <div class="row">
                        <div class="col-sm-6">
                            <h2>ASSET PHYSICAL VERIFICATION</h2>
            <small class="text-muted">Verify asset existence, location and condition</small>
        </div>
        <asp:Button ID="btnNew" runat="server" Text="+ New Verification"
            CssClass="btn btn-primary" CausesValidation="false"
            OnClick="btnNew_Click" />
    </div>

    <asp:HiddenField ID="hdnVerificationID" runat="server" />
                    </div>
    <div class="card mb-4" style="padding:2%">
        <div class="card-header">
            <h5 class="mb-0">Verification Information</h5>
        </div>
        <div class="card-body">
            <div class="row g-3">

                <div class="col-md-3">
                    <label>Verification Number</label>
                    <asp:TextBox ID="txtVerificationNo" runat="server"
                        CssClass="form-control" ReadOnly="true" />
                </div>

                <div class="col-md-3">
                    <label>Verification Date *</label>
                    <asp:TextBox ID="txtVerificationDate" runat="server"
                        CssClass="form-control" TextMode="Date" />
                </div>

                <div class="col-md-3">
                    <label>Location</label>
                    <asp:DropDownList ID="ddlLocation" runat="server"
                        CssClass="form-control" />
                </div>

                <div class="col-md-3">
                    <label>Verified By (User ID)</label>
                    <asp:TextBox ID="txtVerifiedBy" runat="server"
                        CssClass="form-control" TextMode="Number" />
                </div>

                <div class="col-md-12">
                    <label>Remarks</label>
                    <asp:TextBox ID="txtRemarks" runat="server"
                        CssClass="form-control" TextMode="MultiLine" Rows="2" />
                </div>

            </div>

            <div class="mt-3">
                <asp:Button ID="btnLoadAssets" runat="server"
                    Text="Load Assets for Verification"
                    CssClass="btn btn-outline-primary"
                    CausesValidation="false" OnClick="btnLoadAssets_Click" />
            </div>
        </div>
    </div>

    <div class="card mb-4" style="padding:2%">
        <div class="card-header d-flex justify-content-between align-items-center">
            <h5 class="mb-0">Physical Verification Details</h5>
            <asp:Label ID="lblAssetCount" runat="server" CssClass="text-muted" />
        </div>

        <div class="card-body">
            <div class="table-responsive">

                <asp:GridView ID="gvVerification" runat="server"
                    AutoGenerateColumns="false"
                    CssClass="table table-bordered table-hover"
                    DataKeyNames="AssetID"
                    EmptyDataText="Load assets to begin verification.">

                    <Columns>

                        <asp:BoundField DataField="AssetCode" HeaderText="Asset Code" />
                        <asp:BoundField DataField="AssetName" HeaderText="Asset Name" />
                        <asp:BoundField DataField="ExpectedLocation" HeaderText="Expected Location" />

                        <asp:TemplateField HeaderText="Actual Location ID">
                            <ItemTemplate>
                                <asp:TextBox ID="txtActualLocationID" runat="server"
                                    CssClass="form-control"
                                    Text='<%# Eval("ExpectedLocationID") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Physical Status">
                            <ItemTemplate>
                                <asp:DropDownList ID="ddlPhysicalStatus" runat="server"
                                    CssClass="form-control">
                                    <asp:ListItem Value="Pending">Pending</asp:ListItem>
                                    <asp:ListItem Value="Verified">Verified</asp:ListItem>
                                    <asp:ListItem Value="Missing">Missing</asp:ListItem>
                                    <asp:ListItem Value="Relocated">Relocated</asp:ListItem>
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Condition">
                            <ItemTemplate>
                                <asp:DropDownList ID="ddlCondition" runat="server"
                                    CssClass="form-control">
                                    <asp:ListItem Value="">-- Select --</asp:ListItem>
                                    <asp:ListItem Value="Good">Good</asp:ListItem>
                                    <asp:ListItem Value="Fair">Fair</asp:ListItem>
                                    <asp:ListItem Value="Damaged">Damaged</asp:ListItem>
                                    <asp:ListItem Value="UnderRepair">Under Repair</asp:ListItem>
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Remarks">
                            <ItemTemplate>
                                <asp:TextBox ID="txtDetailRemarks" runat="server"
                                    CssClass="form-control"
                                    Text='<%# Eval("Remarks") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>
                </asp:GridView>

            </div>
        </div>
    </div>

    <div class="card">
        <div class="card-body">

            <asp:Button ID="btnSaveDraft" runat="server"
                Text="Save Draft" CssClass="btn btn-primary"
                OnClick="btnSaveDraft_Click" />

            <asp:Button ID="btnSubmit" runat="server"
                Text="Submit Verification"
                CssClass="btn btn-success"
                OnClick="btnSubmit_Click" />

            <asp:Button ID="btnClear" runat="server"
                Text="Clear" CssClass="btn btn-outline-secondary"
                CausesValidation="false" OnClick="btnClear_Click" />

            <asp:Label ID="lblMessage" runat="server"
                CssClass="d-block mt-3" />

        </div>
    </div>

</div></div></div>

</asp:Content>

