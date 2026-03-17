using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System;
using System.IO;
using SimpleCodeGenerator.Data;
using SimpleCodeGenerator.Generators;
namespace SimpleCodeGenerator
{


    class Program
    {
        static void Main()
        {
            string connection =
                "Server=DESKTOP-SPO32LR\\SQLEXPRESS;Database=CODEGENDb;Trusted_Connection=True;";

            string tableName = "Employees";

            var reader = new DbSchemaReader(connection);
            var columns = reader.GetColumns(tableName);

            Directory.CreateDirectory("Output/Entities");
            Directory.CreateDirectory("Output/Repositories");
            Directory.CreateDirectory("Output/StoredProcedures");

            File.WriteAllText(
                $"Output/Entities/{tableName}.cs",
                new EntityGenerator().Generate(tableName, columns));

            File.WriteAllText(
                $"Output/Repositories/{tableName}Repository.cs",
                new RepositoryGenerator().Generate(tableName));

            File.WriteAllText(
                $"Output/StoredProcedures/sp_{tableName}_Insert.sql",
                new StoredProcedureGenerator().GenerateInsert(tableName, columns));
            Console.WriteLine(Directory.GetCurrentDirectory());
            Console.WriteLine("✔ Code Generated Successfully");
        }
    }

}
