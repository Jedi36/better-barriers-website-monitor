using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Media;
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

            SetStatusIndicator("IdleBrush");
        }

        private async void CheckNowButton_Click(object sender, RoutedEventArgs e)
        {
            CheckNowButton.IsEnabled = false;
            CheckNowButton.Content = "Checking...";
            OpenWebsiteButton.IsEnabled = false;
            OpenDataFolderButton.IsEnabled = false;
            ProgressIndicator.Visibility = Visibility.Visible;
            StatusText.Text = "Checking website...";
            SetStatusIndicator("AccentBrush");

            try
            {
                var result = await _monitorService.CheckNowAsync();
                DisplayResult(result);
            }
            finally
            {
                ProgressIndicator.Visibility = Visibility.Collapsed;
                CheckNowButton.Content = "Check Now";
                CheckNowButton.IsEnabled = true;
                OpenWebsiteButton.IsEnabled = true;
                OpenDataFolderButton.IsEnabled = true;
            }
        }

        private void SetStatusIndicator(string brushResourceKey)
        {
            if (TryFindResource(brushResourceKey) is Brush brush)
            {
                StatusIndicatorDot.Fill = brush;
            }
        }

        private void OpenWebsiteButton_Click(object sender, RoutedEventArgs e)
        {
            TryOpenInShell(AppPaths.MonitoredWebsiteUrl, "open the website");
        }

        private void OpenDataFolderButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Directory.CreateDirectory(AppPaths.StorageDirectory);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                StatusText.Text = $"Unable to create the data folder: {ex.Message}";
                return;
            }

            TryOpenInShell(AppPaths.StorageDirectory, "open the data folder");
        }

        private void TryOpenInShell(string target, string actionDescription)
        {
            try
            {
                Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Unable to {actionDescription}: {ex.Message}";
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
                SetStatusIndicator("ErrorBrush");
                return;
            }

            StatusText.Text = "Idle.";
            CharacterCountText.Text = result.CharacterCount.ToString();
            ResultText.Text = result.HasChanges ? "Changes detected." : "No changes detected.";
            SummaryTextBox.Text = result.Summary;
            SetStatusIndicator(result.HasChanges ? "WarningBrush" : "SuccessBrush");
        }
    }
}
