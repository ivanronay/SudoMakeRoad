using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Types.Interfaces;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel
{
    public record TextureKey(Type ObjectType, int variant);
    public class TextureProvider
    {
        private int TILE_SIZE;
        private static Dictionary<TextureKey, BitmapSource> _textureCache = new Dictionary<TextureKey, BitmapSource>();
        public TextureProvider(int TILE_SIZE)
        {
            this.TILE_SIZE = TILE_SIZE;
            // Simple textures
            _textureCache.Add(new TextureKey(typeof(void), 0), LoadTexture("Images/SimpleTiles/Fog.png"));
            _textureCache.Add(new TextureKey(typeof(Grass), 0), LoadTexture("Images/SimpleTiles/grass.png"));
            _textureCache.Add(new TextureKey(typeof(City), 0),  LoadTexture("Images/SimpleTiles/city.png"));
            _textureCache.Add(new TextureKey(typeof(Water), 0), LoadTexture("Images/SimpleTiles/water3.png"));
            _textureCache.Add(new TextureKey(typeof(Forest), 0), LoadTexture("Images/SimpleTiles/tree_with_bgr.png"));

            // Road texture depends on connections, which can be thought of as a
            // bitmask of (UP,LEFT,DOWN,RIGHT)
            for (int i = 1; i < 16; i++)
            {
                _textureCache.Add(new TextureKey(typeof(Road), i), LoadTexture($"Images/Roads/road_{i}.png"));
            }
        }
        public BitmapSource GetTexture(IStaticObject obj)
        {
            TextureKey key = obj switch
            {
                Road road => new TextureKey(typeof(Road),(int)road.Connections),
                _ => new TextureKey(obj.GetType(),0)
            };
            return _textureCache.TryGetValue(key, out var img) ? img : _textureCache[new TextureKey(typeof(void),0)];
        }

        public BitmapSource GetTexture(Type type, int variant = 0)
        {
            TextureKey key = new TextureKey(type, variant);
            return _textureCache.TryGetValue(key, out var img) ? img : _textureCache[new TextureKey(typeof(void), 0)];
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
