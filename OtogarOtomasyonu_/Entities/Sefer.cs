using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
        public class Sefer
        {
            public int SeferId { get; set; }
            public int GuzergahId { get; set; }
            public int OtobusId { get; set; }
            public DateTime KalkisZamani { get; set; }
            public decimal Ucret { get; set; }

            // Listeleme için
            public string Guzergah { get; set; }
            public string Plaka { get; set; }
        }
    

}
