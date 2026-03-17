using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using System.Collections.Generic;
namespace DAL.IRepository
{
        public interface IOtobusRepository
        {
            List<Otobus> GetByFirma(int firmaId);
            void Ekle(Otobus otobus);
            void Sil(int otobusId);
        }
}
