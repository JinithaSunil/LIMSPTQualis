<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="PurchaseRequisitionList.aspx.cs" Inherits="LIMS.PurchaseRequisitionList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .approval-table {
            width: 100%;
            border-collapse: collapse;
            text-align: center;
        }

        .approval-tier {
            padding: 0px !important;
            border-right: 1px solid #e5e7eb;
            vertical-align: top;
        }

            .approval-tier:last-child {
                border-right: none;
            }

        /* Tier row */
        .approval-level {
            padding: 12px 5px;
            font-size: 13px;
            font-weight: 700;
            color: #374151;
            background: #f8f9fa;
            border-bottom: 1px solid #e5e7eb;
        }

        /* Approver row */
        .approver-row {
            min-height: 55px;
            padding: 10px 5px;
            display: flex;
            align-items: center;
            justify-content: center;
            border-bottom: 1px solid #e5e7eb;
        }

        .approver-name {
            font-size: 13px;
            line-height: 1.4;
            color: #374151;
            font-weight: 500;
        }

        /* Status row */
        .approval-status-row {
            min-height: 50px;
            padding: 8px 5px;
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .status-text {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            width: 38px;
            height: 30px;
            border-radius: 12px;
            font-size: 12px;
            font-weight: 700;
        }

        .approval-tier {
            border: 1px solid #ddd;
            background: #f8f9fa;
            padding: 10px 8px;
            vertical-align: top;
            min-width: 50px;
        }

        .approval-level {
            font-weight: 600;
            font-size: 13px;
            color: #555;
            margin-bottom: 6px;
        }

        .approver-name {
            display: block;
            font-size: 12px;
            font-weight: 500;
            color: #333;
            min-height: 32px;
        }

        .status-text {
            display: inline-block;
            padding: 4px 10px;
            border-radius: 12px;
            font-size: 11px;
            font-weight: 600;
            margin-top: 5px;
        }

            .status-text.green {
                background: #dff3e4;
                color: #247a3d;
            }

            .status-text.yellow {
                background: #fff3cd;
                color: #856404;
            }

            .status-text.red {
                background: #fde2e2;
                color: #b42318;
            }

            .status-text.gray {
                background: #e9ecef;
                color: #6c757d;
            }

        .status-circle {
            width: 32px;
            height: 32px;
            border-radius: 50%;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            font-weight: bold;
            color: #fff;
        }

        .approved {
            background: #2ecc71;
        }

        .reject {
            background: #e74c3c;
        }

        .new {
            background: #f1c40f;
            color: #000;
        }

        .disabled {
            background: #ddd;
            color: #666;
        }

        .pending {
            background:#ffff00ab;
            color: #666;
        }

        .skipped {
            background:#dbeafe;
            color: #666;
        }
         .not-set {
             background:#ddd;
             color: #666;
         }
        .status-text.green {
            color: #2ecc71;
            font-weight: 600;
        }

        .status-text.red {
            color: #e74c3c;
            font-weight: 600;
        }

        .status-box {
            border: 1px solid #ddd;
            border-radius: 12px;
            padding: 10px;
        }

        .status-title {
            font-weight: 600;
            color: #7b3fe4;
            margin-bottom: 6px;
        }

        .status-row {
            display: flex;
            gap: 10px;
            align-items: center;
        }

        .po-status-table {
            width: 100%;
            border-collapse: collapse;
            table-layout: fixed;
        }

            .po-status-table td {
                border: 1px solid #e5e7eb;
                text-align: center;
                vertical-align: middle;
            }

            .po-status-table .status-title {
                padding: 10px;
                text-align: center;
                font-weight: 600;
                color: #7c3aed;
                background: #f3f4f6;
            }

        .po-status-header td {
            padding: 10px 12px;
            font-weight: 600;
            color: #374151;
            text-align: center;
        }

        .po-status-values td {
            padding: 12px;
            text-align: center;
            height: 45px;
        }

        .po-status-label {
            display: inline-block;
            padding: 5px 12px;
            border-radius: 20px;
            font-size: 11px;
            font-weight: 600;
        }

            .po-status-label.green {
                background: #dcfce7;
                color: #16a34a;
            }

            .po-status-label.red {
                background: #fee2e2;
                color: #ef4444;
            }

        .form-control {
            width: 100%;
            font-size: 14px;
            line-height: 1.42857143;
            color: #555;
            border-radius: 4px;
            -webkit-box-shadow: inset 0 1px 1px rgba(0, 0, 0, .075);
            box-shadow: inset 0 1px 1px rgba(0, 0, 0, .075);
            -webkit-transition: border-color ease-in-out .15s, -webkit-box-shadow ease-in-out .15s;
            transition: border-color ease-in-out .15s, box-shadow ease-in-out .15s;
            border: 1px solid #ccc;
            padding: 6px 12px;
            background-color: #fff;
        }

        body {
            font-size: 14px;
        }

        .card {
            background: #fff;
            min-height: 50px;
            box-shadow: 0 2px 10px rgba(0, 0, 0, 0.2);
            position: relative;
            margin-bottom: 30px;
            border-radius: 2px;
        }

            .card .header {
                padding: 20px;
                border-bottom: 1px solid rgba(204, 204, 204, 0.35);
            }

            .card .body {
                padding: 20px;
            }

        hr.violet {
            border-top: 3px solid #7b1fa2;
            margin-top: 0;
        }

        .btn-secondary {
            color: #fff;
            background-color: #6c757d;
            border-color: #6c757d;
            margin-right: 5px;
        }

        .btn-primary {
            color: #fff;
            background-color: #007bff;
            border-color: #007bff;
        }

        .table {
            width: 100%;
            margin-bottom: 1rem;
            background-color: transparent;
        }

        .table-striped tbody tr:nth-of-type(odd) {
            background-color: rgba(0, 0, 0, 0.05);
        }

        .padding-0 {
            padding: 0;
        }

        /* Define general pill style */
        .pill {
            display: inline-block;
            padding: 6px 16px;
            border-radius: 20px;
            font-size: 13px;
            font-weight: 500;
            color: white;
            text-align: center;
            min-width: 120px;
            white-space: nowrap;
            box-shadow: 0 1px 3px rgba(0,0,0,0.1);
        }

            /* Specific status colors */
            .pill.New {
                background-color: #f0ad4e; /* Orange */
                color: white;
            }

            .pill.Approved {
                background-color: #3a753a; /* Green */
            }

            .pill.Rejected {
                background-color: #d9534f; /* Red */
            }

            .pill.ApprovedByGM {
                background-color: #5cb85c; /* Light Green */
            }

            .pill.ApprovedByStores {
                background-color: #43d4b5; /* Cyan */
            }

            .pill.ApprovedByHOD {
                background-color: #185794; /* Bright Blue */
                color: white;
            }
    </style>
    <script>
        function imgrefresh_Click() {
            // Your refresh logic here
            console.log("Refresh clicked!"); // Test if it works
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

                    <div class="row">
                        <div class="col-sm-6">
                            <h2>PURCHASE REQUISITION LIST</h2>
                        </div>
                        <div class="col-sm-4">
                            <asp:TextBox ID="TextBox1" runat="server" class="form-control" placeholder="Search Box"></asp:TextBox>
                        </div>
                        <div class="col-sm-1">
                            <asp:ImageButton ID="imgSearch" runat="server" ImageUrl="assets\img\search.png" OnClick="imgSearch_Click" />
                        </div>
                    </div>
                </div>
                <div class="body">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>

                            <!-- Project and PR Type Selection -->
                            <div class="row clearfix">
                                <div class="col-sm-8">
                                    <div class="form-group">
                                        <div class="form-line" style="visibility: hidden">
                                            <label>Select PR Type:</label>
                                            <asp:DropDownList ID="ddlPRType" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlPR_SelectedIndexChanged">
                                                <asp:ListItem Value="All" Selected="True">All</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-sm-1">
                                    <div class="form-group" style="margin-top: 25px; margin-left: 60px;">
                                        <a href="<%: Request.RawUrl %>">
                                            <i class="fa-solid fa-rotate" style="color: purple; font-size: 30px;"></i>
                                        </a>
                                    </div>
                                </div>

                                <div class="col-sm-1">
                                    <div class="form-group" style="margin-top: 24px; margin-left: 35px;">
                                        <asp:Button ID="btnDownload" runat="server" Text="Download" OnClick="btnDownload_Click" CssClass="btn btn-primary" />
                                    </div>
                                </div>
                            </div>

                            <!-- GridView Section -->

                            <div style="justify-content: center; margin: 10px 0;">
                                <asp:GridView ID="gvRequests" runat="server"
                                    AutoGenerateColumns="False"
                                    Font-Bold="True"
                                    AllowPaging="true"
                                    PageSize="5"
                                    AllowSorting="true"
                                    CssClass="table table-bordered table-striped table-hover js-basic-example dataTable"
                                    Width="100%"
                                    OnRowDataBound="gvRequests_RowDataBound"
                                    OnPageIndexChanging="gvRequests_PageIndexChanging"
                                    OnSorting="gvRequests_Sorting">

                                    <PagerSettings Mode="NumericFirstLast" PageButtonCount="5" Position="Bottom" />
                                    <PagerStyle CssClass="pagination-style" HorizontalAlign="Center" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sl#">
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 + (gvRequests.PageIndex * gvRequests.PageSize) %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="PR#">
                                            <ItemTemplate>
                                                <asp:HyperLink ID="hypPRID" runat="server"
                                                    Text='<%# Eval("PR") %>'
                                                    NavigateUrl='<%# Eval("PRID", "GeneratePurchaseRequisitionReport.aspx?ID={0}") %>'
                                                    Target="_blank" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="EmployeeName" HeaderText="Emp. Name" ItemStyle-Width="16%" SortExpression="EmployeeName" />
                                        <asp:BoundField DataField="Description" HeaderText="Description" ItemStyle-Width="25%" SortExpression="Description" />
                                        <asp:BoundField DataField="EmployeeDepartmentName" HeaderText="Dpt. Name" ItemStyle-Width="12%" SortExpression="EmployeeDepartmentName" />
                                        <asp:BoundField DataField="RequestDate" HeaderText="Request Date" DataFormatString="{0:dd-MMM-yyyy}" ItemStyle-Width="12%" SortExpression="RequestDate" />
                                        <asp:TemplateField HeaderText="Status" HeaderStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hdPR" runat="server" Value='<%#Eval("PRID") %>' />
                                                <asp:HiddenField ID="hdPRD" runat="server" Value='<%#Eval("PurchaseRequisitionID") %>' />
                                                <asp:Repeater ID="rptStatus" runat="server" OnItemDataBound="rptStatus_ItemDataBound">
                                                    <ItemTemplate>
                                                        <div class="status-box">
                                                            <asp:Repeater ID="rptApprovalLevels" runat="server"
                                                                OnItemDataBound="rptApprovalLevels_ItemDataBound">

                                                                <HeaderTemplate>
                                                                    <table class="approval-table">
                                                                        <tr>
                                                                </HeaderTemplate>

                                                                <ItemTemplate>

                                                                    <td class="approval-tier">

                                                                        <!-- Tier row -->
                                                                        <div class="approval-level">
                                                                            <%# "T" + Eval("ApprovalLevel") %>
                                                                        </div>

                                                                        <!-- Approver row -->
                                                                        <div class="approver-row">
                                                                            <asp:Label ID="lblApprover"
                                                                                runat="server"
                                                                                CssClass="approver-name">
                                                                            </asp:Label>
                                                                        </div>

                                                                        <!-- Status row -->
                                                                        <div class="approval-status-row">
                                                                            <asp:Label ID="lblApprovalStatus"
                                                                                runat="server"
                                                                                Text='<%#Eval("Status") %>' 
                                                                                CssClass="status-circle">
                                                                            </asp:Label>
                                                                            <asp:HiddenField ID="hdPRStatus" runat="server" Value='<%#Eval("StatusName") %>' />
                                                                        </div>

                                                                    </td>

                                                                </ItemTemplate>

                                                                <FooterTemplate>
                                                                    </tr>
                                                                </table>
                                                                </FooterTemplate>

                                                            </asp:Repeater>
                                                            <br />
                                                            <table class="po-status-table">

                                                                <tr>
                                                                    <td colspan="3" class="status-title">Status PO
                                                                    </td>
                                                                </tr>

                                                                <tr class="po-status-header">
                                                                    <td>Quote</td>
                                                                    <td>PO</td>
                                                                    <td>GRN</td>
                                                                </tr>

                                                                <tr class="po-status-values">

                                                                    <td>
                                                                        <asp:Label ID="lblQuote"
                                                                            runat="server"
                                                                            Text='<%# Eval("QuoteStatus") == DBNull.Value ? "-" : Eval("QuoteStatus").ToString() %>'
                                                                            CssClass='<%# Eval("QuoteStatus") != DBNull.Value && Eval("QuoteStatus").ToString() == "Create" ? "po-status-label green" : "po-status-label red" %>'>
                                                                        </asp:Label>
                                                                    </td>

                                                                    <td>
                                                                        <asp:Label ID="lblPO"
                                                                            runat="server"
                                                                            Text='<%# Eval("POStatus") == DBNull.Value ? "-" : Eval("POStatus").ToString() %>'
                                                                            CssClass='<%# Eval("POStatus") != DBNull.Value && Eval("POStatus").ToString() == "Create" ? "po-status-label green" : "po-status-label red" %>'>
                                                                        </asp:Label>
                                                                    </td>

                                                                    <td>
                                                                        <asp:Label ID="lblGRN"
                                                                            runat="server"
                                                                            Text='<%# Eval("GRNStatus") == DBNull.Value ? "-" : Eval("GRNStatus").ToString() %>'
                                                                            CssClass='<%# Eval("GRNStatus") != DBNull.Value && Eval("GRNStatus").ToString() == "Create" ? "po-status-label green" : "po-status-label red" %>'>
                                                                        </asp:Label>
                                                                    </td>

                                                                </tr>

                                                            </table>

                                                        </div>
                                                    </ItemTemplate>
                                                </asp:Repeater>


                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%--<asp:BoundField DataField="Status" HeaderText="Status" ItemStyle-Width="17%" SortExpression="Status" HtmlEncode="false" />--%>
                                        <%--<asp:BoundField DataField="PRType" HeaderText="PR Type" ItemStyle-Width="8%" SortExpression="PRType" />--%>
                                        <asp:BoundField DataField="StoreType" HeaderText="Item Type" ItemStyle-Width="10%" SortExpression="StoreType" />
                                    </Columns>
                                </asp:GridView>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
