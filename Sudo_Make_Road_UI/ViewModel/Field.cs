using ELTE.ImageDownloader.ViewModel;
using System.Drawing;

namespace Labirynth_viewModel.ViewModel
{
    public class Field : ViewModelBase
    {
        private Color _color;
        public Color Color
        {
            get => _color;
            set { _color = value; OnPropertyChanged(); }
        }
        private string? _text;
        public string? Text
        {
            get => _text;
            set { _text = value; OnPropertyChanged(); }
        }
        private string? _playerImagePath;
        public string? PlayerImagePath
        {
            get => _playerImagePath;
            set { _playerImagePath = value; OnPropertyChanged(); }
        }
        private string? _PNGPath;
        public string? PNGPath
        {
            get => _PNGPath;
            set { _PNGPath = value; OnPropertyChanged(); }
        }
        public bool IsRoad { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public Tuple<int, int> XY
        {
            get { return new(X, Y); }
        }
        public DelegateCommand? UpdateCommand { get; set; }
    }
}
