<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="InspectionPlan.aspx.cs" Inherits="LIMS.InspectionPlan" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .form-control {
            width: 100%;
        }

        .required-field::after {
            content: "*";
            color: red;
            margin-left: 4px;
        }

        .schedule-table th, .schedule-table td {
            vertical-align: middle;
        }

        .section-title {
            border-bottom: 2px solid #b34788;
            color: #555;
            padding-bottom: 6px;
            margin-bottom: 15px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <asp:HiddenField ID="hdInquiryId" runat="server" />
    <asp:HiddenField ID="hdRequestId" runat="server" />
    <asp:HiddenField ID="hdDepartmentId" runat="server" />
    <asp:HiddenField ID="hdDepartmentCode" runat="server" />
    <asp:HiddenField ID="hdProductSubCategoryId" runat="server" />

    <div class="row clearfix">
        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
            <div class="card">
                <hr class="violet">
                <div class="header">
                    <h2>INSPECTION PLAN</h2>
                </div>
                <div class="body">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>

                            <h4 class="section-title">Company Information</h4>
                            <div class="row clearfix">
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>Date:</label>
                                            <asp:TextBox ID="txtDate" runat="server" CssClass="form-control" TextMode="Date" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Company Name:</label>
                                            <asp:TextBox ID="txtCompanyName" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCompanyName" Display="Dynamic"
                                                ErrorMessage="Please enter Company Name" CssClass="error-message" ValidationGroup="vgInspectionPlan" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-5">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Company Address:</label>
                                            <asp:TextBox ID="txtCompanyAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="1" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCompanyAddress" Display="Dynamic"
                                                ErrorMessage="Please enter Company Address" CssClass="error-message" ValidationGroup="vgInspectionPlan" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="row clearfix">
                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>Inspection Location:</label>
                                            <asp:TextBox ID="txtInspectionLocation" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="1" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="row clearfix">
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>Inspection Standard:</label>
                                            <asp:TextBox ID="txtInspectionStandard" runat="server" CssClass="form-control" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>Inspection Type:</label>
                                            <asp:TextBox ID="txtInspectionType" runat="server" CssClass="form-control" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>Inspection Request:</label>
                                            <asp:TextBox ID="txtInspectionRequest" runat="server" CssClass="form-control" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <!-- Textile-only section: visible only when the inquiry's DepartmentCode = IAT_TEXTILE.
                                 Hidden/untouched entirely for PJU (IAT_LIGHTING) inquiries. -->
                            <asp:Panel ID="pnlTextileDetails" runat="server" Visible="false">
                                <h4 class="section-title" style="margin-top: 20px;">Product Details</h4>
                                <div class="row clearfix">
                                    <div class="col-sm-3">
                                        <div class="form-group">
                                            <div class="form-line">
                                                <label>Item/Style Number:</label>
                                                <asp:TextBox ID="txtItemStyleNo" runat="server" CssClass="form-control" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-sm-3">
                                        <div class="form-group">
                                            <div class="form-line">
                                                <label>PO Number:</label>
                                                <asp:TextBox ID="txtPONumber" runat="server" CssClass="form-control" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-sm-2">
                                        <div class="form-group">
                                            <div class="form-line">
                                                <label>Quantity:</label>
                                                <asp:TextBox ID="txtQuantity" runat="server" CssClass="form-control" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <div class="form-line">
                                                <label>Product Description:</label>
                                                <asp:TextBox ID="txtProductDescription" runat="server" CssClass="form-control" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </asp:Panel>

                            <h4 class="section-title">Inspector Team</h4>
                            <div class="row clearfix">
                                <div class="col-sm-12">
                                    <asp:GridView ID="gvInspector" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered schedule-table"
                                        DataKeyNames="SNo" OnRowCommand="gvInspector_RowCommand" ShowFooter="false" GridLines="None">
                                        <Columns>
                                            <asp:TemplateField HeaderText="No." ItemStyle-Width="60px">
                                                <ItemTemplate>
                                                    <%# Eval("SNo") %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Inspector Name">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtInspectorName" runat="server" CssClass="form-control" Text='<%# Eval("InspectorName") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="" ItemStyle-Width="80px">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkRemoveInspector" runat="server" CssClass="btn btn-sm btn-danger"
                                                        CommandName="RemoveInspector" CommandArgument='<%# Eval("SNo") %>'>Remove</asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                    <asp:Button ID="btnAddInspector" runat="server" Text="+ Add Inspector" CssClass="btn btn-default" OnClick="btnAddInspector_Click" CausesValidation="false" />
                                </div>
                            </div>

                            <h4 class="section-title" style="margin-top: 20px;">Inspection Schedule</h4>
                            <div class="row clearfix">
                                <div class="col-sm-12">
                                    <asp:GridView ID="gvSchedule" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered schedule-table"
                                        DataKeyNames="SNo" OnRowCommand="gvSchedule_RowCommand" ShowFooter="false" GridLines="None">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Day">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtDayLabel" runat="server" CssClass="form-control" Text='<%# Eval("DayLabel") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Date">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtScheduleDate" runat="server" CssClass="form-control" TextMode="Date"
                                                        Text='<%# Eval("ScheduleDate", "{0:yyyy-MM-dd}") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Time">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtTimeSlot" runat="server" CssClass="form-control" Text='<%# Eval("TimeSlot") %>' placeholder="e.g. 09:00 - 10:00" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Person In Charge">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtPersonInCharge" runat="server" CssClass="form-control" Text='<%# Eval("PersonInCharge") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Activity">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtActivity" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="1" Text='<%# Eval("Activity") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="" ItemStyle-Width="80px">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkRemoveSchedule" runat="server" CssClass="btn btn-sm btn-danger"
                                                        CommandName="RemoveSchedule" CommandArgument='<%# Eval("SNo") %>'>Remove</asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                    <asp:Button ID="btnAddSchedule" runat="server" Text="+ Add Schedule Row" CssClass="btn btn-default" OnClick="btnAddSchedule_Click" CausesValidation="false" />
                                </div>
                            </div>

                            <div class="row clearfix" style="margin-top: 20px;">
                                <div class="col-sm-2">
                                    <div class="form-group">
                                        <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="btn btn-primary" OnClick="btnSubmit_Click" ValidationGroup="vgInspectionPlan" />
                                    </div>
                                </div>
                                <div class="col-sm-2">
                                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-warning" OnClick="btnClear_Click" CausesValidation="false" />
                                </div>
                            </div>

                            <asp:Label ID="lblMessage" runat="server" ForeColor="Green" Font-Bold="true"></asp:Label>

                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
