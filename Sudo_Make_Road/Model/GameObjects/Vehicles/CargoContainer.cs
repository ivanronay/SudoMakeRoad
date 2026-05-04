using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.Types.Enums;
using System;

namespace Sudo_Make_Road.Model.GameObjects.Vehicles
{
    public class CargoContainer
    {
        public GoodsType Type { get; private set; }
        public int Count { get; private set; }
        public int Capacity { get; private set; }
        public bool HasType { get; private set; }
        public Station Origin { get; private set; }
        public event Action CargoChanged;

        public CargoContainer(int capacity)
        {
            Capacity = capacity;
            Count = 0;
            HasType = false;
        }

        public int FreeSpace => Math.Max(0, Capacity - Count);

        public void Load(GoodsType type, int amount, Station origin)
        {
            Type = type;
            HasType = true;
            Count += amount;
            Origin = origin;
            CargoChanged?.Invoke();
        }

        public void Unload()
        {
            Count = 0;
            HasType = false;
            Origin = null;
            CargoChanged?.Invoke();
        }

        public void Unload(int amount)
        {
            Count -= amount;
            if (Count <= 0)
            {
                Count = 0;
                HasType = false;
                Origin = null;
            }
            CargoChanged?.Invoke();
        }
    }
}
