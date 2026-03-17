using DAL.IRepository;
using Entities;
namespace BLL.Services
{
        public class FirmaService
        {
            private readonly IFirmaRepository _repo;

            public FirmaService(IFirmaRepository repo)
            {
                _repo = repo;
            }

            public List<Firmalar> TumFirmalar()
                => _repo.GetAll();
        }
    }


