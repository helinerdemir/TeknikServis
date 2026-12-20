namespace TeknikServis.Formlar
{
    partial class FrmFaturalar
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
            this.lbltxtSeri = new DevExpress.XtraEditors.LabelControl();
            this.txtSeri = new DevExpress.XtraEditors.TextEdit();
            this.lbltxtSiraNo = new DevExpress.XtraEditors.LabelControl();
            this.txtSiraNo = new DevExpress.XtraEditors.TextEdit();
            this.lbldateTarih = new DevExpress.XtraEditors.LabelControl();
            this.dateTarih = new DevExpress.XtraEditors.DateEdit();
            this.lbltxtSaat = new DevExpress.XtraEditors.LabelControl();
            this.txtSaat = new DevExpress.XtraEditors.TextEdit();
            this.lbllkpCari = new DevExpress.XtraEditors.LabelControl();
            this.lkpCari = new DevExpress.XtraEditors.LookUpEdit();
            this.lbllkpPersonel = new DevExpress.XtraEditors.LabelControl();
            this.lkpPersonel = new DevExpress.XtraEditors.LookUpEdit();
            this.lbltxtVergiDairesi = new DevExpress.XtraEditors.LabelControl();
            this.txtVergiDairesi = new DevExpress.XtraEditors.TextEdit();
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
            ((System.ComponentModel.ISupportInitialize)(this.txtSeri.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSiraNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateTarih.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSaat.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpCari.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpPersonel.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtVergiDairesi.Properties)).BeginInit();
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
            this.lblBaslik.Text = "Faturalar";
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
            this.lbltxtSeri.Location = new System.Drawing.Point(15, 10);
            this.lbltxtSeri.Name = "lbltxtSeri";
            this.lbltxtSeri.Text = "Seri";
            this.txtSeri.Location = new System.Drawing.Point(15, 29);
            this.txtSeri.Name = "txtSeri";
            this.txtSeri.Size = new System.Drawing.Size(330, 26);
            this.txtSeri.TabIndex = 0;
            this.lbltxtSiraNo.Location = new System.Drawing.Point(15, 64);
            this.lbltxtSiraNo.Name = "lbltxtSiraNo";
            this.lbltxtSiraNo.Text = "Sıra No";
            this.txtSiraNo.Location = new System.Drawing.Point(15, 83);
            this.txtSiraNo.Name = "txtSiraNo";
            this.txtSiraNo.Size = new System.Drawing.Size(330, 26);
            this.txtSiraNo.TabIndex = 1;
            this.lbldateTarih.Location = new System.Drawing.Point(15, 118);
            this.lbldateTarih.Name = "lbldateTarih";
            this.lbldateTarih.Text = "Tarih";
            this.dateTarih.Location = new System.Drawing.Point(15, 137);
            this.dateTarih.Name = "dateTarih";
            this.dateTarih.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            this.dateTarih.Size = new System.Drawing.Size(330, 26);
            this.dateTarih.TabIndex = 2;
            this.lbltxtSaat.Location = new System.Drawing.Point(15, 172);
            this.lbltxtSaat.Name = "lbltxtSaat";
            this.lbltxtSaat.Text = "Saat";
            this.txtSaat.Location = new System.Drawing.Point(15, 191);
            this.txtSaat.Name = "txtSaat";
            this.txtSaat.Size = new System.Drawing.Size(330, 26);
            this.txtSaat.TabIndex = 3;
            this.lbllkpCari.Location = new System.Drawing.Point(15, 226);
            this.lbllkpCari.Name = "lbllkpCari";
            this.lbllkpCari.Text = "Müşteri";
            this.lkpCari.Location = new System.Drawing.Point(15, 245);
            this.lkpCari.Name = "lkpCari";
            this.lkpCari.Properties.NullText = "Seçiniz";
            this.lkpCari.Size = new System.Drawing.Size(330, 26);
            this.lkpCari.TabIndex = 4;
            this.lbllkpPersonel.Location = new System.Drawing.Point(15, 280);
            this.lbllkpPersonel.Name = "lbllkpPersonel";
            this.lbllkpPersonel.Text = "Personel";
            this.lkpPersonel.Location = new System.Drawing.Point(15, 299);
            this.lkpPersonel.Name = "lkpPersonel";
            this.lkpPersonel.Properties.NullText = "Seçiniz";
            this.lkpPersonel.Size = new System.Drawing.Size(330, 26);
            this.lkpPersonel.TabIndex = 5;
            this.lbltxtVergiDairesi.Location = new System.Drawing.Point(15, 334);
            this.lbltxtVergiDairesi.Name = "lbltxtVergiDairesi";
            this.lbltxtVergiDairesi.Text = "Vergi Dairesi";
            this.txtVergiDairesi.Location = new System.Drawing.Point(15, 353);
            this.txtVergiDairesi.Name = "txtVergiDairesi";
            this.txtVergiDairesi.Size = new System.Drawing.Size(330, 26);
            this.txtVergiDairesi.TabIndex = 6;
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
            this.scrlAlanlar.Controls.Add(this.lbltxtSeri);
            this.scrlAlanlar.Controls.Add(this.txtSeri);
            this.scrlAlanlar.Controls.Add(this.lbltxtSiraNo);
            this.scrlAlanlar.Controls.Add(this.txtSiraNo);
            this.scrlAlanlar.Controls.Add(this.lbldateTarih);
            this.scrlAlanlar.Controls.Add(this.dateTarih);
            this.scrlAlanlar.Controls.Add(this.lbltxtSaat);
            this.scrlAlanlar.Controls.Add(this.txtSaat);
            this.scrlAlanlar.Controls.Add(this.lbllkpCari);
            this.scrlAlanlar.Controls.Add(this.lkpCari);
            this.scrlAlanlar.Controls.Add(this.lbllkpPersonel);
            this.scrlAlanlar.Controls.Add(this.lkpPersonel);
            this.scrlAlanlar.Controls.Add(this.lbltxtVergiDairesi);
            this.scrlAlanlar.Controls.Add(this.txtVergiDairesi);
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
            // FrmFaturalar
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.gridControl);
            this.Controls.Add(this.grpDetay);
            this.Controls.Add(this.lblBaslik);
            this.Name = "FrmFaturalar";
            this.Text = "Faturalar";
            this.Load += new System.EventHandler(this.FrmFaturalar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpDetay)).EndInit();
            this.scrlAlanlar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pnlButonlar)).EndInit();
            this.pnlButonlar.ResumeLayout(false);
            this.grpDetay.ResumeLayout(false);
            this.grpDetay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtSeri.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSiraNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateTarih.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSaat.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpCari.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpPersonel.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtVergiDairesi.Properties)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraGrid.GridControl gridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView;
        private DevExpress.XtraEditors.GroupControl grpDetay;
        private DevExpress.XtraEditors.XtraScrollableControl scrlAlanlar;
        private DevExpress.XtraEditors.PanelControl pnlButonlar;
        private DevExpress.XtraEditors.LabelControl lbltxtSeri;
        private DevExpress.XtraEditors.TextEdit txtSeri;
        private DevExpress.XtraEditors.LabelControl lbltxtSiraNo;
        private DevExpress.XtraEditors.TextEdit txtSiraNo;
        private DevExpress.XtraEditors.LabelControl lbldateTarih;
        private DevExpress.XtraEditors.DateEdit dateTarih;
        private DevExpress.XtraEditors.LabelControl lbltxtSaat;
        private DevExpress.XtraEditors.TextEdit txtSaat;
        private DevExpress.XtraEditors.LabelControl lbllkpCari;
        private DevExpress.XtraEditors.LookUpEdit lkpCari;
        private DevExpress.XtraEditors.LabelControl lbllkpPersonel;
        private DevExpress.XtraEditors.LookUpEdit lkpPersonel;
        private DevExpress.XtraEditors.LabelControl lbltxtVergiDairesi;
        private DevExpress.XtraEditors.TextEdit txtVergiDairesi;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnGuncelle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnTemizle;
    }
}
