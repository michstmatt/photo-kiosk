using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Context;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Windows.Storage.Pickers;
using Windows.UI.Xaml.Media.Imaging;

namespace PhotoKiosk
{
    public class SlideShowManager
    {
        protected string PhotosPath { get; set; }
        protected List<Windows.Storage.StorageFile> Photos;
        protected Random rand;
        public Windows.Storage.StorageFile CurrentPhoto { get; protected set; }

        public SlideShowManager (string path)
        {
            Photos = new List<Windows.Storage.StorageFile> ();
            rand = new Random();
            PhotoPicker();
        }

        public async void PhotoPicker()
        {
            var folderPicker = new Windows.Storage.Pickers.FolderPicker();
            folderPicker.SuggestedStartLocation = Windows.Storage.Pickers.PickerLocationId.Desktop;
            folderPicker.FileTypeFilter.Add("*");

            Windows.Storage.StorageFolder folder = await folderPicker.PickSingleFolderAsync();
            if (folder != null)
            {
                // Application now has read/write access to all contents in the picked folder
                // (including other sub-folder contents)
                Windows.Storage.AccessCache.StorageApplicationPermissions.
                FutureAccessList.AddOrReplace("PickedFolderToken", folder);
                var files = await folder.GetFilesAsync();
                foreach(var file in files)
                {
                    Photos.Add(file);
                }
            }
            else
            {
            }
        }

        public async Task<BitmapImage> GetCurrentImageStream()
        {
            if (CurrentPhoto == null)
            {
                return null;
            }
            var stream = await CurrentPhoto.OpenReadAsync();
            var bitmap = new BitmapImage();
            await bitmap.SetSourceAsync(stream);
            return bitmap;
        }


        public void Next()
        {
            if (Photos == null || Photos?.Count == 0) 
            {
                return;
            }
            var index = rand.Next(0, Photos.Count);
            CurrentPhoto = Photos.ElementAt(index);
        }

    }
}
