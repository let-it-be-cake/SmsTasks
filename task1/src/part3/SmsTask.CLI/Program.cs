using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using SmsTask.CLI.Data;
using SmsTask.CLI.Services.Abstractions;
using SmsTask.CLI.Services.Implementations;
using SmsTask.CLI.Services.Repository;
using Serilog;

namespace SmsTask.CLI
{
    public static class Program
    {
        private static IConfiguration LoadConfiguration()
        {
            return new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
        }

        private static void ConfigureLogging()
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.Console()
                .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
                .CreateLogger();
        }

        private static IServiceProvider ConfigureServices(IConfiguration configuration)
        {
            var services = new ServiceCollection();

            services.AddSingleton(configuration);
            services.AddSingleton(Log.Logger);

            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseNpgsql(
                    configuration.GetConnectionString("Postgres"));
            });

            services.AddScoped<IMenuService, MenuService>();
            services.AddScoped<IRestaurantRepository, RestaurantRepository>();
            services.AddSingleton<App>();

            return services.BuildServiceProvider();
        }

        private static async Task RunAppAsync(this IServiceProvider serviceProvider)
        {
            var app = serviceProvider.GetRequiredService<App>();
            await app.StartAsync();
        }

        public static async Task Main(string[] args)
        {
            var configuration = LoadConfiguration();
            ConfigureLogging();

            try
            {
                var serviceProvider = ConfigureServices(configuration);
                await serviceProvider.RunAppAsync();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Приложение завершилось с ошибкой");
            }
            finally
            {
                await Log.CloseAndFlushAsync();
            }
        }
    }
}
