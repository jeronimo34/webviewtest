using System.Text;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using System.Threading.Tasks;

namespace webviewtest
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void WebView_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Ensure environment is created
                var env = await CoreWebView2Environment.CreateAsync();
                var webView = (WebView2?)this.FindName("WebView");
                if (webView is null)
                {
                    MessageBox.Show("WebView control not found in XAML.");
                    return;
                }

                await webView.EnsureCoreWebView2Async(env);

                // Load local index.html from application directory
                var exeDir = AppDomain.CurrentDomain.BaseDirectory;
                var indexPath = System.IO.Path.Combine(exeDir, "index.html");
                if (System.IO.File.Exists(indexPath))
                {
                    webView.CoreWebView2.SetVirtualHostNameToFolderMapping(
                        "appassets.local", exeDir, CoreWebView2HostResourceAccessKind.Allow);
                    webView.CoreWebView2.WebMessageReceived += (s, ev) =>
                    {
                        try
                        {
                            var msg = ev.TryGetWebMessageAsString();
                            if (msg == "ping")
                            {
                                var ts = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                webView.CoreWebView2.PostWebMessageAsString($"pong {ts}");
                            }
                        }
                        catch { }
                    };
                    webView.CoreWebView2.Navigate("https://appassets.local/index.html");
                }
                else
                {
                    // show simple HTML when file missing
                    webView.CoreWebView2.NavigateToString($"<html><body><h2>index.html not found</h2><p>Expected at: {indexPath}</p></body></html>");
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"WebView2 initialization failed: {ex.Message}");
            }
        }
    }
}