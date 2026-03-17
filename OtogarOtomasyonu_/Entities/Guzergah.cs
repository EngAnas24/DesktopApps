using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{

        public class Guzergah
        {
            public int GuzergahId { get; set; }
            public int FirmaId { get; set; }
            public int CikisSehirId { get; set; }
            public int VarisSehirId { get; set; }
            public decimal MesafeKm { get; set; }

            public string Nereden { get; set; }
            public string Nereye { get; set; }
        }
    

}
