using System;
using System.Data.SqlClient;

namespace TeknikServisOtomasyonu
{
    class SqlBaglantisi
    {
        public SqlConnection baglan()
        {
            // Data Source kısmına senin bilgisayarının SQL adını yazdık
            SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-VEL6KG6\SQLEXPRESS;Initial Catalog=TeknikServisDB;Integrated Security=True");
            baglanti.Open();
            return baglanti;
        }
    }
}