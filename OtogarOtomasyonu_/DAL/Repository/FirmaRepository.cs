using DAL.IRepository;
using Entities;
using System.Collections.Generic;
using System.Data.SqlClient;
using  DAL.IRepository;
namespace DAL.Repository
{
        public class FirmaRepository : IFirmaRepository
        {
            private readonly string _cs;

            public FirmaRepository(string cs)
            {
                _cs = cs;
            }

            public List<Firmalar> GetAll()
            {
                List<Firmalar> list = new List<Firmalar>();

                using (SqlConnection con = new SqlConnection(_cs))
                {
                    string q = "SELECT FirmaId, FirmaAdi FROM Firmalar";
                    SqlCommand cmd = new SqlCommand(q, con);

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        list.Add(new Firmalar
                        {
                            FirmaId = (int)dr["FirmaId"],
                            FirmaAdi = dr["FirmaAdi"].ToString()
                        });
                    }
                }
                return list;
            }
        }
    }


