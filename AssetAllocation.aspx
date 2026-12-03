<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="AssetAllocation.aspx.cs" Inherits="LIMS.AssetAllocation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Asset Allocation</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="row clearfix">
        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
            <div class="card">
                <hr class="violet">
                <div class="header">
                    <div class="row">
                        <div class="col-sm-6">
                            <h2>ASSET ALLOCATION</h2>
                            <small class="text-muted">Allocate assets to employees and departments</small>
                        </div>
                        <asp:Button ID="btnNew" runat="server" Text="+ New Allocation"
                            CssClass="btn btn-primary" CausesValidation="false"
                            OnClick="btnNew_Click" />
                    </div>

                    <asp:HiddenField ID="hdnAllocationID" runat="server" />

                    <div class="card mb-4">
                        <div class="card-header">
                            <h5 class="mb-0">Allocation Information</h5>
                        </div>

                        <div class="card-body">
                            <div class="row g-3">

                                <div class="col-md-4">
                                    <label>Asset *</label>
                                    <asp:DropDownList ID="ddlAsset" runat="server"
                                        CssClass="form-control" />
                                </div>

                                <div class="col-md-4">
                                    <label>Employee ID</label>
                                    <asp:TextBox ID="txtEmployeeID" runat="server"
                                        CssClass="form-control" TextMode="Number" />
                                </div>

                                <div class="col-md-4">
                                    <label>Department ID</label>
                                    <asp:TextBox ID="txtDepartmentID" runat="server"
                                        CssClass="form-control" TextMode="Number" />
                                </div>

                                <div class="col-md-4">
                                    <label>Allocation Date *</label>
                                    <asp:TextBox ID="txtAllocationDate" runat="server"
                                        CssClass="form-control" TextMode="Date" />
                                </div>

                                <div class="col-md-4">
                                    <label>Expected Return Date</label>
                                    <asp:TextBox ID="txtExpectedReturnDate" runat="server"
                                        CssClass="form-control" TextMode="Date" />
                                </div>

                                <div class="col-md-4">
                                    <label>Status</label>
                                    <asp:TextBox ID="txtStatus" runat="server"
                                        CssClass="form-control" Text="Allocated" ReadOnly="true" />
                                </div>

                                <div class="col-md-12">
                                    <label>Remarks</label>
                                    <asp:TextBox ID="txtRemarks" runat="server"
                                        CssClass="form-control" TextMode="MultiLine" Rows="2" />
                                </div>

                            </div>

                            <div class="mt-3">
                                <asp:Button ID="btnSave" runat="server" Text="Save Allocation"
                                    CssClass="btn btn-primary" OnClick="btnSave_Click" />

                                <asp:Button ID="btnClear" runat="server" Text="Clear"
                                    CssClass="btn btn-outline-secondary" CausesValidation="false"
                                    OnClick="btnClear_Click" />

                                <asp:Label ID="lblMessage" runat="server" CssClass="ms-3" />
                            </div>
                        </div>
                    </div>

                    <div class="card">
                        <div class="card-header">
                            <h5 class="mb-0">Asset Allocation Register</h5>
                        </div>

                        <div class="card-body">

                            <div class="row mb-3">
                                <div class="col-md-4">
                                    <asp:TextBox ID="txtSearch" runat="server"
                                        CssClass="form-control"
                                        placeholder="Search asset code or asset name" />
                                </div>
                                <div class="col-md-2">
                                    <asp:Button ID="btnSearch" runat="server" Text="Search"
                                        CssClass="btn btn-outline-primary"
                                        CausesValidation="false" OnClick="btnSearch_Click" />
                                </div>
                            </div>

                            <div class="table-responsive">
                                <asp:GridView ID="gvAllocation" runat="server"
                                    AutoGenerateColumns="false"
                                    CssClass="table table-bordered table-hover"
                                    DataKeyNames="AllocationID"
                                    OnRowCommand="gvAllocation_RowCommand"
                                    EmptyDataText="No asset allocations found.">

                                    <Columns>
                                        <asp:BoundField DataField="AllocationID" HeaderText="ID" />
                                        <asp:BoundField DataField="AssetCode" HeaderText="Asset Code" />
                                        <asp:BoundField DataField="AssetName" HeaderText="Asset Name" />
                                        <asp:BoundField DataField="EmployeeID" HeaderText="Employee ID" />
                                        <asp:BoundField DataField="DepartmentID" HeaderText="Department ID" />
                                        <asp:BoundField DataField="AllocationDate" HeaderText="Allocation Date"
                                            DataFormatString="{0:dd-MMM-yyyy}" />
                                        <asp:BoundField DataField="ExpectedReturnDate" HeaderText="Expected Return"
                                            DataFormatString="{0:dd-MMM-yyyy}" />
                                        <asp:BoundField DataField="ActualReturnDate" HeaderText="Actual Return"
                                            DataFormatString="{0:dd-MMM-yyyy}" />
                                        <asp:BoundField DataField="Status" HeaderText="Status" />

                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkReturn" runat="server"
                                                    Text="Return Asset"
                                                    CommandName="ReturnAsset"
                                                    CommandArgument='<%# Eval("AllocationID") %>'
                                                    CausesValidation="false"
                                                    Visible='<%# Eval("Status").ToString() == "Allocated" %>'
                                                    OnClientClick="return confirm('Mark this asset as returned?');" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>

                                </asp:GridView>
                            </div>
                        </div>
                    </div>

                </div>
            </div>
        </div>
    </div>

</asp:Content>
