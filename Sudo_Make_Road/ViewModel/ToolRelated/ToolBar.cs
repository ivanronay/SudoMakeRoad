using Sudo_Make_Road.ViewModel.ToolRelated;
using System.Collections.ObjectModel;

namespace Sudo_Make_Road.ViewModel.Tools
{
    public class ToolBar
    {
        public Tool? SelectedTool { get; set; }
        public Tool DefaultTool { get; set; }
        public ObservableCollection<ToolBarItem> Items { get; set; }
        public ToolBar(Tool defaultTool, params ToolBarItem[] items)
        {
            DefaultTool = defaultTool;
            Items = new ObservableCollection<ToolBarItem>(items);
        }

        public void ResetToDefault() => SelectedTool = DefaultTool;
    }
}
