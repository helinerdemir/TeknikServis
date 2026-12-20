namespace TeknikServis.Formlar
{
    partial class FrmCariler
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
            this.lbltxtTelefon = new DevExpress.XtraEditors.LabelControl();
            this.txtTelefon = new DevExpress.XtraEditors.TextEdit();
            this.lbltxtMail = new DevExpress.XtraEditors.LabelControl();
            this.txtMail = new DevExpress.XtraEditors.TextEdit();
            this.lbllkpIl = new DevExpress.XtraEditors.LabelControl();
            this.lkpIl = new DevExpress.XtraEditors.LookUpEdit();
            this.lbltxtIlce = new DevExpress.XtraEditors.LabelControl();
            this.txtIlce = new DevExpress.XtraEditors.TextEdit();
            this.lblcmbStatu = new DevExpress.XtraEditors.LabelControl();
            this.cmbStatu = new DevExpress.XtraEditors.ComboBoxEdit();
            this.lbltxtBanka = new DevExpress.XtraEditors.LabelControl();
            this.txtBanka = new DevExpress.XtraEditors.TextEdit();
            this.lbltxtVergiDairesi = new DevExpress.XtraEditors.LabelControl();
            this.txtVergiDairesi = new DevExpress.XtraEditors.TextEdit();
            this.lbltxtVergiNo = new DevExpress.XtraEditors.LabelControl();
            this.txtVergiNo = new DevExpress.XtraEditors.TextEdit();
            this.lblmemoAdres = new DevExpress.XtraEditors.LabelControl();
            this.memoAdres = new DevExpress.XtraEditors.MemoEdit();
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
            ((System.ComponentModel.ISupportInitialize)(this.txtTelefon.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMail.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpIl.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtIlce.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbStatu.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBanka.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtVergiDairesi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtVergiNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoAdres.Properties)).BeginInit();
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
            this.lblBaslik.Text = "Cariler (Müşteriler)";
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
            this.txtAd.Size = new System.Drawing.Size(160, 26);
            this.txtAd.TabIndex = 0;
            this.lbltxtSoyad.Location = new System.Drawing.Point(185, 10);
            this.lbltxtSoyad.Name = "lbltxtSoyad";
            this.lbltxtSoyad.Text = "Soyad";
            this.txtSoyad.Location = new System.Drawing.Point(185, 29);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(160, 26);
            this.txtSoyad.TabIndex = 1;
            this.lbltxtTelefon.Location = new System.Drawing.Point(15, 64);
            this.lbltxtTelefon.Name = "lbltxtTelefon";
            this.lbltxtTelefon.Text = "Telefon";
            this.txtTelefon.Location = new System.Drawing.Point(15, 83);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(160, 26);
            this.txtTelefon.TabIndex = 2;
            this.lbltxtMail.Location = new System.Drawing.Point(185, 64);
            this.lbltxtMail.Name = "lbltxtMail";
            this.lbltxtMail.Text = "E-posta";
            this.txtMail.Location = new System.Drawing.Point(185, 83);
            this.txtMail.Name = "txtMail";
            this.txtMail.Size = new System.Drawing.Size(160, 26);
            this.txtMail.TabIndex = 3;
            this.lbllkpIl.Location = new System.Drawing.Point(15, 118);
            this.lbllkpIl.Name = "lbllkpIl";
            this.lbllkpIl.Text = "İl";
            this.lkpIl.Location = new System.Drawing.Point(15, 137);
            this.lkpIl.Name = "lkpIl";
            this.lkpIl.Properties.NullText = "Seçiniz";
            this.lkpIl.Size = new System.Drawing.Size(160, 26);
            this.lkpIl.TabIndex = 4;
            this.lbltxtIlce.Location = new System.Drawing.Point(185, 118);
            this.lbltxtIlce.Name = "lbltxtIlce";
            this.lbltxtIlce.Text = "İlçe";
            this.txtIlce.Location = new System.Drawing.Point(185, 137);
            this.txtIlce.Name = "txtIlce";
            this.txtIlce.Size = new System.Drawing.Size(160, 26);
            this.txtIlce.TabIndex = 5;
            this.lblcmbStatu.Location = new System.Drawing.Point(15, 172);
            this.lblcmbStatu.Name = "lblcmbStatu";
            this.lblcmbStatu.Text = "Statü";
            this.cmbStatu.Location = new System.Drawing.Point(15, 191);
            this.cmbStatu.Name = "cmbStatu";
            this.cmbStatu.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cmbStatu.Size = new System.Drawing.Size(160, 26);
            this.cmbStatu.TabIndex = 6;
            this.lbltxtBanka.Location = new System.Drawing.Point(185, 172);
            this.lbltxtBanka.Name = "lbltxtBanka";
            this.lbltxtBanka.Text = "Banka";
            this.txtBanka.Location = new System.Drawing.Point(185, 191);
            this.txtBanka.Name = "txtBanka";
            this.txtBanka.Size = new System.Drawing.Size(160, 26);
            this.txtBanka.TabIndex = 7;
            this.lbltxtVergiDairesi.Location = new System.Drawing.Point(15, 226);
            this.lbltxtVergiDairesi.Name = "lbltxtVergiDairesi";
            this.lbltxtVergiDairesi.Text = "Vergi Dairesi";
            this.txtVergiDairesi.Location = new System.Drawing.Point(15, 245);
            this.txtVergiDairesi.Name = "txtVergiDairesi";
            this.txtVergiDairesi.Size = new System.Drawing.Size(160, 26);
            this.txtVergiDairesi.TabIndex = 8;
            this.lbltxtVergiNo.Location = new System.Drawing.Point(185, 226);
            this.lbltxtVergiNo.Name = "lbltxtVergiNo";
            this.lbltxtVergiNo.Text = "Vergi No";
            this.txtVergiNo.Location = new System.Drawing.Point(185, 245);
            this.txtVergiNo.Name = "txtVergiNo";
            this.txtVergiNo.Size = new System.Drawing.Size(160, 26);
            this.txtVergiNo.TabIndex = 9;
            this.lblmemoAdres.Location = new System.Drawing.Point(15, 280);
            this.lblmemoAdres.Name = "lblmemoAdres";
            this.lblmemoAdres.Text = "Adres";
            this.memoAdres.Location = new System.Drawing.Point(15, 299);
            this.memoAdres.Name = "memoAdres";
            this.memoAdres.Size = new System.Drawing.Size(330, 80);
            this.memoAdres.TabIndex = 10;
            //
            // btnKaydet
            //
            this.btnKaydet.Location = new System.Drawing.Point(13, 8);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(160, 36);
            this.btnKaydet.TabIndex = 11;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.Click += new System.EventHandler(this.BtnKaydet_Click);
            //
            // btnGuncelle
            //
            this.btnGuncelle.Location = new System.Drawing.Point(183, 8);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(160, 36);
            this.btnGuncelle.TabIndex = 12;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.Click += new System.EventHandler(this.BtnGuncelle_Click);
            //
            // btnSil
            //
            this.btnSil.Location = new System.Drawing.Point(13, 52);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(160, 36);
            this.btnSil.TabIndex = 13;
            this.btnSil.Text = "Sil";
            this.btnSil.Click += new System.EventHandler(this.BtnSil_Click);
            //
            // btnTemizle
            //
            this.btnTemizle.Location = new System.Drawing.Point(183, 52);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(160, 36);
            this.btnTemizle.TabIndex = 14;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.Click += new System.EventHandler(this.BtnTemizle_Click);
            //
            // scrlAlanlar
            //
            this.scrlAlanlar.Controls.Add(this.lbltxtAd);
            this.scrlAlanlar.Controls.Add(this.txtAd);
            this.scrlAlanlar.Controls.Add(this.lbltxtSoyad);
            this.scrlAlanlar.Controls.Add(this.txtSoyad);
            this.scrlAlanlar.Controls.Add(this.lbltxtTelefon);
            this.scrlAlanlar.Controls.Add(this.txtTelefon);
            this.scrlAlanlar.Controls.Add(this.lbltxtMail);
            this.scrlAlanlar.Controls.Add(this.txtMail);
            this.scrlAlanlar.Controls.Add(this.lbllkpIl);
            this.scrlAlanlar.Controls.Add(this.lkpIl);
            this.scrlAlanlar.Controls.Add(this.lbltxtIlce);
            this.scrlAlanlar.Controls.Add(this.txtIlce);
            this.scrlAlanlar.Controls.Add(this.lblcmbStatu);
            this.scrlAlanlar.Controls.Add(this.cmbStatu);
            this.scrlAlanlar.Controls.Add(this.lbltxtBanka);
            this.scrlAlanlar.Controls.Add(this.txtBanka);
            this.scrlAlanlar.Controls.Add(this.lbltxtVergiDairesi);
            this.scrlAlanlar.Controls.Add(this.txtVergiDairesi);
            this.scrlAlanlar.Controls.Add(this.lbltxtVergiNo);
            this.scrlAlanlar.Controls.Add(this.txtVergiNo);
            this.scrlAlanlar.Controls.Add(this.lblmemoAdres);
            this.scrlAlanlar.Controls.Add(this.memoAdres);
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
            // FrmCariler
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.gridControl);
            this.Controls.Add(this.grpDetay);
            this.Controls.Add(this.lblBaslik);
            this.Name = "FrmCariler";
            this.Text = "Cariler (Müşteriler)";
            this.Load += new System.EventHandler(this.FrmCariler_Load);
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
            ((System.ComponentModel.ISupportInitialize)(this.txtTelefon.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMail.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpIl.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtIlce.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbStatu.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBanka.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtVergiDairesi.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtVergiNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoAdres.Properties)).EndInit();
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
        private DevExpress.XtraEditors.LabelControl lbltxtTelefon;
        private DevExpress.XtraEditors.TextEdit txtTelefon;
        private DevExpress.XtraEditors.LabelControl lbltxtMail;
        private DevExpress.XtraEditors.TextEdit txtMail;
        private DevExpress.XtraEditors.LabelControl lbllkpIl;
        private DevExpress.XtraEditors.LookUpEdit lkpIl;
        private DevExpress.XtraEditors.LabelControl lbltxtIlce;
        private DevExpress.XtraEditors.TextEdit txtIlce;
        private DevExpress.XtraEditors.LabelControl lblcmbStatu;
        private DevExpress.XtraEditors.ComboBoxEdit cmbStatu;
        private DevExpress.XtraEditors.LabelControl lbltxtBanka;
        private DevExpress.XtraEditors.TextEdit txtBanka;
        private DevExpress.XtraEditors.LabelControl lbltxtVergiDairesi;
        private DevExpress.XtraEditors.TextEdit txtVergiDairesi;
        private DevExpress.XtraEditors.LabelControl lbltxtVergiNo;
        private DevExpress.XtraEditors.TextEdit txtVergiNo;
        private DevExpress.XtraEditors.LabelControl lblmemoAdres;
        private DevExpress.XtraEditors.MemoEdit memoAdres;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnGuncelle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnTemizle;
    }
}
