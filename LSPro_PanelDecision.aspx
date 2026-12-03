
<%@ Page Title="Panel Decision" Language="C#" MasterPageFile="~/PTQualisMaster.Master"
    AutoEventWireup="true" CodeBehind="LSPro_PanelDecision.aspx.cs"
    Inherits="LIMS.LSPro_PanelDecision" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Panel Decision</title>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">

<div class="container-fluid">
    <h4>Panel Decision</h4>

    <asp:HiddenField ID="hfPanelReviewID" runat="server" />
    <asp:HiddenField ID="hfPanelDecisionID" runat="server" />
    <asp:HiddenField ID="hfDecisionConditionID" runat="server" />

    <asp:Label ID="lblMessage" runat="server" />

    <div class="card">
        <div class="card-header">Decision Details</div>
        <div class="card-body">

            <div class="row">
                <div class="col-md-4">
                    <label>Decision Number</label>
                    <asp:TextBox ID="txtDecisionNumber" runat="server"
                        CssClass="form-control" />
                </div>

                <div class="col-md-4">
                    <label>Decision Date</label>
                    <asp:TextBox ID="txtDecisionDate" runat="server"
                        TextMode="Date" CssClass="form-control" />
                </div>

                <div class="col-md-4">
                    <label>Decision</label>
                    <asp:DropDownList ID="ddlDecision" runat="server"
                        CssClass="form-control">
                        <asp:ListItem Text="Select Decision" Value="" />
                        <asp:ListItem Text="Approved" Value="Approved" />
                        <asp:ListItem Text="Deferred" Value="Deferred" />
                        <asp:ListItem Text="Rejected" Value="Rejected" />
                        <asp:ListItem Text="Withdrawn" Value="Withdrawn" />
                    </asp:DropDownList>
                </div>
            </div>

            <div class="mt-3">
                <label>Decision Remarks</label>
                <asp:TextBox ID="txtDecisionRemarks" runat="server"
                    TextMode="MultiLine" Rows="4"
                    CssClass="form-control" />
            </div>

            <div class="mt-3">
                <label>Conditions</label>
                <asp:TextBox ID="txtConditions" runat="server"
                    TextMode="MultiLine" Rows="3"
                    CssClass="form-control" />
            </div>

            <div class="row mt-3">
                <div class="col-md-4">
                    <label>Valid From</label>
                    <asp:TextBox ID="txtValidFrom" runat="server"
                        TextMode="Date" CssClass="form-control" />
                </div>
                <div class="col-md-4">
                    <label>Valid To</label>
                    <asp:TextBox ID="txtValidTo" runat="server"
                        TextMode="Date" CssClass="form-control" />
                </div>
                <div class="col-md-4">
                    <label>Decision Status</label>
                    <asp:DropDownList ID="ddlDecisionStatus" runat="server"
                        CssClass="form-control">
                        <asp:ListItem Text="Draft" Value="Draft" />
                        <asp:ListItem Text="Finalized" Value="Finalized" />
                    </asp:DropDownList>
                </div>
            </div>

            <div class="mt-3">
                <asp:Button ID="btnSaveDecision" runat="server"
                    Text="Save Decision"
                    CssClass="btn btn-primary"
                    OnClick="btnSaveDecision_Click" />
            </div>
        </div>
    </div>

    <div class="card mt-3">
        <div class="card-header">Decision Conditions</div>
        <div class="card-body">
            <label>Condition Description</label>
            <asp:TextBox ID="txtConditionDescription" runat="server"
                TextMode="MultiLine" Rows="2"
                CssClass="form-control" />

            <div class="row mt-2">
                <div class="col-md-4">
                    <label>Responsible Employee ID</label>
                    <asp:TextBox ID="txtResponsiblePerson" runat="server"
                        CssClass="form-control" />
                </div>
                <div class="col-md-4">
                    <label>Target Date</label>
                    <asp:TextBox ID="txtTargetDate" runat="server"
                        TextMode="Date" CssClass="form-control" />
                </div>
                <div class="col-md-4">
                    <label>Condition Status</label>
                    <asp:DropDownList ID="ddlConditionStatus" runat="server"
                        CssClass="form-control">
                        <asp:ListItem Text="Pending" Value="Pending" />
                        <asp:ListItem Text="In Progress" Value="In Progress" />
                        <asp:ListItem Text="Completed" Value="Completed" />
                        <asp:ListItem Text="Verified" Value="Verified" />
                    </asp:DropDownList>
                </div>
            </div>

            <div class="mt-3">
                <asp:Button ID="btnSaveCondition" runat="server"
                    Text="Add Condition"
                    CssClass="btn btn-secondary"
                    OnClick="btnSaveCondition_Click" />
            </div>

            <asp:GridView ID="gvDecisionConditions" runat="server"
                AutoGenerateColumns="False"
                CssClass="table table-bordered table-striped mt-3">
                <Columns>
                    <asp:BoundField DataField="ConditionDescription"
                        HeaderText="Condition" />
                    <asp:BoundField DataField="TargetDate"
                        HeaderText="Target Date"
                        DataFormatString="{0:dd-MMM-yyyy}" />
                    <asp:BoundField DataField="ConditionStatus"
                        HeaderText="Status" />
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <div class="card mt-3">
        <div class="card-header">Decision History</div>
        <div class="card-body">
            <asp:GridView ID="gvDecisionHistory" runat="server"
                AutoGenerateColumns="False"
                CssClass="table table-bordered table-striped">
                <Columns>
                    <asp:BoundField DataField="DecisionNumber"
                        HeaderText="Decision Number" />
                    <asp:BoundField DataField="DecisionDate"
                        HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}" />
                    <asp:BoundField DataField="Decision"
                        HeaderText="Decision" />
                    <asp:BoundField DataField="DecisionStatus"
                        HeaderText="Status" />
                </Columns>
            </asp:GridView>
        </div>
    </div>
</div>

</asp:Content>
