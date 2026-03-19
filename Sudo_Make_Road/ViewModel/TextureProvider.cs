using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Types.Interfaces;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel
{
    public class TextureProvider
    {
        private int TILE_SIZE;
        private static Dictionary<(Type,int), byte[]> _textureCache = new Dictionary<(Type,int), byte[]>();

        public TextureProvider(int TILE_SIZE)
        {
            this.TILE_SIZE = TILE_SIZE;
            // Simple textures
            _textureCache.Add((typeof(Grass), 0), BakeTile("Images/Simple/grass.png"));
            _textureCache.Add((typeof(City), 0), BakeTile("Images/Simple/city.png"));

            // Road texture depends on connections, which can be thought of as a
            // bitmask of (UP,LEFT,DOWN,RIGHT)
            for(int i = 1; i < 16; i++)
            {
                _textureCache.Add((typeof(Road), i), BakeTile($"Images/Roads/road_{i}.png"));
            }
        }
        public static byte[] GetTexture(IStaticObject obj)
        {
            return _textureCache.ContainsKey((obj.GetType(),0)) ? _textureCache[(obj.GetType(),0)] : _textureCache[(typeof(Grass),0)];
        }
        public static byte[] GetTexture(Road road)
        {

            return _textureCache.ContainsKey((typeof(Road),(int)road.Connections)) ? _textureCache[(typeof(Road),(int)road.Connections)] : _textureCache[(typeof(Grass),0)];
        }

        private byte[] BakeTile(string sourcePath)
        {
            // throws file not found exception
            // might load void tile on error in the future
            var uri = new Uri($"pack://application:,,,/{sourcePath}");
            BitmapSource img = new BitmapImage(uri);
            img.Freeze();

            if (img.PixelWidth != TILE_SIZE || img.PixelHeight != TILE_SIZE)
            {
                img = new TransformedBitmap(img, new ScaleTransform((double)TILE_SIZE / img.PixelWidth, (double)TILE_SIZE / img.PixelHeight));
            }


            if (img.Format != PixelFormats.Bgra32)
            {
                img = new FormatConvertedBitmap(img, PixelFormats.Bgra32, null, 0);
            }

            //Length of 1 row of pixels
            //We use Bgr32, which means 4 * 8 bits, where 4 is
            //Blue               (B)
            //Green              (G)
            //Red                (R)
            //Alpha/Transparency (A)
            int stride = TILE_SIZE * 4;
            byte[] pixels = new byte[TILE_SIZE * stride];
            img.CopyPixels(pixels, stride, 0);

            return pixels;
        }
    }
}
