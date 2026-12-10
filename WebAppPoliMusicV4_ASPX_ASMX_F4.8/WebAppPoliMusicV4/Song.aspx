<%@ Page Title="Song" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" Async="true" CodeBehind="Song.aspx.cs" Inherits="WebAppPoliMusicV4.Song" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Songs</h2>

    <h3>Datos obtenidos de llamada a servicio REST + XML</h3>
    <asp:GridView ID="gridViewSongRestXml" runat="server" CssClass="grid"></asp:GridView>
    <asp:Label ID="lblErrorRest" runat="server" ForeColor="Red"></asp:Label>
    <hr />

    <h3>WebMethod Read() &rarr; Song[]</h3>
    <asp:GridView ID="gridViewSong" runat="server" CssClass="grid" AutoGenerateColumns="true">
    </asp:GridView>

    <h3>WebMethod ReadDataSet() &rarr; DataSet.Tables[0]</h3>
    <asp:GridView ID="gridViewSong1" runat="server" CssClass="grid" AutoGenerateColumns="false" DataKeyNames="ID_SONG">
        <Columns>
            <asp:BoundField DataField="ID_SONG" HeaderText="Id" />
            <asp:BoundField DataField="SONG_NAME" HeaderText="Song Name" />
            <asp:TemplateField HeaderText="Song">
                <ItemTemplate>
                    <audio controls="controls" preload="none" src='<%# ResolveUrl(Eval("SONG_PATH").ToString()) %>'></audio>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
