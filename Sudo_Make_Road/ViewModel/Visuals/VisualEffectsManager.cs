using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Visuals;
using System.Windows.Media;

namespace Sudo_Make_Road.ViewModel.Visuals
{
    public class VisualEffectsManager
    {
        // Use a list to track active floating texts
        private readonly List<FloatingText> _activeTexts = new();
        private readonly object _lock = new();

        public IReadOnlyList<FloatingText> ActiveTexts => _activeTexts;

        public void SpawnEconomyText(Vector<double> worldPos, int amount, bool isPositive)
        {
            lock (_lock)
            {
                string text = isPositive ? $"+{amount}" : $"-{amount}";
                Brush color = isPositive ? Brushes.LimeGreen : Brushes.Red;

                _activeTexts.Add(new FloatingText(worldPos, text, color));
            }
        }

        public void Update(double deltaTime)
        {
            double animationSpeed = 0.5 * deltaTime;
            lock (_lock)
            {
                for (int i = _activeTexts.Count - 1; i >= 0; i--)
                {
                    var ft = _activeTexts[i];
                    ft.Age += animationSpeed;

                    // 1. Move upwards
                    ft.Position = new Vector<double>(ft.Position.x, ft.Position.y + ft.VelocityY * animationSpeed);

                    // 2. Fade out (Linear fade based on lifetime)
                    ft.Opacity = 1.0 - (ft.Age / ft.LifeTime);

                    // 3. Remove if dead
                    if (ft.Age >= ft.LifeTime)
                    {
                        _activeTexts.RemoveAt(i);
                    }
                }
            }
        }
    }
}