using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace TeknikServisWeb
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            litServis.Text = Veri.Deger("SELECT COUNT(*) FROM TBLURUNKABUL").ToString();
            litTamam.Text = Veri.Deger("SELECT COUNT(*) FROM TBLURUNKABUL WHERE DURUM IN (N'Tamamlandı', N'Teslim Edildi')").ToString();
            litMusteri.Text = Veri.Deger("SELECT COUNT(*) FROM TBLCARI").ToString();
            litUrun.Text = Veri.Deger("SELECT COUNT(*) FROM TBLURUN WHERE DURUM = 1").ToString();

            ddlKategori.DataSource = Veri.Tablo("SELECT ID, AD FROM TBLKATEGORI ORDER BY AD");
            ddlKategori.DataTextField = "AD";
            ddlKategori.DataValueField = "ID";
            ddlKategori.DataBind();
            ddlKategori.Items.Insert(0, new ListItem("Tümü", ""));
            UrunleriGetir();
        }

        private void UrunleriGetir()
        {
            string sql = @"SELECT U.AD, U.MARKA, ISNULL(U.SATISFIYAT, 0) AS SATISFIYAT, ISNULL(U.STOK, 0) AS STOK, K.AD AS KATEGORI
                           FROM TBLURUN U LEFT JOIN TBLKATEGORI K ON K.ID = U.KATEGORI
                           WHERE U.DURUM = 1 AND (@KAT IS NULL OR U.KATEGORI = @KAT)
                           ORDER BY K.AD, U.AD";
            object kat = string.IsNullOrEmpty(ddlKategori.SelectedValue) ? (object)DBNull.Value : byte.Parse(ddlKategori.SelectedValue);
            DataTable dt = Veri.Tablo(sql, CommandType.Text, new SqlParameter("@KAT", SqlDbType.TinyInt) { Value = kat });
            rptUrun.DataSource = dt;
            rptUrun.DataBind();
            litUrunYok.Text = dt.Rows.Count == 0 ? "<p class='alt'>Bu kategoride ürün bulunmuyor.</p>" : "";
        }

        protected void ddlKategori_SelectedIndexChanged(object sender, EventArgs e) { UrunleriGetir(); }

        protected void btnAra_Click(object sender, EventArgs e)
        {
            Response.Redirect("Sorgula.aspx?seri=" + Server.UrlEncode(txtSeri.Text.Trim()));
        }
    }
}
