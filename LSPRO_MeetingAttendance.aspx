<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSPRO_MeetingAttendance.aspx.cs" Inherits="LIMS.LSPRO_MeetingAttendance" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="container-fluid">
        <div class="panel panel-primary">
            <div class="panel-heading">
                <h4>List of Attendees</h4>
            </div>
            <div class="panel-body">
                
                <!-- Hidden fields -->
                <asp:HiddenField ID="hfRequestID" runat="server" />

                <!-- ================================================= -->
                <!-- Section 1: Header Information -->
                <!-- ================================================= -->
                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label>Topic</label>
                        <asp:TextBox ID="txtTopic" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-3 mb-3">
                        <label>Date</label>
                        <asp:TextBox ID="txtMeetingDate" runat="server" CssClass="form-control" TextMode="Date" />
                    </div>
                    <div class="col-md-3 mb-3">
                        <label>O'clock (Time)</label>
                        <asp:TextBox ID="txtMeetingTime" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-12 mb-3">
                        <label>Place</label>
                        <asp:TextBox ID="txtPlace" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <hr />

                <!-- ================================================= -->
                <!-- Section 2: Dynamic Grid Inputs -->
                <!-- ================================================= -->
                <div class="row">
                    <div class="col-md-5 mb-3">
                        <label>Name</label>
                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control" placeholder="Enter attendee name" />
                    </div>
                    <div class="col-md-5 mb-3">
                        <label>Information (Position/Company)</label>
                        <asp:TextBox ID="txtInfo" runat="server" CssClass="form-control" placeholder="e.g. Manager, PT Qualis" />
                    </div>
                    <div class="col-md-2 mb-3">
                        <label>&nbsp;</label>
                        <asp:Button ID="btnAdd" runat="server" Text="+ Add" CssClass="btn btn-primary btn-block" OnClick="btnAdd_Click" />
                    </div>
                </div>

                <!-- Grid to display added attendees -->
                <div class="row">
                    <div class="col-md-12">
                        <asp:GridView ID="gvAttendees" runat="server" AutoGenerateColumns="false" 
                            OnRowDeleting="gvAttendees_RowDeleting"
                            CssClass="table table-bordered table-striped" 
                            EmptyDataText="No attendees added yet.">
                            <Columns>
                                <asp:TemplateField HeaderText="No." ItemStyle-Width="50px">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="Name" HeaderText="Name" />
                                <asp:BoundField DataField="Info" HeaderText="Information" />
                                <asp:TemplateField HeaderText="Action" ItemStyle-Width="100px">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" CommandName="Delete" Text="Remove" CssClass="text-danger" OnClientClick="return confirm('Remove this attendee?');" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>

                <hr />

                <!-- ================================================= -->
                <!-- Section 3: Actions (Save / Download / Upload) -->
                <!-- ================================================= -->
                <div class="row">
                    <div class="col-md-12" style="margin-bottom: 15px;">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-success" OnClick="btnSave_Click" />
                        <asp:Button ID="btnDownloadWord" runat="server" Text="Download Word" CssClass="btn btn-warning" OnClick="btnDownloadWord_Click" />
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-12">
                        <label>Upload edited Word file (creates the PDF)</label>
                        <div class="input-group" style="display: flex; gap: 10px;">
                            <asp:FileUpload ID="fuWord" runat="server" CssClass="form-control" style="width: auto; flex-grow: 1;" />
                            <asp:Button ID="btnUpload" runat="server" Text="Upload &amp; Create PDF" CssClass="btn btn-danger" OnClick="btnUpload_Click" />
                            <asp:HyperLink ID="hlPdf" runat="server" Target="_blank" Visible="false" CssClass="btn btn-success" Text="Open PDF" />
                        </div>
                    </div>
                </div>

            </div>
        </div>
    </div>
</asp:Content>