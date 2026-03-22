using System.Collections.ObjectModel;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.Tools
{
    public class ToolBar
    {
        public Tool SelectedTool { get; set; }
        public ObservableCollection<ToolBarItem> Items { get; set; }
        public ToolBar(params ToolBarItem[] items)
        {
            Items = new ObservableCollection<ToolBarItem>(items);
        }
    }
    public abstract class ToolBarItem { }
    public class SingleTool : ToolBarItem
    {
        public Tool Tool { get; set; }
        public SingleTool(Tool tool) => Tool = tool;
    }
    public class ToolGroup : ToolBarItem
    {
        //public is nessesary
        public BitmapSource Icon { get; set; } // Icon for the Group itself -> might differ from content pictures
        public ObservableCollection<Tool> Tools { get; set; }
        public ToolGroup(BitmapSource icon, params Tool[] tools) 
        {
            Icon = icon;
            Tools = new ObservableCollection<Tool>(tools);
        }
    }
}
