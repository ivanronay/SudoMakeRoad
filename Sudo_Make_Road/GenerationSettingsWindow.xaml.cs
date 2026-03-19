using System.Windows;

namespace Sudo_Make_Road_UI
{
    /// <summary>
    /// Interaction logic for GenerationSettingsWindow.xaml
    /// </summary>
    public partial class GenerationSettingsWindow : Window
    {
        public GenerationSettingsWindow()
        {
            InitializeComponent();
        }
        private void GenerateButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
        }
    }
}
