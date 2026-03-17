using Entities;
using Microsoft.EntityFrameworkCore;

namespace DLL
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer(
            "Server=DESKTOP-SPO32LR\\SQLEXPRESS;Database=ModernCrudDb;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }
}
