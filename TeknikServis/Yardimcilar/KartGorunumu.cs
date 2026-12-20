using System;
using System.Collections;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Tile;

namespace TeknikServis.Yardimcilar
{
    /// <summary>
    /// Bir ekrandaki tablonun (GridView) yanına aynı veriyi gösteren kart görünümü (DevExpress TileView) ekler.
    /// Kartlar HTML/CSS şablonuyla çizilir. Karta tıklanınca tablodaki aynı satır seçilir, böylece ekranın
    /// kayıt formu (sağdaki alanlar) değişmeden çalışır. "Kart / Tablo" düğmeleriyle görünüm değiştirilir.
    /// Kanban modunda kartlar bir sütuna göre (örn. durum) gruplanıp pano gibi gösterilir.
    /// </summary>
    public class KartGorunumu
    {
        public const string OrtakCss = @"
.kart { background-color: #FFFFFF; border: 1px solid #E3E5F0; border-radius: 12px; padding: 12px; display: flex; flex-direction: row; height: 100%; }
.kart:hover { border-color: #6D4AFF; background-color: #FBFAFF; }
.avatar { width: 46px; height: 46px; min-width: 46px; border-radius: 23px; background-color: #EEE9FF; color: #6D4AFF; font-size: 15px; font-weight: bold; display: flex; align-items: center; justify-content: center; margin-right: 12px; }
.govde { display: flex; flex-direction: column; flex-grow: 1; }
.baslik { font-size: 14px; font-weight: bold; color: #1F2340; }
.ust { font-size: 11px; color: #6E738C; }
.satir { font-size: 12px; color: #3A3F5C; margin-top: 3px; }
.soluk { color: #8A8FA8; }
.fiyat { font-size: 17px; font-weight: bold; color: #16193A; margin-top: 6px; }
.rozet { font-size: 11px; font-weight: bold; padding: 2px 8px; border-radius: 9px; margin-top: 6px; background-color: #EEF0FF; color: #6D4AFF; }
.yesil { background-color: #E8F7EE; color: #16A34A; }
.amber { background-color: #FFF5E0; color: #B45309; }
.kirmizi { background-color: #FDECEC; color: #DC2626; }
.mor { background-color: #EEE9FF; color: #6D4AFF; }
.yesil-yazi { color: #16A34A; font-weight: bold; font-size: 12px; }
.amber-yazi { color: #B45309; font-weight: bold; font-size: 12px; }
.kirmizi-yazi { color: #DC2626; font-weight: bold; font-size: 12px; }
.durum { margin-top: 6px; }
.not { background-color: #FFF8D6; border: 1px solid #F3E3A0; border-radius: 10px; padding: 14px; display: flex; flex-direction: column; height: 100%; }
.not:hover { border-color: #E0B800; }
.not.bitti { background-color: #F1F2F6; border-color: #E3E5F0; }
.notbaslik { font-size: 14px; font-weight: bold; color: #3D3300; }
.notmetin { font-size: 12px; color: #5C5330; margin-top: 6px; }
.bitti .notbaslik, .bitti .notmetin { color: #9A9EB3; }
";

        private readonly GridControl tablo;
        private readonly GridView tabloView;
        private readonly string idAlan;
        private readonly Action<DataRow> hesapla;
        private readonly string[] ekAlanlar;
        public GridControl KartGrid { get; private set; }
        public TileView Kart { get; private set; }
        public bool KartModu { get; private set; }
        public event Action KartCiftTiklandi;
        private SimpleButton btnKart, btnTablo;

        /// <param name="hesapla">Kartta gösterilecek birleşik metinleri (ad soyad, baş harfler...) her satır için hazırlar.</param>
        /// <param name="ekAlanlar">hesapla'nın doldurduğu ek alan adları.</param>
        public KartGorunumu(GridControl tablo, GridView tabloView, string idAlan, string html, string css, Size kartBoyu,
                            Action<DataRow> hesapla = null, params string[] ekAlanlar)
        {
            this.tablo = tablo; this.tabloView = tabloView; this.idAlan = idAlan; this.hesapla = hesapla; this.ekAlanlar = ekAlanlar ?? new string[0];
            KartGrid = new GridControl { Dock = tablo.Dock, Visible = true };
            Kart = new TileView(KartGrid);
            KartGrid.MainView = Kart;
            Kart.TileHtmlTemplate.Template = html;
            Kart.TileHtmlTemplate.Styles = OrtakCss + (css ?? "");
            Kart.OptionsTiles.ItemSize = kartBoyu;
            Kart.OptionsTiles.Orientation = Orientation.Vertical;
            Kart.OptionsTiles.IndentBetweenItems = 12;
            Kart.OptionsTiles.Padding = new Padding(14);
            Kart.OptionsTiles.ItemPadding = new Padding(0);
            Kart.OptionsTiles.ItemBorderVisibility = DevExpress.XtraEditors.TileItemBorderVisibility.Never;
            Kart.OptionsTiles.HighlightFocusedTileStyle = DevExpress.XtraGrid.Views.Tile.HighlightFocusedTileStyle.None;
            Kart.OptionsFind.AlwaysVisible = true;
            Kart.OptionsBehavior.Editable = false;
            Kart.Appearance.ItemNormal.BackColor = Renk.Zemin;
            Kart.Appearance.ItemNormal.Options.UseBackColor = true;
            Kart.ItemClick += (s, e) => TablodaSec(e.Item.RowHandle);
            Kart.ItemDoubleClick += (s, e) => { TablodaSec(e.Item.RowHandle); KartCiftTiklandi?.Invoke(); };

            var ana = tablo.Parent;
            ana.Controls.Add(KartGrid);
            ana.Controls.SetChildIndex(KartGrid, ana.Controls.GetChildIndex(tablo));
            tablo.DataSourceChanged += (s, e) => VeriAktar();
            VeriAktar();
        }

        /// <summary>Tablonun verisini kartlar için DataTable'a kopyalar ve ek alanları hesaplar.</summary>
        private void VeriAktar()
        {
            var dt = new DataTable("Kart");
            var liste = tablo.DataSource as IList;
            if (liste != null)
            {
                Type tip = liste.GetType().IsGenericType ? liste.GetType().GetGenericArguments()[0] : (liste.Count > 0 ? liste[0].GetType() : null);
                if (tip != null)
                {
                    var ozellikler = tip.GetProperties();
                    foreach (var p in ozellikler) dt.Columns.Add(p.Name, Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType);
                    foreach (string a in ekAlanlar) if (!dt.Columns.Contains(a)) dt.Columns.Add(a, typeof(string));
                    foreach (object x in liste)
                    {
                        var r = dt.NewRow();
                        foreach (var p in ozellikler) r[p.Name] = p.GetValue(x) ?? DBNull.Value;
                        hesapla?.Invoke(r);
                        dt.Rows.Add(r);
                    }
                }
            }
            Kart.BeginUpdate();
            try
            {
                Kart.Columns.Clear();
                KartGrid.DataSource = dt;
                Kart.PopulateColumns();
                foreach (GridColumn c in Kart.Columns) c.Visible = true;
                GruplamayiYenile?.Invoke();
            }
            finally { Kart.EndUpdate(); }
        }

        /// <summary>Satırdaki metin alanı (boşsa boş metin).</summary>
        public static string M(DataRow r, string alan) => r.Table.Columns.Contains(alan) && r[alan] != DBNull.Value ? Convert.ToString(r[alan]).Trim() : "";

        /// <summary>Ad ve soyaddan baş harfler.</summary>
        public static string BasHarf(string ad, string soyad) =>
            ((ad.Length > 0 ? ad.Substring(0, 1) : "") + (soyad.Length > 0 ? soyad.Substring(0, 1) : "")).ToUpper(new System.Globalization.CultureInfo("tr-TR"));

        /// <summary>Boş olmayan parçaları " • " ile birleştirir.</summary>
        public static string Birlestir(params string[] parcalar) => string.Join("  •  ", parcalar.Where(x => !string.IsNullOrWhiteSpace(x)));

        private Action GruplamayiYenile;

        /// <summary>Kartları bir sütunun değerlerine göre pano (Kanban) şeklinde gruplar.</summary>
        public void KanbanYap(string grupAlani, string[] grupSirasi, Func<string, Color> grupRengi)
        {
            Kart.OptionsTiles.LayoutMode = TileViewLayoutMode.Kanban;
            Kart.OptionsTiles.Orientation = Orientation.Horizontal;   // durumlar yan yana sütun, kartlar sütunda alt alta
            Kart.OptionsKanban.ShowGroupBackground = DevExpress.Utils.DefaultBoolean.True;
            Kart.OptionsDragDrop.AllowDrag = false;
            Kart.OptionsKanban.Groups.Clear();
            foreach (string g in grupSirasi)
            {
                var kg = new KanbanGroup { GroupValue = g, Caption = g };
                Kart.OptionsKanban.Groups.Add(kg);
            }
            GruplamayiYenile = () => { var c = Kart.Columns[grupAlani]; if (c != null) Kart.ColumnSet.GroupColumn = c; };
            GruplamayiYenile();
        }

        private void TablodaSec(int kartSatiri)
        {
            if (kartSatiri < 0) return;
            object id = Kart.GetRowCellValue(kartSatiri, idAlan);
            int h = tabloView.LocateByValue(idAlan, id);
            if (h < 0) return;
            tabloView.FocusedRowHandle = GridControl.InvalidRowHandle;   // aynı satırda da değişim olayı tetiklensin
            tabloView.FocusedRowHandle = h;
        }

        public void Goster(bool kart)
        {
            KartModu = kart;
            (kart ? (Control)KartGrid : tablo).BringToFront();
            if (btnKart == null) return;
            Boya(btnKart, kart);
            Boya(btnTablo, !kart);
        }

        private static void Boya(SimpleButton b, bool secili)
        {
            b.Appearance.BackColor = secili ? Renk.Mor : Color.White;
            b.Appearance.ForeColor = secili ? Color.White : Renk.Yazi;
            b.Appearance.Options.UseBackColor = b.Appearance.Options.UseForeColor = true;
        }

        /// <summary>"Kart | Tablo" düğme çiftini oluşturur.</summary>
        public Control Dugmeler(string kartYazi = "Kart", string tabloYazi = "Tablo")
        {
            var p = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false, BackColor = Color.Transparent, Margin = new Padding(0) };
            btnKart = new SimpleButton { Text = kartYazi, Size = new Size(84, 30), Margin = new Padding(0, 0, 4, 0) };
            btnTablo = new SimpleButton { Text = tabloYazi, Size = new Size(84, 30), Margin = new Padding(0) };
            btnKart.Click += (s, e) => Goster(true);
            btnTablo.Click += (s, e) => Goster(false);
            p.Controls.Add(btnKart); p.Controls.Add(btnTablo);
            Goster(KartModu);
            return p;
        }

        /// <summary>Düğmeleri ekran başlığının sağına, tablonun sağ kenarına hizalı yerleştirir.</summary>
        public void BaslikSaginaYerlestir(Control baslik)
        {
            var d = Dugmeler();
            var ana = baslik.Parent;
            ana.Controls.Add(d);
            d.BringToFront();
            Action yerlestir = () =>
            {
                int sag = Math.Max(tablo.Right, KartGrid.Right);
                d.Location = new Point(Math.Max(0, sag - d.Width - 12), baslik.Top + Math.Max(0, (baslik.Height - d.Height) / 2));
            };
            ana.Resize += (s, e) => yerlestir();
            d.SizeChanged += (s, e) => yerlestir();
            yerlestir();
        }
    }
}
