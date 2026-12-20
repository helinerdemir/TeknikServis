namespace TeknikServis.Formlar
{
    partial class FrmServisDetay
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
            this.lblBilgi = new DevExpress.XtraEditors.LabelControl();
            this.grpAriza = new DevExpress.XtraEditors.GroupControl();
            this.gridAriza = new DevExpress.XtraGrid.GridControl();
            this.viewAriza = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.pnlArizaGiris = new DevExpress.XtraEditors.PanelControl();
            this.grpTakip = new DevExpress.XtraEditors.GroupControl();
            this.gridTakip = new DevExpress.XtraGrid.GridControl();
            this.viewTakip = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.pnlTakipGiris = new DevExpress.XtraEditors.PanelControl();
            this.txtTakipNot = new DevExpress.XtraEditors.TextEdit();
            this.btnTakipEkle = new DevExpress.XtraEditors.SimpleButton();
            this.pnlAlt = new DevExpress.XtraEditors.PanelControl();
            this.btnAiAnaliz = new DevExpress.XtraEditors.SimpleButton();
            this.btnKapat = new DevExpress.XtraEditors.SimpleButton();
            this.lblSorun = new DevExpress.XtraEditors.LabelControl();
            this.txtSorun = new DevExpress.XtraEditors.TextEdit();
            this.lblOnFiyat = new DevExpress.XtraEditors.LabelControl();
            this.calcOnFiyat = new DevExpress.XtraEditors.CalcEdit();
            this.lblNetFiyat = new DevExpress.XtraEditors.LabelControl();
            this.calcNetFiyat = new DevExpress.XtraEditors.CalcEdit();
            this.lblAciklama = new DevExpress.XtraEditors.LabelControl();
            this.txtAciklama = new DevExpress.XtraEditors.TextEdit();
            this.lblIslemler = new DevExpress.XtraEditors.LabelControl();
            this.memoIslemler = new DevExpress.XtraEditors.MemoEdit();
            this.btnArizaEkle = new DevExpress.XtraEditors.SimpleButton();
            this.btnArizaSil = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.grpAriza)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridAriza)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewAriza)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlArizaGiris)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpTakip)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridTakip)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewTakip)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlTakipGiris)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlAlt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSorun.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcOnFiyat.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcNetFiyat.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAciklama.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoIslemler.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTakipNot.Properties)).BeginInit();
            this.grpAriza.SuspendLayout();
            this.pnlArizaGiris.SuspendLayout();
            this.grpTakip.SuspendLayout();
            this.pnlTakipGiris.SuspendLayout();
            this.pnlAlt.SuspendLayout();
            this.SuspendLayout();
            // lblBilgi
            this.lblBilgi.Appearance.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblBilgi.Appearance.Options.UseFont = true;
            this.lblBilgi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblBilgi.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.lblBilgi.Size = new System.Drawing.Size(1150, 92);
            this.lblBilgi.TabIndex = 0;
            // gridAriza
            this.gridAriza.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridAriza.MainView = this.viewAriza;
            this.gridAriza.Name = "gridAriza";
            this.gridAriza.TabIndex = 0;
            this.gridAriza.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { this.viewAriza });
            this.viewAriza.GridControl = this.gridAriza;
            this.viewAriza.Name = "viewAriza";
            // gridTakip
            this.gridTakip.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridTakip.MainView = this.viewTakip;
            this.gridTakip.Name = "gridTakip";
            this.gridTakip.TabIndex = 0;
            this.gridTakip.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { this.viewTakip });
            this.viewTakip.GridControl = this.gridTakip;
            this.viewTakip.Name = "viewTakip";
            // lblSorun
            this.lblSorun.Location = new System.Drawing.Point(10, 8);
            this.lblSorun.Name = "lblSorun";
            this.lblSorun.Text = "Tespit Edilen Sorun";
            // txtSorun
            this.txtSorun.Location = new System.Drawing.Point(10, 26);
            this.txtSorun.Name = "txtSorun";
            this.txtSorun.Size = new System.Drawing.Size(300, 26);
            this.txtSorun.TabIndex = 0;
            // lblOnFiyat
            this.lblOnFiyat.Location = new System.Drawing.Point(320, 8);
            this.lblOnFiyat.Name = "lblOnFiyat";
            this.lblOnFiyat.Text = "Ön Fiyat (₺)";
            // calcOnFiyat
            this.calcOnFiyat.Location = new System.Drawing.Point(320, 26);
            this.calcOnFiyat.Name = "calcOnFiyat";
            this.calcOnFiyat.Size = new System.Drawing.Size(130, 26);
            this.calcOnFiyat.TabIndex = 1;
            this.calcOnFiyat.Properties.DisplayFormat.FormatString = "n2";
            this.calcOnFiyat.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            // lblNetFiyat
            this.lblNetFiyat.Location = new System.Drawing.Point(460, 8);
            this.lblNetFiyat.Name = "lblNetFiyat";
            this.lblNetFiyat.Text = "Net Fiyat (₺)";
            // calcNetFiyat
            this.calcNetFiyat.Location = new System.Drawing.Point(460, 26);
            this.calcNetFiyat.Name = "calcNetFiyat";
            this.calcNetFiyat.Size = new System.Drawing.Size(130, 26);
            this.calcNetFiyat.TabIndex = 2;
            this.calcNetFiyat.Properties.DisplayFormat.FormatString = "n2";
            this.calcNetFiyat.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            // lblAciklama
            this.lblAciklama.Location = new System.Drawing.Point(10, 58);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Text = "Teknik Açıklama";
            // txtAciklama
            this.txtAciklama.Location = new System.Drawing.Point(10, 76);
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Size = new System.Drawing.Size(580, 26);
            this.txtAciklama.TabIndex = 3;
            // lblIslemler
            this.lblIslemler.Location = new System.Drawing.Point(10, 108);
            this.lblIslemler.Name = "lblIslemler";
            this.lblIslemler.Text = "Yapılan İşlemler";
            // memoIslemler
            this.memoIslemler.Location = new System.Drawing.Point(10, 126);
            this.memoIslemler.Name = "memoIslemler";
            this.memoIslemler.Size = new System.Drawing.Size(580, 50);
            this.memoIslemler.TabIndex = 4;
            // btnArizaEkle
            this.btnArizaEkle.Location = new System.Drawing.Point(600, 26);
            this.btnArizaEkle.Name = "btnArizaEkle";
            this.btnArizaEkle.Size = new System.Drawing.Size(130, 34);
            this.btnArizaEkle.TabIndex = 5;
            this.btnArizaEkle.Text = "Detay Ekle";
            this.btnArizaEkle.Click += new System.EventHandler(this.BtnArizaEkle_Click);
            // btnArizaSil
            this.btnArizaSil.Location = new System.Drawing.Point(600, 68);
            this.btnArizaSil.Name = "btnArizaSil";
            this.btnArizaSil.Size = new System.Drawing.Size(130, 34);
            this.btnArizaSil.TabIndex = 6;
            this.btnArizaSil.Text = "Seçiliyi Sil";
            this.btnArizaSil.Click += new System.EventHandler(this.BtnArizaSil_Click);
            // pnlArizaGiris
            this.pnlArizaGiris.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlArizaGiris.Controls.Add(this.lblSorun);
            this.pnlArizaGiris.Controls.Add(this.txtSorun);
            this.pnlArizaGiris.Controls.Add(this.lblOnFiyat);
            this.pnlArizaGiris.Controls.Add(this.calcOnFiyat);
            this.pnlArizaGiris.Controls.Add(this.lblNetFiyat);
            this.pnlArizaGiris.Controls.Add(this.calcNetFiyat);
            this.pnlArizaGiris.Controls.Add(this.lblAciklama);
            this.pnlArizaGiris.Controls.Add(this.txtAciklama);
            this.pnlArizaGiris.Controls.Add(this.lblIslemler);
            this.pnlArizaGiris.Controls.Add(this.memoIslemler);
            this.pnlArizaGiris.Controls.Add(this.btnArizaEkle);
            this.pnlArizaGiris.Controls.Add(this.btnArizaSil);
            this.pnlArizaGiris.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlArizaGiris.Name = "pnlArizaGiris";
            this.pnlArizaGiris.Size = new System.Drawing.Size(740, 186);
            this.pnlArizaGiris.TabIndex = 1;
            // grpAriza
            this.grpAriza.Controls.Add(this.gridAriza);
            this.grpAriza.Controls.Add(this.pnlArizaGiris);
            this.grpAriza.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpAriza.Name = "grpAriza";
            this.grpAriza.TabIndex = 1;
            this.grpAriza.Text = "Arıza Detayları ve Yapılan İşlemler";
            // txtTakipNot
            this.txtTakipNot.Location = new System.Drawing.Point(10, 10);
            this.txtTakipNot.Name = "txtTakipNot";
            this.txtTakipNot.Properties.NullValuePrompt = "Müşterinin göreceği durum notu";
            this.txtTakipNot.Size = new System.Drawing.Size(250, 26);
            this.txtTakipNot.TabIndex = 0;
            // btnTakipEkle
            this.btnTakipEkle.Location = new System.Drawing.Point(266, 8);
            this.btnTakipEkle.Name = "btnTakipEkle";
            this.btnTakipEkle.Size = new System.Drawing.Size(100, 30);
            this.btnTakipEkle.TabIndex = 1;
            this.btnTakipEkle.Text = "Not Ekle";
            this.btnTakipEkle.Click += new System.EventHandler(this.BtnTakipEkle_Click);
            // pnlTakipGiris
            this.pnlTakipGiris.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlTakipGiris.Controls.Add(this.txtTakipNot);
            this.pnlTakipGiris.Controls.Add(this.btnTakipEkle);
            this.pnlTakipGiris.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTakipGiris.Name = "pnlTakipGiris";
            this.pnlTakipGiris.Size = new System.Drawing.Size(380, 48);
            this.pnlTakipGiris.TabIndex = 1;
            // grpTakip
            this.grpTakip.Controls.Add(this.gridTakip);
            this.grpTakip.Controls.Add(this.pnlTakipGiris);
            this.grpTakip.Dock = System.Windows.Forms.DockStyle.Right;
            this.grpTakip.Name = "grpTakip";
            this.grpTakip.Size = new System.Drawing.Size(390, 500);
            this.grpTakip.TabIndex = 2;
            this.grpTakip.Text = "Takip Geçmişi (müşteri web sitesinde görür)";
            // btnAiAnaliz
            this.btnAiAnaliz.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnAiAnaliz.Appearance.Options.UseFont = true;
            this.btnAiAnaliz.Location = new System.Drawing.Point(12, 8);
            this.btnAiAnaliz.Name = "btnAiAnaliz";
            this.btnAiAnaliz.Size = new System.Drawing.Size(260, 36);
            this.btnAiAnaliz.TabIndex = 0;
            this.btnAiAnaliz.Text = "Yapay Zekâ ile Arıza Analizi";
            this.btnAiAnaliz.Click += new System.EventHandler(this.BtnAiAnaliz_Click);
            // btnKapat
            this.btnKapat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnKapat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnKapat.Location = new System.Drawing.Point(1028, 8);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(110, 36);
            this.btnKapat.TabIndex = 1;
            this.btnKapat.Text = "Kapat";
            // pnlAlt
            this.pnlAlt.Controls.Add(this.btnAiAnaliz);
            this.pnlAlt.Controls.Add(this.btnKapat);
            this.pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAlt.Name = "pnlAlt";
            this.pnlAlt.Size = new System.Drawing.Size(1150, 52);
            this.pnlAlt.TabIndex = 3;
            // FrmServisDetay
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnKapat;
            this.ClientSize = new System.Drawing.Size(1150, 680);
            this.Controls.Add(this.grpAriza);
            this.Controls.Add(this.grpTakip);
            this.Controls.Add(this.pnlAlt);
            this.Controls.Add(this.lblBilgi);
            this.Name = "FrmServisDetay";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Servis Detayı";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmServisDetay_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grpAriza)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridAriza)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewAriza)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlArizaGiris)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpTakip)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridTakip)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewTakip)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlTakipGiris)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlAlt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSorun.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcOnFiyat.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcNetFiyat.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAciklama.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoIslemler.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTakipNot.Properties)).EndInit();
            this.grpAriza.ResumeLayout(false);
            this.pnlArizaGiris.ResumeLayout(false);
            this.grpTakip.ResumeLayout(false);
            this.pnlTakipGiris.ResumeLayout(false);
            this.pnlAlt.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBilgi;
        private DevExpress.XtraEditors.GroupControl grpAriza;
        private DevExpress.XtraGrid.GridControl gridAriza;
        private DevExpress.XtraGrid.Views.Grid.GridView viewAriza;
        private DevExpress.XtraEditors.PanelControl pnlArizaGiris;
        private DevExpress.XtraEditors.GroupControl grpTakip;
        private DevExpress.XtraGrid.GridControl gridTakip;
        private DevExpress.XtraGrid.Views.Grid.GridView viewTakip;
        private DevExpress.XtraEditors.PanelControl pnlTakipGiris;
        private DevExpress.XtraEditors.TextEdit txtTakipNot;
        private DevExpress.XtraEditors.SimpleButton btnTakipEkle;
        private DevExpress.XtraEditors.PanelControl pnlAlt;
        private DevExpress.XtraEditors.SimpleButton btnAiAnaliz;
        private DevExpress.XtraEditors.SimpleButton btnKapat;
        private DevExpress.XtraEditors.LabelControl lblSorun;
        private DevExpress.XtraEditors.TextEdit txtSorun;
        private DevExpress.XtraEditors.LabelControl lblOnFiyat;
        private DevExpress.XtraEditors.CalcEdit calcOnFiyat;
        private DevExpress.XtraEditors.LabelControl lblNetFiyat;
        private DevExpress.XtraEditors.CalcEdit calcNetFiyat;
        private DevExpress.XtraEditors.LabelControl lblAciklama;
        private DevExpress.XtraEditors.TextEdit txtAciklama;
        private DevExpress.XtraEditors.LabelControl lblIslemler;
        private DevExpress.XtraEditors.MemoEdit memoIslemler;
        private DevExpress.XtraEditors.SimpleButton btnArizaEkle;
        private DevExpress.XtraEditors.SimpleButton btnArizaSil;
    }
}
