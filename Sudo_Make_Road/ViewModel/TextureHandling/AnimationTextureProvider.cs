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
                LoadSequence($"{vehicleName}_Hue230_{AnimState.Driving}_{dir}", $"{basePath}/Drive_{dir}");
            }

            // 2. Turning (8 types)
            foreach (TurnType turn in Enum.GetValues(typeof(TurnType)))
            {
                if (turn == TurnType.None) continue;
                LoadSequence($"{vehicleName}_Hue230_{AnimState.Turning}_{turn}", $"{basePath}/Turn_{turn}");
            }

            // 3. Loading
            LoadSequence($"{vehicleName}_Hue230_{AnimState.Loading}_Station", $"{basePath}/Loading");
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

        //public BitmapSource GetFrame(string vehicleType, AnimState state, Direction dir, TurnType turn, int frameIndex)
        //{
        //    if (state == AnimState.Turning && turn == TurnType.None)
        //    {
        //        state = AnimState.Driving;
        //    }

        //    string key = state switch
        //    {
        //        AnimState.Turning => $"{vehicleType}_{state}_{turn}",
        //        AnimState.Loading => $"{vehicleType}_{state}_Station",
        //        _ => $"{vehicleType}_{AnimState.Driving}_{dir}" // Idle uses the Driving sprite, just frozen
        //    };

        //    if (_animCache.TryGetValue(key, out var frames))
        //    {
        //        return frames[Math.Clamp(frameIndex, 0, 11)];
        //    }

        //    // Fallback to void texture
        //    return _baseProvider.GetTexture(typeof(void));
        //}


        public BitmapSource GetFrame(string vehicleType, AnimState state, Direction dir, TurnType turn, int frameIndex, double targetHue)
        {
            if (state == AnimState.Turning && turn == TurnType.None)
                state = AnimState.Driving;

            // E.g., "Truck_Hue50_Driving_North"
            string stateKey = state switch
            {
                AnimState.Turning => $"{state}_{turn}",
                AnimState.Loading => $"{state}_Station",
                _ => $"{AnimState.Driving}_{dir}"
            };

            // The full unique key for this vehicle type, color, and state
            string fullKey = $"{vehicleType}_Hue{targetHue}_{stateKey}";

            // If we already generated this color before, just return it!
            if (_animCache.TryGetValue(fullKey, out var frames))
            {
                return frames[Math.Clamp(frameIndex, 0, 11)];
            }

            // IF WE ARE HERE: The player just bought a brand new color! 
            // We need to generate it on the fly from the base blue frames.
            string baseKey = $"{vehicleType}_Hue230_{stateKey}";

            // If the base blue isn't loaded, return void
            if (!_animCache.TryGetValue(baseKey, out var baseFrames))
                return _baseProvider.GetTexture(typeof(void));

            // Generate the new 12-frame sequence
            BitmapSource[] recoloredFrames = new BitmapSource[12];
            for (int i = 0; i < 12; i++)
            {
                recoloredFrames[i] = ImageRecolorer.RecolorImage(baseFrames[i], targetHue);
            }

            // Cache it forever so we NEVER do this math again for this color!
            _animCache.TryAdd(fullKey, recoloredFrames);

            return recoloredFrames[Math.Clamp(frameIndex, 0, 11)];
        }
    }
}
