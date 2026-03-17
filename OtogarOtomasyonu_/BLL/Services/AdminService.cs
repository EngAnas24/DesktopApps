
using DAL.IRepository;
using Entities;
namespace BLL.Services
{
        public class AdminService
        {
            private readonly IAdminRepository _repo;

            public AdminService(IAdminRepository repo)
            {
                _repo = repo;
            }

            public Admin GirisYap(string kullaniciAdi, string sifre)
            {
                return _repo.GetByLogin(kullaniciAdi, sifre);
            }

        public bool KullaniciAdiVarMi(string kadi)
            => _repo.KullaniciAdiVarMi(kadi);

        public void Kaydet(Admin admin)
            => _repo.Ekle(admin);
    }
    }


