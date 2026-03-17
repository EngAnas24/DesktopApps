using DAL.IRepository;
using Entities;
using System.Collections.Generic;
namespace BLL.Services
{
        public class OtobusService
        {
            private readonly IOtobusRepository _repo;

            public OtobusService(IOtobusRepository repo)
            {
                _repo = repo;
            }

            public List<Otobus> FirmayaGore(int firmaId)
                => _repo.GetByFirma(firmaId);

            public void Ekle(Otobus o)
                => _repo.Ekle(o);

            public void Sil(int id)
                => _repo.Sil(id);
        }
    }


