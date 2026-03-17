using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.IRepository;
using Entities;


namespace BLL.Services
{
        public class SehirService
        {
            private readonly ISehirRepository _repo;
            public SehirService(ISehirRepository repo) => _repo = repo;

            public List<Sehir> GetAll() => _repo.GetAll();
        }
    }


