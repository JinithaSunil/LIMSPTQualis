<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="InspectionReportList.aspx.cs" Inherits="LIMS.InspectionReportList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .form-control {
            width: 100%;
        }

        .header {
            display: flex;
            align-items: center;
            gap: 15px;
            padding: 15px 20px;
            margin-bottom: 0;
            background-color: #fff;
        }

        .header h2 {
            margin: 0;
            font-size: 18px;
            white-space: nowrap;
            min-width: 150px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <div class="row clearfix">
        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
            <div class="card">
                <hr class="violet">
                <div class="header">
                    <div class="col-sm-2">
                        <h2>INSPECTION REPORTS</h2>
                    </div>
                    <div class="col-sm-3">
                        <asp:DropDownList ID="ddlConclusionFilter" runat="server" AutoPostBack="true" CssClass="form-control" OnSelectedIndexChanged="ddlConclusionFilter_SelectedIndexChanged">
                            <asp:ListItem Text="All Results" Value="" />
                            <asp:ListItem Text="MEET" Value="MEET" />
                            <asp:ListItem Text="DO NOT MEET" Value="DO NOT MEET" />
                        </asp:DropDownList>
                    </div>
                    <div class="col-sm-3">
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Search Work Order / Report No." OnTextChanged="txtSearch_TextChanged" AutoPostBack="true"></asp:TextBox>
                    </div>
                    <div class="col-sm-3">
                        <asp:TextBox ID="txtSearchText" runat="server" CssClass="form-control" placeholder="Search Company / Product" OnTextChanged="txtSearchText_TextChanged" AutoPostBack="true"></asp:TextBox>
                    </div>
                    <div class="col-sm-1">
                        <asp:ImageButton ID="imgSearch" runat="server" ImageUrl="images/search.png" OnClick="imgSearch_Click" />
                    </div>
                </div>

                <div class="body">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <div class="row">
                                <br />
                                <br />
                                <div class="col-lg-12 col-md-12 col-12 padding-0" style="width: 100%; height: 400px; overflow: auto">

                                    <asp:GridView ID="gvInspectionReportList" runat="server" AutoGenerateColumns="false" class="table table-bordered table-striped table-hover dt-responsive display" Width="100%"
                                        DataKeyNames="InspectionReportID">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sl No">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                                </ItemTemplate>
                                                <ItemStyle Width="3%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Work Order No">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblWorkOrderNo" runat="server" Text='<%# Eval("WorkOrderNo") %>' Width="100%"></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle Width="10%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Report No">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblReportNo" runat="server" Text='<%# Eval("ReportNo") %>' Width="100%"></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle Width="10%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Company Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCompanyName" runat="server" Text='<%# Eval("CompanyName") %>' ToolTip='<%# Eval("CompanyName") %>' Width="100%"></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle Width="18%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Product Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblProductName" runat="server" Text='<%# Eval("ProductName") %>' Width="100%"></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle Width="15%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Inspection Date">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblInspectionDate" runat="server" Text='<%# Eval("InspectionDate", "{0:dd-MMM-yyyy}") %>' Width="100%"></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle Width="10%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Created By">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCreatedByName" runat="server" Text='<%# Eval("CreatedByName") %>' Width="100%"></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle Width="12%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Result">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblConclusionResult" runat="server" Text='<%# Eval("ConclusionResult") %>' Width="100%"></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle Width="10%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Action">
                                                <ItemTemplate>
                                                    <asp:HyperLink ID="hypViewReport" runat="server" Text="View Report" CssClass="btn btn-primary"
                                                        NavigateUrl='<%# Eval("InspectionReportID","~/GenerateInspectionReport.aspx?ID={0}") %>' Target="_blank"></asp:HyperLink>
                                                </ItemTemplate>
                                                <ItemStyle Width="12%" />
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
