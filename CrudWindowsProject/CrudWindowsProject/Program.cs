using BLL.IServices;
using BLL.Services;
using DLL;
using DLL.IRepository;
using DLL.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace CrudWindowsProject
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var services = new ServiceCollection();

            // DbContext
            services.AddDbContext<AppDbContext>();

            // Repository
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            // Services
            services.AddScoped<IProductService, ProductService>();

            // Forms
            services.AddScoped<Products>();

            var serviceProvider = services.BuildServiceProvider();

            // تشغيل الفورم عن طريق DI
            Application.Run(serviceProvider.GetRequiredService<Products>());
        }
    }
}
