<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSSM_S2_CorrectiveActionRequest.aspx.cs" Inherits="LIMS.LSSM_S2_CorrectiveActionReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="container-fluid">

        <div class="panel panel-primary">

            <div class="panel-heading">
                <h3 class="panel-title">
                    <i class="glyphicon glyphicon-wrench"></i>
                    Corrective Action Request (CAR) - Stage 2
                </h3>
            </div>

            <div class="panel-body">

                <asp:HiddenField ID="hfPlanID" runat="server" />
                <asp:HiddenField ID="hfSaved" runat="server" />
                <asp:HiddenField ID="hfExpMajor" runat="server" />
                <asp:HiddenField ID="hfExpMinor" runat="server" />
                <asp:HiddenField ID="hfExpObs" runat="server" />

                <%-- shown only when the page is opened without ?PlanID= --%>
                <asp:Panel ID="pnlPick" runat="server" Visible="false">
                    <div class="row">
                        <div class="col-md-6">
                            <label>Stage II Audit Plan</label>
                            <asp:DropDownList ID="ddlPlan" runat="server" CssClass="form-control"
                                AutoPostBack="true" OnSelectedIndexChanged="ddlPlan_SelectedIndexChanged" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="pnlMain" runat="server">

                    <h4 class="text-primary">Audit Information</h4>
                    <hr />

                    <div class="row">
                        <div class="col-md-3">
                            <label>CAR No</label>
                            <asp:TextBox ID="txtCARNo" runat="server" CssClass="form-control" ReadOnly="true" />
                        </div>
                        <div class="col-md-3">
                            <label>CAR Date</label>
                            <asp:TextBox ID="txtCARDate" runat="server" CssClass="form-control" TextMode="Date" />
                        </div>
                        <div class="col-md-6">
                            <label>Client (Nama Klien)</label>
                            <asp:TextBox ID="txtCustomer" runat="server" CssClass="form-control" ReadOnly="true" />
                        </div>
                    </div>

                    <br />

                    <div class="row">
                        <div class="col-md-4">
                            <label>Audit Criteria (Kriteria Audit)</label>
                            <asp:TextBox ID="txtAuditCriteria" runat="server" CssClass="form-control" ReadOnly="true" />
                        </div>
                        <div class="col-md-4">
                            <label>Audit Type (Tipe Audit)</label>
                            <asp:TextBox ID="txtAuditType" runat="server" CssClass="form-control" ReadOnly="true" />
                        </div>
                        <div class="col-md-4">
                            <label>Audit Date (Tanggal Audit)</label>
                            <asp:TextBox ID="txtAuditDate" runat="server" CssClass="form-control" ReadOnly="true" />
                        </div>
                    </div>

                    <br />

                    <div class="row">
                        <div class="col-md-6">
                            <label>Scope (Ruang Lingkup)</label>
                            <asp:TextBox ID="txtScope" runat="server" CssClass="form-control" ReadOnly="true" TextMode="MultiLine" Rows="2" />
                        </div>
                        <div class="col-md-6">
                            <label>Location (Lokasi)</label>
                            <asp:TextBox ID="txtLocation" runat="server" CssClass="form-control" ReadOnly="true" TextMode="MultiLine" Rows="2" />
                        </div>
                    </div>

                    <br />

                    <h4 class="text-primary">Audit Team</h4>
                    <hr />

                    <asp:GridView ID="gvAuditTeam" runat="server" CssClass="table table-bordered" AutoGenerateColumns="False">
                        <Columns>
                            <asp:BoundField DataField="EmployeeName" HeaderText="Name (Nama)" />
                            <asp:BoundField DataField="TeamRole" HeaderText="Role in Team (Tugas dalam tim)" />
                        </Columns>
                    </asp:GridView>

                    <div class="row">
                        <div class="col-md-4">
                            <label>Major</label>
                            <asp:TextBox ID="txtMajor" runat="server" CssClass="form-control" ReadOnly="true" />
                        </div>
                        <div class="col-md-4">
                            <label>Minor</label>
                            <asp:TextBox ID="txtMinor" runat="server" CssClass="form-control" ReadOnly="true" />
                        </div>
                        <div class="col-md-4">
                            <label>Observation</label>
                            <asp:TextBox ID="txtObservation" runat="server" CssClass="form-control" ReadOnly="true" />
                        </div>
                    </div>

                    <br />

                    <%-- ===== A. Major / Minor ===== --%>
                    <h4 class="text-primary">A. Major / Minor Non-conformities</h4>
                    <hr />

                    <div class="table-responsive">
                        <asp:GridView ID="gvCAR" runat="server" AutoGenerateColumns="False"
                            CssClass="table table-bordered" EmptyDataText="No major / minor non-conformities."
                            OnRowDataBound="gvCAR_RowDataBound" OnRowCommand="gvCAR_RowCommand">
                            <Columns>

                                <asp:TemplateField HeaderText="No" HeaderStyle-Width="40px">
                                    <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Category" HeaderStyle-Width="110px">
                                    <ItemTemplate>
                                        <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control">
                                            <asp:ListItem>Major</asp:ListItem>
                                            <asp:ListItem>Minor</asp:ListItem>
                                        </asp:DropDownList>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Clause" HeaderStyle-Width="100px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtClause" runat="server" CssClass="form-control" Text='<%# Eval("ClauseNo") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Non-conformity (Uraian)">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtFinding" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" Text='<%# Eval("Finding") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Root Cause (Akar Penyebab)">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtRootCause" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" Text='<%# Eval("RootCause") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Correction (Koreksi)">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtCorrection" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" Text='<%# Eval("Correction") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Corrective Action (Tindakan Korektif)">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtAction" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" Text='<%# Eval("Action") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Verification Result" HeaderStyle-Width="130px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtVResult" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" Text='<%# Eval("VResult") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Verification Date" HeaderStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtVDate" runat="server" CssClass="form-control" TextMode="Date" Text='<%# Eval("VDate") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderStyle-Width="50px">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkDelete" runat="server" CssClass="btn btn-danger btn-sm"
                                            CommandName="DeleteRow" CommandArgument='<%# Container.DataItemIndex %>'
                                            OnClientClick="return confirm('Delete this row?');">
                                            <span class="glyphicon glyphicon-trash"></span>
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>
                    </div>

                    <div class="text-right">
                        <asp:Button ID="btnAddNC" runat="server" Text="+ Add Non-conformity" CssClass="btn btn-info" OnClick="btnAddNC_Click" />
                    </div>

                    <br />

                    <%-- ===== B. Observations ===== --%>
                    <h4 class="text-primary">B. Observations</h4>
                    <hr />

                    <asp:GridView ID="gvObservation" runat="server" AutoGenerateColumns="False"
                        CssClass="table table-bordered" EmptyDataText="No observations."
                        OnRowCommand="gvObservation_RowCommand">
                        <Columns>

                            <asp:TemplateField HeaderText="No" HeaderStyle-Width="40px">
                                <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Finding (Uraian Temuan)">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtObservation" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" Text='<%# Eval("Observation") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Improvement Plan (Rencana Perbaikan)">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtPlan" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" Text='<%# Eval("Plan") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderStyle-Width="50px">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkDelete" runat="server" CssClass="btn btn-danger btn-sm"
                                        CommandName="DeleteRow" CommandArgument='<%# Container.DataItemIndex %>'
                                        OnClientClick="return confirm('Delete this row?');">
                                        <span class="glyphicon glyphicon-trash"></span>
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                    </asp:GridView>

                    <div class="text-right">
                        <asp:Button ID="btnAddObs" runat="server" Text="+ Add Observation" CssClass="btn btn-info" OnClick="btnAddObs_Click" />
                    </div>

                    <hr />

                    <div class="text-center">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
<%--                        <asp:Button ID="btnComplete" runat="server" Text="Complete CAR" CssClass="btn btn-primary" OnClick="btnComplete_Click" />--%>
                        <asp:Button ID="btnGenerate" runat="server" Text="Generate CAR" CssClass="btn btn-success" OnClick="btnGenerate_Click" />
                    </div>

                </asp:Panel>

            </div>
        </div>
    </div>
</asp:Content>
