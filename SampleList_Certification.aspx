<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="SampleList_Certification.aspx.cs" EnableEventValidation="true" Inherits="LIMS.SampleList_Certification" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script>
        function confirmAction(msg) { return confirm(msg); }
    </script>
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
                                <h3>Sample List - Certification</h3>
                            </div>
                            <div class="body">
                                <div class="row clearfix">
                                    <table>
                                        <tr>
                                            <td>
                                                <div class="col-4">
                                                    <asp:DropDownList ID="ddlYear" runat="server" class="form-control" OnSelectedIndexChanged="ddlYear_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                                </div>
                                            </td>
                                            <td>
                                                <div class="col-4">
                                                    <asp:DropDownList ID="ddlMonth" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddlMonth_SelectedIndexChanged" AutoPostBack="true">
                                                        <asp:ListItem Value="0">Select Month</asp:ListItem>
                                                        <asp:ListItem Value="1">January</asp:ListItem>
                                                        <asp:ListItem Value="2">February</asp:ListItem>
                                                        <asp:ListItem Value="3">March</asp:ListItem>
                                                        <asp:ListItem Value="4">April</asp:ListItem>
                                                        <asp:ListItem Value="5">May</asp:ListItem>
                                                        <asp:ListItem Value="6">June</asp:ListItem>
                                                        <asp:ListItem Value="7">July</asp:ListItem>
                                                        <asp:ListItem Value="8">August</asp:ListItem>
                                                        <asp:ListItem Value="9">September</asp:ListItem>
                                                        <asp:ListItem Value="10">October</asp:ListItem>
                                                        <asp:ListItem Value="11">November</asp:ListItem>
                                                        <asp:ListItem Value="12">December</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">&nbsp;</td>
                                        </tr>
                                    </table>
                                </div>
                                <div class="row clearfix">
                                    <div class="form-group">
                                        <asp:GridView ID="gvSampleList" runat="server" AutoGenerateColumns="false" DataKeyNames="InquiryId,CustomerId" class="table table-bordered table-striped table-hover js-basic-example dataTable" OnRowDataBound="gvSampleList_RowDataBound" OnRowCommand="gvSampleList_RowCommand">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Sl.No" ItemStyle-Width="70">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                                    </ItemTemplate>
                                                    <ItemStyle Width="30px"></ItemStyle>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="EnquirySeries" HeaderText="Inquiry No" />
                                                <asp:BoundField DataField="RequestNo" HeaderText="Request No" />
                                                <asp:BoundField DataField="Created" HeaderText="Received Date" DataFormatString="{0:dd, MMM yy}" />
                                                <asp:BoundField DataField="BuyerCustomerName" HeaderText="Buyer" />
                                                <asp:BoundField DataField="PONo" HeaderText="PO No" />
                                                <asp:BoundField DataField="ItemStyleNo" HeaderText="Item / Style No" />
                                                <asp:TemplateField HeaderText="View">
                                                    <ItemTemplate>
                                                        <asp:HyperLink ID="hypCustCRF" runat="server" Target="_blank" Visible="false">- Customer CRF</asp:HyperLink>
                                                    </ItemTemplate>
                                                    <ItemStyle Width="120px" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Status">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblStatusName" Text='<%# Eval("StatusName") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle Width="120px" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:Button ID="btnAccept" CommandArgument='<%# DataBinder.Eval(Container, "RowIndex") %>' Text="Accept" CommandName="Accept" runat="server" class="btn btn-success btn-xs" Height="30px" Visible="false" OnClientClick="return confirmAction('Accept this CRF and proceed to allocation?');" />
                                                        <asp:Button ID="btnReject" CommandArgument='<%# DataBinder.Eval(Container, "RowIndex") %>' Text="Reject" CommandName="Reject" runat="server" class="btn btn-danger btn-xs" Height="30px" Visible="false" OnClientClick="return confirmAction('Reject this CRF?');" />
                                                        <asp:Button ID="btnAllocate" CommandArgument='<%# DataBinder.Eval(Container, "RowIndex") %>' Text="Allocate" CommandName="Allocate" runat="server" class="btn btn-primary btn-xs" Height="30px" Visible="false" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <FooterStyle BackColor="White" ForeColor="#333333" />
                                            <PagerStyle BackColor="#b34788" ForeColor="White" HorizontalAlign="Center" />
                                            <RowStyle BackColor="White" ForeColor="#333333" Height="50px" HorizontalAlign="Left" VerticalAlign="Middle" />
                                            <SelectedRowStyle BackColor="#339966" ForeColor="White" />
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
