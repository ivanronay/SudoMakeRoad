using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;
using Sudo_Make_Road.ViewModel.TextureHandling;
using Sudo_Make_Road.ViewModel.ViewModels;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.Prerendering
{
    public class ChunkManager
    {
        private GameModel _model;
        private GameViewModel _gameVM;
        public Dictionary<Vector<int>, ImageSource> Chunks { get; private set; }
        public HashSet<Vector<int>> DirtyChunks { get; private set; }
        public ChunkManager(GameModel _model, GameViewModel _gameVM)
        {
            this._model = _model;
            this._gameVM = _gameVM;
            Chunks = new();
            DirtyChunks = new();
        }
        public void BakeAllMapChunks(TextureProvider textureProvider)
        {
            //Calculate how many chunks we need
            int chunksX_cnt = _model.Map.Width / MapViewModel.CHUNK_SIZE_TILES;
            int chunksY_cnt = _model.Map.Height / MapViewModel.CHUNK_SIZE_TILES;

            for (int chunkY = 0; chunkY < chunksY_cnt; chunkY++)
            {
                for (int chunkX = 0; chunkX < chunksX_cnt; chunkX++)
                {
                    Chunks[new Vector<int>(chunkX, chunkY)] = BakeSingleChunk(textureProvider, chunkX, chunkY, 32);
                }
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

                        BitmapSource grassTexture = textureProvider.GetTexture(typeof(Grass));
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
                            BitmapSource waterTexture = textureProvider.GetTexture(typeof(Water));
                            dc.DrawImage(waterTexture, new Rect(localX * resolution, localY * resolution, resolution, resolution));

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
