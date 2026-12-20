using System;
using System.Data.Entity.Infrastructure;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;

namespace TeknikServis.Yardimcilar
{
    /// <summary>Tüm formlarda ortak kullanılan görünüm ve mesaj yardımcıları.</summary>
    public static class Gorunum
    {
        /// <summary>Listeleme tablolarının ortak ayarları: salt okunur, arama paneli açık, satır seçimi.</summary>
        /// <summary>Sütunları içeriğe göre boyutlandırır; toplam genişlik ekrandan küçükse boşluğu dağıtır.</summary>
        public static void Sigdir(GridView v)
        {
            if (v.GridControl == null || v.Columns.Count == 0 || v.GridControl.Width < 50) return;
            v.BeginUpdate();
            try
            {
                v.OptionsView.ColumnAutoWidth = false;
                v.BestFitColumns();
                int toplam = 0;
                foreach (DevExpress.XtraGrid.Columns.GridColumn c in v.VisibleColumns)
                {
                    if (c.Width > 360) c.Width = 360;
                    toplam += c.Width;
                }
                v.OptionsView.ColumnAutoWidth = toplam < v.GridControl.ClientSize.Width - 24;
            }
            finally { v.EndUpdate(); }
        }

        public static void GridAyarla(GridView v)
        {
            v.OptionsBehavior.Editable = false;
            v.OptionsFind.AlwaysVisible = true;
            v.OptionsView.ShowIndicator = false;
            v.OptionsSelection.EnableAppearanceFocusedCell = false;
            v.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFullFocus;
            v.OptionsView.ColumnAutoWidth = true;
            // Sütunlar içeriğe göre genişler (isim, seri no kesilmez); sığmazsa yatay kaydırma çıkar.
            var g = v.GridControl;
            if (g != null)
            {
                g.DataSourceChanged += (s, e) => { if (g.IsHandleCreated) g.BeginInvoke(new Action(() => Sigdir(v))); else Sigdir(v); };
                g.Resize += (s, e) => Sigdir(v);
                g.HandleCreated += (s, e) => g.BeginInvoke(new Action(() => Sigdir(v)));
            }
            v.RowHeight = 28;
            v.OptionsView.EnableAppearanceEvenRow = true;
            v.Appearance.EvenRow.BackColor = Renk.Zemin;
            v.Appearance.HeaderPanel.FontStyleDelta = System.Drawing.FontStyle.Bold;
            v.Appearance.HeaderPanel.ForeColor = Renk.Yazi;
        }

        /// <summary>Kolon başlıklarını Türkçeleştirir: ("AD", "Ürün Adı", "STOK", "Stok" ...)</summary>
        public static void Basliklar(GridView v, params string[] ciftler)
        {
            for (int i = 0; i + 1 < ciftler.Length; i += 2)
            {
                var kolon = v.Columns.ColumnByFieldName(ciftler[i]);
                if (kolon != null) kolon.Caption = ciftler[i + 1];
            }
        }

        /// <summary>Verilen kolonları para (₺) biçiminde gösterir.</summary>
        public static void ParaKolonu(GridView v, params string[] alanlar)
        {
            foreach (string alan in alanlar)
            {
                var kolon = v.Columns.ColumnByFieldName(alan);
                if (kolon == null) continue;
                kolon.DisplayFormat.FormatType = FormatType.Numeric;
                kolon.DisplayFormat.FormatString = "c2";
            }
        }

        public static void KolonGizle(GridView v, params string[] alanlar)
        {
            foreach (string alan in alanlar)
            {
                var kolon = v.Columns.ColumnByFieldName(alan);
                if (kolon != null) kolon.Visible = false;
            }
        }

        public static bool Onay(string mesaj)
        {
            return XtraMessageBox.Show(mesaj, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        public static void Bilgi(string mesaj)
        {
            XtraMessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Uyari(string mesaj)
        {
            XtraMessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>Veritabanı hatalarını kullanıcının anlayacağı Türkçe mesaja çevirir.</summary>
        public static void Hata(Exception ex)
        {
            string mesaj;
            string ic = ex.GetBaseException().Message;
            if (ex is DbUpdateException && ic.Contains("REFERENCE"))
                mesaj = "Bu kayıt başka kayıtlarda kullanıldığı için silinemez.\n(Örneğin bu ürüne ait satış veya servis kaydı var.)";
            else if (ic.Contains("Yetersiz stok"))
                mesaj = "Yetersiz stok: satış adedi mevcut stoktan fazla.";
            else
                mesaj = ic;
            XtraMessageBox.Show(mesaj, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
