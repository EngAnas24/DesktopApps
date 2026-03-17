using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace SimpleCodeGenerator.Data
{
    public class DbSchemaReader
    {
        private readonly string _connectionString;

        public DbSchemaReader(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string cannot be empty.");

            _connectionString = connectionString;
        }

        public List<ColumnInfo> GetColumns(string tableName, string schema = "dbo")
        {
            if (string.IsNullOrWhiteSpace(tableName))
                throw new ArgumentException("Table name cannot be empty.");

            var columns = new List<ColumnInfo>();

            string sql = @"
SELECT 
    c.COLUMN_NAME,
    c.DATA_TYPE,
    c.IS_NULLABLE,
    CASE 
        WHEN pk.COLUMN_NAME IS NOT NULL THEN 1 
        ELSE 0 
    END AS IsPrimaryKey
FROM INFORMATION_SCHEMA.COLUMNS c
LEFT JOIN (
    SELECT ku.TABLE_SCHEMA, ku.TABLE_NAME, ku.COLUMN_NAME
    FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc
    JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE ku
        ON tc.CONSTRAINT_NAME = ku.CONSTRAINT_NAME
    WHERE tc.CONSTRAINT_TYPE = 'PRIMARY KEY'
) pk
    ON c.TABLE_SCHEMA = pk.TABLE_SCHEMA
    AND c.TABLE_NAME = pk.TABLE_NAME
    AND c.COLUMN_NAME = pk.COLUMN_NAME
WHERE c.TABLE_NAME = @TableName
  AND c.TABLE_SCHEMA = @Schema
ORDER BY c.ORDINAL_POSITION;
";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.CommandType = CommandType.Text;

                command.Parameters.Add("@TableName", SqlDbType.NVarChar, 128)
                                  .Value = tableName;

                command.Parameters.Add("@Schema", SqlDbType.NVarChar, 128)
                                  .Value = schema;

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        columns.Add(new ColumnInfo
                        {
                            ColumnName = reader.GetString(reader.GetOrdinal("COLUMN_NAME")),
                            SqlType = reader.GetString(reader.GetOrdinal("DATA_TYPE")),
                            IsNullable = reader.GetString(reader.GetOrdinal("IS_NULLABLE")) == "YES",
                            IsPrimaryKey = reader.GetInt32(reader.GetOrdinal("IsPrimaryKey")) == 1
                        });
                    }
                }
            }

            return columns;
        }
    }
}
