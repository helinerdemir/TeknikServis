using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace TeknikServisWeb
{
    /// <summary>ADO.NET yardımcı sınıfı. Tüm sorgular parametreli (SQL injection'a karşı güvenli).</summary>
    public static class Veri
    {
        private static string Baglanti => ConfigurationManager.ConnectionStrings["DbTeknikServis"].ConnectionString;

        public static DataTable Tablo(string sql, CommandType tur = CommandType.Text, params SqlParameter[] parametreler)
        {
            using (var con = new SqlConnection(Baglanti))
            using (var cmd = new SqlCommand(sql, con) { CommandType = tur })
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddRange(parametreler);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static object Deger(string sql, params SqlParameter[] parametreler)
        {
            using (var con = new SqlConnection(Baglanti))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parametreler);
                con.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static int Calistir(string sql, params SqlParameter[] parametreler)
        {
            using (var con = new SqlConnection(Baglanti))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parametreler);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
