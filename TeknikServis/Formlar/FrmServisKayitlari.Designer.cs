namespace TeknikServis.Formlar
{
    partial class FrmServisKayitlari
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
            this.lbltxtSeriNo = new DevExpress.XtraEditors.LabelControl();
            this.txtSeriNo = new DevExpress.XtraEditors.TextEdit();
            this.lbllkpUrun = new DevExpress.XtraEditors.LabelControl();
            this.lkpUrun = new DevExpress.XtraEditors.LookUpEdit();
            this.lbllkpCari = new DevExpress.XtraEditors.LabelControl();
            this.lkpCari = new DevExpress.XtraEditors.LookUpEdit();
            this.lbllkpPersonel = new DevExpress.XtraEditors.LabelControl();
            this.lkpPersonel = new DevExpress.XtraEditors.LookUpEdit();
            this.lbldateGelis = new DevExpress.XtraEditors.LabelControl();
            this.dateGelis = new DevExpress.XtraEditors.DateEdit();
            this.lbldateCikis = new DevExpress.XtraEditors.LabelControl();
            this.dateCikis = new DevExpress.XtraEditors.DateEdit();
            this.lblcmbDurum = new DevExpress.XtraEditors.LabelControl();
            this.cmbDurum = new DevExpress.XtraEditors.ComboBoxEdit();
            this.lblmemoAriza = new DevExpress.XtraEditors.LabelControl();
            this.memoAriza = new DevExpress.XtraEditors.MemoEdit();
            this.btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            this.btnGuncelle = new DevExpress.XtraEditors.SimpleButton();
            this.btnSil = new DevExpress.XtraEditors.SimpleButton();
            this.btnTemizle = new DevExpress.XtraEditors.SimpleButton();
            this.btnDetay = new DevExpress.XtraEditors.SimpleButton();
            this.btnQr = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpDetay)).BeginInit();
            this.grpDetay.SuspendLayout();
            this.scrlAlanlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlButonlar)).BeginInit();
            this.pnlButonlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtSeriNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpUrun.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpCari.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpPersonel.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateGelis.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateCikis.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDurum.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoAriza.Properties)).BeginInit();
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
            this.lblBaslik.Text = "Servis Kayıtları (Arızalı Ürün Kabul)";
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
            this.lbltxtSeriNo.Location = new System.Drawing.Point(15, 10);
            this.lbltxtSeriNo.Name = "lbltxtSeriNo";
            this.lbltxtSeriNo.Text = "Seri No";
            this.txtSeriNo.Location = new System.Drawing.Point(15, 29);
            this.txtSeriNo.Name = "txtSeriNo";
            this.txtSeriNo.Size = new System.Drawing.Size(160, 26);
            this.txtSeriNo.TabIndex = 0;
            this.lbllkpUrun.Location = new System.Drawing.Point(185, 10);
            this.lbllkpUrun.Name = "lbllkpUrun";
            this.lbllkpUrun.Text = "Ürün";
            this.lkpUrun.Location = new System.Drawing.Point(185, 29);
            this.lkpUrun.Name = "lkpUrun";
            this.lkpUrun.Properties.NullText = "Seçiniz";
            this.lkpUrun.Size = new System.Drawing.Size(160, 26);
            this.lkpUrun.TabIndex = 1;
            this.lbllkpCari.Location = new System.Drawing.Point(15, 64);
            this.lbllkpCari.Name = "lbllkpCari";
            this.lbllkpCari.Text = "Müşteri";
            this.lkpCari.Location = new System.Drawing.Point(15, 83);
            this.lkpCari.Name = "lkpCari";
            this.lkpCari.Properties.NullText = "Seçiniz";
            this.lkpCari.Size = new System.Drawing.Size(160, 26);
            this.lkpCari.TabIndex = 2;
            this.lbllkpPersonel.Location = new System.Drawing.Point(185, 64);
            this.lbllkpPersonel.Name = "lbllkpPersonel";
            this.lbllkpPersonel.Text = "Teknisyen";
            this.lkpPersonel.Location = new System.Drawing.Point(185, 83);
            this.lkpPersonel.Name = "lkpPersonel";
            this.lkpPersonel.Properties.NullText = "Seçiniz";
            this.lkpPersonel.Size = new System.Drawing.Size(160, 26);
            this.lkpPersonel.TabIndex = 3;
            this.lbldateGelis.Location = new System.Drawing.Point(15, 118);
            this.lbldateGelis.Name = "lbldateGelis";
            this.lbldateGelis.Text = "Geliş Tarihi";
            this.dateGelis.Location = new System.Drawing.Point(15, 137);
            this.dateGelis.Name = "dateGelis";
            this.dateGelis.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            this.dateGelis.Size = new System.Drawing.Size(160, 26);
            this.dateGelis.TabIndex = 4;
            this.lbldateCikis.Location = new System.Drawing.Point(185, 118);
            this.lbldateCikis.Name = "lbldateCikis";
            this.lbldateCikis.Text = "Çıkış Tarihi";
            this.dateCikis.Location = new System.Drawing.Point(185, 137);
            this.dateCikis.Name = "dateCikis";
            this.dateCikis.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            this.dateCikis.Size = new System.Drawing.Size(160, 26);
            this.dateCikis.TabIndex = 5;
            this.lblcmbDurum.Location = new System.Drawing.Point(15, 172);
            this.lblcmbDurum.Name = "lblcmbDurum";
            this.lblcmbDurum.Text = "Durum";
            this.cmbDurum.Location = new System.Drawing.Point(15, 191);
            this.cmbDurum.Name = "cmbDurum";
            this.cmbDurum.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cmbDurum.Size = new System.Drawing.Size(160, 26);
            this.cmbDurum.TabIndex = 6;
            this.lblmemoAriza.Location = new System.Drawing.Point(15, 226);
            this.lblmemoAriza.Name = "lblmemoAriza";
            this.lblmemoAriza.Text = "Müşterinin Arıza Açıklaması";
            this.memoAriza.Location = new System.Drawing.Point(15, 245);
            this.memoAriza.Name = "memoAriza";
            this.memoAriza.Size = new System.Drawing.Size(330, 80);
            this.memoAriza.TabIndex = 7;
            //
            // btnKaydet
            //
            this.btnKaydet.Location = new System.Drawing.Point(13, 8);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(160, 36);
            this.btnKaydet.TabIndex = 8;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.Click += new System.EventHandler(this.BtnKaydet_Click);
            //
            // btnGuncelle
            //
            this.btnGuncelle.Location = new System.Drawing.Point(183, 8);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(160, 36);
            this.btnGuncelle.TabIndex = 9;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.Click += new System.EventHandler(this.BtnGuncelle_Click);
            //
            // btnSil
            //
            this.btnSil.Location = new System.Drawing.Point(13, 52);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(160, 36);
            this.btnSil.TabIndex = 10;
            this.btnSil.Text = "Sil";
            this.btnSil.Click += new System.EventHandler(this.BtnSil_Click);
            //
            // btnTemizle
            //
            this.btnTemizle.Location = new System.Drawing.Point(183, 52);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(160, 36);
            this.btnTemizle.TabIndex = 11;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.Click += new System.EventHandler(this.BtnTemizle_Click);
            //
            // btnDetay
            //
            this.btnDetay.Location = new System.Drawing.Point(13, 96);
            this.btnDetay.Name = "btnDetay";
            this.btnDetay.Size = new System.Drawing.Size(160, 36);
            this.btnDetay.TabIndex = 12;
            this.btnDetay.Text = "Arıza Detayı / Geçmiş";
            this.btnDetay.Click += new System.EventHandler(this.BtnDetay_Click);
            //
            // btnQr
            //
            this.btnQr.Location = new System.Drawing.Point(183, 96);
            this.btnQr.Name = "btnQr";
            this.btnQr.Size = new System.Drawing.Size(160, 36);
            this.btnQr.TabIndex = 13;
            this.btnQr.Text = "QR Kod";
            this.btnQr.Click += new System.EventHandler(this.BtnQr_Click);
            //
            // scrlAlanlar
            //
            this.scrlAlanlar.Controls.Add(this.lbltxtSeriNo);
            this.scrlAlanlar.Controls.Add(this.txtSeriNo);
            this.scrlAlanlar.Controls.Add(this.lbllkpUrun);
            this.scrlAlanlar.Controls.Add(this.lkpUrun);
            this.scrlAlanlar.Controls.Add(this.lbllkpCari);
            this.scrlAlanlar.Controls.Add(this.lkpCari);
            this.scrlAlanlar.Controls.Add(this.lbllkpPersonel);
            this.scrlAlanlar.Controls.Add(this.lkpPersonel);
            this.scrlAlanlar.Controls.Add(this.lbldateGelis);
            this.scrlAlanlar.Controls.Add(this.dateGelis);
            this.scrlAlanlar.Controls.Add(this.lbldateCikis);
            this.scrlAlanlar.Controls.Add(this.dateCikis);
            this.scrlAlanlar.Controls.Add(this.lblcmbDurum);
            this.scrlAlanlar.Controls.Add(this.cmbDurum);
            this.scrlAlanlar.Controls.Add(this.lblmemoAriza);
            this.scrlAlanlar.Controls.Add(this.memoAriza);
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
            this.pnlButonlar.Controls.Add(this.btnDetay);
            this.pnlButonlar.Controls.Add(this.btnQr);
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
            // FrmServisKayitlari
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.gridControl);
            this.Controls.Add(this.grpDetay);
            this.Controls.Add(this.lblBaslik);
            this.Name = "FrmServisKayitlari";
            this.Text = "Servis Kayıtları (Arızalı Ürün Kabul)";
            this.Load += new System.EventHandler(this.FrmServisKayitlari_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpDetay)).EndInit();
            this.scrlAlanlar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pnlButonlar)).EndInit();
            this.pnlButonlar.ResumeLayout(false);
            this.grpDetay.ResumeLayout(false);
            this.grpDetay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtSeriNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpUrun.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpCari.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpPersonel.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateGelis.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateCikis.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDurum.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoAriza.Properties)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraGrid.GridControl gridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView;
        private DevExpress.XtraEditors.GroupControl grpDetay;
        private DevExpress.XtraEditors.XtraScrollableControl scrlAlanlar;
        private DevExpress.XtraEditors.PanelControl pnlButonlar;
        private DevExpress.XtraEditors.LabelControl lbltxtSeriNo;
        private DevExpress.XtraEditors.TextEdit txtSeriNo;
        private DevExpress.XtraEditors.LabelControl lbllkpUrun;
        private DevExpress.XtraEditors.LookUpEdit lkpUrun;
        private DevExpress.XtraEditors.LabelControl lbllkpCari;
        private DevExpress.XtraEditors.LookUpEdit lkpCari;
        private DevExpress.XtraEditors.LabelControl lbllkpPersonel;
        private DevExpress.XtraEditors.LookUpEdit lkpPersonel;
        private DevExpress.XtraEditors.LabelControl lbldateGelis;
        private DevExpress.XtraEditors.DateEdit dateGelis;
        private DevExpress.XtraEditors.LabelControl lbldateCikis;
        private DevExpress.XtraEditors.DateEdit dateCikis;
        private DevExpress.XtraEditors.LabelControl lblcmbDurum;
        private DevExpress.XtraEditors.ComboBoxEdit cmbDurum;
        private DevExpress.XtraEditors.LabelControl lblmemoAriza;
        private DevExpress.XtraEditors.MemoEdit memoAriza;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnGuncelle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnTemizle;
        private DevExpress.XtraEditors.SimpleButton btnDetay;
        private DevExpress.XtraEditors.SimpleButton btnQr;
    }
}
