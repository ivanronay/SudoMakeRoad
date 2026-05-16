using Sudo_Make_Road.ViewModel.Tools;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace Sudo_Make_Road.View.Converters
{
    public class IconFallbackConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            // values[0] = SelectedItem (the specific Tool)
            // values[1] = Group Icon (the general ToolGroup icon)

            if (values[0] != null && values[0] is Tool tool)
            {
                if (tool.Icon == null) throw new Exception("Tool's icon was null");
                return tool.Icon; // Show the specific tool icon
            }

            return values[1]; // Fallback: Show the general group icon
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
