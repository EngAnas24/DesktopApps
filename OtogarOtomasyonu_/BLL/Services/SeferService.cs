using BLL.IServices;
using DAL.IRepository;
using Entities;
using Entities.Dtos;
using System;
using System.Collections.Generic;

namespace BLL.Services
{
    public class SeferService : ISeferService
    {
        private readonly ISeferRepository _repo;

        public SeferService(ISeferRepository repo)
        {
            _repo = repo;
        }

        public List<Sefer> GetByFirma(int firmaId)
        {
            return _repo.GetByFirma(firmaId);
        }

        public void Add(Sefer sefer)
        {
            _repo.Add(sefer);
        }

        public void Delete(int seferId)
        {
            _repo.Delete(seferId);
        }

        public List<SeferAramaDto> Ara(int neredenId, int nereyeId, DateTime tarih)
        {
            return _repo.Ara(neredenId, nereyeId, tarih);
        }
    }
}
