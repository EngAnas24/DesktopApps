using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CrudReflectionAndSPAndDTOTest
{
    public static class Mapping
    {
        public static T MapToDTO<T>(SqlDataReader reader) where T : new()
        {
            T obj = new T();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                PropertyInfo prop = typeof(T).GetProperty(reader.GetName(i));
                if (prop != null && reader[i] != DBNull.Value)
                    prop.SetValue(obj, reader[i]);
            }
            return obj;
        }
    }
}
