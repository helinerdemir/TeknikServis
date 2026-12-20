namespace TeknikServis.Formlar
{
    partial class FrmMail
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
            // FrmMail
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 750);
            this.Name = "FrmMail";
            this.Text = "E-Posta Gönderimi";
            this.Load += new System.EventHandler(this.FrmMail_Load);
            this.ResumeLayout(false);
        }

        #endregion
    }
}
