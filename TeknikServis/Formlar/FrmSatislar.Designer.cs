namespace TeknikServis.Formlar
{
    partial class FrmSatislar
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
            this.lbllkpUrun = new DevExpress.XtraEditors.LabelControl();
            this.lkpUrun = new DevExpress.XtraEditors.LookUpEdit();
            this.lbllkpCari = new DevExpress.XtraEditors.LabelControl();
            this.lkpCari = new DevExpress.XtraEditors.LookUpEdit();
            this.lbllkpPersonel = new DevExpress.XtraEditors.LabelControl();
            this.lkpPersonel = new DevExpress.XtraEditors.LookUpEdit();
            this.lblspinAdet = new DevExpress.XtraEditors.LabelControl();
            this.spinAdet = new DevExpress.XtraEditors.SpinEdit();
            this.lblcalcBirimFiyat = new DevExpress.XtraEditors.LabelControl();
            this.calcBirimFiyat = new DevExpress.XtraEditors.CalcEdit();
            this.lbltxtSeriNo = new DevExpress.XtraEditors.LabelControl();
            this.txtSeriNo = new DevExpress.XtraEditors.TextEdit();
            this.lbldateTarih = new DevExpress.XtraEditors.LabelControl();
            this.dateTarih = new DevExpress.XtraEditors.DateEdit();
            this.btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            this.btnGuncelle = new DevExpress.XtraEditors.SimpleButton();
            this.btnSil = new DevExpress.XtraEditors.SimpleButton();
            this.btnTemizle = new DevExpress.XtraEditors.SimpleButton();
            this.btnFatura = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpDetay)).BeginInit();
            this.grpDetay.SuspendLayout();
            this.scrlAlanlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlButonlar)).BeginInit();
            this.pnlButonlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lkpUrun.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpCari.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpPersonel.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinAdet.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcBirimFiyat.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSeriNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateTarih.Properties)).BeginInit();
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
            this.lblBaslik.Text = "Satışlar";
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
            this.lbllkpUrun.Location = new System.Drawing.Point(15, 10);
            this.lbllkpUrun.Name = "lbllkpUrun";
            this.lbllkpUrun.Text = "Ürün";
            this.lkpUrun.Location = new System.Drawing.Point(15, 29);
            this.lkpUrun.Name = "lkpUrun";
            this.lkpUrun.Properties.NullText = "Seçiniz";
            this.lkpUrun.Size = new System.Drawing.Size(330, 26);
            this.lkpUrun.TabIndex = 0;
            this.lbllkpCari.Location = new System.Drawing.Point(15, 64);
            this.lbllkpCari.Name = "lbllkpCari";
            this.lbllkpCari.Text = "Müşteri";
            this.lkpCari.Location = new System.Drawing.Point(15, 83);
            this.lkpCari.Name = "lkpCari";
            this.lkpCari.Properties.NullText = "Seçiniz";
            this.lkpCari.Size = new System.Drawing.Size(330, 26);
            this.lkpCari.TabIndex = 1;
            this.lbllkpPersonel.Location = new System.Drawing.Point(15, 118);
            this.lbllkpPersonel.Name = "lbllkpPersonel";
            this.lbllkpPersonel.Text = "Satışı Yapan Personel";
            this.lkpPersonel.Location = new System.Drawing.Point(15, 137);
            this.lkpPersonel.Name = "lkpPersonel";
            this.lkpPersonel.Properties.NullText = "Seçiniz";
            this.lkpPersonel.Size = new System.Drawing.Size(330, 26);
            this.lkpPersonel.TabIndex = 2;
            this.lblspinAdet.Location = new System.Drawing.Point(15, 172);
            this.lblspinAdet.Name = "lblspinAdet";
            this.lblspinAdet.Text = "Adet";
            this.spinAdet.Location = new System.Drawing.Point(15, 191);
            this.spinAdet.Name = "spinAdet";
            this.spinAdet.Properties.IsFloatValue = false;
            this.spinAdet.Properties.MaxValue = new decimal(new int[] { 30000, 0, 0, 0 });
            this.spinAdet.Size = new System.Drawing.Size(330, 26);
            this.spinAdet.TabIndex = 3;
            this.lblcalcBirimFiyat.Location = new System.Drawing.Point(15, 226);
            this.lblcalcBirimFiyat.Name = "lblcalcBirimFiyat";
            this.lblcalcBirimFiyat.Text = "Birim Fiyat (₺)";
            this.calcBirimFiyat.Location = new System.Drawing.Point(15, 245);
            this.calcBirimFiyat.Name = "calcBirimFiyat";
            this.calcBirimFiyat.Properties.DisplayFormat.FormatString = "n2";
            this.calcBirimFiyat.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.calcBirimFiyat.Size = new System.Drawing.Size(330, 26);
            this.calcBirimFiyat.TabIndex = 4;
            this.lbltxtSeriNo.Location = new System.Drawing.Point(15, 280);
            this.lbltxtSeriNo.Name = "lbltxtSeriNo";
            this.lbltxtSeriNo.Text = "Ürün Seri No";
            this.txtSeriNo.Location = new System.Drawing.Point(15, 299);
            this.txtSeriNo.Name = "txtSeriNo";
            this.txtSeriNo.Size = new System.Drawing.Size(330, 26);
            this.txtSeriNo.TabIndex = 5;
            this.lbldateTarih.Location = new System.Drawing.Point(15, 334);
            this.lbldateTarih.Name = "lbldateTarih";
            this.lbldateTarih.Text = "Satış Tarihi";
            this.dateTarih.Location = new System.Drawing.Point(15, 353);
            this.dateTarih.Name = "dateTarih";
            this.dateTarih.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            this.dateTarih.Size = new System.Drawing.Size(330, 26);
            this.dateTarih.TabIndex = 6;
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
            // btnFatura
            //
            this.btnFatura.Location = new System.Drawing.Point(13, 96);
            this.btnFatura.Name = "btnFatura";
            this.btnFatura.Size = new System.Drawing.Size(160, 36);
            this.btnFatura.TabIndex = 11;
            this.btnFatura.Text = "Fatura Oluştur";
            this.btnFatura.Click += new System.EventHandler(this.BtnFatura_Click);
            //
            // scrlAlanlar
            //
            this.scrlAlanlar.Controls.Add(this.lbllkpUrun);
            this.scrlAlanlar.Controls.Add(this.lkpUrun);
            this.scrlAlanlar.Controls.Add(this.lbllkpCari);
            this.scrlAlanlar.Controls.Add(this.lkpCari);
            this.scrlAlanlar.Controls.Add(this.lbllkpPersonel);
            this.scrlAlanlar.Controls.Add(this.lkpPersonel);
            this.scrlAlanlar.Controls.Add(this.lblspinAdet);
            this.scrlAlanlar.Controls.Add(this.spinAdet);
            this.scrlAlanlar.Controls.Add(this.lblcalcBirimFiyat);
            this.scrlAlanlar.Controls.Add(this.calcBirimFiyat);
            this.scrlAlanlar.Controls.Add(this.lbltxtSeriNo);
            this.scrlAlanlar.Controls.Add(this.txtSeriNo);
            this.scrlAlanlar.Controls.Add(this.lbldateTarih);
            this.scrlAlanlar.Controls.Add(this.dateTarih);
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
            this.pnlButonlar.Controls.Add(this.btnFatura);
            this.pnlButonlar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButonlar.Name = "pnlButonlar";
            this.pnlButonlar.Size = new System.Drawing.Size(366, 140);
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
            // FrmSatislar
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.gridControl);
            this.Controls.Add(this.grpDetay);
            this.Controls.Add(this.lblBaslik);
            this.Name = "FrmSatislar";
            this.Text = "Satışlar";
            this.Load += new System.EventHandler(this.FrmSatislar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpDetay)).EndInit();
            this.scrlAlanlar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pnlButonlar)).EndInit();
            this.pnlButonlar.ResumeLayout(false);
            this.grpDetay.ResumeLayout(false);
            this.grpDetay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lkpUrun.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpCari.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpPersonel.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinAdet.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcBirimFiyat.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSeriNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateTarih.Properties)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraGrid.GridControl gridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView;
        private DevExpress.XtraEditors.GroupControl grpDetay;
        private DevExpress.XtraEditors.XtraScrollableControl scrlAlanlar;
        private DevExpress.XtraEditors.PanelControl pnlButonlar;
        private DevExpress.XtraEditors.LabelControl lbllkpUrun;
        private DevExpress.XtraEditors.LookUpEdit lkpUrun;
        private DevExpress.XtraEditors.LabelControl lbllkpCari;
        private DevExpress.XtraEditors.LookUpEdit lkpCari;
        private DevExpress.XtraEditors.LabelControl lbllkpPersonel;
        private DevExpress.XtraEditors.LookUpEdit lkpPersonel;
        private DevExpress.XtraEditors.LabelControl lblspinAdet;
        private DevExpress.XtraEditors.SpinEdit spinAdet;
        private DevExpress.XtraEditors.LabelControl lblcalcBirimFiyat;
        private DevExpress.XtraEditors.CalcEdit calcBirimFiyat;
        private DevExpress.XtraEditors.LabelControl lbltxtSeriNo;
        private DevExpress.XtraEditors.TextEdit txtSeriNo;
        private DevExpress.XtraEditors.LabelControl lbldateTarih;
        private DevExpress.XtraEditors.DateEdit dateTarih;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnGuncelle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnTemizle;
        private DevExpress.XtraEditors.SimpleButton btnFatura;
    }
}
