using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.IRepository;
namespace BLL.Services
{
    public class KullaniciService
    {
        private readonly IKullaniciRepository _repo;

        public KullaniciService(IKullaniciRepository repo)
        {
            _repo = repo;
        }

        public string KayitOl(Kullanici kullanici, string sifreTekrar)
        {
            if (string.IsNullOrWhiteSpace(kullanici.AdSoyad) ||
                string.IsNullOrWhiteSpace(kullanici.KullaniciAdi) ||
                string.IsNullOrWhiteSpace(kullanici.Sifre) ||
                string.IsNullOrWhiteSpace(sifreTekrar))
            {
                return "Lütfen tüm alanları doldurunuz.";
            }

            if (kullanici.Sifre != sifreTekrar)
            {
                return "Şifreler uyuşmuyor!";
            }

            if (_repo.KullaniciAdiVarMi(kullanici.KullaniciAdi))
            {
                return "Bu kullanıcı adı zaten mevcut!";
            }

            _repo.KayitOl(kullanici);
            return "Kayıt başarılı! Giriş yapabilirsiniz.";
        }
        public Kullanici GirisYap(string kullaniciAdi, string sifre)
        {
            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
            {
                return null;
            }

            return _repo.GirisYap(kullaniciAdi, sifre);
        }
    }
}
