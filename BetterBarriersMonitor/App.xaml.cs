using System.Net.Http;
using System.Windows;
using BetterBarriersMonitor.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BetterBarriersMonitor
{
    /// <summary>
    /// Interaction logic for App.xaml. Wires up dependency injection and starts the main window.
    /// </summary>
    public partial class App : Application
    {
        private ServiceProvider? _serviceProvider;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();
            ConfigureServices(services);
            _serviceProvider = services.BuildServiceProvider();

            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _serviceProvider?.Dispose();
            base.OnExit(e);
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton(_ => new HttpClient { Timeout = TimeSpan.FromSeconds(15) });
            services.AddSingleton<IWebsiteDownloader, WebsiteDownloader>();
            services.AddSingleton<IHtmlTextExtractor, HtmlTextExtractor>();
            services.AddSingleton<IChangeDetector, ChangeDetector>();
            services.AddSingleton<IFileStorageService, FileStorageService>();
            services.AddSingleton<INotificationService, NotificationService>();
            services.AddSingleton<IWebsiteMonitorService, WebsiteMonitorService>();
            services.AddTransient<MainWindow>();
        }
    }
}
