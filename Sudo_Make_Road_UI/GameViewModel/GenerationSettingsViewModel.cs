using ELTE.ImageDownloader.ViewModel;
using Sudo_Make_Road_UI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road_UI.GameViewModel
{
    internal class GenerationSettingsViewModel : ViewModelBase
    {
        private Dictionary<string, BitmapImage> _textureCache;
        public BitmapImage LogoTexture => _textureCache["Logo"];
        public BitmapImage BackgroundTexture => _textureCache["background"];
        
        
        public GenerationSettingsViewModel()
        {
            _textureCache = new Dictionary<string, BitmapImage>
            {
                {"Logo", ImageLoader.Load("Images/") }
            };
        }
    }
}
