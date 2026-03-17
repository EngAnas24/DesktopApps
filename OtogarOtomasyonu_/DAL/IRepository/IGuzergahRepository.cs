
using Entities;
using System.Collections.Generic;


namespace DAL.IRepository
{
        public interface IGuzergahRepository
        {
            List<Guzergah> GetByFirma(int firmaId);
            void Add(Guzergah g);
            void Delete(int id);
            void Update(Guzergah g,int id);
        }
    }


