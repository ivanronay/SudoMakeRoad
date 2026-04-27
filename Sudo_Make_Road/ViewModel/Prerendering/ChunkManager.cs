#region Referances
// ConcurrentHashSet source referance
// https://stackoverflow.com/questions/18922985/concurrent-hashsett-in-net-framework
#endregion
using BlahBlah.Utilities; // CODE FROM BlahBlah, A CONCURRENT HASHSET IMPLEMENTATION ()
using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;
using Sudo_Make_Road.ViewModel.TextureHandling;
using Sudo_Make_Road.ViewModel.ViewModels;
using System.Collections.Concurrent; // IMPORTANT. WHIS NEEDED TO BE ASYNC
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.TextFormatting;

namespace Sudo_Make_Road.ViewModel.Prerendering
{
    public class ChunkLayers
    {
        public ImageSource? StaticLayer { get; set; } = null;
        public ImageSource? PlaceableLayer { get; set; } = null;
        public ImageSource? FoliageLayer { get; set; } = null;
    }
    public class ChunkManager
    {
        private GameModel _model;
        private GameViewModel _gameVM;
        public ConcurrentDictionary<Vector<int>, ChunkLayers> Chunks { get; private set; }
        public ConcurrentHashSet<Vector<int>> DirtyPlaceable { get; private set; }
        public ConcurrentHashSet<Vector<int>> DirtyFoilage { get; private set; }

        // Tracks chunks that are CURRENTLY being baked so we don't enqueue them 100 times.
        private ConcurrentDictionary<Vector<int>, byte> _pendingChunks;
        private ConcurrentQueue<Vector<int>> _bakeQueue;

        // Use an integer for atomic locking (0 = idle, 1 = baking)
        private int _isBaking;
        public ChunkManager(GameModel _model, GameViewModel _gameVM)
        {
            this._model = _model;
            this._gameVM = _gameVM;
            Chunks = new ConcurrentDictionary<Vector<int>, ChunkLayers>();
            DirtyPlaceable = new ConcurrentHashSet<Vector<int>>();
            DirtyFoilage = new ConcurrentHashSet<Vector<int>>();
            _pendingChunks = new ConcurrentDictionary<Vector<int>, byte>();
            _bakeQueue = new ConcurrentQueue<Vector<int>>();
            _isBaking = 0;
        }
        public void UpdateVisibleChunks(int firstChunkX, int firstChunkY, int lastChunkX, int lastChunkY)
        {
            if (_model == null || _model.Map == null) return;
            int buffer = 2;
            int startX = Math.Max(0, firstChunkX - buffer);
            int startY = Math.Max(0, firstChunkY - buffer);
            int endX = Math.Min(_model.Map.Width / MapViewModel.CHUNK_SIZE_TILES, lastChunkX + buffer);
            int endY = Math.Min(_model.Map.Width / MapViewModel.CHUNK_SIZE_TILES, lastChunkY + buffer);

            for (int x = startX; x <= endX; x++)
            {
                for (int y = startY; y <= endY; y++)
                {
                    Vector<int> pos = new Vector<int>(x, y);

                    // ATOMIC CHECK:
                    // 1. Is it already baked? 
                    // 2. Is it already waiting in the queue?
                    if (!Chunks.ContainsKey(pos) && _pendingChunks.TryAdd(pos, 0))
                    {
                        _bakeQueue.Enqueue(pos);
                    }
                }
            }
            // Use Interlocked to ensure only ONE background task is ever running.
            if (System.Threading.Interlocked.CompareExchange(ref _isBaking, 1, 0) == 0)
            {
                Task.Run(ProcessBakeQueueAsync);
            }
        }
        private async Task ProcessBakeQueueAsync()
        {
            try
            {
                // Process only one chunk at a time (maybe UI wont lagg that much)
                while (_bakeQueue.TryDequeue(out Vector<int> pos))
                {
                    try
                    {
                        if (!Chunks.ContainsKey(pos))
                        {
                            DirtyPlaceable.TryRemove(pos);
                            DirtyFoilage.TryRemove(pos);
                            var newLayers = new ChunkLayers
                            {
                                PlaceableLayer = BakePlaceableLayer(pos.x, pos.y),
                                StaticLayer = BakeStaticLayer(pos.x, pos.y),
                                FoliageLayer = BakeFoliageLayer(pos.x, pos.y)
                            };
                            Chunks[pos] = newLayers;
                        }
                        else
                        {
                            var existingLayers = Chunks[pos];
                            if (DirtyPlaceable.Contains(pos))
                            {
                                // Rebake the chunk that was changed
                                existingLayers.PlaceableLayer = BakePlaceableLayer(pos.x, pos.y);
                                // Remove the chunk from diries
                                DirtyPlaceable.TryRemove(pos);
                            }
                            if (DirtyFoilage.Contains(pos))
                            {
                                // Rebake the chunk that was changed
                                existingLayers.FoliageLayer = BakeFoliageLayer(pos.x, pos.y);
                                // Remove the chunk from diries
                                DirtyFoilage.TryRemove(pos);
                            }
                        }
                        _pendingChunks.TryRemove(pos, out _);

                        // Give a litle breathing time to the UI
                        //await Task.Delay(2);
                        await Task.Yield();
                    }
                    catch (System.Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Bake Error: {ex.Message}");
                    }
                }
            }
            finally
            {
                //basically a Mutex lock/unlock from C++
                System.Threading.Interlocked.Exchange(ref _isBaking, 0);
            }
        }

