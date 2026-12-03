<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSSM_SV_Questionnaire.aspx.cs" Inherits="LIMS.LSSM_SV_Questionnaire" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .score-list td { padding-right: 14px; }
        .score-list label { margin-left: 3px; font-weight: normal; }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="container-fluid">

        <div class="panel panel-primary">

            <div class="panel-heading">
                <h3 class="panel-title">
                    <i class="glyphicon glyphicon-comment"></i>
                    <asp:Label ID="lblTitle" runat="server" Text="Surveillance Audit Questionnaire (Kuesioner)" />
                </h3>
            </div>

            <div class="panel-body">

                <asp:HiddenField ID="hfPlanID" runat="server" />
                <asp:HiddenField ID="hfQuestionnaireID" runat="server" />
                <asp:HiddenField ID="hfSaved" runat="server" />

                <%-- shown only when the page is opened without ?PlanID= --%>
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

                    <h4 class="text-primary">Respondent</h4>
                    <hr />

                    <div class="row">
                        <div class="col-md-3">
                            <label>Plan No</label>
                            <asp:TextBox ID="txtPlanNo" runat="server" CssClass="form-control" ReadOnly="true" />
                        </div>
                        <div class="col-md-3">
                            <label>Assignment No</label>
                            <asp:TextBox ID="txtAssignmentNo" runat="server" CssClass="form-control" ReadOnly="true" />
                        </div>
                        <div class="col-md-6">
                            <label>Company (Nama Perusahaan)</label>
                            <asp:TextBox ID="txtClient" runat="server" CssClass="form-control" ReadOnly="true" />
                        </div>
                    </div>

                    <br />

                    <div class="row">
                        <div class="col-md-6">
                            <label>Name (Nama)</label>
                            <asp:TextBox ID="txtRespondent" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-3">
                            <label>Date (Tanggal / Tanggal penilaian)</label>
                            <asp:TextBox ID="txtDate" runat="server" CssClass="form-control" TextMode="Date" />
                        </div>
                    </div>

                    <br />

                    <p class="text-muted">
                        <strong>Score:</strong> 1 = Kurang Baik &nbsp;|&nbsp; 2 = Cukup &nbsp;|&nbsp; 3 = Baik &nbsp;|&nbsp; 4 = Sangat Baik
                    </p>

                    <!-- ================= A. UMUM ================= -->
                    <h4 class="text-primary">A. UMUM</h4>
                    <hr />

                    <asp:GridView ID="gvGeneral" runat="server" AutoGenerateColumns="False"
                        CssClass="table table-bordered table-striped"
                        OnRowDataBound="gvQuestions_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="SequenceNo" HeaderText="No" HeaderStyle-Width="50px" />
                            <asp:BoundField DataField="Question" HeaderText="Pernyataan" />
                            <asp:TemplateField HeaderText="Nilai" HeaderStyle-Width="230px">
                                <ItemTemplate>
                                    <asp:RadioButtonList ID="rblScore" runat="server" RepeatDirection="Horizontal"
                                        CssClass="score-list">
                                        <asp:ListItem Value="1">1</asp:ListItem>
                                        <asp:ListItem Value="2">2</asp:ListItem>
                                        <asp:ListItem Value="3">3</asp:ListItem>
                                        <asp:ListItem Value="4">4</asp:ListItem>
                                    </asp:RadioButtonList>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Keterangan" HeaderStyle-Width="250px">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" MaxLength="500"
                                        Text='<%# Eval("Remarks") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>

                    <br />

                    <!-- ================= B. TIM AUDIT ================= -->
                    <h4 class="text-primary">B. TIM AUDIT</h4>
                    <hr />

                    <asp:GridView ID="gvAudit" runat="server" AutoGenerateColumns="False"
                        CssClass="table table-bordered table-striped"
                        OnRowDataBound="gvQuestions_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="SequenceNo" HeaderText="No" HeaderStyle-Width="50px" />
                            <asp:BoundField DataField="Question" HeaderText="Pernyataan" />
                            <asp:TemplateField HeaderText="Nilai" HeaderStyle-Width="230px">
                                <ItemTemplate>
                                    <asp:RadioButtonList ID="rblScore" runat="server" RepeatDirection="Horizontal"
                                        CssClass="score-list">
                                        <asp:ListItem Value="1">1</asp:ListItem>
                                        <asp:ListItem Value="2">2</asp:ListItem>
                                        <asp:ListItem Value="3">3</asp:ListItem>
                                        <asp:ListItem Value="4">4</asp:ListItem>
                                    </asp:RadioButtonList>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Keterangan" HeaderStyle-Width="250px">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" MaxLength="500"
                                        Text='<%# Eval("Remarks") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>

                    <br />

                    <label>Saran - Saran dalam Peningkatan Kinerja LSM PT Qualis Indonesia</label>
                    <asp:TextBox ID="txtSuggestions" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" />

                    <hr />

                    <div class="text-center">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                        <asp:Button ID="btnGenerate" runat="server" Text="Generate Questionnaire" CssClass="btn btn-success" OnClick="btnGenerate_Click" />
                    </div>

                </asp:Panel>

            </div>
        </div>
    </div>
</asp:Content>
