using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.ViewModel.Core;
using System.Windows.Automation;

namespace Sudo_Make_Road.ViewModel.Popups
{
    public class IndustryPopup : ViewModelBase, IPopup
    {
        private IndustrialBuilding _industrialBuilding;
        public string BuildingName { get; set; }

        private string _goods;
        public string Goods
        {
            get => _goods;
            set {_goods = value; OnPropertyChanged();}
        }

        public IndustryPopup(IndustrialBuilding industrialBuilding)
        {
            this._industrialBuilding = industrialBuilding; 
            BuildingName = industrialBuilding.GetType().Name; //Maybe ToString can work too
            _industrialBuilding.StorageChanged += UpdateGoodsString;
            Goods = string.Join("\n", industrialBuilding.GetStorage().Select(goods => $"{goods.Key} : {goods.Value}"));
        }
        public IndustryPopup()
        {
            _industrialBuilding = null;
            BuildingName = "INDUSTRIAL BUILDING";
            Goods = "apple: 10 \nblueberry: 30";
        }

        private void UpdateGoodsString()
        {
            Goods = string.Join("\n", _industrialBuilding.GetStorage().Select(goods => $"{goods.Key} : {goods.Value}"));
        }

        public void Cleanup()
        {
            _industrialBuilding.StorageChanged -= UpdateGoodsString;
        }

    }
}
