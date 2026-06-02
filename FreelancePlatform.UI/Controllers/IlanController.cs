using Microsoft.AspNetCore.Mvc;
using FreelancePlatform.BL;
using System.Data;
using System;

namespace FreelancePlatform.UI.Controllers
{
    public class IlanController : Controller
    {
        private HizmetIlanYonetici ilanAjanı = new HizmetIlanYonetici();
        private KategoriYonetici kategoriAjanı = new KategoriYonetici();
        private KullaniciYonetici kullaniciAjanı = new KullaniciYonetici(); 

        [HttpGet]
        public IActionResult Listele()
        {
            DataTable tablo = ilanAjanı.TumIlanlariGetir();
            return View(tablo);
        }

        [HttpGet]
        public IActionResult Ekle()
        {
            
            ViewBag.Kategoriler = kategoriAjanı.TumKategorileriGetir();
            ViewBag.Kullanicilar = kullaniciAjanı.TumKullanicilariGetir();
            return View();
        }

        [HttpPost]
        public IActionResult Ekle(int hizmetVerenId, int kategoriId, string baslik, string aciklama, decimal ucret, int teslimSuresi)
        {
            bool sonuc = ilanAjanı.YeniIlanEkle(hizmetVerenId, kategoriId, baslik, aciklama, ucret, teslimSuresi);

            if (sonuc)
            {
                return RedirectToAction("Listele");
            }

            ViewBag.HataMesaji = "Hizmet ilanı ekleme işlemi başarısız oldu.";
            ViewBag.Kategoriler = kategoriAjanı.TumKategorileriGetir();
            ViewBag.Kullanicilar = kullaniciAjanı.TumKullanicilariGetir();
            return View();
        }
    }
}