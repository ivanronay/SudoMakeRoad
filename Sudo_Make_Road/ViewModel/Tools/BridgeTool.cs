using Sudo_Make_Road.ViewModel.ForViews;
using Sudo_Make_Road_UUI.Model.Structures;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.Tools
{
    public class BridgeTool : Tool<Bridge>
    {
        public BridgeTool(GameViewModel gameVM, Bridge bindedItem, BitmapSource icon) : base(gameVM, bindedItem, icon) { }
    }
}
