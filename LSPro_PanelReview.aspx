
<%@ Page Title="Panel Review" Language="C#" MasterPageFile="~/PTQualisMaster.Master"
    AutoEventWireup="true" CodeBehind="LSPro_PanelReview.aspx.cs"
    Inherits="LIMS.LSPro_PanelReview" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Panel Review</title>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">

<div class="container-fluid">

    <h4>Stage 4 - Panel Review</h4>

    <asp:HiddenField ID="hfPanelReviewID" runat="server" />

    <asp:Label ID="lblMessage" runat="server" />

    <div class="card mb-3">
        <div class="card-header">Application Details</div>
        <div class="card-body">
            <div class="row">
                <div class="col-md-4">
                    <label>Application ID</label>
                    <asp:TextBox ID="txtApplicationID" runat="server"
                        CssClass="form-control" />
                </div>
                <div class="col-md-4">
                    <label>Panel Review Number</label>
                    <asp:TextBox ID="txtPanelReviewNumber" runat="server"
                        CssClass="form-control" />
                </div>
                <div class="col-md-4">
                    <label>Review Date</label>
                    <asp:TextBox ID="txtReviewDate" runat="server"
                        TextMode="Date" CssClass="form-control" />
                </div>
            </div>

            <div class="mt-3">
                <label>Review Summary</label>
                <asp:TextBox ID="txtReviewSummary" runat="server"
                    TextMode="MultiLine" Rows="4"
                    CssClass="form-control" />
            </div>

            <div class="row mt-3">
                <div class="col-md-4">
                    <label>Review Status</label>
                    <asp:DropDownList ID="ddlReviewStatus" runat="server"
                        CssClass="form-control">
                        <asp:ListItem Text="Draft" Value="Draft" />
                        <asp:ListItem Text="Ready for Panel" Value="Ready for Panel" />
                    </asp:DropDownList>
                </div>
            </div>

            <div class="mt-3">
                <asp:Button ID="btnSaveReview" runat="server"
                    Text="Save Panel Review"
                    CssClass="btn btn-primary"
                    OnClick="btnSaveReview_Click" />

                <asp:Button ID="btnClear" runat="server"
                    Text="Clear"
                    CssClass="btn btn-secondary"
                    OnClick="btnClear_Click" />
            </div>
        </div>
    </div>

    <div class="card">
        <div class="card-header">Panel Review History</div>
        <div class="card-body">
            <asp:GridView ID="gvPanelReview" runat="server"
                AutoGenerateColumns="False"
                CssClass="table table-bordered table-striped"
                DataKeyNames="PanelReviewID"
                OnRowCommand="gvPanelReview_RowCommand">
                <Columns>
                    <asp:BoundField DataField="PanelReviewNumber"
                        HeaderText="Review Number" />
                    <asp:BoundField DataField="ReviewDate"
                        HeaderText="Review Date"
                        DataFormatString="{0:dd-MMM-yyyy}" />
                    <asp:BoundField DataField="ReviewStatus"
                        HeaderText="Status" />
                    <asp:TemplateField HeaderText="Action">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkEdit" runat="server"
                                Text="View"
                                CommandName="ViewReview"
                                CommandArgument='<%# Eval("PanelReviewID") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>

</div>
</asp:Content>
