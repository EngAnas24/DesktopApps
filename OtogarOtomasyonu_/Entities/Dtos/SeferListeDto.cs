using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{

    namespace OtogarOtomasyonu_.Entities
    {
        public class SeferListeDto
        {
            public int SeferId { get; set; }
            public string Nereden { get; set; }
            public string Nereye { get; set; }
            public DateTime KalkisZamani { get; set; }
            public decimal Ucret { get; set; }
        }
    }
}

