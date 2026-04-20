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
    public class ChunkManager
    {
        private GameModel _model;
        private GameViewModel _gameVM;
        public ConcurrentDictionary<Vector<int>, ImageSource> Chunks { get; private set; }
        public ConcurrentHashSet<Vector<int>> DirtyChunks { get; private set; }

        // Tracks chunks that are CURRENTLY being baked so we don't enqueue them 100 times.
        private ConcurrentDictionary<Vector<int>, byte> _pendingChunks;
        private ConcurrentQueue<Vector<int>> _bakeQueue;

        // Use an integer for atomic locking (0 = idle, 1 = baking)
        private int _isBaking;
        public ChunkManager(GameModel _model, GameViewModel _gameVM)
        {
            this._model = _model;
            this._gameVM = _gameVM;
            Chunks = new ConcurrentDictionary<Vector<int>, ImageSource>();
            DirtyChunks = new ConcurrentHashSet<Vector<int>>();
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
                // We process in BATCHES to allow the CPU to use all cores
                while (!_bakeQueue.IsEmpty)
                {
                    List<Vector<int>> batch = new List<Vector<int>>();

                    // Grab up to 16 chunks at a time for parallel processing
                    while (batch.Count < 16 && _bakeQueue.TryDequeue(out Vector<int> pos))
                    {
                        batch.Add(pos);
                    }

                    // PARALLEL BAKE: Use all CPU cores to bake this batch
                    Parallel.ForEach(batch, pos =>
                    {
                        try
                        {
                            var texture = BakeSingleChunk(_gameVM.TextureProvider, pos.x, pos.y, 32);
                            Chunks[pos] = texture;
                        }
                        finally
                        {
                            // Always remove from pending, even if baking failed
                            _pendingChunks.TryRemove(pos, out _);
                        }
                    });

                    // Give the UI thread a tiny breathing room between batches
                    await Task.Yield();
                }
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Bake Error: {ex.Message}");
            }
            finally
            {
                System.Threading.Interlocked.Exchange(ref _isBaking, 0);
            }
        }

        // Memory Management: Call this occasionally
        // to prevent RAM from exploding on a 5000x5000 map.
        public void PruneFarChunks(int firstX, int firstY, int lastX, int lastY)
        {
            int margin = 10;
            int safeStartX = firstX - margin;
            int safeStartY = firstY - margin;
            int safeEndX = lastX + margin;
            int safeEndY = lastY + margin;

            var keysToRemove = Chunks.Keys.Where(pos =>
                pos.x < safeStartX || pos.x > safeEndX ||
                pos.y < safeStartY || pos.y > safeEndY
            ).ToList();

            foreach (var key in keysToRemove)
            {
                Chunks.TryRemove(key, out _);
                _pendingChunks.TryRemove(key, out _);
            }
        }

        //Resolution variable is not needed, leave it, so we can easily change default image size
        public ImageSource BakeSingleChunk(TextureProvider textureProvider, int chunkX, int chunkY, int resolution)
        {
            //the chunk's size in pixels
            int chunkPixelSize = MapViewModel.CHUNK_SIZE_TILES * resolution;

            //Creates blank image (96 is standard Windows DPI, Pbgra32 is fastest rendering format)
            RenderTargetBitmap chunkImage = new RenderTargetBitmap(chunkPixelSize, chunkPixelSize, 96, 96, PixelFormats.Pbgra32);

            //Creates a blank canvas
            DrawingVisual visual = new DrawingVisual();
            BitmapSource grassTexture = textureProvider.GetTexture(typeof(Grass));
            BitmapSource waterTexture = textureProvider.GetTexture(typeof(Water));

            using (DrawingContext dc = visual.RenderOpen())
            {
                for (int localY = 0; localY < MapViewModel.CHUNK_SIZE_TILES; localY++)
                {
                    for (int localX = 0; localX < MapViewModel.CHUNK_SIZE_TILES; localX++)
                    {
                        // Chunk's word cordinate
                        int wordX = (chunkX * MapViewModel.CHUNK_SIZE_TILES) + localX;
                        int wordY = (chunkY * MapViewModel.CHUNK_SIZE_TILES) + localY;

                        if (wordX >= _model.Map.Width || wordY >= _model.Map.Height) continue;
                        dc.DrawImage(grassTexture, new Rect(localX * resolution, localY * resolution, resolution, resolution));
                    }

                }

                // Track all objects once. So a 3x3 city will be in here once.
                HashSet<IStaticObject> drawnObjectsInChunk = new HashSet<IStaticObject>();

                // Loop trough the chunks
                for (int localY = 0; localY < MapViewModel.CHUNK_SIZE_TILES; localY++)
                {
                    for (int localX = 0; localX < MapViewModel.CHUNK_SIZE_TILES; localX++)
                    {
                        // Chunk's word cordinate
                        int wordX = (chunkX * MapViewModel.CHUNK_SIZE_TILES) + localX;
                        int wordY = (chunkY * MapViewModel.CHUNK_SIZE_TILES) + localY;

                        if (wordX >= _model.Map.Width || wordY >= _model.Map.Height) continue;
                        
                        Tile currentTile = _model.Map[wordX, wordY];
                        IStaticObject currentObj = currentTile.StaticObject;
                        
                        if (currentObj == null) continue;

                        if (currentObj is Bridge)
                        {
                            dc.DrawImage(waterTexture, new Rect(localX * resolution, localY * resolution, resolution, resolution));

                            BitmapSource texture = textureProvider.GetTexture(currentObj);
                            dc.DrawImage(texture, new Rect(localX * resolution, localY * resolution, resolution, resolution));
                        }
                        else if(currentObj is Garage)
                        {
                            dc.DrawImage(grassTexture, new Rect(localX * resolution, localY * resolution, resolution, resolution));

                            BitmapSource texture = textureProvider.GetTexture(currentObj);
                            dc.DrawImage(texture, new Rect(localX * resolution, localY * resolution, resolution, resolution));
                        }
                        else
                        {
                            if (drawnObjectsInChunk.Contains(currentObj)) continue;

                            drawnObjectsInChunk.Add(currentObj);

                            // Find the WORLD root coordinates of the entire object
                            int rootWordX = wordX - currentTile.RelativeOffset.x;
                            int rootWordY = wordY - currentTile.RelativeOffset.y;

                            int localRootX = rootWordX - (chunkX * MapViewModel.CHUNK_SIZE_TILES);
                            int localRootY = rootWordY - (chunkY * MapViewModel.CHUNK_SIZE_TILES);


                            BitmapSource texture = textureProvider.GetTexture(currentObj);
                            dc.DrawImage(texture, new Rect(localRootX * resolution, localRootY * resolution, texture.PixelWidth, texture.PixelHeight));
                        }
                    }
                }
                for (int localY = 0; localY < MapViewModel.CHUNK_SIZE_TILES; localY++)
                {
                    for (int localX = 0; localX < MapViewModel.CHUNK_SIZE_TILES; localX++)
                    {
                        int wordX = (chunkX * MapViewModel.CHUNK_SIZE_TILES) + localX;
                        int wordY = (chunkY * MapViewModel.CHUNK_SIZE_TILES) + localY;

                        if (wordX >= _model.Map.Width || wordY >= _model.Map.Height) continue;

                        Tile currentTile = _model.Map[wordX, wordY];
                        IStaticObject currentObj = currentTile.StaticObject;

                        if (currentObj is Road)
                        {
                            BitmapSource texture = textureProvider.GetTexture(currentObj);
                            dc.DrawImage(texture, new Rect(localX * resolution, localY * resolution, resolution, resolution));
                        }
                        else if (currentObj is Grass)
                        {
                            dc.DrawImage(grassTexture, new Rect(localX * resolution, localY * resolution, resolution, resolution));
                        }
                    }

                }
            }

            chunkImage.Render(visual);
            chunkImage.Freeze();

            return chunkImage;
        }
        public void StampTilesOntoChunks(Dictionary<Vector<int>, IStaticObject> newTiles, TextureProvider textureProvider)
        {
            // Group the changes by which Chunk they belong to
            var changesByChunk = newTiles.GroupBy(kvp =>
                new Vector<int>(kvp.Key.x / MapViewModel.CHUNK_SIZE_TILES, kvp.Key.y / MapViewModel.CHUNK_SIZE_TILES));

            foreach (var chunkGroup in changesByChunk)
            {
                Vector<int> chunkPos = chunkGroup.Key;

                // If for some reason the chunk isn't baked yet, do a full normal bake
                if (!Chunks.TryGetValue(chunkPos, out ImageSource oldPhotograph))
                {
                    _gameVM.MapVM.RebakeChunkAt(chunkPos);
                    continue;
                }

                // CREATE A NEW PHOTOGRAPH
                int pxSize = MapViewModel.CHUNK_SIZE_TILES * 32;
                RenderTargetBitmap newRtb = new RenderTargetBitmap(pxSize, pxSize, 96, 96, PixelFormats.Pbgra32);
                DrawingVisual visual = new DrawingVisual();

                using (DrawingContext dc = visual.RenderOpen())
                {
                    // Draw the OLD chunk background first. (This covers 99% of the work in 1 command!)
                    dc.DrawImage(oldPhotograph, new Rect(0, 0, pxSize, pxSize));

                    HashSet<IStaticObject> stampedObject = new HashSet<IStaticObject>();

                    // STAMP the new tiles over the top of the old ones!
                    foreach (var tileData in chunkGroup)
                    {
                        int localX = tileData.Key.x % MapViewModel.CHUNK_SIZE_TILES;
                        int localY = tileData.Key.y % MapViewModel.CHUNK_SIZE_TILES;

                        // (If a tree is removed, stamp an OPAQUE grass tile here to cover the old tree up!)
                        BitmapSource newTexture = textureProvider.GetTexture(tileData.Value);

                        dc.DrawImage(newTexture, new Rect(localX * 32, localY * 32, 32, 32));
                    }
                }

                newRtb.Render(visual);
                newRtb.Freeze();

                // Replace the old chunk with the newly stamped chunk!
                Chunks[chunkPos] = newRtb;
            }
        }
        public void MarkChunksAsDirty(Dictionary<Vector<int>, IStaticObject> newTiles)
        {
            foreach (var tile in newTiles)
            {
                int chunkX = tile.Key.x / MapViewModel.CHUNK_SIZE_TILES;
                int chunkY = tile.Key.y / MapViewModel.CHUNK_SIZE_TILES;

                DirtyChunks.Add(new Vector<int>(chunkX, chunkY));
            }
        }
        public void RebakeSpecificChunk(int chunkX, int chunkY)
        {
            Chunks[new Vector<int>(chunkX, chunkY)] = BakeSingleChunk(_gameVM.TextureProvider, chunkX, chunkY, 32);
        }
        public void RebakeSpecificChunk(Vector<int> chunkPos)
        {
            Chunks[chunkPos] = BakeSingleChunk(_gameVM.TextureProvider, chunkPos.x, chunkPos.y, 32);
        }
    }
}
