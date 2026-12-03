<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="PRApprovalTimeLine.aspx.cs" Inherits="LIMS.PRApprovalTimeLine" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <style>
        .timeline-container {
            padding: 20px;
        }

        .timeline-header {
            margin-bottom: 20px;
        }

        .timeline-header h4 {
            font-weight: 600;
            margin-bottom: 5px;
        }

        .item-card {
            background: #fff;
            border: 1px solid #e5e7eb;
            border-radius: 10px;
            margin-bottom: 20px;
            box-shadow: 0 2px 6px rgba(0,0,0,.04);
            overflow: hidden;
        }

        .item-header {
            background: #f8fafc;
            padding: 15px 18px;
            border-bottom: 1px solid #e5e7eb;
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 10px;
        }

        .item-header h5 {
            margin: 0;
            font-weight: 600;
            color: #334155;
        }

        .item-body {
            padding: 20px;
        }

        .approval-item {
            display: flex;
            position: relative;
            gap: 15px;
            padding-bottom: 25px;
        }

        .approval-item:last-child {
            padding-bottom: 0;
        }

        .approval-icon {
            width: 36px;
            height: 36px;
            min-width: 36px;
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 18px;
            font-weight: bold;
            z-index: 1;
        }

        .approval-item:not(:last-child)::before {
            content: '';
            position: absolute;
            left: 17px;
            top: 36px;
            bottom: 0;
            border-left: 2px solid #ddd;
        }

        .approval-item.approved .approval-icon {
            background: #dcfce7;
            color: #15803d;
        }

        .approval-item.pending .approval-icon {
            background: #fef3c7;
            color: #b45309;
        }

        .approval-item.waiting .approval-icon {
            background: #f1f5f9;
            color: #64748b;
        }

        .approval-content {
            flex: 1;
            border: 1px solid #e5e7eb;
            border-radius: 8px;
            padding: 12px 15px;
            background: #fff;
        }

        .approval-heading {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 10px;
        }

        .approval-heading strong {
            color: #334155;
        }

        .approval-status {
            font-size: 11px;
            padding: 4px 10px;
            border-radius: 20px;
            font-weight: 600;
        }

        .approval-item.approved .approval-status {
            background: #dcfce7;
            color: #15803d;
        }

        .approval-item.pending .approval-status {
            background: #fef3c7;
            color: #92400e;
        }

        .approval-item.waiting .approval-status {
            background: #f1f5f9;
            color: #64748b;
        }

        .approval-person {
            margin-top: 9px;
            font-weight: 600;
            color: #475569;
        }

        .approval-details,
        .approval-date {
            color: #64748b;
            font-size: 12px;
            margin-top: 5px;
        }

        .approval-remarks {
            margin-top: 9px;
            font-size: 13px;
            color: #475569;
        }

        .no-history {
            text-align: center;
            padding: 30px;
            color: #64748b;
        }

        .pr-summary {
            display: flex;
            gap: 20px;
            flex-wrap: wrap;
            margin-bottom: 20px;
        }

        .summary-box {
            padding: 12px 18px;
            background: #fff;
            border: 1px solid #e5e7eb;
            border-radius: 8px;
            min-width: 120px;
        }

        .summary-box strong {
            display: block;
            font-size: 22px;
        }

        .summary-box span {
            font-size: 12px;
            color: #64748b;
        }
    </style>

</asp:Content>


<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolderBody"
    runat="server">

    <div class="timeline-container">

        <div class="timeline-header">
            <h4>Purchase Requisition Approval Timeline</h4>
            <span class="text-muted">
                Item-wise approval tracking
            </span>
        </div>

        <asp:Repeater ID="rptApprovalTimeline"
            runat="server"
            OnItemDataBound="rptApprovalTimeline_ItemDataBound">

            <ItemTemplate>

                <div class="item-card">

                    <div class="item-header">

                        <div>
                            <h5>
                                <%# Eval("ItemName") %>
                            </h5>

                            <small class="text-muted">
                                Item ID:
                                <%# Eval("PurchaseRequisitionID") %>
                            </small>
                        </div>

                        <asp:Label ID="lblItemStatus"
    runat="server"
    CssClass="badge bg-light text-dark">
</asp:Label>

                    </div>

                    <div class="item-body">

                        <asp:Repeater ID="rptItemApproval"
                            runat="server">

                            <ItemTemplate>

                                <div class='approval-item <%# GetTimelineClass(Eval("Status"), Eval("IsSkipped")) %>'>

                                    <div class="approval-icon">
                                        <%# GetTimelineIcon(Eval("Status"), Eval("IsSkipped")) %>
                                    </div>

                                    <div class="approval-content">

                                        <div class="approval-heading">

                                            <strong>
                                                <%# Eval("ApprovalTitle") %>
                                            </strong>

                                            <span class="approval-status">
                                                <%# GetTimelineStatus(Eval("Status"), Eval("IsSkipped")) %>
                                            </span>

                                        </div>

                                        <div class="approval-person">
                                            <%# Eval("EmployeeName") %>
                                        </div>

                                        <div class="approval-details">

                                            <%# Eval("RoleName") %>
                                            <%# Eval("DepartmentName") %>

                                        </div>

                                        <div class="approval-remarks">
                                            <%# Eval("Remarks") %>
                                        </div>

                                        <div class="approval-date">
                                            <%# Eval("createddate", "{0:dd MMM yyyy hh:mm tt}") %>
                                        </div>

                                    </div>

                                </div>

                            </ItemTemplate>

                        </asp:Repeater>

                    </div>

                </div>

            </ItemTemplate>

        </asp:Repeater>

        <asp:Panel ID="pnlNoHistory"
            runat="server"
            Visible="false"
            CssClass="no-history">

            No approval history found for this Purchase Requisition.

        </asp:Panel>

    </div>

</asp:Content>
