<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WebAppPoliMusicV4._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="jumbotron">
        <h1>PoliMusic V4</h1>
        <p class="lead">WebApp ASP.NET Web Forms (.NET Framework 4.8) que consume el WebService SOAP + XML WebServiceSong.asmx.</p>
        <p><a runat="server" href="~/Song" class="btn">Ver canciones &raquo;</a></p>
    </div>
</asp:Content>
