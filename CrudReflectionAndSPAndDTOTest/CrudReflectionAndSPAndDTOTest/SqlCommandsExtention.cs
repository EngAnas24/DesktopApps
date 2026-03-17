using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CrudReflectionAndSPAndDTOTest
{
    public static class SqlCommandsExtention
    {

        // --- [الـ Reflection هنا] ---
        public static void AddParamsFromObject(this SqlCommand cmd, object values, bool isInsert = false)
        {
            if (values == null) return;

            var type = values.GetType();
            var tableName = type.Name
                .Replace("Dto", "", StringComparison.OrdinalIgnoreCase);

            var pkName = tableName + "Id";


            foreach (PropertyInfo prop in values.GetType().GetProperties())
            {
                // إذا كنا في حالة إضافة، نتجاهل الـ UserID تماماً لأن SQL سيقوم بإنشائه
                if (isInsert &&
                    prop.Name.Equals(pkName, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }


                object val = prop.GetValue(values) ?? DBNull.Value;


                SqlParameter param = new SqlParameter
                {
                    ParameterName = "@" + prop.Name,
                    Value = val,
                    SqlDbType = GetSqlDbType(prop.PropertyType)
                };
                cmd.Parameters.Add(param);

            }
        }


        private static SqlDbType GetSqlDbType(Type type)
        {
            type = Nullable.GetUnderlyingType(type) ?? type;

            if (type == typeof(int)) return SqlDbType.Int;
            if (type == typeof(long)) return SqlDbType.BigInt;
            if (type == typeof(short)) return SqlDbType.SmallInt;
            if (type == typeof(byte)) return SqlDbType.TinyInt;

            if (type == typeof(bool)) return SqlDbType.Bit;

            if (type == typeof(DateTime)) return SqlDbType.DateTime;
            if (type == typeof(DateTimeOffset)) return SqlDbType.DateTimeOffset;

            if (type == typeof(decimal)) return SqlDbType.Decimal;
            if (type == typeof(double)) return SqlDbType.Float;
            if (type == typeof(float)) return SqlDbType.Real;

            if (type == typeof(Guid)) return SqlDbType.UniqueIdentifier;

            if (type == typeof(string)) return SqlDbType.NVarChar;

            if (type == typeof(byte[])) return SqlDbType.VarBinary;

            throw new NotSupportedException($"Type {type.Name} not supported");
        }

    }
}
