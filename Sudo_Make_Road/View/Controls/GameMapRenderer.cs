#region Referances
// https://learn.microsoft.com/en-us/dotnet/api/system.windows.uielement.onrender?view=windowsdesktop-10.0
// https://learn.microsoft.com/en-us/dotnet/api/system.windows.media.drawingcontext?view=windowsdesktop-10.0
// Transforms
// https://learn.microsoft.com/en-us/dotnet/api/system.windows.media.renderoptions.bitmapscalingmode?view=windowsdesktop-10.0
// No more pixelated things
// https://learn.microsoft.com/en-us/dotnet/desktop/wpf/graphics-multimedia/wpf-graphics-rendering-overview
#endregion
using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;
using Sudo_Make_Road.ViewModel.ToolRelated.Tools;
using Sudo_Make_Road.ViewModel.ViewModels;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road
{
    public class GameMapRenderer : FrameworkElement
    {
        public static readonly DependencyProperty ViewModelProperty =
        DependencyProperty.Register(
            "ViewModel",
            typeof(GameViewModel),
            typeof(GameMapRenderer),
            new FrameworkPropertyMetadata(
                null,
                FrameworkPropertyMetadataOptions.AffectsRender,
                OnViewModelChanged // <--- ADD THIS CALLBACK
            ));

        // This method runs every time the ViewModel is swapped (e.g., New Game)
        private static void OnViewModelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            // 'd' is the GameMapRenderer instance
            if (d is GameMapRenderer renderer && e.NewValue is GameViewModel newVM)
            {
                // IMMEDIATELY push the current ActualSize to the new ViewModel
                // This prevents the (0,0) size bug on New Game
                if (newVM.MapVM != null)
                {
                    newVM.MapVM.ViewportSize = renderer.RenderSize;
                }
            }
        }

        public GameViewModel ViewModel
        {
            get { return (GameViewModel)GetValue(ViewModelProperty); }
            set { SetValue(ViewModelProperty, value); }
        }
        public GameMapRenderer()
        {
            //IF WANT TO SEE TILE BORDERS COMMENT THE BELOW.
            //RenderOptions.SetEdgeMode(this, EdgeMode.Aliased);

            // Disable blur
            RenderOptions.SetBitmapScalingMode(this, BitmapScalingMode.HighQuality);
            this.SizeChanged += GameMapRenderer_SizeChanged;


            CompositionTarget.Rendering += OnCompositionTargetRendering;
        }
        private void OnCompositionTargetRendering(object sender, EventArgs e)
        {
            if (ViewModel == null || ViewModel.MapVM == null) return;

            var bounds = ViewModel.MapVM.GetVisibleChunksBounds();

            ViewModel.MapVM.chunkManager.UpdateVisibleChunks(
                bounds.firstChunkRenderedX,
                bounds.firstChunkRenderedY,
                bounds.lastChunkRenderedX,
                bounds.lastChunkRenderedY
            );

            ViewModel.MapVM.ProcessPendingTileChanges();
            ProcessDirtyChunks();
            this.InvalidateVisual();
        }

        protected override void OnRender(DrawingContext dc)
        {
            //Startup
            base.OnRender(dc);

            if (ViewModel == null || ViewModel._model?.Map == null) return;
            //It clears the screen
            //Parameters: Background color, Border color, the size -> from 0, 0 to ActualWidth, ActualHeight f
            //(This fixes images on top of each other!)
            dc.DrawRectangle(Brushes.Magenta, null, new Rect(0, 0, ActualWidth, ActualHeight));

            PushCameraTransform(dc);

            //this is (int firstChunkRenderedX, int firstChunkRenderedY, int lastChunkRenderedX, int lastChunkRenderedY) tupple
            var bounds = ViewModel.MapVM.GetVisibleChunksBounds();

            // 4. DRAW! (Map AKA first layer)
            DrawBackgroundChunks(dc, bounds);

            //This part is for the ghost roads, when we dragged roads, but did not accept the changes yet.
            DrawGhostLayer(dc);

            DrawDynamicCars(dc);

            DrawStationBlinkLayer(dc);
            DrawRemoveLayer(dc);
            // Cleanup the transforms
            //THIS IS CRUCIAL
            //dc.Pop();
            dc.Pop();
        }

        private void DrawRemoveLayer(DrawingContext dc)
        {
            if (!(ViewModel.ToolBar.SelectedTool is RemoveTool)) return;
            dc.PushOpacity(0.5);

            var bounds = ViewModel.MapVM.GetVisibleTileBounds(); // Gets TILES, not chunks!

            for (int y = bounds.startY; y <= bounds.endY; y++)
            {
                for (int x = bounds.startX; x <= bounds.endX; x++)
                {
                    var tileObj = ViewModel._model.Map.GetTile(new Vector<int>(x, y)).StaticObject;

                    if (tileObj is IRemovable removable && !removable.IsLocked)
                    {
                        dc.DrawRectangle(Brushes.Red, new Pen(Brushes.DarkRed, 2), new Rect(
                                        x * MapViewModel.WORLD_TILE_SIZE,
                                        y * MapViewModel.WORLD_TILE_SIZE,
                                        MapViewModel.WORLD_TILE_SIZE,
                                        MapViewModel.WORLD_TILE_SIZE));
                    }
                }
            }
        }

        private void DrawBlinkingHighlight(DrawingContext dc, IEnumerable<Vector<int>> tilePositions, Brush fillBrush, Brush borderBrush)
        {
            double blinkOpacity = 0.5 + (Math.Sin(Environment.TickCount / 150.0) * 0.3);
            dc.PushOpacity(blinkOpacity);

            Pen borderPen = new Pen(borderBrush, 2);

            foreach (var pos in tilePositions)
            {
                dc.DrawRectangle(fillBrush, borderPen, new Rect(
                    pos.x * MapViewModel.WORLD_TILE_SIZE,
                    pos.y * MapViewModel.WORLD_TILE_SIZE,
                    MapViewModel.WORLD_TILE_SIZE,
                    MapViewModel.WORLD_TILE_SIZE));
            }
            dc.Pop();
        }
        private void DrawStationBlinkLayer(DrawingContext dc)
        {
            if (!ViewModel.MapVM.IsSelectingStation) return;
            var validStationPositions = ViewModel._model.Stations
                    .Where(s => ViewModel.MapVM.InvalidStationsForSelection == null || !ViewModel.MapVM.InvalidStationsForSelection.Contains(s))
                    .Select(s => s.Position);

            DrawBlinkingHighlight(dc, validStationPositions, Brushes.Gold, Brushes.Yellow);
        }
        private void DrawDynamicCars(DrawingContext dc)
        {
            foreach (var vehicle in ViewModel._model.Vehicles)
            {
                // Optional Culling: Only draw the car if it's currently on the screen
                BitmapSource vehicleTexture = ViewModel.TextureProvider.GetTexture(vehicle.GetType());
                dc.DrawImage(vehicleTexture, new Rect(vehicle.Motor.WorldPosition.x * MapViewModel.WORLD_TILE_SIZE, vehicle.Motor.WorldPosition.y * MapViewModel.WORLD_TILE_SIZE, MapViewModel.WORLD_TILE_SIZE, MapViewModel.WORLD_TILE_SIZE));
            }
        }

        private void DrawGhostLayer(DrawingContext dc)
        {
            if (ViewModel.ToolBar.SelectedTool is RoadDrawingTool roadDrawer)
            {
                // Opacity to 60 -> player will see a ghost layer of roads that he created.
                dc.PushOpacity(0.6);

                foreach (var drawnTile in roadDrawer.BoundItem.RoadPath)
                {
                    Vector<int> tilePostion = drawnTile.Key;
                    Road ghostRoad = drawnTile.Value;

                    BitmapSource roadTexture = ViewModel.TextureProvider.GetTexture(ghostRoad);

                    dc.DrawImage(roadTexture, new Rect(tilePostion.x * MapViewModel.WORLD_TILE_SIZE, tilePostion.y * MapViewModel.WORLD_TILE_SIZE,
                                                            MapViewModel.WORLD_TILE_SIZE, MapViewModel.WORLD_TILE_SIZE));
                }
                // delete the opacity modifier from the stack
                dc.Pop();
            }

            if (ViewModel.ToolBar.SelectedTool is SmartBridgeTool tool)
            {
                // Opacity to 60 -> player will see a ghost layer of roads that he created.
                dc.PushOpacity(0.6);
                foreach (var tilePosition in tool.BoundItem.PlannedBridgeTiles)
                {
                    int variant = 10 * (int)tool.BoundItem.PlannedBridgeType + (int)tool.BoundItem.Orientation;
                    BitmapSource roadTexture = ViewModel.TextureProvider.GetTexture(typeof(Bridge), variant);

                    dc.DrawImage(roadTexture, new Rect(tilePosition.x * MapViewModel.WORLD_TILE_SIZE, tilePosition.y * MapViewModel.WORLD_TILE_SIZE,
                                                            MapViewModel.WORLD_TILE_SIZE, MapViewModel.WORLD_TILE_SIZE));
                }
                // delete the opacity modifier from the stack
                dc.Pop();
            }
        }

        private void DrawBackgroundChunks(DrawingContext dc, (int firstChunkRenderedX, int firstChunkRenderedY, int lastChunkRenderedX, int lastChunkRenderedY) bounds)
        {
            int chunkWorldSize = MapViewModel.CHUNK_SIZE_TILES * MapViewModel.WORLD_TILE_SIZE;//1280 now

            for (int chunkY = bounds.firstChunkRenderedY; chunkY <= bounds.lastChunkRenderedY; chunkY++)
            {
                for (int chunkX = bounds.firstChunkRenderedX; chunkX <= bounds.lastChunkRenderedX; chunkX++)
                {
                    if (ViewModel.MapVM.chunkManager.Chunks.TryGetValue(new(chunkX, chunkY), out ImageSource chunkTexture))
                    {
                        dc.DrawImage(chunkTexture, new Rect(chunkX * chunkWorldSize, chunkY * chunkWorldSize, chunkWorldSize, chunkWorldSize));
                        //If you want to hide borders between tiles.
                        //dc.DrawImage(texture, new Rect(x * tileSize, y * tileSize, tileSize + 0.5, tileSize + 0.5));
                    }
                }
            }
        }
        private void ProcessDirtyChunks()
        {
            int rebakeBudget = 2;
            var bounds = ViewModel.MapVM.GetVisibleChunksBounds();

            for (int chunkY = bounds.firstChunkRenderedY; chunkY <= bounds.lastChunkRenderedY; chunkY++)
            {
                for (int chunkX = bounds.firstChunkRenderedX; chunkX <= bounds.lastChunkRenderedX; chunkX++)
                {
                    Vector<int> chunkPos = new Vector<int>(chunkX, chunkY);
                    if (ViewModel.MapVM.chunkManager.DirtyChunks.Contains(chunkPos))
                    {
                        ViewModel.MapVM.chunkManager.RebakeSpecificChunk(chunkPos);
                        ViewModel.MapVM.chunkManager.DirtyChunks.Remove(chunkPos);
                        rebakeBudget--;
                        if (rebakeBudget <= 0) return;
                    }
                }
            }
        }

        private void GameMapRenderer_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            // Push the current actual size of the renderer to the ViewModel
            if (ViewModel?.MapVM != null)
            {
                ViewModel.MapVM.ViewportSize = e.NewSize;
            }
        }

        private void PushCameraTransform(DrawingContext dc)
        {
            //This will do any (Affin) transformation (Translate, Scale, Rotate)
            //DirectX has fix for zoom 😁
            TransformGroup cameraTransform = new TransformGroup();
            cameraTransform.Children.Add(new TranslateTransform(-ViewModel.MapVM.CameraX, -ViewModel.MapVM.CameraY));
            cameraTransform.Children.Add(new ScaleTransform(ViewModel.MapVM.Zoom, ViewModel.MapVM.Zoom));
            dc.PushTransform(cameraTransform);
        }
    }
}
