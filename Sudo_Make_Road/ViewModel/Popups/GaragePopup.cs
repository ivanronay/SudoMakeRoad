using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.ViewModel.ViewModels;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Sudo_Make_Road.ViewModel.Popups
{
    public class GaragePopup : ViewModelBase, IPopup
    {
        private readonly GameViewModel _gameVM;
        private readonly Garage _garage;

        public string Name => "Garage";
        public ObservableCollection<VehicleOption> AvailableVehicles { get; } = new();
        public DelegateCommand BuyVehicleCommand { get; }
        // 0=Red, 15=Orange, 45=Gold, 100=Olive, 130=Green, 180=Cyan, 220=Blue, 260=Purple, 300=Pink, 340=Crimson
        private int[] _beautifulHues = new int[] { 0, 15, 45, 100, 130, 180, 220, 260, 300, 340 };

        public GaragePopup(Garage garage, GameViewModel gameViewModel)
        {
            _garage = garage;
            _gameVM = gameViewModel;

            // Define the 3 vehicle types
            AvailableVehicles.Add(new VehicleOption("City Bus", () => new Bus()));
            AvailableVehicles.Add(new VehicleOption("Agri-Truck", () => new Truck(VehicleIndustryType.Agri_Food)));
            AvailableVehicles.Add(new VehicleOption("Metal-Truck", () => new Truck(VehicleIndustryType.Metallurgy)));

            BuyVehicleCommand = new DelegateCommand(param =>
            {
                if (param is VehicleOption option)
                {
                    ExecutePurchase(option);
                }
            });
        }
        //public GaragePopup()
        //{
        //    // Define the 3 vehicle types
        //    AvailableVehicles.Add(new VehicleOption("City Bus", () => new Bus()));
        //    AvailableVehicles.Add(new VehicleOption("Agri-Truck", () => new Truck(VehicleIndustryType.Agri_Food)));
        //    AvailableVehicles.Add(new VehicleOption("Metal-Truck", () => new Truck(VehicleIndustryType.Metallurgy)));

        //    BuyVehicleCommand = new DelegateCommand(param =>
        //    {
        //        if (param is VehicleOption option)
        //        {
        //            ExecutePurchase(option);
        //        }
        //    });
        //}

        private void ExecutePurchase(VehicleOption option)
        {
            Vehicle vehicle = option.CreateInstance();

            if (_gameVM._model.Economy.CurrentBalance < vehicle.ActualPrice())
            {
                _gameVM.SelectedPopup = new MessagePopup("Not Enough Money", "You cannot afford this vehicle!", _gameVM, this);
                return;
            }
            vehicle.HueColor = _beautifulHues[Random.Shared.Next(_beautifulHues.Length)];
            _garage.BuyVehicle(vehicle);

            _gameVM._model.SpawnVehicle(vehicle);

            _gameVM.SelectedPopup = null; // Close popup after purchase
        }

        public void Cleanup() { }

        // Helper class for the UI list
        public class VehicleOption
        {
            public string Label { get; }
            public Func<Vehicle> CreateInstance { get; }

            public VehicleOption(string label, Func<Vehicle> createInstance)
            {
                Label = label;
                CreateInstance = createInstance;
            }
        }
    }
}