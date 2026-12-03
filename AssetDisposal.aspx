<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="AssetDisposal.aspx.cs"
    MasterPageFile="~/PTQualisMaster.Master"
    Inherits="LIMS.AssetDisposal" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Asset Disposal</title>
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <style>
        .page-title {
            font-size: 22px;
            font-weight: 600;
            margin-bottom: 20px;
        }

        .section-title {
            font-size: 16px;
            font-weight: 600;
            margin-bottom: 15px;
        }

        .form-label {
            font-weight: 500;
            margin-bottom: 5px;
        }

        .summary-box {
            background: #f7f7fb;
            border: 1px solid #e5e5ed;
            border-radius: 6px;
            padding: 15px;
        }

        .summary-value {
            font-size: 20px;
            font-weight: 600;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="row clearfix">
        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
            <div class="card">
                <hr class="violet">
                <div class="header">
                    <div class="row">
                        <div class="col-sm-6">
                            <h2>ASSET DISPOSAL</h2>
                            <asp:Label ID="lblMessage" runat="server"
                                EnableViewState="false" />
                        </div>
                    </div>
                </div>
                <div class="card mb-4">
                    <div class="card-body" style="padding:2%">

                        <div class="section-title">Disposal Details</div>

                        <asp:HiddenField ID="hfDisposalID" runat="server" />

                        <div class="row">

                            <div class="col-md-3 mb-3">
                                <label class="form-label">Disposal No.</label>
                                <asp:TextBox ID="txtDisposalNo" runat="server"
                                    CssClass="form-control" ReadOnly="true" />
                            </div>

                            <div class="col-md-3 mb-3">
                                <label class="form-label">Asset</label>
                                <asp:DropDownList ID="ddlAsset" runat="server"
                                    CssClass="form-control"
                                    AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlAsset_SelectedIndexChanged" />
                            </div>

                            <div class="col-md-3 mb-3">
                                <label class="form-label">Disposal Date</label>
                                <asp:TextBox ID="txtDisposalDate" runat="server"
                                    CssClass="form-control" TextMode="Date" />
                            </div>

                            <div class="col-md-3 mb-3">
                                <label class="form-label">Disposal Method</label>
                                <asp:DropDownList ID="ddlDisposalMethod" runat="server"
                                    CssClass="form-control">
                                    <asp:ListItem Value="">-- Select --</asp:ListItem>
                                    <asp:ListItem Value="Sale">Sale</asp:ListItem>
                                    <asp:ListItem Value="Scrap">Scrap</asp:ListItem>
                                    <asp:ListItem Value="Write Off">Write Off</asp:ListItem>
                                    <asp:ListItem Value="Donation">Donation</asp:ListItem>
                                    <asp:ListItem Value="Other">Other</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                        </div>

                        <div class="summary-box mb-3">
                            <div class="row">
                                <div class="col-md-3">
                                    <label>Asset Code</label>
                                    <div class="summary-value">
                                        <asp:Label ID="lblAssetCode" runat="server" Text="-" />
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <label>Asset Name</label>
                                    <div class="summary-value">
                                        <asp:Label ID="lblAssetName" runat="server" Text="-" />
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <label>Accumulated Depreciation</label>
                                    <div class="summary-value">
                                        <asp:Label ID="lblAccumulatedDepreciation" runat="server" Text="0.00" />
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <label>Current Book Value</label>
                                    <div class="summary-value">
                                        <asp:Label ID="lblBookValue" runat="server" Text="0.00" />
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="row">

                            <div class="col-md-3 mb-3">
                                <label class="form-label">Sale Proceeds</label>
                                <asp:TextBox ID="txtSaleProceeds" runat="server"
                                    CssClass="form-control" Text="0"
                                    AutoPostBack="true"
                                    OnTextChanged="Amount_TextChanged" />
                            </div>

                            <div class="col-md-3 mb-3">
                                <label class="form-label">Disposal Expenses</label>
                                <asp:TextBox ID="txtDisposalExpenses" runat="server"
                                    CssClass="form-control" Text="0"
                                    AutoPostBack="true"
                                    OnTextChanged="Amount_TextChanged" />
                            </div>

                            <div class="col-md-3 mb-3">
                                <label class="form-label">Gain / Loss</label>
                                <asp:TextBox ID="txtGainLoss" runat="server"
                                    CssClass="form-control" ReadOnly="true" />
                            </div>

                            <div class="col-md-3 mb-3">
                                <label class="form-label">Buyer Name</label>
                                <asp:TextBox ID="txtBuyerName" runat="server"
                                    CssClass="form-control" MaxLength="200" />
                            </div>

                            <div class="col-md-6 mb-3">
                                <label class="form-label">Disposal Reason</label>
                                <asp:TextBox ID="txtDisposalReason" runat="server"
                                    CssClass="form-control" TextMode="MultiLine" Rows="3" />
                            </div>

                            <div class="col-md-6 mb-3">
                                <label class="form-label">Remarks</label>
                                <asp:TextBox ID="txtRemarks" runat="server"
                                    CssClass="form-control" TextMode="MultiLine" Rows="3" />
                            </div>

                            <div class="col-md-4 mb-3">
                                <label class="form-label">Reference Number</label>
                                <asp:TextBox ID="txtReferenceNumber" runat="server"
                                    CssClass="form-control" MaxLength="100" />
                            </div>

                        </div>

                        <asp:Button ID="btnSave" runat="server"
                            Text="Save Draft" CssClass="btn btn-primary"
                            OnClick="btnSave_Click" />

                        <asp:Button ID="btnSubmit" runat="server"
                            Text="Submit for Approval" CssClass="btn btn-success"
                            OnClick="btnSubmit_Click" />

                        <asp:Button ID="btnClear" runat="server"
                            Text="Clear" CssClass="btn btn-secondary"
                            CausesValidation="false"
                            OnClick="btnClear_Click" />

                    </div>
                </div>

                <div class="card">
                    <div class="card-body">

                        <div class="section-title">Disposal Register</div>

                        <div class="row mb-3">
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlFilterStatus" runat="server"
                                    CssClass="form-control"
                                    AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlFilterStatus_SelectedIndexChanged">
                                    <asp:ListItem Value="">All Statuses</asp:ListItem>
                                    <asp:ListItem>Draft</asp:ListItem>
                                    <asp:ListItem>Pending Approval</asp:ListItem>
                                    <asp:ListItem>Approved</asp:ListItem>
                                    <asp:ListItem>Rejected</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="table-responsive">
                            <asp:GridView ID="gvDisposal" runat="server"
                                AutoGenerateColumns="false"
                                CssClass="table table-bordered table-hover"
                                DataKeyNames="DisposalID"
                                EmptyDataText="No disposal records found."
                                OnRowCommand="gvDisposal_RowCommand">

                                <Columns>
                                    <asp:BoundField DataField="DisposalNo"
                                        HeaderText="Disposal No." />
                                    <asp:BoundField DataField="AssetCode"
                                        HeaderText="Asset Code" />
                                    <asp:BoundField DataField="AssetName"
                                        HeaderText="Asset Name" />
                                    <asp:BoundField DataField="DisposalDate"
                                        HeaderText="Disposal Date"
                                        DataFormatString="{0:dd-MMM-yyyy}" />
                                    <asp:BoundField DataField="BookValue"
                                        HeaderText="Book Value"
                                        DataFormatString="{0:N2}" />
                                    <asp:BoundField DataField="SaleProceeds"
                                        HeaderText="Sale Proceeds"
                                        DataFormatString="{0:N2}" />
                                    <asp:BoundField DataField="GainLoss"
                                        HeaderText="Gain / Loss"
                                        DataFormatString="{0:N2}" />
                                    <asp:BoundField DataField="Status"
                                        HeaderText="Status" />

                                    <asp:TemplateField HeaderText="Actions">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkEdit" runat="server"
                                                Text="Edit"
                                                CommandName="EditRecord"
                                                CommandArgument='<%# Eval("DisposalID") %>'
                                                CausesValidation="false" />

                                            &nbsp;|&nbsp;

                                   

                                            <asp:LinkButton ID="lnkApprove" runat="server"
                                                Text="Approve"
                                                CommandName="ApproveRecord"
                                                CommandArgument='<%# Eval("DisposalID") %>'
                                                CausesValidation="false"
                                                OnClientClick="return confirm('Approve this asset disposal?');"
                                                Visible='<%# Eval("Status").ToString() == "Pending Approval" %>' />

                                            &nbsp;|&nbsp;

                                   

                                            <asp:LinkButton ID="lnkReject" runat="server"
                                                Text="Reject"
                                                CommandName="RejectRecord"
                                                CommandArgument='<%# Eval("DisposalID") %>'
                                                CausesValidation="false"
                                                OnClientClick="return confirm('Reject this asset disposal?');"
                                                Visible='<%# Eval("Status").ToString() == "Pending Approval" %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>

                            </asp:GridView>
                        </div>

                        <div class="row mt-2">
                            <div class="col-md-6">
                                <label class="form-label">Rejection Reason</label>
                                <asp:TextBox ID="txtRejectionReason" runat="server"
                                    CssClass="form-control"
                                    MaxLength="1000"
                                    placeholder="Enter reason before rejecting a disposal." />
                            </div>
                        </div>

                    </div>
                </div>

            </div>
        </div>
    </div>
</asp:Content>