        private ImageSource BakeStaticLayer(int chunkX, int chunkY)
        {
            if (_model == null || _model.Map == null) throw new ArgumentException("model or map was null in BakeStaticLayer");
            int resolution = 32;
            int imageSizeInPixels = MapViewModel.CHUNK_SIZE_TILES * resolution;
            //Creates blank image (96 is standard Windows DPI, Pbgra32 is fastest rendering format)
            RenderTargetBitmap chunkImg = new RenderTargetBitmap(imageSizeInPixels, imageSizeInPixels, 96, 96, PixelFormats.Pbgra32);
            DrawingVisual visual = new DrawingVisual();

            //Load the texture here, not 1000x1000 times, so we save some ram and cpu.
            BitmapSource grassTexture = _gameVM.TextureProvider.GetTexture(typeof(Grass));
            BitmapSource waterTexture = _gameVM.TextureProvider.GetTexture(typeof(Water));

            using (DrawingContext dc = visual.RenderOpen())
            {
                // Draw water, then all the other tiles become grass
                for (int y = 0; y < MapViewModel.CHUNK_SIZE_TILES; y++)
                {
                    for (int x = 0; x < MapViewModel.CHUNK_SIZE_TILES; x++)
                    {
                        int worldX = (chunkX * MapViewModel.CHUNK_SIZE_TILES) + x;
                        int worldY = (chunkY * MapViewModel.CHUNK_SIZE_TILES) + y;
                        if (worldX >= _model.Map.Width || worldY >= _model.Map.Height) continue;

                        var currentObj = _model.Map[worldX, worldY].StaticObject;
                        if (currentObj is City || currentObj is IndustrialBuilding)
                        {
                            dc.DrawImage(grassTexture, new Rect(x * resolution, y * resolution, resolution, resolution));
                        }
                    }
                }
                // Draw every multitile things.
                HashSet<IStaticObject> drawnMultitileObjects = new HashSet<IStaticObject>();
                for(int y = 0; y < MapViewModel.CHUNK_SIZE_TILES; y++)
                {
                    for(int x = 0; x < MapViewModel.CHUNK_SIZE_TILES; x++)
                    {
                        int worldX = (chunkX * MapViewModel.CHUNK_SIZE_TILES) + x;
                        int worldY = (chunkY * MapViewModel.CHUNK_SIZE_TILES) + y;
                        if (worldX >= _model.Map.Width || worldY >= _model.Map.Height) continue;

                        var currentTile = _model.Map[worldX, worldY];
                        if(currentTile.StaticObject is IndustrialBuilding || currentTile.StaticObject is City)
                        {
                            if (drawnMultitileObjects.Add(currentTile.StaticObject))
                            {
                                // Find the WORLD root coordinates of the entire object
                                int rootworldX = worldX - currentTile.RelativeOffset.x;
                                int rootworldY = worldY - currentTile.RelativeOffset.y;

                                int localRootX = rootworldX - (chunkX * MapViewModel.CHUNK_SIZE_TILES);
                                int localRootY = rootworldY - (chunkY * MapViewModel.CHUNK_SIZE_TILES);

                                BitmapSource texture = _gameVM.TextureProvider.GetTexture(currentTile.StaticObject);
                                dc.DrawImage(texture, new Rect(localRootX * resolution, localRootY * resolution, texture.PixelWidth, texture.PixelHeight));
                            }
                        }
                    }
                }                
                // Draw water, then all the other tiles become grass
                for (int y = 0; y < MapViewModel.CHUNK_SIZE_TILES; y++)
                {
                    for (int x = 0; x < MapViewModel.CHUNK_SIZE_TILES; x++)
                    {
                        int worldX = (chunkX * MapViewModel.CHUNK_SIZE_TILES) + x;
                        int worldY = (chunkY * MapViewModel.CHUNK_SIZE_TILES) + y;
                        if (worldX >= _model.Map.Width || worldY >= _model.Map.Height) continue;

                        var currentObj = _model.Map[worldX, worldY].StaticObject;
                        if (currentObj is Bridge || currentObj is Water)
                        {
                            dc.DrawImage(waterTexture, new Rect(x * resolution, y * resolution, resolution, resolution));
                        }
                        else if (currentObj is City || currentObj is IndustrialBuilding)
                        {
                            continue;
                        }
                        else
                        {
                            dc.DrawImage(grassTexture, new Rect(x * resolution, y * resolution, resolution, resolution));
                        }
                    }
                }
            }
            chunkImg.Render(visual);
            chunkImg.Freeze();
            return chunkImg;
        }
        private ImageSource BakePlaceableLayer(int chunkX, int chunkY)
        {
            if (_model == null || _model.Map == null) throw new ArgumentException("model or map was null in BakePlaceableLayer");
            int resolution = 32;
            int imageSizeInPixels = MapViewModel.CHUNK_SIZE_TILES * resolution;
            RenderTargetBitmap chunkImg = new RenderTargetBitmap(imageSizeInPixels, imageSizeInPixels, 96, 96, PixelFormats.Pbgra32);
            DrawingVisual visual = new DrawingVisual();

            using (DrawingContext dc = visual.RenderOpen())
            {
                // Draw every placeable tile (station, garage, road, bridge)
                for (int y = 0; y < MapViewModel.CHUNK_SIZE_TILES; y++)
                {
                    for (int x = 0; x < MapViewModel.CHUNK_SIZE_TILES; x++)
                    {
                        int worldX = (chunkX * MapViewModel.CHUNK_SIZE_TILES) + x;
                        int worldY = (chunkY * MapViewModel.CHUNK_SIZE_TILES) + y;
                        if (worldX >= _model.Map.Width || worldY >= _model.Map.Height) continue;

                        var currentObj = _model.Map[worldX, worldY].StaticObject;
                        if (currentObj is IPlaceable)
                        {
                            BitmapSource texture = _gameVM.TextureProvider.GetTexture(currentObj);
                            dc.DrawImage(texture, new Rect(x * resolution, y * resolution, resolution, resolution));
                        }
                    }
                }
            }
            chunkImg.Render(visual);
            chunkImg.Freeze();
            return chunkImg;
        }
        private ImageSource BakeFoliageLayer(int chunkX, int chunkY)
        {
            if (_model == null || _model.Map == null) throw new ArgumentException("model or map was null in BakeFoliageLayer");
            int resolution = 32;
            int imageSizeInPixels = MapViewModel.CHUNK_SIZE_TILES * resolution;
            RenderTargetBitmap chunkImg = new RenderTargetBitmap(imageSizeInPixels, imageSizeInPixels, 96, 96, PixelFormats.Pbgra32);
            DrawingVisual visual = new DrawingVisual();

            //Load the texture here, so we save some ram and cpu.
            BitmapSource Forsttexture = _gameVM.TextureProvider.GetTexture(typeof(Forest));
            using (DrawingContext dc = visual.RenderOpen())
            {
                // Draw every placeable tile (station, garage, road, bridge)
                for (int y = 0; y < MapViewModel.CHUNK_SIZE_TILES; y++)
                {
                    for (int x = 0; x < MapViewModel.CHUNK_SIZE_TILES; x++)
                    {
                        int worldX = (chunkX * MapViewModel.CHUNK_SIZE_TILES) + x;
                        int worldY = (chunkY * MapViewModel.CHUNK_SIZE_TILES) + y;
                        if (worldX >= _model.Map.Width || worldY >= _model.Map.Height) continue;

                        var currentObj = _model.Map[worldX, worldY].StaticObject;
                        if (currentObj is Forest)
                        {
                            
                            dc.DrawImage(Forsttexture, new Rect(x * resolution, y * resolution, resolution, resolution));
                        }
                    }
                }
            }
            chunkImg.Render(visual);
            chunkImg.Freeze();
            return chunkImg;
        }

