using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.Dtos;
namespace BLL.IServices
{
    public interface ISeferService
    {
        List<Sefer> GetByFirma(int firmaId);
        void Add(Sefer sefer);
        void Delete(int seferId);
        List<SeferAramaDto> Ara(int neredenId, int nereyeId, DateTime tarih);

    }

}
