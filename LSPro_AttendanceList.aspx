<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSPro_AttendanceList.aspx.cs" Inherits="LIMS.LSPro_AttendanceList" EnableSessionState="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .form-row-gap { margin-bottom: 12px; }
        .field-label { font-weight: bold; padding-top: 7px; }
        .grid-input { width: 100%; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="container-fluid">
        <asp:Label runat="server" ID="lblMessage"></asp:Label>

        <!-- ================= REPORT HEADER ================= -->
        <div class="panel panel-primary" style="margin-top: 22px;">
            <div class="panel-heading">
                <h4 class="panel-title">Attendance Audit - Details</h4>
            </div>
            <div class="panel-body">

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Topic</div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtTopic" runat="server" CssClass="form-control" MaxLength="300" />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Date of Audit</div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtDateAudit" runat="server" CssClass="form-control" TextMode="Date" />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Date/Time Opening Meeting</div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtOpenMeeting" runat="server" CssClass="form-control" MaxLength="200" placeholder="e.g. 09:00 AM" />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Date/Time Closing Meeting</div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtCloseMeeting" runat="server" CssClass="form-control" MaxLength="200" placeholder="e.g. 04:00 PM" />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Location</div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtLocation" runat="server" CssClass="form-control" MaxLength="500" />
                    </div>
                </div>
            </div>
        </div>

        <!-- ================= ATTENDANCE ENTRY ================= -->
        <div class="panel panel-default">
            <div class="panel-heading">
                <h4 class="panel-title">Add Attendee</h4>
            </div>
            <div class="panel-body">

                <div class="row form-row-gap">
                    <div class="col-md-2 field-label">Name</div>
                    <div class="col-md-4">
                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control" MaxLength="200" />
                    </div>
                    <div class="col-md-2 field-label">Department / Company</div>
                    <div class="col-md-4">
                        <asp:TextBox ID="txtDept" runat="server" CssClass="form-control" MaxLength="200" />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-2 field-label">Opening Signature</div>
                    <div class="col-md-4">
                        <asp:TextBox ID="txtSigOpen" runat="server" CssClass="form-control" MaxLength="100" placeholder="Type signature/initials" />
                    </div>
                    <div class="col-md-2 field-label">Closing Signature</div>
                    <div class="col-md-4">
                        <asp:TextBox ID="txtSigClose" runat="server" CssClass="form-control" MaxLength="100" placeholder="Type signature/initials" />
                    </div>
                </div>

                <div class="text-end mt-2">
                    <asp:Button ID="btnAdd" runat="server" Text="Add To Grid" CssClass="btn btn-primary"
                        OnClick="btnAdd_Click" CausesValidation="false" />
                    <asp:Button ID="btnUpdate" runat="server" Text="Update Selected" CssClass="btn btn-warning"
                        OnClick="btnUpdate_Click" CausesValidation="false" Visible="false" />
                    <asp:Button ID="btnCancelEdit" runat="server" Text="Cancel Edit" CssClass="btn btn-default"
                        OnClick="btnCancelEdit_Click" CausesValidation="false" Visible="false" />
                </div>
            </div>
        </div>

        <!-- ================= GRID ================= -->
        <div class="panel panel-default">
            <div class="panel-heading">
                <h4 class="panel-title">Attendance List</h4>
            </div>
            <div class="panel-body">
                <asp:HiddenField ID="hfEditIndex" runat="server" Value="-1" />

                <asp:GridView ID="gvAttendance" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered"
                    DataKeyNames="No" OnRowCommand="gvAttendance_RowCommand"
                    EmptyDataText="No attendees added yet.">
                    <Columns>
                        <asp:BoundField DataField="No" HeaderText="No" ItemStyle-Width="5%" />
                        <asp:BoundField DataField="Name" HeaderText="NAME" ItemStyle-Width="30%" />
                        <asp:BoundField DataField="Dept" HeaderText="DEPARTMENT/ COMPANY" ItemStyle-Width="25%" />
                        <asp:BoundField DataField="SigOpen" HeaderText="OPENING MEETING (SIGNATURE)" ItemStyle-Width="15%" />
                        <asp:BoundField DataField="SigClose" HeaderText="CLOSING MEETING (SIGNATURE)" ItemStyle-Width="15%" />
                        <asp:TemplateField HeaderText="Action" ItemStyle-Width="10%">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRow"
                                    CommandArgument='<%# Container.DataItemIndex %>' CssClass="btn btn-xs btn-warning">Edit</asp:LinkButton>
                                <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteRow"
                                    CommandArgument='<%# Container.DataItemIndex %>' CssClass="btn btn-xs btn-danger"
                                    OnClientClick="return confirm('Delete this row?');">Delete</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>

        <!-- ================= BUTTONS ================= -->
        <div class="text-end mt-4" style="margin-bottom: 30px;">
            <asp:Button ID="btnSaveData" runat="server" Text="Save Data" CssClass="btn btn-info" 
                OnClick="btnSaveData_Click" CausesValidation="false" />
            
            <asp:Button ID="btnGenerate" runat="server" Text="Generate Report" CssClass="btn btn-success"
                OnClick="btnGenerate_Click" CausesValidation="false" />
            <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="btn btn-default"
                OnClick="btnPrint_Click" CausesValidation="false" />
            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-danger"
                OnClick="btnClear_Click" CausesValidation="false" />
        </div>
    </div>
</asp:Content>