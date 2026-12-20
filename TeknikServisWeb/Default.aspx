<%@ Page Title="Ana Sayfa" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="TeknikServisWeb.Default" %>
<asp:Content ID="c1" ContentPlaceHolderID="Icerik" runat="server">
    <section class="hero">
        <div class="kap">
            <h1>Cihazınız emin ellerde.</h1>
            <p>Bilgisayar, telefon, televizyon, beyaz eşya ve küçük ev aletleri için hızlı ve şeffaf teknik servis. Cihazınızın durumunu seri numarası ile anında öğrenin.</p>
            <asp:Panel runat="server" CssClass="arama" DefaultButton="btnAra">
                <asp:TextBox ID="txtSeri" runat="server" placeholder="Seri numarası (örn. LNV-2024-0001)" MaxLength="30" />
                <asp:Button ID="btnAra" runat="server" Text="Sorgula" CssClass="btn" OnClick="btnAra_Click" />
            </asp:Panel>
        </div>
    </section>

    <div class="kap">
        <div class="sayilar">
            <div class="sayi"><b><asp:Literal ID="litServis" runat="server" /></b><span>Servis kaydı</span></div>
            <div class="sayi"><b><asp:Literal ID="litTamam" runat="server" /></b><span>Tamamlanan onarım</span></div>
            <div class="sayi"><b><asp:Literal ID="litMusteri" runat="server" /></b><span>Mutlu müşteri</span></div>
            <div class="sayi"><b><asp:Literal ID="litUrun" runat="server" /></b><span>Ürün çeşidi</span></div>
        </div>
    </div>

    <section class="bolum">
        <div class="kap">
            <h2>Hizmetlerimiz</h2>
            <p class="alt">Uzman teknisyenlerimizle arıza tespiti, onarım ve parça değişimi.</p>
            <div class="izgara">
                <div class="kart"><div class="ikon">&#128187;</div><h3>Bilgisayar</h3>Isınma, açılmama, yavaşlık, ekran ve klavye arızaları.</div>
                <div class="kart"><div class="ikon">&#128241;</div><h3>Telefon ve Tablet</h3>Ekran, batarya, şarj soketi ve yazılım sorunları.</div>
                <div class="kart"><div class="ikon">&#128250;</div><h3>Televizyon</h3>Görüntü yok, panel, güç kartı ve arka aydınlatma onarımı.</div>
                <div class="kart"><div class="ikon">&#129532;</div><h3>Beyaz Eşya</h3>Çamaşır, bulaşık makinesi ve buzdolabı arızaları.</div>
                <div class="kart"><div class="ikon">&#9749;</div><h3>Küçük Ev Aletleri</h3>Kahve makinesi, robot süpürge ve mutfak aletleri.</div>
                <div class="kart"><div class="ikon">&#128424;</div><h3>Yazıcı</h3>Kağıt sıkışması, baskı kalitesi ve kartuş sorunları.</div>
            </div>
        </div>
    </section>

    <section class="bolum" style="padding-top:0">
        <div class="kap">
            <h2>Ürünlerimiz</h2>
            <p class="alt">Mağazamızda satılan ürünler ve güncel fiyatlar.</p>
            <div class="filtre">
                <label for="<%= ddlKategori.ClientID %>">Kategori:</label>
                <asp:DropDownList ID="ddlKategori" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlKategori_SelectedIndexChanged" />
            </div>
            <div class="izgara">
                <asp:Repeater ID="rptUrun" runat="server">
                    <ItemTemplate>
                        <div class="kart urun">
                            <div class="marka"><%#: Eval("MARKA") %> • <%#: Eval("KATEGORI") %></div>
                            <h3><%#: Eval("AD") %></h3>
                            <div class="fiyat"><%#: string.Format("{0:c2}", Eval("SATISFIYAT")) %></div>
                            <span class='rozet <%# Convert.ToInt32(Eval("STOK")) > 5 ? "yesil" : Convert.ToInt32(Eval("STOK")) > 0 ? "amber" : "kirmizi" %>'>
                                <%# Convert.ToInt32(Eval("STOK")) > 5 ? "Stokta" : Convert.ToInt32(Eval("STOK")) > 0 ? "Son " + Eval("STOK") + " ürün" : "Tükendi" %>
                            </span>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <asp:Literal ID="litUrunYok" runat="server" />
        </div>
    </section>
</asp:Content>
