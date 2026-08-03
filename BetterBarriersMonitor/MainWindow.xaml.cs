using System.IO;
using System.Windows;
using BetterBarriersMonitor.Helpers;
using BetterBarriersMonitor.Models;
using BetterBarriersMonitor.Services;

namespace BetterBarriersMonitor
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml. Handles only the user interface: it triggers a
    /// monitoring check through <see cref="IWebsiteMonitorService"/> and displays the result.
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly IWebsiteMonitorService _monitorService;

        public MainWindow(IWebsiteMonitorService monitorService)
        {
            InitializeComponent();
            _monitorService = monitorService;
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            if (File.Exists(AppPaths.WebsiteTextFile))
            {
                var characterCount = new FileInfo(AppPaths.WebsiteTextFile).Length;
                StatusText.Text = "Idle. Previous check data found.";
                CharacterCountText.Text = characterCount.ToString();
                ResultText.Text = "Click \"Check Now\" to check for changes since the last run.";
            }
            else
            {
                StatusText.Text = "Idle. No previous data found.";
                ResultText.Text = "Click \"Check Now\" to perform the first check.";
            }
        }

        private async void CheckNowButton_Click(object sender, RoutedEventArgs e)
        {
            CheckNowButton.IsEnabled = false;
            ProgressIndicator.Visibility = Visibility.Visible;
            StatusText.Text = "Checking website...";

            try
            {
                var result = await _monitorService.CheckNowAsync();
                DisplayResult(result);
            }
            finally
            {
                ProgressIndicator.Visibility = Visibility.Collapsed;
                CheckNowButton.IsEnabled = true;
            }
        }

        private void DisplayResult(MonitorCheckResult result)
        {
            LastCheckText.Text = result.Timestamp.ToString("yyyy-MM-dd HH:mm:ss");

            if (!result.Success)
            {
                StatusText.Text = "Check failed.";
                ResultText.Text = result.ErrorMessage ?? "An unknown error occurred.";
                SummaryTextBox.Text = result.ErrorMessage ?? string.Empty;
                return;
            }

            StatusText.Text = "Idle.";
            CharacterCountText.Text = result.CharacterCount.ToString();
            ResultText.Text = result.HasChanges ? "Changes detected." : "No changes detected.";
            SummaryTextBox.Text = result.Summary;
        }
    }
}
