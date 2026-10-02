<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="TemplateUpload.aspx.cs" Inherits="LIMS.TemplateUpload" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .btn {
            padding: 10px 20px;
            margin: 5px;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            font-size: 14px;
        }

        .btn-save {
            /*background-color: #4CAF50;*/
            background-color: #C4398B !important;
            color: white;
        }

        .btn-upload {
            /*background-color: #4CAF50;*/
            background-color: #b34788 !important;
            color: white;
        }

        .btn-download {
            /*background-color: #4CAF50;*/
            background-color: #b34788 !important;
            color: white;
        }

        .table-container {
            overflow-x: auto;
            overflow-y: visible;
            max-width: 100%;
            border: 1px solid #dee2e6;
            border-radius: 0.375rem;
        }

            .table-container::-webkit-scrollbar {
                height: 8px;
            }

            .table-container::-webkit-scrollbar-track {
                background: #f1f1f1;
                border-radius: 10px;
            }

            .table-container::-webkit-scrollbar-thumb {
                background: #888;
                border-radius: 10px;
            }

                .table-container::-webkit-scrollbar-thumb:hover {
                    background: #555;
                }

        .table-fixed {
            min-width: 1200px; /* Adjust based on your total column widths */
            margin-bottom: 0;
        }

            .table-fixed th,
            .table-fixed td {
                white-space: nowrap;
                vertical-align: middle;
            }

                /* Make the first column (Serial #) sticky */
                .table-fixed th:first-child,
                .table-fixed td:first-child {
                    position: sticky;
                    left: 0;
                    background-color: #fff;
                    z-index: 10;
                    border-right: 2px solid #dee2e6;
                }

                .table-fixed th:first-child {
                    background-color: #f8f9fa;
                }


        .text-wrap {
            white-space: normal !important;
            word-wrap: break-word;
            word-break: break-word;
            overflow-wrap: break-word;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="page-wrapper">
        <div class="page-content">
            <!-- Menu Card -->
            <div class="card">
                <hr class="violet">
                <div class="header">
                    <h2>Record's Template Upload</h2>
                </div>

                <!-- Table -->
                <div class="card">
                    <div class="card-body">
                        <div class="container-fluid mt-4">

                            <!-- Search bar -->
                            <div class="row mt-4 mb-4" style="margin-top: 23px; margin-bottom: 5px;">

                                <div class="col-md-4">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="form-control" Style="margin-top: 28px;"
                                                AutoPostBack="true" OnSelectedIndexChanged="ddlDepartment_SelectedIndexChanged">
                                                <asp:ListItem Text="---- Select Department ----" Value="" />
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-md-2 text-end">
                                    <asp:LinkButton ID="lnkDownload" runat="server" OnClick="lnkDownload_Click" CssClass="btn btn-download" Style="margin-top: 28px;">
                                        <i class="fa fa-download"></i> Sample Template
                                    </asp:LinkButton>
                                </div>

                                <div class="col-md-4">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Search by Report Name" Style="margin-top: 28px;" />
                                        </div>
                                    </div>
                                </div>

                                <div class="col-md-2 text-end">
                                    <asp:LinkButton ID="btnSearch" runat="server" CssClass="btn btn-primary" OnClick="btnSearch_Click" Style="margin-top: 28px;">
                                        <i class="fa fa-search me-1" style="font-size:20px;"></i>
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="btnReset" runat="server" CssClass="btn btn-secondary ms-2" OnClick="btnReset_Click" Style="margin-top: 28px; margin-left: 20px;">
                                        <i class="fa fa-rotate-right me-1"></i> 
                                    </asp:LinkButton>
                                </div>
                            </div>

                            <!-- Grid View with Horizontal Scroll -->
                            <div class="table-container" style="margin-top: 50px; margin-bottom: 50px;">
                                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" AllowPaging="true" PageSize="10"
                                    CssClass="table table-bordered table-striped table-fixed" OnPageIndexChanging="GridView1_PageIndexChanging"
                                    OnRowCommand="GridView1_RowCommand" HeaderStyle-CssClass="table-light">
                                    <Columns>
                                        <asp:TemplateField HeaderText="#" ItemStyle-Width="50px" HeaderStyle-Width="50px">
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:BoundField DataField="DepartmentName" HeaderText="Department" ItemStyle-Width="70px" HeaderStyle-Width="70px" />

                                        <asp:TemplateField HeaderText="Report Name"
                                            ItemStyle-Width="200px" HeaderStyle-Width="200px">
                                            <ItemTemplate>
                                                <div style="width: 200px; word-wrap: break-word; white-space: normal; overflow-wrap: break-word;">
                                                    <%# Eval("ReportName") %>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:BoundField DataField="DocNo" HeaderText="Doc. No." ItemStyle-Width="70px" HeaderStyle-Width="70px" />
                                        <asp:BoundField DataField="Template" HeaderText="Template" ItemStyle-Width="100px" HeaderStyle-Width="100px" />
                                        <asp:BoundField DataField="Template_BH" HeaderText="Template_BH" ItemStyle-Width="100px" HeaderStyle-Width="100px" />

                                        <asp:TemplateField HeaderText="Edit" ItemStyle-Width="20px" HeaderStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkEdit" runat="server" CommandName="ItemEdit" CommandArgument='<%# Eval("ReportID") + ";" + Eval("DepartmentId") %>'
                                                    ToolTip="Edit" >
                                                    <i class="fa fa-edit"></i>
                                                </asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                    <PagerStyle CssClass="pagination-ys" HorizontalAlign="Center" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="« First" LastPageText="Last »" Position="Bottom" />
                                </asp:GridView>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
