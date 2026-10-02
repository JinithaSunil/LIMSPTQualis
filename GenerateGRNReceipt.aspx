<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeBehind="GenerateGRNReceipt.aspx.cs" Inherits="LIMS.GenerateGRNReceipt" %>

<!DOCTYPE html>
<html lang="en">
<head>
    <title>GR</title>
     <style>
     @font-face {
         font-family: 'SignatureFont';
         src: url('assets/fonts/GreatVibes-Regular.ttf') format('truetype');
     }

     .signature-font {
         font-family: 'SignatureFont', cursive;
     }

     .signature-image {
         max-width: 90%;
         max-height: 65px;
         width: auto;
         height: auto;
         object-fit: contain;
     }
 </style>
</head>
<body>
    <div id="divRequest" runat="server">
    </div>
</body>
</html>


