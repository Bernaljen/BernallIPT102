using System.Configuration;
using System.Data;
using System.Windows;
using Framework.Data;
using Framework.Repositories;
using Framework.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RentRoomManagement.ViewModels;
using RentRoomManagement.Views;

namespace RentRoomManagement
{
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();

            ConfigureServices(services);

            ServiceProvider = services.BuildServiceProvider();

            var mainWindow =
                ServiceProvider.GetRequiredService<MainWindow>();

            mainWindow.DataContext =
                ServiceProvider.GetRequiredService<MainViewModel>();

            mainWindow.Show();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();

            services.AddSingleton<IConfiguration>(configuration);

            services.AddSingleton<AppDbContext>();

            services.AddSingleton<ICustomerRepository, CustomerRepository>();

            services.AddSingleton<ICustomerService, CustomerService>();

            services.AddSingleton<MainViewModel>();

            services.AddSingleton<MainWindow>();
        }
    }
}