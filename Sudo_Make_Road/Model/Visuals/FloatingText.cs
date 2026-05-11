using Sudo_Make_Road.Model.Types;
using System.Windows.Media;

namespace Sudo_Make_Road.Model.Visuals
{
    public class FloatingText
    {
        public Vector<double> Position { get; set; }
        public string Text { get; set; }
        public Brush Color { get; set; }
        public double Opacity { get; set; } = 1.0;
        public double LifeTime { get; set; } = 1.5; // Seconds until it vanishes
        public double Age { get; set; } = 0;
        public double VelocityY { get; set; } = -1.0; // Floats upwards

        public FloatingText(Vector<double> pos, string text, Brush color)
        {
            Position = pos;
            Text = text;
            Color = color;
        }
    }
}