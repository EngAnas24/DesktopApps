using System;
using DAL.IRepository;
using Entities;
using System.Collections.Generic;


namespace BLL.Services
{
        public class GuzergahService
        {
            private readonly IGuzergahRepository _repo;
            public GuzergahService(IGuzergahRepository repo) => _repo = repo;

            public List<Guzergah> GetByFirma(int id) => _repo.GetByFirma(id);
            public void Add(Guzergah g) => _repo.Add(g);
            public void Delete(int id) => _repo.Delete(id);
        public void Update(Guzergah g,int id) => _repo.Update(g,id);

    }
}


