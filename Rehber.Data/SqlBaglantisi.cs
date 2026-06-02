using Microsoft.Data.SqlClient;

namespace Rehber.Data
{
    public static class SqlBaglantisi
    {
        // SQL Server bağlantı cümlemiz (Senin bilgisayarındaki sunucu adı ekli)
        private static string _connectionString = @"Server=BATUHAN_LAPTOP\SQLEXPRESS;Database=SirketRehberiDB;Trusted_Connection=True;TrustServerCertificate=True;";

        // Veritabanına açık ve hazır bir bağlantı nesnesi dönen metot
        public static SqlConnection BaglantiAl()
        {
            SqlConnection baglanti = new SqlConnection(_connectionString);

            // Eğer bağlantı kapalıysa otomatik olarak açıp öyle teslim etsin
            if (baglanti.State == System.Data.ConnectionState.Closed)
            {
                baglanti.Open();
            }

            return baglanti;
        }
    }
}