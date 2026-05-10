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
            PreloadVehicle("Bus", 6, 6, 27);
            PreloadVehicle("MetallurgyTruck");
            PreloadVehicle("AgriTruck", 6, 6, 14);
            LoadSequence("Forest_Tree", "Assets/Images/Animations/Forest/Tree", 6);
            LoadSequence("Garage_Anim", "Assets/Images/Animations/Garage/garage", 6);
            LoadSequence("TrafficLight", "Assets/Images/Animations/TrafficLight/traffic_light", 5);
            //LoadSequence("Water_Anim", "Assets/Images/Animations/Water/water", 16);
            LoadSequence("Water_Anim", "Assets/Images/Animations/Water/water_", 8);
        }

        private void PreloadVehicle(string vehicleName, int driveFrameCount = 12, int turnFrameCount = 12, int loadFrameCount = 12)
        {
            string basePath = $"Assets/Images/Animations/Vehicle/{vehicleName}";

            // 1. Driving (4 directions)
            foreach (Direction dir in Enum.GetValues(typeof(Direction)))
            {
                LoadSequence($"{vehicleName}_Hue230_{AnimState.Driving}_{dir}", $"{basePath}/Drive_{dir}", driveFrameCount);
            }

            // 2. Turning (8 types)
            foreach (TurnType turn in Enum.GetValues(typeof(TurnType)))
            {
                if (turn == TurnType.None) continue;
                LoadSequence($"{vehicleName}_Hue230_{AnimState.Turning}_{turn}", $"{basePath}/Turn_{turn}", turnFrameCount);
            }

            // 3. Loading
            LoadSequence($"{vehicleName}_Hue230_{AnimState.Loading}_Station", $"{basePath}/Loading", loadFrameCount);
        }

        private void LoadSequence(string key, string pathPrefix, int frameCount)
        {
            BitmapSource[] frames = new BitmapSource[frameCount];
            for (int i = 0; i < frameCount; i++)
            {
                frames[i] = _baseProvider.LoadTexture($"{pathPrefix}_{i}.png", new(128, 128));
            }
            _animCache.TryAdd(key, frames);
        }
        public BitmapSource GetVehicleFrame(string vehicleType, AnimState state, Direction dir, TurnType turn, int frameIndex, double targetHue)
        {
            if (state == AnimState.Turning && turn == TurnType.None)
                state = AnimState.Driving;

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
                return frames[Math.Clamp(frameIndex, 0, frames.Length-1)];
            }

            // IF WE ARE HERE: The player just bought a brand new color! 
            // We need to generate it on the fly from the base blue frames.
            string baseKey = $"{vehicleType}_Hue230_{stateKey}";

            // If the base blue isn't loaded, return void
            if (!_animCache.TryGetValue(baseKey, out var baseFrames))
                return _baseProvider.GetTexture(typeof(void));

            // Generate the new frame sequence
            int frameCount = baseFrames.Length;
            BitmapSource[] recoloredFrames = new BitmapSource[frameCount];
            for (int i = 0; i < frameCount; i++)
            {
                recoloredFrames[i] = ImageRecolorer.RecolorImage(baseFrames[i], targetHue);
            }

            // Cache it forever so we NEVER do this math again for this color!
            _animCache.TryAdd(fullKey, recoloredFrames);

            return recoloredFrames[Math.Clamp(frameIndex, 0, frameCount - 1)];
        }
        public BitmapSource GetTreeFrame(int frameIndex)
        {
            if (_animCache.TryGetValue("Forest_Tree", out var frames))
            {
                return frames[Math.Clamp(frameIndex, 0, frames.Length - 1)];
            }
            return _baseProvider.GetTexture(typeof(void));
        }
        public BitmapSource GetWaterFrame(int frameIndex)
        {
            if (_animCache.TryGetValue("Water_Anim", out var frames))
                //return frames[Math.Clamp(frameIndex, 0, 15)];
                return frames[Math.Clamp(frameIndex, 0, 8)];

            return _baseProvider.GetTexture(typeof(void));
        }
        public BitmapSource GetGarageFrame(int frameIndex)
        {
            if (_animCache.TryGetValue("Garage_Anim", out var frames))
                return frames[Math.Clamp(frameIndex, 0, 5)];
            return _baseProvider.GetTexture(typeof(void));
        }
        public BitmapSource GetTrafficLightFrame(int frameIndex)
        {
            if (_animCache.TryGetValue("TrafficLight", out var frames))
                return frames[Math.Clamp(frameIndex, 0, 4)];

            return _baseProvider.GetTexture(typeof(void));
        }
    }
}
