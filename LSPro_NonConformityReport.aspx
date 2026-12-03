<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="LSPro_NonConformityReport.aspx.cs" Inherits="LIMS.LSPro_NonConformityReport" EnableSessionState="true" %>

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
                <h4 class="panel-title">Nonconformity Report - Audit Details</h4>
            </div>
            <div class="panel-body">

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Types Audit</div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtTypesAudit" runat="server" CssClass="form-control" MaxLength="200" />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Company Name</div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtCompanyName" runat="server" CssClass="form-control" MaxLength="300" />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Audit Location</div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtAuditLocation" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="500" />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Audit Date</div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtAuditDate" runat="server" CssClass="form-control" MaxLength="200" />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Audit Team</div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtAuditTeam" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="500" />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-3 field-label">Guidance Standard</div>
                    <div class="col-md-9">
                        <asp:TextBox ID="txtGuidanceStandard" runat="server" CssClass="form-control" MaxLength="300" />
                    </div>
                </div>
            </div>
        </div>

        <!-- ================= NONCONFORMITY ENTRY ================= -->
        <div class="panel panel-default">
            <div class="panel-heading">
                <h4 class="panel-title">Add Nonconformity</h4>
            </div>
            <div class="panel-body">

                <div class="row form-row-gap">
                    <div class="col-md-2 field-label">Clause</div>
                    <div class="col-md-4">
                        <asp:TextBox ID="txtClause" runat="server" CssClass="form-control" MaxLength="100" />
                    </div>
                    <div class="col-md-2 field-label">Category</div>
                    <div class="col-md-4">
                        <asp:TextBox ID="txtCategory" runat="server" CssClass="form-control" MaxLength="50" />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-2 field-label">Nonconformance</div>
                    <div class="col-md-10">
                        <asp:TextBox ID="txtNonconformance" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="1000" />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-2 field-label">Cause Analysis</div>
                    <div class="col-md-10">
                        <asp:TextBox ID="txtCauseAnalysis" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="1000" />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-2 field-label">Correction</div>
                    <div class="col-md-10">
                        <asp:TextBox ID="txtCorrection" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="1000" />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-2 field-label">Corrective Action</div>
                    <div class="col-md-10">
                        <asp:TextBox ID="txtCorrectiveAction" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="1000" />
                    </div>
                </div>

                <div class="row form-row-gap">
                    <div class="col-md-2 field-label">Verification Date</div>
                    <div class="col-md-4">
                        <asp:TextBox ID="txtVerificationDate" runat="server" CssClass="form-control" TextMode="Date" />
                    </div>
                    <div class="col-md-2 field-label">Checked</div>
                    <div class="col-md-4">
                        <asp:TextBox ID="txtChecked" runat="server" CssClass="form-control" MaxLength="50" />
                    </div>
                </div>

                <div class="text-end mt-2">
                    <asp:Button ID="btnAdd" runat="server" Text="Add to Grid" CssClass="btn btn-primary"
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
                <h4 class="panel-title">Nonconformity List</h4>
            </div>
            <div class="panel-body">
                <asp:HiddenField ID="hfEditIndex" runat="server" Value="-1" />

                <asp:GridView ID="gvNC" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered"
                    DataKeyNames="No" OnRowCommand="gvNC_RowCommand"
                    EmptyDataText="No nonconformity entries added yet.">
                    <Columns>
                        <asp:BoundField DataField="No" HeaderText="No" />
                        <asp:BoundField DataField="Clause" HeaderText="Clause" />
                        <asp:BoundField DataField="Nonconformance" HeaderText="Nonconformance" />
                        <asp:BoundField DataField="Category" HeaderText="Category" />
                        <asp:BoundField DataField="CauseAnalysis" HeaderText="Cause Analysis" />
                        <asp:BoundField DataField="Correction" HeaderText="Correction" />
                        <asp:BoundField DataField="CorrectiveAction" HeaderText="Corrective Action" />
                        <asp:BoundField DataField="VerificationDate" HeaderText="Verification Date" />
                        <asp:BoundField DataField="Checked" HeaderText="Checked" />
                        <asp:TemplateField HeaderText="Action">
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
            <asp:Button ID="btnGenerate" runat="server" Text="Generate Nonconformity Report" CssClass="btn btn-success"
                OnClick="btnGenerate_Click" CausesValidation="false" />
            <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="btn btn-info"
                OnClick="btnPrint_Click" CausesValidation="false" />
            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-default"
                OnClick="btnClear_Click" CausesValidation="false" />
        </div>
    </div>
</asp:Content>
