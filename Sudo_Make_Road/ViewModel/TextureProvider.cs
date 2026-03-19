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
        private static Dictionary<(Type,int), BitmapSource> _textureCache = new Dictionary<(Type,int), BitmapSource>();
        private static Dictionary<(Type,int), byte[]> _bakedCache = new Dictionary<(Type,int), byte[]>();
        public TextureProvider(int TILE_SIZE)
        {
            this.TILE_SIZE = TILE_SIZE;
            // Simple textures
            _textureCache.Add((typeof(Grass), 0), LoadTexture("Images/SimpleTiles/grass.png"));
            _textureCache.Add((typeof(City), 0),  LoadTexture("Images/SimpleTiles/city.png"));

            // Road texture depends on connections, which can be thought of as a
            // bitmask of (UP,LEFT,DOWN,RIGHT)
            for(int i = 1; i < 16; i++)
            {
                _textureCache.Add((typeof(Road), i), LoadTexture($"Images/Roads/road_{i}.png"));
            }

            // Baked Cache
            foreach(var key in _textureCache.Keys)
            {
                BitmapSource img = _textureCache[key];
                int stride = img.PixelWidth * 4; // 4 bytes per pixel for Bgra32
                byte[] pixelData = new byte[stride * img.PixelHeight];
                img.CopyPixels(pixelData, stride, 0);
                _bakedCache.Add(key, pixelData);
            }
        }
        public BitmapSource GetTexture(IStaticObject obj)
        {
            return _textureCache.ContainsKey((obj.GetType(),0)) ? _textureCache[(obj.GetType(),0)] : _textureCache[(typeof(Grass),0)];
        }
        public BitmapSource GetTexture(Road road)
        {

            return _textureCache.ContainsKey((typeof(Road),(int)road.Connections)) ? _textureCache[(typeof(Road),(int)road.Connections)] : _textureCache[(typeof(Grass),0)];
        }
        public byte[] GetBakedTexture(IStaticObject obj)
        {
            if(obj is Road road)
            {
                return _bakedCache.ContainsKey((typeof(Road), (int)road.Connections)) ? _bakedCache[(typeof(Road), (int)road.Connections)] : _bakedCache[(typeof(Grass), 0)];
            }
            return _bakedCache.ContainsKey((obj.GetType(),0)) ? _bakedCache[(obj.GetType(),0)] : _bakedCache[(typeof(Grass),0)];
        }
        public byte[] GetBakedTexture(Road road)
        {
            return _bakedCache.ContainsKey((typeof(Road),(int)road.Connections)) ? _bakedCache[(typeof(Road),(int)road.Connections)] : _bakedCache[(typeof(Grass),0)];
        }

        private BitmapSource LoadTexture(string sourcePath)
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
            return new FormatConvertedBitmap(img, PixelFormats.Bgra32, null, 0);
        }
    }
}
