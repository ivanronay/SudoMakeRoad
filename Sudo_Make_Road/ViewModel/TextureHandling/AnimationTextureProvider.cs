using Sudo_Make_Road.Model.Types;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.TextureHandling
{
    public class AnimationTextureProvider
    {
        // Key format: "VehicleTypeName_State_DirectionOrTurn" -> Array of 12 frames
        private readonly ConcurrentDictionary<string, BitmapSource[]> _animCache = new();
        private readonly TextureProvider _baseProvider; // Reuse base loader (GetTexture, LoadTexture)

        public AnimationTextureProvider(TextureProvider baseProvider)
        {
            _baseProvider = baseProvider;
            PreloadVehicle("Truck");
            //PreloadVehicle("Bus");
        }

        private void PreloadVehicle(string vehicleName)
        {
            string basePath = $"Assets/Images/Animations/Vehicle/{vehicleName}";

            // 1. Driving (4 directions)
            foreach (Direction dir in Enum.GetValues(typeof(Direction)))
            {
                LoadSequence($"{vehicleName}_{AnimState.Driving}_{dir}", $"{basePath}/Drive_{dir}");
            }

            // 2. Turning (8 types)
            foreach (TurnType turn in Enum.GetValues(typeof(TurnType)))
            {
                if (turn == TurnType.None) continue;
                LoadSequence($"{vehicleName}_{AnimState.Turning}_{turn}", $"{basePath}/Turn_{turn}");
            }

            // 3. Loading
            LoadSequence($"{vehicleName}_{AnimState.Loading}_Station", $"{basePath}/Loading");
        }

        private void LoadSequence(string key, string pathPrefix)
        {
            BitmapSource[] frames = new BitmapSource[12];
            for (int i = 0; i < 12; i++)
            {
                // Loads temp names like Assets/Images/Animations/Vehicle/Truck/Drive_North_0.png
                frames[i] = _baseProvider.LoadTexture($"{pathPrefix}_{i}.png");
            }
            _animCache.TryAdd(key, frames);
        }

        public BitmapSource GetFrame(string vehicleType, AnimState state, Direction dir, TurnType turn, int frameIndex)
        {
            if (state == AnimState.Turning && turn == TurnType.None)
            {
                state = AnimState.Driving;
            }

            string key = state switch
            {
                AnimState.Turning => $"{vehicleType}_{state}_{turn}",
                AnimState.Loading => $"{vehicleType}_{state}_Station",
                _ => $"{vehicleType}_{AnimState.Driving}_{dir}" // Idle uses the Driving sprite, just frozen
            };

            if (_animCache.TryGetValue(key, out var frames))
            {
                return frames[Math.Clamp(frameIndex, 0, 11)];
            }

            // Fallback to void texture
            return _baseProvider.GetTexture(typeof(void));
        }
    }
}
