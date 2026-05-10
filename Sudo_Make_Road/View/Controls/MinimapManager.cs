using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.Renderers
{
    public class MinimapManager
    {
        public WriteableBitmap? MinimapTexture { get; private set; }

        public void GenerateMinimap(Map map)
        {
            int width = map.Width;
            int height = map.Height;

            WriteableBitmap bmp = new WriteableBitmap(width, height, 96, 96, PixelFormats.Bgra32, null);

            int stride = width * 4;
            byte[] pixels = new byte[height * stride];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    var staticObj = map.GetTile(new Vector<int>(x, y)).StaticObject;
                    SetPixelColor(pixels, x, y, stride, staticObj);
                }
            }

            bmp.WritePixels(new Int32Rect(0, 0, width, height), pixels, stride, 0);
            MinimapTexture = bmp;
        }

        public void UpdateTile(Vector<int> pos, IStaticObject newObj)
        {
            if (MinimapTexture == null) return;

            byte[] pixel = new byte[4];
            SetPixelColor(pixel, 0, 0, 4, newObj); // Write to a 1x1 array

            // Update exactly 1 pixel instantly
            Application.Current.Dispatcher.InvokeAsync(() =>
            {
                if (MinimapTexture != null)
                {
                    MinimapTexture.WritePixels(new Int32Rect(pos.x, pos.y, 1, 1), pixel, 4, 0);
                }
            });
        }

        private void SetPixelColor(byte[] array, int x, int y, int stride, IStaticObject staticObj)
        {
            byte r, g, b;

            if (staticObj is Water) { r = 74; g = 115; b = 158; }
            else if (staticObj is Grass) { r = 98; g = 102; b = 51; }
            else if (staticObj is Forest) { r = 100; g = 125; b = 85; }
            else if (staticObj is Road || staticObj is Bridge) { r = 169; g = 104; b = 104; }
            else { r = 220; g = 100; b = 50; } // Cities, Garages, Stations, Industrial buildings

            int index = (y * stride) + (x * 4);
            array[index] = b;       // Blue
            array[index + 1] = g;   // Green
            array[index + 2] = r;   // Red
            array[index + 3] = 255; // Alpha
        }
    }
}