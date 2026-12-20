<%@ Page Title="İletişim" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Iletisim.aspx.cs" Inherits="TeknikServisWeb.Iletisim" %>
<asp:Content ID="c1" ContentPlaceHolderID="Icerik" runat="server">
    <section class="bolum">
        <div class="kap" style="display:grid;grid-template-columns:1.4fr 1fr;gap:28px">
            <div>
                <h2>Bize Yazın</h2>
                <p class="alt">Fiyat bilgisi, randevu veya servis süreciyle ilgili sorularınızı iletin. Mesajınız doğrudan servis ekibimize ulaşır.</p>
                <asp:Literal ID="litSonuc" runat="server" />
                <asp:Panel ID="pnlForm" runat="server" CssClass="form" DefaultButton="btnGonder">
                    <div>
                        <label for="<%= txtAd.ClientID %>">Ad Soyad</label>
                        <asp:TextBox ID="txtAd" runat="server" CssClass="girdi" MaxLength="60" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtAd" CssClass="hata" Display="Dynamic" ErrorMessage="Ad soyad gerekli." />
                    </div>
                    <div>
                        <label for="<%= txtMail.ClientID %>">E-posta</label>
                        <asp:TextBox ID="txtMail" runat="server" CssClass="girdi" MaxLength="60" TextMode="Email" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtMail" CssClass="hata" Display="Dynamic" ErrorMessage="E-posta gerekli." />
                        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtMail" CssClass="hata" Display="Dynamic"
                            ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" ErrorMessage="Geçerli bir e-posta yazın." />
                    </div>
                    <div>
                        <label for="<%= txtKonu.ClientID %>">Konu</label>
                        <asp:TextBox ID="txtKonu" runat="server" CssClass="girdi" MaxLength="100" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtKonu" CssClass="hata" Display="Dynamic" ErrorMessage="Konu gerekli." />
                    </div>
                    <div>
                        <label for="<%= txtMesaj.ClientID %>">Mesajınız</label>
                        <asp:TextBox ID="txtMesaj" runat="server" TextMode="MultiLine" Rows="6" MaxLength="1000" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtMesaj" CssClass="hata" Display="Dynamic" ErrorMessage="Mesaj gerekli." />
                    </div>
                    <div><asp:Button ID="btnGonder" runat="server" Text="Mesajı Gönder" CssClass="btn" OnClick="btnGonder_Click" /></div>
                </asp:Panel>
            </div>
            <div>
                <div class="kart">
                    <h3>İletişim Bilgileri</h3>
                    <p>&#128205; Merkez Mah. Teknoloji Cad. No: 12<br />&#128222; 0 (212) 555 00 00<br />&#9993; servis@teknikservis.local</p>
                    <h3>Çalışma Saatleri</h3>
                    <p>Hafta içi 09:00 - 18:30<br />Cumartesi 10:00 - 16:00</p>
                </div>
                <div class="kart" style="margin-top:16px">
                    <h3>Cihazınız serviste mi?</h3>
                    <p>Seri numaranızla güncel durumu öğrenin.</p>
                    <a class="btn ikincil" href="Sorgula.aspx">Cihaz Sorgula</a>
                </div>
            </div>
        </div>
    </section>
</asp:Content>
