using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Dtos
{

        public class SeferAramaDto
        {
            public int SeferId { get; set; }
            public string Nereden { get; set; }
            public string Nereye { get; set; }
            public DateTime KalkisZamani { get; set; }
            public decimal Ucret { get; set; }
        }
    
}
