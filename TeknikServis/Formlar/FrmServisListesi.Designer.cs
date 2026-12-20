namespace TeknikServis.Formlar
{
    partial class FrmServisListesi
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
            this.SuspendLayout();
            //
            // FrmServisListesi
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 750);
            this.Name = "FrmServisListesi";
            this.Text = "Servis Takibi";
            this.Load += new System.EventHandler(this.FrmServisListesi_Load);
            this.ResumeLayout(false);
        }

        #endregion
    }
}
