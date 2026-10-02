<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="AllocateMultiple_Certification.aspx.cs" Inherits="LIMS.AllocateMultiple_Certification" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
                                <h3>Allocate Officers - Certification</h3>
                            </div>
                            <div class="body">
                                <div class="row clearfix">
                                    <div class="col-lg-4">
                                        <asp:ListBox ID="lstAllocateAll" runat="server" SelectionMode="Multiple" Rows="5" CssClass="form-control"></asp:ListBox>
                                        <small>Hold Ctrl to select multiple officers</small>
                                    </div>
                                    <div class="col-lg-4">
                                        <asp:Button ID="btnAllocateAll" runat="server" Text="Allocate to all reports" CssClass="btn btn-primary" OnClick="btnAllocateAll_Click" />
                                    </div>
                                </div>
                                <br />
                                <div class="row clearfix">
                                    <div class="form-group">
                                        <asp:GridView ID="gvSampleList" runat="server" AutoGenerateColumns="false" DataKeyNames="ReportID,DepartmentID" class="table table-bordered table-striped table-hover" OnRowDataBound="gvSampleList_RowDataBound" OnRowCommand="gvSampleList_RowCommand">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Sl.No" ItemStyle-Width="70">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                                    </ItemTemplate>
                                                    <ItemStyle Width="30px"></ItemStyle>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="ReportName" HeaderText="Report" />
                                                <asp:BoundField DataField="TestMethods" HeaderText="Test Method" />
                                                <asp:TemplateField HeaderText="Allocated Officers">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAllocated" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle Width="180px" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Allocate To">
                                                    <ItemTemplate>
                                                        <asp:ListBox ID="lstOfficers" runat="server" SelectionMode="Multiple" Rows="4" CssClass="form-control"></asp:ListBox>
                                                    </ItemTemplate>
                                                    <ItemStyle Width="200px" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Status">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblStatusName" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle Width="120px" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:Button ID="btnAllocate" CommandArgument='<%# DataBinder.Eval(Container, "RowIndex") %>' CommandName="AllocateReport" Text="Save" runat="server" class="btn btn-primary btn-xs" Height="30px" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <FooterStyle BackColor="White" ForeColor="#333333" />
                                            <PagerStyle BackColor="#b34788" ForeColor="White" HorizontalAlign="Center" />
                                            <RowStyle BackColor="White" ForeColor="#333333" Height="50px" HorizontalAlign="Left" VerticalAlign="Middle" />
                                            <SelectedRowStyle BackColor="#339966" ForeColor="White" />
                                        </asp:GridView>
                                        <asp:Button ID="btnSubmit" runat="server" OnClick="btnSubmit_Click" Text="Submit" CssClass="btn btn-primary" OnClientClick="return confirm('Submit allocation and move to Allocated For Testing?');" />
                                        <asp:Button ID="btnBack" runat="server" OnClick="btnBack_Click" Text="Back" CssClass="btn btn-default" />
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
