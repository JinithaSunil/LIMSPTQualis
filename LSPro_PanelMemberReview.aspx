
<%@ Page Title="Panel Member Review" Language="C#" MasterPageFile="~/PTQualisMaster.Master"
    AutoEventWireup="true" CodeBehind="LSPro_PanelMemberReview.aspx.cs"
    Inherits="LIMS.LSPro_PanelMemberReview" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Panel Member Review</title>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">

<div class="container-fluid">
    <h4>Individual Panel Member Review</h4>

    <asp:HiddenField ID="hfPanelReviewID" runat="server" />
    <asp:HiddenField ID="hfPanelMemberID" runat="server" />
    <asp:HiddenField ID="hfPanelMemberReviewID" runat="server" />

    <asp:Label ID="lblMessage" runat="server" />

    <div class="card">
        <div class="card-body">

            <div class="row">
                <div class="col-md-4">
                    <label>Panel Member</label>
                    <asp:DropDownList ID="ddlPanelMember" runat="server"
                        CssClass="form-control"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="ddlPanelMember_SelectedIndexChanged" />
                </div>

                <div class="col-md-4">
                    <label>Review Date</label>
                    <asp:TextBox ID="txtReviewDate" runat="server"
                        TextMode="Date" CssClass="form-control" />
                </div>

                <div class="col-md-4">
                    <label>Recommendation</label>
                    <asp:DropDownList ID="ddlRecommendation" runat="server"
                        CssClass="form-control">
                        <asp:ListItem Text="Select" Value="" />
                        <asp:ListItem Text="Recommend Approval" Value="Recommend Approval" />
                        <asp:ListItem Text="Recommend Deferral" Value="Recommend Deferral" />
                        <asp:ListItem Text="Recommend Rejection" Value="Recommend Rejection" />
                        <asp:ListItem Text="Additional Clarification Required"
                            Value="Additional Clarification Required" />
                    </asp:DropDownList>
                </div>
            </div>

            <div class="mt-3">
                <label>Technical Comments</label>
                <asp:TextBox ID="txtTechnicalComments" runat="server"
                    TextMode="MultiLine" Rows="3"
                    CssClass="form-control" />
            </div>

            <div class="mt-3">
                <label>Audit Comments</label>
                <asp:TextBox ID="txtAuditComments" runat="server"
                    TextMode="MultiLine" Rows="3"
                    CssClass="form-control" />
            </div>

            <div class="mt-3">
                <label>Laboratory Comments</label>
                <asp:TextBox ID="txtLaboratoryComments" runat="server"
                    TextMode="MultiLine" Rows="3"
                    CssClass="form-control" />
            </div>

            <div class="mt-3">
                <label>Additional Information Required</label>
                <asp:TextBox ID="txtAdditionalInformation" runat="server"
                    TextMode="MultiLine" Rows="3"
                    CssClass="form-control" />
            </div>

            <div class="mt-3">
                <label>Review Status</label>
                <asp:DropDownList ID="ddlReviewStatus" runat="server"
                    CssClass="form-control">
                    <asp:ListItem Text="Pending" Value="Pending" />
                    <asp:ListItem Text="In Review" Value="In Review" />
                    <asp:ListItem Text="Submitted" Value="Submitted" />
                </asp:DropDownList>
            </div>

            <div class="mt-3">
                <asp:Button ID="btnSaveReview" runat="server"
                    Text="Save Review"
                    CssClass="btn btn-primary"
                    OnClick="btnSaveReview_Click" />
            </div>
        </div>
    </div>

    <div class="card mt-3">
        <div class="card-header">Panel Member Review Status</div>
        <div class="card-body">
            <asp:GridView ID="gvMemberReviews" runat="server"
                AutoGenerateColumns="False"
                CssClass="table table-bordered table-striped">
                <Columns>
                    <asp:BoundField DataField="EmployeeName" HeaderText="Member" />
                    <asp:BoundField DataField="PanelRole" HeaderText="Role" />
                    <asp:BoundField DataField="ReviewDate"
                        HeaderText="Review Date" DataFormatString="{0:dd-MMM-yyyy}" />
                    <asp:BoundField DataField="MemberRecommendation"
                        HeaderText="Recommendation" />
                    <asp:BoundField DataField="ReviewStatus" HeaderText="Status" />
                </Columns>
            </asp:GridView>
        </div>
    </div>
</div>

</asp:Content>
