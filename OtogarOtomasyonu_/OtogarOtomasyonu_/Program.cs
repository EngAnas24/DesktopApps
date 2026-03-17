using BLL.IServices;
using BLL.Services;
using DAL.IRepository;
using DAL.Repository;
using Microsoft.Extensions.DependencyInjection;
using OtobusOtomasyonu_;
using System;
using System.Windows.Forms;

namespace OtogarOtomasyonu_
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var services = new ServiceCollection();

            string connectionString =
                @"Server=DESKTOP-SPO32LR\SQLEXPRESS;Database=OtogarOtomasyonuDB;Trusted_Connection=True;";

            // ---------- Repositories ----------
            services.AddScoped<IKullaniciRepository>(sp => new KullaniciRepository(connectionString));
            services.AddScoped<IAdminRepository>(sp => new AdminRepository(connectionString));
            services.AddScoped<IFirmaRepository>(sp => new FirmaRepository(connectionString));
            services.AddScoped<IOtobusRepository>(sp => new OtobusRepository(connectionString));
            services.AddScoped<ISehirRepository>(sp => new SehirRepository(connectionString));
            services.AddScoped<IGuzergahRepository>(sp => new GuzergahRepository(connectionString));
            services.AddScoped<ISeferRepository>(sp => new SeferRepository(connectionString));

            // ---------- Services ----------
            services.AddScoped<KullaniciService>();
            services.AddScoped<AdminService>();
            services.AddScoped<FirmaService>();
            services.AddScoped<OtobusService>();
            services.AddScoped<SehirService>();
            services.AddScoped<GuzergahService>();
            services.AddScoped<ISeferService, SeferService>();

            // ---------- Forms ----------
            services.AddTransient<AnaSayfaFormu>();
            services.AddTransient<AdminSeferYonetimiFormu>();
            var serviceProvider = services.BuildServiceProvider();

            var kullanciService = serviceProvider.GetRequiredService<KullaniciService>();
            var AdminService = serviceProvider.GetRequiredService<AdminService>();
            var FirmaService = serviceProvider.GetRequiredService<FirmaService>();

            var seferService = serviceProvider.GetRequiredService<ISeferService>();

            //            Application.Run(new AdminSeferYonetimiFormu(1, seferService));
            Application.Run(new AnaSayfaFormu(seferService,kullanciService,
                AdminService,FirmaService));

        }
    }
}
