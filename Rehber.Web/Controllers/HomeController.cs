using Microsoft.AspNetCore.Mvc;
using Rehber.Data; // Az önce yazdýðýmýz katmaný buraya tanýtýyoruz
using System.Collections.Generic;

namespace Rehber.Web.Controllers
{
    public class HomeController : Controller
    {
        // 1. Ana sayfa açýldýðýnda çalýþacak olan metot (Index)x
        public IActionResult Index(string arama)
        {
            KisiVeriTabani veriTabani = new KisiVeriTabani();

            // Arama kelimesini metoda paslýyoruz, boþsa zaten hepsini getirecek
            List<Kisi> kisiler = veriTabani.TumKisileriGetir(arama);

            // Arama kutusunda ne arattýðýmýz silinmesin diye ekranda tutuyoruz
            ViewBag.SonArama = arama;

            return View(kisiler);
        }
        // 2. Silme Ýþlemi Ýçin Tetiklenecek Link
        public IActionResult Sil(int id)
        {
            KisiVeriTabani veriTabani = new KisiVeriTabani();

            // Veritabanýndan silme sorgusunu tetikliyoruz
            veriTabani.KisiSil(id);

            // Silme bittikten sonra sayfayý yenilemek için tekrar Ana Sayfaya (Index) yönlendiriyoruz
            return RedirectToAction("Index");
        }
        // 3. Ekleme Sayfasýný Ýlk Kez Açan Metot (Formu gösterir ve Dropdown'larý doldurur)
        public IActionResult Ekle()
        {
            KisiVeriTabani veriTabani = new KisiVeriTabani();

            // Seçim listelerini sayfaya (View) taþýmak için ViewBag kullanýyoruz
            ViewBag.Sirketler = veriTabani.SirketleriGetir();
            ViewBag.Departmanlar = veriTabani.DepartmanlariGetir();
            ViewBag.Unvanlar = veriTabani.UnvanlariGetir();
            ViewBag.Sehirler = veriTabani.SehirleriGetir();

            return View();
        }

        // 4. Formdaki "Kaydet" Butonuna Basýlýnca Çalýþacak Metot (Veriyi kaydeder)
        [HttpPost]
        public IActionResult Ekle(Kisi yeniKisi)
        {
            KisiVeriTabani veriTabani = new KisiVeriTabani();

            // Veritabanýna ekleme sorgusunu tetikliyoruz
            veriTabani.KisiEkle(yeniKisi);

            // Ýþlem bitince ana sayfaya dönüyoruz
            return RedirectToAction("Index");
        }
        // 5. Düzenleme Sayfasýný Açan Metot (Eski bilgileri forma doldurur)
        public IActionResult Duzenle(int id)
        {
            KisiVeriTabani veriTabani = new KisiVeriTabani();

            // Düzenlenecek kiþinin eski bilgilerini çekiyoruz
            Kisi kisi = veriTabani.TekBirKisiGetir(id);
            if (kisi == null) return RedirectToAction("Index");

            // Dropdown'lar doldurulsun diye listeleri tekrar ViewBag'e atýyoruz
            ViewBag.Sirketler = veriTabani.SirketleriGetir();
            ViewBag.Departmanlar = veriTabani.DepartmanlariGetir();
            ViewBag.Unvanlar = veriTabani.UnvanlariGetir();
            ViewBag.Sehirler = veriTabani.SehirleriGetir();

            return View(kisi);
        }

        // 6. Formdaki "Güncelle" Butonuna Basýlýnca Çalýþacak Metot
        [HttpPost]
        public IActionResult Duzenle(Kisi guncelKisi)
        {
            KisiVeriTabani veriTabani = new KisiVeriTabani();
            veriTabani.KisiGuncelle(guncelKisi);
            return RedirectToAction("Index");
        }
    }
}