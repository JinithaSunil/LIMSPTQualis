<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSSM_SV_Declaration.aspx.cs" Inherits="LIMS.LSSM_SV_Declaration" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="container-fluid">

        <div class="panel panel-primary">

            <div class="panel-heading">
                <h3 class="panel-title">
                    <i class="glyphicon glyphicon-lock"></i>
                    <asp:Label ID="lblTitle" runat="server" Text="Surveillance Impartiality and Confidentiality Declarations" />
                </h3>
            </div>

            <div class="panel-body">

                <asp:HiddenField ID="hfPlanID" runat="server" />
                <asp:HiddenField ID="hfSaved" runat="server" />

                <asp:Panel ID="pnlPick" runat="server" Visible="false">
                    <div class="row">
                        <div class="col-md-6">
                            <label>Audit Plan</label>
                            <asp:DropDownList ID="ddlPlan" runat="server" CssClass="form-control"
                                AutoPostBack="true" OnSelectedIndexChanged="ddlPlan_SelectedIndexChanged" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="pnlMain" runat="server">

                    <div class="row">
                        <div class="col-md-3">
                            <label>Plan No</label>
                            <asp:TextBox ID="txtPlanNo" runat="server" CssClass="form-control" ReadOnly="true" />
                        </div>
                        <div class="col-md-3">
                            <label>Assignment No (No STA)</label>
                            <asp:TextBox ID="txtAssignmentNo" runat="server" CssClass="form-control" ReadOnly="true" />
                        </div>
                        <div class="col-md-6">
                            <label>Client</label>
                            <asp:TextBox ID="txtClient" runat="server" CssClass="form-control" ReadOnly="true" />
                        </div>
                    </div>

                    <hr />

                    <h4 class="text-primary">Declarations <small>(one per assignment member, signed on the printed form)</small></h4>

                    <div class="row">
                        <div class="col-md-3">
                            <label>Date for all</label>
                            <asp:TextBox ID="txtAllDate" runat="server" CssClass="form-control" TextMode="Date" />
                        </div>
                        <div class="col-md-3">
                            <label>&nbsp;</label><br />
                            <asp:Button ID="btnApplyAll" runat="server" Text="Apply to all" CssClass="btn btn-info" OnClick="btnApplyAll_Click" />
                        </div>
                    </div>

                    <br />

                    <asp:GridView ID="gvMembers" runat="server" AutoGenerateColumns="False"
                        CssClass="table table-bordered table-striped">
                        <Columns>
                            <asp:TemplateField HeaderText="No" HeaderStyle-Width="50px">
                                <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Name" HeaderText="Name" />
                            <asp:BoundField DataField="Role" HeaderText="Position" />
                            <asp:TemplateField HeaderText="Declaration Date" HeaderStyle-Width="200px">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtDate" runat="server" CssClass="form-control" TextMode="Date"
                                        Text='<%# Eval("Date") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>

                    <hr />

                    <div class="text-center">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                        <asp:Button ID="btnGenerate" runat="server" Text="Generate Declarations" CssClass="btn btn-success" OnClick="btnGenerate_Click" />
                    </div>

                </asp:Panel>

            </div>
        </div>
    </div>
</asp:Content>
