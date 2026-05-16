using System;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.TextureHandling
{
    public static class ImageRecolorer
    {
        private static Random random = new Random();
        private static double Epsilon = 0.0000000001;
        // The blacklist (dark and purple colors)
        private static readonly HashSet<string> Blacklist = new(StringComparer.OrdinalIgnoreCase)
        {
            "2a343a", "313c44", "21292f", "2a333a", "20282f", "161c20", "212a2f", "151c20",
            "29323a", "2f3a44", "2e3944", "313d44", "1d252f", "262f3a", "2b333a", "21282f",
            "252f3a", "242e3a", "35414c", "2c3744", "29333a", "36434c", "29343a", "281f41",
            "0d0819", "292144", "2a2247", "161129", "292146", "281f40", "140e23", "261e3f",
            "251d3e", "271e40", "150f24", "3a305e", "292043", "17112a", "16112a", "2e1f01",
            "161128", "18122c", "17122b", "241c43", "01010d", "01010f", "010119", "010116",
            "01010b", "010115", "010111",
            "3a3a50", "46465e", "565972", "6c6e85", "8fa1c8", "9da3b7", "7e6151", "a4bbd5", "bad2e0", "8b8bab", "7d7f99", "838897"
        };

        public static BitmapSource RecolorImage(BitmapSource baseImage, double targetHue)
        {
            if (baseImage.Format != PixelFormats.Bgra32)
                baseImage = new FormatConvertedBitmap(baseImage, PixelFormats.Bgra32, null, 0);

            int width = baseImage.PixelWidth;
            int height = baseImage.PixelHeight;
            int stride = width * 4;
            byte[] pixelData = new byte[height * stride];

            baseImage.CopyPixels(pixelData, stride, 0);

            // Loop through pixels (Blue, Green, Red, Alpha)
            for (int i = 0; i < pixelData.Length; i += 4)
            {
                byte b = pixelData[i];
                byte g = pixelData[i + 1];
                byte r = pixelData[i + 2];
                byte a = pixelData[i + 3];

                if (a == 0) continue; // Ignore transparency

                string hexKey = $"{r:X2}{g:X2}{b:X2}";

                if (!Blacklist.Contains(hexKey))
                {
                    RgbToHsv(r, g, b, out double hue, out double sat, out double val);

                    // Search the blue colors
                    if (hue >= 212 && hue <= 246 && val > 0.06 && sat > 0.05)
                    {
                        double newHue = targetHue; // dynamic targetHue
                        double newSat = sat;
                        double newVal = val;
                        if (val < 0.5)
                        {
                            newSat = Math.Min(1.0, sat * 1.3);
                            newVal = val + 0.22;
                        }

                        HsvToRgb(newHue, newSat, newVal, out byte newR, out byte newG, out byte newB);

                        pixelData[i] = newB;
                        pixelData[i + 1] = newG;
                        pixelData[i + 2] = newR;
                    }
                }
            }

            // Create new image from the modified bytes
            var newImage = WriteableBitmap.Create(width, height, baseImage.DpiX, baseImage.DpiY, PixelFormats.Bgra32, null, pixelData, stride);
            newImage.Freeze(); // CRITICAL for WPF performance and cross-thread access!
            return newImage;
        }

        // --- Standard HSV Math Helpers ---
        private static void RgbToHsv(byte r, byte g, byte b, out double h, out double s, out double v)
        {
            double rd = r / 255.0, gd = g / 255.0, bd = b / 255.0;
            double max = Math.Max(rd, Math.Max(gd, bd));
            double min = Math.Min(rd, Math.Min(gd, bd));
            double delta = max - min;
            v = max;
            s = max < Epsilon ? 0 : delta / max;
            if (delta < Epsilon)
            {
                h = 0;
            }
            else if (Math.Abs(max - rd) < Epsilon)
            {
                h = 60 * (((gd - bd) / delta) % 6);
            }
            else if (Math.Abs(max - gd) < Epsilon)
            {
                h = 60 * (((bd - rd) / delta) + 2);
            }
            else
            {
                h = 60 * (((rd - gd) / delta) + 4);
            }

            if (h < 0) h += 360;
        }

        private static void HsvToRgb(double h, double s, double v, out byte r, out byte g, out byte b)
        {
            double c = v * s;
            double x = c * (1 - Math.Abs((h / 60) % 2 - 1));
            double m = v - c;
            double rd = 0, gd = 0, bd = 0;
            if (h >= 0 && h < 60) { rd = c; gd = x; bd = 0; }
            else if (h >= 60 && h < 120) { rd = x; gd = c; bd = 0; }
            else if (h >= 120 && h < 180) { rd = 0; gd = c; bd = x; }
            else if (h >= 180 && h < 240) { rd = 0; gd = x; bd = c; }
            else if (h >= 240 && h < 300) { rd = x; gd = 0; bd = c; }
            else if (h >= 300 && h < 360) { rd = c; gd = 0; bd = x; }
            r = (byte)((rd + m) * 255);
            g = (byte)((gd + m) * 255);
            b = (byte)((bd + m) * 255);
        }
    }
}