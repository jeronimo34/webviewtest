using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;

namespace winformstest
{
    public partial class MainForm : Form
    {
        private Microsoft.Web.WebView2.WinForms.WebView2 webView;

        public MainForm()
        {
            InitializeComponent();
            InitializeWebView();
        }

        private async void InitializeWebView()
        {
            webView = new Microsoft.Web.WebView2.WinForms.WebView2();
            webView.Dock = DockStyle.Fill;
            this.Controls.Add(webView);

            var env = await CoreWebView2Environment.CreateAsync();
            await webView.EnsureCoreWebView2Async(env);

            var exeDir = AppDomain.CurrentDomain.BaseDirectory;
            var indexPath = Path.Combine(exeDir, "index.html");
            if (File.Exists(indexPath))
            {
                webView.CoreWebView2.SetVirtualHostNameToFolderMapping("appassets.local", exeDir, CoreWebView2HostResourceAccessKind.Allow);
                webView.CoreWebView2.WebMessageReceived += (s, e) =>
                {
                    try
                    {
                        var msg = e.TryGetWebMessageAsString();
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
                webView.CoreWebView2.NavigateToString("<html><body><h2>index.html not found</h2></body></html>");
            }
        }
    }
}