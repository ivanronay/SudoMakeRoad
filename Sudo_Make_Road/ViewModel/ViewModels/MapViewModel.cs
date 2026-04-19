using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;
using Sudo_Make_Road.ViewModel.Prerendering;
using System.Collections.Concurrent;
using System.Windows;
using System.Windows.Media;

namespace Sudo_Make_Road.ViewModel.ViewModels
{
    public class MapViewModel : ViewModelBase
    {
        private GameModel _model;
        private GameViewModel _gameVM;
        private ConcurrentQueue<Vector<int>> _pendingTileChanges = new();

        public ChunkManager chunkManager;
        public const int CHUNK_SIZE_TILES = 10;// 10x10 tile will be 1 chunk
        public const int WORLD_TILE_SIZE = 128;

        public double CameraX { get; set; }
        public double CameraY { get; set; }
        public double Zoom { get; set; }
        private System.Windows.Size _viewportSize;
        public System.Windows.Size ViewportSize
        {
            get => _viewportSize;
            set { _viewportSize = value; OnPropertyChanged(); }
        }
        //STATION BLINKING
        // Set this to true if you want to debug the station blinking. Another part is in: InspectTool -> ExitSelectionMode
        public bool IsSelectingStation { get; set; } = false;
        public event Action RequestRedraw; //Think like we rerender the map when we call this.
        public event Action RequestCameraRecenter; // This fixes going to the everblack.

        //For station blinking when we want to select route.
        public HashSet<Station> InvalidStationsForSelection { get; set; } = null; //This may not be here
        public MapViewModel(GameModel model, GameViewModel gameVM)
        {
            _model = model;
            _gameVM = gameVM;
            chunkManager = new ChunkManager(model, gameVM);
            _model.MapGenerated += OnMapGenerated;
        }

        public void OnMapGenerated(object? sender, EventArgs e)
        {
            // I'd put this in MapVM
            int width = _model.Map.Width;
            int height = _model.Map.Height;
            int pixelWidth = width * WORLD_TILE_SIZE;
            int pixelHeight = height * WORLD_TILE_SIZE;
            //chunkManager.BakeAllMapChunks(_gameVM.TextureProvider);
            CameraX = 0;
            CameraY = 0;
            Zoom = 1;
            RequestCameraRecenter?.Invoke();
            RequestRedraw?.Invoke();

            _model.Map.TileChanged += (pos, oldObj, newObj) =>
            {
                _pendingTileChanges.Enqueue(pos);
            };
        }
        public (int firstChunkRenderedX, int firstChunkRenderedY, int lastChunkRenderedX, int lastChunkRenderedY) GetVisibleChunksBounds()
        {
            int chunkWorldSize = CHUNK_SIZE_TILES * WORLD_TILE_SIZE;

            double visibleWorldWidth = ViewportSize.Width / Zoom;
            double visibleWorldHeight = ViewportSize.Height / Zoom;

            // Use Floor for the start to ensure we capture the leftmost/topmost partial chunk
            int firstChunkRenderedX = (int)Math.Floor(CameraX / chunkWorldSize);
            int firstChunkRenderedY = (int)Math.Floor(CameraY / chunkWorldSize);

            // Use Ceiling for the end to ensure we capture the rightmost/bottommost partial chunk
            int lastChunkRenderedX = (int)Math.Ceiling((CameraX + visibleWorldWidth) / chunkWorldSize);
            int lastChunkRenderedY = (int)Math.Ceiling((CameraY + visibleWorldHeight) / chunkWorldSize);

            // Clamp to map boundaries
            int maxChunkX = (_model.Map.Width / CHUNK_SIZE_TILES) - 1;
            int maxChunkY = (_model.Map.Height / CHUNK_SIZE_TILES) - 1;

            return (
                Math.Max(0, firstChunkRenderedX),
                Math.Max(0, firstChunkRenderedY),
                Math.Min(maxChunkX, lastChunkRenderedX),
                Math.Min(maxChunkY, lastChunkRenderedY)
            );
        }
        public (int startX, int startY, int endX, int endY) GetVisibleTileBounds()
        {
            double tileSize = WORLD_TILE_SIZE;
            double visibleWidth = ViewportSize.Width / Zoom;
            double visibleHeight = ViewportSize.Height / Zoom;

            int startX = Math.Max(0, (int)(CameraX / tileSize));
            int startY = Math.Max(0, (int)(CameraY / tileSize));

            int endX = Math.Min(_model.Map.Width - 1, (int)((CameraX + visibleWidth) / tileSize) + 1);
            int endY = Math.Min(_model.Map.Height - 1, (int)((CameraY + visibleHeight) / tileSize) + 1);

            return (startX, startY, endX, endY);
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



        public void RebakeChunkAt(Vector<int> position)
        {
            // Calculate which chunk the modified tile belongs to.
            int chunkX = position.x / CHUNK_SIZE_TILES;
            int chunkY = position.y / CHUNK_SIZE_TILES;

            // Rebake the chunk (the whole chunk, that could be a problem.)
            ImageSource newChunkImage = chunkManager.BakeSingleChunk(_gameVM.TextureProvider, chunkX, chunkY, 32);


            chunkManager.Chunks[new Vector<int>(chunkX, chunkY)] = newChunkImage;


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
                chunkManager.Chunks[chunkPosition] = chunkManager.BakeSingleChunk(_gameVM.TextureProvider, chunkPosition.x, chunkPosition.y, 32);
            }
        }
        public void RequestRedrawMap()
        {
            RequestRedraw?.Invoke();
        }
        public void ProcessPendingTileChanges()
        {
            if (_pendingTileChanges.IsEmpty) return;

            // 1. Collect all changes from the queue into a dictionary
            // We use a dictionary so if the same tile changed 5 times, we only bake it once.
            var changes = new Dictionary<Vector<int>, IStaticObject>();

            while (_pendingTileChanges.TryDequeue(out Vector<int> pos))
            {
                // Get the CURRENT object at that position from the model
                var currentObj = _model.Map.GetTile(pos).StaticObject;
                changes[pos] = currentObj;
            }

            // 2. Tell the ChunkManager that these specific chunks are now "dirty"
            // This marks the chunks for rebaking in the next frame.
            chunkManager.MarkChunksAsDirty(changes);
        }
    }
}
