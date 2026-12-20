namespace TeknikServis.Formlar
{
    partial class FrmUrunler
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblBaslik = new DevExpress.XtraEditors.LabelControl();
            this.gridControl = new DevExpress.XtraGrid.GridControl();
            this.gridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.grpDetay = new DevExpress.XtraEditors.GroupControl();
            this.scrlAlanlar = new DevExpress.XtraEditors.XtraScrollableControl();
            this.pnlButonlar = new DevExpress.XtraEditors.PanelControl();
            this.lbltxtAd = new DevExpress.XtraEditors.LabelControl();
            this.txtAd = new DevExpress.XtraEditors.TextEdit();
            this.lbltxtMarka = new DevExpress.XtraEditors.LabelControl();
            this.txtMarka = new DevExpress.XtraEditors.TextEdit();
            this.lbllkpKategori = new DevExpress.XtraEditors.LabelControl();
            this.lkpKategori = new DevExpress.XtraEditors.LookUpEdit();
            this.lblcalcAlis = new DevExpress.XtraEditors.LabelControl();
            this.calcAlis = new DevExpress.XtraEditors.CalcEdit();
            this.lblcalcSatis = new DevExpress.XtraEditors.LabelControl();
            this.calcSatis = new DevExpress.XtraEditors.CalcEdit();
            this.lblspinStok = new DevExpress.XtraEditors.LabelControl();
            this.spinStok = new DevExpress.XtraEditors.SpinEdit();
            this.chkDurum = new DevExpress.XtraEditors.CheckEdit();
            this.btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            this.btnGuncelle = new DevExpress.XtraEditors.SimpleButton();
            this.btnSil = new DevExpress.XtraEditors.SimpleButton();
            this.btnTemizle = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpDetay)).BeginInit();
            this.grpDetay.SuspendLayout();
            this.scrlAlanlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlButonlar)).BeginInit();
            this.pnlButonlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtAd.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMarka.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpKategori.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcAlis.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcSatis.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinStok.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkDurum.Properties)).BeginInit();
            this.SuspendLayout();
            //
            // lblBaslik
            //
            this.lblBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.lblBaslik.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(56)))));
            this.lblBaslik.Appearance.Options.UseFont = true;
            this.lblBaslik.Appearance.Options.UseForeColor = true;
            this.lblBaslik.Appearance.Options.UseTextOptions = true;
            this.lblBaslik.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblBaslik.Size = new System.Drawing.Size(1200, 46);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Ürünler";
            //
            // gridControl
            //
            this.gridControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl.Location = new System.Drawing.Point(0, 46);
            this.gridControl.MainView = this.gridView;
            this.gridControl.Name = "gridControl";
            this.gridControl.Size = new System.Drawing.Size(830, 654);
            this.gridControl.TabIndex = 1;
            this.gridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { this.gridView });
            //
            // gridView
            //
            this.gridView.GridControl = this.gridControl;
            this.gridView.Name = "gridView";
            this.gridView.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.GridView_FocusedRowChanged);
            //
            // grpDetay
            //
            this.lbltxtAd.Location = new System.Drawing.Point(15, 10);
            this.lbltxtAd.Name = "lbltxtAd";
            this.lbltxtAd.Text = "Ürün Adı";
            this.txtAd.Location = new System.Drawing.Point(15, 29);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(330, 26);
            this.txtAd.TabIndex = 0;
            this.lbltxtMarka.Location = new System.Drawing.Point(15, 64);
            this.lbltxtMarka.Name = "lbltxtMarka";
            this.lbltxtMarka.Text = "Marka";
            this.txtMarka.Location = new System.Drawing.Point(15, 83);
            this.txtMarka.Name = "txtMarka";
            this.txtMarka.Size = new System.Drawing.Size(330, 26);
            this.txtMarka.TabIndex = 1;
            this.lbllkpKategori.Location = new System.Drawing.Point(15, 118);
            this.lbllkpKategori.Name = "lbllkpKategori";
            this.lbllkpKategori.Text = "Kategori";
            this.lkpKategori.Location = new System.Drawing.Point(15, 137);
            this.lkpKategori.Name = "lkpKategori";
            this.lkpKategori.Properties.NullText = "Seçiniz";
            this.lkpKategori.Size = new System.Drawing.Size(330, 26);
            this.lkpKategori.TabIndex = 2;
            this.lblcalcAlis.Location = new System.Drawing.Point(15, 172);
            this.lblcalcAlis.Name = "lblcalcAlis";
            this.lblcalcAlis.Text = "Alış Fiyatı (₺)";
            this.calcAlis.Location = new System.Drawing.Point(15, 191);
            this.calcAlis.Name = "calcAlis";
            this.calcAlis.Properties.DisplayFormat.FormatString = "n2";
            this.calcAlis.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.calcAlis.Size = new System.Drawing.Size(330, 26);
            this.calcAlis.TabIndex = 3;
            this.lblcalcSatis.Location = new System.Drawing.Point(15, 226);
            this.lblcalcSatis.Name = "lblcalcSatis";
            this.lblcalcSatis.Text = "Satış Fiyatı (₺)";
            this.calcSatis.Location = new System.Drawing.Point(15, 245);
            this.calcSatis.Name = "calcSatis";
            this.calcSatis.Properties.DisplayFormat.FormatString = "n2";
            this.calcSatis.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.calcSatis.Size = new System.Drawing.Size(330, 26);
            this.calcSatis.TabIndex = 4;
            this.lblspinStok.Location = new System.Drawing.Point(15, 280);
            this.lblspinStok.Name = "lblspinStok";
            this.lblspinStok.Text = "Stok Adedi";
            this.spinStok.Location = new System.Drawing.Point(15, 299);
            this.spinStok.Name = "spinStok";
            this.spinStok.Properties.IsFloatValue = false;
            this.spinStok.Properties.MaxValue = new decimal(new int[] { 30000, 0, 0, 0 });
            this.spinStok.Size = new System.Drawing.Size(330, 26);
            this.spinStok.TabIndex = 5;
            this.chkDurum.Location = new System.Drawing.Point(15, 334);
            this.chkDurum.Name = "chkDurum";
            this.chkDurum.Properties.Caption = "Satışta";
            this.chkDurum.Size = new System.Drawing.Size(330, 24);
            this.chkDurum.TabIndex = 6;
            //
            // btnKaydet
            //
            this.btnKaydet.Location = new System.Drawing.Point(13, 8);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(160, 36);
            this.btnKaydet.TabIndex = 7;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.Click += new System.EventHandler(this.BtnKaydet_Click);
            //
            // btnGuncelle
            //
            this.btnGuncelle.Location = new System.Drawing.Point(183, 8);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(160, 36);
            this.btnGuncelle.TabIndex = 8;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.Click += new System.EventHandler(this.BtnGuncelle_Click);
            //
            // btnSil
            //
            this.btnSil.Location = new System.Drawing.Point(13, 52);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(160, 36);
            this.btnSil.TabIndex = 9;
            this.btnSil.Text = "Sil";
            this.btnSil.Click += new System.EventHandler(this.BtnSil_Click);
            //
            // btnTemizle
            //
            this.btnTemizle.Location = new System.Drawing.Point(183, 52);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(160, 36);
            this.btnTemizle.TabIndex = 10;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.Click += new System.EventHandler(this.BtnTemizle_Click);
            //
            // scrlAlanlar
            //
            this.scrlAlanlar.Controls.Add(this.lbltxtAd);
            this.scrlAlanlar.Controls.Add(this.txtAd);
            this.scrlAlanlar.Controls.Add(this.lbltxtMarka);
            this.scrlAlanlar.Controls.Add(this.txtMarka);
            this.scrlAlanlar.Controls.Add(this.lbllkpKategori);
            this.scrlAlanlar.Controls.Add(this.lkpKategori);
            this.scrlAlanlar.Controls.Add(this.lblcalcAlis);
            this.scrlAlanlar.Controls.Add(this.calcAlis);
            this.scrlAlanlar.Controls.Add(this.lblcalcSatis);
            this.scrlAlanlar.Controls.Add(this.calcSatis);
            this.scrlAlanlar.Controls.Add(this.lblspinStok);
            this.scrlAlanlar.Controls.Add(this.spinStok);
            this.scrlAlanlar.Controls.Add(this.chkDurum);
            this.scrlAlanlar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.scrlAlanlar.Name = "scrlAlanlar";
            this.scrlAlanlar.TabIndex = 0;
            //
            // pnlButonlar
            //
            this.pnlButonlar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlButonlar.Controls.Add(this.btnKaydet);
            this.pnlButonlar.Controls.Add(this.btnGuncelle);
            this.pnlButonlar.Controls.Add(this.btnSil);
            this.pnlButonlar.Controls.Add(this.btnTemizle);
            this.pnlButonlar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButonlar.Name = "pnlButonlar";
            this.pnlButonlar.Size = new System.Drawing.Size(366, 96);
            this.pnlButonlar.TabIndex = 1;
            //
            // grpDetay
            //
            this.grpDetay.Controls.Add(this.scrlAlanlar);
            this.grpDetay.Controls.Add(this.pnlButonlar);
            this.grpDetay.Dock = System.Windows.Forms.DockStyle.Right;
            this.grpDetay.Location = new System.Drawing.Point(830, 46);
            this.grpDetay.Name = "grpDetay";
            this.grpDetay.Size = new System.Drawing.Size(370, 654);
            this.grpDetay.TabIndex = 2;
            this.grpDetay.Text = "Kayıt Bilgileri";
            //
            // FrmUrunler
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.gridControl);
            this.Controls.Add(this.grpDetay);
            this.Controls.Add(this.lblBaslik);
            this.Name = "FrmUrunler";
            this.Text = "Ürünler";
            this.Load += new System.EventHandler(this.FrmUrunler_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpDetay)).EndInit();
            this.scrlAlanlar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pnlButonlar)).EndInit();
            this.pnlButonlar.ResumeLayout(false);
            this.grpDetay.ResumeLayout(false);
            this.grpDetay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtAd.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMarka.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpKategori.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcAlis.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcSatis.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinStok.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkDurum.Properties)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraGrid.GridControl gridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView;
        private DevExpress.XtraEditors.GroupControl grpDetay;
        private DevExpress.XtraEditors.XtraScrollableControl scrlAlanlar;
        private DevExpress.XtraEditors.PanelControl pnlButonlar;
        private DevExpress.XtraEditors.LabelControl lbltxtAd;
        private DevExpress.XtraEditors.TextEdit txtAd;
        private DevExpress.XtraEditors.LabelControl lbltxtMarka;
        private DevExpress.XtraEditors.TextEdit txtMarka;
        private DevExpress.XtraEditors.LabelControl lbllkpKategori;
        private DevExpress.XtraEditors.LookUpEdit lkpKategori;
        private DevExpress.XtraEditors.LabelControl lblcalcAlis;
        private DevExpress.XtraEditors.CalcEdit calcAlis;
        private DevExpress.XtraEditors.LabelControl lblcalcSatis;
        private DevExpress.XtraEditors.CalcEdit calcSatis;
        private DevExpress.XtraEditors.LabelControl lblspinStok;
        private DevExpress.XtraEditors.SpinEdit spinStok;
        private DevExpress.XtraEditors.CheckEdit chkDurum;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnGuncelle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnTemizle;
    }
}
