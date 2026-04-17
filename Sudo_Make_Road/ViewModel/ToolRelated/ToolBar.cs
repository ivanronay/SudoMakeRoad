using Sudo_Make_Road.ViewModel.ToolRelated;
using System.Collections.ObjectModel;

namespace Sudo_Make_Road.ViewModel.Tools
{
    public class ToolBar : ViewModelBase
    {
        private Tool? _selectedTool;
        public Tool? SelectedTool
        {
            get => _selectedTool;
            set
            {
                _selectedTool = value;
                OnPropertyChanged(); // This tells the UI to update the blinking!
            }
        }
        public Tool DefaultTool { get; set; }
        public ObservableCollection<ToolBarItem> Items { get; set; }
        public ToolBar(params ToolBarItem[] items)
        {
            DefaultTool = defaultTool;
            SelectedTool = defaultTool;
            Items = new ObservableCollection<ToolBarItem>(items);
            SelectedTool = defaultTool;
        }

        public void ResetToDefault() => SelectedTool = DefaultTool;
    }
}
