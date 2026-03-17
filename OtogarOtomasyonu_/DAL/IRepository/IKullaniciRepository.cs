using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.IRepository
{
        public interface IKullaniciRepository
        {
            bool KullaniciAdiVarMi(string kullaniciAdi);
            void KayitOl(Kullanici kullanici);
           Kullanici GirisYap(string kullaniciAdi, string sifre);

    }


}
