using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Media.Imaging;
using Windows.UI.Xaml.Navigation;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409

namespace PhotoKiosk
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        protected ViewManager ViewManager;

        public MainPage()
        {
            this.InitializeComponent();
            ViewManager = new ViewManager(this.UpdateView);
            photoView.Tapped += (s, e) => ViewManager.onScreenTapped();

            webView.NavigationStarting += WebView_NavigationStarting;
            webView.Source = ViewManager.GetWebPage();
            webView.Tapped += (s,e) => ViewManager.onScreenTapped();

            ViewManager.UpdateState(ViewState.Photo);
        }


        private void WebView_NavigationStarting(Microsoft.UI.Xaml.Controls.WebView2 sender, Microsoft.Web.WebView2.Core.CoreWebView2NavigationStartingEventArgs args)
        {
            return;
            bool ok = ViewManager.onWebChange(args.Uri);
            if (ok == false)
                args.Cancel = true;
        }

        private async void UpdateView()
        {
            if (ViewManager.State == ViewState.Web)
            {
                webView.Visibility = Visibility.Visible;
                photoView.Visibility = Visibility.Collapsed;
                photoView.IsTapEnabled = false;
            }
            else if (ViewManager.State == ViewState.Photo)
            {
                webView.Visibility = Visibility.Collapsed;
                photoView.Visibility = Visibility.Visible;
                photoView.IsTapEnabled = true;
                var image = await ViewManager.GetCurrentImage();
                photoView.Source = image;
            }
        }
    }
}
