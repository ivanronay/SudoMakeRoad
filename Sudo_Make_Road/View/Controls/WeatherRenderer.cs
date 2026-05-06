using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.ViewModel.TextureHandling;
using System.Diagnostics;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.View.Controls
{
    public enum WeatherType { Clear, Raining, Snowing, HeavyRaining, HeavySnowing }

    public class WeatherRenderer
    {
        private ImageBrush? _rainBrush;
        private ImageBrush? _snowBrush;
        private ImageBrush? _heavyRainBrush;
        private ImageBrush? _heavySnowBrush;

        private Stopwatch _uiStopwatch;
        private long _lastFrameTime = 0;

        private double _rainOffsetX = 0;
        private double _rainOffsetY = 0;
        private double _snowOffsetY = 0;
        private double _globalTime = 0;
        private double _textureSize = 512;

        public WeatherRenderer(TextureProvider textureProvider)
        {
            _uiStopwatch = Stopwatch.StartNew();
            InitializeWeather(textureProvider);
        }

        private void InitializeWeather(TextureProvider provider)
        {
            // Setup Rain Brush
            BitmapSource rainTexture = provider.LoadTexture("Assets/Images/Weather/RainOverlay.png", new(512, 512));
            _rainBrush = new ImageBrush(rainTexture)
            {
                TileMode = TileMode.Tile,
                ViewportUnits = BrushMappingMode.Absolute,
                Viewport = new Rect(0, 0, 512, 512)
            };

            BitmapSource heavyRainTexture = provider.LoadTexture("Assets/Images/Weather/HeavyRainOverlay.png", new(512, 512));
            _heavyRainBrush = new ImageBrush(heavyRainTexture)
            {
                TileMode = TileMode.Tile,
                ViewportUnits = BrushMappingMode.Absolute,
                Viewport = new Rect(0, 0, 512, 512)
            };

            // Setup Snow Brush
            BitmapSource snowTexture = provider.LoadTexture("Assets/Images/Weather/SnowOverlay.png", new(512, 512));
            _snowBrush = new ImageBrush(snowTexture)
            {
                TileMode = TileMode.Tile,
                ViewportUnits = BrushMappingMode.Absolute,
                Viewport = new Rect(0, 0, 512, 512)
            };

            BitmapSource heavySnowTexture = provider.LoadTexture("Assets/Images/Weather/HeavySnowOverlay.png", new(512, 512));
            _heavySnowBrush = new ImageBrush(heavySnowTexture)
            {
                TileMode = TileMode.Tile,
                ViewportUnits = BrushMappingMode.Absolute,
                Viewport = new Rect(0, 0, 512, 512)
            };
        }

        public void DrawDynamicWeather(DrawingContext dc, double screenWidth, double screenHeight, WeatherType currentWeather, double cameraZoom)
        {
            if (currentWeather == WeatherType.Clear) return;
            if (_rainBrush == null || _snowBrush == null || _heavyRainBrush == null || _heavySnowBrush == null) return;

            // Calculate UI Delta Time for smooth 60FPS falling
            long currentFrameTime = _uiStopwatch.ElapsedMilliseconds;
            double deltaTime = (currentFrameTime - _lastFrameTime) / 1000.0;
            _lastFrameTime = currentFrameTime;

            Rect screenRect = new Rect(0, 0, screenWidth, screenHeight);

            // Scaling, so zoom will work
            double scaledSize = 512 * cameraZoom;

            if (currentWeather == WeatherType.Raining || currentWeather == WeatherType.HeavyRaining)
            {
                // Rain falls fast and slightly slanted
                _rainOffsetY = (_rainOffsetY + deltaTime * 1200) % _textureSize;

                _rainOffsetX -= deltaTime * 600;
                if (_rainOffsetY < 0) _rainOffsetY += _textureSize;

                dc.PushOpacity(0.1);
                dc.DrawRectangle(Brushes.LightCyan, null, screenRect);
                dc.Pop();
                
                if (currentWeather == WeatherType.Raining)
                {
                    _rainBrush.Viewport = new Rect(0, 0, _textureSize * cameraZoom, _textureSize * cameraZoom);
                    _rainBrush.Transform = new TranslateTransform(_rainOffsetX * cameraZoom, _rainOffsetY * cameraZoom);
                    dc.DrawRectangle(_rainBrush, null, screenRect);
                }
                else if (currentWeather == WeatherType.HeavyRaining)
                {
                    _rainBrush.Viewport = new Rect(0, 0, _textureSize * cameraZoom, _textureSize * cameraZoom);
                    _heavyRainBrush.Transform = new TranslateTransform(_rainOffsetX * cameraZoom, _rainOffsetY * cameraZoom);
                    dc.DrawRectangle(_heavyRainBrush, null, screenRect);
                }

            }
            else if (currentWeather == WeatherType.Snowing || currentWeather == WeatherType.HeavySnowing)
            {
                // Snow falls slowly
                _snowOffsetY += deltaTime * 670;
                if (_snowOffsetY >= 512) _snowOffsetY -= 512;

                _globalTime += deltaTime;

                // Math.Sin makes the snow gently drift left and right!
                double swayAmount = Math.Sin(_globalTime * 2.0) * 30;
                dc.PushOpacity(0.17);
                dc.DrawRectangle(Brushes.White, null, screenRect);
                dc.Pop();

                if (currentWeather == WeatherType.Snowing)
                {
                    _snowBrush.Viewport = new Rect(0, 0, scaledSize, scaledSize);
                    _snowBrush.Transform = new TranslateTransform(swayAmount * cameraZoom, _snowOffsetY * cameraZoom);
                    dc.PushOpacity(0.8);
                    dc.DrawRectangle(_snowBrush, null, screenRect);
                    dc.Pop();
                }
                else if (currentWeather == WeatherType.HeavySnowing)
                {
                    _heavySnowBrush.Viewport = new Rect(0, 0, scaledSize, scaledSize);
                    _heavySnowBrush.Transform = new TranslateTransform(swayAmount * cameraZoom, _snowOffsetY * cameraZoom); 
                    dc.PushOpacity(0.8);
                    dc.DrawRectangle(_heavySnowBrush, null, screenRect);
                    dc.Pop();
                }

            }
        }
    }
}
