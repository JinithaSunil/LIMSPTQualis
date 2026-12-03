<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="ApplicationList.aspx.cs" Inherits="LIMS.ApplicationList" %>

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
                                <h3>Application List</h3>
                            </div>
                            <div class="body">
                                <div class="row clearfix">
                                    <div class="form-group">

                                        <asp:GridView ID="gvApplications" runat="server" 
                                            DataKeyNames="ApplicationID,InquiryID,ApplicationStatusID" 
                                            AutoGenerateColumns="false"
                                            class="table table-bordered table-striped table-hover js-basic-example dataTable"
                                            OnRowCommand="gvApplications_RowCommand">
                                            <Columns>
                                                <asp:BoundField DataField="RequestNo" HeaderText="Request#" />
                                                <asp:BoundField DataField="ApplicationNo" HeaderText="Application#" />
                                                <asp:BoundField DataField="ApplicationDate" HeaderText="Date" DataFormatString="{0:dd-MM-yyyy}" />
                                                <asp:BoundField DataField="CompanyName" HeaderText="Customer Name" />
                                                <asp:BoundField DataField="StatusName" HeaderText="Status" />
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:Button ID="btnNext" runat="server" Text="Next" CssClass="btn btn-primary" CommandArgument='<%# DataBinder.Eval(Container, "RowIndex") %>' CommandName="Next" /><br />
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
