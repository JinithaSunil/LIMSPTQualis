<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="AssetDepreciation.aspx.cs" Inherits="LIMS.AssetDepreciation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="row clearfix">
        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
            <div class="card">
                <hr class="violet">
                <div class="header">
                    <div class="row">
                        <div class="col-sm-6">
                            <h2>ASSET DEPRCIATION</h2>
                <small class="text-muted">Calculate and post fixed asset depreciation
                </small>
            </div>

            <asp:Button ID="btnNew" runat="server"
                Text="+ New Depreciation Run"
                CssClass="btn btn-primary"
                CausesValidation="false"
                OnClick="btnNew_Click" />

        </div>

        <asp:HiddenField ID="hdnRunID" runat="server" />

        <!-- DEPRECIATION PARAMETERS -->

        <div class="card mb-4">

            <div class="card-header">
                <h5>Depreciation Parameters</h5>
            </div>

            <div class="card-body">

                <div class="row g-3">

                    <div class="col-md-3">
                        <label>Run Number</label>
                        <asp:TextBox ID="txtRunNumber" runat="server"
                            CssClass="form-control"
                            ReadOnly="true" />
                    </div>

                    <div class="col-md-3">
                        <label>Financial Year *</label>
                        <asp:DropDownList ID="ddlFinancialYear" runat="server"
                            CssClass="form-control" />
                    </div>

                    <div class="col-md-3">
                        <label>Depreciation Period *</label>
                        <asp:TextBox ID="txtPeriod" runat="server"
                            TextMode="Date"
                            CssClass="form-control" />
                    </div>

                    <div class="col-md-3">
                        <label>Calculation Date</label>
                        <asp:TextBox ID="txtCalculationDate" runat="server"
                            TextMode="Date"
                            CssClass="form-control" />
                    </div>

                    <div class="col-md-3">
                        <label>Asset Category</label>
                        <asp:DropDownList ID="ddlCategory" runat="server"
                            CssClass="form-control" />
                    </div>

                    <div class="col-md-3">
                        <label>Depreciation Method</label>
                        <asp:DropDownList ID="ddlDepMethod" runat="server"
                            CssClass="form-control">
                            <asp:ListItem Value="">All Methods</asp:ListItem>
                            <asp:ListItem Value="SLM">Straight Line</asp:ListItem>
                            <asp:ListItem Value="WDV">Written Down Value</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-3">
                        <label>Status</label>
                        <asp:TextBox ID="txtStatus" runat="server"
                            CssClass="form-control"
                            Text="Draft"
                            ReadOnly="true" />
                    </div>
                    <div class="col-md-3 d-flex align-items-end">
                        <br />
                        <asp:Button ID="btnCalculate" runat="server"
                            Text="Calculate Depreciation"
                            CssClass="btn btn-primary w-100"
                            OnClick="btnCalculate_Click" />

                    </div>

                </div>

            </div>

        </div>

        <!-- SUMMARY -->

        <div class="row g-3 mb-4">

            <div class="col-md-4">
                <div class="card">
                    <div class="card-body">
                        <small class="text-muted">Opening Book Value</small>
                        <h4>
                            <asp:Label ID="lblOpeningValue" runat="server"
                                Text="0.00" />
                        </h4>
                    </div>
                </div>
            </div>

            <div class="col-md-4">
                <div class="card">
                    <div class="card-body">
                        <small class="text-muted">Depreciation Amount</small>
                        <h4 class="text-danger">
                            <asp:Label ID="lblDepreciation" runat="server"
                                Text="0.00" />
                        </h4>
                    </div>
                </div>
            </div>

            <div class="col-md-4">
                <div class="card">
                    <div class="card-body">
                        <small class="text-muted">Closing Book Value</small>
                        <h4 class="text-success">
                            <asp:Label ID="lblClosingValue" runat="server"
                                Text="0.00" />
                        </h4>
                    </div>
                </div>
            </div>

        </div>

        <!-- DEPRECIATION DETAILS -->

        <div class="card mb-4">

            <div class="card-header">
                <h5>Depreciation Calculation Details</h5>
            </div>

            <div class="card-body">

                <div class="table-responsive">

                    <asp:GridView ID="gvDepreciation" runat="server"
                        AutoGenerateColumns="false"
                        CssClass="table table-bordered table-hover"
                        GridLines="None"
                        EmptyDataText="No depreciation records found">

                        <Columns>

                            <asp:BoundField DataField="AssetCode"
                                HeaderText="Asset Code" />

                            <asp:BoundField DataField="AssetName"
                                HeaderText="Asset Name" />

                            <asp:BoundField DataField="DepreciationMethod"
                                HeaderText="Method" />

                            <asp:BoundField DataField="OpeningBookValue"
                                HeaderText="Opening Value"
                                DataFormatString="{0:N2}" />

                            <asp:BoundField DataField="DepreciationRate"
                                HeaderText="Rate %"
                                DataFormatString="{0:N4}" />

                            <asp:BoundField DataField="DepreciationAmount"
                                HeaderText="Depreciation"
                                DataFormatString="{0:N2}" />

                            <asp:BoundField DataField="ClosingBookValue"
                                HeaderText="Closing Value"
                                DataFormatString="{0:N2}" />

                        </Columns>

                    </asp:GridView>

                </div>

            </div>

        </div>

        <!-- ACTIONS -->

        <div class="card mb-4">

            <div class="card-body">

                <asp:Button ID="btnSaveDraft" runat="server"
                    Text="Save Draft"
                    CssClass="btn btn-primary"
                    OnClick="btnSaveDraft_Click" />

                <asp:Button ID="btnPost" runat="server"
                    Text="Approve & Post"
                    CssClass="btn btn-success"
                    OnClick="btnPost_Click" />

                <asp:Button ID="btnClear" runat="server"
                    Text="Clear"
                    CssClass="btn btn-outline-secondary"
                    CausesValidation="false"
                    OnClick="btnClear_Click" />

                <asp:Label ID="lblMessage" runat="server"
                    CssClass="d-block mt-3" />

            </div>

        </div>

        <!-- PREVIOUS RUNS -->

        <div class="card">

            <div class="card-header">
                <h5>Depreciation Run History</h5>
            </div>

            <div class="card-body">

                <asp:GridView ID="gvRuns" runat="server"
                    AutoGenerateColumns="false"
                    DataKeyNames="RunID"
                    CssClass="table table-bordered table-hover"
                    OnRowCommand="gvRuns_RowCommand"
                    EmptyDataText="No depreciation runs found">

                    <Columns>

                        <asp:BoundField DataField="RunNumber"
                            HeaderText="Run Number" />

                        <asp:BoundField DataField="FinancialYear"
                            HeaderText="Financial Year" />

                        <asp:BoundField DataField="DepreciationPeriod"
                            HeaderText="Period"
                            DataFormatString="{0:MMM-yyyy}" />

                        <asp:BoundField DataField="TotalDepreciation"
                            HeaderText="Depreciation"
                            DataFormatString="{0:N2}" />

                        <asp:BoundField DataField="Status"
                            HeaderText="Status" />

                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>

                                <asp:LinkButton ID="lnkView"
                                    runat="server"
                                    Text="View"
                                    CommandName="ViewRun"
                                    CommandArgument='<%# Container.DataItemIndex %>'
                                    CssClass="btn btn-sm btn-outline-primary"
                                    CausesValidation="false" />

                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>

                </asp:GridView>

            </div>

        </div>

    </div>
</div></div></div>
</asp:Content>

