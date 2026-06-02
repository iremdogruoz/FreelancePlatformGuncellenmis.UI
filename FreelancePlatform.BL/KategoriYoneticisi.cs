using FreelancePlatform.DAL;
using System.Data;

namespace FreelancePlatform.BL
{
    public class KategoriYonetici
    {
        private KategoriDAL veriErisim = new KategoriDAL();

        public DataTable TumKategorileriGetir()
        {
            return veriErisim.TumKategorileriGetir();
        }
    }
}