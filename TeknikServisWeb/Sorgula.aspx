<%@ Page Title="Cihaz Sorgula" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Sorgula.aspx.cs" Inherits="TeknikServisWeb.Sorgula" %>
<asp:Content ID="c1" ContentPlaceHolderID="Icerik" runat="server">
    <section class="bolum">
        <div class="kap">
            <h2>Cihaz Durumu Sorgulama</h2>
            <p class="alt">Servis fişinizdeki veya QR koddaki seri numarasını yazın.</p>
            <asp:Panel runat="server" CssClass="arama" DefaultButton="btnSorgula" style="box-shadow:none;border:1px solid var(--kenar)">
                <asp:TextBox ID="txtSeri" runat="server" placeholder="Seri numarası" MaxLength="30" />
                <asp:Button ID="btnSorgula" runat="server" Text="Sorgula" CssClass="btn" OnClick="btnSorgula_Click" />
            </asp:Panel>
            <asp:Literal ID="litMesaj" runat="server" />

            <asp:Panel ID="pnlSonuc" runat="server" Visible="false" CssClass="sonuc">
                <div class="kart">
                    <span class='rozet <%= DurumSinifi %>'><asp:Literal ID="litDurum" runat="server" /></span>
                    <h3 style="font-size:22px;margin-top:12px"><asp:Literal ID="litUrun" runat="server" /></h3>
                    <dl class="bilgi">
                        <dt>Seri numarası</dt><dd><asp:Literal ID="litSeri" runat="server" /></dd>
                        <dt>Servise geliş tarihi</dt><dd><asp:Literal ID="litGelis" runat="server" /></dd>
                        <dt>Teslim tarihi</dt><dd><asp:Literal ID="litCikis" runat="server" /></dd>
                    </dl>
                </div>
                <div class="kart">
                    <h3>Servis Geçmişi</h3>
                    <ul class="zaman">
                        <asp:Repeater ID="rptTakip" runat="server">
                            <ItemTemplate>
                                <li><time><%#: string.Format("{0:dd.MM.yyyy HH:mm}", Eval("TARIH")) %></time><%#: Eval("ACIKLAMA") %></li>
                            </ItemTemplate>
                        </asp:Repeater>
                    </ul>
                </div>
            </asp:Panel>
        </div>
    </section>
</asp:Content>
