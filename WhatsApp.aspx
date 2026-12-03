<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMasterFull.Master" AutoEventWireup="true" CodeBehind="WhatsApp.aspx.cs" Inherits="LIMS.WhatsApp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <asp:Button ID="btnSendInvoiceWhatsApp" runat="server" Text="Send Invoice" OnClick="btnSendInvoiceWhatsApp_Click" />
</asp:Content>
