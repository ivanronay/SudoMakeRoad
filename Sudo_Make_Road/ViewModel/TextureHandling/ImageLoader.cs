using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.TextureHandling
{
    public static class ImageLoader
    {
        public static BitmapImage Load(string path)
        {
            try
            {
                var uri = new Uri($"pack://application:,,,/{path}");

                var img = new BitmapImage(uri);
                img.Freeze();
                return img;
            }
            catch { return null; }
        }
    }
}
