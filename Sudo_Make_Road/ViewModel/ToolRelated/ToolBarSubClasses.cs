using Sudo_Make_Road.ViewModel.Tools;
using System.Collections.ObjectModel;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.ToolRelated
{
    // Elements of the ToolBar e.g. RoadToolGroup, MoveTool etc. These appear as icons on the toolbar
    public abstract class ToolBarItem { }
    public class SingleTool : ToolBarItem
    {
        // Elements of the toolbar that have only one variation (e.g. MoveTool, DeleteTool)
        public Tool Tool { get; set; }
        public SingleTool(Tool tool) => Tool = tool;
    }
    public class ToolGroup : ToolBarItem
    {
        public BitmapSource Icon { get; set; } // Icon for the Group itself -> might differ from content pictures
        public ObservableCollection<Tool> Tools { get; set; }
        public ToolGroup(BitmapSource icon, params Tool[] tools)
        {
            Icon = icon;
            Tools = new ObservableCollection<Tool>(tools);
        }
    }
}
