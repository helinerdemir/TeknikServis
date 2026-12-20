using System;
using System.Data;
using System.Data.SqlClient;

namespace TeknikServisWeb
{
    /// <summary>
    /// Seri numarası ile cihaz durumu sorgulama. Veritabanındaki SP_SERINO_SORGULA saklı yordamı çağrılır.
    /// QR koddan gelindiğinde seri numarası adres çubuğundan (?seri=...) okunur.
    /// </summary>
    public partial class Sorgula : System.Web.UI.Page
    {
        protected string DurumSinifi = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && !string.IsNullOrWhiteSpace(Request.QueryString["seri"]))
            {
                txtSeri.Text = Request.QueryString["seri"].Trim();
                Ara();
            }
        }

        protected void btnSorgula_Click(object sender, EventArgs e) { Ara(); }

        private void Ara()
        {
            pnlSonuc.Visible = false;
            litMesaj.Text = "";
            string seri = txtSeri.Text.Trim().ToUpperInvariant();
            if (seri.Length < 3) { Uyari("Lütfen geçerli bir seri numarası yazın."); return; }
            try
            {
                DataTable dt = Veri.Tablo("SP_SERINO_SORGULA", CommandType.StoredProcedure,
                                          new SqlParameter("@SERINO", SqlDbType.NVarChar, 30) { Value = seri });
                if (dt.Rows.Count == 0) { Uyari("Bu seri numarasına ait servis kaydı bulunamadı. Numarayı kontrol edip tekrar deneyin."); return; }
                DataRow r = dt.Rows[0];
                string durum = Convert.ToString(r["GUNCELDURUM"]);
                litDurum.Text = Server.HtmlEncode(durum);
                DurumSinifi = durum == "Tamamlandı" || durum == "Teslim Edildi" ? "yesil" : durum == "Parça Bekliyor" ? "amber" : "";
                litUrun.Text = Server.HtmlEncode(r["MARKA"] + " " + r["URUNAD"]);
                litSeri.Text = Server.HtmlEncode(seri);
                litGelis.Text = r["GELISTARIH"] == DBNull.Value ? "-" : Convert.ToDateTime(r["GELISTARIH"]).ToString("dd.MM.yyyy");
                litCikis.Text = r["CIKISTARIHI"] == DBNull.Value ? "Henüz teslim edilmedi" : Convert.ToDateTime(r["CIKISTARIHI"]).ToString("dd.MM.yyyy");
                rptTakip.DataSource = dt;
                rptTakip.DataBind();
                pnlSonuc.Visible = true;
            }
            catch (Exception)
            {
                Uyari("Şu anda sorgulama yapılamıyor. Lütfen daha sonra tekrar deneyin.");
            }
        }

        private void Uyari(string metin) { litMesaj.Text = "<div class='mesaj uyari'>" + Server.HtmlEncode(metin) + "</div>"; }
    }
}
