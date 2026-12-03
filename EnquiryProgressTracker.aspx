<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EnquiryProgressTracker.aspx.cs" Inherits="LIMS.EnquiryProgressTracker" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Enquiry Progress Tracker</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.13.2/font/bootstrap-icons.min.css"/>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
<%--    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />--%>
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&display=swap" rel="stylesheet" />
    <link href="https://fonts.googleapis.com/icon?family=Material+Icons" rel="stylesheet" type="text/css" />


    <style>
        :root {
            --brand: #ad4297;
            --brand-dark: #8f2e7c;
            --ink: #17213d;
            --muted: #68738b;
            --line: #e4e7ef;
            --green: #13864b;
            --blue: #2478ed;
            --amber: #e99a13;
            --red: #d94343;
        }

        body {
            background: #f7f8fc;
            color: var(--ink);
            font-family: Inter, Arial, sans-serif;
            font-size: 13px;
        }

        .page-wrap {
            padding: 22px;
            max-width: 1900px;
            margin: auto;
        }

        .page-title {
            font-size: 25px;
            font-weight: 700;
            letter-spacing: -.5px;
            margin: 0;
        }

        .page-subtitle {
            color: var(--muted);
            margin-top: 4px;
        }

        .brand-icon {
            width: 44px;
            height: 44px;
            border-radius: 12px;
            display: flex;
            align-items: center;
            justify-content: center;
            color: #fff;
            background: linear-gradient(145deg,#c05aa9,#94358a);
            font-size: 21px;
        }

        .panel {
            background: #fff;
            border: 1px solid var(--line);
            border-radius: 12px;
            box-shadow: 0 3px 14px rgba(27,39,75,.035);
        }

        .filters {
            padding: 17px;
            background: linear-gradient(120deg,#fff,#fbf7fc);
        }

        .form-label {
            font-size: 12px;
            font-weight: 600;
            margin-bottom: 6px;
            color: #303951;
        }

        .form-control, .form-select {
            min-height: 39px;
            border-color: #d9dce7;
            font-size: 12px;
            border-radius: 7px;
        }

        .btn-brand {
            background: var(--brand);
            color: #fff;
            border: 1px solid var(--brand);
        }

            .btn-brand:hover {
                background: var(--brand-dark);
                color: #fff;
            }

        .btn-outline-soft {
            background: #fff;
            border: 1px solid #d9dce7;
            color: #47516b;
        }

        .breadcrumb-chevron {
            font-size: 10px;
            color: #9aa2b2;
        }

        .btn-search::before {
            font-family: "bootstrap-icons";
            content: "\\f52a";
            margin-right: 7px;
        }

        .btn-reset::before {
            font-family: "bootstrap-icons";
            content: "\\f116";
            margin-right: 7px;
        }

        .metric {
            padding: 16px;
            min-height: 102px;
            display: flex;
            align-items: center;
            gap: 13px;
        }

        .metric-icon {
            width: 48px;
            height: 48px;
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 21px;
            flex-shrink: 0;
        }

        .metric-label {
            font-size: 12px;
            font-weight: 600;
            margin-bottom: 5px;
        }

        .metric-value {
            font-size: 26px;
            line-height: 1.05;
            font-weight: 700;
        }

        .metric-note {
            font-size: 11px;
            color: var(--muted);
            margin-top: 5px;
        }

        .m-green {
            background: #f4fcf7;
            border-color: #d5f0df;
        }

            .m-green .metric-icon {
                background: #dff6e8;
                color: #14864b;
            }

        .m-blue {
            background: #f4f8ff;
            border-color: #dce8ff;
        }

            .m-blue .metric-icon {
                background: #dfebff;
                color: #2478ed;
            }

        .m-amber {
            background: #fffaf0;
            border-color: #f9e8c4;
        }

            .m-amber .metric-icon {
                background: #fff0cc;
                color: #b76b00;
            }

        .m-purple {
            background: #fbf6ff;
            border-color: #edddff;
        }

            .m-purple .metric-icon {
                background: #f0e2ff;
                color: #8b3fc4;
            }

        .m-red {
            background: #fff6f6;
            border-color: #f7dddd;
        }

            .m-red .metric-icon {
                background: #ffe2e2;
                color: #c92e42;
            }

        .m-gray {
            background: #f7f8fb;
            border-color: #e1e4ec;
        }

            .m-gray .metric-icon {
                background: #e8ebf2;
                color: #526078;
            }

        .table-panel {
            overflow: hidden;
        }

        .table-heading {
            padding: 16px 18px;
            border-bottom: 1px solid var(--line);
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 12px;
        }

            .table-heading h2 {
                font-size: 15px;
                font-weight: 700;
                margin: 0;
            }

        .table-responsive {
            overflow-x: auto;
        }

        .tracker-table {
            min-width: 1450px;
            width: 100%;
            margin: 0;
            vertical-align: middle;
        }

            .tracker-table > thead > tr:first-child > th {
                background: #f1f0f7;
                border-bottom: 1px solid #dedfea;
                padding: 12px 10px;
                white-space: nowrap;
                font-size: 12px;
            }

            .tracker-table > thead > tr:nth-child(2) > th {
                background: #fbfbfe;
                font-size: 10px;
                font-weight: 600;
                color: #4f5870;
                padding: 9px 5px;
            }

            .tracker-table td {
                padding: 12px 9px;
                border-color: #e9ebf2;
            }

            .tracker-table tbody tr:hover {
                background: #fcf9fd;
            }

        .enquiry-link {
            color: var(--brand-dark);
            font-weight: 600;
            text-decoration: underline;
            text-underline-offset: 3px;
        }

        .timeline {
            display: flex;
            align-items: flex-start;
            min-width: 520px;
            padding: 2px 3px 0;
        }

        .milestone {
            flex: 1;
            min-width: 0;
            position: relative;
            text-align: center;
        }

            .milestone:not(:last-child)::after {
                content: "";
                position: absolute;
                top: 10px;
                left: calc(50% + 11px);
                right: calc(-50% + 11px);
                height: 4px;
                border-radius: 4px;
                background: #d7dae2;
                z-index: 0;
            }

            .milestone.done:not(:last-child)::after {
                background: linear-gradient(90deg,#13864b,#57b889);
            }

            .milestone .dot {
                position: relative;
                z-index: 1;
                width: 22px;
                height: 22px;
                border: 3px solid #c6c9d1;
                border-radius: 50%;
                margin: 0 auto 6px;
                background: #c6c9d1;
                color: #fff;
                display: flex;
                align-items: center;
                justify-content: center;
                font-size: 11px;
                font-weight: 700;
            }

            .milestone.done .dot {
                background: var(--green);
                border-color: var(--green);
            }

            .milestone.current .dot {
                background: var(--blue);
                border-color: var(--blue);
                box-shadow: 0 0 0 4px #e6efff;
            }

            .milestone.progress .dot {
                background: var(--amber);
                border-color: var(--amber);
            }

            .milestone.rejected .dot {
                background: var(--red);
                border-color: var(--red);
            }

            .milestone .stage {
                font-size: 10px;
                line-height: 1.25;
                font-weight: 600;
                color: #343d55;
                min-height: 25px;
            }

            .milestone .date {
                font-size: 10px;
                color: var(--muted);
                margin-top: 2px;
                white-space: nowrap;
            }

        .status-pill {
            display: inline-block;
            border-radius: 5px;
            padding: 6px 9px;
            font-size: 11px;
            font-weight: 600;
            white-space: nowrap;
        }

        .s-green {
            background: #d9f5e4;
            color: #086b3a;
        }

        .s-blue {
            background: #dfebff;
            color: #0758c7;
        }

        .s-amber {
            background: #fff0cc;
            color: #995500;
        }

        .s-purple {
            background: #f0e2ff;
            color: #7628a8;
        }

        .s-red {
            background: #ffe0e0;
            color: #ad1d2c;
        }

        .s-gray {
            background: #eceef3;
            color: #596276;
        }

        .amount {
            font-weight: 600;
            white-space: nowrap;
        }

        .action-btn {
            border: 1px solid #d6c3e8;
            background: #fff;
            color: var(--brand-dark);
            width: 31px;
            height: 31px;
            border-radius: 6px;
        }

        .table-footer {
            padding: 14px 18px;
            display: flex;
            justify-content: space-between;
            align-items: center;
            gap: 12px;
            color: var(--muted);
        }

        .pagination .page-link {
            color: #4e5870;
            border-color: #e1e4ed;
            font-size: 12px;
        }

        .pagination .active .page-link {
            background: var(--brand);
            border-color: var(--brand);
            color: #fff;
        }

        .empty-row {
            padding: 30px !important;
            text-align: center;
            color: var(--muted);
        }

        @media (max-width: 767px) {
            .page-wrap {
                padding: 12px;
            }

            .page-title {
                font-size: 20px;
            }

            .metric {
                padding: 12px;
            }

            .metric-value {
                font-size: 22px;
            }

            .table-footer {
                flex-direction: column;
                align-items: flex-start;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="page-wrap">
            <div class="d-flex align-items-center justify-content-between flex-wrap gap-3 mb-4">
                <div class="d-flex align-items-center gap-3">
                    <div class="brand-icon"><i class="bi bi-file-earmark-text" aria-hidden="true"></i></div>
                    <div>
                        <h1 class="page-title">Enquiry Progress Tracker</h1>
                        <div class="page-subtitle">Enquiry to Accepted Test Report | Accounts View</div>
                    </div>
                </div>
                <div class="text-secondary small"><i class="bi bi-house-door" aria-hidden="true"></i>Home &nbsp;<i class="bi bi-chevron-right breadcrumb-chevron" aria-hidden="true"></i>&nbsp; Accounts &nbsp;<i class="bi bi-chevron-right breadcrumb-chevron" aria-hidden="true"></i>&nbsp; <strong>Enquiry Progress Tracker</strong></div>
            </div>

            <asp:Panel ID="pnlFilters" runat="server" DefaultButton="btnSearch" CssClass="panel filters mb-3">
                <div class="row g-3 align-items-end">
                    <div class="col-6 col-md-2">
                        <label class="form-label" for="<%= txtFromDate.ClientID %>">From Date</label>
                        <asp:TextBox ID="txtFromDate" runat="server" TextMode="Date" CssClass="form-control" />
                    </div>
                    <div class="col-6 col-md-2">
                        <label class="form-label" for="<%= txtToDate.ClientID %>">To Date</label>
                        <asp:TextBox ID="txtToDate" runat="server" TextMode="Date" CssClass="form-control" />
                    </div>
                    <div class="col-6 col-md-2">
                        <label class="form-label">Customer</label>
                        <asp:DropDownList ID="ddlCustomer" runat="server" CssClass="form-select" />
                    </div>
                    <div class="col-6 col-md-2">
                        <label class="form-label">Request No.</label>
                        <asp:TextBox ID="txtEnquiryNo" runat="server" CssClass="form-control" placeholder="Search request no." />
                    </div>
                    <div class="col-6 col-md-2">
                        <label class="form-label">Report Status</label>
                        <asp:DropDownList ID="ddlReportStatus" runat="server" CssClass="form-select">
                            <asp:ListItem Text="All statuses" Value="" />
                            <asp:ListItem Text="Accepted" Value="Accepted" />
                            <asp:ListItem Text="Reviewed" Value="Reviewed" />
                            <asp:ListItem Text="In Testing" Value="In Testing" />
                            <asp:ListItem Text="Awaiting Samples" Value="Awaiting Samples" />
                            <asp:ListItem Text="Awaiting Quotation" Value="Awaiting Quotation" />
                            <asp:ListItem Text="Rejected" Value="Rejected" />
                        </asp:DropDownList>
                    </div>
                    <div class="col-6 col-md-2">
                        <label class="form-label">Invoice Status</label>
                        <asp:DropDownList ID="ddlInvoiceStatus" runat="server" CssClass="form-select">
                            <asp:ListItem Text="All statuses" Value="" />
                            <asp:ListItem Text="Pending" Value="Pending" />
                            <asp:ListItem Text="Invoiced" Value="Invoiced" />
                            <asp:ListItem Text="Not Applicable" Value="Not Applicable" />
                        </asp:DropDownList>
                    </div>
                    <div class="col-12 d-flex justify-content-end gap-2">
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-brand btn-search px-4" OnClick="btnSearch_Click" />
                        <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-outline-soft btn-reset px-4" CausesValidation="false" OnClick="btnReset_Click" />
                    </div>
                </div>
            </asp:Panel>

            <div class="row g-3 mb-3">
                <div class="col-6 col-xl-2">
                    <div class="panel metric m-green">
                        <div class="metric-icon"><i class="bi bi-file-earmark-check" aria-hidden="true"></i></div>
                        <div>
                            <div class="metric-label">Reports Accepted</div>
                            <div class="metric-value">
                                <asp:Label ID="lblAccepted" runat="server" Text="0" /></div>
                            <div class="metric-note">Ready for billing review</div>
                        </div>
                    </div>
                </div>
                <div class="col-6 col-xl-2">
                    <div class="panel metric m-blue">
                        <div class="metric-icon"><i class="bi bi-file-earmark-text" aria-hidden="true"></i></div>
                        <div>
                            <div class="metric-label">Report Reviewed</div>
                            <div class="metric-value">
                                <asp:Label ID="lblReviewed" runat="server" Text="0" /></div>
                            <div class="metric-note">Awaiting acceptance</div>
                        </div>
                    </div>
                </div>
                <div class="col-6 col-xl-2">
                    <div class="panel metric m-amber">
                        <div class="metric-icon"><i class="bi bi-flask" aria-hidden="true"></i></div>
                        <div>
                            <div class="metric-label">In Testing</div>
                            <div class="metric-value">
                                <asp:Label ID="lblTesting" runat="server" Text="0" /></div>
                            <div class="metric-note">Samples under testing</div>
                        </div>
                    </div>
                </div>
                <div class="col-6 col-xl-2">
                    <div class="panel metric m-purple">
                        <div class="metric-icon"><i class="bi bi-box-seam" aria-hidden="true"></i></div>
                        <div>
                            <div class="metric-label">Awaiting Samples</div>
                            <div class="metric-value">
                                <asp:Label ID="lblSamples" runat="server" Text="0" /></div>
                            <div class="metric-note">Samples not yet received</div>
                        </div>
                    </div>
                </div>
                <div class="col-6 col-xl-2">
                    <div class="panel metric m-red">
                        <div class="metric-icon"><i class="bi bi-file-earmark-x" aria-hidden="true"></i></div>
                        <div>
                            <div class="metric-label">No Quotation</div>
                            <div class="metric-value">
                                <asp:Label ID="lblNoQuotation" runat="server" Text="0" /></div>
                            <div class="metric-note">Quotation pending</div>
                        </div>
                    </div>
                </div>
                <div class="col-6 col-xl-2">
                    <div class="panel metric m-gray">
                        <div class="metric-icon"><i class="bi bi-file-earmark-text" aria-hidden="true"></i></div>
                        <div>
                            <div class="metric-label">Total Enquiries</div>
                            <div class="metric-value">
                                <asp:Label ID="lblTotal" runat="server" Text="0" /></div>
                            <div class="metric-note">Matching filters</div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="panel table-panel">
                <div class="table-heading">
                    <h2>Enquiry Lifecycle</h2>
                    <span class="text-secondary small">Each milestone shows its completion date</span>
                </div>
                <div class="table-responsive">
                    <asp:GridView ID="gvEnquiries" runat="server" AutoGenerateColumns="false"
                        CssClass="table tracker-table" GridLines="None" DataKeyNames="EnquiryID"
                        OnRowCommand="gvEnquiries_RowCommand" OnRowDataBound="gvEnquiries_RowDataBound"
                        EmptyDataText="No enquiries match the selected filters.">
                        <Columns>
                            <asp:TemplateField HeaderText="#">
                                <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
                                <ItemStyle Width="38px" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Enquiry No.">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkEnquiry" runat="server" CssClass="enquiry-link" Text='<%# Eval("EnquiryNo") %>' CommandName="ViewEnquiry" CommandArgument='<%# Eval("EnquiryID") %>' CausesValidation="false" /></ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="CustomerName" HeaderText="Customer" />
                            <asp:TemplateField HeaderText="Progress Timeline">
                                <HeaderStyle Width="560px" />
                                <ItemStyle Width="560px" />
                                <HeaderTemplate>Progress Timeline</HeaderTemplate>
                                <ItemTemplate>
                                    <div class="timeline">
                                        <div class='milestone <%# StageClass(Eval("EnquiryDate"), 1, Eval("CurrentStage"), Eval("Rejected")) %>'>
                                            <div class="dot"><%# StageSymbol(Eval("EnquiryDate"), 1, Eval("CurrentStage"), Eval("Rejected")) %></div>
                                            <div class="stage">Enquiry</div>
                                            <div class="date"><%# DateLabel(Eval("EnquiryDate")) %></div>
                                        </div>
                                        <div class='milestone <%# StageClass(Eval("QuotationDate"), 2, Eval("CurrentStage"), Eval("Rejected")) %>'>
                                            <div class="dot"><%# StageSymbol(Eval("QuotationDate"), 2, Eval("CurrentStage"), Eval("Rejected")) %></div>
                                            <div class="stage">Quotation</div>
                                            <div class="date"><%# DateLabel(Eval("QuotationDate")) %></div>
                                        </div>
                                        <div class='milestone <%# StageClass(Eval("SampleDate"), 3, Eval("CurrentStage"), Eval("Rejected")) %>'>
                                            <div class="dot"><%# StageSymbol(Eval("SampleDate"), 3, Eval("CurrentStage"), Eval("Rejected")) %></div>
                                            <div class="stage">Samples</div>
                                            <div class="date"><%# DateLabel(Eval("SampleDate")) %></div>
                                        </div>
                                        <div class='milestone <%# StageClass(Eval("TestingDate"), 4, Eval("CurrentStage"), Eval("Rejected")) %>'>
                                            <div class="dot"><%# StageSymbol(Eval("TestingDate"), 4, Eval("CurrentStage"), Eval("Rejected")) %></div>
                                            <div class="stage">Testing</div>
                                            <div class="date"><%# DateLabel(Eval("TestingDate")) %></div>
                                        </div>
                                        <div class='milestone <%# StageClass(Eval("ReviewedDate"), 5, Eval("CurrentStage"), Eval("Rejected")) %>'>
                                            <div class="dot"><%# StageSymbol(Eval("ReviewedDate"), 5, Eval("CurrentStage"), Eval("Rejected")) %></div>
                                            <div class="stage">Report Reviewed</div>
                                            <div class="date"><%# DateLabel(Eval("ReviewedDate")) %></div>
                                        </div>
                                        <div class='milestone <%# StageClass(Eval("AcceptedDate"), 6, Eval("CurrentStage"), Eval("Rejected")) %>'>
                                            <div class="dot"><%# StageSymbol(Eval("AcceptedDate"), 6, Eval("CurrentStage"), Eval("Rejected")) %></div>
                                            <div class="stage">Accepted</div>
                                            <div class="date"><%# DateLabel(Eval("AcceptedDate")) %></div>
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="ReportNo" HeaderText="Report No." />
                            <asp:TemplateField HeaderText="Report Status">
                                <ItemTemplate>
                                    <asp:Label ID="lblReportStatus" runat="server" Text='<%# Eval("ReportStatus") %>' CssClass='<%# StatusCss(Eval("ReportStatus")) %>' /></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Invoice Status">
                                <ItemTemplate>
                                    <asp:Label ID="lblInvoiceStatus" runat="server" Text='<%# Eval("InvoiceStatus") %>' CssClass='<%# StatusCss(Eval("InvoiceStatus")) %>' />
                                    <br />
                                    <asp:LinkButton ID="lnkInvoice" runat="server" CommandName="InvoiceGenerate" CommandArgument='<%# Eval("QuotationMasterID") %>'
                                        ToolTip="Generate Invoice">
                                        <i class="fa fa-file-lines" style="font-size:medium; margin-right: 12px;"></i> 
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="TotalAmount" HeaderText="Total Amount" DataFormatString="{0:N2}" HtmlEncode="false">
                                <ItemStyle CssClass="amount text-end" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Actions">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnDetails" runat="server" CssClass="action-btn" ToolTip="View details" CommandName="ViewEnquiry" CommandArgument='<%# Eval("EnquiryID") %>' CausesValidation="false" />
                                    <i class="material-icons">visibility</i>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
                <div class="table-footer">
                    <asp:Label ID="lblRecordCount" runat="server" Text="Showing 0 enquiries" />
                    <div class="d-flex align-items-center gap-2">
                        <asp:Label ID="lblPageInfo" runat="server" CssClass="small" />
                        <asp:Button ID="btnPrevious" runat="server" Text="‹ Previous" CssClass="btn btn-sm btn-outline-soft" OnClick="btnPrevious_Click" CausesValidation="false" />
                        <asp:Button ID="btnNext" runat="server" Text="Next ›" CssClass="btn btn-sm btn-outline-soft" OnClick="btnNext_Click" CausesValidation="false" />
                    </div>
                </div>
            </div>
            <div class="text-secondary small mt-3">Note: “Accepted” means the report is eligible for Accounts review; invoice creation should still follow your commercial rules.</div>
        </div>
    </form>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
