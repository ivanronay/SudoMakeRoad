using Sudo_Make_Road.ViewModel.Core;
using Sudo_Make_Road.ViewModel.ForViews;

namespace Sudo_Make_Road.ViewModel.Popups
{
    public class MessagePopup : ViewModelBase, IPopup
    {
        public string Title { get; set; }
        public string Message { get; set; }
        public DelegateCommand OkCommand { get; }

        public MessagePopup(string title, string message, GameViewModel gameVM, IPopup previousPopup)
        {
            Title = title;
            Message = message;

            // When user click OK, return them to the Vehicle popup
            // (This is just an example, can be used to show other errors)
            OkCommand = new DelegateCommand(_ =>
            {
                gameVM.SelectedPopup = previousPopup;
            });
        }
        public MessagePopup() // Just to see view
        {
            Title = "An error occured";
            Message = "YOU GOT RICKROLLED";
        }
    }
}