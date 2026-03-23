using System;
using System.Data.SqlClient;

namespace KutuphaneOtomasyonu
{
    public class SqlBaglantisi
    {
        public SqlConnection baglanti()
        {
            SqlConnection baglan = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=KutuphaneOtomasyonu;Integrated Security=True");

            baglan.Open();
            return baglan;
        }
    }
}