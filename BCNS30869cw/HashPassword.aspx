<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="HashPassword.aspx.cs" Inherits="BCNS30869cw.HashPassword" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
   

    <div class="container py-5">
        <asp:TextBox ID="txtPassword" runat="server" Text="test"></asp:TextBox>
        <asp:Button ID="btnHash" runat="server" Text="Hash Password" OnClick="btnHash_Click" />
        <br /><br />
        <asp:Label ID="lblResult" runat="server" Text=""></asp:Label>
    </div>


</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
</asp:Content>