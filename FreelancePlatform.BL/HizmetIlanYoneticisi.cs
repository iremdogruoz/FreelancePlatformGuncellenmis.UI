using FreelancePlatform.DAL;
using System.Data;

namespace FreelancePlatform.BL
{
    public class HizmetIlanYonetici
    {
        private HizmetIlanDAL veriErisim = new HizmetIlanDAL();

        public DataTable TumIlanlariGetir()
        {
            return veriErisim.TumIlanlariGetir();
        }

        public bool YeniIlanEkle(int hizmetVerenId, int kategoriId, string baslik, string aciklama, decimal ucret, int teslimSuresi)
        {
            // Basit bir iş kuralı doğrulaması (Validation)
            if (string.IsNullOrEmpty(baslik) || ucret <= 0 || teslimSuresi <= 0)
            {
                return false;
            }
            return veriErisim.YeniIlanEkle(hizmetVerenId, kategoriId, baslik, aciklama, ucret, teslimSuresi);
        }
    }
}