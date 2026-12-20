namespace TeknikServis.Formlar
{
    /// <summary>SMS gönderimi (simülasyon modu). Tasarım ve mantık MesajFormu'nda ortaktır.</summary>
    public partial class FrmSms : MesajFormu
    {
        public FrmSms() : base(true) { InitializeComponent(); }
        private void FrmSms_Load(object sender, System.EventArgs e) { }
    }
}
