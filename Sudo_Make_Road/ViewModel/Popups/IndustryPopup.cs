using Sudo_Make_Road.Model.GameObjects.Buildings;

namespace Sudo_Make_Road.ViewModel.Popups
{
    public class IndustryPopup : ViewModelBase, IPopup
    {
        private IndustrialBuilding _industrialBuilding;
        public string Name { get; set; }

        private string _goods;
        public string Goods
        {
            get => _goods;
            set { _goods = value; OnPropertyChanged(); }
        }

        private string _productionRate;
        public string ProductionRate
        {
            get => _productionRate;
            set { _productionRate = value; OnPropertyChanged(); }
        }

        public IndustryPopup(IndustrialBuilding industrialBuilding)
        {
            this._industrialBuilding = industrialBuilding;
            Name = industrialBuilding.GetType().Name; //Maybe ToString can work too
            _industrialBuilding.StorageChanged += UpdateGoodsString;
            _goods = string.Join("\n", industrialBuilding.Storage.Select(goods => $"{goods.Key} : {goods.Value}"));
            _productionRate = $"Efficiency: {_industrialBuilding.CurrentMultiplier:0.00}x";
        }
        //public IndustryPopup()
        //{
        //    _industrialBuilding = null;
        //    Name = "INDUSTRIAL BUILDING";
        //    Goods = "apple: 10 \nblueberry: 30";
        //    ProductionRate = "Efficiency: 1.00x";
        //}

        private void UpdateGoodsString()
        {
            Goods = string.Join("\n", _industrialBuilding.Storage.Select(goods => $"{goods.Key} : {goods.Value}"));
            ProductionRate = $"Efficiency: {_industrialBuilding.CurrentMultiplier:0.00}x";
        }

        public void Cleanup()
        {
            _industrialBuilding.StorageChanged -= UpdateGoodsString;
        }

    }
}
