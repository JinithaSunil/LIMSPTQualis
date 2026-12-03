<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="PurchaseTracking.aspx.cs" Inherits="LIMS.PurchaseTracking" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .tracking-card {
            background: #fff;
            border: 1px solid #e9e9ef;
            border-radius: 12px;
            padding: 20px;
            margin-bottom: 18px;
            box-shadow: 0 3px 12px rgba(0,0,0,.04);
        }

        .tracking-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            gap: 12px;
            margin-bottom: 25px;
        }

            .tracking-header h5 {
                color: #343a40;
                font-size: 15px;
                font-weight: 600;
                margin-bottom: 5px;
            }

        .tracking-progress {
            display: flex;
            align-items: center;
            width: 100%;
        }

        .tracking-stage {
            display: flex;
            flex-direction: column;
            align-items: center;
            gap: 7px;
            min-width: 65px;
            font-size: 12px;
            color: #888;
            font-weight: 500;
        }

        .stage-circle {
            width: 32px;
            height: 32px;
            border-radius: 50%;
            background: #e9ecef;
            display: flex;
            align-items: center;
            justify-content: center;
            font-weight: 600;
            color: #777;
        }

        .tracking-stage.completed .stage-circle {
            background: #16a36a;
            color: white;
        }

        .tracking-stage.current .stage-circle {
            background: #b34788;
            color: white;
            box-shadow: 0 0 0 4px #f6e7ef;
        }

        .tracking-stage.completed {
            color: #16a36a;
        }

        .tracking-stage.current {
            color: #b34788;
            font-weight: 700;
        }

        .stage-line {
            height: 3px;
            background: #e9ecef;
            flex: 1;
            margin: 0 4px 20px;
            min-width: 12px;
        }

            .stage-line.completed {
                background: #16a36a;
            }

        .tracking-footer {
            display: flex;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 10px;
            border-top: 1px solid #eee;
            margin-top: 20px;
            padding-top: 12px;
            font-size: 12px;
            color: #666;
        }

        .status-badge {
            border-radius: 20px;
            padding: 6px 12px;
            font-size: 11px;
            font-weight: 600;
            white-space: nowrap;
        }

        .stage-reference {
            font-weight: bold;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <div class="row clearfix">
        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
            <div class="card">
                <hr class="violet">
                <div class="header">
                    <div class="row">
                        <div class="col-sm-7">
                            <h2>PURCHASE TRACKER</h2>
                        </div>
                    </div>
                </div>
                <div class="row-clearfix">
                    <div class="well" style="background: #fafafa; border: 1px solid #e5e5e5; padding: 20px; border-radius: 8px;">
                        <!-- Filters -->
                        <div class="row row-clearfix mb-3">
                            <asp:Repeater ID="rptPRItems" runat="server" OnItemDataBound="rptPRItems_ItemDataBound">
                                <ItemTemplate>

                                    <div class="tracking-card">
                                        <div class="tracking-header">
                                            <div>
                                                <h5><%# Eval("ItemCode") %> -
                       
                                                    <%# Eval("ItemName") %></h5>

                                                <small>Quantity: <%# Eval("Quantity") %>
                                                    <%# Eval("UOMName") %>
                                                </small>
                                            </div>

                                            <span class='status-badge <%# Eval("OverallStatusClass") %>'>Current Status:  <%# Eval("OverallStatus") %>
                                            </span>
                                        </div>
                                        <div class="tracking-progress">

                                            <!-- PR -->
                                            <div class='tracking-stage <%# Eval("PRStageClass") %>'>
                                                <span class="stage-circle">1</span>
                                                <span class="stage-name">PR</span>
                                                <span class="stage-reference">
                                                    <asp:HyperLink ID="lnkPR" runat="server"
                                                        Text='<%# Eval("PRNumber") %>'
                                                        NavigateUrl='<%# Eval("PRID", "~/GeneratePurchaseRequisitionReport.aspx?ID={0}") %>'
                                                        Target="_blank"
                                                        CssClass="document-link" />
                                                </span>
                                            </div>

                                            <div class='stage-line <%# Eval("PREnquiryLineClass") %>'></div>

                                            <!-- Enquiry -->
                                            <div class='tracking-stage <%# Eval("EnquiryStageClass") %>'>
                                                <span class="stage-circle">2</span>
                                                <span class="stage-name">Enquiry</span>
                                                <span class="stage-reference">
                                                    <asp:HyperLink ID="lnkEnquiry"
                                                        runat="server"
                                                        Text='<%# Eval("EnquiryID") %>'
                                                        NavigateUrl='<%# Eval("EnquiryID",
                                                        "~/generateEnquiryReport.aspx?EnquiryID={0}") %>'
                                                        Target="_blank"
                                                        CssClass="document-link"
                                                        Visible='<%# Eval("EnquiryID") != DBNull.Value %>' />
                                                </span>
                                            </div>

                                            <div class='stage-line <%# Eval("EnquiryQuotationLineClass") %>'></div>

                                            <!-- Quotation -->
                                            <div class='tracking-stage <%# Eval("QuotationStageClass") %>'>

                                                <span class="stage-circle">3</span>
                                                <span class="stage-name">Quotation</span>

                                                <div class="stage-reference">

                                                    <asp:Repeater ID="rptVendorQuotations"
                                                        runat="server">

                                                        <ItemTemplate>

                                                            <div class="quotation-link-item">

                                                                <asp:HyperLink ID="lnkQuotation"
                                                                    runat="server"
                                                                    Text='<%# Eval("VendorName") %>'
                                                                    NavigateUrl='<%# Eval("VendorID", 
                                                                    "~/generatevendorquotation.aspx?ID={0}") + 
                                                                    "&type=" + Eval("VendorQuotationID") %>'
                                                                    Target="_blank"
                                                                    CssClass="document-link" />

                                                            </div>

                                                        </ItemTemplate>

                                                    </asp:Repeater>

                                                </div>
                                            </div>

                                            <div class='stage-line <%# Eval("QuotationPOLineClass") %>'></div>

                                            <!-- PO -->
                                            <div class='tracking-stage <%# Eval("POStageClass") %>'>
                                                <span class="stage-circle">4</span>
                                                <span class="stage-name">PO</span>
                                                <span class="stage-reference">
                                                    <asp:HyperLink ID="lnkPO" runat="server"
                                                        Text='<%# Eval("PONumbers") %>'
                                                        NavigateUrl='<%# Eval("PurchaseOrderID", "~/generatePO.aspx?POID={0}") %>'
                                                        Target="_blank"
                                                        CssClass="document-link" />
                                                </span>
                                            </div>

                                            <div class='stage-line <%# Eval("POGRNLineClass") %>'></div>

                                            <!-- GRN -->
                                            <div class='tracking-stage <%# Eval("GRNStageClass") %>'>
                                                <span class="stage-circle">5</span>
                                                <span class="stage-name">GRN</span>
                                                <span class="stage-reference">
                                                    <asp:HyperLink ID="lnkGRN" runat="server"
                                                        Text='<%# Eval("GRNNumbers") %>'
                                                         NavigateUrl='<%# GetGRNUrl(Eval("InwardID")) %>'
                                                        Target="_blank"
                                                        CssClass="document-link" />
                                                </span>
                                            </div>

                                        </div>



                                    </div>

                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
