using System;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Web.WebView2.Core;
using Microsoft.Win32;

namespace LiftCutStudio
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            string appData = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "LiftCutStudio"
            );
            string wwwroot = Path.Combine(appData, "wwwroot");
            Directory.CreateDirectory(wwwroot);

            // Extract embedded index.html so LiftCutStudio.exe runs anywhere as a single file
            string indexPath = Path.Combine(wwwroot, "index.html");
            using (Stream? res = typeof(MainWindow).Assembly.GetManifestResourceStream("LiftCutStudio.index.html"))
            {
                if (res != null)
                {
                    using FileStream fs = File.Create(indexPath);
                    res.CopyTo(fs);
                }
            }

            var env = await CoreWebView2Environment.CreateAsync(null, Path.Combine(appData, "WebView2Data"));
            await WebView.EnsureCoreWebView2Async(env);

            // Map local wwwroot to virtual HTTPS origin so ESM + ONNX/WASM run at full 60fps
            WebView.CoreWebView2.SetVirtualHostNameToFolderMapping(
                "liftcut.local",
                wwwroot,
                CoreWebView2HostResourceAccessKind.Allow
            );

            WebView.CoreWebView2.WebMessageReceived += CoreWebView2_WebMessageReceived;
            WebView.CoreWebView2.Navigate("https://liftcut.local/index.html");
        }

        private void CoreWebView2_WebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            try
            {
                string raw = e.TryGetWebMessageAsString();
                using JsonDocument doc = JsonDocument.Parse(raw);
                string action = doc.RootElement.GetProperty("action").GetString() ?? "";

                if (action == "copyPng")
                {
                    string base64 = doc.RootElement.GetProperty("base64").GetString() ?? "";
                    byte[] pngBytes = Convert.FromBase64String(base64);
                    CopyTransparentPngToClipboard(pngBytes);
                }
                else if (action == "savePng")
                {
                    string base64 = doc.RootElement.GetProperty("base64").GetString() ?? "";
                    string filename = doc.RootElement.GetProperty("filename").GetString() ?? "liftcut-sticker.png";
                    byte[] pngBytes = Convert.FromBase64String(base64);

                    var dlg = new SaveFileDialog
                    {
                        FileName = filename,
                        Filter = "PNG Transparent Image (*.png)|*.png",
                        DefaultExt = ".png"
                    };

                    if (dlg.ShowDialog() == true)
                    {
                        File.WriteAllBytes(dlg.FileName, pngBytes);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Bridge Error: " + ex.Message);
            }
        }

        /// <summary>
        /// Places both raw "PNG" stream (preserving alpha transparency for Photoshop/Zalo/Figma)
        /// and BitmapSource onto the Windows Clipboard simultaneously.
        /// </summary>
        private static void CopyTransparentPngToClipboard(byte[] pngBytes)
        {
            var dataObject = new DataObject();
            var pngStream = new MemoryStream(pngBytes);
            dataObject.SetData("PNG", pngStream, false);

            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.StreamSource = new MemoryStream(pngBytes);
            bitmap.EndInit();
            bitmap.Freeze();
            dataObject.SetImage(bitmap);

            Clipboard.SetDataObject(dataObject, true);
        }
    }
}