        public void MarkLayerDirty(Vector<int> pos, IStaticObject newObj, IStaticObject oldObj)
        {
            int chunkX = pos.x / MapViewModel.CHUNK_SIZE_TILES;
            int chunkY = pos.y / MapViewModel.CHUNK_SIZE_TILES;
            Vector<int> chunkPos = new Vector<int>(chunkX, chunkY);

            if (newObj is Forest || oldObj is Forest)
            {
                DirtyFoilage.TryAdd(chunkPos);
            }
            else
            {
                DirtyPlaceable.TryAdd(chunkPos);
            }

            // THE MAGIC FIX: Only queue it if the chunk is CURRENTLY ON SCREEN (or in the buffer).
            // If it's not in the Chunks dictionary, it means it's far away. Let it stay dirty. 
            // It will be baked perfectly the next time the player moves the camera there.
            if (Chunks.ContainsKey(chunkPos))
            {
                if (_pendingChunks.TryAdd(chunkPos, 0))
                {
                    _bakeQueue.Enqueue(chunkPos);
                }

                if (System.Threading.Interlocked.CompareExchange(ref _isBaking, 1, 0) == 0)
                {
                    Task.Run(ProcessBakeQueueAsync);
                }
            }
        }
        // Memory Management: Call this occasionally
        // to prevent RAM from exploding on a 5000x5000 map.
        public void PruneFarChunks(int firstX, int firstY, int lastX, int lastY)
        {
            int margin = 10;
            var keysToRemove = Chunks.Keys.Where(pos =>
                pos.x < firstX - margin || pos.x > lastX + margin ||
                pos.y < firstY - margin || pos.y > lastY + margin).ToList();

            foreach (var key in keysToRemove)
            {
                Chunks.TryRemove(key, out _);
                _pendingChunks.TryRemove(key, out _);
            }
        }
    }
}
