#region Referances
// https://learn.microsoft.com/en-us/dotnet/api/system.windows.uielement.onrender?view=windowsdesktop-10.0
// https://learn.microsoft.com/en-us/dotnet/api/system.windows.media.drawingcontext?view=windowsdesktop-10.0
// Transforms
// https://learn.microsoft.com/en-us/dotnet/api/system.windows.media.renderoptions.bitmapscalingmode?view=windowsdesktop-10.0
// No more pixelated things
// https://learn.microsoft.com/en-us/dotnet/desktop/wpf/graphics-multimedia/wpf-graphics-rendering-overview
#endregion
using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.ViewModel;
using Sudo_Make_Road.ViewModel.ForViews; // Ensure your namespaces match

namespace Sudo_Make_Road
{
    public class GameMapRenderer : FrameworkElement
    {
        //THIS IS SOME KIND OF BLACK MAGIC
        //binds ViewModel directly to XAML
        public static readonly DependencyProperty ViewModelProperty =
        DependencyProperty.Register("ViewModel", typeof(GameViewModel), typeof(GameMapRenderer),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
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
            RenderOptions.SetBitmapScalingMode(this, BitmapScalingMode.NearestNeighbor);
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


            //This will do any (Affin) transformation (Translate, Scale, Rotate)
            //DirectX has fix for zoom 😁
            //dc.PushTransform(new ScaleTransform(ViewModel.MapVM.Zoom, ViewModel.MapVM.Zoom));
            //dc.PushTransform(new TranslateTransform(-ViewModel.MapVM.CameraX, -ViewModel.MapVM.CameraY));

            TransformGroup cameraTransform = new TransformGroup();
            cameraTransform.Children.Add(new TranslateTransform(-ViewModel.MapVM.CameraX, -ViewModel.MapVM.CameraY));
            cameraTransform.Children.Add(new ScaleTransform(ViewModel.MapVM.Zoom, ViewModel.MapVM.Zoom));
            dc.PushTransform(cameraTransform);

            // We burn in 128, it might be a bad idea
            // What the default resolution will be.
            int defaultTileResolution = 128;
            int WORLD_CHUNK_SIZE = 10 * defaultTileResolution; // 1280.0
            var map = ViewModel._model.Map;

            // Calculate what is on the screen
            double visibleWorldWidth  = ActualWidth  / ViewModel.MapVM.Zoom;
            double visibleWorldHeight = ActualHeight / ViewModel.MapVM.Zoom;

            int firstChunkRenderedX = Math.Max(0, (int)(ViewModel.MapVM.CameraX / WORLD_CHUNK_SIZE));
            int firstChunkRenderedY = Math.Max(0, (int)(ViewModel.MapVM.CameraY / WORLD_CHUNK_SIZE));

            int lastPhisicalChunkX = (map.Width  / MapViewModel.CHUNK_SIZE_TILES) - 1;
            int lastPhisicalChunkY = (map.Height / MapViewModel.CHUNK_SIZE_TILES) - 1;

            int lastChunkRenderedX = Math.Min(lastPhisicalChunkX, (int)((ViewModel.MapVM.CameraX + visibleWorldWidth)  / WORLD_CHUNK_SIZE));
            int lastChunkRenderedY = Math.Min(lastPhisicalChunkY, (int)((ViewModel.MapVM.CameraY + visibleWorldHeight) / WORLD_CHUNK_SIZE));

            // 4. DRAW! (Map AKA first layer)
            for (int chunkY = firstChunkRenderedY; chunkY <= lastChunkRenderedY; chunkY++)
            {
                for (int chunkX = firstChunkRenderedX; chunkX <= lastChunkRenderedX; chunkX++)
                {
                    if(ViewModel.MapVM.Chunks.TryGetValue(new (chunkX, chunkY), out ImageSource chunkTexture))
                    {
                        dc.DrawImage(chunkTexture, new Rect(chunkX * WORLD_CHUNK_SIZE, chunkY * WORLD_CHUNK_SIZE, WORLD_CHUNK_SIZE, WORLD_CHUNK_SIZE));
                    }
                    //dc.DrawImage(texture, new Rect(x * tileSize, y * tileSize, tileSize + 0.5, tileSize + 0.5));
                }
            }

            //This part is for the ghost roads, when we dragged roads, but did not accept the changes yet.
            if (ViewModel.MapVM.DrawnRoads != null)
            {
                // Opacity to 60 -> player will see a ghost layer of roads that he created.
                dc.PushOpacity(0.6);

                foreach( var drawnTile in ViewModel.MapVM.DrawnRoads)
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

            foreach (var vehicle in ViewModel._model.Vehicles)
            {
                // Optional Culling: Only draw the car if it's currently on the screen
                BitmapSource vehicleTexture = ViewModel.TextureProvider.GetTexture(vehicle.GetType());
                dc.DrawImage(vehicleTexture, new Rect(vehicle.Position.x * defaultTileResolution, vehicle.Position.y * defaultTileResolution, defaultTileResolution, defaultTileResolution));
            }
            // Cleanup the transforms
            //THIS IS CRUCIAL
            //dc.Pop();
            dc.Pop();
        }
    }
}