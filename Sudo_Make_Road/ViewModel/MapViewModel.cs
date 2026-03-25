using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.ViewModel.ForViews;
using System.Runtime.InteropServices.Marshalling;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel
{
    public class MapViewModel
    {
        private GameModel _model;
        private GameViewModel _gameVM;
        public const int CHUNK_SIZE_TILES = 10;// 10x10 tile will be 1 chunk
        public const int WORLD_TILE_SIZE = 128;
        public Dictionary<Vector<int>, ImageSource> Chunks { get; private set; }
        public Dictionary<Vector<int>, Road>? DrawnRoads { get; set; }
        public double CameraX { get; set; }
        public double CameraY { get; set; }
        public double Zoom { get; set; }
        public int ViewportWidth { get; set; }
        public int ViewportHeight { get; set; }

        public event Action RequestRedraw; //Think like we rerender the map when we call this.
        public event Action RequestCameraRecenter; // This fixes going to the everblack.

        public MapViewModel(GameModel model, GameViewModel gameVM)
        {
            _model = model;
            _gameVM = gameVM;
            _model.MapGenerated += OnMapGenerated;
            Chunks = new();
        }

        public void OnMapGenerated(object? sender, EventArgs e)
        {
            // I'd put this in MapVM
            int width = _model.Map.Width;
            int height = _model.Map.Height;
            int pixelWidth = width * WORLD_TILE_SIZE;
            int pixelHeight = height * WORLD_TILE_SIZE;
            DrawnRoads = null;
            BakeAllMapChunks(_gameVM.TextureProvider);
            CameraX = 0;
            CameraY = 0;
            Zoom = 1;
            RequestCameraRecenter?.Invoke();
            RequestRedraw?.Invoke();
        }

        public (int gridX, int gridY) GetGridPositionFromScreen(double screenX, double screenY)
        {
            // Camera offset to figure out where the mouse is in the "World"
            double worldX = screenX / Zoom + CameraX;
            double worldY = screenY / Zoom + CameraY;

            // Get the position in map's array
            int gridX = (int)(worldX / WORLD_TILE_SIZE);
            int gridY = (int)(worldY / WORLD_TILE_SIZE);

            return (gridX, gridY);
        }
        // Clarify interface
        public Vector<int> GetGridPositionFromScreen(Point point)
        {
            // Camera offset to figure out where the mouse is in the "World"
            double worldX = point.X / Zoom + CameraX;
            double worldY = point.Y / Zoom + CameraY;

            // Get the position in map's array
            int gridX = (int)(worldX / WORLD_TILE_SIZE);
            int gridY = (int)(worldY / WORLD_TILE_SIZE);

            return new Vector<int>(gridX, gridY);
        }

        //This fixes too zoomed out and going out of the map
        public void ClampCamera(double actualScreenWidth, double actualScreenHeight)
        {
            if (_model?.Map == null) return;
            double worldWidth = _model.Map.Width * WORLD_TILE_SIZE;
            double worldHeight = _model.Map.Height * WORLD_TILE_SIZE;

            double minZoomX = actualScreenWidth / worldWidth;
            double minZoomY = actualScreenHeight / worldHeight;

            // fix too zoomed out in fullscrean + small map
            double dynamicMinZoom = Math.Max(minZoomX, minZoomY);

            dynamicMinZoom = Math.Max(dynamicMinZoom, 0.001);
            //TEMPERARY 0.5 FOR THE MILESTONE
            //dynamicMinZoom = Math.Max(dynamicMinZoom, 0.25);
 
            if (Zoom < dynamicMinZoom) Zoom = dynamicMinZoom;
            if (Zoom > 4.0) Zoom = 4.0; //ZOOM MAX OUT IS HERE

            double visibleWorldWidth = actualScreenWidth / Zoom;
            double visibleWorldHeight = actualScreenHeight / Zoom;

            if (worldWidth <= visibleWorldWidth)
                CameraX = -(visibleWorldWidth - worldWidth) / 2;
            else
                CameraX = Math.Clamp(CameraX, 0, worldWidth - visibleWorldWidth);

            if (worldHeight <= visibleWorldHeight)
                CameraY = -(visibleWorldHeight - worldHeight) / 2;
            else
                CameraY = Math.Clamp(CameraY, 0, worldHeight - visibleWorldHeight);
        }

        public void BakeAllMapChunks(TextureProvider textureProvider)
        {
            //Calculate how many chunks we need
            int chunksX_cnt = _model.Map.Width / CHUNK_SIZE_TILES;
            int chunksY_cnt = _model.Map.Height / CHUNK_SIZE_TILES;

            for (int chunkY = 0; chunkY < chunksY_cnt; chunkY++)
            {
                for (int chunkX = 0; chunkX < chunksX_cnt; chunkX++)
                {
                    Chunks[new Vector<int>(chunkX, chunkY)] = BakeSingleChunk(textureProvider, chunkX, chunkY, 32);
                }
            }
        }
        //Resolution variable is not needed, leave it, so we can easily change default image size
        private ImageSource BakeSingleChunk(TextureProvider textureProvider, int chunkX, int chunkY, int resolution)
        {
            //the chunk's size in pixels
            int chunkPixelSize = CHUNK_SIZE_TILES * resolution;

            //Creates blank image (96 is standard Windows DPI, Pbgra32 is fastest rendering format)
            RenderTargetBitmap chunkImage = new RenderTargetBitmap(chunkPixelSize, chunkPixelSize, 96, 96, PixelFormats.Pbgra32);

            //Creates a blank canvas
            DrawingVisual visual = new DrawingVisual();

            using(DrawingContext dc = visual.RenderOpen())
            {
                // Loop trough the chunks
                for (int localY = 0; localY < CHUNK_SIZE_TILES; localY++)
                {
                    for (int localX = 0; localX < CHUNK_SIZE_TILES; localX++)
                    {
                        // Chunk's word cordinate
                        int wordX = (chunkX * CHUNK_SIZE_TILES) + localX;
                        int wordY = (chunkY * CHUNK_SIZE_TILES) + localY;

                        if (wordX >= _model.Map.Width || wordY >= _model.Map.Height) continue;

                        BitmapSource texture = textureProvider.GetTexture(_model.Map[wordX, wordY].StaticObject);
                        dc.DrawImage(texture, new Rect(localX * resolution, localY * resolution, resolution, resolution));
                    }

                }
            }

            chunkImage.Render(visual);
            chunkImage.Freeze();

            return chunkImage;
        }

        public void RebakeChunkAt(Vector<int> position)
        {
            // Calculate which chunk the modified tile belongs to.
            int chunkX = position.x / CHUNK_SIZE_TILES;
            int chunkY = position.y / CHUNK_SIZE_TILES;

            // Rebake the chunk (the whole chunk, that could be a problem.)
            ImageSource newChunkImage = BakeSingleChunk(_gameVM.TextureProvider, chunkX, chunkY, 32);

            
            Chunks[new Vector<int>(chunkX, chunkY)] = newChunkImage;

            
            RequestRedraw?.Invoke();
        }

        //This can update a list of chunks.
        public void RebakeChunksForTiles(IEnumerable<Vector<int>> tileposition)
        {
            // We use HashSet -> no duplicated chunks
            HashSet<Vector<int>> dirtyChunks = new HashSet<Vector<int>>();
            // Adding the chunks that will be updated to the HasSet
            foreach (var position in tileposition)
            {
                int ChunkX = position.x / CHUNK_SIZE_TILES;
                int ChunkY = position.y / CHUNK_SIZE_TILES;
                dirtyChunks.Add(new Vector<int>(ChunkX, ChunkY));
            }

            foreach (var chunkPosition in dirtyChunks)
            {
                Chunks[chunkPosition] = BakeSingleChunk(_gameVM.TextureProvider, chunkPosition.x, chunkPosition.y, 32);
            }
        }

        public void RequestRedrawMap()
        {
            RequestRedraw?.Invoke();
        }
    }
}
