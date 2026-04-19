using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;


namespace PhotoKiosk
{
    public class ConfigManager
    {
        public readonly string ImageDirectory;
        public readonly Uri WebPage;
        public readonly List<Uri> AllowedWebPages;
        public readonly TimeSpan SlideShowInterval;
        public readonly TimeSpan WebpageTimeout;

        public ConfigManager()
        {
            ImageDirectory = Windows.Storage.StorageLibrary.GetLibraryAsync(Windows.Storage.KnownLibraryId.Pictures).AsTask().Result.Folders[0].Path;
            WebPage = new Uri("");
            AllowedWebPages = new List<Uri>
            {
                new Uri("")
            };
            SlideShowInterval = TimeSpan.FromSeconds(6);
            WebpageTimeout = TimeSpan.FromSeconds(10);
        }

    }
}
