using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Types.Interfaces;
using Sudo_Make_Road.Model.Vehicles;
using Sudo_Make_Road_UUI.Model.Structures;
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
            _textureCache.Add(new TextureKey(typeof(Grass), 0), LoadTexture("Images/SimpleTiles/Grass-1.png"));
            _textureCache.Add(new TextureKey(typeof(City), 0),  LoadTexture("Images/SimpleTiles/city.png"));
            _textureCache.Add(new TextureKey(typeof(Water), 0), LoadTexture("Images/SimpleTiles/water3.png"));
            _textureCache.Add(new TextureKey(typeof(Forest), 0), LoadTexture("Images/SimpleTiles/tree_with_bgr.png"));

            _textureCache.Add(new TextureKey(typeof(Bridge), 0), LoadTexture("Images/Bridges/bridge_weak_short.png"));
            _textureCache.Add(new TextureKey(typeof(Bridge), 10), LoadTexture("Images/Bridges/bridge_strong_short.png"));
            _textureCache.Add(new TextureKey(typeof(Bridge), 20), LoadTexture("Images/Bridges/bridge_strong_long.png"));
            _textureCache.Add(new TextureKey(typeof(Bridge), 1),  LoadTexture("Images/Bridges/bridge_weak_short_vertical.png"));
            _textureCache.Add(new TextureKey(typeof(Bridge), 11), LoadTexture("Images/Bridges/bridge_strong_short_vertical.png"));
            _textureCache.Add(new TextureKey(typeof(Bridge), 21), LoadTexture("Images/Bridges/bridge_strong_long_vertical.png"));

            _textureCache.Add(new TextureKey(typeof(Station),0), LoadTexture("Images/Structures/Station.jpg"));
            _textureCache.Add(new TextureKey(typeof(Bakery),0), LoadTexture("Images/Structures/Bakery.jpg"));
            _textureCache.Add(new TextureKey(typeof(Farm),0), LoadTexture("Images/Structures/Farm.jpg"));
            _textureCache.Add(new TextureKey(typeof(Bus), 0), LoadTexture("Images/Vehicles/bus.png"));
            _textureCache.Add(new TextureKey(typeof(Truck), 0), LoadTexture("Images/Vehicles/truck.png"));

            // Road texture depends on connections, which can be thought of as a
            // bitmask of (UP,LEFT,DOWN,RIGHT)
            for (int i = 1; i < 16; i++)
            {
                _textureCache.Add(new TextureKey(typeof(Road), i), LoadTexture($"Images/Roads/road-{i}.png"));
            }
        }
        public BitmapSource GetTexture(IStaticObject obj)
        {
            TextureKey key = obj switch
            {
                Road road => new TextureKey(typeof(Road),(int)road.Connections),
                Bridge bridge => new TextureKey(typeof(Bridge),
                    bridge.BridgeType switch
                    {
                        BridgeType.WEAK_SHORT => 0 + (bridge.Orientation == Orientation.VERTICAL ? 1 : 0),
                        BridgeType.STRONG_SHORT => 10 + (bridge.Orientation == Orientation.VERTICAL ? 1 : 0),
                        BridgeType.STRONG_LONG => 20 + (bridge.Orientation == Orientation.VERTICAL ? 1 : 0),
                        _ => 0
                    }),
                _ => new TextureKey(obj.GetType(),0)
            };
            return _textureCache.TryGetValue(key, out var img) ? img : _textureCache[new TextureKey(typeof(void),0)];
        }

        public BitmapSource GetTexture(Type type, int variant = 0)
        {
            TextureKey key = new TextureKey(type, variant);
            return _textureCache.TryGetValue(key, out var img) ? img : _textureCache[new TextureKey(typeof(void), 0)];
        }

        private BitmapSource LoadTexture(string sourcePath, Rotation rotation = Rotation.Rotate0)
        {
            // throws file not found exception
            // might load void tile on error in the future
            var uri = new Uri($"pack://application:,,,/{sourcePath}");
            var image = new BitmapImage(uri);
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
            return new FormatConvertedBitmap(img, PixelFormats.Bgra32, null, 0);
        }
    }
}
