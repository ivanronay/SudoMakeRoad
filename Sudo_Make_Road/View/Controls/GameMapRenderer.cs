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
            dc.DrawRectangle(Brushes.Black, null, new Rect(0, 0, ActualWidth, ActualHeight));


            //This will do any (Affin) transformation (Translate, Scale, Rotate)
            //DirectX has fix for zoom 😁
            //dc.PushTransform(new ScaleTransform(ViewModel.MapVM.Zoom, ViewModel.MapVM.Zoom));
            //dc.PushTransform(new TranslateTransform(-ViewModel.MapVM.CameraX, -ViewModel.MapVM.CameraY));

            TransformGroup cameraTransform = new TransformGroup();
            cameraTransform.Children.Add(new TranslateTransform(-ViewModel.MapVM.CameraX, -ViewModel.MapVM.CameraY));
            cameraTransform.Children.Add(new ScaleTransform(ViewModel.MapVM.Zoom, ViewModel.MapVM.Zoom));
            dc.PushTransform(cameraTransform);

            //Im not sure this copy is worth it.
            int tileSize = ViewModel.MapVM.TILE_SIZE;
            var map = ViewModel._model.Map;

            // Calculate what is on the screen
            double visibleWorldWidth = ActualWidth / ViewModel.MapVM.Zoom;
            double visibleWorldHeight = ActualHeight / ViewModel.MapVM.Zoom;

            int startCol = Math.Max(0, (int)(ViewModel.MapVM.CameraX / tileSize));
            int startRow = Math.Max(0, (int)(ViewModel.MapVM.CameraY / tileSize));

            int endCol = Math.Min(map.Width - 1, (int)((ViewModel.MapVM.CameraX + visibleWorldWidth) / tileSize));
            int endRow = Math.Min(map.Height - 1, (int)((ViewModel.MapVM.CameraY + visibleWorldHeight) / tileSize));

            // 4. DRAW! (Map AKA first layer)
            for (int y = startRow; y <= endRow; y++)
            {
                for (int x = startCol; x <= endCol; x++)
                {
                    // We get only the bitmap. (math is deleted)
                    BitmapSource texture = ViewModel.TextureProvider.GetTexture(map[x, y].StaticObject);
                    dc.DrawImage(texture, new Rect(x * tileSize, y * tileSize, tileSize, tileSize));
                    //dc.DrawImage(texture, new Rect(x * tileSize, y * tileSize, tileSize + 0.5, tileSize + 0.5));
                }
            }

            foreach (var vehicle in ViewModel._model.Vehicles)
            {
                // Optional Culling: Only draw the car if it's currently on the screen
                BitmapSource vehicleTexture = ViewModel.TextureProvider.GetTexture(vehicle.GetType());
                dc.DrawImage(vehicleTexture, new Rect(vehicle.Position.x * tileSize, vehicle.Position.y * tileSize, tileSize, tileSize));
            }
            // Cleanup the transforms
            //THIS IS CRUCIAL
            //dc.Pop();
            dc.Pop();
        }
    }
}