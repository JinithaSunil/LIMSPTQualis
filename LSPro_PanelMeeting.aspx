
<%@ Page Title="Panel Meeting" Language="C#" MasterPageFile="~/PTQualisMaster.Master"
    AutoEventWireup="true" CodeBehind="LSPro_PanelMeeting.aspx.cs"
    Inherits="LIMS.LSPro_PanelMeeting" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Panel Meeting</title>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">

<div class="container-fluid">
    <h4>Panel Meeting</h4>

    <asp:HiddenField ID="hfPanelReviewID" runat="server" />
    <asp:HiddenField ID="hfPanelMeetingID" runat="server" />

    <asp:Label ID="lblMessage" runat="server" />

    <div class="card">
        <div class="card-body">
            <div class="row">
                <div class="col-md-4">
                    <label>Meeting Number</label>
                    <asp:TextBox ID="txtMeetingNumber" runat="server"
                        CssClass="form-control" />
                </div>

                <div class="col-md-4">
                    <label>Meeting Date and Time</label>
                    <asp:TextBox ID="txtMeetingDate" runat="server"
                        TextMode="DateTimeLocal" CssClass="form-control" />
                </div>

                <div class="col-md-4">
                    <label>Meeting Mode</label>
                    <asp:DropDownList ID="ddlMeetingMode" runat="server"
                        CssClass="form-control">
                        <asp:ListItem Text="Physical" Value="Physical" />
                        <asp:ListItem Text="Online" Value="Online" />
                        <asp:ListItem Text="Hybrid" Value="Hybrid" />
                    </asp:DropDownList>
                </div>
            </div>

            <div class="mt-3">
                <label>Meeting Location</label>
                <asp:TextBox ID="txtMeetingLocation" runat="server"
                    CssClass="form-control" />
            </div>

            <div class="mt-3">
                <label>Meeting Link</label>
                <asp:TextBox ID="txtMeetingLink" runat="server"
                    CssClass="form-control" />
            </div>

            <div class="mt-3">
                <label>Agenda</label>
                <asp:TextBox ID="txtAgenda" runat="server"
                    TextMode="MultiLine" Rows="4"
                    CssClass="form-control" />
            </div>

            <div class="mt-3">
                <label>Meeting Minutes</label>
                <asp:TextBox ID="txtMeetingMinutes" runat="server"
                    TextMode="MultiLine" Rows="5"
                    CssClass="form-control" />
            </div>

            <div class="mt-3">
                <label>Meeting Status</label>
                <asp:DropDownList ID="ddlMeetingStatus" runat="server"
                    CssClass="form-control">
                    <asp:ListItem Text="Scheduled" Value="Scheduled" />
                    <asp:ListItem Text="Held" Value="Held" />
                    <asp:ListItem Text="Minutes Approved" Value="Minutes Approved" />
                </asp:DropDownList>
            </div>

            <div class="mt-3">
                <asp:Button ID="btnSaveMeeting" runat="server"
                    Text="Save Meeting"
                    CssClass="btn btn-primary"
                    OnClick="btnSaveMeeting_Click" />
            </div>
        </div>
    </div>

    <div class="card mt-3">
        <div class="card-header">Meeting History</div>
        <div class="card-body">
            <asp:GridView ID="gvMeetings" runat="server"
                AutoGenerateColumns="False"
                CssClass="table table-bordered table-striped"
                DataKeyNames="PanelMeetingID"
                OnRowCommand="gvMeetings_RowCommand">
                <Columns>
                    <asp:BoundField DataField="MeetingNumber"
                        HeaderText="Meeting Number" />
                    <asp:BoundField DataField="MeetingDate"
                        HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy HH:mm}" />
                    <asp:BoundField DataField="MeetingMode" HeaderText="Mode" />
                    <asp:BoundField DataField="MeetingStatus" HeaderText="Status" />
                    <asp:TemplateField HeaderText="Action">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkView" runat="server"
                                Text="View"
                                CommandName="ViewMeeting"
                                CommandArgument='<%# Eval("PanelMeetingID") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</div>

</asp:Content>
