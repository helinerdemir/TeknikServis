namespace TeknikServis.Formlar
{
    partial class FrmPersoneller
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
            this.lbltxtSoyad = new DevExpress.XtraEditors.LabelControl();
            this.txtSoyad = new DevExpress.XtraEditors.TextEdit();
            this.lbllkpDepartman = new DevExpress.XtraEditors.LabelControl();
            this.lkpDepartman = new DevExpress.XtraEditors.LookUpEdit();
            this.lbltxtMail = new DevExpress.XtraEditors.LabelControl();
            this.txtMail = new DevExpress.XtraEditors.TextEdit();
            this.lbltxtTelefon = new DevExpress.XtraEditors.LabelControl();
            this.txtTelefon = new DevExpress.XtraEditors.TextEdit();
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
            ((System.ComponentModel.ISupportInitialize)(this.txtSoyad.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpDepartman.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMail.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTelefon.Properties)).BeginInit();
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
            this.lblBaslik.Text = "Personeller";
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
            this.lbltxtAd.Text = "Ad";
            this.txtAd.Location = new System.Drawing.Point(15, 29);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(330, 26);
            this.txtAd.TabIndex = 0;
            this.lbltxtSoyad.Location = new System.Drawing.Point(15, 64);
            this.lbltxtSoyad.Name = "lbltxtSoyad";
            this.lbltxtSoyad.Text = "Soyad";
            this.txtSoyad.Location = new System.Drawing.Point(15, 83);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(330, 26);
            this.txtSoyad.TabIndex = 1;
            this.lbllkpDepartman.Location = new System.Drawing.Point(15, 118);
            this.lbllkpDepartman.Name = "lbllkpDepartman";
            this.lbllkpDepartman.Text = "Departman";
            this.lkpDepartman.Location = new System.Drawing.Point(15, 137);
            this.lkpDepartman.Name = "lkpDepartman";
            this.lkpDepartman.Properties.NullText = "Seçiniz";
            this.lkpDepartman.Size = new System.Drawing.Size(330, 26);
            this.lkpDepartman.TabIndex = 2;
            this.lbltxtMail.Location = new System.Drawing.Point(15, 172);
            this.lbltxtMail.Name = "lbltxtMail";
            this.lbltxtMail.Text = "E-posta";
            this.txtMail.Location = new System.Drawing.Point(15, 191);
            this.txtMail.Name = "txtMail";
            this.txtMail.Size = new System.Drawing.Size(330, 26);
            this.txtMail.TabIndex = 3;
            this.lbltxtTelefon.Location = new System.Drawing.Point(15, 226);
            this.lbltxtTelefon.Name = "lbltxtTelefon";
            this.lbltxtTelefon.Text = "Telefon";
            this.txtTelefon.Location = new System.Drawing.Point(15, 245);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(330, 26);
            this.txtTelefon.TabIndex = 4;
            //
            // btnKaydet
            //
            this.btnKaydet.Location = new System.Drawing.Point(13, 8);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(160, 36);
            this.btnKaydet.TabIndex = 5;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.Click += new System.EventHandler(this.BtnKaydet_Click);
            //
            // btnGuncelle
            //
            this.btnGuncelle.Location = new System.Drawing.Point(183, 8);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(160, 36);
            this.btnGuncelle.TabIndex = 6;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.Click += new System.EventHandler(this.BtnGuncelle_Click);
            //
            // btnSil
            //
            this.btnSil.Location = new System.Drawing.Point(13, 52);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(160, 36);
            this.btnSil.TabIndex = 7;
            this.btnSil.Text = "Sil";
            this.btnSil.Click += new System.EventHandler(this.BtnSil_Click);
            //
            // btnTemizle
            //
            this.btnTemizle.Location = new System.Drawing.Point(183, 52);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(160, 36);
            this.btnTemizle.TabIndex = 8;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.Click += new System.EventHandler(this.BtnTemizle_Click);
            //
            // scrlAlanlar
            //
            this.scrlAlanlar.Controls.Add(this.lbltxtAd);
            this.scrlAlanlar.Controls.Add(this.txtAd);
            this.scrlAlanlar.Controls.Add(this.lbltxtSoyad);
            this.scrlAlanlar.Controls.Add(this.txtSoyad);
            this.scrlAlanlar.Controls.Add(this.lbllkpDepartman);
            this.scrlAlanlar.Controls.Add(this.lkpDepartman);
            this.scrlAlanlar.Controls.Add(this.lbltxtMail);
            this.scrlAlanlar.Controls.Add(this.txtMail);
            this.scrlAlanlar.Controls.Add(this.lbltxtTelefon);
            this.scrlAlanlar.Controls.Add(this.txtTelefon);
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
            // FrmPersoneller
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.gridControl);
            this.Controls.Add(this.grpDetay);
            this.Controls.Add(this.lblBaslik);
            this.Name = "FrmPersoneller";
            this.Text = "Personeller";
            this.Load += new System.EventHandler(this.FrmPersoneller_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpDetay)).EndInit();
            this.scrlAlanlar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pnlButonlar)).EndInit();
            this.pnlButonlar.ResumeLayout(false);
            this.grpDetay.ResumeLayout(false);
            this.grpDetay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtAd.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoyad.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpDepartman.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMail.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTelefon.Properties)).EndInit();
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
        private DevExpress.XtraEditors.LabelControl lbltxtSoyad;
        private DevExpress.XtraEditors.TextEdit txtSoyad;
        private DevExpress.XtraEditors.LabelControl lbllkpDepartman;
        private DevExpress.XtraEditors.LookUpEdit lkpDepartman;
        private DevExpress.XtraEditors.LabelControl lbltxtMail;
        private DevExpress.XtraEditors.TextEdit txtMail;
        private DevExpress.XtraEditors.LabelControl lbltxtTelefon;
        private DevExpress.XtraEditors.TextEdit txtTelefon;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnGuncelle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnTemizle;
    }
}
