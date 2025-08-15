using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using SequorWinForms.Services;

namespace SequorWinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var services = new ServiceCollection();

            string apiBaseUrl = ConfigurationManager.AppSettings["ApiBaseUrl"]!;

            services.AddHttpClient<IOrdersApiService, OrdersApiService>(client =>
            {
                client.BaseAddress = new Uri(apiBaseUrl);
            });

            services.AddTransient<MainForm>();

            using (var serviceProvider = services.BuildServiceProvider())
            {
                var form = serviceProvider.GetRequiredService<MainForm>();
                Application.Run(form);
            }
        }
    }
}
