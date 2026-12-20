namespace TeknikServis.Formlar
{
    partial class FrmQrKod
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
            this.lblSeri = new DevExpress.XtraEditors.LabelControl();
            this.txtSeriNo = new DevExpress.XtraEditors.TextEdit();
            this.btnOlustur = new DevExpress.XtraEditors.SimpleButton();
            this.barCode = new DevExpress.XtraEditors.BarCodeControl();
            this.lblAlt = new DevExpress.XtraEditors.LabelControl();
            this.btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.txtSeriNo.Properties)).BeginInit();
            this.SuspendLayout();
            // lblSeri
            this.lblSeri.Location = new System.Drawing.Point(20, 20);
            this.lblSeri.Name = "lblSeri";
            this.lblSeri.Text = "Ürün Seri Numarası";
            // txtSeriNo
            this.txtSeriNo.Location = new System.Drawing.Point(20, 40);
            this.txtSeriNo.Name = "txtSeriNo";
            this.txtSeriNo.Size = new System.Drawing.Size(240, 28);
            this.txtSeriNo.TabIndex = 0;
            // btnOlustur
            this.btnOlustur.Location = new System.Drawing.Point(270, 38);
            this.btnOlustur.Name = "btnOlustur";
            this.btnOlustur.Size = new System.Drawing.Size(110, 32);
            this.btnOlustur.TabIndex = 1;
            this.btnOlustur.Text = "QR Oluştur";
            this.btnOlustur.Click += new System.EventHandler(this.BtnOlustur_Click);
            // barCode
            this.barCode.BackColor = System.Drawing.Color.White;
            this.barCode.Location = new System.Drawing.Point(70, 85);
            this.barCode.Name = "barCode";
            this.barCode.Padding = new System.Windows.Forms.Padding(10);
            this.barCode.Size = new System.Drawing.Size(260, 260);
            this.barCode.TabIndex = 2;
            // lblAlt
            this.lblAlt.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblAlt.Appearance.Options.UseFont = true;
            this.lblAlt.Appearance.Options.UseTextOptions = true;
            this.lblAlt.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblAlt.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblAlt.Location = new System.Drawing.Point(20, 352);
            this.lblAlt.Name = "lblAlt";
            this.lblAlt.Size = new System.Drawing.Size(360, 24);
            // btnKaydet
            this.btnKaydet.Location = new System.Drawing.Point(120, 388);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(160, 36);
            this.btnKaydet.TabIndex = 3;
            this.btnKaydet.Text = "PNG Olarak Kaydet";
            this.btnKaydet.Click += new System.EventHandler(this.BtnKaydet_Click);
            // FrmQrKod
            this.AcceptButton = this.btnOlustur;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 440);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.lblAlt);
            this.Controls.Add(this.barCode);
            this.Controls.Add(this.btnOlustur);
            this.Controls.Add(this.txtSeriNo);
            this.Controls.Add(this.lblSeri);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmQrKod";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "QR Kod Oluştur";
            ((System.ComponentModel.ISupportInitialize)(this.txtSeriNo.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblSeri;
        private DevExpress.XtraEditors.TextEdit txtSeriNo;
        private DevExpress.XtraEditors.SimpleButton btnOlustur;
        private DevExpress.XtraEditors.BarCodeControl barCode;
        private DevExpress.XtraEditors.LabelControl lblAlt;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
    }
}
