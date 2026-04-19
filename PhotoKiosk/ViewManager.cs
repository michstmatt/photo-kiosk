using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Windows.Services.Store;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Media.Imaging;

namespace PhotoKiosk
{
    public enum ViewState
    {
        Photo,
        Web,
        Sleep
    }
    public class ViewManager
    {
        public ViewState State { get; private set; }
        protected SlideShowManager SlideShowManager { get; private set; }
        protected WebManager WebManager { get; private set; }
        private ConfigManager ConfigManager;
        protected DispatcherTimer Timer;
        protected Action ViewCallback;
        public async Task<BitmapImage> GetCurrentImage() => await SlideShowManager.GetCurrentImageStream();
        public ViewManager(Action callBack)
        {
            ConfigManager = new ConfigManager();
            SlideShowManager = new SlideShowManager(ConfigManager.ImageDirectory);
            WebManager = new WebManager(ConfigManager.WebPage, ConfigManager.AllowedWebPages);
            Timer = new DispatcherTimer();
            Timer.Tick += Timer_Tick;
            ViewCallback = callBack;
        }
        private void ResetTimer()
        {
            Timer.Stop();
            Timer.Start();
        }

        private void Timer_Tick(object sender, object e)
        {
            // webpage timeout
            if (State == ViewState.Web)
            {
                UpdateState(ViewState.Photo);
            }

            // slideshow increment
            if (State == ViewState.Photo)
            {
                SlideShowManager.Next();
                UpdateState(ViewState.Photo);
                ResetTimer();
            }
        }

        public void UpdateState(ViewState state)
        {
            State = state;
            if (state == ViewState.Photo)
            {
                Timer.Interval = ConfigManager.SlideShowInterval;
            }
            else if (state == ViewState.Web) 
            {
                Timer.Interval = ConfigManager.WebpageTimeout;
            }

            ViewCallback();
            ResetTimer();
        }

        public Uri GetWebPage()
        {
            return ConfigManager.WebPage;
        }
        public bool onWebChange(string uri)
        {
            var (ok, dest) = WebManager.OnWebPageSourceChange(new Uri(uri));
            return ok;
        }

        public void onScreenTapped()
        {
            Timer.Stop();
            if (State == ViewState.Photo)
            {
                UpdateState(ViewState.Web);
            }

            if (State == ViewState.Web)
            {
                ResetTimer();
            }
        }
    }
}
