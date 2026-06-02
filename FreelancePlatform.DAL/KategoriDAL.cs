using MySql.Data.MySqlClient;
using System.Data;

namespace FreelancePlatform.DAL
{
    public class KategoriDAL
    {
        
        private string baglantiMetni = "Server=localhost;Port=3305;Database=FreelanceVeritabanı;Uid=root;Pwd=dgrz0548;";

        public DataTable TumKategorileriGetir()
        {
            DataTable tablo = new DataTable();
            using (MySqlConnection baglanti = new MySqlConnection(baglantiMetni))
            {
                string sorgu = "SELECT KategoriID, KategoriAd FROM Kategori";
                using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                {
                    using (MySqlDataAdapter adaptor = new MySqlDataAdapter(komut))
                    {
                        adaptor.Fill(tablo);
                    }
                }
            }
            return tablo;
        }
    }
}