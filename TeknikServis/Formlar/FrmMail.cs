namespace TeknikServis.Formlar
{
    /// <summary>E-posta gönderimi (Gmail SMTP). Tasarım ve mantık MesajFormu'nda ortaktır.</summary>
    public partial class FrmMail : MesajFormu
    {
        public FrmMail() : base(false) { InitializeComponent(); }
        private void FrmMail_Load(object sender, System.EventArgs e) { }
    }
}
