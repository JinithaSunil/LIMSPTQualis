
<%@ Page Title="Panel Assignment" Language="C#" MasterPageFile="~/PTQualisMaster.Master"
    AutoEventWireup="true" CodeBehind="LSPro_PanelAssignment.aspx.cs"
    Inherits="LIMS.LSPro_PanelAssignment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Panel Assignment</title>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">

<div class="container-fluid">
    <h4>Panel Member Assignment</h4>

    <asp:HiddenField ID="hfPanelReviewID" runat="server" />
    <asp:HiddenField ID="hfPanelMemberID" runat="server" />

    <asp:Label ID="lblMessage" runat="server" />

    <div class="card">
        <div class="card-body">
            <div class="row">
                <div class="col-md-4">
                    <label>Employee</label>
                    <asp:DropDownList ID="ddlEmployee" runat="server"
                        CssClass="form-control" />
                </div>

                <div class="col-md-4">
                    <label>Panel Role</label>
                    <asp:DropDownList ID="ddlPanelRole" runat="server"
                        CssClass="form-control">
                        <asp:ListItem Text="Technical Expert" Value="Technical Expert" />
                        <asp:ListItem Text="Product Expert" Value="Product Expert" />
                        <asp:ListItem Text="Quality Representative" Value="Quality Representative" />
                        <asp:ListItem Text="Certification Representative" Value="Certification Representative" />
                        <asp:ListItem Text="Chairperson" Value="Chairperson" />
                    </asp:DropDownList>
                </div>

                <div class="col-md-4">
                    <label>Chairperson</label>
                    <asp:CheckBox ID="chkChairperson" runat="server"
                        Text="Is Chairperson" />
                </div>
            </div>

            <div class="mt-3">
                <asp:CheckBox ID="chkConflict" runat="server"
                    Text="Conflict of Interest" />
            </div>

            <div class="mt-2">
                <label>Conflict Remarks</label>
                <asp:TextBox ID="txtConflictRemarks" runat="server"
                    TextMode="MultiLine" Rows="2"
                    CssClass="form-control" />
            </div>

            <div class="mt-3">
                <asp:Button ID="btnSaveMember" runat="server"
                    Text="Save Member"
                    CssClass="btn btn-primary"
                    OnClick="btnSaveMember_Click" />
                <asp:Button ID="btnClear" runat="server"
                    Text="Clear"
                    CssClass="btn btn-secondary"
                    OnClick="btnClear_Click" />
            </div>
        </div>
    </div>

    <div class="card mt-3">
        <div class="card-header">Assigned Panel Members</div>
        <div class="card-body">
            <asp:GridView ID="gvPanelMembers" runat="server"
                AutoGenerateColumns="False"
                CssClass="table table-bordered table-striped"
                DataKeyNames="PanelMemberID"
                OnRowCommand="gvPanelMembers_RowCommand">
                <Columns>
                    <asp:BoundField DataField="EmployeeName" HeaderText="Employee" />
                    <asp:BoundField DataField="PanelRole" HeaderText="Role" />
                    <asp:CheckBoxField DataField="IsChairperson"
                        HeaderText="Chairperson" />
                    <asp:CheckBoxField DataField="ConflictOfInterest"
                        HeaderText="Conflict of Interest" />
                    <asp:BoundField DataField="AssignmentStatus"
                        HeaderText="Status" />
                    <asp:TemplateField HeaderText="Action">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkEdit" runat="server"
                                Text="Edit"
                                CommandName="EditMember"
                                CommandArgument='<%# Eval("PanelMemberID") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</div>

</asp:Content>
