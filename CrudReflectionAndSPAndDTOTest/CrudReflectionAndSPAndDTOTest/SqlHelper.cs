using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using System.Configuration;

namespace CrudReflectionAndSPAndDTOTest
{
    public static class SqlHelper
    {
        private static readonly string _connectionString = ConfigurationManager.ConnectionStrings["DVLDcon"]?.ConnectionString;

        static SqlHelper()
        {
            if (string.IsNullOrEmpty(_connectionString))
                throw new Exception("Error: Connection string 'DVLDcon' not found.");
        }
        // --- [التنفيذ] ---
        public static List<T> ExecuteQueryAll<T>(string spName, object parameters = null) where T : new()
        {
            List<T> list = new List<T>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(spName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parameters != null) cmd.AddParamsFromObject(parameters);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read()) 
                       list.Add(Mapping.MapToDTO<T>(reader));
                }
            }
            return list;
        }

        public static T ExecuteQuerySingle<T>(string spName, object parameters = null) where T : new()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(spName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parameters != null) cmd.AddParamsFromObject(parameters);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    return reader.Read() ? Mapping.MapToDTO<T>(reader) : default;
                }
            }
        }

        public static int ExecuteNonQuery(string spName, object parameters, bool isInsert = false)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(spName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // مررنا isInsert هنا ليتمكن الـ Reflection من معرفة ما إذا كان سيحذف الـ ID أم لا
                cmd.AddParamsFromObject(parameters, isInsert);

                    SqlParameter outputIdPara = null;
                    if (isInsert)
                    {
                        outputIdPara = new SqlParameter("@ID", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputIdPara);
                    }

                conn.Open();
                cmd.ExecuteNonQuery();

                if (isInsert)
                    return (outputIdPara.Value != DBNull.Value) ? Convert.ToInt32(outputIdPara.Value) : -1;

                return 1;
            }
        }
    }
}