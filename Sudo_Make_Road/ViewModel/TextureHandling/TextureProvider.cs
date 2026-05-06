using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;
using Sudo_Make_Road.ViewModel.ToolRelated.Tools;
using System.Collections.Concurrent;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.TextureHandling
{
    public record TextureKey(Type ObjectType, int variant);
    public class TextureProvider
    {
        private ConcurrentDictionary<TextureKey, BitmapSource> _textureCache = new ConcurrentDictionary<TextureKey, BitmapSource>();
        public TextureProvider()
        {
            _textureCache.Clear();
            Vector<int> textureSize = new(32, 32);
            // Simple textures
            _textureCache.TryAdd(new TextureKey(typeof(void), 0), LoadTexture("Assets/Images/SimpleTiles/Fog.png"));
            _textureCache.TryAdd(new TextureKey(typeof(Grass), 0), LoadTexture("Assets/Images/SimpleTiles/grass.png"));
            _textureCache.TryAdd(new TextureKey(typeof(City), 0), LoadTexture("Assets/Images/SimpleTiles/cities.png", textureSize * 4 * 4));
            _textureCache.TryAdd(new TextureKey(typeof(Water), 0), LoadTexture("Assets/Images/SimpleTiles/water3.png"));

            _textureCache.TryAdd(new TextureKey(typeof(Bridge), 10 * (int)BridgeType.WEAK_SHORT + (int)Orientation.HORIZONTAL), LoadTexture("Assets/Images/Bridges/bridge_weak_short.png"));
            _textureCache.TryAdd(new TextureKey(typeof(Bridge), 10 * (int)BridgeType.STRONG_SHORT + (int)Orientation.HORIZONTAL), LoadTexture("Assets/Images/Bridges/bridge_strong_short.png"));
            _textureCache.TryAdd(new TextureKey(typeof(Bridge), 10 * (int)BridgeType.STRONG_LONG + (int)Orientation.HORIZONTAL), LoadTexture("Assets/Images/Bridges/bridge_strong_long.png"));
            _textureCache.TryAdd(new TextureKey(typeof(Bridge), 10 * (int)BridgeType.WEAK_SHORT + (int)Orientation.VERTICAL), LoadTexture("Assets/Images/Bridges/bridge_weak_short_vertical.png"));
            _textureCache.TryAdd(new TextureKey(typeof(Bridge), 10 * (int)BridgeType.STRONG_SHORT + (int)Orientation.VERTICAL), LoadTexture("Assets/Images/Bridges/bridge_strong_short_vertical.png"));
            _textureCache.TryAdd(new TextureKey(typeof(Bridge), 10 * (int)BridgeType.STRONG_LONG + (int)Orientation.VERTICAL), LoadTexture("Assets/Images/Bridges/bridge_strong_long_vertical.png"));
            _textureCache.TryAdd(new TextureKey(typeof(Station), 0), LoadTexture("Assets/Images/Structures/Station.png"));
            _textureCache.TryAdd(new TextureKey(typeof(Garage), 0), LoadTexture("Assets/Images/Structures/Garage.png"));
            _textureCache.TryAdd(new TextureKey(typeof(Bakery), 0), LoadTexture("Assets/Images/Structures/Bakery2.png", textureSize * 4 * 4));
            _textureCache.TryAdd(new TextureKey(typeof(Farm), 0), LoadTexture("Assets/Images/Structures/Farm.jpg", textureSize * 4 * 4));
            _textureCache.TryAdd(new TextureKey(typeof(Mine), 0), LoadTexture("Assets/Images/Structures/Mine.png", textureSize * 4 * 4));
            _textureCache.TryAdd(new TextureKey(typeof(IronSmelter), 0), LoadTexture("Assets/Images/Structures/IronSmelter.png", textureSize * 4 * 4));
            _textureCache.TryAdd(new TextureKey(typeof(RailFactory), 0), LoadTexture("Assets/Images/Structures/RailFactory.png", textureSize * 4 * 4));
            _textureCache.TryAdd(new TextureKey(typeof(Bus), 0), LoadTexture("Assets/Images/Vehicles/bus.png"));
            _textureCache.TryAdd(new TextureKey(typeof(MetallurgyTruck), 0), LoadTexture("Assets/Images/Vehicles/truck.png"));
            _textureCache.TryAdd(new TextureKey(typeof(RemoveTool), 0), LoadTexture("Assets/Images/Nontiles/discard.png"));
            _textureCache.TryAdd(new TextureKey(typeof(RoadDrawingTool), 0), LoadTexture("Assets/Images/Nontiles/EditWithGrass.png"));
            _textureCache.TryAdd(new TextureKey(typeof(SmartBridgeTool), 0), LoadTexture("Assets/Images/Nontiles/EditWithWater.png"));
            _textureCache.TryAdd(new TextureKey(typeof(SmartPathTool), 0), LoadTexture("Assets/Images/Nontiles/EditSmart.png"));
            _textureCache.TryAdd(new TextureKey(typeof(TrafficLightJunction), 0), LoadTexture("Assets/Images/Nontiles/TrafficLightIcon.png"));

            // Additional flowers
            _textureCache.TryAdd(new TextureKey(typeof(Grass), 1), LoadTexture("Assets/Images/Nontiles/Flowers/Flower_Orange.png"));
            _textureCache.TryAdd(new TextureKey(typeof(Grass), 2), LoadTexture("Assets/Images/Nontiles/Flowers/Flower_Red.png"));
            _textureCache.TryAdd(new TextureKey(typeof(Grass), 3), LoadTexture("Assets/Images/Nontiles/Flowers/Flower_Yellow.png"));
            _textureCache.TryAdd(new TextureKey(typeof(Grass), 4), LoadTexture("Assets/Images/Nontiles/Flowers/Flower_White.png"));

            // Road texture depends on connections, which can be thought of as a
            // bitmask of (UP,LEFT,DOWN,RIGHT)
            for (int i = 1; i < 16; i++)
            {
                _textureCache.TryAdd(new TextureKey(typeof(Road), i), LoadTexture($"Assets/Images/Roads/road_{i}.png"));
            }
        }
        public BitmapSource GetTexture(IStaticObject obj)
        {
            TextureKey key = obj switch
            {
                Road road => new TextureKey(typeof(Road), (int)road.Connections),
                Bridge bridge => new TextureKey(typeof(Bridge),
                    bridge.BridgeType switch
                    {
                        BridgeType.WEAK_SHORT => 0 + (bridge.Orientation == Orientation.VERTICAL ? 1 : 0),
                        BridgeType.STRONG_SHORT => 10 + (bridge.Orientation == Orientation.VERTICAL ? 1 : 0),
                        BridgeType.STRONG_LONG => 20 + (bridge.Orientation == Orientation.VERTICAL ? 1 : 0),
                        _ => 0
                    }),
                Forest forest => new TextureKey(typeof(Forest), forest.NumberOfTrees),
                _ => new TextureKey(obj.GetType(), 0)
            };
            return _textureCache.TryGetValue(key, out var img) ? img : _textureCache[new TextureKey(typeof(void), 0)];
        }

        public BitmapSource GetTexture(Type type, int variant = 0)
        {
            TextureKey key = new TextureKey(type, variant);
            return _textureCache.TryGetValue(key, out var img) ? img : _textureCache[new TextureKey(typeof(void), 0)];
        }

        public BitmapSource LoadTexture(string sourcePath)
        {
            // throws file not found exception
            // might load void tile on error in the future
            int textureSize = 32;
            var uri = new Uri($"pack://application:,,,/{sourcePath}");

            var img = new BitmapImage();
            img.BeginInit();
            img.UriSource = uri;
            img.CacheOption = BitmapCacheOption.OnLoad; // Crucial for freezing

            // This tells WPF to do a HIGH-QUALITY resize directly while reading the file!
            img.DecodePixelWidth = textureSize;
            img.DecodePixelHeight = textureSize;

            img.EndInit();
            img.Freeze();

            BitmapSource finalImg = img;

            // Convert format if necessary
            if (finalImg.Format != PixelFormats.Bgra32)
            {
                finalImg = new FormatConvertedBitmap(finalImg, PixelFormats.Bgra32, null, 0);
                finalImg.Freeze();
            }

            return finalImg;
        }
        public BitmapSource LoadTexture(string sourcePath, Vector<int> textureSize)
        {
            var uri = new Uri($"pack://application:,,,/{sourcePath}");

            var img = new BitmapImage();
            img.BeginInit();
            img.UriSource = uri;
            img.CacheOption = BitmapCacheOption.OnLoad; // Crucial for freezing

            // This tells WPF to do a HIGH-QUALITY resize directly while reading the file!
            img.DecodePixelWidth = textureSize.x;
            img.DecodePixelHeight = textureSize.y;

            img.EndInit();
            img.Freeze();

            BitmapSource finalImg = img;

            // Convert format if necessary
            if (finalImg.Format != PixelFormats.Bgra32)
            {
                finalImg = new FormatConvertedBitmap(finalImg, PixelFormats.Bgra32, null, 0);
                finalImg.Freeze();
            }

            return finalImg;
        }


    }
}
