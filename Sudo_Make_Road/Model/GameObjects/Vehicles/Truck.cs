using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road.Model.GameObjects.Vehicles
{
    public class Truck : Vehicle
    {
        private GoodsType _cargoType;
        private readonly VehicleIndustryType _industryType;
        private int _cargoCount;
        public Truck(VehicleIndustryType industryType) : base()
        {
            _industryType = industryType;
        }
        public override bool IsStationCompatible(Station station)
        {
            return (_industryType, station.BoundedStructure) switch
            {
                (VehicleIndustryType.Agri_Food, Farm) => true,
                (VehicleIndustryType.Agri_Food, Bakery) => true,
                (VehicleIndustryType.Metallurgy, Mine) => true,
                (VehicleIndustryType.Metallurgy, IronSmelter) => true,
                (VehicleIndustryType.Metallurgy, RailFactory) => true,
                _ => false
            };
        }
        public override Vehicle Clone()
        {
            return new Truck(this._industryType);
        }
    }
}
