using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
namespace DAL.IRepository
{
    public interface IFirmaRepository
    {
        public List<Firmalar> GetAll();

    }
}
