using Entities;
using Entities.Dtos;
using System;
using System.Collections.Generic;

namespace DAL.IRepository
{
    public interface ISeferRepository
    {
        List<Sefer> GetByFirma(int firmaId);
        void Add(Sefer sefer);
        void Delete(int seferId);

        List<SeferAramaDto> Ara(int neredenId, int nereyeId, DateTime tarih);
    }
}
