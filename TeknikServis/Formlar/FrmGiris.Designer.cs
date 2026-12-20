namespace TeknikServis.Formlar
{
    partial class FrmGiris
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
            this.pnlSol = new System.Windows.Forms.Panel();
            this.pnlSerit = new System.Windows.Forms.Panel();
            this.lblAltBaslik = new DevExpress.XtraEditors.LabelControl();
            this.lblBaslik = new DevExpress.XtraEditors.LabelControl();
            this.lblHosgeldin = new DevExpress.XtraEditors.LabelControl();
            this.lblAciklama = new DevExpress.XtraEditors.LabelControl();
            this.lblKullanici = new DevExpress.XtraEditors.LabelControl();
            this.txtKullanici = new DevExpress.XtraEditors.TextEdit();
            this.lblSifre = new DevExpress.XtraEditors.LabelControl();
            this.txtSifre = new DevExpress.XtraEditors.TextEdit();
            this.btnGiris = new DevExpress.XtraEditors.SimpleButton();
            this.btnCikis = new DevExpress.XtraEditors.SimpleButton();
            this.lblHata = new DevExpress.XtraEditors.LabelControl();
            this.pnlSol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtKullanici.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSifre.Properties)).BeginInit();
            this.SuspendLayout();
            //
            // pnlSol
            //
            this.pnlSol.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(244)))), ((int)(((byte)(241)))));
            this.pnlSol.Controls.Add(this.pnlSerit);
            this.pnlSol.Controls.Add(this.lblAltBaslik);
            this.pnlSol.Controls.Add(this.lblBaslik);
            this.pnlSol.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSol.Location = new System.Drawing.Point(0, 0);
            this.pnlSol.Name = "pnlSol";
            this.pnlSol.Size = new System.Drawing.Size(300, 400);
            this.pnlSol.TabIndex = 0;
            //
            // pnlSerit (turkuaz vurgu şeridi)
            //
            this.pnlSerit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.pnlSerit.Location = new System.Drawing.Point(32, 100);
            this.pnlSerit.Name = "pnlSerit";
            this.pnlSerit.Size = new System.Drawing.Size(56, 5);
            this.pnlSerit.TabIndex = 2;
            //
            // lblBaslik
            //
            this.lblBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 20F);
            this.lblBaslik.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(56)))));
            this.lblBaslik.Appearance.Options.UseFont = true;
            this.lblBaslik.Appearance.Options.UseForeColor = true;
            this.lblBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.lblBaslik.Location = new System.Drawing.Point(30, 120);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(240, 74);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Teknik Servis\r\nTakip Sistemi";
            //
            // lblAltBaslik
            //
            this.lblAltBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAltBaslik.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(105)))), ((int)(((byte)(110)))));
            this.lblAltBaslik.Appearance.Options.UseFont = true;
            this.lblAltBaslik.Appearance.Options.UseForeColor = true;
            this.lblAltBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.lblAltBaslik.Location = new System.Drawing.Point(30, 210);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(240, 60);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "Arıza kabul, servis takibi, satış, fatura ve yapay zekâ destekli arıza analizi";
            //
            // lblHosgeldin
            //
            this.lblHosgeldin.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 16F);
            this.lblHosgeldin.Appearance.Options.UseFont = true;
            this.lblHosgeldin.Location = new System.Drawing.Point(340, 50);
            this.lblHosgeldin.Name = "lblHosgeldin";
            this.lblHosgeldin.Size = new System.Drawing.Size(124, 30);
            this.lblHosgeldin.TabIndex = 1;
            this.lblHosgeldin.Text = "Hoş Geldiniz";
            //
            // lblAciklama
            //
            this.lblAciklama.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.lblAciklama.Appearance.Options.UseForeColor = true;
            this.lblAciklama.Location = new System.Drawing.Point(340, 88);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(200, 17);
            this.lblAciklama.TabIndex = 2;
            this.lblAciklama.Text = "Devam etmek için giriş yapın.";
            //
            // lblKullanici
            //
            this.lblKullanici.Location = new System.Drawing.Point(340, 130);
            this.lblKullanici.Name = "lblKullanici";
            this.lblKullanici.Size = new System.Drawing.Size(80, 17);
            this.lblKullanici.TabIndex = 3;
            this.lblKullanici.Text = "Kullanıcı Adı";
            //
            // txtKullanici
            //
            this.txtKullanici.Location = new System.Drawing.Point(340, 152);
            this.txtKullanici.Name = "txtKullanici";
            this.txtKullanici.Properties.NullValuePrompt = "Kullanıcı adınızı yazın";
            this.txtKullanici.Size = new System.Drawing.Size(340, 28);
            this.txtKullanici.TabIndex = 0;
            //
            // lblSifre
            //
            this.lblSifre.Location = new System.Drawing.Point(340, 195);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(30, 17);
            this.lblSifre.TabIndex = 4;
            this.lblSifre.Text = "Şifre";
            //
            // txtSifre
            //
            this.txtSifre.Location = new System.Drawing.Point(340, 217);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Properties.NullValuePrompt = "Şifrenizi yazın";
            this.txtSifre.Properties.UseSystemPasswordChar = true;
            this.txtSifre.Size = new System.Drawing.Size(340, 28);
            this.txtSifre.TabIndex = 1;
            //
            // btnGiris
            //
            this.btnGiris.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnGiris.Appearance.Options.UseFont = true;
            this.btnGiris.Location = new System.Drawing.Point(340, 270);
            this.btnGiris.Name = "btnGiris";
            this.btnGiris.Size = new System.Drawing.Size(220, 38);
            this.btnGiris.TabIndex = 2;
            this.btnGiris.Text = "Giriş Yap";
            this.btnGiris.Click += new System.EventHandler(this.BtnGiris_Click);
            //
            // btnCikis
            //
            this.btnCikis.Location = new System.Drawing.Point(570, 270);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(110, 38);
            this.btnCikis.TabIndex = 3;
            this.btnCikis.Text = "Çıkış";
            this.btnCikis.Click += new System.EventHandler(this.BtnCikis_Click);
            //
            // lblHata
            //
            this.lblHata.Appearance.ForeColor = System.Drawing.Color.Firebrick;
            this.lblHata.Appearance.Options.UseForeColor = true;
            this.lblHata.Location = new System.Drawing.Point(340, 325);
            this.lblHata.Name = "lblHata";
            this.lblHata.Size = new System.Drawing.Size(0, 17);
            this.lblHata.TabIndex = 5;
            //
            // FrmGiris
            //
            this.AcceptButton = this.btnGiris;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCikis;
            this.ClientSize = new System.Drawing.Size(720, 400);
            this.Controls.Add(this.lblHata);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.btnGiris);
            this.Controls.Add(this.txtSifre);
            this.Controls.Add(this.lblSifre);
            this.Controls.Add(this.txtKullanici);
            this.Controls.Add(this.lblKullanici);
            this.Controls.Add(this.lblAciklama);
            this.Controls.Add(this.lblHosgeldin);
            this.Controls.Add(this.pnlSol);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmGiris";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Giriş - Teknik Servis ve Ürün Takip Sistemi";
            this.pnlSol.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtKullanici.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSifre.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlSol;
        private System.Windows.Forms.Panel pnlSerit;
        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblAltBaslik;
        private DevExpress.XtraEditors.LabelControl lblHosgeldin;
        private DevExpress.XtraEditors.LabelControl lblAciklama;
        private DevExpress.XtraEditors.LabelControl lblKullanici;
        private DevExpress.XtraEditors.TextEdit txtKullanici;
        private DevExpress.XtraEditors.LabelControl lblSifre;
        private DevExpress.XtraEditors.TextEdit txtSifre;
        private DevExpress.XtraEditors.SimpleButton btnGiris;
        private DevExpress.XtraEditors.SimpleButton btnCikis;
        private DevExpress.XtraEditors.LabelControl lblHata;
    }
}
