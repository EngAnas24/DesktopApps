using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.IRepository
{
    public interface IAdminRepository
    {
        Admin GetByLogin(string kullaniciAdi, string sifre);
        bool KullaniciAdiVarMi(string kullaniciAdi);
        void Ekle(Admin admin);
    }
}
