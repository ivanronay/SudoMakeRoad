#region Referances
// https://learn.microsoft.com/en-us/dotnet/api/system.windows.uielement.onrender?view=windowsdesktop-10.0
// https://learn.microsoft.com/en-us/dotnet/api/system.windows.media.drawingcontext?view=windowsdesktop-10.0
// Transforms
// https://learn.microsoft.com/en-us/dotnet/api/system.windows.media.renderoptions.bitmapscalingmode?view=windowsdesktop-10.0
// No more pixelated things
// https://learn.microsoft.com/en-us/dotnet/desktop/wpf/graphics-multimedia/wpf-graphics-rendering-overview
#endregion
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;
using Sudo_Make_Road.View.Controls;
using Sudo_Make_Road.ViewModel.Prerendering;
using Sudo_Make_Road.ViewModel.ToolRelated.Tools;
using Sudo_Make_Road.ViewModel.ViewModels;
using System.Diagnostics;
using System.Drawing;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Color = System.Windows.Media.Color;
using ColorConverter = System.Windows.Media.ColorConverter;
using Point = System.Windows.Point;

namespace Sudo_Make_Road
{
    public class GameMapRenderer : FrameworkElement
    {
        // Load the font style
        private static readonly Typeface ArcadeTypeface = new Typeface(new FontFamily(new Uri("pack://application:,,,/"), "./Assets/Fonts/#ArcadeClassic"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
        public GameViewModel ViewModel
        {
            get { return (GameViewModel)GetValue(ViewModelProperty); }
            set { SetValue(ViewModelProperty, value); }
        }
        public static readonly DependencyProperty ViewModelProperty =
        DependencyProperty.Register(
            "ViewModel",
            typeof(GameViewModel),
            typeof(GameMapRenderer),
            new FrameworkPropertyMetadata(
                null,
                FrameworkPropertyMetadataOptions.AffectsRender,
                OnViewModelChanged
            ));


        private WeatherRenderer? _weatherRenderer;

        private double _LODOffset = 0.34;
        // Variables for floating Economy text
        private readonly Stopwatch _stopwatch;
        private TimeSpan _lastRenderTime;
        public GameMapRenderer()
        {
            // IF WANT TO SEE TILE BORDERS COMMENT THE BELOW.
            RenderOptions.SetEdgeMode(this, EdgeMode.Aliased);

            // Disable blur
            RenderOptions.SetBitmapScalingMode(this, BitmapScalingMode.HighQuality);
            this.SizeChanged += GameMapRenderer_SizeChanged;

            // Initialize and start the Stopwatch
            _stopwatch = Stopwatch.StartNew();
            _lastRenderTime = _stopwatch.Elapsed;

            CompositionTarget.Rendering += OnCompositionTargetRendering;
        }
        private void OnCompositionTargetRendering(object? sender, EventArgs e)
        {
            if (ViewModel == null || ViewModel.MapVM == null || ViewModel.EffectsManager == null) return;

            // Folating economy text animations
            TimeSpan currentTime = _stopwatch.Elapsed;

            // Calculate the time passed since the last frame
            TimeSpan deltaTimeSpan = currentTime - _lastRenderTime;
            double deltaTime = deltaTimeSpan.TotalSeconds;
            _lastRenderTime = currentTime;

            ViewModel.EffectsManager.Update(deltaTime);

            // Virtualizatin with chunking
            var bounds = ViewModel.MapVM.GetVisibleChunksBounds();

            ViewModel.MapVM.ChunkManager.UpdateVisibleChunks(
                bounds.firstChunkRenderedX,
                bounds.firstChunkRenderedY,
                bounds.lastChunkRenderedX,
                bounds.lastChunkRenderedY
            );

            ViewModel.MapVM.ProcessPendingTileChanges();
            this.InvalidateVisual();
        }

        protected override void OnRender(DrawingContext dc)
        {
            //Startup
            base.OnRender(dc);

            if (ViewModel == null || ViewModel._model?.Map == null) return;

            if (_weatherRenderer == null)
            {
                _weatherRenderer = new WeatherRenderer(ViewModel.TextureProvider);
            }

            //It clears the screen
            //Parameters: Background color, Border color, the size -> from 0, 0 to ActualWidth, ActualHeight
            //(This fixes images on top of each other!)
            Color color = (Color)ColorConverter.ConvertFromString("#626633");
            SolidColorBrush brush = new SolidColorBrush(color);
            dc.DrawRectangle(brush, null, new Rect(0, 0, ActualWidth, ActualHeight));
            PushCameraTransform(dc);

            //this is (int firstChunkRenderedX, int firstChunkRenderedY, int lastChunkRenderedX, int lastChunkRenderedY) tupple
            var bounds = ViewModel.MapVM.GetVisibleChunksBounds();

            // Draw Map
            DrawBackgroundChunks(dc, bounds);
            
            // Draw the water
            DrawDynamicWater(dc);
            // Draw all type of infrastructure animation
            DrawDynamicInfrastructure(dc);
            // Draw the forests 
            DrawDynamicForests(dc);
            // This part is for the ghost roads, when we dragged roads, but did not accept the changes yet.
            DrawGhostLayer(dc);
            // Daraw the cars
            DrawDynamicCars(dc);

            // Draw blinking layer when selecting station
            DrawStationBlinkLayer(dc);
            // Draw blinking layer when remove tool selected
            DrawRemoveLayer(dc);

            // Draw folating text when we buy/sell something
            DrawFloatingTexts(dc);
            // Cleanup the transforms
            //THIS IS CRUCIAL
            dc.Pop();

            // Weather render
            _weatherRenderer.DrawDynamicWeather(dc, ActualWidth, ActualHeight, 
                                                ViewModel._model.Weather.CurrentWeather, ViewModel.MapVM.Zoom);
            // Minimap render
            DrawMinimap(dc);
        }

        private void DrawRemoveLayer(DrawingContext dc)
        {
            if (ViewModel?._model == null || ViewModel?._model.Map == null) return;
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

            dc.Pop();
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
            if (!ViewModel.IsSelectingStation) return;
            var validStationPositions = ViewModel._model.Stations
                    .Where(s => ViewModel.MapVM.InvalidStationsForSelection == null || !ViewModel.MapVM.InvalidStationsForSelection.Contains(s))
                    .Select(s => s.Position);

            DrawBlinkingHighlight(dc, validStationPositions, Brushes.Gold, Brushes.Yellow);
        }
        private void DrawDynamicInfrastructure(DrawingContext dc)
        {
            if (ViewModel?._model == null || ViewModel?._model.Map == null) return;

            var bounds = ViewModel.MapVM.GetVisibleTileBounds();
            double tileSize = MapViewModel.WORLD_TILE_SIZE;

            // LOD: Same logic as in froest drawing
            bool drawDetails = ViewModel.MapVM.Zoom >= _LODOffset;
            for (int y = bounds.startY; y <= bounds.endY; y++)
            {
                for (int x = bounds.startX; x <= bounds.endX; x++)
                {
                    var staticObj = ViewModel._model.Map.GetTile(new Vector<int>(x, y)).StaticObject;

                    // Draw Animated Traffic Lights
                    if (drawDetails && staticObj is TrafficLightJunction trafficLight)
                    {
                        BitmapSource lightTexture = ViewModel.AnimationTextureProvider.GetTrafficLightFrame(trafficLight.CurrentVisualFrame);
                        //dc.DrawImage(ViewModel.TextureProvider.GetTexture(typeof(Road),15), new Rect(x * tileSize, y * tileSize, tileSize, tileSize));
                        dc.DrawImage(lightTexture, new Rect(x * tileSize, y * tileSize, tileSize, tileSize));
                    }

                    // Draw Animated Garages
                    else if (staticObj is Garage garage)
                    {
                        int frame = drawDetails ? garage.Animator.CurrentFrame : 0;

                        BitmapSource garageTexture = ViewModel.AnimationTextureProvider.GetGarageFrame(frame);

                        dc.DrawImage(garageTexture, new Rect(x * tileSize, y * tileSize, tileSize, tileSize));
                    }
                }
            }
        }
        private void DrawDynamicCars(DrawingContext dc)
        {
            foreach (var vehicle in ViewModel._model.Vehicles)
            {
                if (vehicle.IsCurrentlyRepairing)
                {
                    continue;
                }
                // Get the current frame from the Animator state machine
                string vType = vehicle.GetType().Name;
                BitmapSource vehicleTexture = ViewModel.AnimationTextureProvider.GetVehicleFrame(
                    vType,
                    vehicle.Animator.State,
                    vehicle.Animator.CurrentDirection,
                    vehicle.Animator.CurrentTurn,
                    vehicle.Animator.CurrentFrame,
                    vehicle.HueColor
                );
                int tileSizeWithOffset = MapViewModel.WORLD_TILE_SIZE - 5;

                // USE VISUAL POSITION HERE (It has the Right-Side offset and Bezier Curves applied!)
                dc.DrawImage(vehicleTexture, new Rect(
                    vehicle.Animator.VisualPosition.x * MapViewModel.WORLD_TILE_SIZE,
                    vehicle.Animator.VisualPosition.y * MapViewModel.WORLD_TILE_SIZE,
                    tileSizeWithOffset,
                    tileSizeWithOffset
                ));
            }
        }
        private void DrawDynamicForests(DrawingContext dc)
        {
            if (ViewModel?._model == null || ViewModel?._model.Map == null) return;
            // LOD: Don't draw animated trees if zoomed out too far
            if (ViewModel.MapVM.Zoom < _LODOffset) return;

            var bounds = ViewModel.MapVM.GetVisibleTileBounds();
            BitmapSource treeTexture = ViewModel.AnimationTextureProvider.GetTreeFrame(GlobalForestAnimator.CurrentFrame);

            double tileSize = MapViewModel.WORLD_TILE_SIZE;

            double treeSize = tileSize * 0.65;

            // The maximum distance we can push a tree before it hits the tile edge
            double edgeOffset = tileSize * 0.30;
            double centerOffset = edgeOffset / 2.0;

            for (int y = bounds.startY; y <= bounds.endY; y++)
            {
                for (int x = bounds.startX; x <= bounds.endX; x++)
                {
                    var staticObj = ViewModel._model.Map.GetTile(new Vector<int>(x, y)).StaticObject;

                    if (staticObj is Forest forest)
                    {
                        double pixelX = x * tileSize;
                        double pixelY = y * tileSize;

                        // 1. CREATE A PERFECT CUT-OFF BOX FOR THIS TILE
                        dc.PushClip(new RectangleGeometry(new Rect(pixelX, pixelY, tileSize, tileSize)));

                        // 2. Draw the trees
                        switch (forest.NumberOfTrees)
                        {
                            case 1: // 1 tree in the center
                                dc.DrawImage(treeTexture, new Rect(pixelX + centerOffset, pixelY + centerOffset, treeSize, treeSize));
                                break;

                            case 2: // Left and Right 
                                dc.DrawImage(treeTexture, new Rect(pixelX, pixelY + centerOffset, treeSize, treeSize));
                                dc.DrawImage(treeTexture, new Rect(pixelX + edgeOffset, pixelY + centerOffset, treeSize, treeSize));
                                break;

                            case 3: // Top-Left, Bottom-Left, Center-Right
                                dc.DrawImage(treeTexture, new Rect(pixelX, pixelY, treeSize, treeSize)); // TL
                                dc.DrawImage(treeTexture, new Rect(pixelX, pixelY + edgeOffset, treeSize, treeSize)); // BL
                                dc.DrawImage(treeTexture, new Rect(pixelX + edgeOffset, pixelY + centerOffset, treeSize, treeSize)); // CR
                                break;

                            case 4: // All 4 corners 
                                dc.DrawImage(treeTexture, new Rect(pixelX, pixelY, treeSize, treeSize)); // TL
                                dc.DrawImage(treeTexture, new Rect(pixelX + edgeOffset, pixelY, treeSize, treeSize)); // TR
                                dc.DrawImage(treeTexture, new Rect(pixelX, pixelY + edgeOffset, treeSize, treeSize)); // BL
                                dc.DrawImage(treeTexture, new Rect(pixelX + edgeOffset, pixelY + edgeOffset, treeSize, treeSize)); // BR
                                break;
                        }

                        // Crucial! If you don't Pop, the rest of the map will disappear.
                        dc.Pop();
                    }
                }
            }
        }
        private void DrawDynamicWater(DrawingContext dc)
        {
            if (ViewModel?._model == null || ViewModel?._model.Map == null) return;
            // LOD: Same logic as in froest drawing
            if (ViewModel.MapVM.Zoom < _LODOffset) return;

            var bounds = ViewModel.MapVM.GetVisibleTileBounds();
            double tileSize = MapViewModel.WORLD_TILE_SIZE;

            BitmapSource waterTexture = ViewModel.AnimationTextureProvider.GetWaterFrame(GlobalWaterAnimator.CurrentFrame);

            for (int y = bounds.startY; y <= bounds.endY; y++)
            {
                for (int x = bounds.startX; x <= bounds.endX; x++)
                {
                    var staticObj = ViewModel._model.Map.GetTile(new Vector<int>(x, y)).StaticObject;

                    // Draw water
                    if (staticObj is Water)
                    {
                        dc.DrawImage(waterTexture, new Rect(x * tileSize, y * tileSize, tileSize, tileSize));
                    }
                    // Draw water Underneath the bridge
                    else if (staticObj is Bridge bridge)
                    {
                        // Draw the animated water first
                        dc.DrawImage(waterTexture, new Rect(x * tileSize, y * tileSize, tileSize, tileSize));

                        // Then redraw the static bridge texture
                        BitmapSource bridgeTexture = ViewModel.TextureProvider.GetTexture(bridge);
                        dc.DrawImage(bridgeTexture, new Rect(x * tileSize, y * tileSize, tileSize, tileSize));
                    }
                }
            }
        }

        private void DrawGhostLayer(DrawingContext dc)
        {
            if (ViewModel.ToolBar.SelectedTool == null) return;
            if (ViewModel.ToolBar.SelectedTool.Preview == null) return;

            dc.PushOpacity(0.6);
            foreach ((var pos, var texture) in ViewModel.ToolBar.SelectedTool.Preview)
            {
                dc.DrawImage(texture, new Rect(pos.x * MapViewModel.WORLD_TILE_SIZE, pos.y * MapViewModel.WORLD_TILE_SIZE,
                                                            MapViewModel.WORLD_TILE_SIZE, MapViewModel.WORLD_TILE_SIZE));
            }
            dc.Pop();
        }

        private void DrawBackgroundChunks(DrawingContext dc, (int firstChunkRenderedX, int firstChunkRenderedY, int lastChunkRenderedX, int lastChunkRenderedY) bounds)
        {
            int chunkWorldSize = MapViewModel.CHUNK_SIZE_TILES * MapViewModel.WORLD_TILE_SIZE;//1280 now

            for (int chunkY = bounds.firstChunkRenderedY; chunkY <= bounds.lastChunkRenderedY; chunkY++)
            {
                for (int chunkX = bounds.firstChunkRenderedX; chunkX <= bounds.lastChunkRenderedX; chunkX++)
                {
                    if (ViewModel.MapVM.ChunkManager.Chunks.TryGetValue(new Vector<int>(chunkX, chunkY), out ChunkLayers? layers))
                    {
                        Rect rect = new Rect(chunkX * chunkWorldSize, chunkY * chunkWorldSize, chunkWorldSize, chunkWorldSize);

                        // Draw in Z-Order!
                        if (layers.StaticLayer != null) dc.DrawImage(layers.StaticLayer, rect);
                        if (layers.PlaceableLayer != null) dc.DrawImage(layers.PlaceableLayer, rect);
                    }
                }
            }
        }
        private void DrawMinimap(DrawingContext dc)
        {
            if (!ViewModel.IsMinimapVisible || ViewModel.MapVM.MinimapManager.MinimapTexture == null || ViewModel._model.Map == null) return;

            double mapWidthTiles = ViewModel._model.Map.Width;
            double mapHeightTiles = ViewModel._model.Map.Height;

            // Maximum width or height of the minimap
            double maxSize = 250; 
            double margin = 30;

            // Calculate rectangle size (Maintains Aspect Ratio)
            double aspect = mapWidthTiles / mapHeightTiles;
            double drawnWidth = maxSize;
            double drawnHeight = maxSize / aspect;

            if (drawnHeight > maxSize)
            {
                drawnHeight = maxSize;
                drawnWidth = maxSize * aspect;
            }

            // Position it in the Top-Right, but 50 pixels below
            Rect mapRect = new Rect(ActualWidth - drawnWidth - margin, 80, drawnWidth, drawnHeight);

            // Draw background
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(15, 20, 35)), null, mapRect);
            dc.DrawImage(ViewModel.MapVM.MinimapManager.MinimapTexture, mapRect);

            // Calculate camera indicator size, position
            double viewWidthPct = ActualWidth / (mapWidthTiles * MapViewModel.WORLD_TILE_SIZE * ViewModel.MapVM.Zoom);
            double viewHeightPct = ActualHeight / (mapHeightTiles * MapViewModel.WORLD_TILE_SIZE * ViewModel.MapVM.Zoom);

            double camXPct = ViewModel.MapVM.CameraX / (mapWidthTiles * MapViewModel.WORLD_TILE_SIZE);
            double camYPct = ViewModel.MapVM.CameraY / (mapHeightTiles * MapViewModel.WORLD_TILE_SIZE);

            Rect cameraBox = new Rect(
                mapRect.X + (camXPct * drawnWidth),
                mapRect.Y + (camYPct * drawnHeight),
                viewWidthPct * drawnWidth,
                viewHeightPct * drawnHeight
            );

            // Draw the white camera box
            dc.DrawRectangle(null, new Pen(Brushes.White, 1), cameraBox);

            // 4. DRAW A NICE BORDER AROUND THE MINIMAP
            dc.DrawRectangle(null, new Pen(Brushes.White, 2), mapRect);
        }
        private void DrawFloatingTexts(DrawingContext dc)
        {
            if (ViewModel.EffectsManager == null) return;

            foreach (var ft in ViewModel.EffectsManager.ActiveTexts.ToList())
            {
                // 1. Create the formatted text
                FormattedText formattedText = new FormattedText(
                    ft.Text,
                    System.Globalization.CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight,
                    ArcadeTypeface,
                    20,
                    ft.Color,
                    VisualTreeHelper.GetDpi(this).PixelsPerDip);

                // 2. Position the text
                // We multiply by WORLD_TILE_SIZE because ft.Position is in grid coordinates
                double x = ft.Position.x * MapViewModel.WORLD_TILE_SIZE - (formattedText.Width / 2);
                double y = ft.Position.y * MapViewModel.WORLD_TILE_SIZE - formattedText.Height;

                // 3. Draw with opacity
                dc.PushOpacity(ft.Opacity);
                dc.DrawText(formattedText, new Point(x, y));
                dc.Pop();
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
    }
}
