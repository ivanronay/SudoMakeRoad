using System.Collections.ObjectModel;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.Tools
{
    public class ToolBar
    {
        public ObservableCollection<ToolGroup> Groups { get; set; }
        public ToolBar(params ToolGroup[] groups)
        {
            Groups = new ObservableCollection<ToolGroup>(groups);
        }
    }
    public class ToolGroup
    {
        BitmapSource Icon { get; set; }
        public ObservableCollection<Tool> Tools { get; set; }
        public ToolGroup(BitmapSource icon, params Tool[] tools) 
        {
            Icon = icon;
            Tools = new ObservableCollection<Tool>(tools);
        }
    }
}
