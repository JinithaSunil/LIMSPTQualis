<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="LSPRO_ApplicationListShow.aspx.cs" Inherits="LIMS.LSPRO_ApplicationListShow" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        /* Container */
        .gv-pager {
            margin: 20px 0;
            text-align: center;
        }

            /* The main bordered table */
            .gv-pager table {
                display: inline-block;
                border-collapse: collapse;
                background-color: #fff;
                border: 1px solid #ddd; /* Outer border */
                border-radius: 4px;
                overflow: hidden; /* Keeps corners rounded */
            }

            /* Individual cells */
            .gv-pager td {
                padding: 8px 16px;
                border-right: 1px solid #ddd;
                font-size: 14px;
                font-family: Arial, sans-serif;
                vertical-align: middle;
                text-align: center;
            }

                /* Remove right border from last item */
                .gv-pager td:last-child {
                    border-right: none;
                }

                /* Links (Purple) */
                .gv-pager td a {
                    text-decoration: none;
                    color: #a64d79;
                    display: block;
                }

                /* Hover effect */
                .gv-pager td:hover {
                    background-color: #f5f5f5;
                }

                /* The current active page */
                .gv-pager td.active-page {
                    background-color: #f9f9f9;
                    border-left: 3px solid #ccc; /* Thick gray line */
                    color: #000;
                    font-weight: bold;
                }

                    /* Override link color on active page if needed */
                    .gv-pager td.active-page a {
                        color: #000;
                    }
    </style>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <fieldset>
                <div class="row clearfix">
                    <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                        <div class="card">
                            <hr class="violet">
                            <div class="header">
                                <h3>Application List</h3>
                            </div>
                            <div class="body">
                                <div class="row clearfix">
                                    <div class="form-group">

                                        <%-- ================= SEARCH FILTERS ================= --%>
                                        <div class="row" style="margin-bottom: 15px; margin-left: 5px;">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <div class="form-line">
                                                        <label>Application No/Status</label>
                                                        <asp:TextBox ID="txtApplicationNo" runat="server" CssClass="form-control"
                                                            placeholder="Enter Application No./Status">
                                                        </asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <label>From Date</label>
                                                <div class="form-group">
                                                    <div class="form-line">
                                                        <asp:TextBox ID="txtFromDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <label>To Date</label>
                                                <div class="form-group">
                                                    <div class="form-line">
                                                        <asp:TextBox ID="txtToDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-md-3" style="padding-top: 0px;">
                                                <asp:LinkButton ID="LinkButton1" runat="server" CssClass="btn btn-primary"
                                                    OnClick="btnSearch_Click" Style="margin-top: 28px;">
                                                        <i class="fa fa-search me-1" style="font-size: 20px;"></i>
                                                </asp:LinkButton>
                                                <asp:LinkButton ID="LinkButton2" runat="server" CssClass="btn btn-secondary ms-2"
                                                    OnClick="btnReset_Click" Style="margin-top: 28px; margin-left: 20px;">
                                                        <i class="fa fa-rotate-right me-1"></i>
                                                </asp:LinkButton>
                                            </div>
                                        </div>
                                        <%-- ================================================= --%>

                                        <%-- Pager summary (e.g. "Showing 1-10 of 47 records") --%>
                                        <asp:Label ID="lblPagerSummary" runat="server" CssClass="pager-summary"></asp:Label>

                                        <asp:GridView ID="gvApplications" runat="server"
                                            DataKeyNames="ApplicationID,ApplicationStatusID"
                                            AutoGenerateColumns="false"
                                            CssClass="table table-bordered table-striped table-hover"
                                            OnRowCommand="gvApplications_RowCommand"
                                            OnPageIndexChanging="gvApplications_PageIndexChanging"
                                            AllowPaging="true"
                                            AllowCustomPaging="true"
                                            PageSize="10"
                                            PagerSettings-Mode="NumericFirstLast"
                                            PagerSettings-Position="Bottom"
                                            PagerSettings-FirstPageText="First"
                                            PagerSettings-LastPageText="Last &raquo;"
                                            PagerSettings-PreviousPageText="&laquo; Prev"
                                            PagerSettings-NextPageText="Next &raquo;"
                                            PagerStyle-CssClass="gv-pager"
                                            EmptyDataText="No records found.">

                                            <Columns>
                                                <asp:BoundField DataField="ApplicationID" HeaderText="Application ID" />
                                                <asp:BoundField DataField="RequestNumber" HeaderText="Application No." />
                                                <asp:BoundField DataField="CreatedOn" HeaderText="Date" DataFormatString="{0:dd-MM-yyyy}" />
                                                <asp:BoundField DataField="ProdCompanyName" HeaderText="Customer Name" />
                                                <asp:BoundField DataField="StatusName" HeaderText="Status" />
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:Button ID="btnNext" runat="server" Text="Next" CssClass="btn btn-primary"
                                                            CommandArgument='<%# DataBinder.Eval(Container, "RowIndex") %>'
                                                            CommandName="Next" />
                                                        <br />
                                                        <asp:Label ID="lblMessage" runat="server"></asp:Label>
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
            </fieldset>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
