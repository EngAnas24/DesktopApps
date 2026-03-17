using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.IRepository;
using Entities;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace DAL.Repository
{

        public class SehirRepository : ISehirRepository
        {
            private readonly string _cs;

            public SehirRepository(string cs)
            {
                _cs = cs;
            }

            public List<Sehir> GetAll()
            {
                List<Sehir> list = new List<Sehir>();

                using (SqlConnection con = new SqlConnection(_cs))
                {
                    string q = "SELECT SehirId, SehirAdi FROM Sehirler";
                    SqlCommand cmd = new SqlCommand(q, con);

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        list.Add(new Sehir
                        {
                            SehirId = (int)dr["SehirId"],
                            SehirAdi = dr["SehirAdi"].ToString()
                        });
                    }
                }
                return list;
            }
        }
    

}
