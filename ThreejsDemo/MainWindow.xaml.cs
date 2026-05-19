using System.IO;
using System.Windows;
using Microsoft.Web.WebView2.Core;


namespace ThreejsDemo
{
    public partial class MainWindow : Window
    {
        private double _x = 0;
        private double _y = 0;
        private double _z = 0;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await ThreeView.EnsureCoreWebView2Async();

            string threeFolderPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Three"
            );

            ThreeView.CoreWebView2.SetVirtualHostNameToFolderMapping(
                "three.local",
                threeFolderPath,
                CoreWebView2HostResourceAccessKind.Allow
            );

            ThreeView.Source = new Uri("https://three.local/index.html");
        }

        private async void UpdateThreeJs()
        {
            if (ThreeView.CoreWebView2 == null) return;

            string script = $"window.updateRobotPosition({_x}, {_y}, {_z});";
            await ThreeView.CoreWebView2.ExecuteScriptAsync(script);
        }

        private void XPlus_Click(object sender, RoutedEventArgs e)
        {
            _x += 0.2;
            UpdateThreeJs();
        }

        private void XMinus_Click(object sender, RoutedEventArgs e)
        {
            _x -= 0.2;
            UpdateThreeJs();
        }

        private void YPlus_Click(object sender, RoutedEventArgs e)
        {
            _y += 0.2;
            UpdateThreeJs();
        }

        private void YMinus_Click(object sender, RoutedEventArgs e)
        {
            _y -= 0.2;
            UpdateThreeJs();
        }

        private void ZPlus_Click(object sender, RoutedEventArgs e)
        {
            _z += 0.2;
            UpdateThreeJs();
        }

        private void ZMinus_Click(object sender, RoutedEventArgs e)
        {
            _z -= 0.2;
            UpdateThreeJs();
        }

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            _x = 0;
            _y = 0;
            _z = 0;
            UpdateThreeJs();
        }
    }
}