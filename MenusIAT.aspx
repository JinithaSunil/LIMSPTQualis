<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="MenusIAT.aspx.cs" Inherits="LIMS.MenusIAT" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .step-sub {
            display: block;
            font-size: 12px;
            color: #888;
        }

        .step-no {
            font-weight: bold;
            color: #b34788;
            text-align: center;
        }

        .link-btn {
            display: block;
            margin-bottom: 4px;
            text-align: left;
        }
    </style>
    <script>
        function askInspectionId(a) {
            if (a.href.indexOf('InspectionPlan.aspx') === -1) return true; // other links behave normally
            var id = prompt("Enter Inspection Plan ID:");
            if (!id) return false;
            a.href = 'InspectionPlan.aspx?ID=' + encodeURIComponent(id.trim());
            return true;
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <div class="row clearfix">
        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
            <div class="card">
                <hr class="violet">
                <div class="header">
                    <h2>IAT PROCESS FLOW</h2>
                </div>
                <div class="body">
                    <asp:GridView ID="gvMenus" runat="server" AutoGenerateColumns="false"
                        CssClass="table table-bordered table-striped" GridLines="None">
                        <Columns>
                            <asp:TemplateField HeaderText="No." ItemStyle-Width="60px" ItemStyle-CssClass="step-no">
                                <ItemTemplate><%# Eval("No") %></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Process Step">
                                <ItemTemplate>
                                    <b><%# Eval("Title") %></b>
                                    <span class="step-sub"><%# Eval("Subtitle") %></span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Role" ItemStyle-Width="200px">
                                <ItemTemplate><%# Eval("Role") %></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Required to Proceed" ItemStyle-Width="260px">
                                <ItemTemplate><%# Eval("Gate") %></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="200px">
                                <ItemTemplate>
                                    <asp:Repeater runat="server" DataSource='<%# Eval("Links") %>'>
                                        <ItemTemplate>
                                            <asp:HyperLink runat="server" CssClass="btn btn-primary btn-xs link-btn"
                                                Target="_blank" rel="noopener"
                                                NavigateUrl='<%# Eval("Url") %>'
                                                onclick="return askInspectionId(this);"><%# Eval("Text") %></asp:HyperLink>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                    <asp:Label runat="server"
                                        Visible='<%# ((System.Collections.ICollection)Eval("Links")).Count == 0 %>'>-</asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Remark" ItemStyle-Width="260px">
                                <ItemTemplate><%# string.IsNullOrEmpty((string)Eval("Remark")) ? "-" : Eval("Remark") %></ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
