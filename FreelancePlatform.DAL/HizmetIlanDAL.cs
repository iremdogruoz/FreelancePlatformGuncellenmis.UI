using MySql.Data.MySqlClient;
using System.Data;

namespace FreelancePlatform.DAL
{
    public class HizmetIlanDAL
    {
        private string baglantiMetni = "Server=localhost;Port=3305;Database=FreelanceVeritabanı;Uid=root;Pwd=dgrz0548;";

        public DataTable TumIlanlariGetir()
        {
            DataTable tablo = new DataTable();
            using (MySqlConnection baglanti = new MySqlConnection(baglantiMetni))
            {
                
                string sorgu = @"SELECT h.HizmetIlanID, h.Baslik, h.Ucret, h.TeslimSuresi, h.Aciklama,
                                        k.KategoriAd, CONCAT(u.Ad, ' ', u.Soyad) AS UzmanAdSoyad 
                                 FROM HizmetIlan h
                                 INNER JOIN Kategori k ON h.KategoriID = k.KategoriID
                                 INNER JOIN Kullanici u ON h.HizmetVerenID = u.KullaniciID";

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

        public bool YeniIlanEkle(int hizmetVerenId, int kategoriId, string baslik, string aciklama, decimal ucret, int teslimSuresi)
        {
            using (MySqlConnection baglanti = new MySqlConnection(baglantiMetni))
            {
                string sorgu = @"INSERT INTO HizmetIlan (HizmetVerenID, KategoriID, Baslik, Aciklama, Ucret, TeslimSuresi) 
                                 VALUES (@hizmetVerenId, @kategoriId, @baslik, @aciklama, @ucret, @teslimSuresi)";

                using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@hizmetVerenId", hizmetVerenId);
                    komut.Parameters.AddWithValue("@kategoriId", kategoriId);
                    komut.Parameters.AddWithValue("@baslik", baslik);
                    komut.Parameters.AddWithValue("@aciklama", aciklama);
                    komut.Parameters.AddWithValue("@ucret", ucret);
                    komut.Parameters.AddWithValue("@teslimSuresi", teslimSuresi);

                    baglanti.Open();
                    int etkilenenSatir = komut.ExecuteNonQuery();
                    return etkilenenSatir > 0;
                }
            }
        }
    }
}